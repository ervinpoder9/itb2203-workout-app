import { defineStore } from 'pinia'
import { ref, watch } from 'vue'
import type { Exercise } from '~/stores/exercises'

interface WorkoutSet {
  weight: string | number | null
  reps: string | number | null
  time: string | number | null
  distance: string | number | null
}

interface WorkoutExercise {
  instanceId: number
  exercise: Exercise
  sets: WorkoutSet[]
}

export const useActiveWorkoutStore = defineStore('activeWorkout', () => {
  const workoutExercises = ref<WorkoutExercise[]>([])

  if (typeof window !== 'undefined') {
    const saved = localStorage.getItem('activeWorkout')
    if (saved) {
      try {
        workoutExercises.value = JSON.parse(saved)
      } catch {
        workoutExercises.value = []
      }
    }
  }

  watch(
    workoutExercises,
    (val) => {
      if (typeof window !== 'undefined') {
        localStorage.setItem('activeWorkout', JSON.stringify(val))
      }
    },
    { deep: true }
  )

  function addExercise(exercise: Partial<Exercise>) {
    if (!exercise.id || !exercise.name) return

    workoutExercises.value.push({
      exercise: {
        id: exercise.id,
        name: exercise.name,
        category: exercise.category ?? '',
        intensity: exercise.intensity ?? '',
      } as Exercise,
      sets: [{ weight: '', reps: '', time: '', distance: '' }],
      instanceId: Date.now() + Math.random(),
    })
  }

  function removeExercise(index: number) {
    workoutExercises.value.splice(index, 1)
  }

  function addSet(index: number) {
    const exercise = workoutExercises.value[index]
    if (!exercise) return
    exercise.sets.push({ weight: '', reps: '', time: '', distance: '' })
  }

  function removeSet(exIndex: number, setIndex: number) {
    const exercise = workoutExercises.value[exIndex]
    if (!exercise) return
    exercise.sets.splice(setIndex, 1)
  }

  function discardWorkout() {
    workoutExercises.value = []
    if (typeof window !== 'undefined') {
      localStorage.removeItem('activeWorkout')
    }
  }

  return {
    workoutExercises,
    addExercise,
    removeExercise,
    addSet,
    removeSet,
    discardWorkout,
  }
})
