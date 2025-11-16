<template>
  <div class="min-h-screen bg-gradient-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">
      <h1 class="text-3xl font-bold mb-6 text-green-600">Edit Workout</h1>

      <div class="grid md:grid-cols-2 gap-6 mb-6">
        <div>
          <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Date</label>
          <input v-model="date" type="text" placeholder="YYYY-MM-DD" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" />
        </div>
        <div>
          <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Time</label>
          <input v-model="time" type="text" placeholder="HH:MM" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" />
        </div>
      </div>

      <section class="mt-12">
        <h2 class="text-2xl font-bold mb-6 text-green-600">Edit Exercises</h2>

        <div class="grid md:grid-cols-2 gap-6 mb-6">
          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Filter by Category</label>
            <select v-model="selectedCategory" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
              <option value="">All categories</option>
              <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">{{ cat.label }}</option>
            </select>
          </div>
          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Filter by Intensity</label>
            <select v-model="selectedIntensity" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
              <option value="">All intensities</option>
              <option v-for="int in intensityOptions" :key="int.value" :value="int.value">{{ int.label }}</option>
            </select>
          </div>
        </div>

        <div class="flex flex-col sm:flex-row gap-4 items-end">
          <div class="flex-1 relative w-full">
            <input v-model="exerciseSearchQuery" type="text" placeholder="Search exercise..." @focus="exerciseDropdownOpen = true" @blur="hideExerciseDropdown" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" />
            <ul v-show="exerciseDropdownOpen && filteredExercises.length > 0" class="absolute z-10 w-full mt-1 border rounded-lg bg-white dark:bg-slate-800 max-h-48 overflow-y-auto">
              <li v-for="exercise in filteredExercises" :key="exercise.id" class="px-3 py-2 hover:bg-green-100 dark:hover:bg-slate-700 cursor-pointer" @mousedown.prevent="selectExercise(exercise)">
                {{ exercise.name }}
              </li>
              <li v-if="filteredExercises.length === 0" class="px-3 py-2 text-gray-500">No exercises found.</li>
            </ul>
          </div>
          <button :disabled="!selectedExerciseId" class="px-6 py-3 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-xl shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed" @click="addExerciseToWorkout">
            + Add to Workout
          </button>
        </div>

        <div class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6 mt-10">
          <h2 class="text-xl font-semibold mb-4 text-green-600">Workout Exercises</h2>
          <div v-if="workout.exercises.length === 0" class="text-gray-500 text-center py-8">No exercises added yet.</div>
          <div v-else class="space-y-6">
            <div v-for="(exercise, exIndex) in workout.exercises" :key="exercise.id" class="border border-gray-200 dark:border-slate-700 rounded-xl p-4 shadow-sm">
              <div class="flex justify-between items-start mb-3">
                <h3 class="text-lg font-semibold">{{ exercise.name }}</h3>
                <button class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm transition" @click="removeExercise(exIndex)">Remove</button>
              </div>
              <div class="space-y-4">
                <div v-for="(set, setIndex) in exercise.sets" :key="setIndex" class="grid sm:grid-cols-4 gap-4 items-end">
                  <div>
                    <label class="block text-sm font-medium mb-1 text-gray-600 dark:text-gray-300">Set {{ setIndex + 1 }} – Weight (kg)</label>
                    <input v-model="set.weight" type="number" placeholder="e.g. 50" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1 text-gray-600 dark:text-gray-300">Reps</label>
                    <input v-model="set.reps" type="number" placeholder="e.g. 10" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1 text-gray-600 dark:text-gray-300">Time (sec)</label>
                    <input v-model="set.time" type="number" placeholder="e.g. 60" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <button class="px-3 py-2 bg-red-400 hover:bg-red-500 text-white rounded-lg text-sm transition" @click="removeSet(exIndex, setIndex)">Remove Set</button>
                </div>
                <button class="mt-2 px-4 py-2 bg-blue-500 hover:bg-blue-600 text-white rounded-lg text-sm transition" @click="addSet(exIndex)">+ Add Set</button>
              </div>
            </div>
          </div>
          <div v-if="workout.exercises.length > 0" class="flex flex-col sm:flex-row gap-4 mt-8 pt-6 border-t dark:border-slate-700">
            <button class="flex-1 px-6 py-3 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold shadow-md transition" @click="saveWorkout">Save</button>
            <button class="flex-1 px-6 py-3 bg-gray-500 hover:bg-gray-600 text-white rounded-lg font-semibold shadow-md transition" @click="navigateTo('/workoutHistory')">Discard</button>
          </div>
        </div>
      </section>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, navigateTo } from '#app'
import { useWorkoutStore, ExerciseCategory, ExerciseIntensity } from '@/stores/exercises'

