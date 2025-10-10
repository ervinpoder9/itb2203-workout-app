<template>
  <div class="p-4">
    <h1 class="text-xl font-bold mb-2 pl-4">Create new trainingplan</h1>

    <div class="m-4">
      <input
        v-model="workoutName"
        placeholder="Title"
        class="border p-2 pl-4 w-full rounded"
      >
      <p
        v-if="titleError"
        class="font-medium text-medium mt-1"
        style="color: red !important;"
      >
        ⚠️ Enter title
      </p>
    </div>
    
  <div class="mt-4">
      <h2 class="font-medium pl-4 mb-2">Choose exercises</h2>
      <div v-for="ex in exercises" :key="ex.id" class="flex items-center pl-4 gap-2 mb-1">
        <input
          v-model="selectedExercises"
          type="checkbox"
          :value="ex"
        >
        <span>{{ ex.name }}</span>
      </div>
      <p
        v-if="exerciseError"
        class="font-medium pl-4 text-medium mt-1"
        style="color: red !important;"
      >
        ⚠️ Choose at least 1 exercise to continue
      </p>
    </div>

  <div class="mt-4 pl-4">
    <UButton
      class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
      @click="createWorkout"
    >
      Create trainingplan
    </Ubutton>
  </div>
</div>
</template>

<script setup lang="ts">
import { ref } from "vue"
import { useWorkoutStore } from "@/stores/exercises"
import { useWorkoutPlanStore } from "@/stores/workoutplans"

const { exercises } = useWorkoutStore()
const { addWorkoutPlan } = useWorkoutPlanStore()

const workoutName = ref("")
const selectedExercises = ref([])

const titleError = ref(false)
const exerciseError = ref(false)

async function createWorkout() {
  titleError.value = false
  exerciseError.value = false

  if (!workoutName.value) {
    titleError.value = true
  }

  if (!selectedExercises.value.length) {
    exerciseError.value = true
  }

  if (titleError.value || exerciseError.value) {
    return
  }

  await addWorkoutPlan(workoutName.value, selectedExercises.value)

  workoutName.value = ""
  selectedExercises.value = []

  await navigateTo("/trainingplans")
}
</script>
