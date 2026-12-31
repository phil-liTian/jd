<!--
 * @Author: phil
 * @Date: 2025-07-09 17:25:59
-->

<template>
	<!-- <DemoComponent v-if="isDemo" /> -->
	<LayoutComponent>
		<div ref="subappViewport" id="subapp-viewport" />
			<!-- <el-empty :description="desc"></el-empty> -->
		<!-- </div> -->
	</LayoutComponent>
</template>

<script setup lang="ts">
// import { ElEmpty } from 'element-plus';
import LayoutComponent from '@/layout/index.vue';
import { computed, onMounted, ref } from 'vue';
// import DemoComponent from '@c/demo/index.vue';

// const isDemo = computed(() => {
// 	return location.href.includes('/jdDemo') && import.meta.env.VITE_MODE === 'development';
// });

const subappViewport = ref();

const isProd = computed(() => {
	return import.meta.env.VITE_MODE === 'production';
});

onMounted(() => {
	if (isProd.value) {
		const appRef = subappViewport.value;
		Array.from(appRef.children).forEach((item) => {
			console.log('item', item);
		});
	}
});

// const desc = '当前路由未匹配到任何微应用';

// const propOptions = {
// 	baseUrl: 'https://mp-t.mallcoo.cn',
// 	imgPath: 'https://i1-t.mallcoo.cn',
// 	menuApi: 'https://mp-t.mallcoo.cn',
// 	passwordUrl: 'https://mp-t.mallcoo.cn/a/pmsn'
// };
</script>

<style scoped>
#subapp-viewport {
	height: 100vh;
	.jd-empty {
		padding-top: 220px;
		margin-right: 50%;
		transform: translateX(30%);
	}
}
</style>
