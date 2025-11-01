      <!-- trainingplans -->
<template>
  <div>
    <LogoutButton />
    <BackButton class="mt-4 ml-4 mr-10" />
    <ToDashboardButton />
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-3xl font-bold mb-2">Trainingplans List</h1>

      <NuxtLink to="/addTrainingplans">
        <UButton color="primary" class="mb-4">Add Trainingplans</UButton>
      </NuxtLink>

      <input
        v-model="searchQuery"
        type="text"
        placeholder="Search training plan by name"
        class="w-full border border-gray-300 rounded px-3 py-2 mb-4"/>

      <TrainingplansList :search="searchQuery" title="Trainingplans page" />
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import LogoutButton from '~/components/LogoutButton.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import TrainingplansList from '~/components/TrainingplansList.vue'

const searchQuery = ref('')

definePageMeta({
  middleware: 'auth'
})
</script>