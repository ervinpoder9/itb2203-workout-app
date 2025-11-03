<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Create trainingplan</h2>

      <UForm 
      :validate="validate" 
      :state="state" 
      class="space-y-4" 
      @submit="onSubmit"
      >
      <UFormField label="Name of trainingplan" name="name">
        <UInput v-model="state.name" />
      </UFormField>

      <h3 class="font-medium mb-2">Select category</h3>
        <select id="category" v-model="selectedCategory" class="border rounded p-2 w-full">
          <option value="" disabled>Select a category to choose exercises</option>
          <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">
            {{ cat.label }}
          </option>
        </select>

      <div class="mt-4">
        <h3 class="font-medium mb-2">Exercises</h3>
        <div v-if="paginatedExercises.length" class="border rounded p-3 max-h-64 overflow-y-auto">
          <div v-for="exercise in paginatedExercises" :key="exercise.id" class="flex items-center mb-2">
            <input v-model="state.exercises" type="checkbox" :value="exercise" class="mr-2">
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
        <h3>Selected exercises:</h3>
          <ul>
            <li v-for="ex in state.exercises" :key="ex.id">{{ ex.name }}</li>
          </ul>
        </div>

        <div class="flex justify-between mt-4">
          <UButton type="submit" class="px-6">Create</UButton>
          <UButton as="NuxtLink" to="/trainingplans" variant="soft" class="px-6">Cancel</UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, computed } from "vue"
import { useWorkoutStore, ExerciseCategory, type Exercise } from "@/stores/exercises"
import { useTrainingplanStore } from "@/stores/trainingplans"
import type { Trainingplan } from "@/stores/trainingplans"
import type { FormError } from "@nuxt/ui"

const workoutStore = useWorkoutStore()
const { addTrainingplan } = useTrainingplanStore()
const exercises = workoutStore.exercises

const selectedCategory = ref<ExerciseCategory | "">("")


const categoryOptions = Object.values(ExerciseCategory).map(label => ({
  label,
  value: label as ExerciseCategory,
}))

const filteredExercises = computed(() => {
  if (!selectedCategory.value) return exercises
  return exercises.filter(ex => ex.category === selectedCategory.value)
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

const state = reactive<Trainingplan>({
  id: 0,
  name: "",
  exercises: [] as Exercise[],
})

const validate = (state: Trainingplan): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "name", message: "Required" })
  return errors
}

async function onSubmit() {
  await addTrainingplan({ ...state })
  await navigateTo("/trainingplans")
}
</script>