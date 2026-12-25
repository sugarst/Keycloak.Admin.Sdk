import { lazy, Suspense } from "react";
import type { KcContext } from "keycloakify/login/KcContext";
import Template from "keycloakify/login/Template";
import { useI18n } from "./i18n";
import Login from "./Login";
import "./theme.css";

const DefaultPage = lazy(() => import("keycloakify/login/DefaultPage"));
const Fields = lazy(() => import("keycloakify/login/UserProfileFormFields"));

export default function KcPage({ ctx }: { ctx: KcContext }) {
  // Apply the same opt-in to the combined and username-first forms.
  if ((ctx.pageId === "login.ftl" || ctx.pageId === "login-username.ftl") &&
      ctx.client?.attributes?.["portal.showIdentityProviders"] !== "true") {
    ctx = { ...ctx, social: undefined };
  }
  const { i18n } = useI18n({ kcContext: ctx });
  if (i18n.isFetchingTranslations) return null;
  if (ctx.pageId === "login.ftl") return <Login ctx={ctx} i18n={i18n} />;
  return (
    <Suspense fallback={null}>
      <DefaultPage kcContext={ctx} i18n={i18n} Template={Template}
        doUseDefaultCss UserProfileFormFields={Fields}
        doMakeUserConfirmPassword />
    </Suspense>
  );
}
