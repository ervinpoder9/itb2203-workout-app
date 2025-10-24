<template>
  <div>
    <BackButton class="mt-4 ml-4 mr-10" />
    <ToDashboardButton/>
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-3xl font-bold mb-2 ml-4">Exercises List</h1>

      <NuxtLink to="/addExercises">
        <UButton color="primary" class="mb-4 ml-4">Add Exercises</UButton>
      </NuxtLink>

      <ExercisesList title="Exercises page" />
    </div>
  </div>
</template>