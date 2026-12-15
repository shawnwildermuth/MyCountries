import { computed, ref } from "vue";
import { getAccount, signIn, signOut } from "./msal";

const account = ref(getAccount());

export function useAuth() {
  return {
    account,
    isAuthenticated: computed(() => account.value !== null),
    userName: computed(() => account.value?.username ?? ""),
    refresh: () => { account.value = getAccount(); },
    signIn,
    signOut
  };
}
