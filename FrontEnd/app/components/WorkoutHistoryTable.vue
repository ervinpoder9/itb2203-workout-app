<template>
  <div class="w-full">

    <!-- SEARCH + ACTION -->
    <div class="flex justify-between items-center mb-4 gap-4">
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Search by date or exercise..."
        class="w-full max-w-sm border rounded-lg px-3 py-2 text-sm
               border-gray-300 dark:border-slate-700 dark:bg-slate-800"
      />

      <button
        v-if="enableImportExport"
        class="px-4 py-2 bg-purple-600 hover:bg-purple-700 text-white
               rounded-lg text-sm font-semibold"
        @click="openSelectModal"
      >
        Export workouts
      </button>
    </div>

    <!-- TABLE -->
    <div class="overflow-x-auto rounded-xl border bg-white dark:bg-slate-800">
      <table class="min-w-full text-sm">
        <thead>
          <tr>
            <th class="p-3 text-left">Workout</th>
            <th class="p-3 text-left">Date</th>
            <th class="p-3 text-left">Time</th>
            <th class="p-3 text-left">Exercises</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="w in filteredWorkouts" :key="w.id">
            <td class="p-3 font-medium">
              {{ w.name || "Workout" }}
            </td>
            <td class="p-3">{{ formatDate(w.date) }}</td>
            <td class="p-3">{{ formatTime(w.date) }}</td>
            <td class="p-3">{{ w.exercises.length }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- 1️⃣ SELECT MODAL -->
    <div
      v-if="showSelectModal"
      class="fixed inset-0 bg-black/50 flex items-center justify-center z-50"
    >
      <div class="bg-white dark:bg-slate-900 rounded-xl p-6
                  w-full max-w-3xl shadow-xl">

        <h2 class="text-xl font-semibold mb-4">
          Select workouts to export
        </h2>

        <div class="max-h-[300px] overflow-y-auto border rounded-lg">
          <label
            v-for="w in workouts"
            :key="w.id"
            class="flex items-center gap-3 p-3 border-b cursor-pointer"
          >
            <input
              type="checkbox"
              :checked="selectedIds.includes(w.id)"
              @change="toggle(w.id)"
            />
            <span>
              <span class="font-semibold">
                {{ w.name || 'Workout' }}
              </span>
              · {{ formatDate(w.date) }} · {{ formatTime(w.date) }}
              ({{ w.exercises.length }} exercises)
            </span>
          </label>
        </div>

        <div class="flex justify-between mt-6">
          <button
            class="px-4 py-2 bg-gray-500 text-white rounded-lg"
            @click="closeSelectModal"
          >
            Cancel
          </button>

          <button
            class="px-4 py-2 bg-green-600 text-white rounded-lg
                   disabled:opacity-40"
            :disabled="selectedIds.length === 0"
            @click="openPreviewModal"
          >
            Preview & Export
          </button>
        </div>
      </div>
    </div>

    <!-- 2️⃣ PREVIEW MODAL -->
    <div
      v-if="showPreviewModal"
      class="fixed inset-0 bg-black/50 flex items-center justify-center z-50"
    >
      <div class="bg-white dark:bg-slate-900 rounded-xl p-6
                  w-full max-w-4xl shadow-xl">

        <h2 class="text-xl font-semibold mb-4">
          Export preview (not saved)
        </h2>

        <div class="max-h-[400px] overflow-y-auto space-y-6 text-sm">
          <div
            v-for="w in previewWorkouts"
            :key="w.id"
            class="border rounded-lg p-4"
          >
            <div class="font-semibold mb-2">
              {{ w.name || 'Workout' }} · {{ formatDate(w.date) }} · {{ formatTime(w.date) }}
            </div>

            <table class="w-full text-xs border">
              <thead class="bg-gray-100 dark:bg-slate-700">
                <tr>
                  <th class="p-2 text-left">Exercise</th>
                  <th class="p-2">Set</th>
                  <th class="p-2">Weight</th>
                  <th class="p-2">Reps</th>
                  <th class="p-2">Time</th>
                  <th class="p-2">Distance</th>
                </tr>
              </thead>
              <tbody>
                <template v-for="(ex, ei) in w.exercises" :key="ei">
                  <tr v-for="(s, si) in ex.sets" :key="si">
                    <td class="p-2">
                      <span v-if="si === 0">{{ ex.name }}</span>
                    </td>
                    <td class="p-2 text-center">{{ si + 1 }}</td>
                    <td class="p-2 text-center">{{ s.weight }}</td>
                    <td class="p-2 text-center">{{ s.reps }}</td>
                    <td class="p-2 text-center">{{ s.time }}</td>
                    <td class="p-2 text-center">{{ s.distance }}</td>
                  </tr>
                </template>
              </tbody>
            </table>
          </div>
        </div>

        <div class="flex justify-between mt-6">
          <button
            class="px-4 py-2 bg-green-600 hover:bg-green-700 text-white rounded-lg"
            @click="downloadCsv"
          >
            Download CSV
          </button>

          <button
            class="px-4 py-2 bg-gray-500 hover:bg-gray-600 text-white rounded-lg"
            @click="closePreviewModal"
          >
            Close
          </button>
        </div>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from "vue"

/* ===== PROPS ===== */
const props = defineProps<{
  enableImportExport?: boolean
  username?: string
}>()

const enableImportExport = props.enableImportExport ?? false
const username = computed(() => props.username || "User")


/* ===== TYPES ===== */
interface SetEntry {
  weight: string
  reps: string
  time: string
  distance: string
}
interface ExerciseEntry {
  name: string
  sets: SetEntry[]
}
interface WorkoutSession {
  id: number
  name: string
  date: string
  exercises: ExerciseEntry[]
}

/* ===== STATE ===== */
const workouts = ref<WorkoutSession[]>([])
const selectedIds = ref<number[]>([])
const searchQuery = ref("")

const showSelectModal = ref(false)
const showPreviewModal = ref(false)

/* ===== FETCH ===== */
onMounted(async () => {
  const { $api } = useNuxtApp()
  const data = await $api<any[]>("/api/workout")

  workouts.value = data.map(w => ({
    id: w.id,
    name: w.name,  
    date: w.date,
    exercises: normalizeExercises(w.exercises)
  }))
})

function normalizeExercises(exs: any[]): ExerciseEntry[] {
  return exs.map(e => {
    const weights = e.weight.split(",")
    const reps = e.reps.split(",")
    const times = (e.time ?? "").split(",")
    const distances = (e.distance ?? "").split(",")

    const len = Math.max(weights.length, reps.length, times.length, distances.length)
    const sets: SetEntry[] = []

    for (let i = 0; i < len; i++) {
      sets.push({
        weight: weights[i] || "",
        reps: reps[i] || "",
        time: times[i] || "",
        distance: distances[i] || ""
      })
    }
    return { name: e.name, sets }
  })
}

/* ===== COMPUTED ===== */
const filteredWorkouts = computed(() =>
  workouts.value.filter(w =>
    formatDate(w.date).includes(searchQuery.value) ||
    w.exercises.some(e =>
      e.name.toLowerCase().includes(searchQuery.value.toLowerCase())
    )
  )
)

const previewWorkouts = computed(() =>
  workouts.value.filter(w => selectedIds.value.includes(w.id))
)

/* ===== ACTIONS ===== */
function toggle(id: number) {
  const i = selectedIds.value.indexOf(id)
  i >= 0 ? selectedIds.value.splice(i, 1) : selectedIds.value.push(id)
}

function openSelectModal() {
  selectedIds.value = []
  showSelectModal.value = true
}

function closeSelectModal() {
  showSelectModal.value = false
  selectedIds.value = []
}

function openPreviewModal() {
  showSelectModal.value = false
  showPreviewModal.value = true
}

function closePreviewModal() {
  showPreviewModal.value = false
  selectedIds.value = []
}

/* ===== CSV EXPORT ===== */
function downloadCsv() {
  const rows: string[] = []
  rows.push("Workout,Date,Time,Exercise,Set,Weight,Reps,TimeSet,Distance")

  previewWorkouts.value.forEach(w => {
    const d = formatDate(w.date)
    const t = formatTime(w.date)

    w.exercises.forEach(ex => {
      ex.sets.forEach((s, i) => {
        rows.push(
          [w.name,d, t, ex.name, i + 1, s.weight, s.reps, s.time, s.distance]
            .map(v => `"${v}"`)
            .join(",")
        )
      })
    })
  })

  const blob = new Blob([rows.join("\n")], { type: "text/csv;charset=utf-8;" })
  const url = URL.createObjectURL(blob)
  const a = document.createElement("a")
  a.href = url
  a.download = `Workout-history-${username.value}.csv`
  a.click()
  URL.revokeObjectURL(url)
}

/* ===== UTILS ===== */
function formatDate(d: string) {
  return new Date(d).toLocaleDateString("et-EE")
}
function formatTime(d: string) {
  return new Date(d).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
}
</script>
