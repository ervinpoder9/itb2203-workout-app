<template>
  <div class="space-y-6">

    <!-- HEADER -->
    <h2 class="text-xl font-semibold">
      Training plans containing
      <span class="text-green-400">{{ exercise?.name }}</span>
    </h2>

    <!-- EMPTY -->
    <div
      v-if="relatedPlans.length === 0"
      class="text-gray-400 text-sm"
    >
      This exercise is not included in any training plan.
    </div>

    <!-- LIST (NO TABLE) -->
    <div v-else class="divide-y divide-slate-700/60">
      <div
        v-for="plan in paginatedPlans"
        :key="plan.id"
        class="py-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3"
      >
        <!-- PLAN NAME -->
        <div class="font-medium text-gray-100">
          {{ plan.name }}
        </div>

        <!-- EXERCISES -->
        <div class="flex flex-wrap gap-2">
          <span
            v-for="ex in (plan.exercises ?? [])"
            :key="ex.id"
            class="px-3 py-1 text-xs rounded-full
                   bg-green-600/20 text-green-400
                   border border-green-600/40"
          >
            {{ ex.name }}
          </span>
        </div>
      </div>
    </div>

    <!-- PAGINATION -->
    <div
      v-if="totalPages > 1"
      class="flex justify-between items-center text-sm text-gray-400 pt-2"
    >
      <button
        class="px-4 py-2 rounded-lg bg-slate-800
               disabled:opacity-40"
        :disabled="currentPage === 1"
        @click="currentPage--"
      >
        ← Previous
      </button>

      <span>
        Page {{ currentPage }} / {{ totalPages }}
      </span>

      <button
        class="px-4 py-2 rounded-lg bg-slate-800
               disabled:opacity-40"
        :disabled="currentPage === totalPages"
        @click="currentPage++"
      >
        Next →
      </button>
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
    (tp.exercises ?? []).some(ex => ex.id === props.exercise!.id)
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
