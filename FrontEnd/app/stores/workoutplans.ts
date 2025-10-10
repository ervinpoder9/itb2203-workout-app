import { ref } from "vue"
import { defineStore } from "pinia"
import type { Exercise } from "./exercises"

export interface WorkoutPlan {
  id: number
  name: string
  exercises: Exercise[]
}

export const useWorkoutPlanStore = defineStore("workoutPlan", () => {
  const nextId = ref(1)

  const workoutPlans = ref<WorkoutPlan[]>([])

  const addWorkoutPlan = async (name: string, exercises: Exercise[]) => {
    workoutPlans.value.push({
      id: nextId.value++,
      name,
      exercises,
    })
  }

  return {
    workoutPlans,
    addWorkoutPlan,
  }
})
