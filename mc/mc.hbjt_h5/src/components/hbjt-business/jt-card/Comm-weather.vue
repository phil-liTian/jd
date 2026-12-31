<!--
 * @Author: phil
 * @Date: 2025-05-15 15:42:58
-->
<template>
	<div class="comm-weather">
		<img
			v-if="weatherMap[item.weather]"
			:src="weatherMap[item.weather].url"
			alt=""
		/>
		<span v-if="item.weather">{{ item.weather }}・{{ item.temperature }}℃</span>
	</div>
</template>

<script setup>
import { weatherMap } from '@/utils/weatherMap';

defineOptions({ name: 'CommWeather' });
defineProps({
	item: {
		type: Object,
		default: () => ({})
	}
});
</script>

<style scoped lang="less">
.comm-weather {
	display: flex;
	align-items: center;
	font-size: 26px;
	color: #6b6b6b;

	img {
		width: 40px;
		height: 40px;
		margin-right: 13px;
	}
}
</style>
