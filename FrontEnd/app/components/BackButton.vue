<template>
    <UButton
        variant="soft"
        class="back-button flex items-center justify-center text-[20px] font-normal px-2 py-2 text-gray-700 bg-white 
            hover:bg-white active:bg-white rounded-md transition-colors duration-200"
        :style="{ minWidth: '50px' }"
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
