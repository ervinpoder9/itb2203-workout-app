<template>
  <BasePage>
    <template #nav>
      <BackButton />
      <ToDashboardButton />
      <LogoutButton />
    </template>

    <div>
      <h1 class="text-3xl font-bold mb-4 text-green-600">Workout History</h1>
      <WorkoutHistoryTable />
    </div>
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import WorkoutHistoryTable from '~/components/WorkoutHistoryTable.vue'

definePageMeta({ middleware: 'auth' })
</script>
