import { defineNuxtRouteMiddleware, navigateTo } from '#imports'
import type { RouteLocationNormalizedLoaded } from 'vue-router'

export default defineNuxtRouteMiddleware((to: RouteLocationNormalizedLoaded) => {
  const publicPages = ['/']

  if (import.meta.client) {
    const token = localStorage.getItem('token')

    if (!token && !publicPages.includes(to.path)) {
      return navigateTo('/dashboard')
    }

    if (token && to.path === '/') {
      return navigateTo('/dashboard')
    }
  }
})
