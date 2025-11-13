<template>
  <div class="max-w-4xl mx-auto p-6">
    <h1 class="text-2xl font-bold mb-6 text-green-600">Edit Workout</h1>

    <!-- Date and Time -->
    <div class="mb-4">
      <label class="block mb-1 font-medium">Date</label>
      <input v-model="date" type="date" class="border rounded px-3 py-2 w-full" />
    </div>

    <div class="mb-4">
      <label class="block mb-1 font-medium">Time</label>
      <input v-model="time" type="time" class="border rounded px-3 py-2 w-full" />
    </div>

    <!-- Exercises -->
    <h2 class="text-xl font-semibold mb-4 text-green-600">Workout Exercises</h2>

    <div v-if="workout.exercises && workout.exercises.length > 0">
      <div
        v-for="(exercise, exIndex) in workout.exercises"
        :key="exercise.id"
        class="border rounded-lg p-4 mb-6 bg-white shadow"
      >
        <div class="flex justify-between items-center mb-3">
          <h3 class="font-semibold text-lg">{{ exercise.name }}</h3>
          <button
            @click="removeExercise(exIndex)"
            class="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600"
          >
            Remove Exercise
          </button>
        </div>

        <!-- Sets -->
        <div
          v-for="(set, setIndex) in exercise.sets"
          :key="setIndex"
          class="flex gap-3 mb-2 items-center"
        >
          <span class="text-sm font-medium">Set {{ setIndex + 1 }} – Weight (kg)</span>
          <input v-model="set.weight" type="number" class="border rounded px-2 py-1 w-20" />
          <span class="text-sm font-medium">Reps</span>
          <input v-model="set.reps" type="number" class="border rounded px-2 py-1 w-20" />
          <button
            @click="removeSet(exIndex, setIndex)"
            class="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600"
          >
            Remove Set
          </button>
        </div>

        <button
          @click="addSet(exIndex)"
          class="px-3 py-1 bg-blue-500 text-white rounded hover:bg-blue-600 mt-2"
        >
          + Add Set
        </button>
      </div>
    </div>
    <div v-else class="text-gray-500">No exercises found for this workout.</div>

    <!-- Actions -->
    <div class="flex gap-3 mt-6">
      <button
        @click="saveWorkout"
        class="px-4 py-2 bg-green-500 text-white rounded hover:bg-green-600"
      >
        Save Workout
      </button>
      <button
        @click="navigateTo('/workoutHistory')"
        class="px-4 py-2 bg-gray-500 text-white rounded hover:bg-gray-600"
      >
        Discard Workout
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, navigateTo } from '#app'

interface SetEntry {
  reps: string
  weight: string
}

interface ExerciseEntry {
  id: number
  name: string
  sets: SetEntry[]
}

interface WorkoutSession {
  id: number
  date: string
  exercises: ExerciseEntry[]
}

interface ApiExercise {
  id: number
  name: string
  reps: string
  weight: string
}

interface ApiWorkout {
  id: number
  date: string
  exercises?: ApiExercise[]
}

const route = useRoute()
const workout = ref<WorkoutSession>({
  id: 0,
  date: '',
  exercises: []
})
const date = ref<string>('')
const time = ref<string>('')

onMounted(async () => {
  const data = await $fetch<ApiWorkout>(`http://localhost:5055/api/workout/${route.params.id}`)
  console.log('API response:', data) // ✅ Log API response for debugging

  if (data && Array.isArray(data.exercises)) {
    workout.value = {
      id: data.id,
      date: data.date,
      exercises: data.exercises.map(ex => {
        const weights = ex.weight?.split(',') ?? []
        const reps = ex.reps?.split(',') ?? []
        const sets: SetEntry[] = []
        for (let i = 0; i < Math.max(weights.length, reps.length); i++) {
          sets.push({ weight: weights[i] || '', reps: reps[i] || '' })
        }
        return { id: ex.id, name: ex.name, sets }
      })
    }
  } else {
    workout.value.exercises = []
  }

  date.value = new Date(data.date).toISOString().split('T')[0]!
  time.value = new Date(data.date).toISOString().slice(11, 16)!
})

function addSet(exIndex: number) {
  if (!workout.value.exercises[exIndex]) return
  workout.value.exercises[exIndex].sets.push({ weight: '', reps: '' })
}

function removeSet(exIndex: number, setIndex: number) {
  if (!workout.value.exercises[exIndex]) return
  workout.value.exercises[exIndex].sets.splice(setIndex, 1)
}

function removeExercise(exIndex: number) {
  if (!workout.value.exercises[exIndex]) return
  workout.value.exercises.splice(exIndex, 1)
}

async function saveWorkout() {
  if (!workout.value) return
  const updatedDateTime = new Date(`${date.value}T${time.value}`)
  await $fetch(`http://localhost:5055/api/workout/${workout.value.id}`, {
    method: 'PATCH',
    body: {
      date: updatedDateTime.toISOString(),
      exercises: workout.value.exercises.map(ex => ({
        id: ex.id,
        name: ex.name,
        reps: ex.sets.map(s => s.reps).join(','),
        weight: ex.sets.map(s => s.weight).join(',')
      }))
    }
  })
  alert('✅ Workout updated successfully!')
  navigateTo('/workoutHistory')
}
</script>