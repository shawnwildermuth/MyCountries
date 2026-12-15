<script setup lang="ts">
import { onMounted, ref } from "vue";
import { createShareLink, deleteVisit, getMyVisits } from "../../api/client";
import VisitCard from "../../components/VisitCard.vue";
import type { Visit } from "../../schemas/visit";

const visits = ref<Visit[]>([]);
const busy = ref(true);
const errorMessage = ref("");

onMounted(async () => {
  try { visits.value = await getMyVisits(); }
  catch { errorMessage.value = "Failed to load your visits."; }
  finally { busy.value = false; }
});

const shareUrl = ref("");

async function share() {
  errorMessage.value = "";
  try {
    shareUrl.value = `${window.location.origin}/shared/${await createShareLink()}`;
  } catch {
    errorMessage.value = "Failed to create a share link.";
  }
}

async function remove(id: number) {
  if (!confirm("Are you sure you want to delete this visit?")) { return; }
  busy.value = true;
  errorMessage.value = "";
  try {
    await deleteVisit(id);
    visits.value = visits.value.filter((v) => v.id !== id);
  } catch {
    errorMessage.value = "Failed to delete the visit.";
  } finally {
    busy.value = false;
  }
}
</script>

<template>
  <h1>My Visits</h1>
  <RouterLink to="/visits/new" class="btn btn-primary mb-3 me-2">New Visit</RouterLink>
  <button class="btn btn-outline-secondary mb-3" @click="share">Share</button>
  <div v-if="shareUrl" class="alert alert-info">
    Anyone with this link can see your visits, including notes:
    <a :href="shareUrl">{{ shareUrl }}</a>
  </div>
  <div v-if="busy" class="text-primary">Loading…</div>
  <div v-if="errorMessage" class="text-warning">{{ errorMessage }}</div>
  <div class="row g-3">
    <div v-for="v in visits" :key="v.id" class="col-lg-3 col-md-4 col-sm-6">
      <VisitCard :visit="v" editable @delete="remove" />
    </div>
  </div>
</template>
