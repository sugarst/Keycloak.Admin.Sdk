import { execFileSync } from "node:child_process";
import { createHash } from "node:crypto";
import { readdirSync, readFileSync, writeFileSync } from "node:fs";

const file = "portal-login-1.0.0-kc26.8.1.jar";
const jars = readdirSync("dist_keycloak").filter(name => name.endsWith(".jar"));
if (jars.length !== 1 || jars[0] !== file) {
  throw new Error("Expected only " + file + " in dist_keycloak/");
}
const path = "dist_keycloak/" + file;
const entries = execFileSync("jar", ["tf", path], { encoding: "utf8" }).split(/\r?\n/);
for (const name of [
  "META-INF/keycloak-themes.json",
  "theme/portal-login/login/login.ftl",
  "theme/portal-login/login/theme.properties"
]) {
  if (!entries.includes(name)) throw new Error("Missing " + name);
}
const hash = createHash("sha256").update(readFileSync(path)).digest("hex");
writeFileSync(path + ".sha256", hash + "  " + file + "\n");
console.log("Verified", path, hash);
