import { ref } from "vue"
import { defineStore } from "pinia"
import { useWorkoutStore, type Exercise } from "@/stores/exercises"

export interface Trainingplan {
  id: number
  name: string
  description?: string
  exercises: Exercise[]
  createdAt?: string
  isFavorite?: boolean
}

export interface TrainingplanDto {
  id: number
  name: string
  description: string
  exerciseIds: number[]
  createdAt: string
  isFavorite: boolean
}

export const useTrainingplanStore = defineStore("workoutPlan", () => {
  const exercisesStore = useWorkoutStore()
  const trainingplans = ref<Trainingplan[]>([])

  const fetchTrainingplans = async () => {
    const { $api } = useNuxtApp()

    if (exercisesStore.exercises.length === 0)
      await exercisesStore.fetchExercises()

    const response = await $api<TrainingplanDto[]>("/api/workoutplans")

    trainingplans.value = response.map(plan => {
      const mappedExercises = plan.exerciseIds
        .map(id => exercisesStore.exercises.find(ex => ex.id === id))
        .filter((ex): ex is Exercise => !!ex)

      return {
        id: plan.id,
        name: plan.name,
        description: plan.description,
        createdAt: plan.createdAt,
        isFavorite: plan.isFavorite,
        exercises: mappedExercises
      }
    })
  }

  const addTrainingplan = async (trainingplan: {
    name: string
    description?: string
    exerciseIds: number[]
  }) => {
    const { $api } = useNuxtApp()

    const response = await $api<{ id: number }>("/api/workoutplans", {
      method: "POST",
      body: trainingplan
    })

    const mappedExercises = trainingplan.exerciseIds
      .map(id => exercisesStore.exercises.find(ex => ex.id === id))
      .filter((ex): ex is Exercise => !!ex)

    trainingplans.value.push({
      id: response.id,
      name: trainingplan.name,
      description: trainingplan.description,
      createdAt: new Date().toISOString(),
      isFavorite: false,
      exercises: mappedExercises
    })
  }

  const removeTrainingplan = async (id: number) => {
    const { $api } = useNuxtApp()
    await $api(`/api/workoutplans/${id}`, { method: "DELETE" })
    trainingplans.value = trainingplans.value.filter(plan => plan.id !== id)
  }

  const updateTrainingplan = async (updated: Trainingplan) => {
    const { $api } = useNuxtApp()

    await $api(`/api/workoutplans/${updated.id}`, {
      method: "PUT",
      body: {
        name: updated.name,
        description: updated.description,
        exerciseIds: updated.exercises.map(e => e.id)
      }
    })

    const index = trainingplans.value.findIndex(plan => plan.id === updated.id)
    if (index !== -1) {
      trainingplans.value[index] = { ...updated }
    }
  }

  const toggleFavorite = async (id: number) => {
    const { $api } = useNuxtApp()

    const response = await $api<{ isFavorite: boolean }>(
      `/api/workoutplans/${id}/favorite`,
      { method: "PATCH" }
    )

    const plan = trainingplans.value.find(p => p.id === id)
    if (plan) {
      plan.isFavorite = response.isFavorite
    }
  }

  const getTrainingplanById = (id: number) => {
    return trainingplans.value.find(plan => plan.id === id)
  }

  return {
    trainingplans,
    fetchTrainingplans,
    addTrainingplan,
    removeTrainingplan,
    updateTrainingplan,
    toggleFavorite,
    getTrainingplanById
  }
})
