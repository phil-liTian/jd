/*
 * @Author: phil
 * @Date: 2025-08-07 11:20:37
 */
import path from 'path';
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import vueJsx from '@vitejs/plugin-vue-jsx';
import { viteMockServe } from 'vite-plugin-mock';
const root = process.cwd();
export default defineConfig({
	plugins: [
		vue(),
		vueJsx(),
		viteMockServe({
			mockPath: 'mock',
			enable: process.env.NODE_ENV === 'development'
		})
	],
	server: {
		open: true,
		host: 'mallcoo.jd.com',
		proxy: {
			'^/pmsOrder': {
				target: 'http://mallcoo-test.jd.com/api/', // 后端服务实际地址
				// target: 'http://11.183.85.232:8080', // 后端服务实际地址
				changeOrigin: true // 开启代理
			}
		}
	},
	resolve: {
		alias: {
			'@': path.resolve(root, './src'),
			'@#': path.resolve(root, './src/types'),
			'@c': path.resolve(root, './src/components'),
			'@v': path.resolve(root, './src/views'),
			'@h': path.resolve(root, './src/hooks'),
			'@r': path.resolve(root, './src/router'),
			'@u': path.resolve(root, './src/utils'),
			'@s': path.resolve(root, './src/store'),
			'@a': path.resolve(root, './src/apis')
		}
	}
});
