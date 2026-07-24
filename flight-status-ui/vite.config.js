import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [plugin()],
    server: {
        port: 59529,
        proxy: {
            '/flights': {
                target: 'https://localhost:7264',
                changeOrigin: true,
                secure: false,
            },
        },
    }
})
