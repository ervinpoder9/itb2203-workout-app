<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Edit Training Plan</h2>

      <UForm
        :validate="validate"
        :state="state"
        class="space-y-4"
        @submit="onSubmit"
        @error="onError"
      >
        <UFormField label="Name" name="name">
          <UInput v-model="state.name" />
        </UFormField>

        <div>
          <label for="category" class="block mb-1 font-medium">Category</label>
          <select
            id="category"
            v-model="state.category"
            class="border rounded p-2 w-full"
          >
            <option value="" disabled>Select category</option>
            <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">
              {{ cat.label }}
            </option>
          </select>
        </div>

        <div>
          <label class="block font-medium mb-2 text-gray-700">Select exercises</label>
          <div
            v-if="filteredExercises.length"
            class="bg-gray-50 border rounded-lg p-3 max-h-52 overflow-y-auto"
          >
            <div
              v-for="exercise in filteredExercises"
              :key="exercise.id"
              class="flex items-center space-x-2 mb-2"
            >
              <input
                v-model="state.exercises"
                type="checkbox"
                :value="exercise.id"
                class="cursor-pointer accent-green-500"
              >
              <span class="text-gray-700">{{ exercise.name }}</span>
            </div>
          </div>
          <p v-else class="text-gray-500 text-sm">No exercises available for this category.</p>
        </div>

        <div class="flex justify-between mt-6">
          <UButton type="submit" class="px-6">Save</UButton>
          <UButton as="NuxtLink" to="/trainingplans" variant="soft" class="px-6">
            Cancel
          </UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, computed, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"
import { useTrainingplanStore } from "@/stores/trainingplans"
import { useWorkoutStore, ExerciseCategory, type Exercise } from "@/stores/exercises"
import type { Trainingplan } from "@/stores/trainingplans"
import type { FormError, FormErrorEvent } from "@nuxt/ui"

const route = useRoute()
const router = useRouter()
const { getTrainingplanById, updateTrainingplan } = useTrainingplanStore()
const exerciseStore = useWorkoutStore()
const exercises = computed(() => exerciseStore.exercises)

onMounted(async () => {
  if (!exerciseStore.exercises.length) {
    await exerciseStore.getAllExercises()
  }
})

const trainingplanId = Number(route.params.id)
const existingTrainingplan = getTrainingplanById(trainingplanId)
if (!existingTrainingplan) router.push("/trainingplans")

const categoryOptions = Object.values(ExerciseCategory).map((label) => ({
  label,
  value: label,
}))

const state = reactive({
  id: existingTrainingplan?.id ?? 0,
  name: existingTrainingplan?.name ?? "",
  exercises: existingTrainingplan?.exercises.map(ex => ex.id) ?? [] as number[],
  category: existingTrainingplan?.exercises[0]?.category ?? "",
})

const filteredExercises = computed(() => {
  if (!state.category) return exercises.value
  return exercises.value.filter(ex => ex.category === state.category)
})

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

async function onError(event: FormErrorEvent) {
  if (event?.errors?.[0]?.id) {
    const element = document.getElementById(event.errors[0].id)
    element?.focus()
    element?.scrollIntoView({ behavior: "smooth", block: "center" })
  }
}
</script>