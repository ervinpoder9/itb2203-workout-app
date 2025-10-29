<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-lg border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Edit Exercise</h2>

      <UForm
        v-if="loaded"
        :validate="validate"
        :state="state"
        class="space-y-4"
        @submit="onSubmit"
      >
        <UFormField label="Name" name="name">
          <UInput v-model="state.name" />
        </UFormField>

        <UFormField label="Category" name="category">
          <select v-model="state.category" class="border rounded p-2 w-full">
            <option :value="null" disabled>Select category</option>
            <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">
              {{ cat.label }}
            </option>
          </select>
        </UFormField>

        <UFormField label="Intensity" name="intensity">
  <select v-model="state.intensity" class="border rounded p-2 w-full">
    <option :value="null" disabled>Select intensity</option>
    <option v-for="level in intensityOptions" :key="level.value.toString()" :value="level.value">
  {{ level.label }}
</option>
  </select>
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
          <UButton variant="soft" class="px-6" @click="router.back()">Cancel</UButton>
        </div>
      </UForm>

      <p v-else>Loading exercise...</p>
    </div>
  </div>
</template>


<script setup lang="ts">
import { reactive, ref, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"
import { ExerciseCategory, ExerciseIntensity } from "@/stores/exercises"

type ExerciseFormState = {
  id: number
  name: string
  description: string
  difficulty: string
  repetitions: string
  sets: string
  time: string
  comments: string
  category: ExerciseCategory | null
  intensity: ExerciseIntensity | null
}

const route = useRoute()
const router = useRouter()
const exerciseId = Number(route.params.id)
const loaded = ref(false)

const state = reactive<ExerciseFormState>({
  id: 0,
  name: "",
  description: "",
  difficulty: "",
  repetitions: "",
  sets: "",
  time: "",
  comments: "",
  category: null,
  intensity: null,
})

// Kasutame enumist väärtusi
const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))

const validate = (formState: ExerciseFormState) => {
  const errors = []
  if (!formState.name) errors.push({ name: "name", message: "Required" })
  if (!formState.category) errors.push({ name: "category", message: "Select category" })
  if (!formState.intensity) errors.push({ name: "intensity", message: "Select intensity" })
  return errors
}

async function loadExercise() {
  try {
    const res = await fetch(`http://localhost:5055/api/exercises/${exerciseId}`)
    if (!res.ok) throw new Error("Exercise not found")
    const data = await res.json()

    // Category ja Intensity enum väärtustena
    state.id = data.id
    state.name = data.name
    state.description = data.description
    state.difficulty = data.weight ?? data.difficulty
    state.repetitions = data.reps
    state.sets = data.sets
    state.time = data.time
    state.comments = data.comments
    state.category = data.category as ExerciseCategory | null
    state.intensity = data.intensity as ExerciseIntensity | null

    loaded.value = true
  } catch (err) {
    console.error(err)
    router.push("/exercises")
  }
}

async function onSubmit() {
  try {
    const dto = {
      Id: state.id,
      Name: state.name,
      Reps: state.repetitions,
      Sets: state.sets,
      Time: state.time,
      Weight: state.difficulty,
      Category: state.category,
      Intensity: state.intensity,
      Description: state.description,
      Comments: state.comments
    }

    const response = await fetch(`http://localhost:5055/api/exercises/${state.id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(dto)
    })

    if (!response.ok) {
      const errorData = await response.json()
      console.error("Failed to update exercise:", errorData)
      alert("Failed to update exercise.")
      return
    }

    router.push("/exercises")
  } catch (err) {
    console.error("Network error. Could not update exercise.", err)
    alert("Network error. Could not update exercise.")
  }
}

onMounted(loadExercise)

</script>
