import { ref } from "vue"
import { defineStore } from "pinia"

export interface Exercise {
  id: number
  name: string
  description: string
  weight: string
  reps: string
  sets: string
  time: string
  comments: string
  category: ExerciseCategory | null
  intensity?: string | null
}

export enum ExerciseCategory {
  LEGS = "Jalg",
  BACK = "Selg",
  SHOULDERS = "Õlad",
  ARMS = "Käed",
  CHEST = "Rind",
  CORE = "Kõhulihased",
}
export enum ExerciseIntensity {
  LOW = "Madal",
  AVERAGE = "Keskmine",
  HIGH = "Kõrge",
}

export const useWorkoutStore = defineStore("workout", () => {
  const nextId = ref(5)

const exercises = ref<Exercise[]>([])

  const addExercise = (exercise: Omit<Exercise, "id"> & { id?: number }) => {
  exercises.value.push({
    ...exercise,
    id: exercise.id ?? nextId.value++,
  })
}

  const removeExercise = (id: number) => {
    exercises.value = exercises.value.filter((ex) => ex.id !== id)
  }

  const getExerciseById = (id: number): Exercise | undefined => {
    return exercises.value.find((ex) => ex.id === id)
  }

  const updateExercise = (updated: Exercise) => {
    const index = exercises.value.findIndex((ex) => ex.id === updated.id)
    if (index !== -1) {
      exercises.value[index] = { ...updated }
    }
  }

  const getAllExercises = async () => {
    return exercises.value  = [...exercises.value]
  }

  return {
    exercises,
    addExercise,
    removeExercise,
    getExerciseById,
    updateExercise,
    getAllExercises
  }
})