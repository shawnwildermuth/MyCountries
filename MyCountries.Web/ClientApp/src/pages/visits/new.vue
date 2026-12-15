<script setup lang="ts">
import { ref } from "vue";
import { useRouter } from "vue-router";
import { addVisit } from "../../api/client";
import VisitForm from "../../components/VisitForm.vue";
import { emptyVisitForm } from "../../schemas/visit";

const router = useRouter();
const form = ref(emptyVisitForm());
const busy = ref(false);
const errorMessage = ref("");

async function save() {
  busy.value = true;
  errorMessage.value = "";
  try {
    await addVisit(form.value);
    await router.push("/visits");
  } catch {
    errorMessage.value = "Failed to add new visit.";
  } finally {
    busy.value = false;
  }
}
</script>

<template>
  <div class="col-md-6 offset-md-3">
    <h1>New Visit</h1>
    <VisitForm v-model="form" :busy="busy" @save="save" @cancel="router.push('/visits')" />
    <div v-if="errorMessage" class="text-warning mt-2">{{ errorMessage }}</div>
  </div>
</template>
