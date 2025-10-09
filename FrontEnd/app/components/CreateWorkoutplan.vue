<template>
  <div class="p-4">
    <h1 class="text-xl font-bold mb-2">Create new trainingplan</h1>

    <div class="m-4">
      <input
        v-model="workoutName"
        placeholder="Title"
        class="border p-2 w-full rounded"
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
      <h2 class="font-medium mb-2">Choose exercises</h2>
      <div v-for="ex in exercises" :key="ex.id" class="flex items-center gap-2 mb-1">
        <input
          v-model="selectedExercises"
          type="checkbox"
          :value="ex"
        >
        <span>{{ ex.name }}</span>
      </div>
      <p
        v-if="exerciseError"
        class="font-medium text-medium mt-1"
        style="color: red !important;"
      >
        ⚠️ Choose at least 1 exercise to continue
      </p>
    </div>

  <div class="mt-4">
    <UButton
      class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
      @click="createWorkout"
    >
      Create trainingplan
    </Ubutton>
  </div>

  <!--Hiljem võiks olla eraldi leheküljel, mul oli vaja praegu näha, kas see toimib-->
  <div class="mt-8">
    <div v-if="workoutPlans.length">
      <h2 class="font-bold mb-2">My trainingplans</h2>
      <ul>
        <li
          v-for="plan in workoutPlans"
          :key="plan.id"
          class="border rounded p-2 mb-2"
        >
          <strong>{{ plan.name }}</strong>  
          <br >
          <small>
            <p class="font-medium mb-1">Exercises:</p>
              <div class="space-y-1">
              <div v-for="e in plan.exercises" :key="e.id" class="text-sm">
                • {{ e.name }}
              </div>
            </div>
          </small>
        </li>
      </ul>
    </div>
  </div>
</div>
</template>

<script setup lang="ts">
import { ref } from "vue"
import { useWorkoutStore } from "@/stores/exercises"
import { useWorkoutPlanStore } from "@/stores/workoutplans"

const { exercises } = useWorkoutStore()
const { workoutPlans, addWorkoutPlan } = useWorkoutPlanStore()

const workoutName = ref("")
const selectedExercises = ref([])

// Error state
const titleError = ref(false)
const exerciseError = ref(false)

function createWorkout() {
  // Reset old errors
  titleError.value = false
  exerciseError.value = false

  // Validation
  if (!workoutName.value) {
    titleError.value = true
  }

  if (!selectedExercises.value.length) {
    exerciseError.value = true
  }

  if (titleError.value || exerciseError.value) {
    return
  }

  // Save
  addWorkoutPlan(workoutName.value, selectedExercises.value)

  // Reset form
  workoutName.value = ""
  selectedExercises.value = []
}
</script>
