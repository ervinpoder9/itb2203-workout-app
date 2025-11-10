<template>
  <BasePage>
    <template #nav>
      <LogoutButton />
    </template>

    <AddTrainingplans />
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import AddTrainingplans from '~/components/AddTrainingplans.vue'

definePageMeta({ middleware: 'auth' })
</script>
