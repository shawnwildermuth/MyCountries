import { expect, test } from "@playwright/test";
import { mockApi, seedVisit, signedIn } from "./fakeApi";

test.describe("my visits (signed in)", () => {
  test.beforeEach(async ({ page }) => { await signedIn(page); });

  test("lists my visits and sends the access token", async ({ page }) => {
    const api = await mockApi(page);
    await page.goto("/visits");

    await expect(page.getByText("Paris, France")).toBeVisible();
    const call = api.requests.find((r) => r.path === "/api/visits" && r.method === "GET");
    expect(call?.auth).toBe("Bearer e2e-token");
  });

  test("adds a new visit", async ({ page }) => {
    const api = await mockApi(page, []);
    await page.goto("/visits/new");

    await page.getByLabel("City").fill("Rome");
    await page.getByLabel("Country").selectOption("Italy");
    await page.getByLabel("Visit Date").fill("2020-05-01");
    await page.getByLabel("For Business?").check();
    await page.getByRole("button", { name: "Save" }).click();

    await expect(page).toHaveURL(/\/visits$/);
    await expect(page.getByText("Rome, Italy")).toBeVisible();
    expect(api.requests.find((r) => r.method === "POST")?.body).toMatchObject({
      city: "Rome", country: "Italy", visitDate: "2020-05-01", forWork: true
    });
  });

  test("shows validation errors and does not post an invalid visit", async ({ page }) => {
    const api = await mockApi(page, []);
    await page.goto("/visits/new");

    await page.getByLabel("City").fill("Ro");
    await page.getByRole("button", { name: "Save" }).click();

    await expect(page.getByText("Minimum length is three characters")).toBeVisible();
    await expect(page.getByText("Country is required")).toBeVisible();
    expect(api.requests.some((r) => r.method === "POST")).toBe(false);
  });

  test("edits an existing visit", async ({ page }) => {
    const api = await mockApi(page, [seedVisit({ id: 5 })]);
    await page.goto("/visits");
    await page.getByRole("link", { name: "Edit" }).click();

    await expect(page).toHaveURL(/\/visits\/5$/);
    await expect(page.getByLabel("City")).toHaveValue("Paris");
    await page.getByLabel("City").fill("Lyon");
    await page.getByRole("button", { name: "Save" }).click();

    await expect(page).toHaveURL(/\/visits$/);
    await expect(page.getByText("Lyon, France")).toBeVisible();
    expect(api.requests.find((r) => r.method === "PUT")?.body).toMatchObject({ city: "Lyon" });
  });

  test("deletes a visit after confirming", async ({ page }) => {
    await mockApi(page);
    page.on("dialog", (dialog) => dialog.accept());
    await page.goto("/visits");
    await page.getByRole("button", { name: "Delete" }).click();

    await expect(page.getByText("Paris, France")).toHaveCount(0);
  });

  test("keeps the visit when the delete confirmation is dismissed", async ({ page }) => {
    await mockApi(page);
    page.on("dialog", (dialog) => dialog.dismiss());
    await page.goto("/visits");
    await page.getByRole("button", { name: "Delete" }).click();

    await expect(page.getByText("Paris, France")).toBeVisible();
  });
});
