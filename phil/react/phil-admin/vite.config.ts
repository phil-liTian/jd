import { defineConfig, loadEnv } from 'vite'
import { setupVitePlugins } from './build/plugins/index'
import { getBuildTime } from './build/config/time'
import { fileURLToPath } from 'url';

// https://vite.dev/config/
export default defineConfig(configEnv => {
  const viteEnv = loadEnv(configEnv.mode, process.cwd());

  const buildTime = getBuildTime();

  return {
    plugins: setupVitePlugins(viteEnv as any, buildTime),
    resolve: {
      alias: {
        '@': fileURLToPath(new URL('./src', import.meta.url)),
        '~': fileURLToPath(new URL('./', import.meta.url))
      }
    },
  }
})
