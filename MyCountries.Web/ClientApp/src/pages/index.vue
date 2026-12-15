<script setup lang="ts">
import { onMounted, ref } from "vue";
import { getLatestVisits } from "../api/client";
import VisitCard from "../components/VisitCard.vue";
import { useAuth } from "../auth/useAuth";
import type { Visit } from "../schemas/visit";

const { isAuthenticated, signIn } = useAuth();
const visits = ref<Visit[]>([]);
const errorMessage = ref("");

onMounted(async () => {
  try { visits.value = await getLatestVisits(); }
  catch { errorMessage.value = "Failed to load the latest visits."; }
});
</script>

<template>
  <div class="p-4 mb-4 bg-light rounded">
    <h2>Welcome to MyCountries.io</h2>
    <p class="lead">
      Display the countries you've visited in the world, and share them with your friends. This sample now runs on
      .NET 10 Minimal APIs with a Vue front end, and signs in with Microsoft Entra ID using MSAL.
    </p>
    <p>
      The code is open source on
      <a href="https://github.com/shawnwildermuth/MyCountries">GitHub</a>.
    </p>
    <RouterLink v-if="isAuthenticated" to="/visits" class="btn btn-success btn-lg">My Visits</RouterLink>
    <button v-else class="btn btn-success btn-lg" @click="signIn()">Get Started</button>
  </div>

  <h3>Latest visits</h3>
  <div v-if="errorMessage" class="text-warning">{{ errorMessage }}</div>
  <div class="row g-3">
    <div v-for="v in visits" :key="v.id" class="col-lg-3 col-md-4 col-sm-6">
      <VisitCard :visit="v" />
    </div>
  </div>
</template>
