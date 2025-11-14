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

      <!-- Training Plans Section -->
      <section class="mb-10 bg-gradient-to-br from-slate-50 to-white dark:from-slate-900 dark:to-slate-950 py-8 px-4 rounded-3xl">
        <h1 class="text-3xl font-bold mb-6 text-green-600">Training Plans</h1>

        <NuxtLink to="/addtrainingplans">
          <button class="mb-4 px-3 py-2 bg-green-500 hover:bg-green-600 text-white text-sm font-medium rounded-md shadow transition">
            New Training Plan
          </button>
        </NuxtLink>

        <!-- Search Plans -->
        <div class="mb-4 relative w-full">
          <input
            v-model="searchQuery"
            type="text"
            placeholder="Search training plan..."
            @focus="dropdownOpen = true"
            @blur="hideDropdown"
            class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
          />

          <!-- Dropdown -->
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

          <!-- Start Selected Plan -->
          <button
            :disabled="!selectedPlanId"
            class="mt-4 px-4 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed"
            @click="startSelectedPlan"
          >
            ▶ Start Selected Plan
          </button>
        </div>
      </section>

      <!-- Workout Builder Component -->
      <WorkoutBuilder />
    </div>
  </div>
</template>

<script setup lang="ts">
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import WorkoutBuilder from '~/components/WorkoutBuilder.vue'
import { ref, computed, onMounted } from 'vue'
import { useActiveWorkoutStore } from '~/stores/activeWorkout'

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
  setTimeout(() => dropdownOpen.value = false, 200)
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
</script>