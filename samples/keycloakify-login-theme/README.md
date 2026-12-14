# Keycloakify 登录主题实战 · Portal 示例工程

简体中文 | [English](README.en.md)

配套文章《Keycloakify 实战：用 React 开发 Keycloak 自定义登录主题，从本地预览到 Docker 部署》。在仓库根目录执行 `cd samples/keycloakify-login-theme`，或解压独立 ZIP 后进入 `keycloakify-login-theme/`。确认当前目录包含 `package.json` 和 `compose.yaml`。示例独立运行，不需要 .NET SDK、业务站点、外部数据库或管理员账号。

## 运行效果展示

以下截图来自运行在 Keycloak 26.8.1 上的示例。登录页使用自定义 Portal 主题，注册页沿用 Keycloakify 默认表单。移动端截图使用 Chromium 模拟手机视口。点击图片可查看原图。

| 中文登录页 | 英文登录页 |
| :---: | :---: |
| [![带语言切换入口的 Portal 中文登录表单](screenshots/login-zh-CN.png)](screenshots/login-zh-CN.png) | [![带 Register 链接的 Portal 英文登录表单](screenshots/login-en.png)](screenshots/login-en.png) |
| **注册页** | **移动端登录页 · 390 × 844** |
| [![Keycloakify 默认中文注册表单](screenshots/register-zh-CN.png)](screenshots/register-zh-CN.png) | [![模拟手机视口中的中文登录卡片](screenshots/login-mobile-zh-CN.png)](screenshots/login-mobile-zh-CN.png) |

## 跑起来

使用 Node.js 24、npm 11、OpenJDK 21、Maven 3.9，以及支持 Linux 容器的 Docker 和 Compose v2。Windows 可用 Docker Desktop 和 PowerShell 7。确认以下命令都能执行，尤其检查 Maven 显示的 Java 版本也是 21。

```sh
node -v
npm -v
java -version
javac -version
jar --version
mvn -version
docker compose version
docker info
```

如果 SDK 自带的本地 Keycloak 已占用 18080，请先在 PowerShell 执行 `$env:PORTAL_PORT="18081"`，或在 Bash 执行 `export PORTAL_PORT=18081`。下文访问地址也要改用 18081。

首次安装和构建需要访问 npm 公共仓库、Maven Central 与 quay.io。启动 Docker 后执行以下命令。

```sh
npm ci
npm run demo
docker compose logs -f keycloak
```

