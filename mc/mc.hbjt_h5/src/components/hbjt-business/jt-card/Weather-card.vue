<!--
 * @Author: phil
 * @Date: 2025-05-15 16:11:29
-->
<template>
	<div class="weather-card">
		<div class="weather-card-left">
			<div class="icon-view flexCenter">
				<img :src="weatherMap[item.weather]?.url" alt="" />
			</div>
			<div class="middle">
				<span>{{ item.district || item.city }}</span>
				<span>{{ item.weather }}</span>
			</div>
		</div>
		<span class="temperature">{{ item.temperature }}℃</span>
	</div>
</template>

<script setup>
import { weatherMap } from '@u/weatherMap';
defineOptions({
	name: 'WeatherCard'
});

defineProps({
	item: {
		type: Object,
		default: () => ({})
	}
});
</script>

<style scoped lang="less">
.weather-card {
	display: flex;
	align-items: center;
	justify-content: space-between;
	height: 144px;
	background-color: #fff;
	padding-right: 28px;
	font-weight: 500;
	color: #191919;
	&-left {
		display: flex;
		.icon-view {
			width: 96px;
			height: 96px;
			background-color: #f7f7f7;
			border-radius: 10px;

			img {
				width: 72px;
				height: 72px;
			}
		}
		> .middle {
			display: flex;
			flex-direction: column;
			justify-content: space-around;
			margin-left: 24px;
			font-size: 30px;
			> span {
				&:last-child {
					font-weight: 400;
					font-size: 26px;
					color: #6b6b6b;
				}
			}
		}
	}
	.temperature {
		font-weight: 500;
		font-size: 32px;
	}
}
</style>
