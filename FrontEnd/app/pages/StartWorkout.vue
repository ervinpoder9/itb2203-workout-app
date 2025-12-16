<template>
  <div class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">
      <div class="flex items-center justify-between mb-2">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <ToDashboardButton />
        </div>
        <LogoutButton />
      </div>

      <section class="mb-10 bg-linear-to-br from-slate-50 to-white dark:from-slate-900 dark:to-slate-950 py-8 px-4 rounded-3xl">
        <h2 class="text-3xl font-bold mb-3 text-green-600">Training Plans</h2>
        <NuxtLink to="/addtrainingplans">
          <button class="mb-4 px-3 py-2 bg-green-500 hover:bg-green-600 text-white text-sm font-semibold rounded-md shadow transition">
            + New Training Plan
          </button>
        </NuxtLink>

        <div class="mb-4 relative w-full">
          <input v-model="searchQuery" type="text" placeholder="Search training plan..." class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" @focus="dropdownOpen = true" @blur="hideDropdown">
          <ul v-show="dropdownOpen && filteredPlans.length > 0" class="absolute z-10 w-full mt-1 border rounded-lg bg-white dark:bg-slate-800 max-h-48 overflow-y-auto">
            <li v-for="plan in filteredPlans" :key="plan.id" class="px-3 py-2 hover:bg-green-100 dark:hover:bg-slate-700 cursor-pointer" @mousedown.prevent="selectPlan(plan)">
              {{ plan.name }}
            </li>
            <li v-if="filteredPlans.length === 0" class="px-3 py-2 text-gray-500">No plans found.</li>
          </ul>
          <button :disabled="!selectedPlanId" class="mt-4 px-4 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed" @click="startSelectedPlan">
            Start Selected Plan
          </button>
        </div>
      </section>

      <section class="mt-12">
        <h2 class="text-3xl font-bold mb-3 text-green-600">Start New Workout</h2>

        <AddExercisesButton />

        <div class="grid md:grid-cols-2 gap-6 mt-3 mb-6">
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
            <input v-model="exerciseSearchQuery" type="text" placeholder="Search exercise..." class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" @focus="exerciseDropdownOpen = true" @blur="hideExerciseDropdown">
            <ul v-show="exerciseDropdownOpen" class="absolute z-10 w-full mt-1 border rounded-lg bg-white dark:bg-slate-800 max-h-48 overflow-y-auto">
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

          <div class="mb-6">
            <label class="block text-sm font-medium mb-1">
              Workout name
            </label>
            <input
              v-model="workoutName"
              type="text"
              placeholder="e.g. Push day / Leg day"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700"
            />
          </div>

          <div v-if="workoutExercises.length === 0" class="text-gray-500 text-center py-8">
            No exercises added yet. Add some exercises to start your workout!
          </div>

          <div v-else class="space-y-6">
            <div v-for="(item, index) in workoutExercises" :key="index" class="border border-gray-200 dark:border-slate-700 rounded-xl p-4 shadow-sm">
              <div class="flex justify-between items-start mb-3">
                <div class="flex items-center gap-2">
                  <button 
                    @click="toggleCollapse(index)"
                    class="text-gray-600 dark:text-gray-400 hover:text-green-600 dark:hover:text-green-400 transition"
                    :title="collapsedExercises.has(index) ? 'Expand' : 'Collapse'"
                  >
                    <svg 
                      xmlns="http://www.w3.org/2000/svg" 
                      class="h-6 w-6 transition-transform"
                      :class="collapsedExercises.has(index) ? 'rotate-180' : ''"
                      fill="none" 
                      viewBox="0 0 24 24" 
                      stroke="currentColor"
                    >
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
                    </svg>
                  </button>
                  <h3 class="text-lg font-semibold">{{ item.exercise.name }}</h3>
                </div>
                <button class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm transition" @click="removeExercise(index)">
                  Remove
                </button>
              </div>

              <div v-show="!collapsedExercises.has(index)" class="space-y-4">
                <div v-for="(set, sIndex) in item.sets" :key="sIndex" class="grid sm:grid-cols-5 gap-4 items-end">
                  <div>
                    <label class="block text-sm font-medium mb-1">Weight</label>
                    <input v-model="set.weight" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1">Reps</label>
                    <input v-model="set.reps" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1">Time</label>
                    <input v-model="set.time" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1">Distance</label>
                    <input v-model="set.distance" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
                  </div>
                  <button class="px-3 py-2 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm transition" @click="removeSet(index, sIndex)">
                    Remove Set
                  </button>
                </div>

                <div class="mt-2 flex gap-2">
                  <button class="px-4 py-2 bg-green-500 hover:bg-green-600 text-white rounded-lg text-sm transition" @click="addSet(index)">
                    + Add Set
                  </button>
                  <button class="px-4 py-2 bg-green-500 hover:bg-green-600 text-white rounded-lg text-sm transition" @click="openHistory(item.exercise.name)">
                    History
                  </button>
                </div>

                <div
                  v-if="openHistoryExercise === item.exercise.name"
                  class="mt-8 bg-white dark:bg-slate-800 border border-gray-200 dark:border-slate-700 rounded-2xl p-6 shadow-md transition">
                  
                  <div v-if="loadingHistory" class="text-center py-4 text-sm text-gray-500 dark:text-gray-400">
                    Loading history...
                  </div>

                  <div v-else class="overflow-x-auto rounded-xl border border-gray-200 dark:border-slate-700">
                    <table class="w-full text-sm">
                      <thead class="bg-green-100 dark:bg-slate-700">
                        <tr>
                          <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Exercise</th>
                          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Set</th>
                          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Weight</th>
                          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Reps</th>
                          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Time</th>
                          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Distance</th>
                        </tr>
                      </thead>
                      <tbody>
                        <tr
                          v-for="(row, index) in normalizedRows"
                          :key="index"
                          class="border-t border-gray-200 dark:border-slate-700"
                          :class="row.groupId % 2 === 0 ? 'bg-gray-100 dark:bg-slate-700/40' : 'bg-white dark:bg-slate-800/40'"
                        >
                          <td class="p-3 font-medium text-gray-900 dark:text-gray-200">
                            <span v-if="isFirstInGroup(index)">
                              {{ row.exerciseName }}
                            </span>
                          </td>
                          <td class="p-3 text-center text-gray-800 dark:text-gray-300">{{ row.setNumber }}</td>
                          <td class="p-3 text-center text-gray-800 dark:text-gray-300">{{ row.weight }}</td>
                          <td class="p-3 text-center text-gray-800 dark:text-gray-300">{{ row.reps }}</td>
                          <td class="p-3 text-center text-gray-800 dark:text-gray-300">{{ row.time }}</td>
                          <td class="p-3 text-center text-gray-800 dark:text-gray-300">{{ row.distance }}</td>
                        </tr>
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>
      <div v-if="activeWorkout.workoutExercises.length > 0" class="flex flex-col sm:flex-row gap-4 mt-8 pt-6 border-t dark:border-slate-700">
        <button class="flex-1 px-6 py-3 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold shadow-md transition" @click="saveWorkout">
          Save Workout
        </button>
        <button class="flex-1 px-6 py-3 bg-gray-500 hover:bg-gray-600 text-white rounded-lg font-semibold shadow-md transition" @click="discardWorkout">
          Discard
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import { ref, computed, onMounted } from 'vue'
import { useWorkoutStore, ExerciseCategory, ExerciseIntensity } from '@/stores/exercises'
import { useActiveWorkoutStore } from '~/stores/activeWorkout'
import { useRouter, useRoute } from 'vue-router'

