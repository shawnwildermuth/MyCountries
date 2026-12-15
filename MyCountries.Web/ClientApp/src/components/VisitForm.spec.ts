import { beforeEach, describe, expect, it, vi } from "vitest";
import { flushPromises, mount } from "@vue/test-utils";

vi.mock("../api/client", () => ({ getCountries: vi.fn().mockResolvedValue(["France", "Italy"]) }));

import VisitForm from "./VisitForm.vue";
import { emptyVisitForm, type VisitForm as VisitFormModel } from "../schemas/visit";

function mountForm(initial: VisitFormModel) {
  return mount(VisitForm, {
    props: {
      modelValue: initial,
      "onUpdate:modelValue": (v: VisitFormModel) => wrapper.setProps({ modelValue: v })
    }
  });
}

let wrapper: ReturnType<typeof mountForm>;

describe("VisitForm", () => {
  beforeEach(() => { wrapper = mountForm(emptyVisitForm()); });

  it("loads countries into the select", async () => {
    await flushPromises();
    expect(wrapper.findAll("option").map((o) => o.text())).toContain("France");
  });

  it("shows validation errors and does not emit save when invalid", async () => {
    await wrapper.get("form").trigger("submit");
    expect(wrapper.text()).toContain("Minimum length is three characters");
    expect(wrapper.text()).toContain("Country is required");
    expect(wrapper.emitted("save")).toBeUndefined();
  });

  it("emits save when the form is valid", async () => {
    await flushPromises();
    await wrapper.get("#city").setValue("Paris");
    await wrapper.get("#country").setValue("France");
    await wrapper.get("#visitDate").setValue("2014-06-04");
    await wrapper.get("form").trigger("submit");
    expect(wrapper.emitted("save")).toHaveLength(1);
  });

  it("emits cancel", async () => {
    await wrapper.get("button[type=button]").trigger("click");
    expect(wrapper.emitted("cancel")).toHaveLength(1);
  });
});
