<template>
  <div class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-8 space-y-6">
    <h1 class="text-2xl font-bold text-green-600 mb-4">Create Training Plan 🏋️‍♂️</h1>

    <!-- Plan Name -->
    <div>
      <label class="block text-sm font-medium text-gray-600 dark:text-gray-300 mb-1">
        Training Plan Name
      </label>
      <input
        v-model="planName"
        type="text"
        placeholder="e.g. Push Day"
        class="w-full border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 
               focus:ring-2 focus:ring-green-500 outline-none transition"
      />
    </div>

    <!-- Plan Description -->
    <div>
      <label class="block text-sm font-medium text-gray-600 dark:text-gray-300 mb-1">
        Description (optional)
      </label>
      <textarea
        v-model="planDescription"
        placeholder="Short description of the plan..."
        rows="3"
        class="w-full border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 
               focus:ring-2 focus:ring-green-500 outline-none transition resize-none"
      />
    </div>

    <!-- Select Exercises -->
    <div>
      <label class="block text-sm font-medium text-gray-600 dark:text-gray-300 mb-1">
        Add Exercises
      </label>
      <select
        v-model="selectedExerciseId"
        class="w-full border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 
               focus:ring-2 focus:ring-green-500 outline-none transition"
      >
        <option value="">Select an exercise...</option>
        <option
          v-for="exercise in exercises"
          :key="exercise.id"
          :value="exercise.id"
        >
          {{ exercise.name }}
        </option>
      </select>

      <button
        class="mt-3 px-4 py-2 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold transition"
        :disabled="!selectedExerciseId"
        @click="addExercise"
      >
        + Add Exercise
      </button>
    </div>

    <!-- Added Exercises -->
    <div v-if="planExercises.length > 0" class="pt-4 border-t dark:border-slate-700">
      <h2 class="font-semibold text-lg text-green-600 mb-3">Added Exercises</h2>

      <ul class="space-y-2">
        <li
          v-for="(ex, index) in planExercises"
          :key="index"
          class="flex justify-between items-center border-b border-gray-200 dark:border-slate-700 pb-2"
        >
          <span>{{ ex.name }}</span>
          <button
            class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-md text-sm transition"
            @click="removeExercise(index)"
          >
            Remove
          </button>
        </li>
      </ul>
    </div>

    <!-- Save -->
    <div class="flex justify-end pt-6 border-t dark:border-slate-700">
      <button
        class="px-6 py-3 bg-linear-to-r from-green-500 to-green-600 hover:from-green-600 hover:to-green-700 
               text-white font-semibold rounded-xl shadow-md transition"
        @click="savePlan"
      >
        💾 Save Training Plan
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { storeToRefs } from 'pinia'
import { useWorkoutStore } from '@/stores/exercises'

const { exercises } = storeToRefs(useWorkoutStore())

const planName = ref('')
const planDescription = ref('')
const selectedExerciseId = ref<number | ''>('')
const planExercises = ref<any[]>([])

function addExercise() {
  if (!selectedExerciseId.value) return
  const ex = exercises.value.find(e => e.id === selectedExerciseId.value)
  if (ex && !planExercises.value.find(e => e.id === ex.id)) {
    planExercises.value.push(ex)
  }
  selectedExerciseId.value = ''
}

function removeExercise(index: number) {
  planExercises.value.splice(index, 1)
}

async function savePlan() {
  if (!planName.value) {
    alert('Please enter a training plan name.')
    return
  }

  try {
    await $fetch('http://localhost:5055/api/workoutplans', {
      method: 'POST',
      body: {
        name: planName.value,
        description: planDescription.value,
        exerciseIds: planExercises.value.map(e => e.id)
      }
    })

    alert('✅ Training plan saved successfully!')
    planName.value = ''
    planDescription.value = ''
    planExercises.value = []
  } catch (error) {
    console.error('❌ Failed to save plan:', error)
    alert('Failed to save training plan. Please try again.')
  }
}
</script>
