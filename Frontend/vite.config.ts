import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import { fileURLToPath, URL } from 'node:url';

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'https://silver-bassoon-q7494qwjggqrc9jr4-5020.app.github.dev',
        changeOrigin: true,
        secure: false,
      },
      '/hubs': {
        target: 'https://silver-bassoon-q7494qwjggqrc9jr4-5020.app.github.dev',
        changeOrigin: true,
        secure: false,
        ws: true,
      },
    },
  },
  build: {
    rollupOptions: {
      output: {
        manualChunks(id) {
          if (id.includes('node_modules/react') || id.includes('node_modules/react-dom') || id.includes('node_modules/react-router-dom')) {
            return 'vendor';
          }
          if (id.includes('node_modules/@microsoft/signalr')) {
            return 'signalr';
          }
        },
      },
    },
  },
});