<template>
  <div class="p-4 space-y-4">
    <h2 class="text-xl font-bold">Exercise in Trainingplans</h2>

    <div v-if="!exercise" class="text-gray-500">
      No exercise selected.
    </div>

    <div v-else>
      <h3 class="text-lg font-semibold mb-2">
        Training Plans including exercise:
        <span class="font-bold">{{ exercise.name }}</span>
      </h3>

      <div v-if="relatedPlans.length === 0" class="text-gray-500">
        This exercise is not included in any training plan.
      </div>

      <div v-else>
        <div class="overflow-x-auto rounded-xl border">
          <table class="min-w-full text-sm">
            <thead class="border-t border-gray-200 dark:bg-slate-700">
              <tr>
                <th class="p-3 text-left">ID</th>
                <th class="p-3 text-left">Training Plan Name</th>
                <th class="p-3 text-left">Exercises</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="plan in paginatedPlans"
                :key="plan.id"
                class="border-t border-gray-200 dark:border-slate-700 hover:bg-gray-50 dark:hover:bg-slate-700 transition cursor-pointer"
              >
                <td class="p-3">{{ plan.id }}</td>
                <td class="p-3 font-medium">{{ plan.name }}</td>
                <td class="p-3">
                  {{ plan.exercises.map(ex => ex.name).join(", ") || "-" }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <div class="flex justify-between items-center mt-4">
          <button
            class="px-4 py-2 border rounded disabled:opacity-50"
            :disabled="currentPage === 1"
            @click="currentPage--"
          >
            Previous
          </button>
          <span>Page {{ currentPage }} of {{ totalPages }}</span>
          <button
            class="px-4 py-2 border rounded disabled:opacity-50"
            :disabled="currentPage === totalPages"
            @click="currentPage++"
          >
            Next
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from "vue"
import { useTrainingplanStore } from "@/stores/trainingplans"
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

const currentPage = ref(1)
const pageSize = 5

watch(relatedPlans, () => {
  currentPage.value = 1
})

const totalPages = computed(() =>
  Math.max(1, Math.ceil(relatedPlans.value.length / pageSize))
)

const paginatedPlans = computed(() => {
  const start = (currentPage.value - 1) * pageSize
  return relatedPlans.value.slice(start, start + pageSize)
})
</script>