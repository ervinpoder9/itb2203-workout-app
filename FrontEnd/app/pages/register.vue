<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-md border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">Register</h2>

      <UForm 
        :state="state" 
        :validate="validate" 
        class="space-y-6 flex flex-col items-center"
        @submit.prevent="register"
      >
        <UFormField label="Username" name="username" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.username"
            placeholder="Choose a username"
            icon="i-heroicons-user"
            class="w-full max-w-sm"
          />
        </UFormField>

        <UFormField label="Password" name="password" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.password"
            placeholder="Choose a password"
            type="password"
            icon="i-heroicons-lock-closed"
            class="w-full max-w-sm"
          />
        </UFormField>

        <div class="mt-2 flex flex-col gap-3 w-full max-w-sm">
          <UButton
            type="submit"
            block
            class="py-2 text-white font-medium hover:bg-green-600 transition"
          >
            Register
          </UButton>

          <UButton 
            as="NuxtLink"
            to="/login"
            variant="soft"
            block
            class="py-2 font-medium"
          >
            Back to Login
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

interface RegisterFormState {
  username: string
  password: string
}

const state = reactive<RegisterFormState>({
  username: '',
  password: ''
})

const validate = (s: RegisterFormState): FormError[] => {
  const errors: FormError[] = []
  if (!s.username) errors.push({ name: 'username', message: 'Required' })
  if (!s.password) errors.push({ name: 'password', message: 'Required' })
  return errors
}

const register = async (): Promise<void> => {
  try {
    await $fetch('http://localhost:5055/api/auth/register', {
      method: 'POST',
      body: { username: state.username, password: state.password }
    })

    await router.push('/login')
  } catch (err) {
    console.error(err)
    const error = err as { data?: string }
    errorMessage.value = error.data || 'Registration failed. Try again.'
  }
}
</script>