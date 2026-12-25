# Use the bundled BuildKit frontend so a local build does not need a Docker Hub frontend pull.
ARG SDK_IMAGE
FROM ${SDK_IMAGE} AS source
RUN apk add --no-cache clang build-base zlib-dev
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props NuGet.Config Target.props Keycloak.Admin.Sdk.slnx ./
COPY src ./src
COPY tests ./tests
COPY contracts ./contracts
COPY tools ./tools
COPY local/keycloak/*.cs local/keycloak/*.yaml ./local/keycloak/
COPY local/keycloak/kerberos ./local/keycloak/kerberos/
FROM source AS build
COPY --from=sdkpackages / /sdk-packages/
RUN SdkPackageFeed=/sdk-packages dotnet publish tests/Keycloak.Admin.Sdk.AotSmoke -c Release -r linux-musl-x64 -p:TrimmerSingleWarn=false -o /out
RUN /out/Keycloak.Admin.Sdk.AotSmoke
FROM scratch AS export
COPY --from=build /out/ /
FROM source AS integration-build
# Only source-based integration builds share downloaded dependencies. The package-consumption
# stage above keeps its fresh package directory so same-version SDK packages cannot be stale.
RUN --mount=type=cache,id=keycloak-integration-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet publish tests/Keycloak.Admin.Sdk.IntegrationTests -c Release -r linux-musl-x64 -p:PublishAot=true -p:IlcTreatWarningsAsErrors=true -o /integration
FROM scratch AS integration-export
COPY --from=integration-build /integration/ /
