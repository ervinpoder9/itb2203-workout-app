<template>
  <div>
    <BackButton class="mt-4 ml-4" />
      <div class="max-w-6xl mx-auto px-4 py-4">
        <h1 class="text-3xl font-bold mb-2 ml-4">Exercises List</h1>

      <NuxtLink to="/addTrainingplans">
        <UButton color="primary" class="mb-4 ml-4">Add Trainingplans</UButton>
      </NuxtLink>

      <TrainingplansList title="Trainingplans"/>
    </div>
  </div>
</template>