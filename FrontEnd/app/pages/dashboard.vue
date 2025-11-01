<!-- Dashboard.vue -->
<template>
  <div class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">

      <!-- Welcome Section -->
      <section class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-6 flex-wrap">
        <div>
          <h1 class="text-3xl font-bold tracking-tight">
            Welcome back, <span class="text-green-500">{{ username }}</span>!
          </h1>
          <p class="text-gray-500 dark:text-gray-400 mt-1">
            Continue your training or review your recent results.
          </p>
        </div>

        <div class="flex flex-wrap items-center justify-end gap-4 sm:gap-6 mt-3 sm:mt-0">
          <button
            @click="navigateTo('/settings')"
            class="inline-flex items-center justify-center px-5 py-3 bg-slate-200 dark:bg-slate-700 hover:bg-slate-300 dark:hover:bg-slate-600 rounded-xl font-medium text-gray-700 dark:text-gray-200 shadow-sm transition-all duration-200 hover:-translate-y-0.5"
          >
            Settings
          </button>

          <button
            @click="startWorkout"
            class="inline-flex items-center justify-center px-6 py-3 bg-gradient-to-r from-green-500 to-green-600 hover:from-green-600 hover:to-green-700 text-white font-semibold rounded-xl shadow-md transition-all duration-200 hover:-translate-y-0.5"
          >
            🚀Start Workout
          </button>

          <LogoutButton
            class="inline-flex items-center justify-center px-5 py-3 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-xl shadow-md transition-all duration-200 hover:-translate-y-0.5"
          />
        </div>
      </section>

      <!-- Weekly Progress -->
      <section class="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div class="p-6 bg-white dark:bg-slate-800 rounded-2xl shadow-lg flex flex-col justify-between">
          <div>
            <h2 class="text-xl font-semibold mb-2">This Week’s Progress</h2>
            <p class="text-gray-500 dark:text-gray-400 mb-4">
              You’ve completed {{ workoutsDone }} / {{ weeklyGoal }} workouts this week
            </p>
            <div class="w-full bg-gray-200 dark:bg-slate-700 rounded-full h-3">
              <div
                class="h-3 rounded-full transition-all duration-500"
                :class="progressColor"
                :style="{ width: progressPercent + '%' }"
              ></div>
            </div>
          </div>
          <div class="text-right text-sm mt-3 text-gray-400">
            {{ Number(progressPercent || 0).toFixed(0) }}%
          </div>
        </div>

        <!-- Active Plan -->
        <div class="p-6 bg-white dark:bg-slate-800 rounded-2xl shadow-lg">
          <h2 class="text-xl font-semibold mb-2">Active Workout Plan</h2>
          <p class="text-gray-500 dark:text-gray-400 mb-4">
            {{ activePlan?.name || "No active plan selected" }}
          </p>
          <ul v-if="activePlan?.exercises?.length" class="space-y-2">
            <li
              v-for="(exercise, i) in activePlan.exercises"
              :key="i"
              class="flex justify-between items-center border-b border-slate-200 dark:border-slate-700 pb-2"
            >
              <span>{{ exercise.name }}</span>
              <span class="text-sm text-gray-400">{{ exercise.sets }}x{{ exercise.reps }}</span>
            </li>
          </ul>
          <p v-else class="text-gray-400">No exercises found.</p>
        </div>
      </section>

      <!-- Exercises Preview -->
      <section class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6">
        <div class="flex items-center justify-between mb-4">
          <h2 class="text-xl font-semibold">Exercises</h2>
          <NuxtLink
            to="/exercises"
            class="px-4 py-2 text-sm font-semibold text-green-500 hover:text-green-600 transition-colors"
          >
            More
          </NuxtLink>
        </div>

        <div v-if="limitedExercises.length === 0">
          <p class="text-gray-500 text-sm">No exercises available.</p>
        </div>

        <div v-else class="overflow-x-auto rounded-xl border">
          <table class="min-w-full text-sm">
            <thead class="bg-gray-50 dark:bg-slate-800/30">
              <tr>
                <th class="p-3 text-left">Name</th>
                <th class="p-3 text-left">Category</th>
                <th class="p-3 text-left">Intensity</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="ex in limitedExercises"
                :key="ex.id"
                class="border-t hover:bg-gray-50 dark:hover:bg-slate-700 cursor-pointer transition"
                @click="$router.push(`/exercises/${ex.id}`)"
              >
                <td class="p-3 font-medium">{{ ex.name }}</td>
                <td class="p-3">{{ ex.category }}</td>
                <td class="p-3">{{ ex.intensity }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>

      <!-- Workout History -->
      <section class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6">
        <div class="flex items-center justify-between mb-4">
          <h2 class="text-xl font-semibold">Workout History</h2>
          <button
            @click="viewHistory"
            class="px-4 py-2 text-sm font-semibold text-green-500 hover:text-green-600 transition-colors"
          >
            View All
          </button>
        </div>

        <div class="overflow-x-auto rounded-xl border">
          <table class="min-w-full text-sm">
            <thead class="bg-gray-50">
              <tr>
                <th class="p-3 text-left">Date</th>
                <th class="p-3 text-left">Time</th>
                <th class="p-3 text-left">Exercises</th>
              </tr>
            </thead>
            <tbody>
              <tr v-if="recentWorkouts.length === 0">
                <td colspan="3" class="p-3 text-center text-gray-500">
                  No workout history yet. Complete a workout to see it here!
                </td>
              </tr>
              <tr
                v-for="(workout, i) in recentWorkouts"
                :key="i"
                class="border-t hover:bg-gray-50 dark:hover:bg-slate-700 transition"
              >
                <td class="p-3">{{ formatDate(workout.date) }}</td>
                <td class="p-3">{{ formatTime(workout.date) }}</td>
                <td class="p-3">{{ workout.exercises?.length || 0 }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>

    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { navigateTo } from '#app'

const username = ref('')
const workoutsDone = ref(0)
const weeklyGoal = ref(5)
const activePlan = ref<any>(null)
const recentWorkouts = ref<any[]>([])

// ✅ Exercises preview
const exercises = ref<any[]>([])
const limitedExercises = computed(() => exercises.value.slice(0, 7))

const progressPercent = computed(() =>
  weeklyGoal.value > 0 ? (workoutsDone.value / weeklyGoal.value) * 100 : 0
)

const progressColor = computed(() => {
  if (progressPercent.value < 50) return 'bg-green-400'
  if (progressPercent.value < 80) return 'bg-green-500'
  return 'bg-gradient-to-r from-green-500 to-green-600'
})

const formatDate = (d: string) => new Date(d).toLocaleDateString('et-EE')
const formatTime = (d: string) =>
  new Date(d).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })

