<template>
  <div>
    <div v-if="trainingplans.length === 0">
      No trainingplans available
    </div>
    <UTable v-else :columns="columns" :data="trainingplans" class="flex-1" />
  </div>
</template>

<script setup lang="ts">
import { h } from "vue"
import type { TableColumn } from "@nuxt/ui"
import { storeToRefs } from "pinia"
import { useTrainingplanStore, type Trainingplan as Trainingplan } from "@/stores/trainingplans"

defineProps<{ title: string }>()

const trainingplanStore = useTrainingplanStore()
const { trainingplans } = storeToRefs(trainingplanStore)
const router = useRouter()

const columns: TableColumn<Trainingplan>[] = [
  { accessorKey: "id", header: "ID" },
  { accessorKey: "name", header: "Name" },
  {
    accessorKey: "exercises",
    header: "Exercises",
    cell: ({ row }) => {
      const exNames = row.original.exercises.map(ex => ex.name).join(", ")
      return exNames || "-"
    },
  },
  {
    accessorKey: "actions",
    header: "Actions",
    cell: ({ row }) =>
      h("div", { class: "flex gap-2" }, [
        h(
          "button",
          {
            onClick: () =>
              router.push(`/edit/trainingplans/${row.original.id}`),
            class:
              "px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition",
          },
          "Edit"
        ),
        h(
          "button",
          {
            onClick: () =>
              trainingplanStore.removeTrainingplan(row.original.id),
            class:
              "px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition",
          },
          "Delete"
        ),
      ]),
  },
]


</script>