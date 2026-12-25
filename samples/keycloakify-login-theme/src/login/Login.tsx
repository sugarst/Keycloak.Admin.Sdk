import type { KcContext } from "keycloakify/login/KcContext";
import { useInitialize } from "keycloakify/login/Template.useInitialize";
import type { I18n } from "./i18n";

export default function Login({ ctx, i18n }: { ctx: KcContext.Login; i18n: I18n }) {
  const { isReadyToRender } = useInitialize({ kcContext: ctx, doUseDefaultCss: false });
  if (!isReadyToRender) return null;
  const { realm, url, auth, login, usernameHidden, messagesPerField, message } = ctx;
  const { msgStr } = i18n;
  const invalid = messagesPerField.existsError("username", "password");
  const label = msgStr(!realm.loginWithEmailAllowed ? "username" :
    realm.registrationEmailAsUsername ? "email" : "usernameOrEmail");

  return <main className="portal">
    <section>
      <h1>Portal</h1>
      {i18n.enabledLanguages.length > 1 && <nav>
        {i18n.enabledLanguages.map(lang =>
          <a href={lang.href} key={lang.languageTag}>{lang.label}</a>)}
      </nav>}
      {auth.showUsername && !auth.showResetCredentials && <p>
        <bdi>{auth.attemptedUsername}</bdi>{" "}
        <a href={url.loginRestartFlowUrl}>{msgStr("switchAccount")}</a>
      </p>}
      {invalid ? <p role="alert" id="error">
        {messagesPerField.getFirstError("username", "password")}
      </p> : message && <p role="status">{message.summary}</p>}
      {realm.password && <form id="kc-form-login" method="post" action={url.loginAction}>
        {!usernameHidden && <label>{label}
          <input name="username" autoComplete="username" defaultValue={login.username ?? ""}
            aria-invalid={invalid} aria-describedby={invalid ? "error" : undefined} />
        </label>}
        <label>{msgStr("password")}
          <input name="password" type="password" autoComplete="current-password"
            aria-invalid={invalid} aria-describedby={invalid ? "error" : undefined} />
        </label>
        <input type="hidden" name="credentialId" value={auth.selectedCredential ?? ""} />
        <button type="submit" name="login">{msgStr("doLogIn")}</button>
        {realm.resetPasswordAllowed &&
          <a href={url.loginResetCredentialsUrl}>{msgStr("doForgotPassword")}</a>}
      </form>}
      {realm.password && realm.registrationAllowed && !ctx.registrationDisabled &&
        <p><a id="register" href={url.registrationUrl}>{msgStr("doRegister")}</a></p>}
      {ctx.social?.providers?.map(p =>
        <p key={p.alias}><a href={p.loginUrl}>{p.displayName}</a></p>)}
    </section>
  </main>;
}
