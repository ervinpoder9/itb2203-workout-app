<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Edit Exercise</h2>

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
          <label for="intensity" class="block mb-1 font-medium">Intensity</label>
          <select
            id="intensity"
            v-model="state.intensity"
            class="border rounded p-2 w-full"
          >
            <option value="" disabled>Select intensity</option>
            <option v-for="level in intensityOptions" :key="level" :value="level">
              {{ level }}
            </option>
          </select>
        </div>

        <UFormField label="Description" name="description">
          <UInput v-model="state.description" />
        </UFormField>

        <UFormField label="Difficulty" name="difficulty">
          <UInput v-model="state.difficulty" />
        </UFormField>

        <UFormField label="Repetitions" name="repetitions">
          <UInput v-model="state.repetitions" />
        </UFormField>

        <UFormField label="Sets" name="sets">
          <UInput v-model="state.sets" />
        </UFormField>

        <UFormField label="Time" name="time">
          <UInput v-model="state.time" />
        </UFormField>

        <UFormField label="Comments" name="comments">
          <UInput v-model="state.comments" />
        </UFormField>

        <div class="flex justify-between mt-6">
          <UButton type="submit" class="px-6">Save</UButton>
          <UButton variant="soft" class="px-6" @click="router.back()">Cancel</UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive } from "vue"
import { useRoute, useRouter } from "vue-router"
import { useWorkoutStore, ExerciseCategory, type Exercise } from "@/stores/exercises"
import type { FormError, FormErrorEvent } from "@nuxt/ui"

// Laiendatud tüüp, mis sisaldab intensiivsust
type ExerciseFormState = Exercise & {
  intensity: string | null
}

const route = useRoute()
const router = useRouter()
const { getExerciseById, updateExercise } = useWorkoutStore()

const exerciseId = Number(route.params.id)
const existingExercise = getExerciseById(exerciseId)

if (!existingExercise) {
  router.push("/exercises")
}

const state = reactive<ExerciseFormState>({
  id: existingExercise?.id || 0,
  name: existingExercise?.name || "",
  description: existingExercise?.description || "",
  difficulty: existingExercise?.difficulty || "",
  repetitions: existingExercise?.repetitions || "",
  sets: existingExercise?.sets || "",
  time: existingExercise?.time || "",
  comments: existingExercise?.comments || "",
  category: existingExercise?.category || null,
  intensity: existingExercise?.intensity || null,
})

const categoryOptions = Object.values(ExerciseCategory).map((label) => ({
  label,
  value: label,
}))

const intensityOptions = ["kerge", "keskmine", "raske"]

const validate = (formState: ExerciseFormState): FormError[] => {
  const errors: FormError[] = []
  if (!formState.name) errors.push({ name: "name", message: "Required" })
  if (!formState.category) errors.push({ name: "category", message: "Select category" })
  if (!formState.intensity) errors.push({ name: "intensity", message: "Select intensity" })
  return errors
}

async function onSubmit() {
  await updateExercise({ ...state })
  await router.push("/exercises")
}

async function onError(event: FormErrorEvent) {
  if (event?.errors?.[0]?.id) {
    const element = document.getElementById(event.errors[0].id)
    element?.focus()
    element?.scrollIntoView({ behavior: "smooth", block: "center" })
  }
}
</script>
