<template>
	<div :class="['jd-title', showBefore ? 'before-jd-title' : '']">
		<render></render>
	</div>
</template>

<script setup lang="ts">
import { h, useSlots } from 'vue';
import { primaryColor } from '@u/const.ts';
defineOptions({
	name: 'jdTitle'
});
interface Props {
	title?: string;
	fontSize?: string;
	showBefore?: boolean; //文字前面的竖线
	beforeColor?: string;
}
const { title = '', fontSize = '18px', showBefore = true, beforeColor = primaryColor } = defineProps<Props>();
const slots = useSlots();
const render = () => {
	return h('div', {}, slots.default ? slots.default() : title);
};
</script>
<style lang="less" scoped>
.jd-title {
	font-size: v-bind(fontSize);
	display: flex;
	align-items: center;
	font-weight: 600;
}

.before-jd-title::before {
	content: '';
	margin-right: 16px;
	width: 4px;
	height: 22px;
	background: v-bind(beforeColor);
}
</style>
