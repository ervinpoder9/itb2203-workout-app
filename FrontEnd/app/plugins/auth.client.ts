export default defineNuxtPlugin(() => {
  const api = $fetch.create({
    baseURL: "https://api.gym.itb2203.tautar.ee", //http://localhost:5055 voi "https://api.gym.itb2203.tautar.ee"

    onRequest({ options }) {
      const token = localStorage.getItem("token")
      if (!token) return

      if (options.headers instanceof Headers) {
        options.headers.set("Authorization", "Bearer " + token)
        return
      }

      const h = new Headers(options.headers as HeadersInit)
      h.set("Authorization", "Bearer " + token)
      options.headers = h
    }
  })

  return {
    provide: { api }
  }
})
