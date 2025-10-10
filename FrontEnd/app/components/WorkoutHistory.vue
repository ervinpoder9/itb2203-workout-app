<template>
  <UButton @click="onSubmit">
    Workout History
  </UButton>
</template>

<script setup lang="ts">
import { navigateTo } from '#app'

async function onSubmit() {
  await navigateTo('/chooseTrainingType')
}
</script>