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
    try {
      const response = await $fetch<any[]>('http://localhost:5055/api/workoutplans')
      
      trainingplans.value = response.map(plan => ({
        id: plan.id,
        name: plan.name,
        description: plan.description,
        createdAt: plan.createdAt,
        isFavorite: plan.isFavorite || false,
        exercises: plan.exerciseIds
          .map((id: number) => exercisesStore.exercises.find(ex => ex.id === id))
          .filter((ex): ex is Exercise => ex !== undefined)
      }))
    } catch (error) {
      console.error('Failed to fetch training plans:', error)
      trainingplans.value = []
    }
  }

  const addTrainingplan = async (trainingplan: Omit<Trainingplan, "id">) => {
    try {
      const response = await $fetch<{id: number}>('http://localhost:5055/api/workoutplans', {
        method: 'POST',
        body: {
          name: trainingplan.name,
          description: trainingplan.description || '',
          exerciseIds: trainingplan.exercises.map(e => e.id)
        }
      })

      trainingplans.value.push({
        ...trainingplan,
        id: response.id,
        createdAt: new Date().toISOString(),
        isFavorite: false
      })
    } catch (error) {
      console.error('Failed to add training plan:', error)
      throw error
    }
  }

  const removeTrainingplan = async (id: number) => {
    try {
      await $fetch(`http://localhost:5055/api/workoutplans/${id}`, {
        method: 'DELETE'
      })
      trainingplans.value = trainingplans.value.filter((plan) => plan.id !== id)
    } catch (error) {
      console.error('Failed to delete training plan:', error)
      throw error
    }
  }

  const updateTrainingplan = async (updated: Trainingplan) => {
    try {
      await $fetch(`http://localhost:5055/api/workoutplans/${updated.id}`, {
        method: 'PUT',
        body: {
          name: updated.name,
          description: updated.description || '',
          exerciseIds: updated.exercises.map(e => e.id)
        }
      })

      const index = trainingplans.value.findIndex((plan) => plan.id === updated.id)
      if (index !== -1) {
        trainingplans.value[index] = { ...updated }
      }
    } catch (error) {
      console.error('Failed to update training plan:', error)
      throw error
    }
  }

  const toggleFavorite = async (id: number) => {
    try {
      const response = await $fetch<{ isFavorite: boolean }>(`http://localhost:5055/api/workoutplans/${id}/favorite`, {
        method: 'PATCH'
      })

      const index = trainingplans.value.findIndex((plan) => plan.id === id)
      if (index !== -1) {
        trainingplans.value[index].isFavorite = response.isFavorite
      }
    } catch (error) {
      console.error('Failed to toggle favorite:', error)
      throw error
    }
  }

  const getTrainingplanById = (id: number): Trainingplan | undefined => {
    return trainingplans.value.find((plan) => plan.id === id)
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