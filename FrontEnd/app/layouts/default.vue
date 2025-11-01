<template>
  <div class="min-h-screen bg-gray-50 dark:bg-slate-900 text-gray-800 dark:text-gray-100">
    <div class="w-full fixed top-0 left-0 right-0 bg-white dark:bg-slate-950 shadow-md z-50">
      <div class="flex justify-between items-center px-8 py-4">
        <div class="flex items-center gap-6">
          <BackButton />
          <ToDashboardButton />
        </div>
        <LogoutButton />
      </div>
    </div>

    <main class="pt-24 px-6 max-w-6xl mx-auto">
      <slot />
    </main>
  </div>
</template>
