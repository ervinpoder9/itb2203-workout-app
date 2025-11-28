export default defineNuxtPlugin(() => {
  const api = $fetch.create({
    baseURL: "http://localhost:5055",

    onRequest({ options }) {
      const token = localStorage.getItem("token")
      if (!token) return

      const headers = new Headers(options.headers as HeadersInit)
      headers.set("Authorization", `Bearer ${token}`)
      options.headers = headers
    }
  })

  return {
    provide: {
      api
    }
  }
})
