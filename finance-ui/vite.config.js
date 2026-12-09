import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
const API_TARGET = 'https://localhost:7118';

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: API_TARGET,
        changeOrigin: true,
        secure: false,
      },
    },
  },
});