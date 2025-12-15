<template>
  <BasePage>
    <template #nav>
      <div class="flex items-center justify-between w-full">
        <div class="flex items-center gap-2 text-gray-600 dark:text-gray-300">
          <span class="text-lg"><ToDashboardButton /></span>
        </div>
        <LogoutButton />
      </div>
    </template>

    <div
      v-if="showPlanModal"
      class="fixed inset-0 bg-white/40 dark:bg-black/60 flex items-center justify-center z-50"
    >
      <div
        class="rounded-lg p-4 sm:p-6 w-[90%] max-w-md shadow-lg
               bg-white dark:bg-slate-800 dark:text-gray-100
               dark:border dark:border-slate-700"
      >
        <h2 class="text-xl font-semibold mb-4">Select Training Plans</h2>

        <div class="max-h-64 overflow-y-auto space-y-2 pr-2">
          <label
            v-for="plan in trainingPlanStore.trainingplans"
            :key="plan.id"
            class="flex items-center gap-2"
          >
            <input
              v-model="selectedPlans"
              type="checkbox"
              :value="plan.id"
              class="form-checkbox h-4 w-4 text-green-500"
            />
            {{ plan.name }}
          </label>
        </div>

        <div class="flex justify-end gap-3 mt-6">
          <button
            class="px-4 py-2 rounded-lg bg-gray-300 dark:bg-slate-700"
            @click="showPlanModal = false"
          >
            Cancel
          </button>
          <button
            class="px-4 py-2 rounded-lg bg-green-500 text-white"
            @click="downloadCsvPlans"
          >
            Download CSV
          </button>
        </div>
      </div>
    </div>

    <div>
      <h1 class="text-3xl font-bold mb-4 text-green-600">Training Plans</h1>

            <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
        <NuxtLink to="/addTrainingplans">
          <button
            class="px-4 py-2 bg-green-500 hover:bg-green-600
                  text-white text-sm font-semibold rounded-lg shadow-md transition"
          >
            + Add Plan
          </button>
        </NuxtLink>

        <div class="flex gap-3">
          <button
            class="px-4 py-2 bg-green-500 hover:bg-green-600
                  text-white text-sm font-semibold rounded-lg shadow-md transition"
            title="Export selected training plans to a CSV file"
            @click="showPlanModal = true"
          >
            Export CSV
          </button>

          <button
            class="px-4 py-2 bg-green-500 hover:bg-green-600
                  text-white text-sm font-semibold rounded-lg shadow-md transition"
            title="Import training plans from a CSV file"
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
          />
        </div>
      </div>

      <div class="mt-6 px-1 sm:px-0">
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Search training plans..."
          class="w-full border rounded-lg px-3 py-2 text-sm shadow-sm
                 border-gray-300 dark:border-slate-700 dark:bg-slate-800
                 focus:ring-2 focus:ring-green-500 outline-none transition"
        />
      </div>

      <div class="mt-6">
        <TrainingplansList :search="searchQuery" title="Training Plans" />
      </div>
    </div>
  </BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from "vue"
import { useTrainingplanStore } from "@/stores/trainingplans"
import { useWorkoutStore } from "@/stores/exercises"

interface ExerciseDetails {
  id: number
  name: string
  category?: string
  intensity?: string
}

interface WorkoutPlanDetails {
  id: number
  name: string
  exercises: ExerciseDetails[]
}

definePageMeta({ middleware: "auth" })

const searchQuery = ref("")
const showPlanModal = ref(false)
const selectedPlans = ref<number[]>([])
const csvInput = ref<HTMLInputElement | null>(null)
const username = ref("User")

const trainingPlanStore = useTrainingplanStore()
const workoutStore = useWorkoutStore()

onMounted(() => {
  trainingPlanStore.fetchTrainingplans()
  workoutStore.fetchExercises?.()
})

onMounted(async () => {
  if (!import.meta.client) return

  const stored = localStorage.getItem("username")
  if (stored) {
    username.value = stored
    return
  }

  const token = localStorage.getItem("token")
  if (!token) return

  try {
    const { $api } = useNuxtApp()
    const res: any = await $api("/api/auth/me")
    if (res?.username) {
      username.value = res.username
      localStorage.setItem("username", res.username)
    }
  } catch {
    username.value = "User"
  }
})

watch(showPlanModal, open => {
  if (!open) selectedPlans.value = []
})