definePageMeta({ middleware: 'auth' })

const workoutStore = useWorkoutStore()
const activeWorkout = useActiveWorkoutStore()
const router = useRouter()
const route = useRoute()

const selectedExerciseId = ref<number | ''>('')
const exerciseSearchQuery = ref('')
const exerciseDropdownOpen = ref(false)
const selectedCategory = ref<string>('')
const selectedIntensity = ref<string>('')
const searchQuery = ref('')
const dropdownOpen = ref(false)
const selectedPlanId = ref<number | ''>('')
const workoutName = ref("")

const openHistoryExercise = ref<string | null>(null)
const exerciseHistory = ref<any[]>([])
const loadingHistory = ref(false)

const workoutExercises = computed(() => activeWorkout.workoutExercises)
const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))

const plans = ref<{ id: number; name: string; createdAt: string }[]>([])

const collapsedExercises = ref<Set<number>>(new Set())

onMounted(async () => {
  sessionStorage.setItem('visitedStartWorkout', 'true')
  const { $api } = useNuxtApp()
  await workoutStore.fetchExercises()
  
  const workouts: any = await $api('/api/workout')
  const workoutCount = workouts.length || 0
  workoutName.value = `Workout ${workoutCount + 1}`
  
  const response: any = await $api('/api/workoutplans')
  plans.value = response
  const planId = route.query.plan

  if (planId) {
    const details: any = await $api(`/api/workoutplans/${planId}/details`)
    details.exercises.forEach((ex: any) => activeWorkout.addExercise(ex))
    selectedPlanId.value = Number(planId)
    searchQuery.value = details.name
  }
})

const availableExercises = computed(() => {
  let filtered = workoutStore.exercises
  if (selectedCategory.value) filtered = filtered.filter(ex => ex.category === selectedCategory.value)
  if (selectedIntensity.value) filtered = filtered.filter(ex => ex.intensity === selectedIntensity.value)
  return filtered
})

const filteredExercises = computed(() =>
  availableExercises.value.filter(ex =>
    ex.name.toLowerCase().includes(exerciseSearchQuery.value.toLowerCase())
  )
)

