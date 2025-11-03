<!-- components/BasePage.vue -->
<template>
  <div
    class="min-h-screen bg-linear-to-br from-slate-50 via-white to-slate-100 
           dark:from-slate-900 dark:via-slate-950 dark:to-slate-900 
           text-gray-800 dark:text-gray-100"
  >
    <div class="max-w-6xl mx-auto py-10 px-6 space-y-10">
      <!-- 🔝 Nav Buttons -->
      <div class="flex flex-wrap justify-end items-center gap-3 sm:gap-4 mb-4">
        <slot name="nav" />
      </div>

      <!-- 💡 Page Content -->
      <div>
        <slot />
      </div>
    </div>
  </div>
</template>
