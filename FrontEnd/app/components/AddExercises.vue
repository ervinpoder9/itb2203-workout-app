<template>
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

    <div class="flex gap-2">
      <UButton type="submit">Add</UButton>
      <UButton as="NuxtLink" to="/exercises">Cancel</UButton>
    </div>
  </UForm>
</template>

<script setup lang="ts">
import type { Exercise } from "@/stores/exercises"
import { useWorkoutStore } from "@/stores/exercises"
import type { FormError, FormErrorEvent } from "@nuxt/ui"

const { addExercise } = useWorkoutStore()

const state = reactive<Exercise>({
  id: 0,
  name: "",
  description: "",
  difficulty: "",
  repetitions: "",
  sets: "",
  time: "",
  comments: "",
})

const validate = (state: Exercise): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "name", message: "Required" })
  return errors
}

async function onSubmit() {
  await addExercise({ ...state })
  await navigateTo("/exercises")
}

async function onError(event: FormErrorEvent) {
  if (event?.errors?.[0]?.id) {
    const element = document.getElementById(event.errors[0].id)
    element?.focus()
    element?.scrollIntoView({ behavior: "smooth", block: "center" })
  }
}
</script>