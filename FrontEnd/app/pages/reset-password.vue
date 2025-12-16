<template>
  <div
    class="flex items-center justify-center min-h-screen
           bg-slate-50 dark:bg-slate-900
           text-gray-800 dark:text-gray-100"
  >
    <div
      class="bg-white dark:bg-slate-800
             shadow-lg rounded-2xl p-8 w-full max-w-md
             border border-green-200 dark:border-green-900"
    >
      <h1 class="text-2xl font-semibold text-center text-green-600 mb-2">
        Reset password
      </h1>

      <p class="text-sm text-center text-gray-500 dark:text-gray-400 mb-6">
        Enter your new password below.
      </p>

      <div class="space-y-4">
        <input
          v-model="newPassword"
          type="password"
          placeholder="New password"
          class="w-full border rounded-lg px-3 py-2
                 dark:bg-slate-700 dark:border-slate-600
                 focus:ring-2 focus:ring-green-500 outline-none"
        />

        <input
          v-model="confirmPassword"
          type="password"
          placeholder="Confirm new password"
          class="w-full border rounded-lg px-3 py-2
                 dark:bg-slate-700 dark:border-slate-600
                 focus:ring-2 focus:ring-green-500 outline-none"
        />

        <button
          class="w-full py-2 bg-green-500 hover:bg-green-600
                 text-white rounded-lg font-medium transition"
          :disabled="loading"
          @click="resetPassword"
        >
          {{ loading ? 'Saving…' : 'Reset password' }}
        </button>

        <p v-if="error" class="text-sm text-center text-red-500">
          {{ error }}
        </p>

        <p v-if="success" class="text-sm text-center text-green-600">
          Password updated successfully. You can now log in.
        </p>

        <p
          class="text-sm text-center text-green-600 hover:underline cursor-pointer"
          @click="router.push('/')"
        >
          Back to login
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const newPassword = ref('')
const confirmPassword = ref('')
const loading = ref(false)
const error = ref('')
const success = ref(false)

const resetPassword = async () => {
  error.value = ''
  success.value = false

  if (!newPassword.value || !confirmPassword.value) {
    error.value = 'All fields are required'
    return
  }

  if (newPassword.value !== confirmPassword.value) {
    error.value = 'Passwords do not match'
    return
  }

  const code = route.query.code
  if (!code) {
    error.value = 'Invalid reset link'
    return
  }

  loading.value = true

  try {
    const { $api } = useNuxtApp()

    await $api('/api/auth/reset-password', {
      method: 'POST',
      body: {
        code,
        newPassword: newPassword.value
      }
    })

    success.value = true
    newPassword.value = ''
    confirmPassword.value = ''
  } catch (err: any) {
    console.error(err)
    error.value = err?.data || 'Reset failed'
  } finally {
    loading.value = false
  }
}
</script>
