import { ref } from "vue"
import { defineStore } from "pinia"

export interface Exercise {
  id: number
  name: string
  description: string
  difficulty: string
  repetitions: string
  time: string
  comments: string
  sets: string
  category: ExerciseCategory | null
}

export enum ExerciseCategory {
  LEGS = "Jalg",
  BACK = "Selg",
  SHOULDERS = "Õlad",
  ARMS = "Käed",
  CHEST = "Rind",
  CORE = "Kõhulihased",
}

export const useWorkoutStore = defineStore("workout", () => {
  const nextId = ref(5)

  const exercises = ref<Exercise[]>([
    {
      id: 1,
      name: "Kükid",
      description: "Jalalihaste harjutus",
      difficulty: "5kg",
      repetitions: "10",
      sets: "3",
      time: "60s",
      comments: "Hea alguseks",
      category: ExerciseCategory.LEGS,
    },
    {
      id: 2,
      name: "Kangiga tõmme",
      description: "Seljalihaste harjutus",
      difficulty: "10kg",
      repetitions: "8",
      sets: "3",
      time: "45s",
      comments: "Raske",
      category: ExerciseCategory.BACK,
    }
  ])

  const addExercise = (exercise: Omit<Exercise, "id">) => {
    exercises.value.push({ ...exercise, id: nextId.value++ })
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