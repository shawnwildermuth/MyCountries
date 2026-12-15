import { describe, expect, it } from "vitest";
import { emptyVisitForm, visitFormSchema, visitSchema } from "./visit";

describe("visitFormSchema", () => {
  const valid = { ...emptyVisitForm(), city: "Paris", country: "France", visitDate: "2014-06-04" };

  it("accepts a valid form", () => {
    expect(visitFormSchema.safeParse(valid).success).toBe(true);
  });

  it("rejects a city shorter than three characters", () => {
    const result = visitFormSchema.safeParse({ ...valid, city: "Pa" });
    expect(result.success).toBe(false);
    expect(result.error?.issues[0]?.path).toEqual(["city"]);
  });

  it("rejects an empty country", () => {
    expect(visitFormSchema.safeParse({ ...valid, country: "" }).success).toBe(false);
  });

  it("rejects a date that is not yyyy-mm-dd", () => {
    expect(visitFormSchema.safeParse({ ...valid, visitDate: "06/04/2014" }).success).toBe(false);
  });

  it("rejects notes longer than 1024 characters", () => {
    expect(visitFormSchema.safeParse({ ...valid, notes: "x".repeat(1025) }).success).toBe(false);
  });
});

describe("visitSchema", () => {
  it("parses an API visit with null notes", () => {
    const visit = {
      id: 1, city: "Paris", country: "France", visitDate: "2014-06-04T00:00:00",
      forWork: false, forFun: true, firstVisit: true, notes: null, duration: 31
    };
    expect(visitSchema.parse(visit).id).toBe(1);
  });

  it("rejects a response missing required fields", () => {
    expect(visitSchema.safeParse({ id: 1 }).success).toBe(false);
  });
});
