<template>
  <div>
    <LogoutButton />
    <BackButton class="mt-4 ml-4 mr-10" />
    <ToDashboardButton/>
    <div class="max-w-6xl mx-auto px-4 py-4">
      <h1 class="text-3xl font-bold mb-2">Trainingplans List</h1>

      <NuxtLink to="/addTrainingplans">
        <UButton color="primary" class="mb-4">Add Trainingplans</UButton>
      </NuxtLink>

      <TrainingplansList title="Trainingplans page" />
    </div>
  </div>
</template>