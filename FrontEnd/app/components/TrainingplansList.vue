<template>
  <div class="max-w-6xl mx-auto px-4 py-8">
    <h1 class="text-2xl font-semibold mb-4">Trainingplans</h1>

    <div v-if="trainingplans.length === 0">
      <p class="text-gray-500">No trainingplans available.</p>
    </div>

    <div v-else class="overflow-x-auto rounded-xl border">
      <table class="min-w-full text-sm">
        <thead class="bg-gray-50">
          <tr>
            <th class="p-3 text-left">Name</th>
            <th class="p-3 text-left">Number of exercises</th>
            <th class="p-3 text-left">Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="plan in paginatedPlans"
            :key="plan.id"
            class="cursor-pointer hover:bg-gray-50 border-t"
            @click="selectPlan(plan)"
          >
            <td class="p-3 font-medium">{{ plan.name }}</td>
            <td class="p-3">{{ plan.exercises.length }}</td>
            <td class="p-3">
              <div class="flex gap-2">
                <button
                  class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition"
                  @click.stop="editPlan(plan.id)"
                >
                  Edit
                </button>
                <button
                  class="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition"
                  @click.stop="deletePlan(plan.id)"
                >
                  Delete
                </button>
              </div>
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

    <div v-if="selectedPlan" class="mt-8">
      <h2 class="text-xl font-medium mb-4">{{ selectedPlan.name }} – Exercises</h2>

      <div class="overflow-x-auto rounded-xl border">
        <table class="min-w-full text-sm">
          <thead class="bg-gray-50">
            <tr>
              <th class="p-3 text-left">Exercise</th>
            </tr>
          </thead>
          <tbody>
            <tr
              v-for="exercise in selectedPlan.exercises"
              :key="exercise.id"
              class="border-t"
            >
              <td class="p-3 font-medium">{{ exercise.name }}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <button
        class="mt-4 px-4 py-2 border rounded-md"
        @click="selectedPlan = null"
      >
        Close
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from "vue"
import { storeToRefs } from "pinia"
import { useTrainingplanStore, type Trainingplan } from "@/stores/trainingplans"
import { useRouter } from "vue-router"

const router = useRouter()
const trainingplanStore = useTrainingplanStore()
const { trainingplans } = storeToRefs(trainingplanStore)

const selectedPlan = ref<Trainingplan | null>(null)

function selectPlan(plan: Trainingplan) {
  selectedPlan.value = plan
}

function editPlan(id: number) {
  router.push(`/edit/trainingplans/${id}`)
}

function deletePlan(id: number) {
  trainingplanStore.removeTrainingplan(id)
}

const currentPage = ref(1)
const pageSize = 10

const totalPages = computed(() => Math.ceil(trainingplans.value.length / pageSize))

const paginatedPlans = computed(() => {
  const start = (currentPage.value - 1) * pageSize
  return trainingplans.value.slice(start, start + pageSize)
})
</script>

<style scoped>
.table-row:hover {
  background-color: #f9fafb;
}
</style>