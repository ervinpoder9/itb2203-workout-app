<template>
  <div class="max-w-6xl mx-auto px-4 py-6 min-h-screen">

    <div class="flex justify-between items-center mb-4 gap-4">
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Search by name, exercise or date..."
        class="w-full max-w-sm border rounded-lg px-3 py-2 text-sm
               border-gray-300 dark:border-slate-700 dark:bg-slate-800"
      />

      <div class="flex gap-2">
        <button
          class="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-semibold transition hover:bg-blue-700"
          title="View and import workout history from a CSV file"
          @click="openCsvDialog"
        >
          View CSV
        </button>

        <button
          class="px-4 py-2 bg-green-500 hover:bg-green-600 text-white rounded-lg text-sm font-semibold transition"
          title="Export selected workouts to a CSV file"
          @click="openExportModal"
        >
          Export history
        </button>
      </div>
    </div>

<div class="overflow-x-auto rounded-2xl shadow-lg border border-gray-200 dark:border-slate-700 bg-white dark:bg-slate-800">
  <table class="min-w-full table-fixed text-sm">
    <thead class="bg-green-100 dark:bg-slate-700">
      <tr>
        <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 w-[25%]">Workout</th>
        <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 w-[15%]">Date</th>
        <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 w-[15%]">Time</th>
        <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200 w-[15%]">Exercises</th>
        <th class="p-3 text-right font-semibold text-gray-700 dark:text-gray-200 w-[30%]">Actions</th>
      </tr>
    </thead>

    <tbody>
      <tr
        v-for="w in filteredSessions"
        :key="w.id"
        class="border-t border-gray-200 dark:border-slate-700 hover:bg-gray-50 dark:hover:bg-slate-700 transition cursor-pointer"
        @click="selectedSession = w"
      >
        <td class="p-3 font-medium truncate">{{ w.name }}</td>
        <td class="p-3">{{ formatDate(w.date) }}</td>
        <td class="p-3">{{ formatTime(w.date) }}</td>
        <td class="p-3">{{ w.exercises.length }}</td>

        <td class="p-3 text-right">
          <div class="flex justify-end gap-2">
            <button
              class="px-3 py-1 bg-green-500 hover:bg-green-600 text-white rounded-lg text-xs font-semibold transition"
              @click.stop="saveAsPlan(w)"
            >
              Save as plan
            </button>

            <button
              class="px-3 py-1 bg-gray-500 hover:bg-gray-600 text-white rounded-lg text-xs font-semibold transition"
              @click.stop="editWorkout(w.id)"
            >
              Edit
            </button>

            <button
              class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-xs font-semibold transition"
              @click.stop="deleteWorkout(w.id)"
            >
              Delete
            </button>
          </div>
        </td>
      </tr>
    </tbody>
  </table>
</div>

<div
  v-if="selectedSession"
  class="mt-8 bg-white dark:bg-slate-800 border border-gray-200 dark:border-slate-700 rounded-2xl p-6 shadow-md transition"
>
  <h2 class="font-semibold mb-4">
    Workout details – {{ formatDate(selectedSession.date) }} {{ formatTime(selectedSession.date) }}
  </h2>

  <div class="overflow-x-auto rounded-xl border border-gray-200 dark:border-slate-700">
    <table class="min-w-full text-sm">
      <thead class="bg-green-100 dark:bg-slate-700">
        <tr>
          <th class="p-3 text-left font-semibold text-gray-700 dark:text-gray-200">Exercise</th>
          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Set</th>
          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Weight</th>
          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Reps</th>
          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Time</th>
          <th class="p-3 text-center font-semibold text-gray-700 dark:text-gray-200">Distance</th>
        </tr>
      </thead>

      <tbody>
        <template v-for="ex in selectedSession.exercises" :key="ex.name">
          <tr v-for="(s, i) in ex.sets" :key="i" class="border-t border-gray-200 dark:border-slate-700">
            <td class="p-3">{{ i === 0 ? ex.name : "" }}</td>
            <td class="p-3 text-center">{{ i + 1 }}</td>
            <td class="p-3 text-center">{{ s.weight }}</td>
            <td class="p-3 text-center">{{ s.reps }}</td>
            <td class="p-3 text-center">{{ s.time }}</td>
            <td class="p-3 text-center">{{ s.distance }}</td>
          </tr>
        </template>
      </tbody>
    </table>
  </div>
