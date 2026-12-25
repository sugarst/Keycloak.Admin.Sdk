import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import { keycloakify } from "keycloakify/vite-plugin";

export default defineConfig({
  plugins: [react(), keycloakify({
    themeName: "portal-login",
    accountThemeImplementation: "none",
    keycloakVersionTargets: {
      "22-to-25": false,
      "all-other-versions": "portal-login-1.0.0-kc26.8.1.jar"
    }
  })]
});
