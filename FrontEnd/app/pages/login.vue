<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-md border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Login</h2>

      <UForm 
        :state="state" 
        :validate="validate" 
        class="space-y-6 flex flex-col items-center"
        @submit.prevent="login"
      >
        <UFormField label="Username" name="username" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.username"
            placeholder="Enter your username"
            icon="i-heroicons-user"
            class="w-full max-w-sm"
          />
        </UFormField>

        <UFormField label="Password" name="password" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.password"
            placeholder="Enter your password"
            type="password"
            icon="i-heroicons-lock-closed"
            class="w-full max-w-sm"
          />
        </UFormField>

        <div class="mt-2 flex flex-col gap-3 w-full max-w-sm">
          <UButton
            type="submit"
            block
            class="py-2 hover:bg-green-600 transition"
          >
            Login
          </UButton>

          <UButton 
            as="NuxtLink"
            to="/register"
            variant="soft"
            block
            class="py-2 font-medium"
          >
            Create an Account
          </UButton>
        </div>
      </UForm>

      <p v-if="errorMessage" class="text-red-500 text-center mt-4">
        {{ errorMessage }}
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import type { FormError } from '@nuxt/ui'

const router = useRouter()
const errorMessage = ref('')

interface LoginFormState {
  username: string
  password: string
}

const state = reactive<LoginFormState>({
  username: '',
  password: ''
})

const validate = (s: LoginFormState): FormError[] => {
  const errors: FormError[] = []
  if (!s.username) errors.push({ name: 'username', message: 'Required' })
  if (!s.password) errors.push({ name: 'password', message: 'Required' })
  return errors
}

const login = async (): Promise<void> => {
  try {
    const res: { token: string } = await $fetch('http://localhost:5055/api/auth/login', {
      method: 'POST',
      body: { username: state.username, password: state.password }
    })

    localStorage.setItem('token', res.token)
    await router.push('/dashboard')
  } catch (err: unknown) {
    console.error(err)
    errorMessage.value = 'Login failed. Please check your username and password.'
  }
}
</script>
