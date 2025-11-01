<template>
  <button class="logout-button" @click="logout">Logout</button>
</template>

<script setup lang="ts">
import { useRoute, useRouter } from 'vue-router'

const router = useRouter()
const route = useRoute()

const isIndex = computed(() => route.path === '/')

const logout = () => {
  if (typeof window !== 'undefined') {
    localStorage.removeItem('token')
    localStorage.removeItem('weeklyGoal')
  }
  router.push('/')
}
</script>

<style scoped>
.logout-button {
  position: fixed;
  top: 20px;
  right: 20px;
  padding: 8px 16px;
  font-size: 14px;
  font-weight: 600;
  border-radius: 8px;
  background: linear-gradient(to right, #22c55e, #16a34a); /* green gradient */
  color: #fff;
  border: none;
  cursor: pointer;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.15);
  transition: all 0.25s ease;
  z-index: 50;
}

.logout-button:hover {
  transform: scale(1.05);
  background: linear-gradient(to right, #16a34a, #15803d);
}

@media (max-width: 640px) {
  .logout-button {
    top: 14px;
    right: 14px;
    padding: 6px 12px;
  }
}
</style>
