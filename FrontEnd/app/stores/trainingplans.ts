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

export const useTrainingplanStore = defineStore("workoutPlan", () => {
  const exercisesStore = useWorkoutStore()
  const trainingplans = ref<Trainingplan[]>([])

  const fetchTrainingplans = async () => {
    const { $api } = useNuxtApp()

    const response = await $api<{
      id: number
      name: string
      description?: string
      exerciseIds: number[]
      createdAt: string
      isFavorite: boolean
    }[]>("/api/workoutplans")

    trainingplans.value = response.map(plan => {
      const mapped = plan.exerciseIds
        .map((id: number) =>
          exercisesStore.exercises.find((e: Exercise) => e.id === id)
        )
        .filter((e): e is Exercise => !!e)

      return {
        id: plan.id,
        name: plan.name,
        description: plan.description,
        createdAt: plan.createdAt,
        isFavorite: plan.isFavorite,
        exercises: mapped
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
      body: {
        name: trainingplan.name,
        description: trainingplan.description || "",
        exerciseIds: trainingplan.exerciseIds
      }
    })

    const mapped = trainingplan.exerciseIds
      .map(id => exercisesStore.exercises.find((e: Exercise) => e.id === id))
      .filter((e): e is Exercise => !!e)

    trainingplans.value.push({
      id: response.id,
      name: trainingplan.name,
      description: trainingplan.description || "",
      createdAt: new Date().toISOString(),
      isFavorite: false,
      exercises: mapped
    })
  }

  const removeTrainingplan = async (id: number) => {
    const { $api } = useNuxtApp()
    await $api(`/api/workoutplans/${id}`, { method: "DELETE" })
    trainingplans.value = trainingplans.value.filter(p => p.id !== id)
  }

  const updateTrainingplan = async (updated: Trainingplan) => {
    const { $api } = useNuxtApp()

    await $api(`/api/workoutplans/${updated.id}`, {
      method: "PUT",
      body: {
        name: updated.name,
        description: updated.description || "",
        exerciseIds: updated.exercises.map(e => e.id)
      }
    })

    const index = trainingplans.value.findIndex(p => p.id === updated.id)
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

    const index = trainingplans.value.findIndex((p: Trainingplan) => p.id === id)
    if (index !== -1 && trainingplans.value[index]) {
      trainingplans.value[index].isFavorite = response.isFavorite
    }
  }

  const getTrainingplanById = (id: number): Trainingplan | undefined => {
    return trainingplans.value.find(p => p.id === id)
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
