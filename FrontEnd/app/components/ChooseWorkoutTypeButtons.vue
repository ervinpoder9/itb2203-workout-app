<template>
  <UButton @click="onSubmitNewWorkout">
    Start new workout with exercises
  </UButton>

    <UButton @click="onSubmitChooseTraining">
    Start new workout with training plan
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