<script setup lang="ts">
import { computed } from "vue";
import type { Visit } from "../schemas/visit";

const props = defineProps<{ visit: Visit; editable?: boolean }>();
const emit = defineEmits<{ delete: [id: number] }>();

const visitType = computed(() => {
  const { forFun, forWork } = props.visit;
  if (forFun && forWork) { return "For business and pleasure"; }
  if (forFun) { return "For pleasure"; }
  if (forWork) { return "For business"; }
  return "Unknown visit type";
});

const flagUrl = computed(() => `/img/flags/${props.visit.country.replaceAll(" ", "_")}.png`);
const visitDate = computed(() => new Date(props.visit.visitDate).toLocaleDateString());
</script>

<template>
  <div class="card visit-card h-100">
    <img :src="flagUrl" :alt="visit.country" class="card-img-top" />
    <div class="card-body">
      <h5 class="card-title">{{ visit.city }}, {{ visit.country }}</h5>
      <div>{{ visitDate }}</div>
      <div>{{ visitType }}</div>
      <div v-if="visit.notes">{{ visit.notes }}</div>
    </div>
    <div v-if="editable" class="card-footer">
      <RouterLink :to="`/visits/${visit.id}`" class="btn btn-info btn-sm me-2">Edit</RouterLink>
      <button class="btn btn-danger btn-sm" @click="emit('delete', visit.id)">Delete</button>
    </div>
  </div>
</template>
