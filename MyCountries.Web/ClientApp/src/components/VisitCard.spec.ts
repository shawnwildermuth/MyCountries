import { describe, expect, it } from "vitest";
import { mount } from "@vue/test-utils";
import VisitCard from "./VisitCard.vue";
import type { Visit } from "../schemas/visit";

const visit: Visit = {
  id: 7, city: "Paris", country: "United Kingdom", visitDate: "2014-06-04T00:00:00",
  forWork: true, forFun: true, firstVisit: false, notes: "Nice trip", duration: 3
};

const stubs = { RouterLink: { template: "<a><slot /></a>" } };

describe("VisitCard", () => {
  it("shows the location, notes and visit type", () => {
    const wrapper = mount(VisitCard, { props: { visit }, global: { stubs } });
    expect(wrapper.text()).toContain("Paris, United Kingdom");
    expect(wrapper.text()).toContain("Nice trip");
    expect(wrapper.text()).toContain("For business and pleasure");
  });

  it("builds the flag image path with underscores", () => {
    const wrapper = mount(VisitCard, { props: { visit }, global: { stubs } });
    expect(wrapper.get("img").attributes("src")).toBe("/img/flags/United_Kingdom.png");
  });

  it("hides edit and delete unless editable", () => {
    const wrapper = mount(VisitCard, { props: { visit }, global: { stubs } });
    expect(wrapper.find("button").exists()).toBe(false);
  });

  it("emits delete with the visit id", async () => {
    const wrapper = mount(VisitCard, { props: { visit, editable: true }, global: { stubs } });
    await wrapper.get("button").trigger("click");
    expect(wrapper.emitted("delete")).toEqual([[7]]);
  });
});
