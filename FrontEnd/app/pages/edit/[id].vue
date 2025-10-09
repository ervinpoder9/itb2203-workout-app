<template>
  <UForm
    :validate="validate"
    :state="state"
    class="space-y-4"
    @submit="onSubmit"
    @error="onError"
  >
    <UFormField label="Nimi" name="nimi">
      <UInput v-model="state.name" />
    </UFormField>

    <UFormField label="Kirjeldus" name="kirjeldus">
      <UInput v-model="state.description" />
    </UFormField>

    <UFormField label="Raskus" name="raskus">
      <UInput v-model="state.raskus" />
    </UFormField>

    <UFormField label="Kordused" name="kordused">
      <UInput v-model="state.kordused" />
    </UFormField>

    <UFormField label="Seeria" name="seeria">
      <UInput v-model="state.seeria" />
    </UFormField>

    <UFormField label="Aeg" name="aeg">
      <UInput v-model="state.aeg" />
    </UFormField>

    <UFormField label="Kommentaarid" name="kommentaarid">
      <UInput v-model="state.kommentaarid" />
    </UFormField>

    <div class="flex gap-2">
      <UButton type="submit">Salvesta</UButton>
      <UButton as="NuxtLink" to="/exercises">Loobu</UButton>
    </div>
  </UForm>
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
  raskus: existingExercise?.raskus || "",
  kordused: existingExercise?.kordused || "",
  seeria: existingExercise?.seeria || "",
  aeg: existingExercise?.aeg || "",
  kommentaarid: existingExercise?.kommentaarid || "",
})

const validate = (state: Exercise): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "nimi", message: "Required" })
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
