<template>
  <div class="max-w-6xl mx-auto px-4 py-8">
    <h1 class="text-2xl font-semibold mb-4">Treeningute ajalugu</h1>

    <!-- Peamine tabel kõigi treeningute kohta -->
    <div class="overflow-x-auto rounded-xl border">
      <table class="min-w-full text-sm">
        <thead class="bg-gray-50">
          <tr>
            <th class="p-3 text-left">Kuupäev</th>
            <th class="p-3 text-left">Kellaaeg</th>
            <th class="p-3 text-left">Harjutuste arv</th>
            <th class="p-3 text-left">Kestus</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="session in sessions"
            :key="session.id"
            class="cursor-pointer hover:bg-gray-50 border-t"
            @click="selectSession(session)"
          >
            <td class="p-3">{{ formatDate(session.date) }}</td>
            <td class="p-3">{{ formatTime(session.date) }}</td>
            <td class="p-3">{{ session.exercises.length }}</td>
            <td class="p-3">{{ session.duration }} min</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Klikitud treeningu detailne harjutuste ajalugu -->
    <div v-if="selectedSession" class="mt-8">
      <h2 class="text-xl font-medium mb-4">{{ formatDate(selectedSession.date) }} – Harjutused</h2>

      <div class="overflow-x-auto rounded-xl border">
        <table class="min-w-full text-sm">
          <thead class="bg-gray-50">
            <tr>
              <th class="p-3 text-left">Harjutus</th>
              <th class="p-3 text-left">Seeria</th>
              <th class="p-3 text-left">Kordused</th>
              <th class="p-3 text-left">Raskus (kg)</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="exercise in selectedSession.exercises" :key="exercise.id" class="border-t">
              <td class="p-3 font-medium">{{ exercise.name }}</td>
              <td class="p-3" colspan="3">
                <table class="w-full text-xs">
                  <tr v-for="(set, index) in exercise.sets" :key="index" class="border-b last:border-none">
                    <td class="p-2">{{ index + 1 }}</td>
                    <td class="p-2">{{ set.reps }}</td>
                    <td class="p-2">{{ set.weight }}</td>
                  </tr>
                </table>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <button @click="selectedSession = null" class="mt-4 px-4 py-2 border rounded-md">
        ← Tagasi
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'

interface SetEntry {
  reps: number
  weight: number
}
interface ExerciseEntry {
  id: string
  name: string
  sets: SetEntry[]
}
interface WorkoutSession {
  id: string
  date: string
  duration: number
  exercises: ExerciseEntry[]
}

// Näidisandmed (asenda hiljem päris andmetega või Pinia store'ist)
const sessions = ref<WorkoutSession[]>([
  {
    id: '1',
    date: '2025-10-13T10:00:00',
    duration: 45,
    exercises: [
      {
        id: 'a',
        name: 'Kükid',
        sets: [
          { reps: 10, weight: 60 },
          { reps: 8, weight: 70 }
        ]
      },
      {
        id: 'b',
        name: 'Lamades surumine',
        sets: [
          { reps: 12, weight: 40 },
          { reps: 10, weight: 45 }
        ]
      }
    ]
  },
  {
    id: '2',
    date: '2025-10-11T09:00:00',
    duration: 60,
    exercises: [
      {
        id: 'c',
        name: 'Jõutõmme',
        sets: [
          { reps: 5, weight: 100 },
          { reps: 5, weight: 110 }
        ]
      }
    ]
  }
])

const selectedSession = ref<WorkoutSession | null>(null)

function selectSession(session: WorkoutSession) {
  selectedSession.value = session
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('et-EE')
}
function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}
</script>

<style scoped>
.table-row:hover {
  background-color: #f9fafb;
}
</style>
