<template>
  <div
    class="flex justify-center items-center min-h-screen
           bg-linear-to-br from-slate-50 via-white to-slate-100
           dark:from-slate-900 dark:via-slate-950 dark:to-slate-900
           text-gray-800 dark:text-gray-100"
  >
    <div
      class="bg-white dark:bg-slate-800 shadow-lg rounded-2xl p-8
             w-full max-w-4xl border border-green-200 dark:border-green-900"
    >
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">
        Create Training Plan
      </h2>

      <div class="space-y-6">
        <!-- Plan name -->
        <div>
          <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">
            Name of training plan
          </label>
          <input
            v-model="planName"
            type="text"
            placeholder="Enter plan name"
            class="w-full border rounded-lg px-3 py-2
                  dark:bg-slate-800 dark:border-slate-700
                  focus:ring-2 focus:ring-green-500 outline-none transition
                  border-red-500"
            :class="{ 'border-red-500': isDuplicateName }"
          />

          <p
            v-if="isDuplicateName"
            class="mt-1 text-sm text-red-500"
          >
            Training plan with this name already exists.
          </p>
        </div>

        <!-- Filters -->
        <div class="grid md:grid-cols-2 gap-6">
          <div>
            <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">
              Filter by Category
            </label>
            <select
              v-model="selectedCategory"
              class="w-full border rounded-lg px-3 py-2
                     dark:bg-slate-800 dark:border-slate-700
                     focus:ring-2 focus:ring-green-500 outline-none transition"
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
              class="w-full border rounded-lg px-3 py-2
                     dark:bg-slate-800 dark:border-slate-700
                     focus:ring-2 focus:ring-green-500 outline-none transition"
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

        <!-- Exercise search -->
        <div class="flex flex-col sm:flex-row gap-4 items-end">
          <div class="flex-1 relative w-full">
            <input
              v-model="exerciseSearchQuery"
              type="text"
              placeholder="Search exercise..."
              @focus="exerciseDropdownOpen = true"
              @blur="hideExerciseDropdown"
              class="w-full border rounded-lg px-3 py-2
                     dark:bg-slate-800 dark:border-slate-700
                     focus:ring-2 focus:ring-green-500 outline-none transition"
            />

            <ul
              v-show="exerciseDropdownOpen"
              class="absolute z-10 w-full mt-1 border rounded-lg
                     bg-white dark:bg-slate-800 max-h-48 overflow-y-auto"
            >
              <li
                v-for="exercise in filteredExercises"
                :key="exercise.id"
                class="px-3 py-2 hover:bg-green-100
                       dark:hover:bg-slate-700 cursor-pointer"
                @mousedown.prevent="selectExercise(exercise)"
              >
                {{ exercise.name }}
              </li>

              <li
                v-if="filteredExercises.length === 0"
                class="px-3 py-2 text-gray-500"
              >
                No exercises found.
              </li>
            </ul>
          </div>

          <button
            :disabled="!selectedExerciseId"
            class="px-6 py-3 bg-green-500 hover:bg-green-600
                   text-white font-semibold rounded-xl shadow-md transition
                   disabled:bg-gray-400 disabled:cursor-not-allowed"
            @click="addExerciseToWorkout"
          >
            Add to Plan
          </button>
        </div>

        <!-- Plan exercises -->
        <div class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6 mt-10">
          <h2 class="text-xl font-semibold mb-4 text-green-600">
            Plan Exercises
          </h2>

          <div
            v-if="workoutExercises.length === 0"
            class="text-gray-500 text-center py-8"
          >
            No exercises added yet.
          </div>

          <div v-else class="space-y-4">
            <div
              v-for="(item, index) in workoutExercises"
              :key="index"
              class="flex justify-between items-center
                     border border-gray-200 dark:border-slate-700
                     rounded-xl p-4 shadow-sm"
            >
              <h3 class="text-lg font-semibold">
                {{ item.exercise.name }}
              </h3>
              <button
                class="px-3 py-1 bg-red-500 hover:bg-red-600
                       text-white rounded-lg text-sm transition"
                @click="removeExercise(index)"
              >
                Remove
              </button>
            </div>
          </div>
        </div>

        <!-- Actions -->
        <div class="flex justify-between mt-6">
          <button
            :disabled="saving"
            class="px-6 py-3 bg-green-600 hover:bg-green-700
                   text-white rounded-lg font-semibold shadow-md transition"
            @click="saveTrainingPlan"
          >
            {{ saving ? 'Saving...' : 'Create' }}
          </button>

          <button
            class="px-6 py-3 bg-gray-200 dark:bg-slate-700
                   dark:text-gray-100 hover:bg-gray-300
                   dark:hover:bg-slate-600 rounded-lg
                   font-semibold shadow-md transition"
            @click="cancelTrainingPlan"
          >
            Cancel
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useTrainingplanStore } from '@/stores/trainingplans'
import { useActiveWorkoutStore } from '@/stores/activeWorkout'
import {
  useWorkoutStore,
  ExerciseCategory,
  ExerciseIntensity
} from '@/stores/exercises'
import { storeToRefs } from 'pinia'

