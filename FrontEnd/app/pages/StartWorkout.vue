      <!-- StartWorkout -->
<template>
  <div>
    <BackButton class="mt-4 ml-4 mr-10" />
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-2xl font-semibold mb-2">Start Workout</h1>

      <AddExercisesButton />

      <div class="mb-4 mt-4">
        <label class="block text-sm font-medium mb-2">Filter by Category</label>
        <select
          v-model="selectedCategory"
          class="w-full border border-gray-300 rounded px-3 py-2"
        >
          <option value="">All categories</option>
          <option
            v-for="cat in categoryOptions"
            :key="cat.value"
            :value="cat.value"
          >
            {{ cat.label }}
          </option>
        </select>
      </div>

      <div class="mb-4 mt-4">
        <label class="block text-sm font-medium mb-2">Filter by Intensity</label>
        <select
          v-model="selectedIntensity"
          class="w-full border border-gray-300 rounded px-3 py-2"
        >
          <option value="">All categories</option>
          <option
            v-for="int in intensityOptions"
            :key="int.value"
            :value="int.value"
          >
            {{ int.label }}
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

      <div
        v-if="workoutExercises.length === 0"
        class="text-gray-500 text-center py-8"
      >
        No exercises added yet. Add some exercises to start your workout!
      </div>

      <div v-else class="space-y-6">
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

          <div class="space-y-3">
            <div
              v-for="(set, sIndex) in item.sets"
              :key="sIndex"
              class="grid grid-cols-3 gap-4 items-end"
            >
              <div>
                <label class="block text-sm font-medium mb-1"
                  >Set {{ sIndex + 1 }} - Weight (kg)</label
                >
                <input
                  v-model="set.weight"
                  type="number"
                  placeholder="e.g. 50"
                  class="w-full border border-gray-300 rounded px-3 py-2"
                >
              </div>

              <div>
                <label class="block text-sm font-medium mb-1">Reps</label>
                <input
                  v-model="set.reps"
                  type="number"
                  placeholder="e.g. 10"
                  class="w-full border border-gray-300 rounded px-3 py-2"
                >
              </div>

              <button
                class="px-3 py-2 bg-red-400 text-white rounded hover:bg-red-500 transition text-sm"
                @click="removeSet(index, sIndex)"
              >
                Remove Set
              </button>
            </div>

            <button
              class="mt-2 px-3 py-2 bg-blue-500 text-white rounded hover:bg-blue-600 transition text-sm"
              @click="addSet(index)"
            >
              + Add Set
            </button>
          </div>
        </div>
      </div>

      <div
        v-if="workoutExercises.length > 0"
        class="flex gap-4 mt-6 pt-6 border-t"
      >
        <button
          class="flex-1 px-6 py-3 bg-green-500 text-white rounded-lg hover:bg-green-600 transition font-semibold"
          @click="saveWorkout"
        >
          Save Workout
        </button>
        <button
          class="flex-1 px-6 py-3 bg-gray-500 text-white rounded-lg hover:bg-gray-600 transition font-semibold"
          @click="discardWorkout"
        >
          Discard Workout
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { storeToRefs } from 'pinia'
import { useWorkoutStore, type Exercise, ExerciseCategory, ExerciseIntensity } from '@/stores/exercises'
import AddExercisesButton from '~/components/AddExercisesButton.vue'

const workoutStore = useWorkoutStore()
const { exercises } = storeToRefs(workoutStore)

const selectedExerciseId = ref<number | ''>('')
const selectedCategory = ref<string>('')
const selectedIntensity = ref<string>('')

interface WorkoutSet {
  weight: string
  reps: string
}

interface WorkoutExercise {
  exercise: Exercise
  sets: WorkoutSet[]
}

const workoutExercises = ref<WorkoutExercise[]>([])

const categoryOptions = Object.values(ExerciseCategory).map(label => ({
  label,
  value: label
}))

const intensityOptions = Object.values(ExerciseIntensity).map(label => ({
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
  if (selectedIntensity.value) {
    filtered = filtered.filter(ex => ex.intensity === selectedIntensity.value)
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
    sets: [{ weight: '', reps: '' }]
  })

  selectedExerciseId.value = availableExercises.value[0]?.id ?? ''
}

function removeExercise(index: number) {
  workoutExercises.value.splice(index, 1)
}

function addSet(exerciseIndex: number) {
  const exercise = workoutExercises.value[exerciseIndex]
  if (!exercise) return
  exercise.sets.push({ weight: '', reps: '' })
}

function removeSet(exerciseIndex: number, setIndex: number) {
  const exercise = workoutExercises.value[exerciseIndex]
  if (!exercise) return
  exercise.sets.splice(setIndex, 1)
}

async function saveWorkout() {
  try {
    const exercises = workoutExercises.value.map(item => ({
      name: item.exercise.name,
      weight: item.sets.map(s => s.weight).join(','),
      reps: item.sets.map(s => s.reps).join(','),
      sets: item.sets.length.toString(),
      time: ''
    }))

    await $fetch('http://localhost:5055/api/workout', {
      method: 'POST',
      body: { exercises }
    })

    alert('Workout saved successfully!')
    workoutExercises.value = []
  } catch (error) {
    console.error('Error saving workout:', error)
    alert('Failed to save workout. Please try again.')
  }
}

function discardWorkout() {
  if (confirm('Are you sure you want to discard this workout?')) {
    workoutExercises.value = []
  }
}
</script>