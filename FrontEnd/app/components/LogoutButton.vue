<template>
  <button class="logout-button" @click="logout">Logout</button>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
const router = useRouter()

const logout = () => {
  localStorage.removeItem('token')
  router.push('/login')
}
</script>

<style scoped>
.logout-button {
  position: fixed;
  top: 20px;
  right: 20px;
  font-size: 14px;
  padding: 6px 12px;
  border-radius: 6px;
  background-color: #e0e0e0;
  color: #333;
  border: 1px solid #ccc;
  cursor: pointer;
  transition: background-color 0.3s ease;
}

.logout-button:hover {
  background-color: #d5d5d5;
}
</style>