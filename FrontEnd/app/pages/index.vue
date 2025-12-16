<template>
  <div
    class="
      flex justify-center items-center min-h-screen
      bg-slate-50 dark:bg-slate-900
      text-gray-800 dark:text-gray-100
    "
  >
    <div
      class="
        bg-white dark:bg-slate-800
        shadow-lg rounded-2xl p-8 w-full max-w-md
        border border-green-200 dark:border-green-900
      "
    >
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
            class="
              w-full max-w-sm
              dark:bg-slate-700 dark:border-slate-600 dark:placeholder-gray-400
              dark:text-gray-100
            "
          />
        </UFormField>
        <UFormField
          v-if="isRegistering"
          label="Email"
          name="email"
          class="w-full max-w-sm flex flex-col"
        >
          <UInput
            v-model="state.email"
            type="email"
            placeholder="Enter email"
            icon="i-heroicons-envelope"
            class="
              w-full max-w-sm
              dark:bg-slate-700 dark:border-slate-600
              dark:placeholder-gray-400 dark:text-gray-100
            "
          />
        </UFormField>
        <UFormField label="Password" name="password" class="w-full max-w-sm flex flex-col">
          <UInput
            v-model="state.password"
            placeholder="Enter password"
            type="password"
            icon="i-heroicons-lock-closed"
            class="
              w-full max-w-sm
              dark:bg-slate-700 dark:border-slate-600 dark:placeholder-gray-400
              dark:text-gray-100
            "
          />
        </UFormField>

        <div class="mt-2 flex flex-col gap-3 w-full max-w-sm">
          <UButton
            type="submit"
            block
            class="
              py-2 font-medium
              bg-green-500 hover:bg-green-600
              dark:bg-green-600 dark:hover:bg-green-700
              transition
            "
          >
            {{ isRegistering ? 'Register' : 'Login' }}
          </UButton>
          <p
            class="text-sm text-center text-green-600 hover:underline cursor-pointer"
            @click="router.push('/forgot-password')"
          >
            Forgot password?
          </p>
          <UButton
            variant="soft"
            block
            class="
              py-2 font-medium
              bg-green-50 hover:bg-green-100 text-green-700
              dark:bg-slate-700 dark:hover:bg-slate-600 dark:text-green-300
              transition
            "
            @click="toggleMode"
          >
            {{ isRegistering ? 'Back to Login' : 'Create an Account' }}
          </UButton>
        </div>
      </UForm>

      <p v-if="errorMessage" :class="isError ? 'text-red-500' : 'text-green-500'" class="text-center mt-4">
        {{ errorMessage }}
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import type { FormError } from '@nuxt/ui'
import { useWorkoutStore } from "@/stores/exercises"
import { useTrainingplanStore } from "@/stores/trainingplans"

const router = useRouter()
const errorMessage = ref('')
const isRegistering = ref(false)
const isError = ref(false)

const workoutStore = useWorkoutStore()
const trainingplanStore = useTrainingplanStore()

interface AuthFormState {
  username: string
  email: string
  password: string
}

const state = reactive<AuthFormState>({
  username: '',
  email: '',
  password: ''
})

const validate = (s: AuthFormState): FormError[] => {
  const errors: FormError[] = []

  if (!s.username)
    errors.push({ name: 'username', message: 'Required' })

  if (!s.password)
    errors.push({ name: 'password', message: 'Required' })

  if (isRegistering.value) {
    if (!s.email)
      errors.push({ name: 'email', message: 'Email is required' })
    else if (!/^\S+@\S+\.\S+$/.test(s.email))
      errors.push({ name: 'email', message: 'Invalid email' })
  }

  return errors
}

const toggleMode = () => {
  isRegistering.value = !isRegistering.value
  errorMessage.value = ''
  isError.value = false

  state.username = ''
  state.email = ''
  state.password = ''
}


const login = async (): Promise<void> => {
  try {
    const { $api } = useNuxtApp()
    const res: any = await $api('/api/auth/login', {
      method: 'POST',
      body: { username: state.username, password: state.password }
    })

    if (res.token) {
      localStorage.setItem('token', res.token)
    }
    await workoutStore.fetchExercises()
    await trainingplanStore.fetchTrainingplans()

    await router.push('/dashboard')
  } catch (err: any) {
    console.error(err)
    isError.value = true
    errorMessage.value = err?.data || 'Login failed. Please check your credentials.'
  }
}

const register = async (): Promise<void> => {
  try {
    const { $api } = useNuxtApp()
    await $api('/api/auth/register', {
      method: 'POST',
      body: {     
    username: state.username,
    email: state.email,
    password: state.password
  }
    })
    isRegistering.value = false
    isError.value = false
    errorMessage.value = 'Account created successfully! You can now log in.'
  } catch (err) {
    console.error(err)
    isError.value = true
    errorMessage.value = 'Registration failed. Try again.'
  }
}
</script>
