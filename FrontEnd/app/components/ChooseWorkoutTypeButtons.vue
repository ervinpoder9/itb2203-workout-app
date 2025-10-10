<template>
  <UButton 
    class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
    @click="onSubmitNewWorkout">
      Create exercises
  </UButton>

  <UButton 
    class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
    @click="onSubmitChooseTraining">
      Create trainingplans
  </UButton>
</template>

<script setup lang="ts">
import { navigateTo } from '#app'

async function onSubmitNewWorkout() {
  await navigateTo('/exercises')
}

async function onSubmitChooseTraining() {
  await navigateTo('/trainingplans')
}
</script>