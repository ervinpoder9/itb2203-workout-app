      <!-- chooseTrainingType -->
<template>
  <div class="centered-wrapper">
    <div class="buttons-wrapper">
      <BackButton class="mt-4 ml-4 mr-10" />
      <LogoutButton />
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

.buttons-wrapper {
  position: absolute;
  top: 0px;
  left: 0px;
  padding: 0;
}
</style>