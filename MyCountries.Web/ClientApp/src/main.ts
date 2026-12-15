import { createApp } from "vue";
import "bootstrap/dist/css/bootstrap.min.css";
import "./style.css";
import App from "./App.vue";
import { router } from "./router";
import { initializeAuth } from "./auth/msal";
import { useAuth } from "./auth/useAuth";

await initializeAuth();
useAuth().refresh();

createApp(App).use(router).mount("#app");
