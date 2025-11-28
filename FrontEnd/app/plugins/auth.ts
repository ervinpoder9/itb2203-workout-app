export default defineNuxtPlugin(() => {
  const api = $fetch.create({
    baseURL: "http://localhost:5055",

    onRequest({ options }) {
      if (typeof window === "undefined") return

      const token = localStorage.getItem("token")
      if (!token) return
      const headers = new Headers(options.headers || {})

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
