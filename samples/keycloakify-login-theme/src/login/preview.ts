import { createGetKcContextMock } from "keycloakify/login/KcContext";

const { getKcContextMock } = createGetKcContextMock({
  kcContextExtension: {}, kcContextExtensionPerPage: {}
});

export function preview() {
  const ctx = getKcContextMock({ pageId: "login.ftl" });
  ctx.url.loginAction = "#";
  ctx.realm.registrationAllowed = false;
  ctx.realm.resetPasswordAllowed = false;
  ctx.login = { username: "demo.user" };
  ctx.locale = { currentLanguageTag: "zh-CN", supported: [] };
  return ctx;
}
