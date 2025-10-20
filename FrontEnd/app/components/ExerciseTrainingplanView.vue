<template>
  <div class="p-4 space-y-4">
    <h2 class="text-xl font-bold">Exercise in Trainingplans</h2>

    <div v-if="!exercise" class="text-gray-500">
      No exercise selected.
    </div>

    <div v-else>
      <h3 class="text-lg font-semibold mt-4">
        Training Plans including exercise: <span class="font-bold">{{ exercise.name }}</span>
      </h3>

      <div v-if="relatedPlans.length === 0" class="text-gray-500">
        This exercise is not included in any training plan.
      </div>

      <div v-else>
        <UTable :columns="columns" :data="relatedPlans" class="mt-2 flex-1" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from "vue"
import type { TableColumn } from "@nuxt/ui"
import { useTrainingplanStore } from "@/stores/trainingplans"
import type { Trainingplan } from "@/stores/trainingplans"
import type { Exercise } from "@/stores/exercises"
import { storeToRefs } from "pinia"

const props = defineProps<{ exercise: Exercise | null }>()

const trainingplanStore = useTrainingplanStore()
const { trainingplans } = storeToRefs(trainingplanStore)

const relatedPlans = computed(() => {
  if (!props.exercise) return []
  return trainingplans.value.filter(tp =>
    tp.exercises.some(ex => ex.id === props.exercise!.id)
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