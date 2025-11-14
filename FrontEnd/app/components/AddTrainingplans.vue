<template>
  <div class="flex justify-center items-center min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100">
    <div class="bg-white dark:bg-slate-800 shadow-lg rounded-2xl p-8 w-full max-w-4xl border border-green-200 dark:border-green-900">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Create Training Plan</h2>

      <div class="space-y-6">
        <div>
          <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Name of training plan</label>
          <input v-model="planName" type="text" placeholder="Enter plan name" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" />
        </div>

        <WorkoutBuilder mode="create" />

        <div class="flex justify-between mt-6">
          <button class="px-6 py-3 bg-green-600 hover:bg-green-700 text-white rounded-lg font-semibold shadow-md transition" @click="saveTrainingPlan">Create</button>
          <button class="px-6 py-3 bg-gray-200 dark:bg-slate-700 dark:text-gray-100 hover:bg-gray-300 dark:hover:bg-slate-600 rounded-lg font-semibold shadow-md transition" @click="cancelTrainingPlan">Cancel</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import WorkoutBuilder from '@/components/WorkoutBuilder.vue'
import { useTrainingplanStore } from '@/stores/trainingplans'
import { useActiveWorkoutStore } from '@/stores/activeWorkout'

const { addTrainingplan } = useTrainingplanStore()
const activeWorkout = useActiveWorkoutStore()
const planName = ref('')
const router = useRouter()

type WorkoutSet = {
  weight?: number
  reps?: number
  time?: number
}

type WorkoutExercise = {
  exercise: {
    id: number
    name: string
  }
  sets: WorkoutSet[]
}

interface TrainingPlanExercise {
  id: number
  name: string
  reps: string
  weight: string
  time: string
}

interface NewTrainingPlan {
  name: string
  exercises: TrainingPlanExercise[]
}

async function saveTrainingPlan() {
  if (!planName.value) {
    alert('Please enter a name for the training plan.')
    return
  }

  if (activeWorkout.workoutExercises.length === 0) {
    alert('Please add at least one exercise.')
    return
  }

const trainingPlanData: NewTrainingPlan = {
  name: planName.value,
  exercises: (activeWorkout.workoutExercises as WorkoutExercise[]).map((ex) => ({
    id: ex.exercise.id,
    name: ex.exercise.name,
    reps: ex.sets.map((s) => s.reps ?? '').join(','),
    weight: ex.sets.map((s) => s.weight ?? '').join(','),
    time: ex.sets.map((s) => s.time ?? '').join(',')
  }))
}

  await addTrainingplan(trainingPlanData as Omit<Trainingplan, 'id'>)
  activeWorkout.discardWorkout()
  router.back()
}

function cancelTrainingPlan() {
  activeWorkout.discardWorkout()
  router.back()
}
</script>