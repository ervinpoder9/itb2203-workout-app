<template>
  <div class="max-w-6xl mx-auto px-4 py-6 min-h-screen">

    <!-- SEARCH + ACTIONS -->
    <div class="flex justify-between items-center mb-4 gap-4">
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Search by date or exercise..."
        class="w-full max-w-sm border rounded-lg px-3 py-2 text-sm
               border-gray-300 dark:border-slate-700 dark:bg-slate-800"
      />

      <button
        class="px-4 py-2 bg-blue-600 text-white rounded-lg text-sm font-semibold"
        @click="openCsvDialog"
      >
        View CSV
      </button>
    </div>

    <!-- MAIN TABLE -->
    <div class="overflow-x-auto rounded-xl border bg-white dark:bg-slate-800">
      <table class="min-w-full table-fixed text-sm">
        <thead class="bg-green-100 dark:bg-slate-700">
          <tr>
            <th class="p-3 text-left w-[30%]">Workout</th>
            <th class="p-3 text-left w-[20%]">Date</th>
            <th class="p-3 text-left w-[20%]">Time</th>
            <th class="p-3 text-left w-[30%]">Exercises</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="w in filteredSessions"
            :key="w.id"
            class="border-t cursor-pointer hover:bg-gray-100 dark:hover:bg-slate-700"
            @click="selectedSession = w"
          >
            <td class="p-3 font-medium truncate">{{ w.name }}</td>
            <td class="p-3">{{ formatDate(w.date) }}</td>
            <td class="p-3">{{ formatTime(w.date) }}</td>
            <td class="p-3">{{ w.exercises.length }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- DETAILS -->
    <div
      v-if="selectedSession"
      class="mt-6 p-4 rounded-xl shadow bg-white dark:bg-slate-800"
    >
      <h2 class="font-semibold mb-4">
        Workout details – {{ formatDate(selectedSession.date) }} {{ formatTime(selectedSession.date) }}
      </h2>

      <table class="min-w-full text-sm border">
        <thead class="bg-green-50 dark:bg-slate-700">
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
          <template v-for="ex in selectedSession.exercises" :key="ex.name">
            <tr v-for="(s, i) in ex.sets" :key="i">
              <td class="p-2">{{ i === 0 ? ex.name : "" }}</td>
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

    <!-- CSV INPUT -->
    <input
      ref="csvInput"
      type="file"
      accept=".csv"
      class="hidden"
      @change="handleCsvUpload"
    />

    <!-- CSV PREVIEW MODAL -->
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

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from "vue"

/* ================= TYPES ================= */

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

/* ================= STATE ================= */

const searchQuery = ref("")
const sessions = ref<WorkoutSession[]>([])
const csvSessions = ref<WorkoutSession[]>([])
const selectedSession = ref<WorkoutSession | null>(null)
const showCsvModal = ref(false)
const csvInput = ref<HTMLInputElement | null>(null)

/* ================= API ================= */

onMounted(async () => {
  const { $api } = useNuxtApp()
  sessions.value = normalizeApi(await $api("/api/workout"))
})

/* ================= FILTER ================= */

const filteredSessions = computed(() =>
  sessions.value.filter(w =>
    formatDate(w.date).includes(searchQuery.value) ||
    w.exercises.some(e =>
      e.name.toLowerCase().includes(searchQuery.value.toLowerCase())
    )
  )
)

/* ================= CSV ================= */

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

/* ================= NORMALIZERS ================= */

function normalizeCsv(v: string): string {
  const cleaned = v.replace(/"/g, "").trim()
  return cleaned === "" ? "-" : cleaned
}

function normalizeApi(data: any[]): WorkoutSession[] {
  return data.map(w => ({
    id: w.id,
    name: w.name ?? "Workout",
    date: w.date,
    exercises: w.exercises.map((ex: any) => {
      const weights = ex.weight.split(",")
      const reps = ex.reps.split(",")
      const times = (ex.time ?? "").split(",")
      const distances = (ex.distance ?? "").split(",")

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

/* ================= CSV PARSER ================= */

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

/* ================= HELPERS ================= */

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

const formatDate = (d: string) =>
  new Date(d).toLocaleDateString("et-EE")

const formatTime = (d: string) =>
  new Date(d).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
</script>
