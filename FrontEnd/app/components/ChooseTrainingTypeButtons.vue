<template>
  <div class="button-container">
    <UButton @click="onSubmitNewWorkout">
      Create exercises
    </UButton>

    <UButton @click="onSubmitChooseTraining">
      Create trainingplans
    </UButton>
  </div>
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

<style scoped>
.button-container {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 40px;
  height: 100vh;
}

.button-container :deep(button) {
  font-size: 32px;
  padding: 20px 40px;
  min-width: 200px;
  text-align: center;
  border-radius: 8px;
  background-color: #4CAF50;
  color: white;
  border: none;
  cursor: pointer;
  transition: background-color 0.3s ease;
}

.button-container :deep(button:hover) {
  background-color: #45a049;
}
</style>