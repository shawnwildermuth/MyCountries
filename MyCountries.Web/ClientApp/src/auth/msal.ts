import {
  PublicClientApplication,
  InteractionRequiredAuthError,
  type AccountInfo
} from "@azure/msal-browser";

const apiScopes = [import.meta.env.VITE_API_SCOPE];

// Test mode (`vite --mode e2e`): Playwright cannot sign in to Entra ID, so MSAL is replaced by a
// fake account kept in sessionStorage. It is dead code in normal builds.
const isE2E = import.meta.env.VITE_E2E === "true";
const e2eKey = "e2e-user";
const e2eAccount = (): AccountInfo | null => {
  const username = sessionStorage.getItem(e2eKey);
  return username
    ? ({ username, name: username, homeAccountId: username, localAccountId: username, environment: "e2e", tenantId: "e2e" } as AccountInfo)
    : null;
};

let _msal: PublicClientApplication | undefined;

function getMsal(): PublicClientApplication {
  _msal ??= new PublicClientApplication({
    auth: {
      clientId: import.meta.env.VITE_AAD_CLIENT_ID,
      authority: import.meta.env.VITE_AAD_AUTHORITY ?? "https://login.microsoftonline.com/common",
      redirectUri: window.location.origin
    },
    cache: { cacheLocation: "sessionStorage" }
  });
  return _msal;
}

export async function initializeAuth(): Promise<void> {
  if (isE2E) { return; }

  const msal = getMsal();
  await msal.initialize();
  const result = await msal.handleRedirectPromise();
  const account = result?.account ?? msal.getAllAccounts()[0];
  if (account) { msal.setActiveAccount(account); }
}

export function getAccount(): AccountInfo | null {
  return isE2E ? e2eAccount() : getMsal().getActiveAccount();
}

export async function signIn(): Promise<void> {
  if (isE2E) {
    sessionStorage.setItem(e2eKey, "tester@example.com");
    window.location.reload();
    return;
  }
  await getMsal().loginRedirect({ scopes: apiScopes });
}

export async function signOut(): Promise<void> {
  if (isE2E) {
    sessionStorage.removeItem(e2eKey);
    window.location.assign("/");
    return;
  }
  await getMsal().logoutRedirect({ account: getAccount() });
}

/** Silently acquires an API access token, falling back to an interactive redirect. */
export async function getAccessToken(): Promise<string | null> {
  if (isE2E) { return e2eAccount() ? "e2e-token" : null; }

  const account = getAccount();
  if (!account) { return null; }

  try {
    const result = await getMsal().acquireTokenSilent({ scopes: apiScopes, account });
    return result.accessToken;
  } catch (err) {
    if (err instanceof InteractionRequiredAuthError) {
      await getMsal().acquireTokenRedirect({ scopes: apiScopes, account });
    }
    return null;
  }
}
