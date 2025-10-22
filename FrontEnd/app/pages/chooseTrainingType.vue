<template>
  <div class="centered-wrapper">
    <div class="back-button-wrapper">
      <BackButton />
    </div>
    <ChooseTrainingTypeButtons />
  </div>
</template>

<script setup lang="ts">
import BackButton from "@/components/BackButton.vue"
import ChooseTrainingTypeButtons from "@/components/ChooseTrainingTypeButtons.vue"
</script>

<style scoped>
.centered-wrapper {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  height: 100vh;
  gap: 40px;
  position: relative;
}

.back-button-wrapper {
  position: absolute;
  padding: 10px 10px;
  top: 20px;
  left: 20px;
}
</style>
