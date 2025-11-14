<template>
  <div class="min-h-screen bg-gradient-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">
      <div class="flex items-center justify-between mb-2">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <ToDashboardButton />
        </div>
        <LogoutButton />
      </div>

      <section class="mb-10 bg-gradient-to-br from-slate-50 to-white dark:from-slate-900 dark:to-slate-950 py-8 px-4 rounded-3xl">
        <h1 class="text-3xl font-bold mb-6 text-green-600">Trainingplans</h1>

        <NuxtLink to="/addtrainingplans">
          <button class="mb-4 px-3 py-2 bg-green-500 hover:bg-green-600 text-white text-sm font-medium rounded-md shadow transition">
            New Trainingplan
          </button>
        </NuxtLink>

        <div class="mb-4 relative w-full">
          <input
            v-model="searchQuery"
            type="text"
            placeholder="Search training plan..."
            @focus="dropdownOpen = true"
            @blur="hideDropdown"
            class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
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
            <li v-if="filteredPlans.length === 0" class="px-3 py-2 text-gray-500">
              No plans found.
            </li>
          </ul>

          <button
            :disabled="!selectedPlanId"
            class="mt-4 px-4 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed"
            @click="startSelectedPlan"
          >
            ▶ Start Selected Plan
          </button>
        </div>
      </section>

      <section class="mt-12">
        <h1 class="text-3xl font-bold mb-6 text-green-600">Start New Workout</h1>
        <AddExercisesButton class="mb-6" />

        <div class="grid md:grid-cols-2 gap-6 mb-6">
          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">
              Filter by Category
            </label>
            <select
              v-model="selectedCategory"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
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
          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">
              Filter by Intensity
            </label>
            <select
              v-model="selectedIntensity"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
            >
              <option value="">All intensities</option>
              <option
                v-for="int in intensityOptions"
                :key="int.value"
                :value="int.value"
              >
                {{ int.label }}
              </option>
            </select>
          </div>
        </div>

        <div class="flex flex-col sm:flex-row gap-4 items-end">
          <div class="flex-1 relative w-full">
            <input
              v-model="exerciseSearchQuery"
              type="text"
              placeholder="Search exercise..."
              @focus="exerciseDropdownOpen = true"
              @blur="hideExerciseDropdown"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
            />

            <ul
              v-show="exerciseDropdownOpen && filteredExercises.length > 0"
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
              <li v-if="filteredExercises.length === 0" class="px-3 py-2 text-gray-500">
                No exercises found.
              </li>
            </ul>
          </div>

          <button
            :disabled="!selectedExerciseId"
            class="px-6 py-3 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-xl shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed"
            @click="addExerciseToWorkout"
          >
            + Add to Workout
          </button>
        </div>

        <div class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6 mt-10">
          <h2 class="text-xl font-semibold mb-4 text-green-600">Workout Exercises</h2>

          <div v-if="workoutExercises.length === 0" class="text-gray-500 text-center py-8">
            No exercises added yet. Add some exercises to start your workout!
          </div>

          <div v-else class="space-y-6">
            <div
              v-for="(item, index) in workoutExercises"
              :key="index"
              class="border border-gray-200 dark:border-slate-700 rounded-xl p-4 shadow-sm"
            >
              <div class="flex justify-between items-start mb-3">
                <h3 class="text-lg font-semibold">{{ item.exercise.name }}</h3>
                <button
                  class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm transition"
                  @click="removeExercise(index)"
                >
                  Remove
                </button>
              </div>

              <div class="space-y-4">
                <div
                  v-for="(set, sIndex) in item.sets"
                  :key="sIndex"
                  class="grid sm:grid-cols-4 gap-4 items-end"
                >
                  <div>
                    <label class="block text-sm font-medium mb-1 text-gray-600 dark:text-gray-300">
                      Set {{ sIndex + 1 }} – Weight (kg)
                    </label>
                    <input
                      v-model="set.weight"
                      type="number"
                      placeholder="e.g. 50"
                      class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
                    >
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1 text-gray-600 dark:text-gray-300">
                      Reps
                    </label>
                    <input
                      v-model="set.reps"
                      type="number"
                      placeholder="e.g. 10"
                      class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
                    >
                  </div>
                  <div>
                    <label class="block text-sm font-medium mb-1 text-gray-600 dark:text-gray-300">
                      Time (sec)
                    </label>
                    <input
                      v-model="set.time"
                      type="number"
                      placeholder="e.g. 60"
                      class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
                    >
                  </div>

                  <button
                    class="px-3 py-2 bg-red-400 hover:bg-red-500 text-white rounded-lg text-sm transition"
                    @click="removeSet(index, sIndex)"
                  >
                    Remove Set
                  </button>
                </div>

                <button
                  class="mt-2 px-4 py-2 bg-blue-500 hover:bg-blue-600 text-white rounded-lg text-sm transition"
                  @click="addSet(index)"
                >
                  + Add Set
                </button>
              </div>
            </div>
          </div>

          <div v-if="workoutExercises.length > 0" class="flex flex-col sm:flex-row gap-4 mt-8 pt-6 border-t dark:border-slate-700">
            <button
              class="flex-1 px-6 py-3 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold shadow-md transition"
              @click="saveWorkout"
            >
              Save Workout
            </button>
            <button
              class="flex-1 px-6 py-3 bg-gray-500 hover:bg-gray-600 text-white rounded-lg font-semibold shadow-md transition"
              @click="discardWorkout"
            >
              🗑 Discard Workout
            </button>
          </div>
        </div>
      </section>
    </div>
  </div>
