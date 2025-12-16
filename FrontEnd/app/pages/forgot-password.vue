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
        Forgot password
      </h1>

      <p class="text-sm text-center text-gray-500 dark:text-gray-400 mb-6">
        Enter your email and we’ll send you a password reset link.
      </p>

      <div class="space-y-4">
        <input
          v-model="email"
          type="email"
          placeholder="Email"
          class="w-full border rounded-lg px-3 py-2
                 dark:bg-slate-700 dark:border-slate-600
                 focus:ring-2 focus:ring-green-500 outline-none"
        />

        <button
          class="w-full py-2 bg-green-500 hover:bg-green-600
                 text-white rounded-lg font-medium transition"
          :disabled="loading"
          @click="sendLink"
        >
          {{ loading ? 'Sending…' : 'Send reset link' }}
        </button>

        <p v-if="message" class="text-sm text-center text-green-600">
          {{ message }}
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
import { useRouter } from 'vue-router'

const router = useRouter()

const email = ref('')
const message = ref('')
const loading = ref(false)

const sendLink = async () => {
  if (!email.value) return

  loading.value = true
  message.value = ''

  try {
    const { $api } = useNuxtApp()

    await $api('/api/auth/forgot-password', {
      method: 'POST',
      body: { email: email.value }
    })

    message.value =
      'If the email exists, a reset link has been sent.'
  } catch (err) {
    console.error(err)
    message.value = 'Something went wrong. Try again later.'
  } finally {
    loading.value = false
  }
}
</script>
