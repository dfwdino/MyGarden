import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import { fileURLToPath } from 'url';
import path from 'path';

// __dirname equivalent in ESM
const __dirname = path.dirname(fileURLToPath(import.meta.url));

export default defineConfig({
  // Root is this folder (wwwroot/react-app), so index.html is found here
  root: __dirname,
  plugins: [react()],
  build: {
    // Output to wwwroot/react-dist so Blazor can serve the built assets
    outDir: path.resolve(__dirname, '../react-dist'),
    emptyOutDir: true,
  },
  server: {
    port: 5174,
  },
});
