<template>
  <div
    class="flex justify-center items-center min-h-screen
      bg-linear-to-br from-slate-50 via-white to-slate-100
      dark:from-slate-900 dark:via-slate-950 dark:to-slate-900
      text-gray-800 dark:text-gray-100"
  >
    <div
      class="bg-white dark:bg-slate-800
        shadow-lg rounded-2xl p-8 w-full max-w-lg
        border border-green-200 dark:border-green-900"
    >
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">
        Create Training Plan
      </h2>

      <UForm
        :validate="validate"
        :state="state"
        class="space-y-4"
        @submit="onSubmit"
      >
        <UFormField label="Name of training plan" name="name">
          <UInput
            v-model="state.name"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

<h3 class="font-medium mb-2 text-gray-700 dark:text-gray-200">
  Select Category
</h3>

<select
  id="category"
  v-model="selectedCategory"
  class="border rounded-lg p-2 w-full text-sm
    border-gray-300 dark:border-slate-700
    dark:bg-slate-800 dark:text-gray-100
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

        <div class="mt-4">
          <h3 class="font-medium mb-2 text-gray-700 dark:text-gray-200">
            Exercises
          </h3>
          <div
            v-if="paginatedExercises.length"
            class="border rounded-xl p-3 max-h-64 overflow-y-auto
              border-gray-300 dark:border-slate-700
              bg-white dark:bg-slate-800"
          >
            <div
              v-for="exercise in paginatedExercises"
              :key="exercise.id"
              class="flex items-center mb-2"
            >
              <input
                v-model="state.exercises"
                type="checkbox"
                :value="exercise"
                class="mr-2 accent-green-600 dark:accent-green-500"
              >
              <span>{{ exercise.name }}</span>
            </div>
          </div>
          <p v-else class="text-gray-500 dark:text-gray-400 text-sm">
            No exercises in the selected category.
          </p>
        </div>

        <div class="flex justify-between mt-2">
          <button
            :disabled="page === 1"
            class="px-3 py-1 border rounded-lg disabled:opacity-50
              border-gray-300 dark:border-slate-700
              dark:bg-slate-800 dark:text-gray-100
              hover:bg-gray-100 dark:hover:bg-slate-700 transition"
            @click="prevPage"
          >
            ← Previous
          </button>
          <button
            :disabled="page === totalPages"
            class="px-3 py-1 border rounded-lg disabled:opacity-50
              border-gray-300 dark:border-slate-700
              dark:bg-slate-800 dark:text-gray-100
              hover:bg-gray-100 dark:hover:bg-slate-700 transition"
            @click="nextPage"
          >
            Next →
          </button>
        </div>

        <div class="mt-4">
          <h3 class="font-medium text-gray-700 dark:text-gray-200">
            Selected exercises:
          </h3>
          <ul class="list-disc list-inside text-sm mt-1">
            <li
              v-for="ex in state.exercises"
              :key="ex.id"
              class="text-gray-700 dark:text-gray-300"
            >
              {{ ex.name }}
            </li>
          </ul>
        </div>

        <div class="flex justify-between mt-6">
          <UButton
            type="submit"
            class="px-6 bg-green-600 hover:bg-green-700 text-white rounded-lg"
          >
            Create
          </UButton>
          <UButton
            as="NuxtLink"
            to="/trainingplans"
            variant="soft"
            class="px-6 bg-gray-200 dark:bg-slate-700 dark:text-gray-100
              hover:bg-gray-300 dark:hover:bg-slate-600 rounded-lg"
          >
            Cancel
          </UButton>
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