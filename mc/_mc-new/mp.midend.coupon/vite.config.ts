/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { defineConfig, loadEnv } from 'vite';
import VueRouter from 'unplugin-vue-router/vite';
import vue from '@vitejs/plugin-vue';
import federation from '@originjs/vite-plugin-federation';
import { viteMockServe } from 'vite-plugin-mock';
import AutoImport from 'unplugin-auto-import/vite';
import Components from 'unplugin-vue-components/vite';
import Icons from 'unplugin-icons/vite';
import IconsResolver from 'unplugin-icons/resolver';
import { ElementPlusResolver } from 'unplugin-vue-components/resolvers';
import basicSsl from '@vitejs/plugin-basic-ssl';
import type { Plugin } from 'vite';

// 内联 HTML 模板变量注入插件（替代 vite-plugin-html，无需额外安装）
function htmlInjectPlugin(vars: Record<string, string | number>): Plugin {
  return {
    name: 'html-inject',
    transformIndexHtml(html) {
      return html.replace(/<%=\s*(\w+)\s*%>/g, (_, key) => String(vars[key] ?? ''));
    },
  };
}

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  return {
    base: '/a/mpv-coupon',
    plugins: [
      basicSsl(),
      htmlInjectPlugin({
        jsversion: Date.now(),
        resUrl: env.VITE_mpres,
        icoUrl: env.VITE_pic + '/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico',
      }),
      VueRouter({
        routesFolder: [{ src: 'src/views', path: '' }],
        exclude: ['**/couponTemplate/VoucherForm.vue'],
        dts: true,
        importMode: 'async',
      }),
      vue(),
      // 自动引入：vue / vue-router 组合式 API + element-plus API（ElMessage 等）+ src/apis + src/utils 命名导出
      AutoImport({
        // Element Plus 命令式 API 需显式列入 imports：仅靠 ElementPlusResolver 会写入 dts，
        // 但不稳定同步到 eslintrc globals，导致 lint 报 ElMessage / ElMessageBox no-undef。
        imports: [
          'vue',
          'vue-router',
          {
            'element-plus': ['ElMessage', 'ElMessageBox'],
          },
        ],
        dirs: ['src/apis/**', 'src/utils/**'],
        dirsScanOptions: {
          // 递归扫描子目录，排除测试文件
          filePatterns: ['**/*.{ts,tsx}'],
          fileFilter: file =>
            !/[\\/]__tests__[\\/]/.test(file) && !/\.spec\./.test(file) && !/\.test\./.test(file),
        },
        resolvers: [ElementPlusResolver({ importStyle: false })],
        dts: 'src/types/auto-imports.d.ts',
        // 模板中使用自动引入的标识符（如 :background="DEFAULT_PAGINATION.background"）时，
        // 默认 SFC 编译会输出 _ctx.X 而 AutoImport 为 enforce:post，不会将其暴露为 setup 绑定，
        // 导致运行时读取 _ctx.X 报 undefined。开启 vueTemplate 后，模板内引用会被改写为
        // (X in _ctx ? _ctx.X : unref(X)) 并注入对应 import，从而正确解析。
        vueTemplate: true,
        // 生成 ESLint 全局变量声明，避免 no-undef 误报自动引入的标识符
        eslintrc: {
          enabled: true,
          filepath: './.eslintrc-auto-import.json',
        },
      }),
      // 自动注册组件：element-plus 组件 + unplugin-icons（<i-ep-xxx />）+ src/components 本地组件
      Components({
        dirs: ['src/components'],
        resolvers: [ElementPlusResolver({ importStyle: false }), IconsResolver({ prefix: 'i' })],
        dts: 'src/types/components.d.ts',
      }),
      Icons({ compiler: 'vue3' }),
      viteMockServe({
        mockPath: 'mock',
        enable: false,
      }),
      federation({
        name: 'meta-app',
        remotes: {
          // 开发走 Vite 同源代理，避免跨域加载 remoteEntry 导致白屏
          // 生产仍指向基座绝对地址
          remoteApp:
            mode === 'development'
              ? '/a/base/js/remoteEntry.js'
              : `${env.VITE_local}/a/base/js/remoteEntry.js`,
        },
        shared: {
          // consumer 侧必须 generate: true（默认），才会生成本地 fallback chunk 并注册进
          // moduleMap（带 import 字段）。否则 getSharedFromLocal 拿不到本地回退，
          // 远端共享版本未就绪时报 'consumer config import=false,so cant use callback
          // shared module'，进而导致 element-plus 解构 vue 的 warn 失败。
          // singleton 由 provider（crm.base）侧声明，运行时只保留单例。
          vue: {
            import: true,
            modulePreload: true,
          },
          'element-plus': {
            import: true,
            modulePreload: true,
          },
        },
      }),
    ],
    server: {
      host: 'f.mp-midend-t.mallcoo.net',
      open: true,
      port: 8888,
      proxy: {
        '/a/base': {
          // target: 'http://localhost:4173',
          target: env.VITE_local,
          changeOrigin: true,
          secure: false,
        },
        '/api/pmsn': {
          target: env.VITE_local,
          changeOrigin: true,
          secure: false,
        },
        '/api/mpv-coupon': {
          target: 'http://localhost:8080',
          changeOrigin: true,
          rewrite(path) {
            return path.replace(/^\/api\/mpv-coupon/, '');
          },
        },
      },
    },
    resolve: {
      alias: {
        '@': '/src',
        '@r': '/src/router',
        '@s': '/src/store',
        '@a': '/src/apis',
      },
    },
  };
});
