<script setup lang="ts">
import { onMounted, ref } from "vue";
import { useRoute } from "vue-router";
import { getSharedVisits } from "../../api/client";
import VisitCard from "../../components/VisitCard.vue";
import type { Visit } from "../../schemas/visit";

const route = useRoute();
const visits = ref<Visit[]>([]);
const busy = ref(true);
const errorMessage = ref("");

onMounted(async () => {
  try {
    visits.value = await getSharedVisits((route.params as { shareId: string }).shareId);
  } catch {
    errorMessage.value = "This shared page could not be found.";
  } finally {
    busy.value = false;
  }
});
</script>

<template>
  <h1>Shared Visits</h1>
  <div v-if="busy" class="text-primary">Loading…</div>
  <div v-if="errorMessage" class="text-warning">{{ errorMessage }}</div>
  <div class="row g-3">
    <div v-for="v in visits" :key="v.id" class="col-lg-3 col-md-4 col-sm-6">
      <VisitCard :visit="v" />
    </div>
  </div>
</template>
