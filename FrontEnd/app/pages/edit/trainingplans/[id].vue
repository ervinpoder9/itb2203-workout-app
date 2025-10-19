<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Edit trainingplan</h2>

      <UForm 
        :validate="validate" 
        :state="state" 
        class="space-y-4" 
        @submit="onSubmit"
      >
        <UFormField label="Nimi" name="name">
          <UInput v-model="state.name" />
        </UFormField>
        <h3 class="font-medium mb-1">Category</h3>
          <select id="category" v-model="state.category" class="border rounded p-2 w-full">
            <option value="" disabled>Select category</option>
            <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">
              {{ cat.label }}
            </option>
          </select>

        <div class="mt-4">
          <h3 class="font-medium mb-1">Exercises</h3>
          <div v-if="paginatedExercises.length" class="border rounded p-3 max-h-64 overflow-y-auto">
            <div v-for="exercise in paginatedExercises" :key="exercise.id" class="flex items-center mb-1">
              <input v-model="state.exercises" type="checkbox" :value="exercise.id" class="mr-2">
              <span>{{ exercise.name }}</span>
            </div>
          </div>
          <p v-else class="text-gray-500 text-sm">No exercises in the selected category.</p>
        </div>

        <div class="flex justify-between mt-2">
          <button :disabled="page === 1" class="px-3 py-1 border rounded disabled:opacity-50" @click="prevPage">Previous</button>
          <button :disabled="page === totalPages" class="px-3 py-1 border rounded disabled:opacity-50" @click="nextPage">Next</button>
        </div>

        <div class="mt-4">
          <h3 class="font-medium mb-1">Selected exercises:</h3>
          <ul>
            <li v-for="id in state.exercises" :key="id">{{ "• " + getExerciseName(id) }}</li>
          </ul>
        </div>

        <div class="flex justify-between mt-4">
          <UButton type="submit" class="px-6">Save</UButton>
          <UButton as="NuxtLink" to="/trainingplans" variant="soft" class="px-6">Cancel</UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, computed, ref, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"
import { useTrainingplanStore } from "@/stores/trainingplans"
import { useWorkoutStore, ExerciseCategory, type Exercise } from "@/stores/exercises"
import type { Trainingplan } from "@/stores/trainingplans"
import type { FormError } from "@nuxt/ui"

const route = useRoute()
const router = useRouter()
const { getTrainingplanById, updateTrainingplan } = useTrainingplanStore()
const workoutStore = useWorkoutStore()

onMounted(async () => {
  if (!workoutStore.exercises.length) {
    await workoutStore.getAllExercises()
  }
})

const exercises = computed(() => workoutStore.exercises)

const trainingplanId = Number(route.params.id)
const existingTrainingplan = getTrainingplanById(trainingplanId)
if (!existingTrainingplan) router.push("/trainingplans")

const selectedCategory = ref(existingTrainingplan?.exercises[0]?.category ?? "")

const categoryOptions = Object.values(ExerciseCategory).map(label => ({
  label,
  value: label as ExerciseCategory,
}))

const filteredExercises = computed(() => {
  if (!selectedCategory.value) return exercises.value
  return exercises.value.filter(ex => ex.category === selectedCategory.value)
})

const page = ref(1)
const pageSize = 7
const totalPages = computed(() => Math.ceil(filteredExercises.value.length / pageSize))
const paginatedExercises = computed(() => {
  const start = (page.value - 1) * pageSize
  return filteredExercises.value.slice(start, start + pageSize)
})
function nextPage() {
  if (page.value < totalPages.value) page.value++
}
function prevPage() {
  if (page.value > 1) page.value--
}

const state = reactive({
  id: existingTrainingplan?.id ?? 0,
  name: existingTrainingplan?.name ?? "",
  exercises: existingTrainingplan?.exercises.map(ex => ex.id) ?? [] as number[],
  category: selectedCategory,
})

const getExerciseName = (id: number) => exercises.value.find(ex => ex.id === id)?.name

const validate = (state: Trainingplan): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "name", message: "Required" })
  return errors
}

async function onSubmit() {
  const selectedExercises: Exercise[] = exercises.value.filter(ex =>
    state.exercises.includes(ex.id)
  )

  const updatedPlan: Trainingplan = {
    ...existingTrainingplan!,
    name: state.name,
    exercises: selectedExercises,
  }

  await updateTrainingplan(updatedPlan)
  await router.push("/trainingplans")
}
</script>