<template>
  <BasePage>
    <template #nav>
      <div class="flex items-center justify-between w-full">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <span class="text-lg">
            <ToDashboardButton />
          </span>
        </div>
        <LogoutButton />
      </div>
    </template>

    <div>
      <h1 class="text-3xl font-bold mb-4 text-green-600">Training Plans</h1>
      <div class="flex justify-between items-center mb-6">
        <NuxtLink to="/addTrainingplans">
          <button class="px-4 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg shadow-md transition">
            + Add Plan
          </button>
        </NuxtLink>

        <input
          v-model="searchQuery"
          type="text"
          placeholder="Search by name..."
          class="border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none"
        >
      </div>
      <TrainingplansList :search="searchQuery" title="Training Plans" />
    </div>
  </BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useTrainingplanStore } from '@/stores/trainingplans'
import { useWorkoutStore } from '@/stores/exercises'
import BasePage from '~/components/BasePage.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import TrainingplansList from '~/components/TrainingplansList.vue'

const searchQuery = ref('')
const trainingplanStore = useTrainingplanStore()
const workoutStore = useWorkoutStore()

definePageMeta({ middleware: 'auth' })

onMounted(async () => {
  await workoutStore.fetchExercises()
  await trainingplanStore.fetchTrainingplans()
})
</script>