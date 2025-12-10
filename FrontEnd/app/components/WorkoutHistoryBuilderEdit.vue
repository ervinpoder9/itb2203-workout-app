<template>
    <div class="bg-white dark:bg-slate-800 rounded-2xl shadow-lg p-6">
        <h2 class="text-xl font-semibold mb-4 text-green-600">Workout Exercises</h2>

    <div class="grid md:grid-cols-2 gap-6 mb-6">
    <div>
        <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Filter by Category</label>
        <select v-model="selectedCategory" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
            <option value="">All categories</option>
            <option v-for="cat in categoryOptions" :key="cat.value" :value="cat.value">{{ cat.label }}</option>
        </select>
    </div>
    <div>
        <label class="block text-sm font-medium mb-2 text-gray-600 dark:text-gray-300">Filter by Intensity</label>
        <select v-model="selectedIntensity" class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
        <option value="">All intensities</option>
        <option v-for="int in intensityOptions" :key="int.value" :value="int.value">{{ int.label }}</option>
        </select>
    </div>
    </div>

    <div class="flex flex-col sm:flex-row gap-4 items-end mb-6">
        <div class="flex-1 relative w-full">
        <input
            v-model="exerciseSearchQuery" type="text" placeholder="Search exercise..."
            class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition" @focus="exerciseDropdownOpen = true"
            @blur="hideExerciseDropdown" >
        <ul
            v-show="exerciseDropdownOpen && filteredExercises.length > 0"
            class="absolute z-10 w-full mt-1 border rounded-lg bg-white dark:bg-slate-800 max-h-48 overflow-y-auto">
        <li
            v-for="exercise in filteredExercises" :key="exercise.id"
            class="px-3 py-2 hover:bg-green-100 dark:hover:bg-slate-700 cursor-pointer"
            @mousedown.prevent="selectExercise(exercise)">
            {{ exercise.name }}
        </li>
        <li v-if="filteredExercises.length === 0" class="px-3 py-2 text-gray-500">No exercises found.</li>
        </ul>
    </div>
    <button
        :disabled="!selectedExerciseId"
        class="px-6 py-3 bg-green-500 hover:bg-green-600 text-white font-semibold rounded-xl shadow-md transition disabled:bg-gray-400 disabled:cursor-not-allowed"
        @click="addExerciseToWorkout">
        + Add to Workout
    </button>
    </div>

    <div v-if="exercises.length === 0" class="text-gray-500 text-center py-8">
        No exercises added.
    </div>

    <div v-else class="space-y-6">
        <div v-for="(exercise, exIndex) in exercises" :key="exercise.id" class="border border-gray-200 dark:border-slate-700 rounded-xl p-4 shadow-sm">
        <div class="flex justify-between items-start mb-3">
        <h3 class="text-lg font-semibold">{{ exercise.name }}</h3>
        <button
            class="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm transition"
            @click="removeExercise(exIndex)">Remove</button>
        </div>

        <div class="space-y-4">
            <div v-for="(set, setIndex) in exercise.sets" :key="setIndex" class="grid sm:grid-cols-5 gap-4 items-end">
            <div>
                <label class="block text-sm font-medium mb-1">Set {{ setIndex + 1 }} – Weight</label>
            <input
                v-model="set.weight" type="text" maxlength="15" placeholder="e.g. 50"
                class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
            </div>
            <div>
                <label class="block text-sm font-medium mb-1">Reps</label>
                <input
                v-model="set.reps" type="text" maxlength="15" placeholder="e.g. 10"
                class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
            </div>
            <div>
                <label class="block text-sm font-medium mb-1">Time</label>
                <input
                    v-model="set.time" type="text" maxlength="15" placeholder="e.g. 60"
                    class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
            </div>
            <div>
                <label class="block text-sm font-medium mb-1">Distance</label>
                <input
                    v-model="set.distance" type="text" maxlength="15" placeholder="e.g. 400"
                    class="w-full border rounded-lg px-3 py-2 dark:bg-slate-800 dark:border-slate-700 focus:ring-2 focus:ring-green-500 outline-none transition">
            </div>
            <button
                class="px-3 py-2 bg-red-500 hover:bg-red-600 text-white rounded-lg text-sm transition"
                @click="removeSet(exIndex, setIndex)">Remove set</button>
            </div>
                <button
                class="mt-2 px-4 py-2 bg-green-500 hover:bg-green-600 text-white rounded-lg text-sm transition"
                @click="addSet(exIndex)">+ Add set</button>
            </div>
        </div>
    </div>

    <div v-if="exercises.length > 0" class="flex flex-col sm:flex-row gap-4 mt-8 pt-6 border-t">
    <button 
        class="flex-1 px-6 py-3 bg-green-500 hover:bg-green-600 text-white rounded-lg font-semibold shadow-md transition"
        @click="$emit('save')">Save</button>
    <button
        class="flex-1 px-6 py-3 bg-gray-500 hover:bg-gray-600 text-white rounded-lg font-semibold shadow-md transition"
        @click="$emit('discard')">Discard</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useWorkoutStore, ExerciseCategory, ExerciseIntensity } from '@/stores/exercises'

