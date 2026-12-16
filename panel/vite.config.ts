import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

// En desarrollo, Vite en http://localhost:5173 y la API .NET en https://localhost:5001.
// secure: false porque la API usa el certificado de desarrollo de .NET.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: { '/api': { target: 'https://localhost:5001', changeOrigin: true, secure: false } },
  },
  test: { environment: 'jsdom', globals: true },
})
