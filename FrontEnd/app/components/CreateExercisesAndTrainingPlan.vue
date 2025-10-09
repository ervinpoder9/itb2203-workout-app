<template>
  <UButton @click="onSubmit">
    Create Exercises And TrainingPlans
  </UButton>
</template>

<script setup lang="ts">
import { navigateTo } from '#app'

async function onSubmit() {
  await navigateTo('/chooseWorkoutType')
}
</script>