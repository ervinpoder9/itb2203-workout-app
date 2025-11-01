<template>
  <div>
    <!-- Näita logout nuppu kõikidel lehtedel v.a avaleht -->
    <LogoutButton v-if="!isIndex" />

    <!-- Siia renderdatakse kõik lehed -->
    <slot />
  </div>
</template>

<script setup lang="ts">
import { useRoute } from 'vue-router'
const route = useRoute()
const isIndex = computed(() => route.path === '/')
</script>
