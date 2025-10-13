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

  <div>
      <label class="block font-semibold mb-2">Select exercises</label>
      <div v-if="exercises.length">
        <div
          v-for="exercise in exercises"
          :key="exercise.id"
          class="flex items-center space-x-2 mb-1"
        >
          <input
            v-model="state.exercises"
            type="checkbox"
            :value="exercise.id"
            class="cursor-pointer"
          >
          <span>{{ exercise.name }}</span>
        </div>
      </div>
      <p v-else class="text-gray-500 text-sm">No exercises available.</p>
    </div>

    <div class="mt-4 pl-4">
      <UButton
        type="submit"
        class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
      >
        Create training plan
      </UButton>
    </div>
  </UForm>
</template>

<script setup lang="ts">
import { reactive, computed, onMounted } from "vue"
import type { FormError, FormErrorEvent } from "@nuxt/ui"
import { useRoute, useRouter } from "vue-router"
import { useTrainingplanStore } from "@/stores/trainingplans"
import { useWorkoutStore } from "@/stores/exercises"
import type { Trainingplan } from "@/stores/trainingplans"
import type { Exercise } from "@/stores/exercises"


const route = useRoute()
const router = useRouter()
const { getTrainingplanById, updateTrainingplan } = useTrainingplanStore()
const exerciseStore = useWorkoutStore()
const exercises = computed(() => exerciseStore.exercises)

// ---- tee kindlaks, et harjutused on laetud
onMounted(async () => {
  if (!exerciseStore.exercises.length) {
    await exerciseStore.getAllExercises()
  }
})

// ---- lae olemasolev plaan
const trainingplanId = Number(route.params.id)
const existingTrainingplan = getTrainingplanById(trainingplanId)
if (!existingTrainingplan) router.push("/trainingplans")

// ---- Vormi state (kasutab ID-sid, mitte Exercise-objekte)
const state = reactive({
  id: existingTrainingplan?.id ?? 0,
  name: existingTrainingplan?.name ?? "",
  exercises: existingTrainingplan?.exercises.map(ex => ex.id) ?? [] as number[],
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