</div>

    <input
      ref="csvInput"
      type="file"
      accept=".csv"
      class="hidden"
      @change="handleCsvUpload"
    />

    <div
      v-if="showCsvModal"
      class="fixed inset-0 bg-black/50 flex items-center justify-center z-50"
    >
      <div class="bg-slate-900 text-white rounded-xl p-6 w-full max-w-6xl">

        <h2 class="text-xl font-semibold mb-4">
          CSV preview (not saved)
        </h2>

        <div class="space-y-6 max-h-[65vh] overflow-y-auto">
          <div
            v-for="w in csvSessions"
            :key="w.id"
            class="border border-slate-600 rounded-lg p-4"
          >
            <div class="font-semibold mb-3">
              {{ w.name }} · {{ formatDate(w.date) }} · {{ formatTime(w.date) }}
            </div>

            <table class="w-full table-fixed text-xs border">
              <colgroup>
                <col class="w-[30%]" />
                <col class="w-[10%]" />
                <col class="w-[15%]" />
                <col class="w-[15%]" />
                <col class="w-[15%]" />
                <col class="w-[15%]" />
              </colgroup>

              <thead>
                <tr>
                  <th class="p-2 text-left">Exercise</th>
                  <th class="p-2 text-center">Set</th>
                  <th class="p-2 text-center">Weight</th>
                  <th class="p-2 text-center">Reps</th>
                  <th class="p-2 text-center">Time</th>
                  <th class="p-2 text-center">Distance</th>
                </tr>
              </thead>

              <tbody>
                <template v-for="ex in w.exercises" :key="ex.name">
                  <tr v-for="(s, i) in ex.sets" :key="i">
                    <td class="p-2 truncate">{{ i === 0 ? ex.name : "" }}</td>
                    <td class="p-2 text-center">{{ i + 1 }}</td>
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

        <div class="flex justify-end mt-6">
          <button
            class="px-4 py-2 bg-gray-500 rounded-lg"
            @click="closeCsvModal"
          >
            Cancel
          </button>
        </div>

      </div>
    </div>

    <div
      v-if="showExportModal"
      class="fixed inset-0 bg-black/50 flex items-center justify-center z-50"
    >
      <div class="bg-slate-900 text-white rounded-xl p-6 w-full max-w-4xl">

        <h2 class="text-xl font-semibold mb-4">
          Export workout history
        </h2>

        <div class="max-h-[60vh] overflow-y-auto border border-slate-600 rounded-lg">
          <table class="w-full text-sm">
            <thead class="bg-slate-800 sticky top-0">
              <tr>
                <th class="p-3 text-center w-[5%]">
                  <input type="checkbox" :checked="allSelected" @change="toggleAll" />
                </th>
                <th class="p-3 text-left">Workout</th>
                <th class="p-3 text-left">Date</th>
                <th class="p-3 text-left">Time</th>
                <th class="p-3 text-center">Exercises</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="w in sessions"
                :key="w.id"
                class="border-t border-slate-700"
              >
                <td class="p-3 text-center">
                  <input
                    type="checkbox"
                    :checked="selectedIds.has(w.id)"
                    @change="toggleOne(w.id)"
                  />
                </td>
                <td class="p-3">{{ w.name }}</td>
                <td class="p-3">{{ formatDate(w.date) }}</td>
                <td class="p-3">{{ formatTime(w.date) }}</td>
                <td class="p-3 text-center">{{ w.exercises.length }}</td>
              </tr>
            </tbody>
          </table>
        </div>

        <div class="flex justify-end gap-3 mt-6">
          <button
            class="px-4 py-2 bg-gray-500 rounded-lg"
            @click="closeExportModal"
          >
            Cancel
          </button>

          <button
            class="px-4 py-2 bg-emerald-600 rounded-lg disabled:opacity-50"
            :disabled="selectedIds.size === 0"
            @click="exportSelectedCsv"
          >
            Download CSV
          </button>
        </div>

      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from "vue"
