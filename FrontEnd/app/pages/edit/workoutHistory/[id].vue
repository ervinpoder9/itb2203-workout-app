<template>
  <div class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">
      <h1 class="text-3xl font-bold mb-6 text-green-600">Edit Workout</h1>

            <div class="mb-6">
        <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Workout Name</label>
        <input
          v-model="name"
          type="text"
          placeholder="e.g. Morning Workout"
          class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition"
        >
      </div>

      <div class="grid md:grid-cols-2 gap-6 mb-6">
        <div>
          <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Date</label>
          <input
            v-model="date"
            type="text"
            placeholder="YYYY-MM-DD"
            :class="[
              'w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 outline-none transition',
              dateError ? 'border-red-500 focus:ring-red-400' : 'focus:ring-green-500'
            ]"
          >
          <p v-if="dateError" class="text-red-500 text-sm mt-1">{{ dateError }}</p>
        </div>

        <div>
          <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Time</label>
          <input
            v-model="time"
            type="text"
            placeholder="HH:MM"
            :class="[
              'w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 outline-none transition',
              timeError ? 'border-red-500 focus:ring-red-400' : 'focus:ring-green-500'
            ]"
          >
          <p v-if="timeError" class="text-red-500 text-sm mt-1">{{ timeError }}</p>
        </div>
      </div>

      <WorkoutHistoryBuilderEdit
        :exercises="workout.exercises"
        @update:exercises="workout.exercises = $event"
        @save="saveWorkout"
        @discard="navigateTo('/workoutHistory')"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRoute, navigateTo } from '#app'
import WorkoutHistoryBuilderEdit from "@/components/WorkoutHistoryBuilderEdit.vue"

definePageMeta({ middleware: 'auth' })

interface SetEntry { reps: string; weight: string; time: string; distance: string }
interface ExerciseEntry { id: number; name: string; sets: SetEntry[] }
interface WorkoutSession { id: number; date: string; exercises: ExerciseEntry[] }
interface ApiExercise { id: number; name: string; reps: string; weight: string; time?: string; distance: string }
interface ApiWorkout { id: number; name?: string; date: string; exercises?: ApiExercise[] }

const { $api } = useNuxtApp()

const route = useRoute()
const workout = ref<WorkoutSession>({ id: 0, date: '', exercises: [] })
const date = ref<string>(''); 
const time = ref<string>('')
const dateError = ref('');
const timeError = ref('');
const name = ref<string>('');

const workoutStore = useWorkoutStore()

onMounted(async () => {
  await workoutStore.fetchExercises()
  const data = await $api<ApiWorkout>(`/api/workout/${route.params.id}`)
  if (data && Array.isArray(data.exercises)) {
    workout.value = {
      id: data.id,
      date: data.date,
      exercises: data.exercises.map(ex => {
        const weights = ex.weight?.split(',') ?? []
        const reps = ex.reps?.split(',') ?? []
        const times = ex.time?.split(',') ?? []
        const distances = ex.distance?.split(',') ?? []
        const sets: SetEntry[] = []
        for (let i = 0; i < Math.max(weights.length, reps.length, times.length); i++) {
          sets.push({ weight: weights[i] || '', reps: reps[i] || '', time: times[i] || '', distance: distances[i] || '' })
        }
        return { id: ex.id, name: ex.name, sets }
      })
    }
  }
  name.value = data.name || 'Workout'

  const localDate = new Date(data.date)
  date.value = localDate.toISOString().slice(0, 10)
  time.value = localDate.toTimeString().slice(0, 5)
})

function formatLocalISO(dateStr: string, timeStr: string): string {
  return new Date(`${dateStr}T${timeStr}:00`).toISOString();
}

async function saveWorkout() {
  if (workout.value.exercises.length === 0) { alert('Please add at least one exercise.'); return }

  const updatedDateTime = formatLocalISO(date.value, time.value)

  try {
    await $api(`/api/workout/${workout.value.id}`, {
      method: 'PATCH',
      body: {
        name: name.value,
        date: updatedDateTime,
        exercises: workout.value.exercises.map(ex => ({
          id: ex.id,
          name: ex.name,
          reps: ex.sets.map(s => s.reps).join(','),
          weight: ex.sets.map(s => s.weight).join(','),
          time: ex.sets.map(s => s.time).join(','),
          distance: ex.sets.map(s => s.distance).join(',')
        }))
      }
    })
    navigateTo('/workoutHistory')
  } catch (error) {
    console.error('Save failed:', error)
    alert('Failed to save workout.')
  }
}

watch(date, (value) => {
  dateError.value = isValidDate(value)
    ? ''
    : 'Invalid date. Use YYYY-MM-DD';
});

watch(time, (value) => {
  timeError.value = isValidTime(value)
    ? ''
    : 'Invalid time. Use HH:MM (00–23, 00–59).';
});

function isValidDate(value: string): boolean {
  const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
  if (!dateRegex.test(value)) return false;

  const [year, month, day] = value.split("-").map(Number);
  const dateObj = new Date(value);

  return (
    dateObj.getFullYear() === year &&
    dateObj.getMonth() + 1 === month &&
    dateObj.getDate() === day
  );
}

function isValidTime(value: string): boolean {
  const timeRegex = /^([01]\d|2[0-3]):([0-5]\d)$/;
  if (!timeRegex.test(value)) return false;

  const [hoursStr = "", minutesStr = ""] = value.split(":");
  const hours = Number(hoursStr);
  const minutes = Number(minutesStr);

  return hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59;
}

</script>