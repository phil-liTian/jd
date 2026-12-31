<template>
	<div class="jd-price">{{ fuhao }}{{ formatPrice }}</div>
</template>
<script setup lang="ts">
import { computed } from 'vue';

defineOptions({
	name: 'jdPrice'
});
interface Props {
	num?: number | string;
	fuhao?: string;
	color?: string;
	size?: string;
	blod?: string;
}
const { num = 0, fuhao = '￥', color = '#E2261C', size = '14', blod = '400' } = defineProps<Props>();

const formatPrice = computed(() => {
	const reg = /^-?\d*\.?\d+$/;
	const val = num + '';
	if (!reg.test(val)) return num;
	const count = Number(num);
	return count.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',');
});
</script>
<style lang="less" scoped>
.jd-price {
	font-size: v-bind(size);
	color: v-bind(color);
	font-weight: v-bind(blod);
}
</style>
