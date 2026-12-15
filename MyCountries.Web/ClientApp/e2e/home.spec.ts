import { expect, test } from "@playwright/test";
import { mockApi, seedVisit } from "./fakeApi";

test.describe("home page", () => {
  test("anonymous visitors see the latest visits and a sign-in button", async ({ page }) => {
    await mockApi(page, [seedVisit({ city: "Rome", country: "Italy" })]);
    await page.goto("/");

    await expect(page.getByRole("heading", { name: "Welcome to MyCountries.io" })).toBeVisible();
    await expect(page.getByText("Rome, Italy")).toBeVisible();
    await expect(page.getByRole("button", { name: "Get Started" })).toBeVisible();
    await expect(page.getByRole("link", { name: "My Visits" })).toHaveCount(0);
  });

  test("signing in shows the user and the My Visits link", async ({ page }) => {
    await mockApi(page);
    await page.goto("/");
    await page.getByRole("button", { name: "Sign in" }).click();

    await expect(page.getByText("tester@example.com")).toBeVisible();
    await expect(page.getByRole("link", { name: "My Visits" }).first()).toBeVisible();
  });

  test("signing out returns to the anonymous state", async ({ page }) => {
    await mockApi(page);
    await page.goto("/");
    await page.getByRole("button", { name: "Sign in" }).click();
    await page.getByRole("button", { name: "Sign out" }).click();

    await expect(page.getByRole("button", { name: "Sign in" })).toBeVisible();
  });
});
