<template>
  <div class="overflow-x-auto rounded-xl border">
    <table class="min-w-full text-sm">
      <thead class="bg-gray-50">
        <tr>
          <th class="p-3 text-left">Date</th>
          <th class="p-3 text-left">Time</th>
          <th class="p-3 text-left">Number of Exercises</th>
          <th class="p-3 text-left">Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="sessions.length === 0">
          <td colspan="4" class="p-3 text-center text-gray-500">
            No workout history yet. Complete a workout to see it here!
          </td>
        </tr>
        <tr
          v-for="session in sessions"
          :key="session.id"
          class="hover:bg-gray-50 border-t"
        >
          <td class="p-3 cursor-pointer" @click="selectSession(session)">{{ formatDate(session.date) }}</td>
          <td class="p-3 cursor-pointer" @click="selectSession(session)">{{ formatTime(session.date) }}</td>
          <td class="p-3 cursor-pointer" @click="selectSession(session)">{{ session.exercises.length }}</td>
          <td class="p-3">
            <div class="flex gap-2">
              <button
                class="px-3 py-1 bg-green-500 text-white rounded hover:bg-green-600 transition text-sm"
                @click="saveAsPlan(session)"
              >
                💾 Save as Plan
              </button>
              <button
                class="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition text-sm"
                @click="deleteWorkout(session.id)"
              >
                Delete
              </button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <div v-if="selectedSession" class="mt-8">
    <h2 class="text-xl font-medium mb-4">{{ formatDate(selectedSession.date) }} – Exercises</h2>

    <div class="overflow-x-auto rounded-xl border">
      <table class="min-w-full text-sm">
        <thead class="bg-gray-50">
          <tr>
            <th class="p-3 text-left">Exercise</th>
            <th class="p-3 text-left">Sets</th>
            <th class="p-3 text-left">Repetitions</th>
            <th class="p-3 text-left">Weight (kg)</th>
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

    <button class="mt-4 px-4 py-2 border rounded-md" @click="selectedSession = null">
      Close
    </button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useWorkoutStore } from '@/stores/exercises'
import { useTrainingplanStore } from '@/stores/trainingplans'

interface SetEntry {
  reps: string
  weight: string
}
interface ExerciseEntry {
  id: number
  name: string
  sets: SetEntry[]
}
interface WorkoutSession {
  id: number
  date: string
  exercises: ExerciseEntry[]
}

const sessions = ref<WorkoutSession[]>([])
const selectedSession = ref<WorkoutSession | null>(null)
const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()

onMounted(async () => {
  await fetchWorkouts()
})

async function fetchWorkouts() {
  try {
    const data = await $fetch<any[]>('http://localhost:5055/api/workout')
    
    sessions.value = data.map(workout => ({
      id: workout.id,
      date: workout.date,
      exercises: workout.exercises.map((ex: any) => {
        const weights = ex.weight.split(',')
        const reps = ex.reps.split(',')
        const numSets = Math.max(weights.length, reps.length)
        
        const sets: SetEntry[] = []
        for (let i = 0; i < numSets; i++) {
          sets.push({
            weight: weights[i] || '',
            reps: reps[i] || ''
          })
        }
        
        return {
          id: ex.id,
          name: ex.name,
          sets
        }
      })
    }))
  } catch (error) {
    console.error('Error fetching workouts:', error)
  }
}

function selectSession(session: WorkoutSession) {
  selectedSession.value = session
}

async function saveAsPlan(session: WorkoutSession) {
  const planName = prompt(`Enter a name for this workout plan (Workout from ${formatDate(session.date)}):`)
  
  if (planName === null) {
    return
  }
  
  if (planName.trim() === '') {
    alert('❌ Please enter a name for the workout plan.')
    return
  }

  try {
    const exercises = session.exercises
      .map(ex => workoutStore.exercises.find(e => e.name === ex.name))
      .filter(ex => ex !== undefined)

    if (exercises.length === 0) {
      alert('❌ No exercises found to create a plan. Make sure the exercises still exist in your exercise library.')
      return
    }

    await trainingplanStore.addTrainingplan({
      name: planName.trim(),
      description: `Created from workout on ${formatDate(session.date)}`,
      exercises: exercises
    })

    alert('✅ Workout plan created successfully!')
  } catch (error) {
    console.error('Failed to save workout as plan:', error)
    alert('❌ Failed to create workout plan. Please try again.')
  }
}

async function deleteWorkout(id: number) {
  if (!confirm('Are you sure you want to delete this workout?')) {
    return
  }

  try {
    await $fetch(`http://localhost:5055/api/workout/${id}`, {
      method: 'DELETE'
    })
    
    sessions.value = sessions.value.filter(s => s.id !== id)
    
    if (selectedSession.value?.id === id) {
      selectedSession.value = null
    }
  } catch (error) {
    console.error('Error deleting workout:', error)
    alert('Failed to delete workout. Please try again.')
  }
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