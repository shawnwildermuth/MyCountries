import { expect, test } from "@playwright/test";
import { mockApi, shareId, signedIn } from "./fakeApi";

test("creating a share link shows the public URL", async ({ page }) => {
  await signedIn(page);
  await mockApi(page);
  await page.goto("/visits");
  await page.getByRole("button", { name: "Share" }).click();

  await expect(page.getByRole("link", { name: new RegExp(`/shared/${shareId}`) })).toBeVisible();
});

test("anonymous visitors can view a shared page without a token", async ({ page }) => {
  const api = await mockApi(page);
  await page.goto(`/shared/${shareId}`);

  await expect(page.getByText("Paris, France")).toBeVisible();
  await expect(page.getByRole("button", { name: "Delete" })).toHaveCount(0);
  expect(api.requests.find((r) => r.path === `/api/shared/${shareId}`)?.auth).toBeUndefined();
});

test("an unknown share link says it was not found", async ({ page }) => {
  await mockApi(page);
  await page.goto("/shared/00000000-0000-0000-0000-000000000000");

  await expect(page.getByText("This shared page could not be found.")).toBeVisible();
});

test("an unknown route shows the not-found page", async ({ page }) => {
  await mockApi(page);
  await page.goto("/no/such/page");

  await expect(page.getByRole("heading", { name: "Page not found" })).toBeVisible();
});
