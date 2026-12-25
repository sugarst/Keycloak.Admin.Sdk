# Keycloakify login theme · Portal sample

[简体中文](README.md) | English

Build a React login page for Keycloak 26.8.1. This sample runs independently of the .NET SDK, a business application and an external database. Keycloak handles authentication. The theme changes the combined username and password page.

## Screenshots

These screenshots show the sample running on Keycloak 26.8.1. The login page uses the custom Portal theme, while registration uses Keycloakify’s default form. The mobile view was captured using Chromium’s device emulation. Select any image to see it at full size.

| Chinese login | English login |
| :---: | :---: |
| [![Portal login form with Chinese labels and a language switcher](screenshots/login-zh-CN.png)](screenshots/login-zh-CN.png) | [![Portal login form with English labels and a Register link](screenshots/login-en.png)](screenshots/login-en.png) |
| **Registration** | **Mobile login · 390 × 844** |
| [![Default Keycloakify registration form in Chinese](screenshots/register-zh-CN.png)](screenshots/register-zh-CN.png) | [![Chinese login card in a simulated mobile viewport](screenshots/login-mobile-zh-CN.png)](screenshots/login-mobile-zh-CN.png) |

## Run locally

Open the folder containing `package.json` and `compose.yaml`. In a repository checkout, run `cd samples/keycloakify-login-theme` from the root. In the standalone ZIP, open `keycloakify-login-theme/`.

Use Node.js 24, npm 11, OpenJDK 21, Maven 3.9 and Docker with Linux containers and Compose v2. Check that `java`, `javac` and `jar` are on PATH and `mvn -version` reports Java 21. The first build needs access to the public npm registry, Maven Central and quay.io.

The SDK's local Keycloak service also uses port 18080. If it is already running, set `$env:PORTAL_PORT="18081"` in PowerShell or `export PORTAL_PORT=18081` in Bash before starting the sample. Change the port in the URL below accordingly.

```sh
npm ci
npm run demo
docker compose logs -f keycloak
```

Wait for Keycloak to finish importing the demo realm and start. Press Ctrl+C to stop following the logs. The container keeps running.

1. Open the [account console](http://127.0.0.1:18080/realms/demo/account/) in a private window. Sign in if prompted. Use the full path to avoid the admin console.
2. Switch the Portal card to English. Select **Register** and use fictional details such as `reader01` and `reader01@example.com`. Choose a disposable password. No users or secrets are bundled. Email verification is off.
3. Sign out or start a fresh private session. Try a wrong password, check that the error appears and the password field clears, then sign in with the correct password. You should reach your profile.
4. Run `npm run dev` and open the Vite URL. Change the background of `.portal button` in `src/login/theme.css` from `#1d4ed8` to `#0f766e`. The button turns teal while links stay blue.
5. Stop Vite with Ctrl+C. Run `npm run demo` again and check the new color in a fresh session after Keycloak starts. Recreating the container clears test accounts.

Run `npm run stop` to remove the sample container and network. There is no persistent database volume. Images and build caches remain.

> Local use only. This demo binds to loopback, uses HTTP and allows self-registration. Use fictional data. Keep production database, TLS, hostname and authentication settings separate.

## Build in stages

| Command | What it does |
| --- | --- |
| `npm ci` followed by `npm run dev` | Preview with mock data using Node.js and npm. Form submissions are blocked. |
| `npm run build` | Check TypeScript and build Vite assets. |
| `npm run build-keycloak-theme` | Run the previous build, package the theme with Keycloakify and Maven, check the JAR and write its SHA-256 digest. |
| `docker compose up --build -d` | Build the image with the existing JAR and start Keycloak. |
| `npm run demo` | Run the last two steps in order. |

To build the image alone after packaging, run this from the sample directory.

```sh
docker build --network=none -f docker/Dockerfile -t portal-keycloak:26.8.1-1.0.0 .
```

The Dockerfile copies `dist_keycloak/portal-login-1.0.0-kc26.8.1.jar` into the providers directory and normalizes the timestamp before `kc.sh build`. Compose mounts only the demo realm JSON and starts the optimized image.

## Customize and troubleshoot

- `vite.config.ts` and `package-lock.json` define the target and dependencies, including Keycloakify 11.16.5, React 18.3.1, TypeScript 5.9.3 and Vite 7.3.8.
- `src/main.tsx` reads the server context. Development previews use `src/login/preview.ts`. Edit `Login.tsx`, `theme.css` and `i18n.ts` under `src/login/` for the form, styling and translations.
- `src/login/KcPage.tsx` customizes `login.ftl` and delegates other pages to Keycloakify. To show configured identity providers, merge `"portal.showIdentityProviders": "true"` into the client's attributes. This only affects visibility. The demo has no external providers, mail service or passkey setup.
- If the JAR is missing, run `npm run build-keycloak-theme` first. When renaming the theme, update Vite, i18n, the realm JSON, `scripts/check-jar.mjs`, `docker/Dockerfile` and `.dockerignore` together.
- If the login page does not appear, check `docker compose logs keycloak` and retry in a new private session. Keycloak skips existing realms during startup import. After editing `docker/demo-realm.json`, run `npm run stop` and then `npm run demo` if you can discard the test users.
