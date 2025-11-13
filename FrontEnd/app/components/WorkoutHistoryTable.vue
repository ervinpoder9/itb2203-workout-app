<template>
  <div
    class="max-w-6xl mx-auto px-4 py-6 text-gray-800 dark:text-gray-100
      bg-linear-to-br from-slate-50 via-white to-slate-100
      dark:from-slate-900 dark:via-slate-950 dark:to-slate-900
      min-h-screen"
  >
    <div class="mb-4 mt-2">
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Search by date or exercise name..."
        class="w-full border rounded-lg px-3 py-2 text-sm shadow-sm
          border-gray-300 dark:border-slate-700 dark:bg-slate-800
          focus:ring-2 focus:ring-green-500 outline-none transition"
      >
    </div>

    <div
      class="overflow-x-auto rounded-2xl shadow-lg border border-gray-200 dark:border-slate-700
        bg-white dark:bg-slate-800 transition"
    >
      <table class="min-w-full text-sm border-collapse">
        <thead class="bg-green-100 dark:bg-slate-700">
          <tr>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Date</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Time</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Number of Exercises</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 text-right">Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="filteredSessions.length === 0">
            <td colspan="4" class="p-3 text-center text-gray-500 dark:text-gray-400">
              No workout history found for your search.
            </td>
          </tr>

          <tr
            v-for="(session, index) in paginatedSessions"
            :key="session.id"
            :class="[
              'border-t border-gray-200 dark:border-slate-700 hover:bg-gray-50 dark:hover:bg-slate-700 transition',
              index % 2 === 1 ? 'bg-gray-50 dark:bg-slate-800/60' : ''
            ]"
          >
            <td class="p-3 cursor-pointer" @click="selectSession(session)">
              {{ formatDate(session.date) }}
            </td>
            <td class="p-3 cursor-pointer" @click="selectSession(session)">
              {{ formatTime(session.date) }}
            </td>
            <td class="p-3 cursor-pointer" @click="selectSession(session)">
              {{ session.exercises.length }}
            </td>
            <td class="p-3 text-right">
              <div class="flex gap-2 justify-end">
                <button
                  class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition text-sm"
                  @click.stop="saveAsPlan(session)"
                >
                  💾 Save as Plan
                </button>
                <button
                  class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded text-sm transition"
                  @click.stop="deleteWorkout(session.id)"
                >
                  🗑 Delete
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="flex justify-center items-center mt-6 gap-3 text-sm">
      <button
        class="px-3 py-1 bg-gray-200 dark:bg-slate-700 rounded-lg disabled:opacity-50 transition"
        :disabled="currentPage === 1"
        @click="currentPage--"
      >
        ← Prev
      </button>
      <span class="text-gray-600 dark:text-gray-300">
        Page {{ currentPage }} / {{ totalPages }}
      </span>
      <button
        class="px-3 py-1 bg-gray-200 dark:bg-slate-700 rounded-lg disabled:opacity-50 transition"
        :disabled="currentPage === totalPages"
        @click="currentPage++"
      >
        Next →
      </button>
    </div>

    <div
      v-if="selectedSession"
      class="mt-8 bg-white dark:bg-slate-800 border border-gray-200 dark:border-slate-700
        rounded-2xl p-6 shadow-md transition"
    >
      <h2 class="text-xl font-semibold mb-4 text-green-600">
        {{ formatDate(selectedSession.date) }} workout
      </h2>

      <div class="overflow-x-auto rounded-xl border border-gray-200 dark:border-slate-700">
        <table class="min-w-full text-sm border-collapse">
          <thead class="bg-green-100 dark:bg-slate-700">
            <tr>
              <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Exercise</th>
              <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Set</th>
              <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Reps</th>
              <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Weight (kg)</th>
            </tr>
          </thead>
          <tbody>
            <template v-for="exercise in selectedSession.exercises" :key="exercise.id">
              <template v-for="(set, index) in exercise.sets" :key="index">
                <tr class="border-t border-gray-200 dark:border-slate-700">
                  <td
                    v-if="index === 0"
                    class="p-3 font-medium"
                    :rowspan="exercise.sets.length"
                  >
                    {{ exercise.name }}
                  </td>
                  <td class="p-3">{{ index + 1 }}</td>
                  <td class="p-3">{{ set.reps }}</td>
                  <td class="p-3">{{ set.weight }}</td>
                </tr>
              </template>
            </template>
          </tbody>
        </table>
      </div>

      <button
        class="mt-4 px-4 py-2 bg-gray-500 hover:bg-gray-600 text-white rounded-lg transition"
        @click="selectedSession = null"
      >
        Close
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, watch } from 'vue'
import { useWorkoutStore } from '@/stores/exercises'
import { useTrainingplanStore } from '@/stores/trainingplans'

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

