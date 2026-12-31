<!--
 * @Author: phil
 * @Date: 2025-05-15 15:35:21
-->
<template>
	<div class="tollbooth-card">
		<div class="tollbooth-card-right">
			<span class="title">{{ item.serviceAreaName }}</span>
			<comm-weather :item="item" />
		</div>
	</div>
</template>

<script setup>
import CommWeather from './Comm-weather.vue';
defineProps({
	item: {
		type: Object,
		default: () => ({})
	}
});
</script>

<style scoped lang="less">
.tollbooth-card {
	padding-bottom: 24px;

	&-right {
		margin-left: 24px;
		.title {
			font-size: 30px;
			font-weight: 500;
			margin-bottom: 4px;
		}

		.comm-weather {
			margin-top: 13px;
		}
	}
}
</style>
