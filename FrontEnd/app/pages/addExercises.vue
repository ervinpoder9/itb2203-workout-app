<template>
  <div class="p-4 space-y-4">
    <LogoutButton />
    <AddExercises />
  </div>
</template>

<script setup lang="ts">
import LogoutButton from '~/components/LogoutButton.vue'
import AddExercises from '~/components/AddExercises.vue'

definePageMeta({ middleware: 'auth' })
</script>
