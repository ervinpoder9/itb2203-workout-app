<template>
  <div class="min-h-screen bg-gradient-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">
      
      <!-- Header -->
      <div class="flex items-center justify-between mb-2">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <ToDashboardButton />
        </div>
        <LogoutButton />
      </div>

      <!-- Training Plans -->
      <section class="mb-10 bg-gradient-to-br from-slate-50 to-white dark:from-slate-900 dark:to-slate-950 py-8 px-4 rounded-3xl">
        <h2 class="text-3xl font-bold mb-3 text-green-600">Training Plans</h2>
        <NuxtLink to="/addtrainingplans">
          <button class="mb-4 px-3 py-2 bg-green-500 hover:bg-green-600 text-white text-sm font-medium rounded-md shadow transition">
            New Training Plan
          </button>
        </NuxtLink>

        <div class="mb-4 relative w-full">
          <input 
            v-model="searchQuery" 
            type="text" 
            placeholder="Search training plan..."
            class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
            @focus="dropdownOpen = true" 
            @blur="hideDropdown" 
          />

          <ul 
            v-show="dropdownOpen && filteredPlans.length > 0"
            class="absolute z-10 w-full mt-1 border rounded-lg bg-white dark:bg-slate-800 max-h-48 overflow-y-auto"
          >
            <li 
              v-for="plan in filteredPlans"
              :key="plan.id"
              class="px-3 py-2 hover:bg-green-100 dark:hover:bg-slate-700 cursor-pointer"
              @mousedown.prevent="selectPlan(plan)"
            >
              {{ plan.name }}
            </li>
            <li v-if="filteredPlans.length === 0" class="px-3 py-2 text-gray-500">No plans found.</li>
          </ul>

          <button 
            :disabled="!selectedPlanId"
            class="mt-4 px-4 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed"
            @click="startSelectedPlan"
          >
            Start Selected Plan
          </button>
        </div>
      </section>

      <!-- Workout -->
      <section class="mt-12">
        <h2 class="text-3xl font-bold mb-3 text-green-600">Start New Workout</h2>

        <AddExercisesButton />

        <!-- Filters -->
        <div class="grid md:grid-cols-2 gap-6 mt-3 mb-6">
          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Filter by Category</label>
            <select
              v-model="selectedCategory"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700"
            >
              <option value="">All categories</option>
              <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">{{ cat.label }}</option>
            </select>
          </div>

          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Filter by Intensity</label>
            <select
              v-model="selectedIntensity"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700"
            >
              <option value="">All intensities</option>
              <option v-for="int in intensityOptions" :key="int.value" :value="int.value">{{ int.label }}</option>
            </select>
          </div>
        </div>

        <!-- Exercise Search -->
        <div class="flex flex-col sm:flex-row gap-4 items-end">
          <div class="flex-1 relative w-full">
            <input
              v-model="exerciseSearchQuery"
              type="text"
              placeholder="Search exercise..."
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500"
              @focus="exerciseDropdownOpen = true"
              @blur="hideExerciseDropdown"
            />

            <ul 
              v-show="exerciseDropdownOpen"
              class="absolute z-10 w-full mt-1 border rounded-lg bg-white dark:bg-slate-800 max-h-48 overflow-y-auto"
            >
              <li 
                v-for="exercise in filteredExercises"
                :key="exercise.id"
                class="px-3 py-2 hover:bg-green-100 dark:hover:bg-slate-700 cursor-pointer"
                @mousedown.prevent="selectExercise(exercise)"
              >
                {{ exercise.name }}
              </li>

              <li v-if="filteredExercises.length === 0" class="px-3 py-2 text-gray-500">No exercises found.</li>
            </ul>
          </div>

          <button 
            :disabled="!selectedExerciseId"
            class="px-6 py-3 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-xl shadow-md transition disabled:bg-gray-400"
            @click="addExerciseToWorkout"
          >
            + Add to Workout
          </button>
        </div>

        <!-- Workout Exercise List -->
        <div class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6 mt-10">
          <h2 class="text-xl font-semibold mb-4 text-green-600">Workout Exercises</h2>

          <div v-if="workoutExercises.length === 0" class="text-gray-500 text-center py-8">
            No exercises added yet.
          </div>

          <div v-else class="space-y-6">
            <div
              v-for="(item, index) in workoutExercises"
              :key="index"
              class="border border-gray-200 dark:border-slate-700 rounded-xl p-4 shadow-sm"
            >
              <div class="flex justify-between items-start mb-3">
                <h3 class="text-lg font-semibold">{{ item.exercise.name }}</h3>

                <div class="flex gap-2">
                  <button 
                    class="px-3 py-1 bg-blue-500 hover:bg-blue-600 text-white rounded-lg text-sm"
                    @click="showHistory(item.exercise.name)"
                  >
                    History
                  </button>

                  <button 
                    class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm"
                    @click="removeExercise(index)"
                  >
                    Remove
                  </button>
                </div>
              </div>

              <!-- Sets -->
              <div class="space-y-4">
                <div 
                  v-for="(set, sIndex) in item.sets"
                  :key="sIndex"
                  class="grid sm:grid-cols-5 gap-4 items-end"
                >
                  <div>
                    <label class="block text-sm font-medium mb-1">Weight</label>
                    <input v-model="set.weight" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700" />
                  </div>

                  <div>
                    <label class="block text-sm font-medium mb-1">Reps</label>
                    <input v-model="set.reps" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700" />
                  </div>

                  <div>
                    <label class="block text-sm font-medium mb-1">Time</label>
                    <input v-model="set.time" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700" />
                  </div>

                  <div>
                    <label class="block text-sm font-medium mb-1">Distance</label>
                    <input v-model="set.distance" type="text" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700" />
                  </div>

                  <button 
                    class="px-3 py-2 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm"
                    @click="removeSet(index, sIndex)"
                  >
                    Remove Set
                  </button>
                </div>

                <button 
                  class="mt-2 px-4 py-2 bg-green-500 hover:bg-green-600 text-white rounded-lg text-sm"
                  @click="addSet(index)"
                >
                  + Add Set
                </button>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Save Buttons -->
      <div v-if="activeWorkout.workoutExercises.length > 0" class="flex flex-col sm:flex-row gap-4 mt-8 pt-6 border-t dark:border-slate-700">
        <button 
          class="flex-1 px-6 py-3 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold shadow-md"
          @click="saveWorkout"
        >
          Save Workout
        </button>

        <button 
          class="flex-1 px-6 py-3 bg-gray-500 hover:bg-gray-600 text-white rounded-lg font-semibold shadow-md"
          @click="discardWorkout"
        >
          Discard
        </button>
      </div>

      <!-- HISTORY MODAL -->
      <div 
        v-if="showHistoryModal"
        class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm"
        @click.self="closeHistory"
      >
        <div class="bg-white dark:bg-slate-900 rounded-2xl shadow-2xl max-w-lg w-full max-h-[80vh] flex flex-col overflow-hidden">
          
          <!-- Modal Header -->
          <div class="p-4 border-b dark:border-slate-700 flex justify-between items-center bg-gray-50 dark:bg-slate-800">
            <h3 class="text-lg font-bold text-gray-800 dark:text-gray-100">History: {{ selectedHistoryExercise }}</h3>
            <button 
              class="text-gray-500 hover:text-gray-700 dark:text-gray-400 dark:hover:text-gray-200 text-2xl"
              @click="closeHistory"
            >
              &times;
            </button>
          </div>

          <!-- Modal Body -->
          <div class="p-6 overflow-y-auto space-y-4">

            <div v-if="historyLoading" class="text-center py-8 text-gray-500">
              Loading history...
            </div>

            <div v-else-if="historyData.length === 0" class="text-center py-8 text-gray-500">
              No history found for this exercise.
            </div>

            <!-- CORRECT HISTORY RENDER -->
            <div 
              v-else 
              v-for="(workout, idx) in historyData"
              :key="idx"
              class="border dark:border-slate-700 rounded-xl p-4 bg-gray-50 dark:bg-slate-800/50"
            >
              <div class="text-sm text-gray-500 dark:text-gray-400 mb-2 font-medium">
                {{ formatDate(workout.date) }}
              </div>

              <div class="space-y-1">
                <div 
                  v-for="(set, sIdx) in workout.sets"
                  :key="sIdx"
                  class="flex justify-between text-sm"
                >
                  <span class="font-semibold text-gray-700 dark:text-gray-300">Set {{ sIdx + 1 }}</span>

                  <span class="font-medium text-gray-900 dark:text-white">
                    {{ set.weight || '-' }} kg 
                    x {{ set.reps || '-' }} reps
                    <span v-if="set.time"> • {{ set.time }}s</span>
                    <span v-if="set.distance"> • {{ set.distance }}m</span>
                  </span>
                </div>
              </div>
            </div>

          </div>

          <!-- Modal Footer -->
          <div class="p-4 border-t dark:border-slate-700 bg-gray-50 dark:bg-slate-800 flex justify-end">
            <button 
              class="px-4 py-2 bg-gray-200 hover:bg-gray-300 dark:bg-slate-700 dark:hover:bg-slate-600 text-gray-800 dark:text-white rounded-lg"
              @click="closeHistory"
            >
              Close
            </button>
          </div>

        </div>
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

