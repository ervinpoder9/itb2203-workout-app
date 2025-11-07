import { ref, watch } from 'vue'
import { defineStore } from 'pinia'
import type { Exercise } from './exercises'

interface WorkoutSet {
  weight: string
  reps: string
}

interface WorkoutExercise {
  exercise: Exercise
  sets: WorkoutSet[]
}

export const useActiveWorkoutStore = defineStore('activeWorkout', () => {
  const workoutExercises = ref<WorkoutExercise[]>([])

  // Lae salvestatud andmed localStoragest
  const saved = localStorage.getItem('activeWorkout')
  if (saved) {
    try {
      workoutExercises.value = JSON.parse(saved)
    } catch {
      localStorage.removeItem('activeWorkout')
    }
  }

  // Salvesta muudatused localStorage-sse
  watch(workoutExercises, (newVal) => {
    localStorage.setItem('activeWorkout', JSON.stringify(newVal))
  }, { deep: true })

  function addExercise(exercise: Exercise) {
    workoutExercises.value.push({
      exercise,
      sets: [{ weight: '', reps: '' }]
    })
  }

  function removeExercise(index: number) {
    workoutExercises.value.splice(index, 1)
  }

    function addSet(exIndex: number) {
    const exercise = workoutExercises.value[exIndex]
    if (!exercise) return
    exercise.sets.push({ weight: '', reps: '' })
    }

    function removeSet(exIndex: number, setIndex: number) {
    const exercise = workoutExercises.value[exIndex]
    if (!exercise) return
    exercise.sets.splice(setIndex, 1)
    }

  function discardWorkout() {
    workoutExercises.value = []
    localStorage.removeItem('activeWorkout')
  }

  return {
    workoutExercises,
    addExercise,
    removeExercise,
    addSet,
    removeSet,
    discardWorkout
  }
})