onMounted(async () => {
  try {
    // 👤 Kasutajanimi
    const storedUser = localStorage.getItem('username')
    if (storedUser && storedUser !== 'null' && storedUser !== 'undefined') {
      username.value = storedUser
    } else {
      const token = localStorage.getItem('token')
      if (token) {
        const userRes = await fetch('http://localhost:5055/api/auth/me', {
          headers: { Authorization: `Bearer ${token}` }
        })
        if (userRes.ok) {
          const user = await userRes.json()
          username.value = user.username || 'User'
          localStorage.setItem('username', username.value)
        } else {
          username.value = 'User'
        }
      } else {
        username.value = 'User'
      }
    }

    const storedGoal = localStorage.getItem('weeklyGoal')
    if (storedGoal) weeklyGoal.value = Number(storedGoal)

    const planRes = await fetch('http://localhost:5055/api/workoutplans/active')
    if (planRes.ok) activePlan.value = await planRes.json()

    const workoutsRes = await fetch('http://localhost:5055/api/workout')
    if (workoutsRes.ok) {
      const allWorkouts = await workoutsRes.json()
      recentWorkouts.value = allWorkouts.slice(0, 7)
    }

    const statsRes = await fetch('http://localhost:5055/api/stats/weekly')
    if (statsRes.ok) {
      const stats = await statsRes.json()
      workoutsDone.value = stats.completed
      if (!storedGoal) weeklyGoal.value = stats.goal
    }

    // ✅ Exercises for preview box
    const exRes = await fetch('http://localhost:5055/api/exercises')
    if (exRes.ok) exercises.value = await exRes.json()

  } catch (err) {
    console.error('❌ Failed to fetch dashboard data', err)
  }
})

const startWorkout = () => navigateTo('/StartWorkout')
const viewHistory = () => navigateTo('/workoutHistory')
</script>