interface SetEntry { reps: string; weight: string; time: string }
interface ExerciseEntry { id: number; name: string; sets: SetEntry[] }
interface WorkoutSession { id: number; date: string; exercises: ExerciseEntry[] }
interface ApiExercise { id: number; name: string; reps: string; weight: string; time?: string }
interface ApiWorkout { id: number; date: string; exercises?: ApiExercise[] }

const route = useRoute()
const workout = ref<WorkoutSession>({ id: 0, date: '', exercises: [] })
const date = ref<string>(''); const time = ref<string>('')

const workoutStore = useWorkoutStore()
const selectedExerciseId = ref<number | ''>(''); const exerciseSearchQuery = ref('')
const exerciseDropdownOpen = ref(false)
const selectedCategory = ref<string>(''); const selectedIntensity = ref<string>('')

const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))
const sortOrder = ref<'asc' | 'desc'>('asc')

const availableExercises = computed(() => {
  let filtered = workoutStore.exercises
  if (selectedCategory.value) filtered = filtered.filter(ex => ex.category === selectedCategory.value)
  if (selectedIntensity.value) filtered = filtered.filter(ex => ex.intensity === selectedIntensity.value)
  return [...filtered].sort((a, b) => sortOrder.value === 'asc' ? a.name.localeCompare(b.name) : b.name.localeCompare(a.name))
})

const filteredExercises = computed(() => availableExercises.value.filter(ex => ex.name.toLowerCase().includes(exerciseSearchQuery.value.toLowerCase())))

onMounted(async () => {
  await workoutStore.fetchExercises()
  const data = await $fetch<ApiWorkout>(`http://localhost:5055/api/workout/${route.params.id}`)
  if (data && Array.isArray(data.exercises)) {
    workout.value = {
      id: data.id,
      date: data.date,
      exercises: data.exercises.map(ex => {
        const weights = ex.weight?.split(',') ?? []
        const reps = ex.reps?.split(',') ?? []
        const times = ex.time?.split(',') ?? []
        const sets: SetEntry[] = []
        for (let i = 0; i < Math.max(weights.length, reps.length, times.length); i++) {
          sets.push({ weight: weights[i] || '', reps: reps[i] || '', time: times[i] || '' })
        }
        return { id: ex.id, name: ex.name, sets }
      })
    }
  }
  const localDate = new Date(data.date)
  date.value = localDate.toISOString().slice(0, 10)
  time.value = localDate.toTimeString().slice(0, 5)
})

function selectExercise(exercise: { id: number; name: string }) {
  exerciseSearchQuery.value = exercise.name
  selectedExerciseId.value = exercise.id
  exerciseDropdownOpen.value = false
}

function hideExerciseDropdown() { setTimeout(() => exerciseDropdownOpen.value = false, 200) }

function addExerciseToWorkout() {
  if (!selectedExerciseId.value) return
  const exercise = workoutStore.getExerciseById(Number(selectedExerciseId.value))
  if (exercise) {
    workout.value.exercises.push({
      id: exercise.id,
      name: exercise.name,
      sets: [
        { weight: '', reps: '', time: '' } 
      ]
    })
  }
  
  exerciseSearchQuery.value = ''
  selectedExerciseId.value = ''
}

function removeExercise(index: number) {
  if (workout.value.exercises[index]) workout.value.exercises.splice(index, 1)
}

function addSet(i: number) {
  if (workout.value.exercises[i]) workout.value.exercises[i].sets.push({ weight: '', reps: '', time: '' })
}

function removeSet(i: number, s: number) {
  if (workout.value.exercises[i] && workout.value.exercises[i].sets[s]) workout.value.exercises[i].sets.splice(s, 1)
}

function formatLocalISO(dateStr: string, timeStr: string): string {
  return new Date(`${dateStr}T${timeStr}:00`).toISOString();
}

async function saveWorkout() {
  const dateRegex = /^\d{4}-\d{2}-\d{2}$/
  const timeRegex = /^([01]\d|2[0-3]):([0-5]\d)$/
  if (!dateRegex.test(date.value)) { alert('Invalid date format. Use YYYY-MM-DD'); return }
  if (!timeRegex.test(time.value)) { alert('Invalid time format. Use HH:MM'); return }
  if (workout.value.exercises.length === 0) { alert('Please add at least one exercise.'); return }

  const updatedDateTime = formatLocalISO(date.value, time.value)

  try {
    await $fetch(`http://localhost:5055/api/workout/${workout.value.id}`, {
      method: 'PATCH',
      body: {
        date: updatedDateTime,
        exercises: workout.value.exercises.map(ex => ({
          id: ex.id,
          name: ex.name,
          reps: ex.sets.map(s => s.reps).join(','),
          weight: ex.sets.map(s => s.weight).join(','),
          time: ex.sets.map(s => s.time).join(',')
        }))
      }
    })
    alert('✅ Workout updated successfully!')
    navigateTo('/workoutHistory')
  } catch (error) {
    console.error('Save failed:', error)
    alert('❌ Failed to save workout. Check console for details.')
  }
}
</script>