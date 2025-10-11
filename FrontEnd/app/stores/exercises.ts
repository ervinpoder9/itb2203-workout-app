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
}

export const useWorkoutStore = defineStore("workout", () => {
  const nextId = ref(5)

  const exercises = ref<Exercise[]>([
    {
      id: 1,
      name: "Exercise 1",
      description: "Description 1",
      difficulty: "5kg",
      repetitions: "10",
      sets: "3",
      time: "60s",
      comments: "Good",
    },
    {
      id: 2,
      name: "Exercise 2",
      description: "Description 2",
      difficulty: "10kg",
      repetitions: "8",
      sets: "1",
      time: "45s",
      comments: "Hard",
    },
    {
      id: 3,
      name: "Exercise 3",
      description: "Description 3",
      difficulty: "",
      repetitions: "",
      sets: "",
      time: "",
      comments: "Not bad",
    },
    {
      id: 4,
      name: "Exercise 4",
      description: "Description 4",
      difficulty: "8kg",
      repetitions: "15",
      sets: "5",
      time: "2min",
      comments: "Record next time",
    },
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
