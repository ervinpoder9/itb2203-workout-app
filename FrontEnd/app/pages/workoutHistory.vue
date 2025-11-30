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
        <h1 class="text-3xl font-bold mb-4 ml-4 text-green-600">Workout History</h1>
        <WorkoutHistoryTable class="ml-4" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import WorkoutHistoryTable from '~/components/WorkoutHistoryTable.vue'

definePageMeta({ middleware: 'auth' })

</script>
