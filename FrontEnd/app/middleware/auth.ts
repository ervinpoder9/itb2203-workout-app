export default defineNuxtRouteMiddleware((to) => {
  const publicPages = ['/']
  const token = import.meta.client ? localStorage.getItem('token') : null

  if (!token && !publicPages.includes(to.path)) {
    return navigateTo('/')
  }

  if (token && to.path === '/') {
    return navigateTo('/dashboard')
  }
})
