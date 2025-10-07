export default defineNuxtConfig({
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },

  modules: [
    '@nuxt/content',
    '@nuxt/eslint',
    '@nuxt/image',
    '@nuxt/scripts',
    '@nuxt/test-utils',
    '@nuxt/ui',
    '@pinia/nuxt'
  ],
    imports: { dirs: ["types/*.ts", "stores/*.ts"] },
  css: ["~/assets/css/main.css"],
  content: {
    experimental: {
      sqliteConnector: 'native'
    }
  }
})
