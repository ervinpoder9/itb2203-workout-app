<template>
  <div
    class="max-w-6xl mx-auto px-4 py-6 text-gray-800 dark:text-gray-100
      bg-linear-to-br from-slate-50 via-white to-slate-100
      dark:from-slate-900 dark:via-slate-950 dark:to-slate-900
      min-h-screen"
  >
    <div
      v-if="filteredPlans.length === 0"
      class="text-gray-500 dark:text-gray-400 mt-6 text-center"
    >
      No training plans available.
    </div>

    <div
      v-else
      class="overflow-x-auto rounded-2xl shadow-lg border border-gray-200 dark:border-slate-700
        bg-white dark:bg-slate-800 mt-6"
    >
      <table class="min-w-full text-sm border-collapse table-auto whitespace-normal">
        <thead class="bg-green-100 dark:bg-slate-700">
          <tr>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Name</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Exercises</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 text-center">Favorite</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Created</th>
            <th class="p-3 text-right font-semibold text-gray-700 dark:text-gray-200">Actions</th>
          </tr>
        </thead>

        <tbody>
          <tr
            v-for="plan in paginatedPlans"
            :key="plan.id"
            class="border-t border-gray-200 dark:border-slate-700 hover:bg-gray-50 dark:hover:bg-slate-700 transition cursor-pointer"
            @click="selectPlan(plan)"
          >
            <td class="p-3 font-medium">{{ plan.name }}</td>

            <td class="p-3">
              {{ plan.exerciseIds?.length ?? 0 }}
            </td>

            <td class="p-3 text-left">
              <button
                class="text-2xl transition transform hover:scale-125 focus:outline-none"
                :class="plan.isFavorite ? 'text-yellow-400 hover:text-yellow-400' : 'text-gray-400 hover:text-yellow-400'"
                title="Toggle favorite"
                @click.stop="toggleFavorite(plan.id)"
              >
                {{ plan.isFavorite ? '★' : '☆' }}
              </button>
            </td>

            <td class="p-3 text-gray-600 dark:text-gray-300">
              {{ formatDate(plan.createdAt) }}
            </td>

            <td class="p-3 text-right">
              <div class="flex gap-2 justify-end flex-col sm:flex-row">
                <button
                  class="px-3 py-1 bg-green-500 hover:bg-green-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="startPlan(plan.id)"
                >
                  Start
                </button>
                <button
                  class="px-3 py-1 bg-gray-500 hover:bg-gray-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="editPlan(plan.id)"
                >
                  Edit
                </button>
                <button
                  class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="deletePlan(plan.id)"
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
      v-if="selectedPlan"
      class="mt-8 bg-white dark:bg-slate-800 border border-gray-200 dark:border-slate-700 rounded-2xl p-6 shadow-md transition"
    >
      <div class="space-y-6">
        <h2 class="text-xl font-semibold">
          Exercises in plan
          <span class="text-green-400">{{ selectedPlan.name }}</span>
        </h2>

        <div
          v-if="!selectedPlan.exercises || selectedPlan.exercises.length === 0"
          class="text-gray-400 text-sm"
        >
          No exercises in this plan.
        </div>

        <div v-else class="divide-y divide-slate-700/60">
          <div class="py-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
            <div class="font-medium text-gray-900 dark:text-gray-100">
              {{ selectedPlan.name }}
            </div>

            <div class="flex flex-wrap gap-2">
              <span
                v-for="ex in selectedPlan.exercises"
                :key="ex.id"
                class="px-3 py-1 text-xs rounded-full
                       bg-green-400 text-white"
              >
                {{ ex.name }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <button
        class="mt-4 px-4 py-2 bg-gray-500 hover:bg-gray-600 text-white rounded-lg transition"
        @click="selectedPlan = null"
      >
        Close
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from "vue"
import { storeToRefs } from "pinia"
import { useTrainingplanStore, type Trainingplan } from "@/stores/trainingplans"
import { useRouter } from "vue-router"

const props = defineProps<{
  search?: string
}>()

const router = useRouter()
const trainingplanStore = useTrainingplanStore()
const { trainingplans } = storeToRefs(trainingplanStore)

type PlanExerciseMini = {
  id: number
  name: string
  category?: string
  intensity?: string
}

type SelectedTrainingplan = Omit<Trainingplan, "exercises"> & {
  exercises: PlanExerciseMini[]
}

const selectedPlan = ref<SelectedTrainingplan | null>(null)
const currentPage = ref(1)
const pageSize = 10

onMounted(async () => {
  await trainingplanStore.fetchTrainingplans()
})

const filteredPlans = computed(() =>
  trainingplans.value.filter((plan: Trainingplan) =>
    plan.name.toLowerCase().includes((props.search || "").toLowerCase())
  )
)

const totalPages = computed(() =>
  Math.ceil(filteredPlans.value.length / pageSize)
)

const paginatedPlans = computed(() => {
  const start = (currentPage.value - 1) * pageSize
  return filteredPlans.value.slice(start, start + pageSize)
})

async function selectPlan(plan: Trainingplan) {
  const { $api } = useNuxtApp()

  selectedPlan.value = {
    ...plan,
    exercises: []
  }

  try {
    const details = await $api<{ exercises: PlanExerciseMini[] }>(
      `/api/workoutplans/${plan.id}/details`
    )

    selectedPlan.value = {
      ...plan,
      exercises: details.exercises ?? []
    }
  } catch (err) {
    console.error("Failed to load plan details", err)
  }
}

function editPlan(id: number) {
  router.push(`/edit/trainingplans/${id}`)
}

function startPlan(id: number) {
  router.push(`/startworkout?plan=${id}`)
}

function deletePlan(id: number) {
  const ok = confirm("Are you sure you want to delete this training plan?")
  if (!ok) return
  trainingplanStore.removeTrainingplan(id)
}

async function toggleFavorite(id: number) {
  await trainingplanStore.toggleFavorite(id)
}

function formatDate(date: string | Date | undefined) {
  if (!date) return "-"
  return new Date(date).toLocaleDateString("et-EE", {
    year: "numeric",
    month: "short",
    day: "numeric"
  })
}
</script>