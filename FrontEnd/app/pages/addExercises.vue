      <!--  addExercises -->
<template>
  <div class="page-container">
    <div class="logout-container">
      <LogoutButton />
    </div>

    <div>
      <AddExercises />
    </div>
  </div>
</template>

<script setup lang="ts">
import LogoutButton from '~/components/LogoutButton.vue'
import AddExercises from '~/components/AddExercises.vue'

definePageMeta({
  middleware: 'auth'
})
</script>