<template>
  <BasePage>
    <template #nav>
      <div class="flex items-center justify-between w-full">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <span class="text-lg">
            <ToDashboardButton />
          </span>
        </div>
        <LogoutButton />
      </div>
    </template>

    <div
      v-if="showPlanModal"
      class="fixed inset-0 
      bg-white bg-opacity-40
      dark:bg-black dark:bg-opacity-60
      flex items-center justify-center z-50"
    >
      <div
        class="rounded-lg p-6 w-full max-w-md shadow-lg
        bg-white text-gray-800
          dark:bg-slate-800 dark:text-gray-100 dark:border dark:border-slate-700"
      >
        <h2 class="text-xl font-semibold mb-4 text-gray-800 dark:text-gray-100">
          Select Training Plans
        </h2>

        <div class="max-h-64 overflow-y-auto space-y-2">
          <label
            v-for="plan in trainingPlanStore.trainingplans"
            :key="plan.id"
            class="flex items-center gap-2 text-gray-700 dark:text-gray-300"
          >
            <input
              v-model="selectedPlans"
              type="checkbox"
              :value="plan.id"
              class="form-checkbox h-4 w-4 text-green-500
              dark:bg-slate-700 dark:border-slate-500"
            >
            {{ plan.name }}
          </label>
        </div>

        <div class="flex justify-end gap-3 mt-6">
          <button
            class="px-4 py-2 rounded-lg
              bg-gray-300 text-gray-800
              dark:bg-slate-700 dark:text-gray-200"
            @click="showPlanModal = false"
          >
            Cancel
          </button>

          <button
            class="px-4 py-2 rounded-lg
              bg-green-500 text-white hover:bg-green-600"
            @click="downloadCsvPlans"
          >
            Download CSV
          </button>
        </div>
      </div>
    </div>

    <div>
      <h1 class="text-3xl font-bold mb-4 text-green-600">Training Plans</h1>

      <div class="flex justify-between items-center mb-6">
        <NuxtLink to="/addTrainingplans">
          <button
            class="px-4 py-2 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-lg shadow-md transition"
          >
            + Add Plan
          </button>
        </NuxtLink>

        <div class="flex items-center gap-3">

          <button
            class="px-4 py-2 bg-green-600 hover:bg-green-700 text-white font-semibold rounded-lg shadow-md transition"
            @click="showPlanModal = true"
          >
            Export CSV
          </button>

          <button
            class="px-4 py-2 bg-green-600 hover:bg-green-700 text-white font-semibold rounded-lg shadow-md transition"
            @click="openCsvDialog"
          >
            Import CSV
          </button>

          <input
            ref="csvInput"
            type="file"
            accept=".csv"
            class="hidden"
            @change="uploadCsv"
          >

          <input
            v-model="searchQuery"
            type="text"
            placeholder="Search by name..."
            class="border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700
              focus:ring-2 focus:ring-green-500 outline-none"
          >
        </div>
      </div>

      <TrainingplansList :search="searchQuery" title="Training Plans" />
    </div>
  </BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from "vue"
import { useTrainingplanStore } from "@/stores/trainingplans"
import { useWorkoutStore } from "@/stores/exercises"

definePageMeta({ middleware: 'auth' })


const searchQuery = ref('')
const trainingPlanStore = useTrainingplanStore()
const workoutStore = useWorkoutStore()

onMounted(() => {
  trainingPlanStore.fetchTrainingplans()
  workoutStore.fetchExercises?.()
})

const csvInput = ref<HTMLInputElement | null>(null)
const openCsvDialog = () => csvInput.value?.click()

const showPlanModal = ref(false)
const selectedPlans = ref<number[]>([])

const downloadCsvPlans = () => {
  if (selectedPlans.value.length === 0) {
    alert("Select at least one training plan.")
    return
  }

  const plansToExport = trainingPlanStore.trainingplans.filter(p =>
    selectedPlans.value.includes(p.id)
  )

  const escape = (v: string) => `"${v.replace(/"/g, '""')}"`

  const rows = plansToExport.map(plan => {
    const exerciseNames = plan.exercises.map(ex => ex.name).join(";")
    return [
      escape(plan.name),
      escape(exerciseNames),
      plan.isFavorite ? "true" : "false"
    ]
  })

  const header = ["Name", "ExerciseNames", "IsFavorite"]
  const csv = [header, ...rows].map(r => r.join(",")).join("\n")

  const blob = new Blob([csv], { type: "text/csv" })
  const url = URL.createObjectURL(blob)

  const a = document.createElement("a")
  a.href = url
  a.download = "training_plans_selected.csv"
  a.click()

  URL.revokeObjectURL(url)
  showPlanModal.value = false
}

function smartCsvSplit(row: string): string[] {
  const result = []
  let current = ""
  let inQuotes = false

  for (let i = 0; i < row.length; i++) {
    const char = row[i]

    if (char === '"' && row[i + 1] === '"') {
      current += '"'
      i++
      continue
    }

    if (char === '"') {
      inQuotes = !inQuotes
      continue
    }

    if (char === ',' && !inQuotes) {
      result.push(current)
      current = ""
      continue
    }

    current += char
  }

  result.push(current)
  return result
}

const uploadCsv = async (e: Event) => {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (!file) return

  const text = await file.text()
  const lines = text.split("\n").map(l => l.trim()).filter(l => l.length > 0)

  lines.shift()

  for (const line of lines) {
    const [name = "", exerciseNames = "", isFavorite = "false"] =
      smartCsvSplit(line)

    const exercises = exerciseNames
      .split(";")
      .map(n => workoutStore.exercises.find(e => e.name.trim() === n.trim()))
      .filter(Boolean)

    await trainingPlanStore.addTrainingplan({
      name: name.replace(/"/g, ""),
      exercises: exercises as any[],
      isFavorite: isFavorite === "true"
    })
  }

  await trainingPlanStore.fetchTrainingplans()
  alert("CSV imported.")
}
</script>
