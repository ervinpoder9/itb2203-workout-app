import { ref } from "vue"
import { defineStore } from "pinia"

export interface Exercise {
  id: number
  name: string
  description: string
  raskus: string
  kordused: string
  aeg: string
  kommentaarid: string
  seeria: string
}

export const useWorkoutStore = defineStore("workout", () => {
  const nextId = ref(5)

  const exercises = ref<Exercise[]>([
    {
      id: 1,
      name: "Harjutus 1",
      description: "Kirjeldus 1",
      raskus: "5kg",
      kordused: "10",
      seeria: "3",
      aeg: "60s",
      kommentaarid: "Hea",
    },
    {
      id: 2,
      name: "Harjutus 2",
      description: "Kirjeldus 2",
      raskus: "10kg",
      kordused: "8",
      seeria: "1",
      aeg: "45s",
      kommentaarid: "Raske",

    },
    {
      id: 3,
      name: "Harjutus 3",
      description: "Kirjeldus 3",
      raskus: "",
      kordused: "",
      seeria: "",
      aeg: "",
      kommentaarid: "Pole viga",
    },
    {
      id: 4,
      name: "Harjutus 4",
      description: "Kirjeldus 4",
      raskus: "8kg",
      kordused: "15",
      seeria: "5",
      aeg: "2min",
      kommentaarid: "Filmi järgmine kord",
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

  return {exercises, addExercise, removeExercise, getExerciseById, updateExercise,
  }
})
