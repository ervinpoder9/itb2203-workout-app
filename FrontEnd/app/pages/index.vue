      <!-- index -->
<template>
  <div class="flex justify-center items-center min-h-screen bg-gray-50">
    <div class="bg-white shadow-lg rounded-xl p-8 w-full max-w-md border border-green-200">
      <h2 class="text-2xl font-semibold text-center mb-6 text-green-600">
        {{ isRegistering ? 'Create Account' : 'Login' }}
      </h2>

      <UForm
        :state="state"
        :validate="validate"
        class="space-y-6 flex flex-col items-center"
        @submit.prevent="isRegistering ? register() : login()"
      >
        <UFormField label="Username" name="username" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.username"
            placeholder="Enter username"
            icon="i-heroicons-user"
            class="w-full max-w-sm"
          />
        </UFormField>

        <UFormField label="Password" name="password" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.password"
            placeholder="Enter password"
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
            {{ isRegistering ? 'Register' : 'Login' }}
          </UButton>

          <UButton
            variant="soft"
            block
            class="py-2 font-medium"
            @click="toggleMode"
          >
            {{ isRegistering ? 'Back to Login' : 'Create an Account' }}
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
const isRegistering = ref(false)

interface AuthFormState {
  username: string
  password: string
}

const state = reactive<AuthFormState>({
  username: '',
  password: ''
})

const validate = (s: AuthFormState): FormError[] => {
  const errors: FormError[] = []
  if (!s.username) errors.push({ name: 'username', message: 'Required' })
  if (!s.password) errors.push({ name: 'password', message: 'Required' })
  return errors
}

const toggleMode = () => {
  isRegistering.value = !isRegistering.value
  errorMessage.value = ''
  state.username = ''
  state.password = ''
}

const login = async (): Promise<void> => {
  try {
  const res: { token: string } = await $fetch('http://localhost:5055/api/auth/login', {
      method: 'POST',
      body: { username: state.username, password: state.password },
    })

    // 🟩 Only access localStorage on client
if (typeof window !== 'undefined' && res.token) {
        localStorage.setItem('token', res.token)
    }

    // 🟢 Redirect to dashboard after successful login
    await router.push('/dashboard')
  } catch (err: any) {
    console.error(err)
    errorMessage.value = err?.data || 'Login failed. Please check your credentials.'
  }
}

const register = async (): Promise<void> => {
  try {
    await $fetch('http://localhost:5055/api/auth/register', {
      method: 'POST',
      body: { username: state.username, password: state.password }
    })
    isRegistering.value = false
    errorMessage.value = 'Account created successfully! You can now log in.'
  } catch (err) {
    console.error(err)
    errorMessage.value = 'Registration failed. Try again.'
  }
}
</script>
