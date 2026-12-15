import { createRouter, createWebHistory } from "vue-router";
import { routes } from "vue-router/auto-routes";
import { useAuth } from "./auth/useAuth";
import { signIn } from "./auth/msal";

export const router = createRouter({
  history: createWebHistory(),
  routes
});

// Everything under /visits requires a signed-in MSAL account.
router.beforeEach(async (to) => {
  if (to.path.startsWith("/visits") && !useAuth().isAuthenticated.value) {
    await signIn();
    return false;
  }
});
