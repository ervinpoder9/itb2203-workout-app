<template>
  <div class="index-container">
    <h1>Tere tulemast treeninguportaali!</h1>
    <div class="auth-buttons">
      <NuxtLink to="/login" class="btn">Logi sisse</NuxtLink>
      <NuxtLink to="/register" class="btn">Registreeru</NuxtLink>
    </div>
  </div>
</template>

<script setup lang="ts">
// Ei ole vaja lisada midagi keerulist, sest see on lihtne leht
</script>

<style scoped>
.index-container {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  height: 100vh;
  text-align: center;
}

.auth-buttons {
  display: flex;
  gap: 20px;
  margin-top: 30px;
}

.btn {
  font-size: 20px;
  padding: 12px 24px;
  border-radius: 8px;
  background-color: #4CAF50;
  color: white;
  text-decoration: none;
  transition: background-color 0.3s ease;
}

.btn:hover {
  background-color: #45a049;
}
</style>