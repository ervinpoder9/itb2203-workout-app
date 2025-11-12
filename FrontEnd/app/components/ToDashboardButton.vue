<template>
  <div class="flex flex-wrap items-center justify-end gap-4 sm:gap-6 mt-3 sm:mt-0">
    <NuxtLink to="/dashboard">
      <button
        class="inline-flex items-center justify-center px-5 py-3 bg-slate-200 dark:bg-slate-700 
          hover:bg-slate-300 dark:hover:bg-slate-600 rounded-xl font-medium 
          text-gray-700 dark:text-gray-200 shadow-sm transition-all duration-200 
          hover:-translate-y-0.5 gap-2"
      >
        <Icon name="i-heroicons-home" class="w-5 h-5" />
        Back to Dashboard
      </button>
    </NuxtLink>
  </div>
</template>