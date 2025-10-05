<template>
  <div>
    <h1>{{ title }}</h1>
    <div v-if="exercises.length === 0">
      Harjutused puuduvad
    </div>
    <UTable v-else :columns="columns" :data="exercises" class="flex-1" />
  </div>
</template>

<script setup lang="ts">
import type { TableColumn } from "@nuxt/ui"
import { storeToRefs } from "pinia"
import { useWorkoutStore, type Exercise } from "@/stores/exercises"


defineProps<{ title: string }>()

const workoutStore = useWorkoutStore()
const { exercises } = storeToRefs(workoutStore)

const columns: TableColumn<Exercise>[] = [
  { accessorKey: "id", header: "ID" },
  { accessorKey: "name", header: "Nimetus" },
  { accessorKey: "description", header: "Kirjeldus" },
  { accessorKey: "actions",
    header: "Tegevused",
    cell: ({ row }) =>
      h(
        "button",
        {
          onClick: () => workoutStore.removeExercise(row.original.id),
        },
        []
      ),
  },
]
</script>