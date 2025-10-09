<template>
  <div>
    <h1 class="text-2xl font-bold mb-4">Exercises page</h1>

    <NuxtLink to="/addExercises">
      <UButton color="primary" class="mb-6">Add Exercises</UButton>
    </NuxtLink>

    <ExercisesList title="Exercises page" />
  </div>
</template>

