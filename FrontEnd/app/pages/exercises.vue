<template>
  <div>
    <LogoutButton />
    <BackButton class="mt-4 ml-4 mr-10" />
    <ToDashboardButton/>
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-3xl font-bold mb-2 ml-4">Exercises List</h1>

      <AddExercisesButton class="ml-4"/>

      <ExercisesList title="Exercises page" class="mt-4"/>
    </div>
  </div>
</template>

<script setup>
import AddExercisesButton from '~/components/AddExercisesButton.vue'
</script>
