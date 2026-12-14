import { i18nBuilder } from "keycloakify/login/i18n";

export const { useI18n, ofTypeI18n } = i18nBuilder
  .withThemeName<"portal-login">()
  .withCustomTranslations({
    en: { switchAccount: "Switch account" },
    "zh-CN": { switchAccount: "切换账号" }
  }).build();

export type I18n = typeof ofTypeI18n;
