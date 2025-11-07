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
        border border-green-200 dark:border-slate-700"
    >
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">
        Add New Exercise
      </h2>

      <UForm
        :validate="validate"
        :state="state"
        class="space-y-4"
        @submit="onSubmit"
        @error="onError"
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
            <option :value="null" disabled>Select category</option>
            <option
              v-for="cat in categoryOptions"
              :key="cat.value"
              :value="cat.value"
            >
              {{ cat.label }}
            </option>
          </select>
        </UFormField>

        <UFormField label="Intensity" name="intensity">
          <select
            v-model="state.intensity"
            class="border rounded-lg p-2 w-full
              dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100
              focus:ring-2 focus:ring-green-500 outline-none transition"
          >
            <option :value="null" disabled>Select intensity</option>
            <option v-for="level in intensityOptions" :key="level" :value="level">
              {{ level }}
            </option>
          </select>
        </UFormField>

        <UFormField label="Description" name="description">
          <UInput
            v-model="state.description"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <UFormField label="Weight" name="weight">
          <UInput
            v-model="state.weight"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <UFormField label="Repetitions" name="reps">
          <UInput
            v-model="state.reps"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <UFormField label="Sets" name="sets">
          <UInput
            v-model="state.sets"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <UFormField label="Time" name="time">
          <UInput
            v-model="state.time"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <UFormField label="Comments" name="comments">
          <UInput
            v-model="state.comments"
            class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100"
          />
        </UFormField>

        <div class="flex justify-between mt-6">
          <UButton
            type="submit"
            class="px-6 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg transition"
          >
            Add
          </UButton>

          <UButton
            variant="soft"
            class="px-6 py-2 bg-gray-500 hover:bg-gray-600 text-white font-semibold rounded-lg transition"
            @click="router.back()"
          >
            Cancel
          </UButton>
        </div>
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive } from "vue"
import { useRouter } from "vue-router"
import { ExerciseCategory, ExerciseIntensity, type Exercise } from "@/stores/exercises"
import type { FormError, FormErrorEvent } from "@nuxt/ui"

type ExerciseFormState = Exercise & {
  intensity: string | null
  category: ExerciseCategory | null
}

const router = useRouter()

const state = reactive<ExerciseFormState>({
  id: 0,
  name: "",
  description: "",
  weight: "",
  reps: "",
  sets: "",
  time: "",
  comments: "",
  category: null,
  intensity: null
})

const categoryOptions = Object.values(ExerciseCategory).map((label) => ({
  label,
  value: label,
}))

const intensityOptions = Object.values(ExerciseIntensity)

const validate = (formState: ExerciseFormState): FormError[] => {
  const errors: FormError[] = []
  if (!formState.name) errors.push({ name: "name", message: "Required" })
  if (!formState.category) errors.push({ name: "category", message: "Select category" })
  if (!formState.intensity) errors.push({ name: "intensity", message: "Select intensity" })
  return errors
}

async function onSubmit() {
  try {
    const dto = {
      name: state.name,
      reps: state.reps,
      sets: state.sets,
      time: state.time,
      weight: state.weight,
      description: state.description,
      comments: state.comments,
      category: state.category || null,
      intensity: state.intensity || null,
    }

    const response = await fetch("http://localhost:5055/api/exercises", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(dto),
    })

    if (!response.ok) {
      const errorData = await response.json()
      console.error("Failed to save exercise:", errorData)
      alert("Failed to save exercise.")
      return
    }

    await response.json()
    router.back()
  } catch (err) {
    console.error("Error submitting exercise:", err)
    alert("Network error. Could not save exercise.")
  }
}

async function onError(event: FormErrorEvent) {
  if (event?.errors?.[0]?.id) {
    const element = document.getElementById(event.errors[0].id)
    element?.focus()
    element?.scrollIntoView({ behavior: "smooth", block: "center" })
  }
}
</script>