<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import { getCountries } from "../api/client";
import { visitFormSchema, type VisitForm } from "../schemas/visit";

const model = defineModel<VisitForm>({ required: true });
defineProps<{ busy?: boolean }>();
const emit = defineEmits<{ save: []; cancel: [] }>();

const countries = ref<string[]>([]);
const submitted = ref(false);

const errors = computed(() => {
  const result = visitFormSchema.safeParse(model.value);
  const map: Record<string, string> = {};
  if (!result.success) {
    for (const issue of result.error.issues) { map[String(issue.path[0])] ??= issue.message; }
  }
  return map;
});

const notes = computed({
  get: () => model.value.notes ?? "",
  set: (v: string) => { model.value.notes = v === "" ? null : v; }
});

onMounted(async () => { countries.value = await getCountries(); });

function submit() {
  submitted.value = true;
  if (Object.keys(errors.value).length === 0) { emit("save"); }
}
</script>

<template>
  <form novalidate @submit.prevent="submit">
    <div class="mb-3">
      <label for="city" class="form-label">City</label>
      <input id="city" v-model="model.city" class="form-control" />
      <div v-if="submitted && errors.city" class="text-danger">{{ errors.city }}</div>
    </div>

    <div class="mb-3">
      <label for="country" class="form-label">Country</label>
      <select id="country" v-model="model.country" class="form-select">
        <option value="" disabled>Select a country…</option>
        <option v-for="c in countries" :key="c" :value="c">{{ c }}</option>
      </select>
      <div v-if="submitted && errors.country" class="text-danger">{{ errors.country }}</div>
    </div>

    <div class="mb-3">
      <label for="visitDate" class="form-label">Visit Date</label>
      <input id="visitDate" v-model="model.visitDate" type="date" class="form-control" />
      <div v-if="submitted && errors.visitDate" class="text-danger">{{ errors.visitDate }}</div>
    </div>

    <div class="form-check">
      <input id="forWork" v-model="model.forWork" type="checkbox" class="form-check-input" />
      <label for="forWork" class="form-check-label">For Business?</label>
    </div>
    <div class="form-check">
      <input id="forFun" v-model="model.forFun" type="checkbox" class="form-check-input" />
      <label for="forFun" class="form-check-label">For Pleasure?</label>
    </div>
    <div class="form-check mb-3">
      <input id="firstVisit" v-model="model.firstVisit" type="checkbox" class="form-check-input" />
      <label for="firstVisit" class="form-check-label">First Trip?</label>
    </div>

    <div class="mb-3">
      <label for="notes" class="form-label">Notes</label>
      <textarea id="notes" v-model="notes" class="form-control" rows="4" />
      <div v-if="submitted && errors.notes" class="text-danger">{{ errors.notes }}</div>
    </div>

    <button type="submit" class="btn btn-success me-2" :disabled="busy">Save</button>
    <button type="button" class="btn btn-warning" @click="emit('cancel')">Cancel</button>
    <div v-if="busy" class="text-primary mt-2">Saving…</div>
  </form>
</template>