看到 Keycloak 启动完成的消息后按 Ctrl+C 退出日志跟踪，服务仍在后台运行。用无痕窗口打开 [本地账户中心](http://127.0.0.1:18080/realms/demo/account/)，如有提示，点击登录。请使用上述完整路径，根地址会进入管理界面。

1. 确认 Portal 登录卡片出现，试一下中文和英文切换。
2. 点“注册”，使用虚构信息，例如 `reader01` 和 `reader01@example.com`，自行设置仅用于本次测试的密码。示例没有内置用户和密钥，无需验证邮箱。
3. 注册成功进入账户中心后，打开一个全新浏览器会话，或先退出登录。先输错一次密码，检查提示，再用正确密码登录。看到个人信息即完成整条验证。
4. 运行 `npm run dev`，打开 Vite 输出的预览地址。将 `src/login/theme.css` 中 `.portal button` 的背景色从 `#1d4ed8` 改为 `#0f766e`，确认按钮变成青绿色，链接保持蓝色。
5. 按 Ctrl+C 停止 Vite，再执行 `npm run demo`。等待 Keycloak 就绪后，用新会话打开账户中心，确认实际登录页也已换色。容器重建后需要重新注册。

结束时在同一目录运行 `npm run stop`。示例未挂载数据库卷，移除容器后测试账号随之清空。镜像和本地构建缓存保留。

> 仅用于本机练习。端口绑定回环地址，演示 Realm 允许自助注册，使用 HTTP 和本地开发数据库。不要直接对外发布。请勿填写真实个人信息或复用日常密码。

## 只改样式，或分步骤构建

只预览 React 页面时，准备 Node.js 和 npm 即可。运行 `npm ci`、`npm run dev`，访问终端输出的地址。预览使用虚构上下文，禁止提交表单。真实登录、注册和语言切换请使用上面的容器。

```sh
# 类型检查和 Vite 静态构建
npm run build

# 包含上一步，再由 Keycloakify 调用 Maven 打包并校验
npm run build-keycloak-theme

# 使用已有 JAR 构建和启动服务
docker compose up --build -d
docker compose ps

# 只构建镜像时，也可单独运行
docker build --network=none -f docker/Dockerfile -t portal-keycloak:26.8.1-1.0.0 .
```

`npm run demo` 等价于先构建并校验 JAR，再运行 `docker compose up --build -d`。产物为 `dist_keycloak/portal-login-1.0.0-kc26.8.1.jar` 和同名 `.sha256`。Dockerfile 从主题根目录复制这一个 JAR，固定时间戳后执行 `kc.sh build`。Compose 只挂载演示 Realm JSON，启动优化后的镜像。

## 在哪里改

| 文件 | 用途 |
| --- | --- |
| `package.json`、`package-lock.json` | 固定 Keycloakify 11.16.5、React 18.3.1、TypeScript 5.9.3、Vite 7.3.8 等依赖 |
| `index.html`、`src/main.tsx` | 读取服务端上下文，开发模式才加载模拟数据 |
| `src/login/preview.ts` | 调整预览账号和页面状态 |
| `src/login/KcPage.tsx` | 分发认证页面，对普通登录和用户名优先流程统一过滤身份源 |
| `src/login/Login.tsx` | 密码表单、字段报错、注册、切换账号与语言 |
| `src/login/i18n.ts`、`src/login/theme.css` | 双语文案和卡片样式 |
| `vite.config.ts`、`tsconfig.json` | 主题名、输出版本和类型检查 |
| `scripts/check-jar.mjs` | 检查唯一 JAR、注册信息、模板及属性文件，生成摘要 |
| `docker/Dockerfile`、`.dockerignore` | 基于官方 Keycloak 26.8.1 镜像构建，限制复制范围 |
| `compose.yaml`、`docker/demo-realm.json` | 本地端口、启动选项和演示 Realm |

仅自定义 `login.ftl`，注册和其他步骤交给 Keycloakify 默认页面。示例定位于密码登录，未接入邮件服务、第三方身份源或通行密钥。若已有身份源，在目标 Client 的 `attributes` 合并 `"portal.showIdentityProviders": "true"` 才显示其入口。该开关只控制界面。

修改主题名时同步检查 Vite 配置、i18n、Realm JSON、JAR 校验脚本、Dockerfile 与 `.dockerignore`。已有 Realm 在启动导入时会被跳过，改了 JSON 后先运行 `npm run stop` 再启动。

## 常见问题

- **18080 被占用**。PowerShell 执行 `$env:PORTAL_PORT="18081"`，Bash 执行 `export PORTAL_PORT=18081`，再运行 `npm run demo`，访问地址也改用 18081。
- **Maven 下载失败**。先检查网络代理与 Maven 仓库访问权限。确认 `JAVA_HOME` 和 `PATH` 对应完整的 JDK 21。
- **找不到 JAR**。请在工程根目录运行 `npm run build-keycloak-theme`，成功后再执行 Docker 构建。不要从 `docker/` 子目录构建。
- **看不到表单**。等待容器启动，检查 `docker compose logs keycloak`，再用全新无痕窗口访问 demo 账户中心。已有 SSO 会话可能直接打开个人信息。
- **希望接入已有环境**。先在隔离环境将 JAR 放入 Keycloak 的 `providers/` 并重新构建，确认没有同名主题。在 Realm 的 Themes 中选择 `portal-login` 或单独配置客户端。保留原有的数据库、TLS、主机名和认证策略，不要导入演示 Realm。
