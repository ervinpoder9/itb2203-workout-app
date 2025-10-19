<template>
  <div>
    <div v-if="exercises.length === 0">
      No exercises available
    </div>
    <UTable v-else :columns="columns" :data="exercises" class="flex-1" />
  </div>
</template>

<script setup lang="ts">
import { h } from "vue"
import type { TableColumn } from "@nuxt/ui"
import { storeToRefs } from "pinia"
import { useWorkoutStore, type Exercise } from "@/stores/exercises"

defineProps<{ title: string }>()

const workoutStore = useWorkoutStore()
const { exercises } = storeToRefs(workoutStore)
const router = useRouter()

const columns: TableColumn<Exercise>[] = [
  { accessorKey: "id", header: "ID" },
  { accessorKey: "name", header: "Name" },
  { accessorKey: "description", header: "Description" },
  { accessorKey: "difficulty", header: "Difficulty" },
  { accessorKey: "repetitions", header: "Repetitions" },
  { accessorKey: "sets", header: "Sets" },
  { accessorKey: "time", header: "Time" },
  { accessorKey: "comments", header: "Comments" },
  { accessorKey: "category", header: "Category" },
  {
    accessorKey: "actions",
    header: "Actions",
    cell: ({ row }) =>
      h("div", { class: "flex gap-2" }, [
        h(
          "button",
          {
            onClick: () => router.push(`/edit/exercises/${row.original.id}`),
            class:
              "px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition",
          },
          "Edit"
        ),
        h(
          "button",
          {
            onClick: () => workoutStore.removeExercise(row.original.id),
            class:
              "px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition",
          },
          "Delete"
        ),
      ]),
  },
]
</script>