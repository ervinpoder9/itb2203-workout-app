<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Create Training Plan</h2>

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
          <label class="block font-medium mb-2 text-gray-700">Select exercises</label>
          <div
            v-if="exercises.length"
            class="bg-gray-50 border rounded-lg p-3 max-h-52 overflow-y-auto"
          >
            <div
              v-for="exercise in exercises"
              :key="exercise.id"
              class="flex items-center space-x-2 mb-2"
            >
              <input
                v-model="state.exercises"
                type="checkbox"
                :value="exercise"
                class="cursor-pointer accent-green-500"
              >
              <span class="text-gray-700">{{ exercise.name }}</span>
            </div>
          </div>
          <p v-else class="text-gray-500 text-sm">No exercises available.</p>
        </div>

        <div class="flex justify-between mt-6">
          <UButton type="submit" class="px-6">Create training plan</UButton>
          <UButton as="NuxtLink" to="/trainingplans" variant="soft" class="px-6">Cancel</UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive } from "vue"
import type { Trainingplan } from "@/stores/trainingplans"
import { useTrainingplanStore } from "@/stores/trainingplans"
import type { FormError, FormErrorEvent } from "@nuxt/ui"

const { addTrainingplan } = useTrainingplanStore()
const exerciseStore = useWorkoutStore()

interface Exercise {
  id: number
  name: string
}

const exercises = exerciseStore.exercises as Exercise[]

const state = reactive<Trainingplan>({
  id: 0,
  name: "",
  exercises: [],
})

const validate = (state: Trainingplan): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "name", message: "Required" })
  return errors
}

async function onSubmit() {
  await addTrainingplan({...state,})
  await navigateTo("/trainingplans")
}

async function onError(event: FormErrorEvent) {
  if (event?.errors?.[0]?.id) {
    const element = document.getElementById(event.errors[0].id)
    element?.focus()
    element?.scrollIntoView({ behavior: "smooth", block: "center" })
  }
}
</script>