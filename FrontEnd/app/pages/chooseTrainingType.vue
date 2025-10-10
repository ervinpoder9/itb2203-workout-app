<template>
  <div class="centered-wrapper">
    <ChooseTrainingTypeButtons />
  </div>
</template>

<style scoped>
.centered-wrapper {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 100vh;
  gap: 40px;
}

:deep(.big-button),
:deep(button) {
  font-size: 24px;
  padding: 20px 40px;
  min-width: 300px;
  text-align: center;
  border-radius: 8px;
}
</style>