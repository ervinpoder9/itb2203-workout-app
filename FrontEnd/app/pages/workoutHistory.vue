      <!-- workouthistory -->
<template>
  <div>
    <LogoutButton />
    <BackButton class="mt-4 ml-4 mr-10" />
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-2xl font-semibold mb-6">Workout history</h1>
      <WorkoutHistoryTable />
    </div>
  </div>
</template>

<script setup lang="ts">
import WorkoutHistoryTable from '@/components/WorkoutHistoryTable.vue'

</script>
