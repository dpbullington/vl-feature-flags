<template>
  <v-app>
    <!-- Top application bar -->
    <v-app-bar color="primary" elevation="2">
      <v-app-bar-title>
        <v-icon icon="mdi-flag-variant" class="mr-2" />
        Feature Flags
      </v-app-bar-title>
      <template #append>
        <v-btn
          icon="mdi-open-in-new"
          href="/openapi/v1.json"
          target="_blank"
          title="OpenAPI spec"
        />
      </template>
    </v-app-bar>

    <!-- Main content -->
    <v-main>
      <v-container fluid class="pa-6">
        <router-view />
      </v-container>
    </v-main>

    <!-- Global snackbar for success / error toasts -->
    <v-snackbar
      v-model="snackbar.show"
      :color="snackbar.color"
      :timeout="3500"
      location="bottom right"
    >
      <v-icon :icon="snackbar.icon" class="mr-2" />
      {{ snackbar.text }}
    </v-snackbar>
  </v-app>
</template>

<script setup>
import { useSnackbarStore } from './stores/snackbarStore.js'
import { storeToRefs } from 'pinia'

const snackbar = useSnackbarStore()
</script>
