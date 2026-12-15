import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

vi.mock("../auth/msal", () => ({ getAccessToken: vi.fn().mockResolvedValue("tok") }));

import { addVisit, deleteVisit, getLatestVisits, getMyVisits } from "./client";
import { emptyVisitForm } from "../schemas/visit";

const apiVisit = {
  id: 1, city: "Paris", country: "France", visitDate: "2014-06-04T00:00:00",
  forWork: false, forFun: true, firstVisit: false, notes: null, duration: 0
};

const json = (body: unknown, status = 200) =>
  new Response(JSON.stringify(body), { status, headers: { "Content-Type": "application/json" } });

describe("api client", () => {
  const fetchMock = vi.fn();

  beforeEach(() => { vi.stubGlobal("fetch", fetchMock); });
  afterEach(() => { fetchMock.mockReset(); vi.unstubAllGlobals(); });

  const lastHeaders = () => fetchMock.mock.calls[0]![1].headers as Headers;

  it("sends the bearer token for authenticated calls", async () => {
    fetchMock.mockResolvedValue(json([apiVisit]));
    const visits = await getMyVisits();
    expect(visits).toHaveLength(1);
    expect(lastHeaders().get("Authorization")).toBe("Bearer tok");
  });

  it("does not send a token for anonymous calls", async () => {
    fetchMock.mockResolvedValue(json([apiVisit]));
    await getLatestVisits();
    expect(lastHeaders().get("Authorization")).toBeNull();
  });

  it("posts the form as JSON", async () => {
    fetchMock.mockResolvedValue(json(apiVisit, 201));
    await addVisit({ ...emptyVisitForm(), city: "Paris", country: "France", visitDate: "2014-06-04" });
    const [url, init] = fetchMock.mock.calls[0]!;
    expect(url).toBe("/api/visits");
    expect(init.method).toBe("POST");
    expect(JSON.parse(init.body).city).toBe("Paris");
  });

  it("throws when the response is not ok", async () => {
    fetchMock.mockResolvedValue(new Response(null, { status: 403 }));
    await expect(deleteVisit(1)).rejects.toThrow("403");
  });

  it("throws when the response fails schema validation", async () => {
    fetchMock.mockResolvedValue(json([{ id: "not-a-number" }]));
    await expect(getMyVisits()).rejects.toThrow();
  });
});
