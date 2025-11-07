<template>
  <div
    class="relative flex justify-center items-center min-h-screen p-4
      bg-slate-50 dark:bg-slate-900
      text-gray-800 dark:text-gray-100"
  >
    <div class="absolute top-4 right-4">
      <LogoutButton />
    </div>

    <div
      class="bg-white dark:bg-slate-800
        shadow-lg rounded-2xl p-8 w-full max-w-lg
        border border-gray-200 dark:border-slate-700"
    >
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">
        Edit Training Plan
      </h2>

      <UForm
        :validate="validate"
        :state="state"
        class="space-y-4"
        @submit="onSubmit"
      >
        <UFormField label="Name" name="name">
          <UInput
            v-model="state.name"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <UFormField label="Category" name="category">
          <select
            v-model="state.category"
            class="border rounded-lg p-2 w-full
              dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100
              focus:ring-2 focus:ring-green-500 outline-none transition"
          >
            <option value="" disabled>Select category</option>
            <option
              v-for="cat in categoryOptions"
              :key="cat.value"
              :value="cat.value"
            >
              {{ cat.label }}
            </option>
          </select>
        </UFormField>

        <div>
          <h3 class="text-sm font-medium mb-2 text-gray-700 dark:text-gray-300">
            Exercises
          </h3>
          <div
            v-if="paginatedExercises.length"
            class="border border-gray-200 dark:border-slate-700 rounded-lg p-3 max-h-64 overflow-y-auto"
          >
            <div
              v-for="exercise in paginatedExercises"
              :key="exercise.id"
              class="flex items-center mb-1"
            >
              <input
                v-model="state.exercises"
                type="checkbox"
                :value="exercise.id"
                class="mr-2 accent-green-500"
              >
              <span>{{ exercise.name }}</span>
            </div>
          </div>
          <p v-else class="text-gray-500 dark:text-gray-400 text-sm">
            No exercises in the selected category.
          </p>
        </div>

        <div class="flex justify-between mt-3">
          <button
            :disabled="page === 1"
            class="px-3 py-1 bg-gray-200 dark:bg-slate-700 rounded-lg disabled:opacity-50"
            @click="prevPage"
          >
            ← Previous
          </button>
          <button
            :disabled="page === totalPages"
            class="px-3 py-1 bg-gray-200 dark:bg-slate-700 rounded-lg disabled:opacity-50"
            @click="nextPage"
          >
            Next →
          </button>
        </div>

        <div>
          <h3 class="text-sm font-medium mb-2 text-gray-700 dark:text-gray-300">
            Selected Exercises:
          </h3>
          <ul class="list-disc list-inside text-sm text-gray-700 dark:text-gray-300">
            <li v-for="id in state.exercises" :key="id">
              {{ getExerciseName(id) }}
            </li>
          </ul>
        </div>

        <div class="flex justify-between mt-6">
          <UButton
            type="submit"
            class="px-6 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg transition"
          >
            Save
          </UButton>
          <UButton
            as="NuxtLink"
            to="/trainingplans"
            variant="soft"
            class="px-6 py-2 bg-gray-500 hover:bg-gray-600 text-white font-semibold rounded-lg transition"
          >
            Cancel
          </UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, computed, ref, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"
import LogoutButton from "~/components/LogoutButton.vue"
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

const selectedCategory = ref(existingTrainingplan?.exercises[0]?.category ?? "All")

const categoryOptions = [
  { label: "All categories", value: "All" },
  ...Object.values(ExerciseCategory).map(label => ({
    label,
    value: label as ExerciseCategory,
  })),
]

const filteredExercises = computed(() => {
  if (selectedCategory.value === "All" || !selectedCategory.value) {
    return exercises.value
  }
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

const getExerciseName = (id: number) =>
  exercises.value.find(ex => ex.id === id)?.name ?? ""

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