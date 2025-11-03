<template>
  <BasePage>
    <template #nav>
      <BackButton />
      <LogoutButton />
    </template>

    <ChooseTrainingTypeButtons />
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import ChooseTrainingTypeButtons from '~/components/ChooseTrainingTypeButtons.vue'

definePageMeta({ middleware: 'auth' })
</script>