const downloadCsvPlans = async () => {
  if (selectedPlans.value.length === 0) {
    alert("Select at least one training plan.")
    return
  }

  const { $api } = useNuxtApp()

  const csvEscape = (v: any) =>
    `"${String(v ?? "").replace(/"/g, '""')}"`

  const rows: string[] = []
  rows.push("Plan,Exercise,Category,Intensity")

  const detailsList = await Promise.all(
  selectedPlans.value.map(id =>
    $api(`/api/workoutplans/${id}/details`) as Promise<WorkoutPlanDetails>
  )
)

for (const details of detailsList) {
  const planName = details.name

  for (const ex of details.exercises) {
    rows.push([
      csvEscape(planName),
      csvEscape(ex.name),
      csvEscape(ex.category ?? "-"),
      csvEscape(ex.intensity ?? "-")
    ].join(","))
  }
}

  const blob = new Blob([rows.join("\n")], {
    type: "text/csv;charset=utf-8;"
  })

  const url = URL.createObjectURL(blob)
  const a = document.createElement("a")
  a.href = url
  a.download = `training-plans-${username.value}.csv`
  a.click()

  URL.revokeObjectURL(url)
  showPlanModal.value = false
}

const openCsvDialog = () => csvInput.value?.click()

function smartCsvSplit(row: string): string[] {
  const result: string[] = []
  let current = ""
  let inQuotes = false

  for (let i = 0; i < row.length; i++) {
    const char = row[i]

    if (char === '"' && row[i + 1] === '"') {
      current += '"'
      i++
    } else if (char === '"') {
      inQuotes = !inQuotes
    } else if (char === "," && !inQuotes) {
      result.push(current)
      current = ""
    } else {
      current += char
    }
  }

  result.push(current)
  return result
}

const normalize = (v: string) =>
  v.replace(/"/g, "").trim().toLowerCase()

const uploadCsv = async (e: Event) => {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (!file) return

  const { $api } = useNuxtApp()

  // 1️⃣ Lae kasutaja olemasolevad harjutused
  if (!workoutStore.exercises?.length) {
    await workoutStore.fetchExercises()
  }

  // name(normalized) -> exerciseId (AINULT kasutaja harjutused)
  const exerciseCache = new Map<string, number>()
  for (const ex of workoutStore.exercises) {
    exerciseCache.set(normalize(ex.name), ex.id)
  }

  // 2️⃣ Loe CSV
  const text = await file.text()
  const lines = text
    .split("\n")
    .map(l => l.trim())
    .filter(Boolean)

  if (lines.length <= 1) {
    alert("CSV is empty.")
    return
  }

  lines.shift() // eemalda header

  /**
   * planKey (normalized) -> {
   *   name: päris nimi (UI / DB jaoks)
   *   exerciseIds: number[]
   * }
   */
  const plansMap = new Map<
    string,
    { name: string; exerciseIds: number[] }
  >()

  // 3️⃣ CSV ridade töötlemine
  for (const line of lines) {
    const [rawPlan, rawName, rawCategory, rawIntensity] = smartCsvSplit(line)
    if (!rawPlan || !rawName) continue

    // --- Plan ---
    const planName = rawPlan.replace(/"/g, "").trim()
    const planKey = normalize(planName)

    // --- Exercise ---
    const exerciseName = rawName.replace(/"/g, "").trim()
    const exerciseKey = normalize(exerciseName)

    let exerciseId = exerciseCache.get(exerciseKey)

    // 4️⃣ Loo harjutus ainult siis, kui kasutajal seda veel pole
    if (!exerciseId) {
      const created: { id: number } = await $api("/api/exercises", {
        method: "POST",
        body: {
          name: exerciseName,
          category: rawCategory?.replace(/"/g, "").trim() || null,
          intensity: rawIntensity?.replace(/"/g, "").trim() || null
        }
      })

      if (!created?.id) {
        console.warn("Exercise creation failed:", exerciseName)
        continue
      }

      exerciseId = created.id
      exerciseCache.set(exerciseKey, exerciseId)
    }

    // 5️⃣ Seo plaan ↔ harjutus
    if (!plansMap.has(planKey)) {
      plansMap.set(planKey, {
        name: planName,
        exerciseIds: []
      })
    }

    const plan = plansMap.get(planKey)!
    if (!plan.exerciseIds.includes(exerciseId)) {
      plan.exerciseIds.push(exerciseId)
    }
  }

  // 6️⃣ Loo plaanid
  for (const plan of plansMap.values()) {
    await trainingPlanStore.addTrainingplan({
      name: plan.name,
      exerciseIds: plan.exerciseIds
    })
  }

  alert("CSV import completed successfully (user-based, deduplicated).")

  // reset file input
  if (csvInput.value) {
    csvInput.value.value = ""
  }
}

</script>
