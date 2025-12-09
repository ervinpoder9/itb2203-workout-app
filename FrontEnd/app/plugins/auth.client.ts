export default defineNuxtPlugin(() => {
  const api = $fetch.create({
    baseURL: "https://gym.662032419283.dkr.ecr.eu-north-1.amazonaws.com/gym/back.tautar.ee",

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
