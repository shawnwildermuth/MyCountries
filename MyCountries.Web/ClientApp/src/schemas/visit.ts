import { z } from "zod";

export const visitSchema = z.object({
  id: z.number(),
  city: z.string(),
  country: z.string(),
  visitDate: z.string(),
  forWork: z.boolean(),
  forFun: z.boolean(),
  firstVisit: z.boolean(),
  notes: z.string().nullable(),
  duration: z.number()
});

export const visitListSchema = z.array(visitSchema);

/** Form/request shape; mirrors the server's VisitRequest + FluentValidation rules. */
export const visitFormSchema = z.object({
  city: z.string().min(3, "Minimum length is three characters").max(128),
  country: z.string().min(1, "Country is required"),
  visitDate: z.string().regex(/^\d{4}-\d{2}-\d{2}$/, "Visit date is required"),
  forWork: z.boolean(),
  forFun: z.boolean(),
  firstVisit: z.boolean(),
  notes: z.string().max(1024, "Cannot be longer than 1024 characters").nullable(),
  duration: z.number().int().min(0)
});

export type Visit = z.infer<typeof visitSchema>;
export type VisitForm = z.infer<typeof visitFormSchema>;

export const emptyVisitForm = (): VisitForm => ({
  city: "",
  country: "",
  visitDate: "",
  forWork: false,
  forFun: true,
  firstVisit: false,
  notes: null,
  duration: 0
});
