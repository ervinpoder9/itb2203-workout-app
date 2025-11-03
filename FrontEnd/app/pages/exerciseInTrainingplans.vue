<template>
  <BasePage>
    <template #nav>
      <BackButton />
      <ToDashboardButton />
      <LogoutButton />
    </template>


  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import ExerciseTrainingplanView from '~/components/ExerciseTrainingplanView.vue'

definePageMeta({ middleware: 'auth' })
const props = defineProps<{
  exercise?: Exercise | null
}>()
</script>
