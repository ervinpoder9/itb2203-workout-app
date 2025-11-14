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
        <h2 class="text-3xl font-bold mb-6 text-green-600">Training Plans</h2>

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
        <h2 class="text-3xl font-bold mb-6 text-green-600">Start New Workout</h2>
        <WorkoutBuilder />
      </section>

      <div v-if="activeWorkout.workoutExercises.length > 0" class="flex flex-col sm:flex-row gap-4 mt-8 pt-6 border-t dark:border-slate-700">
        <button
          class="flex-1 px-6 py-3 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold shadow-md transition"
          @click="saveWorkout"
        >
          ✅ Save Workout
        </button>
        <button
          class="flex-1 px-6 py-3 bg-gray-500 hover:bg-gray-600 text-white rounded-lg font-semibold shadow-md transition"
          @click="discardWorkout"
        >
          🗑 Discard
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import WorkoutBuilder from '~/components/WorkoutBuilder.vue'
import { ref, computed, onMounted } from 'vue'
import { useActiveWorkoutStore } from '~/stores/activeWorkout'
import { useRouter } from 'vue-router'

interface TrainingPlan {
  id: number
  name: string
  createdAt: string
}

const plans = ref<TrainingPlan[]>([])
const selectedPlanId = ref<number | ''>('')
const searchQuery = ref('')
const dropdownOpen = ref(false)
const activeWorkout = useActiveWorkoutStore()
const router = useRouter()

const filteredPlans = computed(() =>
  plans.value.filter(p =>
    p.name.toLowerCase().includes(searchQuery.value.toLowerCase())
  )
)

onMounted(async () => {
  try {
    const response = await $fetch<TrainingPlan[]>('http://localhost:5055/api/workoutplans')
    plans.value = response
  } catch {
    plans.value = Array.from({ length: 5 }).map((_, i) => ({
      id: i + 1,
      name: `Workout Plan ${i + 1}`,
      createdAt: new Date().toISOString()
    }))
  }
})

function selectPlan(plan: TrainingPlan) {
  searchQuery.value = plan.name
  selectedPlanId.value = plan.id
  dropdownOpen.value = false
}

function hideDropdown() {
  setTimeout(() => (dropdownOpen.value = false), 200)
}

async function startSelectedPlan() {
  if (!selectedPlanId.value) return

  try {
    const response = await $fetch<{ id: number; name: string; exercises: any[] }>(
      `http://localhost:5055/api/workoutplans/${selectedPlanId.value}/details`
    )

    response.exercises.forEach(exercise => {
      activeWorkout.addExercise(exercise)
    })

    alert(`✅ Loaded ${response.exercises.length} exercises from plan: ${response.name}`)
  } catch (error) {
    console.error('❌ Failed to load plan details:', error)
    alert('Failed to load plan exercises.')
  }
}

function discardWorkout() {
  if (confirm('Discard current workout?')) activeWorkout.discardWorkout()
}

async function saveWorkout() {
  if (activeWorkout.workoutExercises.length === 0) {
    alert('Please add at least one exercise to the workout.')
    return
  }

  for (const workoutEx of activeWorkout.workoutExercises) {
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
      exercises: activeWorkout.workoutExercises.map(workoutEx => ({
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