import { navigateTo } from "#app"
import { useWorkoutStore } from "@/stores/exercises"
import { useTrainingplanStore } from "@/stores/trainingplans"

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

const searchQuery = ref("")
const sessions = ref<WorkoutSession[]>([])
const csvSessions = ref<WorkoutSession[]>([])
const selectedSession = ref<WorkoutSession | null>(null)
const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()


const showCsvModal = ref(false)
const showExportModal = ref(false)

const csvInput = ref<HTMLInputElement | null>(null)

const selectedIds = ref<Set<number>>(new Set())
const username = ref("User")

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

onMounted(async () => {
  const { $api } = useNuxtApp()
  sessions.value = normalizeApi(await $api("/api/workout"))
})

const filteredSessions = computed(() =>
  sessions.value.filter(w =>
    w.name.toLowerCase().includes(searchQuery.value.toLowerCase()) ||
    formatDate(w.date).includes(searchQuery.value) ||
    w.exercises.some(e =>
      e.name.toLowerCase().includes(searchQuery.value.toLowerCase())
    )
  )
)

function openCsvDialog() {
  csvInput.value?.click()
}

function handleCsvUpload(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (!file) return

  const reader = new FileReader()
  reader.onload = () => {
    csvSessions.value = parseCsv(String(reader.result))
    showCsvModal.value = true
  }
  reader.readAsText(file)
}

function closeCsvModal() {
  showCsvModal.value = false
  csvSessions.value = []
}

function openExportModal() {
  selectedIds.value.clear()
  showExportModal.value = true
}

function closeExportModal() {
  showExportModal.value = false
  selectedIds.value.clear()
}

const allSelected = computed(() =>
  sessions.value.length > 0 &&
  sessions.value.every(w => selectedIds.value.has(w.id))
)

function toggleOne(id: number) {
  if (selectedIds.value.has(id)) selectedIds.value.delete(id)
  else selectedIds.value.add(id)
}

function toggleAll() {
  if (allSelected.value) selectedIds.value.clear()
  else sessions.value.forEach(w => selectedIds.value.add(w.id))
}

function exportSelectedCsv() {
  const rows: string[] = []
  rows.push("Workout,Date,Time,Exercise,Set,Weight,Reps,Time,Distance")

  const chosen = sessions.value.filter(w => selectedIds.value.has(w.id))

  for (const w of chosen) {
    const d = formatDate(w.date)
    const t = formatTime(w.date)

    for (const ex of w.exercises) {
      ex.sets.forEach((s, i) => {
        rows.push([
          csvEscape(w.name),
          d,
          t,
          csvEscape(ex.name),
          String(i + 1),
          csvEscape(s.weight),
          csvEscape(s.reps),
          csvEscape(s.time),
          csvEscape(s.distance)
        ].join(","))
      })
    }
  }

  const blob = new Blob([rows.join("\n")], { type: "text/csv;charset=utf-8;" })
  const url = URL.createObjectURL(blob)

  const a = document.createElement("a")
  a.href = url
  a.download = `workout-history-${username.value}.csv`
  a.click()

  URL.revokeObjectURL(url)
  closeExportModal()
}

function csvEscape(v: string) {
  const s = String(v ?? "")
  return `"${s.replace(/"/g, '""')}"`
}