const sessions = ref<WorkoutSession[]>([])
const selectedSession = ref<WorkoutSession | null>(null)
const searchQuery = ref("")
const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()

onMounted(async () => {
  await fetchWorkouts()
})

async function fetchWorkouts() {
  try {
    const data = await $fetch<any[]>('http://localhost:5055/api/workout')
    
    sessions.value = data.map(workout => ({
      id: workout.id,
      date: workout.date,
      exercises: workout.exercises.map((ex: any) => {
        const weights = ex.weight.split(',')
        const reps = ex.reps.split(',')
        const numSets = Math.max(weights.length, reps.length)
        
        const sets: SetEntry[] = []
        for (let i = 0; i < numSets; i++) {
          sets.push({
            weight: weights[i] || '',
            reps: reps[i] || ''
          })
        }
        
        return {
          id: ex.id,
          name: ex.name,
          sets
        }
      })
    }))
  } catch (error) {
    console.error('Error fetching workouts:', error)
  }
}

const filteredSessions = computed(() =>
  sessions.value.filter(s =>
    formatDate(s.date).toLowerCase().includes(searchQuery.value.toLowerCase()) ||
    s.exercises.some(e => e.name.toLowerCase().includes(searchQuery.value.toLowerCase()))
  )
)

const currentPage = ref(1)
const pageSize = 10

const totalPages = computed(() => Math.ceil(filteredSessions.value.length / pageSize))
const paginatedSessions = computed(() => {
  const start = (currentPage.value - 1) * pageSize
  return filteredSessions.value.slice(start, start + pageSize)
})
watch(searchQuery, () => { currentPage.value = 1 })

function selectSession(session: WorkoutSession) {
  selectedSession.value = session
}

async function saveAsPlan(session: WorkoutSession) {
  const planName = prompt(`Enter a name for this workout plan (Workout from ${formatDate(session.date)}):`)
  if (!planName) return alert('❌ Please enter a name for the workout plan.')

  try {
    const exercises = session.exercises
      .map(ex => workoutStore.exercises.find(e => e.name === ex.name))
      .filter(ex => ex !== undefined)

    if (exercises.length === 0) {
      alert('❌ No exercises found to create a plan. Make sure the exercises still exist in your exercise library.')
      return
    }

    await trainingplanStore.addTrainingplan({
      name: planName.trim(),
      description: `Created from workout on ${formatDate(session.date)}`,
      exercises
    })
    alert('✅ Workout plan created successfully!')
  } catch (error) {
    console.error('Failed to save workout as plan:', error)
    alert('❌ Failed to create workout plan. Please try again.')
  }
}

async function deleteWorkout(id: number) {
  if (!confirm('Are you sure you want to delete this workout?')) {
    return
  }

  try {
    await $fetch(`http://localhost:5055/api/workout/${id}`, {
      method: 'DELETE'
    })
    
    sessions.value = sessions.value.filter(s => s.id !== id)
    
    if (selectedSession.value?.id === id) {
      selectedSession.value = null
    }
  } catch (error) {
    console.error('Error deleting workout:', error)
    alert('Failed to delete workout. Please try again.')
  }
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('et-EE')
}
function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}
</script>

<style scoped>
.table-row:hover {
  background-color: #f9fafb;
}
</style>