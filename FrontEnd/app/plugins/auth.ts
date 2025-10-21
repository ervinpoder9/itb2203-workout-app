import type { NitroFetchOptions } from 'nitropack'

export default defineNuxtPlugin(() => {
  return {
    provide: {
      apiFetch: (url: string, options: NitroFetchOptions<string> = {}) => {
        const token = localStorage.getItem('token')
        if (token) {
          options.headers = {
            ...(options.headers || {}),
            Authorization: `Bearer ${token}`
          }
        }
        return $fetch(url, options)
      }
    }
  }
})