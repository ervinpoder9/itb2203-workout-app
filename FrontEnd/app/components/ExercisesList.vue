<template>
  <div>
    <div v-if="exercises.length === 0">
      Harjutused puuduvad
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
  { accessorKey: "name", header: "Nimetus" },
  { accessorKey: "description", header: "Kirjeldus" },
  { accessorKey: "raskus", header: "Raskus" },
  { accessorKey: "kordused", header: "Kordused" },
  { accessorKey: "seeria", header: "Seeria" },
  { accessorKey: "aeg", header: "Aeg" },
  { accessorKey: "kommentaarid", header: "Kommentaarid" },
  {
    accessorKey: "actions",
    header: "Tegevused",
    cell: ({ row }) =>
      h("div", { class: "flex gap-2" }, [
        h(
          "button",
          {
            onClick: () => router.push(`/edit/${row.original.id}`),
            class:
              "px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition",
          },
          "Muuda"
        ),
        h(
          "button",
          {
            onClick: () => workoutStore.removeExercise(row.original.id),
            class:
              "px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition",
          },
          "Kustuta"
        ),
      ]),
  },
]
</script>
