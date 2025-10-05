<template>
  <UButton @click="onSubmitNewWorkout">
    Start new workout
  </UButton>

    <UButton @click="onSubmitChooseTraining">
    Start new workout
  </UButton>
</template>

<script setup lang="ts">
import { navigateTo } from '#app'

async function onSubmitNewWorkout() {
  await navigateTo('/exercises')
}

async function onSubmitChooseTraining() {
  await navigateTo('/chooseTrainingPlan')
}
</script>