const trainingPlanStore = useTrainingplanStore()
const { trainingplans } = storeToRefs(trainingPlanStore)
const router = useRouter()
const { addTrainingplan } = useTrainingplanStore()
const activeWorkout = useActiveWorkoutStore()
const workoutStore = useWorkoutStore()

const planName = ref('')
const saving = ref(false)

const selectedExerciseId = ref<number | ''>('')
const exerciseSearchQuery = ref('')
const exerciseDropdownOpen = ref(false)

const selectedCategory = ref('')
const selectedIntensity = ref('')

const workoutExercises = computed(() => activeWorkout.workoutExercises)

const categoryOptions = Object.values(ExerciseCategory).map(label => ({
  label,
  value: label
}))

const intensityOptions = Object.values(ExerciseIntensity).map(label => ({
  label,
  value: label
}))

onMounted(async () => {
  await workoutStore.fetchExercises()
})

const availableExercises = computed(() => {
  let filtered = workoutStore.exercises

  if (selectedCategory.value) {
    filtered = filtered.filter(ex => ex.category === selectedCategory.value)
  }

  if (selectedIntensity.value) {
    filtered = filtered.filter(ex => ex.intensity === selectedIntensity.value)
  }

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

function hideExerciseDropdown() {
  setTimeout(() => {
    exerciseDropdownOpen.value = false
  }, 200)
}

function addExerciseToWorkout() {
  if (!selectedExerciseId.value) return

  const exercise = workoutStore.getExerciseById(
    Number(selectedExerciseId.value)
  )

  if (exercise) {
    activeWorkout.addExercise(exercise)
  }

  selectedExerciseId.value = ''
  exerciseSearchQuery.value = ''
}

function removeExercise(index: number) {
  activeWorkout.removeExercise(index)
}

async function saveTrainingPlan() {
  if (!planName.value) {
    alert('Please enter a name for the training plan.')
    return
  }

  if (activeWorkout.workoutExercises.length === 0) {
    alert('Please add at least one exercise.')
    return
  }

   if (isDuplicateName.value) {
    alert('Training plan with this name already exists.')
    return
  }

  saving.value = true

  try {
    await addTrainingplan({
      name: planName.value,
      exerciseIds: activeWorkout.workoutExercises.map(
        ex => ex.exercise.id
      )
    } as any)

    activeWorkout.discardWorkout()
    router.back()
  } catch (err) {
    console.error(err)
    alert('Failed to save training plan.')
  } finally {
    saving.value = false
  }
}

function cancelTrainingPlan() {
  if (confirm('Discard changes?')) {
    activeWorkout.discardWorkout()
    router.back()
  }
}

const normalizedPlanName = computed(() =>
  planName.value.trim().toLowerCase()
)

const isDuplicateName = computed(() =>
  trainingplans.value.some(
    p => p.name.trim().toLowerCase() === normalizedPlanName.value
  )
)

</script>
