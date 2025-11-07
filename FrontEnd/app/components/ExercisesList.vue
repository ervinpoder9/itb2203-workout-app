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
        placeholder="Search by exercise name..."
        class="w-full border rounded-lg px-3 py-2 text-sm shadow-sm
          border-gray-300 dark:border-slate-700 dark:bg-slate-800
          focus:ring-2 focus:ring-green-500 outline-none transition"
      >
    </div>

    <div class="mb-4 mt-4">
      <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">
        Filter by Category
      </label>
      <select
        v-model="selectedCategory"
        class="w-full border rounded-lg px-3 py-2 text-sm
          border-gray-300 dark:border-slate-700 dark:bg-slate-800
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

    <div class="mb-4 mt-4">
      <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">
        Filter by Intensity
      </label>
      <select
        v-model="selectedIntensity"
        class="w-full border rounded-lg px-3 py-2 text-sm
          border-gray-300 dark:border-slate-700 dark:bg-slate-800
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

    <div
      v-if="filteredExercises.length === 0"
      class="text-gray-500 dark:text-gray-400 mt-6 text-center"
    >
      No exercises available.
    </div>

    <div
      v-else
      class="overflow-x-auto rounded-2xl shadow-lg border border-gray-200 dark:border-slate-700
        bg-white dark:bg-slate-800 mt-6"
    >
      <table class="min-w-full text-sm border-collapse">
        <thead class="bg-green-100 dark:bg-slate-700">
          <tr>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Name</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Category</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Intensity</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Description</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Weight</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Reps</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Sets</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Time</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Comments</th>
            <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 text-right">Actions</th>
          </tr>
        </thead>

        <tbody>
          <tr
            v-for="ex in paginatedExercises"
            :key="ex.id"
            class="border-t border-gray-200 dark:border-slate-700 hover:bg-gray-50 dark:hover:bg-slate-700 transition cursor-pointer"
            @click="selectExercise(ex)"
          >
            <td class="p-3 font-medium">{{ ex.name }}</td>
            <td class="p-3">{{ ex.category }}</td>
            <td class="p-3">{{ ex.intensity }}</td>
            <td class="p-3">{{ ex.description }}</td>
            <td class="p-3">{{ ex.weight }}</td>
            <td class="p-3">{{ ex.reps }}</td>
            <td class="p-3">{{ ex.sets }}</td>
            <td class="p-3">{{ ex.time }}</td>
            <td class="p-3">{{ ex.comments }}</td>
            <td class="p-3 text-right">
              <div class="flex gap-2 justify-end">
                <button
                  class="px-3 py-1 bg-green-500 hover:bg-green-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="editExercise(ex.id)"
                >
                  ✏ Edit
                </button>
                <button
                  class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-xs font-semibold transition"
                  @click.stop="deleteExercise(ex.id)"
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
      v-if="selectedExercise"
      class="mt-8 bg-white dark:bg-slate-800 border border-gray-200 dark:border-slate-700 rounded-2xl p-6 shadow-md transition"
    >
      <ExerciseTrainingplansView :exercise="selectedExercise" />
      <button
        class="mt-4 px-4 py-2 bg-gray-500 hover:bg-gray-600 text-white rounded-lg transition"
        @click="selectedExercise = null"
      >
        Close
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from "vue"
import { useRouter } from "vue-router"
import ExerciseTrainingplansView from "./ExerciseTrainingplanView.vue"
import type { Exercise } from "@/stores/exercises"
import { ExerciseCategory, ExerciseIntensity } from "@/stores/exercises"

const router = useRouter()
const exercises = ref<Exercise[]>([])
const selectedExercise = ref<Exercise | null>(null)
const selectedCategory = ref("")
const selectedIntensity = ref("")
const searchQuery = ref("")

const currentPage = ref(1)
const pageSize = 10

const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))

const filteredExercises = computed(() =>
  exercises.value.filter((ex) => {
    const categoryMatch = selectedCategory.value === "" || ex.category === selectedCategory.value
    const intensityMatch = selectedIntensity.value === "" || ex.intensity === selectedIntensity.value
    const nameMatch = ex.name.toLowerCase().includes(searchQuery.value.toLowerCase())
    return categoryMatch && intensityMatch && nameMatch
  })
)

const totalPages = computed(() => Math.ceil(filteredExercises.value.length / pageSize))

const paginatedExercises = computed(() => {
  const start = (currentPage.value - 1) * pageSize
  return filteredExercises.value.slice(start, start + pageSize)
})

function selectExercise(exercise: Exercise) {
  selectedExercise.value = exercise
}

function editExercise(id: number) {
  router.push(`/edit/exercises/${id}`)
}

async function deleteExercise(id: number) {
  try {
    const res = await fetch(`http://localhost:5055/api/exercises/${id}`, { method: "DELETE" })
    if (!res.ok) {
      const errorData = await res.json()
      console.error("Failed to delete exercise:", errorData)
      return
    }
    exercises.value = exercises.value.filter(e => e.id !== id)
  } catch (err) {
    console.error("Network error:", err)
  }
}

async function loadExercises() {
  try {
    const res = await fetch("http://localhost:5055/api/exercises")
    if (!res.ok) throw new Error("Failed to fetch exercises")
    exercises.value = await res.json()
  } catch (err) {
    console.error("Error loading exercises:", err)
  }
}

onMounted(() => {
  loadExercises()
})
</script>