<template>
  <div class="p-4 space-y-4">
    <h2 class="text-xl font-bold">Exercise in Trainingplans</h2>

    <div class="space-y-4">
      <div class="flex items-center gap-2">
        <label for="exercise" class="font-medium">Select Exercise:</label>
        <select
          id="exercise"
          v-model="selectedExerciseId"
          class="border border-gray-300 rounded p-2 text-green-300"
        >
          <option disabled value="">Choose exercise</option>
          <option
            v-for="ex in exercises"
            :key="ex.id"
            :value="ex.id"
          >
            {{ ex.name }}
          </option>
        </select>
      </div>

      <div v-if="!selectedExerciseId" class="text-gray-00">
        Please select an exercise to view related training plans.
      </div>

      <div v-else>
        <h3 class="text-lg font-semibold mt-4">
          Training Plans including this exercise:
        </h3>

        <div v-if="relatedPlans.length === 0" class="text-gray-500">
          This exercise is not included in any training plan.
        </div>

        <div v-else>
          <UTable
            :columns="columns"
            :data="relatedPlans"
            class="mt-2 flex-1"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from "vue"
import type { TableColumn } from "@nuxt/ui"
import { useWorkoutStore } from "@/stores/exercises"
import { useTrainingplanStore } from "@/stores/trainingplans"
import type { Trainingplan } from "@/stores/trainingplans"
import type { Exercise } from "@/stores/exercises"
import { storeToRefs } from "pinia"

const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()

const { exercises } = storeToRefs(workoutStore)
const { trainingplans } = storeToRefs(trainingplanStore)

const selectedExerciseId = ref<number | "">("")

const relatedPlans = computed(() => {
  if (!selectedExerciseId.value) return []
  return trainingplans.value.filter(tp =>
    tp.exercises.some(ex => ex.id === Number(selectedExerciseId.value))
  )
})

const columns: TableColumn<Trainingplan>[] = [
  { accessorKey: "id", header: "ID" },
  { accessorKey: "name", header: "Training Plan Name" },
  {
    accessorKey: "exercises",
    header: "Exercises",
    cell: ({ row }) =>
      row.original.exercises?.map((ex: Exercise) => ex.name).join(", ") || "-",
  },
]
</script>