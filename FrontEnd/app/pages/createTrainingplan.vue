<template>
  <BasePage>
    <!-- 🔝 Navigation -->
    <template #nav>
      <BackButton />
      <ToDashboardButton />
      <LogoutButton />
    </template>

    <CreateTrainingplan />
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import CreateTrainingplan from '../components/CreateTrainingplan.vue'

definePageMeta({ middleware: 'auth' })
</script>
