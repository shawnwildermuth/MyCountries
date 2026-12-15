import type { Page, Route } from "@playwright/test";

export type FakeVisit = {
  id: number;
  city: string;
  country: string;
  visitDate: string;
  forWork: boolean;
  forFun: boolean;
  firstVisit: boolean;
  notes: string | null;
  duration: number;
};

export const user = "tester@example.com";
export const shareId = "3f2b8c1e-5a4d-4e2b-9c7a-1d0e6f8a9b12";

export const seedVisit = (overrides: Partial<FakeVisit> = {}): FakeVisit => ({
  id: 1,
  city: "Paris",
  country: "France",
  visitDate: "2014-06-04T00:00:00",
  forWork: false,
  forFun: true,
  firstVisit: true,
  notes: "Start of our trip",
  duration: 31,
  ...overrides
});

/** In-memory stand-in for the ASP.NET API so the SPA can be tested without Entra ID or SQL Server. */
export async function mockApi(page: Page, initial: FakeVisit[] = [seedVisit()]) {
  const visits = [...initial];
  let nextId = Math.max(0, ...visits.map((v) => v.id)) + 1;
  const requests: { method: string; path: string; auth: string | undefined; body?: unknown }[] = [];

  const json = (route: Route, body: unknown, status = 200) =>
    route.fulfill({ status, contentType: "application/json", body: JSON.stringify(body) });

  // Match only real API calls; a glob like **/api/** would also catch Vite's /src/api/client.ts module.
  await page.route((url) => url.pathname.startsWith("/api/"), async (route) => {
    const req = route.request();
    const path = new URL(req.url()).pathname;
    const method = req.method();
    const body = req.postData() ? JSON.parse(req.postData()!) : undefined;
    requests.push({ method, path, auth: req.headers()["authorization"], body });

    if (path === "/api/countries") { return json(route, ["France", "Italy", "United Kingdom"]); }
    if (path === "/api/visits/latest") { return json(route, visits.slice(0, 5)); }

    if (path === "/api/share" && method === "POST") { return json(route, { shareId }); }
    if (path === `/api/shared/${shareId}`) { return json(route, visits); }

    const match = path.match(/^\/api\/visits\/(\d+)$/);
    if (path === "/api/visits" && method === "GET") { return json(route, visits); }
    if (path === "/api/visits" && method === "POST") {
      const created = { ...seedVisit(), ...body, id: nextId++ };
      visits.push(created);
      return json(route, created, 201);
    }
    if (match) {
      const index = visits.findIndex((v) => v.id === Number(match[1]));
      if (index < 0) { return route.fulfill({ status: 404 }); }
      if (method === "GET") { return json(route, visits[index]); }
      if (method === "PUT") { visits[index] = { ...visits[index]!, ...body }; return json(route, visits[index]); }
      if (method === "DELETE") { visits.splice(index, 1); return route.fulfill({ status: 200 }); }
    }
    return route.fulfill({ status: 404 });
  });

  return { visits, requests };
}

/** Pretends the user already signed in (see the e2e mode in src/auth/msal.ts). */
export async function signedIn(page: Page) {
  await page.addInitScript((u) => sessionStorage.setItem("e2e-user", u), user);
}
