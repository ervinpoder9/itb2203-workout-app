<template>
  <div>
    <BackButton class="mt-4 ml-4 mr-10" />
    <ToDashboardButton/>
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-2xl font-semibold mb-6">Workout history</h1>

    <div class="bg-white rounded-lg shadow p-6 mb-6">
      <h2
        class="text-xl font-semibold mb-4 cursor-pointer text-green-600 hover:underline"
        @click="navigateTo('/addExercises')"
      >
        Add Exercise
      </h2>

      <div class="mb-4">
        <label class="block text-sm font-medium mb-2">Filter by Category</label>
        <select
          v-model="selectedCategory"
          class="w-full border border-gray-300 rounded px-3 py-2"
        >
          <option value="">All Categories</option>
          <option
            v-for="cat in categoryOptions"
            :key="cat.value"
            :value="cat.value"
          >
            {{ cat.label }}
          </option>
        </select>
      </div>

      <div class="flex gap-4 items-end">
        <div class="flex-1">
          <label class="block text-sm font-medium mb-2">Select Exercise</label>
          <select
            v-model="selectedExerciseId"
            class="w-full border border-gray-300 rounded px-3 py-2"
          >
            <option
              v-for="exercise in availableExercises"
              :key="exercise.id"
              :value="exercise.id"
            >
              {{ exercise.name }}
            </option>
          </select>
        </div>

        <button
          :disabled="!selectedExerciseId"
          class="px-4 py-2 bg-green-500 text-white rounded hover:bg-green-600 disabled:bg-gray-300 disabled:cursor-not-allowed transition"
          @click="addExerciseToWorkout"
        >
          Add to Workout
        </button>
      </div>

      <div class="mt-3 flex justify-end">
        <button
          class="px-3 py-1 text-sm border rounded bg-gray-100 hover:bg-gray-200"
          @click="toggleSortOrder"
        >
          Sort: {{ sortOrder === 'asc' ? 'A–Z' : 'Z–A' }}
        </button>
      </div>
    </div>

    <div class="bg-white rounded-lg shadow p-6">
      <h2 class="text-xl font-semibold mb-4">Workout Exercises</h2>

      <div v-if="workoutExercises.length === 0" class="text-gray-500 text-center py-8">
        No exercises added yet. Add some exercises to start your workout!
      </div>

      <div v-else class="space-y-4">
        <div
          v-for="(item, index) in workoutExercises"
          :key="index"
          class="border border-gray-200 rounded-lg p-4"
        >
          <div class="flex justify-between items-start mb-3">
            <h3 class="text-lg font-semibold">{{ item.exercise.name }}</h3>
            <button
              class="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition text-sm"
              @click="removeExercise(index)"
            >
              Remove
            </button>
          </div>

          <div class="grid grid-cols-2 md:grid-cols-4 gap-4">
            <div>
              <label class="block text-sm font-medium mb-1">Weight (kg)</label>
              <input v-model="item.weight" type="text" placeholder="e.g. 50" class="w-full border border-gray-300 rounded px-3 py-2">
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Reps</label>
              <input v-model="item.reps" type="text" placeholder="e.g. 10" class="w-full border border-gray-300 rounded px-3 py-2">
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Sets</label>
              <input v-model="item.sets" type="text" placeholder="e.g. 3" class="w-full border border-gray-300 rounded px-3 py-2">
            </div>
            <div>
              <label class="block text-sm font-medium mb-1">Time</label>
              <input v-model="item.time" type="text" placeholder="e.g. 60s" class="w-full border border-gray-300 rounded px-3 py-2">
            </div>
          </div>
        </div>
      </div>

      <div v-if="workoutExercises.length > 0" class="flex gap-4 mt-6 pt-6 border-t">
        <button class="flex-1 px-6 py-3 bg-green-500 text-white rounded-lg hover:bg-green-600 transition font-semibold" @click="saveWorkout">
          Save Workout
        </button>
        <button class="flex-1 px-6 py-3 bg-gray-500 text-white rounded-lg hover:bg-gray-600 transition font-semibold" @click="discardWorkout">
          Discard Workout
        </button>
      </div>
    </div>
  </div>
</div></template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { storeToRefs } from 'pinia'
import { useWorkoutStore, type Exercise, ExerciseCategory } from '@/stores/exercises'
import { navigateTo } from '#app'

const workoutStore = useWorkoutStore()
const { exercises } = storeToRefs(workoutStore)

const selectedExerciseId = ref<number | ''>('')
const selectedCategory = ref<string>('')
const workoutExercises = ref<Array<{
  exercise: Exercise
  weight: string
  reps: string
  sets: string
  time: string
}>>([])

const categoryOptions = Object.values(ExerciseCategory).map(label => ({
  label,
  value: label
}))

const sortOrder = ref<'asc' | 'desc'>('asc')
const toggleSortOrder = () => {
  sortOrder.value = sortOrder.value === 'asc' ? 'desc' : 'asc'
}

const availableExercises = computed(() => {
  let filtered = exercises.value
  if (selectedCategory.value) {
    filtered = filtered.filter(ex => ex.category === selectedCategory.value)
  }
  return [...filtered].sort((a, b) =>
    sortOrder.value === 'asc'
      ? a.name.localeCompare(b.name)
      : b.name.localeCompare(a.name)
  )
})

watch(availableExercises, (list: Exercise[]) => {
  if (!selectedExerciseId.value) {
    selectedExerciseId.value = list[0]?.id ?? ''
  }
})

function addExerciseToWorkout() {
  if (!selectedExerciseId.value) return

  const exercise = exercises.value.find(ex => ex.id === selectedExerciseId.value)
  if (!exercise) return

  workoutExercises.value.push({
    exercise,
    weight: '',
    reps: '',
    sets: '',
    time: ''
  })

  selectedExerciseId.value = availableExercises.value[0]?.id ?? ''
}

function removeExercise(index: number) {
  workoutExercises.value.splice(index, 1)
}

function saveWorkout() {
  alert('Workout saved! (Demo only - not actually saved)')
  workoutExercises.value = []
}

function discardWorkout() {
  if (confirm('Are you sure you want to discard this workout?')) {
    workoutExercises.value = []
  }
}
</script>