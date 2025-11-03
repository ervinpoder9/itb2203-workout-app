<template>
  <UButton 
    class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition" 
    @click="onSubmit" >
      Create Exercises And Trainingplans
  </UButton>
</template>

<script setup lang="ts">
import { navigateTo } from '#app'

async function onSubmit() {
  await navigateTo('/chooseTrainingType')
}
</script>