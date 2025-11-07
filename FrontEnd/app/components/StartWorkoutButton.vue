<script setup>
</script>

<template>
  <UButton @click="onSubmit">
    Start workout
  </UButton>
</template>

<script setup lang="ts">
import { navigateTo } from '#app'
definePageMeta({
  layout: 'default'
})

async function onSubmit() {
  await navigateTo('/startWorkout')
}
</script>