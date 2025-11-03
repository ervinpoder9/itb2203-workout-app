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
  LEGS = "Legs",
  BACK = "Back",
  SHOULDERS = "Shoulders",
  ARMS = "Arms",
  CHEST = "Chest",
  CORE = "Core",
}
export enum ExerciseIntensity {
  LOW = "Low",
  AVERAGE = "Medium",
  HIGH = "High",
}

export const useWorkoutStore = defineStore("workout", () => {
  const exercises = ref<Exercise[]>([])
  const nextId = ref(5)

  const fetchExercises = async () => {
    try {
      const response = await $fetch<Exercise[]>("http://localhost:5055/api/exercises")
      exercises.value = response
    } catch (error) {
      console.error("Failed to fetch exercises:", error)
    }
  }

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
    fetchExercises,
    addExercise,
    removeExercise,
    getExerciseById,
    updateExercise,
    getAllExercises
  }
})