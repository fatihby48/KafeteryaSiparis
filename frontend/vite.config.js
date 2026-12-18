import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Geliştirmede /api istekleri ASP.NET Core API'ye yönlendirilir; tarayıcı tek kökenle konuşur.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5174,
    strictPort: true,
    proxy: {
      '/api': process.env.API_HEDEF ?? 'http://localhost:5080',
    },
  },
})
