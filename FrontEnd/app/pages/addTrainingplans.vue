<template>
  <BasePage>
    <template #nav>
      <BackButton />
      <ToDashboardButton />
      <LogoutButton />
    </template>

    <AddTrainingplans />
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import AddTrainingplans from '~/components/AddTrainingplans.vue'

definePageMeta({ middleware: 'auth' })
</script>
