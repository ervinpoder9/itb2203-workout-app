<template>
  <div class="relative flex justify-center items-center min-h-screen p-4 bg-slate-50 dark:bg-slate-900 text-gray-800 dark:text-gray-100">
    <div class="absolute top-4 right-4">
      <LogoutButton />
    </div>

    <div class="bg-white dark:bg-slate-800 shadow-lg rounded-2xl p-8 w-full max-w-4xl border border-gray-200 dark:border-slate-700">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">
        Edit Training Plan
      </h2>

      <UForm :validate="validate" :state="state" class="space-y-6" @submit="onSubmit">
        <UFormField label="Name" name="name">
          <UInput v-model="state.name" class="dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100" />
        </UFormField>

        <UFormField label="Category" name="category">
          <select v-model="state.category" class="border rounded-lg p-2 w-full dark:bg-slate-800 dark:border-slate-700 dark:text-gray-100 focus:ring-2 focus:ring-green-500 outline-none transition">
            <option value="" disabled>Select category</option>
            <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">{{ cat.label }}</option>
          </select>
        </UFormField>

        <workoutBuilderEdit
          :exercises="state.exercisesDetails"
          @update:exercises="state.exercisesDetails = $event"
          @save="onSubmit"
          @discard="router.push('/trainingplans')"
        />
      </UForm>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, computed, ref, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"
import LogoutButton from "~/components/LogoutButton.vue"
import workoutBuilderEdit from "@/components/workoutBuilderEdit.vue"
import { useTrainingplanStore } from "@/stores/trainingplans"
import type { Trainingplan } from "@/stores/trainingplans"
import type { FormError } from "@nuxt/ui"

definePageMeta({ middleware: 'auth' })

const route = useRoute()
const router = useRouter()
const { getTrainingplanById, updateTrainingplan } = useTrainingplanStore()
const workoutStore = useWorkoutStore()

onMounted(async () => {
  if (!workoutStore.exercises.length) {
    await workoutStore.getAllExercises()
  }
})

const exercises = computed(() => workoutStore.exercises)

const trainingplanId = Number(route.params.id)
const existingTrainingplan = getTrainingplanById(trainingplanId)
if (!existingTrainingplan) router.push("/trainingplans")

const selectedCategory = ref(existingTrainingplan?.exercises[0]?.category ?? "All")

const categoryOptions = [
  { label: "All categories", value: "All" },
  ...Object.values(ExerciseCategory).map(label => ({
    label,
    value: label as ExerciseCategory,
  })),
]

const state = reactive({
  id: existingTrainingplan?.id ?? 0,
  name: existingTrainingplan?.name ?? "",
  exercises: existingTrainingplan?.exercises.map(ex => ex.id) ?? [] as number[],
  exercisesDetails: existingTrainingplan?.exercises.map(ex => ({
    id: ex.id,
    name: ex.name,
    sets: [{ weight: "", reps: "", time: "" }]
  })) ?? [],
  category: selectedCategory,
})

const validate = (state: Trainingplan): FormError[] => {
  const errors: FormError[] = []
  if (!state.name) errors.push({ name: "name", message: "Required" })
  return errors
}

async function onSubmit() {
  const updatedPlan: Trainingplan = {
    ...existingTrainingplan!,
    name: state.name,
    exercises: state.exercisesDetails.map(ex => ({
      id: ex.id,
      name: ex.name,
      category: exercises.value.find(e => e.id === ex.id)?.category ?? null,
      intensity: exercises.value.find(e => e.id === ex.id)?.intensity ?? "",
      description: "",
      weight: ex.sets.map(s => s.weight).join(","),
      reps: ex.sets.map(s => s.reps).join(","),
      time: ex.sets.map(s => s.time).join(","),
      comments: "",
      sets: ""
    }))
  }

  await updateTrainingplan(updatedPlan)
  await router.push("/trainingplans")
}
</script>