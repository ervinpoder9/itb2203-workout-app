<template>
  <div
    class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100"
  >
    <div class="max-w-6xl mx-auto py-6 px-6">
      <div class="flex items-center justify-between mb-8">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <span class="text-lg">
            <ToDashboardButton />
          </span>
        </div>
        <LogoutButton />
      </div>

      <div>
        <h1 class="text-3xl font-bold mb-2 ml-4 text-green-600">Exercises</h1>
        <AddExercisesButton class="mb-4 ml-4" />
        <ExercisesList title="Exercises" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import AddExercisesButton from '~/components/AddExercisesButton.vue'
import ExercisesList from '~/components/ExercisesList.vue'

definePageMeta({ middleware: 'auth' })
</script>