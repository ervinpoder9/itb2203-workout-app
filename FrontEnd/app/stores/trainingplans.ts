import { ref } from "vue"
import { defineStore, storeToRefs } from "pinia"
import { useWorkoutStore, type Exercise } from "@/stores/exercises"

export interface Trainingplan {
  id: number
  name: string
  exercises: Exercise[]
}

export const useTrainingplanStore = defineStore("workoutPlan", () => {
  const exercisesStore = useWorkoutStore()
  const { exercises } = storeToRefs(exercisesStore)

  const nextId = ref(2)

  const trainingplans = ref<Trainingplan[]>([
    {
      id: 1,
      name: "Trainingplan 1",
      exercises: [exercises.value[0], exercises.value[1]].filter(
        (ex): ex is Exercise => ex !== undefined
      ),
    },
    {
      id: 2,
      name: "Trainingplan 2",
      exercises: [exercises.value[0], exercises.value[1]].filter(
        (ex): ex is Exercise => ex !== undefined
      ),
    },
    {
      id: 3,
      name: "Trainingplan 3",
      exercises: [exercises.value[0], exercises.value[1]].filter(
        (ex): ex is Exercise => ex !== undefined
      ),
    },
    {
      id: 4,
      name: "Trainingplan 4",
      exercises: [exercises.value[0], exercises.value[1]].filter(
        (ex): ex is Exercise => ex !== undefined
      ),
    },
    {
      id: 5,
      name: "Trainingplan 5",
      exercises: [exercises.value[0]].filter(
        (ex): ex is Exercise => ex !== undefined
      ),
    },
    {
      id: 6,
      name: "Trainingplan 6",
      exercises: [exercises.value[0]].filter(
        (ex): ex is Exercise => ex !== undefined
      ),
    },
  ])

  const addTrainingplan = (trainingplan: Omit<Trainingplan, "id">) => {
    trainingplans.value.push({
      ...trainingplan,
      id: nextId.value++,
      exercises: trainingplan.exercises
    })
  }

  const removeTrainingplan = (id: number) => {
    trainingplans.value = trainingplans.value.filter((trainingplan) => trainingplan.id !== id)
  }

  const updateTrainingplan = (updated: Trainingplan) => {
    const index = trainingplans.value.findIndex((plan) => plan.id === updated.id)
    if (index !== -1) {
      trainingplans.value[index] = { ...updated }
    }
  }

  const getTrainingplanById = (id: number): Trainingplan | undefined => {
    return trainingplans.value.find((ex) => ex.id === id)
  }

  return {
    trainingplans,
    addTrainingplan,
    removeTrainingplan,
    updateTrainingplan,
    getTrainingplanById
  }
})