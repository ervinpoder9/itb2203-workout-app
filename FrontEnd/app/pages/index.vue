<template>
  <div class="button-container">
    <StartWorkoutButton />
    <CreateExercisesAndTrainingPlan />
    <WorkoutHistory />
  </div>
</template>

<style scoped>
.button-container {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 40px;
  height: 100vh;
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