const historyData = ref<any[]>([])
const showHistoryModal = ref(false)
const historyLoading = ref(false)
const selectedHistoryExercise = ref('')

const workoutExercises = computed(() => activeWorkout.workoutExercises)
const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))

const plans = ref<{ id: number; name: string; createdAt: string }[]>([])

onMounted(async () => {
  const { $api } = useNuxtApp()
  await workoutStore.fetchExercises()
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

const filteredPlans = computed(() =>
  plans.value.filter(plan =>
    plan.name.toLowerCase().includes(searchQuery.value.toLowerCase())
  )
)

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

function selectExercise(exercise: { id: number; name: string }) {
  exerciseSearchQuery.value = exercise.name
  selectedExerciseId.value = exercise.id
  exerciseDropdownOpen.value = false
}

function hideDropdown() {
  setTimeout(() => (dropdownOpen.value = false), 200)
}

function hideExerciseDropdown() {
  setTimeout(() => (exerciseDropdownOpen.value = false), 200)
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

function discardWorkout() {
  if (confirm('Discard current workout?')) activeWorkout.discardWorkout()
}

async function saveWorkout() {
  if (activeWorkout.workoutExercises.length === 0) return
  for (const workoutEx of activeWorkout.workoutExercises)
    if (workoutEx.sets.length === 0) return

  const workoutData = {
    date: new Date().toISOString(),
    exercises: activeWorkout.workoutExercises.map(workoutEx => ({
      id: workoutEx.exercise.id,
      name: workoutEx.exercise.name,
      weight: workoutEx.sets.map(s => s.weight || '').join(','),
      reps: workoutEx.sets.map(s => s.reps || '').join(','),
      time: workoutEx.sets.map(s => s.time || '').join(','),
      distance: workoutEx.sets.map(s => s.distance || '').join(',')
    }))
  }

  const { $api } = useNuxtApp()
  await $api('/api/workout', { method: 'POST', body: workoutData })

  activeWorkout.discardWorkout()
  router.push('/workouthistory')
}

async function showHistory(exerciseName: string) {
  selectedHistoryExercise.value = exerciseName
  showHistoryModal.value = true
  historyLoading.value = true
  historyData.value = []

  try {
    const { $api } = useNuxtApp()
    const response: any = await $api(`/api/exercises/history/last3?name=${encodeURIComponent(exerciseName)}`)
    historyData.value = response
  } catch (e) {
    console.error("Failed to fetch history", e)
  } finally {
    historyLoading.value = false
  }
}

function closeHistory() {
  showHistoryModal.value = false
}

function formatDate(dateString: string) {
  if (!dateString) return ''
  return new Date(dateString).toLocaleDateString()
}
</script>
