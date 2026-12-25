using System.Net;
using System.Text;
using Keycloak.Admin.Sdk;

public static class RecoveryContracts
{
    private static readonly Uri Server = new("https://keycloak.invalid/auth/");
    private static readonly KeycloakRequestOptions Replay = new() { AllowUnauthorizedReplay = true };
    public static async Task RunAsync()
    {
        await ErrorsAsync(); await ReplayAsync(); await StreamAsync(); await ConcurrencyAsync(); await FailuresAsync();
    }

    public static async Task ErrorsAsync(Action<Stream>? inspectCaptureStream = null)
    {
        foreach (var (status, kind) in new[] { (400, KeycloakErrorKind.BadRequest), (401, KeycloakErrorKind.Unauthorized),
            (403, KeycloakErrorKind.Forbidden), (404, KeycloakErrorKind.NotFound), (409, KeycloakErrorKind.Conflict), (500, KeycloakErrorKind.Unknown) })
        {
            using var body = new UnreadableContent();
            using var http = new HttpClient(new Handler((_, _) => Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = body })));
            var sdk = new KeycloakAdminClient(http, Server);
            var error = await Expect<KeycloakAdminException>(() => sdk.Users.CreateUserAsync("private-realm", new() { Username = "secret-user" }));
            Check(error.ErrorKind == kind && error.Stage == KeycloakFailureStage.AdminApi && error.Operation == "Users.CreateUserAsync", "structured classification");
            Check(error.ErrorCode is null && error.Method == "POST" && body.Disposed && body.Read, "final error body is captured and disposed");
            Check(error.Response is { BodyState: AdminErrorBodyState.ReadFailed } && error.Response.StatusCode == error.StatusCode,
                "body read failures preserve the HTTP exception and status");
            Check(!error.ToString().Contains("secret-user") && !error.ToString().Contains("private-realm") && error.InnerException is null && error.Data.Count == 0, "safe exception");
        }
        var legacy = new KeycloakAdminException(HttpStatusCode.Conflict, "POST");
        Check(legacy.Stage == KeycloakFailureStage.Unknown && legacy.Operation is null && legacy.StatusCode == HttpStatusCode.Conflict
            && legacy.Response is null, "legacy exception constructor");

        const string json = "{\"errorMessage\":\"The specified domain is invalid: 'private-domain'\",\"params\":[\"原文\"]}";
        using var handler = new Handler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
            Headers = { { "X-Request-ID", ["first", "second"] } }
        }));
        using var transport = new HttpClient(handler);
        var client = new KeycloakAdminClient(transport, Server);
        var raw = await Expect<KeycloakAdminException>(() => client.Organizations.CreateAsync("demo", new() { Name = "test" }));
        Check(raw.Response is { BodyState: AdminErrorBodyState.Complete, ContentType: "application/json; charset=utf-8" } details
            && Encoding.UTF8.GetString(details.Content.Span) == json
            && details.Headers["x-request-id"].SequenceEqual(["first", "second"]), "native response preserves bytes and headers");
        Check(raw.Message == "The specified domain is invalid." && !raw.ToString().Contains("private-domain"), "legacy display never copies the domain");

        const string generic = "Keycloak Admin API returned 400 for POST.";
        foreach (var (content, mediaType, expected) in new[]
        {
            ("{\"errorMessage\":\"Organization cannot be null.\"}", "application/json", "Organization cannot be null."),
            ("{\"errorMessage\":\"Group name is missing\"}", "application/problem+json", "Group name is missing"),
            ("{\"errorMessage\":\"Group representation is missing\"}", "application/json", "Group representation is missing"),
            ("{\"errorMessage\":\"Domain name cannot be empty\"}", "application/json", "Domain name cannot be empty"),
            ("{\"errorMessage\":\"Could not create user\"}", "application/json", "Could not create user"),
            ("{\"errorMessage\":\"unreviewed message\"}", "application/json", generic),
            ("{\"errorMessage\":null}", "application/json", generic),
            ("{\"errorMessage\":false}", "application/json", generic),
            ("{}", "application/json", generic),
            ("[]", "application/json", generic),
            ("{\"errorMessage\":\"Group name is missing\"}", "text/plain", generic)
        })
        {
            handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(content, Encoding.UTF8, mediaType)
            });
            var failure = await Expect<KeycloakAdminException>(() => client.SendAsync(HttpMethod.Post, "/admin/serverinfo"));
            Check(failure.Message == expected && failure.Response is { } upstream
                && Encoding.UTF8.GetString(upstream.Content.Span) == content, "display messages are allowlisted independently of the body");
        }

        using var probeContent = new SynchronousContent(stream =>
        {
            Check(stream.CanWrite && !stream.CanRead && !stream.CanSeek, "error body sink is write-only");
            Action[] unsupported = [() => _ = stream.Length, () => _ = stream.Position, () => stream.Position = 0,
                () => Check(stream.Read([], 0, 0) == 0, "unexpected response sink read"),
                () => stream.Seek(0, SeekOrigin.Begin), () => stream.SetLength(0)];
            foreach (var operation in unsupported)
            {
                try { operation(); }
                catch (NotSupportedException) { continue; }
                throw new InvalidOperationException("Expected the response sink to reject an unsupported operation.");
            }
            stream.Write([0xAB], 0, 1);
            stream.Flush();
        });
        handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = probeContent });
        var synchronous = await Expect<KeycloakAdminException>(() => client.SendAsync(HttpMethod.Post, "/admin/serverinfo"));
        Check(synchronous.Response is { BodyState: AdminErrorBodyState.Complete } syncResponse
            && syncResponse.Content.Span.SequenceEqual(new byte[] { 0xAB }), "synchronous response serialization preserves the native body");

        foreach (var (body, mediaType) in new (string Body, string? MediaType)[]
        {
            ("{", "application/json"), ("[]", "application/json"), ("{}", "application/json"),
            ("{\"errorMessage\":123}", "application/json"), ("{\"errorMessage\":null}", "application/json"),
            ("{\"errorMessage\":\"private-value\"}", "application/json"), (json, "text/plain"), (json, "invalid media type"), (json, null)
        })
        {
            var content = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
            if (mediaType is not null) content.Headers.TryAddWithoutValidation("Content-Type", mediaType);
            handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = content });
            var rejected = await Expect<KeycloakAdminException>(() => client.SendAsync(HttpMethod.Post, "/admin/serverinfo"));
            Check(rejected.Message == "Keycloak Admin API returned 400 for POST." && rejected.Response is { BodyState: AdminErrorBodyState.Complete } captured
                && Encoding.UTF8.GetString(captured.Content.Span) == body, "untrusted, malformed and non-JSON messages remain in the raw response only");
        }

        const string html = "<html>proxy error</html>";
        handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)
        {
            Content = new StringContent(html, Encoding.UTF8, "text/html")
        });
        var gateway = await Expect<KeycloakAdminException>(() => client.OpenStreamAsync(HttpMethod.Get, "/admin/serverinfo"));
        Check(gateway.Response is { BodyState: AdminErrorBodyState.Complete } gatewayResponse
            && Encoding.UTF8.GetString(gatewayResponse.Content.Span) == html
            && gateway.Message == "Keycloak Admin API returned 502 for GET.", "streaming error retains upstream HTML outside Message");

        foreach (int size in new[] { 0, 65536, 65537 })
        {
            var bytes = Enumerable.Repeat((byte)0xAB, size).ToArray();
            foreach (var content in new HttpContent[] { new ByteArrayContent(bytes), new SynchronousErrorContent(bytes, inspectCaptureStream) })
            {
                handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = content });
                var failure = await Expect<KeycloakAdminException>(() => client.SendAsync(HttpMethod.Post, "/admin/serverinfo"));
                Check(failure.Response is { } captured && captured.Content.Span.SequenceEqual(bytes.AsSpan(0, Math.Min(size, 65536)))
                    && captured.BodyState == (size > 65536 ? AdminErrorBodyState.Truncated : AdminErrorBodyState.Complete), "empty, exact-limit, and truncated bodies are distinguished for asynchronous and synchronous writers");
            }
        }

        handler.Action = (_, _) => Task.FromResult(Ok("broken JSON"));
        var malformed = await Expect<KeycloakResponseFormatException>(() => client.Users.GetUsersAsync("demo"));
        Check(malformed is { StatusCode: HttpStatusCode.OK, Response: { } unparsed }
            && Encoding.UTF8.GetString(unparsed.Content.Span) == "broken JSON", "format errors retain the original successful response");

        handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new SlowContent() });
        var timedOut = await Expect<KeycloakAdminException>(() => client.SendAsync(HttpMethod.Post, "/admin/serverinfo"));
        Check(timedOut is { StatusCode: HttpStatusCode.BadRequest, Response.BodyState: AdminErrorBodyState.ReadFailed },
            "body read deadline preserves the HTTP failure");
        using var cancellation = new CancellationTokenSource();
        var slowBody = new SlowContent();
        handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = slowBody });
        var request = client.SendAsync(HttpMethod.Post, "/admin/serverinfo", cancellationToken: cancellation.Token);
        await slowBody.Started.WaitAsync(TimeSpan.FromSeconds(5));
        cancellation.Cancel();
        await Expect<OperationCanceledException>(() => request);
    }

    public static async Task ReplayAsync()
    {
        var tokens = new Tokens();
        int calls = 0;
        using var firstBody = new UnreadableContent();
        HttpRequestMessage? firstRequest = null;
        using var handler = new Handler((r, _) =>
        {
            calls++;
            if (calls == 1)
            {
                firstRequest = r;
                Check(r.Headers.Authorization?.Parameter == "old", "initial token");
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = firstBody });
            }
            Check(firstBody.Disposed && r != firstRequest && r.Headers.Authorization?.Parameter == "new", "fresh request/token after disposal");
            return Task.FromResult(Ok("[]"));
        });
        using var http = new HttpClient(handler);
        var sdk = Client(http, tokens);
        await sdk.Users.GetUsersAsync("demo");
        Check(calls == 2 && tokens.Invalidated.SequenceEqual(["old"]) && http.DefaultRequestHeaders.Authorization is null && !firstBody.Read, "one recovery without reading the first 401");

        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete, HttpMethod.Get, HttpMethod.Head })
        {
            calls = 0; tokens = new(); sdk = Client(http, tokens);
            using var body = new StringContent("one-shot");
            handler.Action = (_, _) => { calls++; return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)); };
            await Expect<KeycloakAdminException>(() => sdk.SendAsync(Replay, method, "/admin/serverinfo", content: body));
            Check(calls == 1 && tokens.Invalidated.Count == 1, "content and writes are not replayed");
        }
        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Patch, HttpMethod.Delete })
        {
            calls = 0; tokens = new(); sdk = Client(http, tokens);
            await Expect<KeycloakAdminException>(() => sdk.SendAsync(Replay, method, "/admin/serverinfo"));
            Check(calls == 1 && tokens.Invalidated.Count == 1, "bodyless writes are not replayed either");
        }
        using (var cancellation = new CancellationTokenSource())
        {
            calls = 0; tokens = new() { OnInvalidate = cancellation.Cancel }; sdk = Client(http, tokens);
            await Expect<OperationCanceledException>(() => sdk.Users.GetUsersAsync("demo", cancellationToken: cancellation.Token));
            Check(calls == 1, "cancellation between attempts prevents replay");
        }
        calls = 0; tokens = new(); sdk = Client(http, tokens);
        using var discarded = new UnreadableContent();
        handler.Action = (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = ++calls == 1 ? discarded : new StringContent("final 401")
        });
        var twice = await Expect<KeycloakAdminException>(() => sdk.Users.GetUsersAsync("demo"));
        Check(calls == 2 && tokens.Invalidated.SequenceEqual(["old", "new"]) && twice.Operation == "Users.GetUsersAsync"
            && discarded.Disposed && !discarded.Read && twice.Response is { } finalResponse
            && Encoding.UTF8.GetString(finalResponse.Content.Span) == "final 401", "final 401 is captured and invalidates the token");
        handler.Action = (_, _) => { calls++; return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)); };

        foreach (var provider in new IAccessTokenProvider?[] { null, new StaticAccessTokenProvider("static") })
        {
            calls = 0; sdk = Client(http, provider);
            await Expect<KeycloakAdminException>(() => sdk.Users.GetUsersAsync("demo"));
            Check(calls == 1, "nonrefreshable provider");
        }
        calls = 0; tokens = new(); sdk = new(http, Server, tokens);
        await Expect<KeycloakAdminException>(() => sdk.Users.GetUsersAsync("demo"));
        Check(calls == 1 && tokens.Invalidated.Count == 0, "default recovery disabled");

        foreach (string path in new[] { "/admin/serverinfo", "/realms/master/protocol/openid-connect/token" })
        {
            calls = 0; tokens = new(); sdk = Client(http, tokens);
            var error = await Expect<KeycloakAdminException>(() => sdk.SendAsync(HttpMethod.Get, path));
            Check(calls == 1 && error.Operation is null, "raw requests require replay opt in");
            Check(tokens.Invalidated.Count == (path.StartsWith("/admin/") ? 1 : 0), "token path excluded");
        }
        calls = 0; tokens = new(); sdk = Client(http, tokens);
        await Expect<KeycloakAdminException>(() => sdk.SendAsync(new KeycloakRequestOptions(), HttpMethod.Get, "/admin/serverinfo"));
        Check(calls == 1, "raw option false");
        calls = 0;
        await Expect<KeycloakAdminException>(() => sdk.SendAsync(Replay, HttpMethod.Get, "/realms/master/protocol/openid-connect/token"));
        Check(calls == 1, "token endpoint cannot replay even with explicit permission");

        handler.Action = (_, _) => { calls++; return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden)); };
        calls = 0; tokens = new(); sdk = Client(http, tokens);
        await Expect<KeycloakAdminException>(() => sdk.Users.GetUsersAsync("demo"));
        Check(calls == 1 && tokens.Invalidated.Count == 0, "403 never refreshes");

        var enumerationCount = 0;
        IEnumerable<KeyValuePair<string, string?>> Query()
        {
            Check(++enumerationCount == 1, "query evaluated once");
            yield return new("search", "x +&");
        }
        calls = 0;
        handler.Action = (r, _) => { Check(r.RequestUri!.Query == "?search=x%20%2B%26", "stable query"); return Task.FromResult(++calls == 1 ? new HttpResponseMessage(HttpStatusCode.Unauthorized) : Ok("[]")); };
        await sdk.SendAsync(Replay, HttpMethod.Head, "/admin/serverinfo", Query());
        calls = 0;
        handler.Action = (_, _) => Task.FromResult(++calls == 1 ? new HttpResponseMessage(HttpStatusCode.Unauthorized) : Ok("[]"));
        var json = await sdk.SendJsonAsync(Replay, HttpMethod.Get, "/admin/serverinfo", query: null, content: null, responseType: KeycloakJsonContext.Default.JsonElement);
        Check(json.HasBody, "raw JSON replay overload");
    }

    public static async Task StreamAsync()
    {
        int calls = 0;
        using var firstBody = new UnreadableContent();
        using var http = new HttpClient(new Handler((_, _) => Task.FromResult(++calls == 1
            ? new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = firstBody } : Ok("download"))));
        var sdk = Client(http, new Tokens());
        using (var response = await sdk.OpenStreamAsync(Replay, HttpMethod.Get, "/admin/serverinfo"))
            Check(calls == 2 && firstBody.Disposed && !firstBody.Read && response.Content.ReadByte() == 'd'
                && response.Headers.ContainsKey("Content-Type"), "stream recovery and native headers before delivery");
        Check(calls == 2, "stream delivery does not replay reads");
        calls = 0;
        await Expect<KeycloakAdminException>(() => sdk.OpenStreamAsync(HttpMethod.Get, "/admin/serverinfo"));
        Check(calls == 1, "raw stream does not implicitly replay");
    }

    public static async Task ConcurrencyAsync()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        using var http = new HttpClient(new Handler(async (_, ct) => { Interlocked.Increment(ref calls); await release.Task.WaitAsync(ct); return Token("fresh"); }));
        using var provider = Provider(http);
        using var cancelled = new CancellationTokenSource();
        var first = provider.GetAccessTokenAsync(cancelled.Token).AsTask();
        var others = Enumerable.Range(0, 30).Select(_ => provider.GetAccessTokenAsync().AsTask()).ToArray();
        cancelled.Cancel();
        await Expect<OperationCanceledException>(() => first);
        release.SetResult();
        Check((await Task.WhenAll(others)).All(t => t == "fresh") && calls == 1, "shared acquisition survives waiter cancellation");
        await provider.InvalidateAsync("old");
        Check(await provider.GetAccessTokenAsync() == "fresh" && calls == 1, "late rejection preserves new cache");
        await provider.InvalidateAsync("fresh");
        await provider.GetAccessTokenAsync();
        Check(calls == 2, "matching invalidation refreshes");
        await Expect<OperationCanceledException>(async () => await provider.InvalidateAsync("fresh", cancelled.Token));

        // Exercise transport + real provider together: all requests have sent the old token before any 401 returns.
        var allOldSent = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int tokenCalls = 0, oldCalls = 0, newCalls = 0;
        using var waveHttp = new HttpClient(new Handler(async (r, ct) =>
        {
            if (r.Method == HttpMethod.Post) return Token(Interlocked.Increment(ref tokenCalls) == 1 ? "old" : "new");
            if (r.Headers.Authorization!.Parameter == "old")
            {
                if (Interlocked.Increment(ref oldCalls) == 16) allOldSent.SetResult();
                await allOldSent.Task.WaitAsync(ct);
                return new(HttpStatusCode.Unauthorized);
            }
            Interlocked.Increment(ref newCalls);
            return Ok("[]");
        }));
        using var waveProvider = Provider(waveHttp);
        var waveClient = Client(waveHttp, waveProvider);
        await Task.WhenAll(Enumerable.Range(0, 16).Select(_ => waveClient.Users.GetUsersAsync("demo")));
        Check(tokenCalls == 2 && oldCalls == 16 && newCalls == 16, "one refresh for an actual concurrent 401 wave");
    }

    public static async Task FailuresAsync()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var clock = new Clock();
        int calls = 0;
        using var body = new UnreadableContent();
        using var handler = new Handler(async (_, ct) => { Interlocked.Increment(ref calls); await release.Task.WaitAsync(ct); return new(HttpStatusCode.Unauthorized) { Content = body }; });
        using var http = new HttpClient(handler);
        using var provider = Provider(http, clock);
        var wave = Enumerable.Range(0, 30).Select(_ => provider.GetAccessTokenAsync().AsTask()).ToArray();
        release.SetResult();
        foreach (var task in wave)
        {
            var error = await Expect<KeycloakAdminException>(() => task);
            Check(error.Stage == KeycloakFailureStage.TokenEndpoint && error.Operation is null && error.Method == "TOKEN POST", "token failure stage");
        }
        await Expect<KeycloakAdminException>(async () => await provider.GetAccessTokenAsync());
        Check(calls == 1 && body.Disposed && !body.Read, "failure shared through cooldown without body reads");
        clock.Now += TimeSpan.FromSeconds(2);
        handler.Action = (_, _) => Task.FromResult(Token("recovered"));
        Check(await provider.GetAccessTokenAsync() == "recovered", "cooldown permits recovery");

        handler.Action = async (_, ct) => { await Task.Delay(Timeout.InfiniteTimeSpan, ct); return Ok(""); };
        using (var timeoutProvider = Provider(http, options: new() { RequestTimeout = TimeSpan.FromMilliseconds(50), FailureCooldown = TimeSpan.Zero }))
            await Expect<OperationCanceledException>(async () => await timeoutProvider.GetAccessTokenAsync());

        provider.Dispose(); provider.Dispose();
        await Expect<ObjectDisposedException>(async () => await provider.GetAccessTokenAsync());
        await Expect<ObjectDisposedException>(async () => await provider.InvalidateAsync("old"));

        foreach (var options in new[] { new ClientCredentialsTokenProviderOptions { RequestTimeout = TimeSpan.Zero },
            new() { RequestTimeout = TimeSpan.FromDays(100) }, new() { FailureCooldown = TimeSpan.FromSeconds(-1) }, new() { FailureCooldown = TimeSpan.MaxValue } })
            await Expect<ArgumentOutOfRangeException>(() => { using var p = Provider(http, options: options); return Task.CompletedTask; });
        foreach (string scope in new[] { "", " \t" })
            await Expect<ArgumentException>(() => { using var p = Provider(http, options: new() { Scope = scope }); return Task.CompletedTask; });
        await Expect<ArgumentNullException>(() => { using var p = new ClientCredentialsTokenProvider(http, Server, "master", "id", _ => ValueTask.FromResult("secret"), null, null!); return Task.CompletedTask; });
        await Expect<ArgumentNullException>(() => { _ = new KeycloakAdminClient(http, Server, null, null!); return Task.CompletedTask; });
        var sdk = Client(http, new Tokens());
        await Expect<ArgumentNullException>(() => sdk.SendAsync(null!, HttpMethod.Get, "/admin/serverinfo"));
        await Expect<ArgumentNullException>(() => sdk.OpenStreamAsync(null!, HttpMethod.Get, "/admin/serverinfo"));
        await Expect<ArgumentNullException>(() => sdk.SendJsonAsync(null!, HttpMethod.Get, "/admin/serverinfo", null, null, KeycloakJsonContext.Default.JsonElement));
    }

    private static KeycloakAdminClient Client(HttpClient http, IAccessTokenProvider? tokens) => new(http, Server, tokens, new() { EnableUnauthorizedRecovery = true });
    private static ClientCredentialsTokenProvider Provider(HttpClient http, TimeProvider? clock = null, ClientCredentialsTokenProviderOptions? options = null)
        => new(http, Server, "master", "client", _ => ValueTask.FromResult("secret"), clock, options ?? new());
    private static HttpResponseMessage Ok(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body) };
    private static HttpResponseMessage Token(string token) => Ok("{\"access_token\":\"" + token + "\",\"expires_in\":60,\"token_type\":\"Bearer\"}");
    private static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private static async Task<T> Expect<T>(Func<Task> action) where T : Exception
    {
        try { await action(); } catch (T error) { return error; }
        throw new InvalidOperationException("Expected " + typeof(T).Name);
    }
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }
    private sealed class Tokens : IRefreshableAccessTokenProvider
    {
        public Action? OnInvalidate { get; init; }
        public List<string> Invalidated { get; } = [];
        public ValueTask<string> GetAccessTokenAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Invalidated.Count == 0 ? "old" : "new");
        public ValueTask InvalidateAsync(string rejectedToken, CancellationToken cancellationToken = default) { Invalidated.Add(rejectedToken); OnInvalidate?.Invoke(); return ValueTask.CompletedTask; }
    }
    private sealed class Handler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> action) : HttpMessageHandler
    {
        public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Action { get; set; } = action;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Action(request, cancellationToken);
    }
    private sealed class UnreadableContent : HttpContent
    {
        public bool Read { get; private set; }
        public bool Disposed { get; private set; }
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) { Read = true; throw new InvalidOperationException("sensitive body must not be read"); }
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
        protected override void Dispose(bool disposing) { Disposed = true; base.Dispose(disposing); }
    }

    private sealed class SynchronousErrorContent(byte[] bytes, Action<Stream>? inspect) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            Check(!stream.CanRead && !stream.CanSeek && stream.CanWrite, "custom content receives a forward-only write stream");
            inspect?.Invoke(stream);
            foreach (Action unsupported in new Action[]
            {
                () => _ = stream.Length, () => _ = stream.Position, () => stream.Position = 0,
                () => _ = stream.Read(new byte[1], 0, 1), () => stream.Seek(0, SeekOrigin.Begin), () => stream.SetLength(0)
            })
            {
                try { unsupported(); }
                catch (NotSupportedException) { continue; }
                throw new InvalidOperationException("Error capture stream must reject unsupported operations.");
            }
            stream.Flush();
            stream.Write(bytes, 0, bytes.Length);
            return Task.CompletedTask;
        }
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
    }

    private sealed class SlowContent : HttpContent
    {
        private readonly TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task Started => started.Task;
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => throw new NotSupportedException();
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
        {
            started.SetResult();
            return Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
    }

    private sealed class SynchronousContent(Action<Stream> write) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            write(stream);
            return Task.CompletedTask;
        }
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
    }
}
