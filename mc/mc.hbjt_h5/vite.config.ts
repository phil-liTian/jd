/*
 * @Author: phil
 * @Date: 2025-05-06 10:33:51
 */
import { defineConfig, type UserConfig, mergeConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import { resolve } from 'path';
import postcsspxtoviewport8plugin from 'postcss-px-to-viewport-8-plugin';
import vueJsx from '@vitejs/plugin-vue-jsx';
import AutoImport from 'unplugin-auto-import/vite';
import Components from 'unplugin-vue-components/vite';
const root = process.cwd(); // 获取当前工作目录

interface DefineConfig {
	overrides?: UserConfig;
}

const defineApplicationConfig = (defineConfigs: DefineConfig = {}) => {
	const { overrides } = defineConfigs;
	return defineConfig(({ mode }) => {
		const applicationConfig = {
			plugins: [
				vue(),
				vueJsx(),
				AutoImport({
					imports: ['vue', 'vue-router', 'pinia'],
					dirs: [
						'src/views/aichat/api/**',
						'src/store/**',
						'src/views/aichat/utils/**'
					],
					resolvers: [],
					dts: 'src/auto-import.d.ts'
				}),
				Components({
					dirs: ['src/components', 'src/views/aichat/components'], // 路径
					dts: 'src/components.d.ts' // 路径
				})
			],
			base: './', // 这里是基础路径
			resolve: {
				// 这里是编译选项
				alias: {
					'@': resolve(root, 'src'),
					'@c': resolve(root, 'src/components'),
					'@v': resolve(root, 'src/views'),
					'@r': resolve(root, 'src/router'),
					'@s': resolve(root, 'src/store'),
					'@u': resolve(root, 'src/utils'),
					'@a': resolve(root, 'src/api'),
					'@h': resolve(root, 'src/hooks'),
					'#': resolve(root, 'src/types'),
					'@hbjt/http': resolve(root, 'packages/http'),
					'@hbjt/utils': resolve(root, 'packages/utils')
				}
			},
			css: {
				postcss: {
					plugins: [
						postcsspxtoviewport8plugin({
							unitToConvert: 'px',
							viewportWidth: 750, // 视窗的宽度，对应的是我们设计稿的宽度，一般是750
							unitPrecision: 5, // 单位转换后保留的精度
							propList: ['*'], // 能转化为vw的属性列表
							viewportUnit: 'vw', // 希望使用的视口单位
							fontViewportUnit: 'vw', // 字体使用的视口单位
							selectorBlackList: [], // 需要忽略的CSS选择器，不会转为视口单位，使用原有的px等单位。
							minPixelValue: 1, // 设置最小的转换数值，如果为1的话，只有大于1的值会被转换
							mediaQuery: true, // 媒体查询里的单位是否需要转换单位
							replace: true, //  是否直接更换属性值，而不添加备用属性
							// exclude: [/node_modules\/ant-design-vue/], // 忽略某些文件夹下的文件或特定文件，例如 'node_modules' 下的文件
							include: [], // 如果设置了include，那将只有匹配到的文件才会被转换
							landscape: false, // 是否添加根据 landscapeWidth 生成的媒体查询条件 @media (orientation: landscape)
							landscapeUnit: 'vw', // 横屏时使用的单位
							landscapeWidth: 1024 // 横屏时使用的视口宽度
						})
					]
				}
			}
		};

		const mergedConfig = mergeConfig(applicationConfig, {
			base: '/a/hbci/',
			server: {
				open: true,
				host: true,
				// host: 'test.m-t.mallcoo.cn',
				proxy: {
					// 把/apis前缀的请求代理到目标服务器
					'/tlbs': {
						target: 'https://apis.map.qq.com', // 后端API地址
						changeOrigin: true,
						rewrite: (path: string) => path.replace(/^\/tlbs/, '')
					},
					'/api': {
						target: `https://m.chudy.cn`,
						secure: false,
						changeOrigin: true //支持跨域
					},
					'/a/hbci/api': {
						target: 'https://m-t.mallcoo.cn/api/hbci',
						changeOrigin: true,
						rewrite: (path: string) => path.replace(/^\/hbcia\/hbci\/api/, '')
					},
					'/api/dify': {
						target: 'https://m-t.mallcoo.cn',
						changeOrigin: true
					}
				}
			},

			esbuild: {
				drop: mode === 'production' ? ['console', 'debugger'] : []
			},

			build: {
				// 启用/禁用对Gzip压缩后的文件大小的报告。对于较大的输出文件，压缩过程可能较慢，因此对于大型项目，禁用此功能可能会提高构建性能。
				reportCompressedSize: false,
				chunkSizeWarningLimit: 1500,
				rollupOptions: {
					// 限制在读取模块或写入块时并行打开的文件数量。
					maxParallelFileOps: 3
				}
			}
		});
		return mergeConfig(mergedConfig, overrides || {});
	});
};

export default defineApplicationConfig();
