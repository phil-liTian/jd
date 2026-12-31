/*
 * @Author: phil
 * @Date: 2025-07-09 17:25:59
 */
import path from 'path';
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import { qiankun } from 'vite-plugin-jd-qiankun';
// import federation from '@originjs/vite-plugin-federation';
import vueJsx from '@vitejs/plugin-vue-jsx';

const root = process.cwd();

export default defineConfig({
	base: '/a/basic/',
	plugins: [
		vue(),
		vueJsx(),
		qiankun('jd-main-app')
		// federation({
		// 	filename: 'remoteEntry.js',
		// 	exposes: {
		// 		'./JDForm': './src/components/jd-base/jd-form/index.vue'
		// 	},
		// 	shared: ['vue']
		// })
	],
	css: {
		preprocessorOptions: {
			scss: {
				silenceDeprecations: ['legacy-js-api'],
				additionalData: `@use "${path.resolve(__dirname, 'src/styles/var.scss')}" as *; @use "${path.resolve(__dirname, 'src/styles/element/index.scss')}" as *;`
				// implementation: require('sass') // 可选：指定 Sass 实现
			}
		}
	},
	build: {
		target: 'es2022' // 支持顶级await
	},
	server: {
		host: 'f.mp-t.mallcoo.cn',
		port: 9988,
		open: true,
		proxy: {
			'^/api': {
				target: 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
				changeOrigin: true // 开启代理
			},
			'^/authapi': {
				target: 'https://mp-t.mallcoo.cn/',
				// target: 'https://mp-t.mallcoo.cn/api/pmsn/',
				rewrite: (path) => path.replace(/^\/authapi/, '/api'), //marketing
				// rewrite: (path) => path.replace(/^\/authapi/, ''),
				changeOrigin: true
			},
			'^/hbciapi': {
				target: 'https://mp-t.mallcoo.cn/', // 后端服务实际地址
				changeOrigin: true // 开启代理
			},
			'^/tlbs': {
				target: 'https://apis.map.qq.com', // 后端服务实际地址
				changeOrigin: true, // 开启代理
				rewrite: (path) => path.replace(/^\/tlbs/, '')
			},
			'^/mpapi': {
				target: 'https://mp-t.mallcoo.cn/api/home/',
				rewrite: (path) => path.replace(/^\/mpapi/, ''),
				changeOrigin: true
			},
			'^/pmsnapi': {
				target: 'https://mp-t.mallcoo.cn/api/pmsn/',
				rewrite: (path) => path.replace(/^\/pmsnapi/, ''),
				changeOrigin: true
			},
			'^/sampleapi': {
				target: 'https://mp-t.mallcoo.cn/',
				rewrite: (path) => path.replace(/^\/sampleapi/, ''),
				changeOrigin: true
			},
			'^/funapi': {
				target: 'https://mp-t.mallcoo.cn/api/fun',
				changeOrigin: true,
				rewrite: (path) => path.replace(/^\/funapi/, '')
			},

			'^/pmsapi': {
				target: 'https://mp-t.mallcoo.cn/api/pms',
				rewrite: (path) => path.replace(/^\/pmsapi/, ''),
				changeOrigin: true
			},
			'^/messageapi': {
				target: 'https://mp-t.mallcoo.cn/',
				rewrite: (path) => path.replace(/^\/messageapi/, ''),
				changeOrigin: true
			},
			'^/request': {
				target: 'https://mp-t.mallcoo.cn/api/cougethub',
				changeOrigin: true,
				// pathRewrite: { '^/request': '' }
				rewrite: (path) => path.replace(/^\/request/, '')
			},
			// '^/api2/': {
			// 	target: 'https://mp-t.mallcoo.cn/',
			// 	changeOrigin: true,
			// 	rewrite: (path) => path.replace(/^\/api2/, '/api')
			// }
			"^/riskapi": {
        target: 'https://crm.mp-t.mallcoo.cn/api/crmrisk3',
        changeOrigin: true,
				rewrite: (path) => path.replace(/^\/riskapi/, '')
      },
			"^/crmapi": {
        target: 'https://crm.mp-t.mallcoo.cn/api/crm3',
        changeOrigin: true,
				rewrite: (path) => path.replace(/^\/crmapi/, '')
      },
			"^/openapi": {
        target: 'http://open2.api.mp-t.mallcoo.cn:8080',
        // pathRewrite: { "^/openapi": "" },
				rewrite: (path) => path.replace(/^\/openapi/, ''),
        changeOrigin: true,
      },
		}
	},
	resolve: {
		alias: {
			'@': path.resolve(root, './src'),
			'@#': path.resolve(root, './src/types'),
			'@c': path.resolve(root, './src/components'),
			'@u': path.resolve(root, './src/utils'),
			'@s': path.resolve(root, './src/store'),
			'@a': path.resolve(root, './src/apis'),
			'@h': path.resolve(root, './src/hooks'),
			'@jd/http': path.resolve(root, './packages/http'),
			'@jd/utils': path.resolve(root, './packages/utils')
		}
	}
});
