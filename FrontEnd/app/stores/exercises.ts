import { ref } from "vue"
import { defineStore } from "pinia"

export interface Exercise {
  id: number
  name: string
  description: string
}

export const useWorkoutStore = defineStore("workout", () => {
  const nextId = ref(5)
  const exercises = ref<Exercise[]>([
    { id: 1, name: "Harjutus 1", description: "Kirjeldus 1" },
    { id: 2, name: "Harjutus 2", description: "Kirjeldus 2" },
    { id: 3, name: "Harjutus 3", description: "Kirjeldus 3" },
    { id: 4, name: "Harjutus 4", description: "Kirjeldus 4" },
  ])

  const addExercise = (exercise: Omit<Exercise, "id">) => {
    exercises.value.push({ ...exercise, id: nextId.value++ })
  }

  const removeExercise = (id: number) => {
    exercises.value = exercises.value.filter((ex) => ex.id !== id)
  }
  return { exercises, addExercise, removeExercise }
})
