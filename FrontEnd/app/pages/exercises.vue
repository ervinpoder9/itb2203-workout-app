      <!-- exercises -->
<template>
  <div>
    <LogoutButton />
    <BackButton class="mt-4 ml-4 mr-10" />
    <ToDashboardButton />
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-3xl font-bold mb-2 ml-4">Exercises List</h1>

      <AddExercisesButton class="ml-4" />
      <ExercisesList title="Exercises page" class="mt-4" />
    </div>
  </div>
</template>

<script setup>
import LogoutButton from '~/components/LogoutButton.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import AddExercisesButton from '~/components/AddExercisesButton.vue'
import ExercisesList from '~/components/ExercisesList.vue'

definePageMeta({
  middleware: 'auth'
})
</script>