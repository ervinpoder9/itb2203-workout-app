<template>
  <div class="p-4 space-y-4">
    <h2 class="text-xl font-bold">Exercise in Trainingplans</h2>

    <div v-if="!exercise" class="text-gray-500">
      No exercise selected.
    </div>

    <div v-else>
      <h3 class="text-lg font-semibold mb-2">
        Training Plans including exercise: <span class="font-bold">{{ exercise.name }}</span>
      </h3>

      <div v-if="relatedPlans.length === 0" class="text-gray-500">
        This exercise is not included in any training plan.
      </div>

      <div v-else class="overflow-x-auto rounded-xl border">
        <table class="min-w-full text-sm">
          <thead class="bg-gray-50">
            <tr>
              <th class="p-3 text-left">ID</th>
              <th class="p-3 text-left">Training Plan Name</th>
              <th class="p-3 text-left">Exercises</th>
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="plan in relatedPlans"
              :key="plan.id"
              class="border-t hover:bg-gray-50 cursor-default"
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
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from "vue"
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
</script>
