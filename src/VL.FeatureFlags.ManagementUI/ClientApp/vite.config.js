import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import vuetify from 'vite-plugin-vuetify'

export default defineConfig({
  plugins: [
    vue(),
    // Vuetify auto-imports components and styles
    vuetify({ autoImport: true }),
  ],
  build: {
    // Output compiled SPA to ../wwwroot so ASP.NET Core serves it directly
    outDir: '../wwwroot',
    emptyOutDir: true,
  },
  server: {
    port: 5173,
    proxy: {
      // In development, proxy /api to the ASP.NET Core backend
      '/api': {
        target: 'http://localhost:5250',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})
