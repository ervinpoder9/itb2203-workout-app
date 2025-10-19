<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Loo treeningplaan</h2>

      <UForm 
      :validate="validate" 
      :state="state" 
      class="space-y-4" 
      @submit="onSubmit">
        <UFormField label="Nimi" name="name">
          <UInput v-model="state.name" />
        </UFormField>

      <select id="category" v-model="selectedCategory" class="border rounded p-2 w-full">
        <option value="" disabled>Select category</option>
        <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">{{ cat.label }}</option>
      </select>

        <div>
          <label class="block font-medium mb-2 text-gray-700">Vali harjutused</label>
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
                :value="exercise"
                class="cursor-pointer accent-green-500"
              >
              <span class="text-gray-700">{{ exercise.name }}</span>
            </div>
          </div>
          <p v-else class="text-gray-500 text-sm">Valitud kategoorias pole harjutusi.</p>
        </div>

        <div class="flex justify-between mt-6">
          <UButton type="submit" class="px-6">Loo</UButton>
          <UButton as="NuxtLink" to="/trainingplans" variant="soft" class="px-6">Tühista</UButton>
        </div>
      </uform>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, computed, ref } from "vue"
import { useWorkoutStore, ExerciseCategory } from "@/stores/exercises"
import { useTrainingplanStore } from "@/stores/trainingplans"
import type { Trainingplan } from "@/stores/trainingplans"
import type { FormError } from "@nuxt/ui"

const workoutStore = useWorkoutStore()
const { addTrainingplan } = useTrainingplanStore()

const exercises = workoutStore.exercises
const selectedCategory = ref<string>("")

const categoryOptions = Object.values(ExerciseCategory).map((label) => ({
  label,
  value: label,
}))

const filteredExercises = computed(() => {
  if (!selectedCategory.value) return exercises
  return exercises.filter(ex => ex.category === selectedCategory.value)
})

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
  await addTrainingplan({ ...state })
  await navigateTo("/trainingplans")
}
</script>