<template>
  <BasePage>
    <template #nav>
      <BackButton />
      <ToDashboardButton />
      <LogoutButton />
    </template>

    <div>
      <h1 class="text-3xl font-bold mb-2 ml-2 text-green-600">Exercises</h1>
      <AddExercisesButton class="ml-2 mb-4" />
      <ExercisesList title="Exercises" />
    </div>
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import AddExercisesButton from '~/components/AddExercisesButton.vue'
import ExercisesList from '~/components/ExercisesList.vue'

definePageMeta({ middleware: 'auth' })
</script>
