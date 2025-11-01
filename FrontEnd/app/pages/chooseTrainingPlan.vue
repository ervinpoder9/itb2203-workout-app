<template>
  <BasePage>
    <template #nav>
      <BackButton />
      <ToDashboardButton />
      <LogoutButton />
    </template>

    <div>
      <h1 class="text-3xl font-bold text-green-600 mb-6">Choose Training Plan</h1>
      <TrainingplansList selectable @select="selectPlan" />
    </div>
  </BasePage>
</template>

<script setup lang="ts">
import BasePage from '~/components/BasePage.vue'
import BackButton from '~/components/BackButton.vue'
import ToDashboardButton from '~/components/ToDashboardButton.vue'
import LogoutButton from '~/components/LogoutButton.vue'
import TrainingplansList from '~/components/TrainingplansList.vue'
import { navigateTo } from '#app'

function selectPlan(plan: any) {
  localStorage.setItem('activePlanId', plan.id)
  navigateTo('/dashboard')
}

definePageMeta({ middleware: 'auth' })
</script>
