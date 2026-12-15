<script setup lang="ts">
import { useAuth } from "./auth/useAuth";

const { isAuthenticated, userName, signIn, signOut } = useAuth();
</script>

<template>
  <nav class="navbar navbar-expand navbar-dark bg-dark">
    <div class="container">
      <RouterLink class="navbar-brand" to="/">MyCountries.io</RouterLink>
      <ul class="navbar-nav me-auto">
        <li v-if="isAuthenticated" class="nav-item">
          <RouterLink class="nav-link" to="/visits">My Visits</RouterLink>
        </li>
      </ul>
      <div class="d-flex align-items-center text-light">
        <template v-if="isAuthenticated">
          <span class="me-3">{{ userName }}</span>
          <button class="btn btn-outline-light btn-sm" @click="signOut()">Sign out</button>
        </template>
        <button v-else class="btn btn-success btn-sm" @click="signIn()">Sign in</button>
      </div>
    </div>
  </nav>

  <main class="container py-4">
    <RouterView />
  </main>
</template>