</template>

<script setup lang="ts">
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import AddExercisesButton from '~/components/AddExercisesButton.vue'
import { useWorkoutStore, ExerciseCategory, ExerciseIntensity } from '@/stores/exercises'
import { useActiveWorkoutStore } from '~/stores/activeWorkout'

definePageMeta({
  layout: 'default',
  middleware: 'auth'
})

interface Trainingplan {
  id: number
  name: string
  createdAt: string
}

const router = useRouter()
const plans = ref<Trainingplan[]>([])
const selectedPlanId = ref<number | ''>('')
const searchQuery = ref('')
const dropdownOpen = ref(false)

const exerciseSearchQuery = ref('')
const exerciseDropdownOpen = ref(false)

const workoutStore = useWorkoutStore()
const selectedExerciseId = ref<number | ''>('')
const selectedCategory = ref<string>('')
const selectedIntensity = ref<string>('')
const activeWorkout = useActiveWorkoutStore()
const workoutExercises = computed(() => activeWorkout.workoutExercises)

const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))
const sortOrder = ref<'asc' | 'desc'>('asc')

const availableExercises = computed(() => {
  let filtered = workoutStore.exercises
  if (selectedCategory.value)
    filtered = filtered.filter(ex => ex.category === selectedCategory.value)
  if (selectedIntensity.value)
    filtered = filtered.filter(ex => ex.intensity === selectedIntensity.value)
  return [...filtered].sort((a, b) =>
    sortOrder.value === 'asc' ? a.name.localeCompare(b.name) : b.name.localeCompare(a.name)
  )
})

const filteredPlans = computed(() =>
  plans.value.filter(p =>
    p.name.toLowerCase().includes(searchQuery.value.toLowerCase())
  )
)

const filteredExercises = computed(() =>
  availableExercises.value.filter(ex =>
    ex.name.toLowerCase().includes(exerciseSearchQuery.value.toLowerCase())
  )
)

onMounted(async () => {
  await workoutStore.fetchExercises()
  try {
    const response = await $fetch<Trainingplan[]>('http://localhost:5055/api/workoutplans')
    plans.value = response
  } catch {
    plans.value = Array.from({ length: 12 }).map((_, i) => ({
      id: i + 1,
      name: `Workout Plan ${i + 1}`,
      createdAt: new Date().toISOString()
    }))
  }
})

function selectPlan(plan: Trainingplan) {
  searchQuery.value = plan.name
  selectedPlanId.value = plan.id
  dropdownOpen.value = false
}

function hideDropdown() {
  setTimeout(() => dropdownOpen.value = false, 200)
}

function selectExercise(exercise: { id: number; name: string }) {
  exerciseSearchQuery.value = exercise.name
  selectedExerciseId.value = exercise.id
  exerciseDropdownOpen.value = false
}

function hideExerciseDropdown() {
  setTimeout(() => exerciseDropdownOpen.value = false, 200)
}

async function startSelectedPlan() {
  if (!selectedPlanId.value) return;

  try {
    const response = await $fetch<{ id: number; name: string; exercises: any[] }>(
      `http://localhost:5055/api/workoutplans/${selectedPlanId.value}/details`
    );

    response.exercises.forEach(exercise => {
      activeWorkout.addExercise(exercise);
    });

    alert(`✅ Loaded ${response.exercises.length} exercises from plan: ${response.name}`);
  } catch (error) {
    console.error('❌ Failed to load plan details:', error);
    alert('Failed to load plan exercises.');
  }
}

function addExerciseToWorkout() {
  if (!selectedExerciseId.value) return
  const exercise = workoutStore.getExerciseById(Number(selectedExerciseId.value))
  if (exercise) activeWorkout.addExercise(exercise)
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
  if (workoutExercises.value.length === 0) {
    alert('Please add at least one exercise to the workout.')
    return
  }

  for (const workoutEx of workoutExercises.value) {
    if (workoutEx.sets.length === 0) {
      alert('Each exercise must have at least one set.')
      return
    }
    for (const set of workoutEx.sets) {
      if (!set.weight && !set.reps && !set.time) {
        alert('Please fill in at least one value for weight, reps, or time.')
        return
      }
    }
  }

  try {
    const workoutData = {
      date: new Date().toISOString(),
      exercises: workoutExercises.value.map(workoutEx => ({
        id: workoutEx.exercise.id,
        name: workoutEx.exercise.name,
        weight: workoutEx.sets.map(s => s.weight || '').join(','),
        reps: workoutEx.sets.map(s => s.reps || '').join(','),
        time: workoutEx.sets.map(s => s.time || '').join(',')
      }))
    }
    await $fetch('http://localhost:5055/api/workout', {
      method: 'POST',
      body: workoutData
    })
    alert('✅ Workout saved successfully!')
    activeWorkout.discardWorkout()
    router.push('/workouthistory')
  } catch (error) {
    console.error('❌ Failed to save workout:', error)
    alert('Failed to save workout. Please try again.')
  }
}
</script>