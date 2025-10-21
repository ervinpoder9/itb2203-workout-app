<template>
  <div class="register-container">
    <h1>Register</h1>
    <form @submit.prevent="register" class="register-form">
      <input v-model="username" type="text" placeholder="Username" required />
      <input v-model="password" type="password" placeholder="Password" required />
      <button type="submit">Register</button>
    </form>
    <p v-if="errorMessage" class="error">{{ errorMessage }}</p>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const username = ref('')
const password = ref('')
const errorMessage = ref('')
const router = useRouter()

// eslint-disable-next-line @typescript-eslint/no-unused-vars
const register = async (): Promise<void> => {
  try {
    await $fetch('http://localhost:5055/api/auth/register', {
      method: 'POST',
      body: { username: username.value, password: password.value }
    })
    router.push('/login')
  } catch (err) {
    const error = err as { data?: string }
    errorMessage.value = error.data || 'Registration failed. Try again.'
  }
}
</script>

<style scoped>
.register-container {
  max-width: 400px;
  margin: 50px auto;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
}
.register-form input {
  display: block;
  width: 100%;
  margin-bottom: 10px;
  padding: 8px;
}
button {
  width: 100%;
  padding: 10px;
}
.error {
  color: red;
  margin-top: 10px;
}
</style>