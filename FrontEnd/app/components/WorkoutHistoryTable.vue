<template>
  <div
    class="max-w-6xl mx-auto px-2 sm:px-4 py-6 text-gray-800 dark:text-gray-100
      bg-gradient-to-br from-slate-50 via-white to-slate-100
      dark:from-slate-900 dark:via-slate-950 dark:to-slate-900
      min-h-screen"
  >
    <div class="mb-3 mt-2">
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
      class="overflow-x-auto rounded-xl shadow-lg border border-gray-200 dark:border-slate-700
        bg-white dark:bg-slate-800 transition"
    >
      <table class="min-w-full text-sm border-collapse table-auto">
        <thead class="bg-green-100 dark:bg-slate-700">
          <tr>
            <th class="p-2 sm:p-3 text-left font-semibold">Date</th>
            <th class="p-2 sm:p-3 text-left font-semibold">Time</th>
            <th class="p-2 sm:p-3 text-left font-semibold">Exercises</th>
            <th class="p-2 sm:p-3 text-right font-semibold">Actions</th>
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
              'border-t border-gray-200 dark:border-slate-700 transition cursor-pointer',
              index % 2 === 1 ? 'bg-gray-200 dark:bg-slate-700' : ''
            ]"
            @click="selectedSession = session"
          >
            <td class="p-2 sm:p-3 whitespace-nowrap">{{ formatDate(session.date) }}</td>
            <td class="p-2 sm:p-3 whitespace-nowrap">{{ formatTime(session.date) }}</td>

            <td class="p-2 sm:p-3">
              <span class="inline-block truncate max-w-[100px] sm:max-w-[200px]">
                {{ session.exercises.length }}
              </span>
            </td>

            <td class="p-2 sm:p-3 text-right">
              <div class="flex flex-col sm:flex-row gap-2 justify-end">
                <button
                  class="px-3 py-1 bg-green-500 hover:bg-green-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="saveAsPlan(session)"
                >
                  Save as Plan
                </button>
                <button
                  class="px-3 py-1 bg-gray-500 hover:bg-gray-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="navigateTo(`/edit/workoutHistory/${session.id}`)"
                >
                  Edit
                </button>
                <button
                  class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="deleteWorkout(session.id)"
                >
                  Delete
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
  class="mt-6 p-4 rounded-xl shadow-lg bg-white dark:bg-slate-800 overflow-x-auto"
>
  <h2 class="text-base sm:text-lg font-semibold mb-4">
    Workout Details ({{ formatDate(selectedSession.date) }} at {{ formatTime(selectedSession.date) }})
  </h2>

  <table class="min-w-full text-sm border-collapse table-fixed">
    <thead class="bg-green-50 dark:bg-slate-700">
      <tr>
        <th class="p-2 sm:p-3 text-left w-[20%]">Exercise</th>
        <th class="p-2 sm:p-3 text-left w-[10%]">Set</th>
        <th class="p-2 sm:p-3 text-left w-[15%]">Weight</th>
        <th class="p-2 sm:p-3 text-left w-[15%]">Reps</th>
        <th class="p-2 sm:p-3 text-left w-[15%]">Time</th>
        <th class="p-2 sm:p-3 text-left w-[15%]">Distance</th>
      </tr>
    </thead>

    <tbody>
      <template
        v-for="(exercise, exIndex) in selectedSession.exercises"
        :key="exercise.id ?? exIndex"
      >
        <tr
          v-for="(set, setIndex) in exercise.sets"
          :key="setIndex"
          :class="[
            exIndex % 2 === 0
              ? 'bg-white dark:bg-slate-800'
              : 'bg-gray-100 dark:bg-slate-700'
          ]"
        >
          <td class="p-2 sm:p-3 font-medium truncate">
            <span v-if="setIndex === 0">{{ exercise.name }}</span>
          </td>
          <td class="p-2 sm:p-3">{{ setIndex + 1 }}</td>
          <td class="p-2 sm:p-3">{{ set.weight }}</td>
          <td class="p-2 sm:p-3">{{ set.reps }}</td>
          <td class="p-2 sm:p-3">{{ set.time }}</td>
          <td class="p-2 sm:p-3">{{ set.distance }}</td>
        </tr>
      </template>
    </tbody>
  </table>
</div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, watch } from 'vue'
import { useWorkoutStore } from '@/stores/exercises'
import { useTrainingplanStore } from '@/stores/trainingplans'
import { navigateTo } from '#app'

interface SetEntry { reps: string; weight: string; time: string; distance: string }
interface ExerciseEntry { id: number; name: string; sets: SetEntry[] }
interface WorkoutSession { id: number; date: string; exercises: ExerciseEntry[] }

const sessions = ref<WorkoutSession[]>([])
const searchQuery = ref("")
const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()
const selectedSession = ref<WorkoutSession | null>(null)

onMounted(async () => {
  await Promise.all([
    workoutStore.fetchExercises(),
    fetchWorkouts()
  ])
})

async function fetchWorkouts() {
  const { $api } = useNuxtApp()
  const data = await $api<any[]>('/api/workout')

  sessions.value = data.map(workout => ({
    id: workout.id,
    date: workout.date,
    exercises: workout.exercises
      .sort((a: any, b: any) => a.id - b.id)
      .map((ex: any) => {
        const weights = ex.weight.split(',')
        const reps = ex.reps.split(',')
        const times = (ex.time ?? "").toString().split(',')
        const distances = (ex.distance ?? "").toString().split(',')

        const sets: SetEntry[] = []

        for (let i = 0; i < Math.max(weights.length, reps.length, times.length, distances.length); i++) {
          sets.push({
            weight: weights[i] || '',
            reps: reps[i] || '',
            time: times[i] || '',
            distance: distances[i] || ''
          })
        }
        return { id: ex.id, name: ex.name, sets }
      })
  }))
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

async function saveAsPlan(session: WorkoutSession) {
  const planName = prompt(`Enter a name for this workout plan (Workout from ${formatDate(session.date)}):`)
  if (!planName) return

  const exercises = session.exercises
    .map(ex => workoutStore.exercises.find(e => e.name === ex.name))
    .filter(ex => ex !== undefined)

  if (exercises.length === 0) return alert('No exercises found.')

  await trainingplanStore.addTrainingplan({
    name: planName.trim(),
    description: `Created from workout on ${formatDate(session.date)}`,
    exerciseIds: exercises.map(e => e.id)
  })

  alert('Workout plan created successfully!')
}

async function deleteWorkout(id: number) {
  const { $api } = useNuxtApp()
  if (!confirm('Are you sure you want to delete this workout?')) return
  await $api(`/api/workout/${id}`, { method: 'DELETE' })
  sessions.value = sessions.value.filter(s => s.id !== id)
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('et-EE')
}

function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}
</script>