const filteredPlans = computed(() =>
  plans.value.filter(p =>
    p.name.toLowerCase().includes(searchQuery.value.toLowerCase())
  )
)

function selectExercise(exercise: { id: number; name: string }) {
  exerciseSearchQuery.value = exercise.name
  selectedExerciseId.value = exercise.id
  exerciseDropdownOpen.value = false
}

function hideExerciseDropdown() {
  setTimeout(() => (exerciseDropdownOpen.value = false), 200)
}

function addExerciseToWorkout() {
  if (!selectedExerciseId.value) return
  const exercise = workoutStore.getExerciseById(Number(selectedExerciseId.value))
  if (exercise) activeWorkout.addExercise(exercise)
  selectedExerciseId.value = ''
  exerciseSearchQuery.value = ''
}

function removeExercise(index: number) {
  activeWorkout.removeExercise(index)
}

function addSet(i: number) {
  activeWorkout.addSet(i)
}

function removeSet(i: number, s: number) {
  activeWorkout.removeSet(i, s)
}

function hideDropdown() {
  setTimeout(() => (dropdownOpen.value = false), 200)
}

function selectPlan(plan: { id: number; name: string }) {
  selectedPlanId.value = plan.id
  searchQuery.value = plan.name
  dropdownOpen.value = false
}

async function startSelectedPlan() {
  if (!selectedPlanId.value) return
  const { $api } = useNuxtApp()
  const response: any = await $api(`/api/workoutplans/${selectedPlanId.value}/details`)
  response.exercises.forEach((ex: any) => activeWorkout.addExercise(ex))
}

function discardWorkout() {
  if (confirm('Discard current workout?')) activeWorkout.discardWorkout()
}

interface WorkoutExerciseDto {
  name: string
  weight?: string
  reps?: string
  time?: string
  distance?: string
}

interface WorkoutDto {
  date: string
  exercises: WorkoutExerciseDto[]
}

async function openHistory(exerciseName: string) {
  const { $api } = useNuxtApp()

  if (openHistoryExercise.value === exerciseName) {
    openHistoryExercise.value = null
    return
  }

  openHistoryExercise.value = exerciseName
  loadingHistory.value = true

  try {
    const workouts = await $api<WorkoutDto[]>('/api/workout')

    const rows: {
      exerciseName: string
      setNumber: number
      weight: string
      reps: string
      time: string
      distance: string
      date: string
    }[] = []

    workouts.forEach(workout => {
      workout.exercises
        .filter(ex => ex.name === exerciseName)
        .forEach(ex => {
          const weights = (ex.weight ?? '').split(',')
          const reps = (ex.reps ?? '').split(',')
          const times = (ex.time ?? '').split(',')
          const distances = (ex.distance ?? '').split(',')

          const maxSets = Math.max(
            weights.length,
            reps.length,
            times.length,
            distances.length
          )

          for (let i = 0; i < maxSets; i++) {
            rows.push({
              exerciseName: ex.name,
              setNumber: i + 1,
              weight: weights[i] || '',
              reps: reps[i] || '',
              time: times[i] || '',
              distance: distances[i] || '',
              date: workout.date,
            })
          }
        })
    })

    exerciseHistory.value = rows
      .sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime())
      .slice(0, 10)

  } finally {
    loadingHistory.value = false
  }
}

async function saveWorkout() {
  if (activeWorkout.workoutExercises.length === 0) return
  for (const workoutEx of activeWorkout.workoutExercises)
    if (workoutEx.sets.length === 0) return

  const workoutData = {
  name: workoutName.value,
  date: new Date().toISOString(),
  exercises: activeWorkout.workoutExercises.map(we => ({
    name: we.exercise.name,
    weight: we.sets.map(s => s.weight).join(","),
    reps: we.sets.map(s => s.reps).join(","),
    time: we.sets.map(s => s.time).join(","),
    distance: we.sets.map(s => s.distance).join(",")
  }))
  }

  const { $api } = useNuxtApp()
  await $api('/api/workout', { method: 'POST', body: workoutData })
  activeWorkout.discardWorkout()
  router.push('/workouthistory')
}

const normalizedRows = computed(() => {
  const rows: any[] = [];
  let groupId = 0;

  exerciseHistory.value.forEach((item) => {
    if (item.setNumber === 1) {
      groupId++;
    }

    rows.push({
      ...item,
      groupId,
    });
  });

  return rows;
});

const isFirstInGroup = (index: number) => {
  if (index === 0) return true;
  return (
    normalizedRows.value[index].groupId !==
    normalizedRows.value[index - 1].groupId
  );
};

function toggleCollapse(index: number) {
  if (collapsedExercises.value.has(index)) {
    collapsedExercises.value.delete(index)
  } else {
    collapsedExercises.value.add(index)
  }
  collapsedExercises.value = new Set(collapsedExercises.value)
}
</script>