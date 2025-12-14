<template>
  <div
    class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100
           dark:from-slate-900 dark:via-slate-950 dark:to-slate-900
           text-gray-800 dark:text-gray-100"
  >
    <div class="max-w-6xl mx-auto py-6 px-6">
      <div class="flex items-center justify-between mb-8">
        <ToDashboardButton />
        <LogoutButton />
      </div>

      <h1 class="text-3xl font-bold mb-4 text-green-600">
        Workout History
      </h1>

      <WorkoutHistoryTable
        :enableImportExport="true"
        :username="username"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from "vue"
import ToDashboardButton from "~/components/ToDashboardButton.vue"
import LogoutButton from "~/components/LogoutButton.vue"
import WorkoutHistoryTable from "~/components/WorkoutHistoryTable.vue"

definePageMeta({ middleware: "auth" })
const username = ref("User")

onMounted(async () => {
  if (!import.meta.client) return

  const stored = localStorage.getItem("username")
  if (stored) {
    username.value = stored
    return
  }

  const token = localStorage.getItem("token")
  if (!token) return

  try {
    const { $api } = useNuxtApp()
    const res: any = await $api("/api/auth/me")

    if (res?.username) {
      username.value = res.username
      localStorage.setItem("username", res.username)
    }
  } catch {
    username.value = "User"
  }
})

</script>