interface SetEntry { weight: string; reps: string; time: string; distance: string }
interface ExerciseEntry { id: number; name: string; sets: SetEntry[] }

const props = defineProps<{ exercises: ExerciseEntry[] }>()
const emit = defineEmits(['update:exercises', 'save', 'discard'])

const workoutStore = useWorkoutStore()
const selectedExerciseId = ref<number | ''>(''); const exerciseSearchQuery = ref('')
const exerciseDropdownOpen = ref(false)
const selectedCategory = ref<string>(''); const selectedIntensity = ref<string>('')

const categoryOptions = Object.values(ExerciseCategory).map(label => ({ label, value: label }))
const intensityOptions = Object.values(ExerciseIntensity).map(label => ({ label, value: label }))

const availableExercises = computed(() => {
    let filtered = workoutStore.exercises
    if (selectedCategory.value) filtered = filtered.filter(ex => ex.category === selectedCategory.value)
    if (selectedIntensity.value) filtered = filtered.filter(ex => ex.intensity === selectedIntensity.value)
    return filtered
})

const filteredExercises = computed(() => availableExercises.value.filter(ex => ex.name.toLowerCase().includes(exerciseSearchQuery.value.toLowerCase())))

function hideExerciseDropdown() { setTimeout(() => exerciseDropdownOpen.value = false, 200) }

function selectExercise(exercise: { id: number; name: string }) {
    exerciseSearchQuery.value = exercise.name
    selectedExerciseId.value = exercise.id
    exerciseDropdownOpen.value = false
}

function addExerciseToWorkout() {
    if (!selectedExerciseId.value) return
    const exercise = workoutStore.getExerciseById(Number(selectedExerciseId.value))
    if (exercise) {
        const updated = [...props.exercises]
        updated.push({ id: exercise.id, name: exercise.name, sets: [{ weight: '', reps: '', time: '', distance: '' }] })
        emit('update:exercises', updated)
    }
    exerciseSearchQuery.value = ''
    selectedExerciseId.value = ''
}

function removeExercise(index: number) {
    const updated = [...props.exercises]
    updated.splice(index, 1)
    emit('update:exercises', updated)
}

function addSet(exIndex: number) {
    const updated = [...props.exercises]
    if (updated[exIndex]) {
        updated[exIndex].sets.push({ weight: '', reps: '', time: '', distance: '' })
        emit('update:exercises', updated)
    }
}

function removeSet(exIndex: number, setIndex: number) {
    const updated = [...props.exercises]
    if (updated[exIndex]) {
        updated[exIndex].sets.splice(setIndex, 1)
        emit('update:exercises', updated)
    }
}
</script>