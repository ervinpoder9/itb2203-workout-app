<template>
  <div class="max-w-6xl mx-auto px-4">
    <div class="mb-4 mt-4">
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Otsi nime järgi"
        class="w-full border border-gray-300 rounded px-3 py-2"/>
    </div>

    <div class="mb-4 mt-4">
      <label class="block text-sm font-medium mb-2">Filter by Category</label>
      <select
        v-model="selectedCategory"
        class="w-full border border-gray-300 rounded px-3 py-2">
        <option value="">Kõik kategooriad</option>
        <option
          v-for="cat in categoryOptions"
          :key="cat.value"
          :value="cat.value">
          {{ cat.label }}
        </option>
      </select>
    </div>

    <div class="mb-4 mt-4">
      <label class="block text-sm font-medium mb-2">Filter by Intensity</label>
      <select
        v-model="selectedIntensity"
        class="w-full border border-gray-300 rounded px-3 py-2">
        <option value="">Kõik intensiivsused</option>
        <option
          v-for="int in intensityOptions"
          :key="int.value"
          :value="int.value">
          {{ int.label }}
        </option>
      </select>
    </div>

    <div v-if="filteredExercises.length === 0">
      <p class="text-gray-500">Ühtegi harjutust pole saadaval.</p>
    </div>

    <div v-else class="overflow-x-auto rounded-xl border">
      <table class="min-w-full text-sm">
        <thead class="bg-gray-50">
          <tr>
            <th class="p-3 text-left">Name</th>
            <th class="p-3 text-left">Category</th>
            <th class="p-3 text-left">Intensity</th>
            <th class="p-3 text-left">Description</th>
            <th class="p-3 text-left">Weight</th>
            <th class="p-3 text-left">Repetitions</th>
            <th class="p-3 text-left">Sets</th>
            <th class="p-3 text-left">Time</th>
            <th class="p-3 text-left">Comments</th>
            <th class="p-3 text-left">Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="ex in paginatedExercises"
            :key="ex.id"
            class="cursor-pointer hover:bg-gray-50 border-t"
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
            <td class="p-3">
              <div class="flex gap-2">
                <button
                  class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
                  @click.stop="editExercise(ex.id)">
                  Edit
                </button>
                <button
                  class="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition"
                  @click.stop="deleteExercise(ex.id)">
                  Delete
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="flex justify-between items-center mt-4">
      <button
        class="px-4 py-2 border rounded disabled:opacity-50"
        :disabled="currentPage === 1"
        @click="currentPage--">
        Previous
      </button>
      <span>Page {{ currentPage }} of {{ totalPages }}</span>
      <button
        class="px-4 py-2 border rounded disabled:opacity-50"
        :disabled="currentPage === totalPages"
        @click="currentPage++">
        Next
      </button>
    </div>

    <div v-if="selectedExercise" class="mt-8">
      <ExerciseTrainingplansView :exercise="selectedExercise" />
      <button
        class="mt-4 px-4 py-2 border rounded-md"
        @click="selectedExercise = null">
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