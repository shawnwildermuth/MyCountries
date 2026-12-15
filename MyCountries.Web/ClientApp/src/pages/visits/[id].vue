<script setup lang="ts">
import { onMounted, ref } from "vue";
import { useRoute, useRouter } from "vue-router";
import { getVisit, updateVisit } from "../../api/client";
import VisitForm from "../../components/VisitForm.vue";
import type { VisitForm as VisitFormModel } from "../../schemas/visit";

const route = useRoute();
const router = useRouter();
const id = Number((route.params as { id: string }).id);

const form = ref<VisitFormModel | null>(null);
const busy = ref(true);
const errorMessage = ref("");

onMounted(async () => {
  try {
    const { id: _id, ...rest } = await getVisit(id);
    form.value = { ...rest, visitDate: rest.visitDate.slice(0, 10) };
  } catch {
    await router.replace("/visits");
  } finally {
    busy.value = false;
  }
});

async function save() {
  if (!form.value) { return; }
  busy.value = true;
  errorMessage.value = "";
  try {
    await updateVisit(id, form.value);
    await router.push("/visits");
  } catch {
    errorMessage.value = "Failed to update the visit.";
  } finally {
    busy.value = false;
  }
}
</script>

<template>
  <div class="col-md-6 offset-md-3">
    <h1>Edit Visit</h1>
    <VisitForm v-if="form" v-model="form" :busy="busy" @save="save" @cancel="router.push('/visits')" />
    <div v-else-if="busy" class="text-primary">Loading…</div>
    <div v-if="errorMessage" class="text-warning mt-2">{{ errorMessage }}</div>
  </div>
</template>
