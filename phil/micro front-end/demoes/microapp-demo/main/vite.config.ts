/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    cors: true,
    headers: {
      'Access-Control-Allow-Origin': '*',
    }
  },
  // chainWebpack: config => {
  //   // config.resolve.alias.set("@micro-zoe/micro-app", path.join(__dirname, '../../../micro-app/lib/index.esm.js'))

  //   config.module
  //   .rule('vue')
  //   .use('vue-loader')
  //   .tap(options => {
  //     options.compilerOptions = {
  //       ...(options.compilerOptions || {}),
  //       isCustomElement: (tag) => /^micro-app/.test(tag),
  //     };
  //     return options
  //   })
  // },
})
