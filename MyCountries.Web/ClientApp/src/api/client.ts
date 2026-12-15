import { z } from "zod";
import { getAccessToken } from "../auth/msal";
import { visitListSchema, visitSchema, type Visit, type VisitForm } from "../schemas/visit";

async function request(path: string, init: RequestInit = {}, auth = true): Promise<Response> {
  const headers = new Headers(init.headers);
  if (init.body) { headers.set("Content-Type", "application/json"); }

  if (auth) {
    const token = await getAccessToken();
    if (token) { headers.set("Authorization", `Bearer ${token}`); }
  }

  const response = await fetch(path, { ...init, headers });
  if (!response.ok) { throw new Error(`Request failed (${response.status})`); }
  return response;
}

export const getCountries = async (): Promise<string[]> =>
  z.array(z.string()).parse(await (await request("/api/countries", {}, false)).json());

export const getLatestVisits = async (): Promise<Visit[]> =>
  visitListSchema.parse(await (await request("/api/visits/latest", {}, false)).json());

export const getMyVisits = async (): Promise<Visit[]> =>
  visitListSchema.parse(await (await request("/api/visits")).json());

/** Creates the public share link on first use and returns its ID. */
export const createShareLink = async (): Promise<string> =>
  z.object({ shareId: z.string() }).parse(await (await request("/api/share", { method: "POST" })).json()).shareId;

export const getSharedVisits = async (shareId: string): Promise<Visit[]> =>
  visitListSchema.parse(await (await request(`/api/shared/${encodeURIComponent(shareId)}`, {}, false)).json());

export const getVisit = async (id: number): Promise<Visit> =>
  visitSchema.parse(await (await request(`/api/visits/${id}`)).json());

export const addVisit = async (form: VisitForm): Promise<Visit> =>
  visitSchema.parse(await (await request("/api/visits", { method: "POST", body: JSON.stringify(form) })).json());

export const updateVisit = async (id: number, form: VisitForm): Promise<Visit> =>
  visitSchema.parse(await (await request(`/api/visits/${id}`, { method: "PUT", body: JSON.stringify(form) })).json());

export const deleteVisit = async (id: number): Promise<void> => {
  await request(`/api/visits/${id}`, { method: "DELETE" });
};
