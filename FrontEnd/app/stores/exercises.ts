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
  intensity?: string | null
}

export enum ExerciseCategory {
  LEGS = "Jalg",
  BACK = "Selg",
  SHOULDERS = "Õlad",
  ARMS = "Käed",
  CHEST = "Rind",
  CORE = "Kõhulihased",
}
export enum ExerciseIntensity {
  LOW = "Madal",
  AVERAGE = "Keskmine",
  HIGH = "Kõrge",
}

export const useWorkoutStore = defineStore("workout", () => {
  const nextId = ref(5)

const exercises = ref<Exercise[]>([
  {
    id: 1,
    name: "Kükid",
    description: "Tavalised jalakükid, treenivad reie- ja tuharalihaseid",
    difficulty: "Algaja",
    repetitions: "12",
    sets: "3",
    time: "60s",
    comments: "Hea alguseks",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.LOW,
  },
  {
    id: 2,
    name: "Hüpped kükist",
    description: "Plokihüpped kükist, arendab jõudu ja plahvatuslikkust",
    difficulty: "Keskmine",
    repetitions: "10",
    sets: "3",
    time: "45s",
    comments: "Raske, tee korralikult",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.AVERAGE,
  },
  {
    id: 3,
    name: "Sammukükid",
    description: "Kükid ühe jalaga ees, teise jalaga samm ees",
    difficulty: "Keskmine",
    repetitions: "10",
    sets: "3",
    time: "50s",
    comments: "Tasakaal oluline",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.AVERAGE,
  },
  {
    id: 4,
    name: "Sumo kükid",
    description: "Lai samm, jalad väljapoole, treenib tuharaid ja sisereisi",
    difficulty: "Keskmine",
    repetitions: "12",
    sets: "3",
    time: "60s",
    comments: "Hoidke selg sirge",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.AVERAGE,
  },
  {
    id: 5,
    name: "Tuharatõsted",
    description: "Silda tehes tuharalihaste aktiveerimine",
    difficulty: "Algaja",
    repetitions: "15",
    sets: "3",
    time: "60s",
    comments: "Hoidke puusad ühtlaselt",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.LOW,
  },
  {
    id: 6,
    name: "Jala tõsted küljele",
    description: "Treening külgmistele tuharalihastele",
    difficulty: "Algaja",
    repetitions: "12",
    sets: "3",
    time: "40s",
    comments: "Hoidke liikumine kontrollitud",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.LOW,
  },
  {
    id: 7,
    name: "Astumine pingile",
    description: "Astumine kergelt kõrgemale tasemele, treenib reie- ja tuharalihaseid",
    difficulty: "Keskmine",
    repetitions: "10",
    sets: "3",
    time: "50s",
    comments: "Võite hoida raskust käes",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.AVERAGE,
  },
  {
    id: 8,
    name: "Kükitõsted hantlitega",
    description: "Kükitõsted raskusega, lisab jõulementi",
    difficulty: "Raske",
    repetitions: "8",
    sets: "3",
    time: "45s",
    comments: "Hoia selg sirge",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.HIGH,
  },
  {
    id: 9,
    name: "Seinaistumine",
    description: "Seina vastu istumine, staatiline jalatreening",
    difficulty: "Keskmine",
    repetitions: "30s",
    sets: "3",
    time: "30s",
    comments: "Pinguta reisi",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.AVERAGE,
  },
  {
    id: 10,
    name: "Küügi jalatõsted",
    description: "Tõsta üks jalg küki ajal, plahvatuslik tugevuse arendamine",
    difficulty: "Raske",
    repetitions: "10",
    sets: "3",
    time: "50s",
    comments: "Hoidke tasakaal",
    category: ExerciseCategory.LEGS,
    intensity: ExerciseIntensity.HIGH,
  },

  {
    id: 11,
    name: "Kangiga tõmme",
    description: "Seljalihaste treening",
    difficulty: "Keskmine",
    repetitions: "8",
    sets: "3",
    time: "45s",
    comments: "Raske",
    category: ExerciseCategory.BACK,
    intensity: ExerciseIntensity.HIGH,
  },
  {
    id: 12,
    name: "Kangi surumine",
    description: "Rinna- ja õlalihaste treening",
    difficulty: "Keskmine",
    repetitions: "10",
    sets: "3",
    time: "45s",
    comments: "Hoidke kontrolli",
    category: ExerciseCategory.CHEST,
    intensity: ExerciseIntensity.AVERAGE,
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