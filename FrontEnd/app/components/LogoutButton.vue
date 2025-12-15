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
  position: absolute;
  top: 20px;
  right: 20px;
  padding: 8px 16px;
  font-size: 14px;
  font-weight: 600;
  border-radius: 8px;
  background: linear-gradient(to right, #ef4444, #dc2626);
  color: #fff;
  border: none;
  cursor: pointer;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.15);
  transition: all 0.25s ease;
  z-index: 10;
}

.logout-button:hover {
  transform: scale(1.05);
  background: linear-gradient(to right, #dc2626, #b91c1c);
}

@media (max-width: 640px) {
  .logout-button {
    top: 14px;
    right: 14px;
    padding: 6px 12px;
  }
}
</style>