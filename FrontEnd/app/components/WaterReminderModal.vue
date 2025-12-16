<template>
  <div
    v-if="showReminder"
    class="fixed inset-0 bg-black/50 flex items-center justify-center z-50"
    @click="closeReminder"
  >
    <div
      class="bg-white dark:bg-slate-800 rounded-2xl shadow-2xl p-8 max-w-md mx-4 text-center
             border-2 border-blue-400 dark:border-blue-500"
      @click.stop
    >
      <div class="mb-4">
        <svg 
          class="w-20 h-20 mx-auto text-blue-400"
          fill="currentColor" 
          viewBox="0 0 24 24"
        >
          <path d="M12 2.69l5.66 5.66a8 8 0 1 1-11.31 0z"/>
        </svg>
      </div>

      <h2 class="text-2xl font-bold mb-2 text-gray-800 dark:text-gray-100">
        Remember to drink water!
      </h2>
      
      <p class="text-sm text-gray-600 dark:text-gray-400 mb-6">
        — To-Do List Dream Team
      </p>

      <button
        class="px-6 py-3 bg-blue-500 hover:bg-blue-600 text-white font-semibold rounded-lg 
               shadow-md transition"
        @click="closeReminder"
      >
        Got it, thanks!
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

const showReminder = ref(false)

onMounted(() => {
  const hasVisitedWorkout = sessionStorage.getItem('visitedStartWorkout')
  const hasSeenReminder = sessionStorage.getItem('waterReminderShown')
  
  if (hasVisitedWorkout && !hasSeenReminder) {
    setTimeout(() => {
      showReminder.value = false //true, et toimiks
    }, 1000)
  }
})

function closeReminder() {
  showReminder.value = false
  sessionStorage.setItem('waterReminderShown', 'true')
}
</script>