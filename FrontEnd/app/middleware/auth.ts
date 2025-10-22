import { defineNuxtRouteMiddleware, navigateTo } from '#imports'
import type { RouteLocationNormalizedLoaded } from 'vue-router'

export default defineNuxtRouteMiddleware((to: RouteLocationNormalizedLoaded) => {
  const publicPages = ['/login', '/register']

  if (import.meta.client) {
    const token = localStorage.getItem('token')

    if (!token && !publicPages.includes(to.path)) {
      return navigateTo('/login')
    }
  }
})