function normalizeCsv(v: string): string {
  const cleaned = String(v ?? "").replace(/"/g, "").trim()
  return cleaned === "" ? "-" : cleaned
}

function normalizeApi(data: any[]): WorkoutSession[] {
  return data.map(w => ({
    id: w.id,
    name: w.name ?? "Workout",
    date: w.date,
    exercises: w.exercises.map((ex: any) => {
      const weights = String(ex.weight ?? "").split(",")
      const reps = String(ex.reps ?? "").split(",")
      const times = String(ex.time ?? "").split(",")
      const distances = String(ex.distance ?? "").split(",")

      const sets = weights.map((_: string, i: number) => ({
        weight: normalizeCsv(weights[i] ?? ""),
        reps: normalizeCsv(reps[i] ?? ""),
        time: normalizeCsv(times[i] ?? ""),
        distance: normalizeCsv(distances[i] ?? "")
      }))

      return { name: ex.name, sets }
    })
  }))
}

function parseCsv(text: string): WorkoutSession[] {
  const lines = text.split("\n").map(l => l.trim()).filter(Boolean)
  lines.shift()

  const map = new Map<string, WorkoutSession>()
  let id = 1

  for (const row of lines) {
    const [
      name = "Workout",
      date = "",
      time = "00:00",
      ex = "",
      _skip = "",
      w = "",
      r = "",
      t = "",
      d = ""
    ] = smartSplit(row)

    const iso = toIso(date, time)
    if (!iso || !ex) continue

    const key = `${name}-${iso}`

    if (!map.has(key)) {
      map.set(key, { id: id++, name, date: iso, exercises: [] })
    }

    const ws = map.get(key)!
    let exercise = ws.exercises.find(x => x.name === ex)

    if (!exercise) {
      exercise = { name: ex, sets: [] }
      ws.exercises.push(exercise)
    }

    exercise.sets.push({
      weight: normalizeCsv(w),
      reps: normalizeCsv(r),
      time: normalizeCsv(t),
      distance: normalizeCsv(d)
    })
  }

  return Array.from(map.values())
}

function toIso(d: string, t: string): string | null {
  const [day, mon, yr] = d.split(".").map(Number)
  if (!day || !mon || !yr) return null

  const [h = 0, m = 0] = t.split(":").map(Number)
  return new Date(yr, mon - 1, day, h, m).toISOString()
}

function smartSplit(row: string): string[] {
  const out: string[] = []
  let cur = "", q = false

  for (let i = 0; i < row.length; i++) {
    const c = row[i]
    if (c === '"' && row[i + 1] === '"') {
      cur += '"'
      i++
    } else if (c === '"') {
      q = !q
    } else if (c === "," && !q) {
      out.push(cur)
      cur = ""
    } else {
      cur += c
    }
  }

  out.push(cur)
  return out
}

async function saveAsPlan(w: WorkoutSession) {
  const name = prompt(`Plan name (from ${formatDate(w.date)}):`)
  if (!name) return

  const exercises = w.exercises
    .map(ex => workoutStore.exercises.find(e => e.name === ex.name))
    .filter(Boolean)

  if (exercises.length === 0) {
    alert("No matching exercises found")
    return
  }

  await trainingplanStore.addTrainingplan({
    name: name.trim(),
    description: `Created from workout ${formatDate(w.date)}`,
    exerciseIds: exercises.map(e => e!.id)
  })

  alert("Training plan created")
}

function editWorkout(id: number) {
  navigateTo(`/edit/workoutHistory/${id}`)
}

async function deleteWorkout(id: number) {
  if (!confirm("Delete this workout?")) return

  const { $api } = useNuxtApp()
  await $api(`/api/workout/${id}`, { method: "DELETE" })

  sessions.value = sessions.value.filter(w => w.id !== id)
}

const formatDate = (d: string) =>
  new Date(d).toLocaleDateString("et-EE")

const formatTime = (d: string) =>
  new Date(d).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
  
</script>
