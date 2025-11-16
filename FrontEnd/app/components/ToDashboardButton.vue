<template>
  <div class="flex justify-end mt-2">
    <NuxtLink to="/dashboard">
      <button
        class="inline-flex items-center gap-2 px-3 py-2 
               bg-slate-200 dark:bg-slate-700 
               hover:bg-slate-300 dark:hover:bg-slate-600
               rounded-lg text-sm font-medium
               text-gray-700 dark:text-gray-200
               shadow-sm transition-all duration-150"
      >
        <Icon name="i-heroicons-home" class="w-4 h-4" />
        Dashboard
      </button>
    </NuxtLink>
  </div>
</template>
