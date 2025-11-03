<template>
    <UButton
        variant="solid"
        class="bg-white text-black border hover:bg-white shadow-none gap-1 p-2 mt-4"
        style="font-size: 20px; font-weight: 400; line-height: 30px"
        @click="goBack"
    >
        ← Back
    </UButton>


</template>

<script setup lang="ts">
import { useRouter } from "vue-router"

const router = useRouter()

function goBack() {
  if (window.history.length > 1) {
    router.back()
  } else {
    router.push("/dashboard")
  }
}
</script>
