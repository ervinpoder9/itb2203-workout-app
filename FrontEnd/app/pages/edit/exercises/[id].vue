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
          <UButton as="NuxtLink" to="/exercises" variant="soft" color="gray" class="px-6">Cancel</UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>


<script setup lang="ts">
import type { Exercise } from "@/stores/exercises"
import { useWorkoutStore } from "@/stores/exercises"
import type { FormError, FormErrorEvent } from "@nuxt/ui"

const route = useRoute()
const router = useRouter()
const { getExerciseById, updateExercise } = useWorkoutStore()

const exerciseId = Number(route.params.id)
const existingExercise = getExerciseById(exerciseId)

if (!existingExercise) {
  router.push("/exercises")
}

const state = reactive<Exercise>({
  id: existingExercise?.id || 0,
  name: existingExercise?.name || "",
  description: existingExercise?.description || "",
  difficulty: existingExercise?.difficulty || "",
  repetitions: existingExercise?.repetitions || "",
  sets: existingExercise?.sets || "",
  time: existingExercise?.time || "",
  comments: existingExercise?.comments || "",
})

const validate = (state: Exercise): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "name", message: "Required" })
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