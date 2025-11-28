<template>
  <div>
    <NuxtPage />
  </div>
</template>
<script setup>
import { useWorkoutStore } from "@/stores/exercises"
import { useTrainingplanStore } from "@/stores/trainingplans"

const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()

onMounted(async () => {
  await workoutStore.fetchExercises()
  await trainingplanStore.fetchTrainingplans()
})
</script>
