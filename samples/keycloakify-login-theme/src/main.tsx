import { createRoot } from "react-dom/client";
import type { KcContext } from "keycloakify/login/KcContext";
import KcPage from "./login/KcPage";

async function render() {
  let ctx = (window as Window & { kcContext?: KcContext }).kcContext;
  if (!ctx && import.meta.env.DEV) {
    const { preview } = await import("./login/preview");
    ctx = preview();
    document.addEventListener("submit", e => e.preventDefault());
  }
  if (ctx) createRoot(document.getElementById("root")!).render(<KcPage ctx={ctx} />);
}
void render();
