<template>
  <div>
    <h1 class="text-2xl font-bold mb-4">Trainingplans page</h1>

    <NuxtLink to="/addTrainingplans">
      <UButton color="primary" class="mb-6">Add Trainingplans</UButton>
    </NuxtLink>

    <TrainingplansList title="Trainingplans"/>
  </div>
</template>