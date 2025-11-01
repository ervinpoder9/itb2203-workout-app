      <!-- settings -->
<template>
  <div
    class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 text-gray-800 dark:text-gray-100"
  >
    <div class="max-w-xl mx-auto py-10 px-6 space-y-10">
      <!-- Header -->
      <h1 class="text-3xl font-bold tracking-tight text-green-500">Settings ⚙️</h1>
      <p class="text-gray-500 dark:text-gray-400">
        Customize your preferences and account details below.
      </p>
        <LogoutButton />

      <!-- 🗓 Weekly Goal -->
      <div class="bg-white dark:bg-slate-800 rounded-2xl shadow p-6 space-y-3">
        <h2 class="font-semibold text-lg text-green-600">Weekly Workout Goal</h2>
        <p class="text-gray-500 text-sm">
          Set how many workouts you aim to complete each week.
        </p>

        <div class="flex items-center gap-4">
          <input
            type="number"
            v-model.number="weeklyGoal"
            min="1"
            max="14"
            class="w-24 border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 focus:ring-2 focus:ring-green-500 outline-none transition"
          />
          <button
            @click="saveSettings"
            class="px-4 py-2 bg-linear-to-r from-green-500 to-green-600 hover:from-green-600 hover:to-green-700 text-white rounded-lg font-semibold transition"
          >
            Save
          </button>
        </div>
      </div>

      <!-- 🔑 Change Password -->
      <div class="bg-white dark:bg-slate-800 rounded-2xl shadow p-6 space-y-4">
        <h2 class="font-semibold text-lg text-green-600">Change Password</h2>
        <p class="text-gray-500 text-sm">
          Enter your current password and a new one. The new password must be different and entered twice.
        </p>

        <div class="space-y-3">
          <div>
            <label class="block text-sm font-medium text-gray-600 dark:text-gray-300 mb-1">Current Password</label>
            <input
              type="password"
              v-model="oldPassword"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 focus:ring-2 focus:ring-green-500 outline-none transition"
            />
          </div>

          <div>
            <label class="block text-sm font-medium text-gray-600 dark:text-gray-300 mb-1">New Password</label>
            <input
              type="password"
              v-model="newPassword"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 focus:ring-2 focus:ring-green-500 outline-none transition"
            />
          </div>

          <div>
            <label class="block text-sm font-medium text-gray-600 dark:text-gray-300 mb-1">Confirm New Password</label>
            <input
              type="password"
              v-model="confirmPassword"
              class="w-full border rounded-lg px-3 py-2 dark:bg-slate-700 dark:border-slate-600 focus:ring-2 focus:ring-green-500 outline-none transition"
            />
          </div>

          <p v-if="passwordError" class="text-red-500 text-sm mt-2">{{ passwordError }}</p>

          <button
            @click="changePassword"
            class="w-full mt-3 px-4 py-2 bg-linear-to-r from-green-500 to-green-600 hover:from-green-600 hover:to-green-700 text-white rounded-lg font-semibold transition"
          >
            Update Password
          </button>

          <p v-if="passwordSuccess" class="text-green-600 font-medium text-sm mt-2">
            ✅ Password updated successfully!
          </p>
        </div>
      </div>

      <!-- 🧠 Future Settings -->
      <div class="bg-white dark:bg-slate-800 rounded-2xl shadow p-6 space-y-3">
        <h2 class="font-semibold text-lg text-green-600">Other Preferences</h2>
        <p class="text-gray-500 text-sm">
          Here you can later add options like theme, units (kg/lbs), or notifications.
        </p>
      </div>

      <!-- 🔙 Back to Dashboard -->
      <div class="flex justify-end">
        <button
          @click="goBack"
          class="px-5 py-2 bg-slate-200 dark:bg-slate-700 hover:bg-slate-300 dark:hover:bg-slate-600 rounded-lg font-medium text-gray-700 dark:text-gray-200 transition"
        >
          ← Back to Dashboard
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { navigateTo } from '#app'

const weeklyGoal = ref(Number(localStorage.getItem('weeklyGoal')) || 5)
const oldPassword = ref('')
const newPassword = ref('')
const confirmPassword = ref('')
const passwordError = ref('')
const passwordSuccess = ref(false)

const saveSettings = () => {
  localStorage.setItem('weeklyGoal', weeklyGoal.value.toString())
  alert('✅ Settings saved successfully!')
}

const validatePasswords = () => {
  passwordError.value = ''
  passwordSuccess.value = false

  if (!oldPassword.value || !newPassword.value || !confirmPassword.value) {
    passwordError.value = 'All fields are required.'
    return false
  }
  if (newPassword.value === oldPassword.value) {
    passwordError.value = 'New password must be different from the current one.'
    return false
  }
  if (newPassword.value !== confirmPassword.value) {
    passwordError.value = 'New passwords do not match.'
    return false
  }
  if (newPassword.value.length < 6) {
    passwordError.value = 'Password should be at least 6 characters long.'
    return false
  }
  return true
}

const changePassword = async () => {
  if (!validatePasswords()) return

  try {
    // 🟩 Võta token localStoragest (ainult kliendis)
    const token = typeof window !== 'undefined' ? localStorage.getItem('token') : null

    if (!token) {
      passwordError.value = 'You must be logged in to change password.'
      return
    }

    const res = await fetch('http://localhost:5055/api/auth/change-password', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${token}`, // 🟩 lisa token kindlasti siia
      },
      body: JSON.stringify({
        oldPassword: oldPassword.value,
        newPassword: newPassword.value,
      }),
    })

    if (!res.ok) {
      const msg = await res.text()
      throw new Error(msg || 'Failed to update password.')
    }

    passwordSuccess.value = true
    passwordError.value = ''
    oldPassword.value = ''
    newPassword.value = ''
    confirmPassword.value = ''
  } catch (err: any) {
    console.error('❌ Password update failed:', err)
    passwordError.value = err.message || 'Failed to update password.'
  }
}


const goBack = () => navigateTo('/dashboard')
</script>
