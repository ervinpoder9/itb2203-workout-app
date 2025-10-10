<template>
  <div v-if="trainingplans.length">
    <h2 class="font-bold mb-2">My Training Plans</h2>

    <UButton 
      class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition mb-4"
      @click="createTrainingplan">
      Create trainingplans
    </UButton>

    <ul>
      <li
        v-for="plan in trainingplans"
        :key="plan.id"
        class="border rounded p-3 mb-3 shadow-sm"
      >
        <strong class="text-lg">{{ plan.name }}</strong>
        <div class="mt-2 text-sm">
          <p class="font-medium mb-1">Exercises:</p>
          <div v-if="plan.exercises.length" class="space-y-1">
            <div v-for="e in plan.exercises" :key="e.id">
              • {{ e.name }}
            </div>
          </div>
          <div v-else class="italic text-gray-500">
            No exercises added
          </div>
        </div>
      </li>
    </ul>
  </div>

  <div v-else class="text-gray-500 italic">
    No training plans created yet.
  </div>
</template>

<script setup lang="ts">
import { useWorkoutPlanStore } from "~/stores/trainingplans"

const { trainingplans } = useWorkoutPlanStore()

async function createTrainingplan() {
  await navigateTo('/createTrainingplan')
}
</script>
