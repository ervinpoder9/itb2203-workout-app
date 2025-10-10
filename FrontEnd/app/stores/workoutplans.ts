import { ref } from "vue"
import { defineStore, storeToRefs } from "pinia"
import { useWorkoutStore } from "@/stores/exercises"

export interface WorkoutPlan {
  id: number
  name: string
  exercises: Exercise[]
}

export const useWorkoutPlanStore = defineStore("workoutPlan", () => {
  const exercisesStore = useWorkoutStore()
  const { exercises } = storeToRefs(exercisesStore)

  const nextId = ref(2)

  const workoutplans = ref<WorkoutPlan[]>([
    {
      id: 1,
      name: "Trainingplan 1",
      exercises: [exercises.value[0], exercises.value[1]].filter(
        (ex): ex is Exercise => ex !== undefined
),

    },
  ])

  const addWorkoutPlan = (name: string, selectedExercises: Exercise[]) => {
    workoutplans.value.push({
      id: nextId.value++,
      name,
      exercises: selectedExercises,
    })
  }

  return {
    workoutplans,
    addWorkoutPlan,
  }
})
