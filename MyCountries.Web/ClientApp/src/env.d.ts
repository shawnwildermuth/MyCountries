/// <reference types="vite/client" />
/// <reference types="vue-router/auto" />

type ImportMetaEnv = {
  readonly VITE_AAD_CLIENT_ID: string;
  readonly VITE_AAD_AUTHORITY: string;
  readonly VITE_API_SCOPE: string;
  readonly VITE_E2E?: string;
};
