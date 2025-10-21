<template>
  <div class="dashboard-container">
    <div class="logout-container">
      <LogoutButton />
    </div>

    <div class="button-container">
      <StartWorkoutButton />
      <CreateExercisesAndTrainingPlan />
      <WorkoutHistory />
    </div>
  </div>
</template>

<script setup lang="ts">
import LogoutButton from '~/components/LogoutButton.vue'
import StartWorkoutButton from '~/components/StartWorkoutButton.vue'
import CreateExercisesAndTrainingPlan from '~/components/CreateExercisesAndTrainingPlan.vue'
import WorkoutHistory from '~/components/WorkoutHistory.vue'

definePageMeta({
  middleware: 'auth'
})
</script>

---

<style scoped>
.dashboard-container {
  position: relative;
  height: 100vh;
}

.logout-container {
  position: absolute;
  top: 20px;
  right: 20px;
}

.button-container {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 40px;
  height: 100%;
}

.button-container :deep(button) {
  font-size: 32px;
  padding: 20px 40px;
  min-width: 200px;
  text-align: center;
  border-radius: 8px;
  background-color: #4CAF50;
  color: white;
  border: none;
  cursor: pointer;
  transition: background-color 0.3s ease;
}

.button-container :deep(button:hover) {
  background-color: #45a049;
}
</style>