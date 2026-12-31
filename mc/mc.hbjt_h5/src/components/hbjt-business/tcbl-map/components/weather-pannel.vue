<!--
 * @Author: phil
 * @Date: 2025-06-11 11:19:56
-->
<template>
	<div
		:class="['weather-pannel', isFull ? 'full' : '']"
		@click="isFull = !isFull"
	>
		<span class="center-line"></span>
		<jt-btn isround>附近气象</jt-btn>
		<div class="weather-tabs">
			<div
				:class="[
					'weather-tab-item',
					activeCode === 'bad' && weather.code === 'bad' ? 'is-bad' : '',
					activeCode === weather.code ? 'active' : ''
				]"
				@click.stop="handleChange(weather.code)"
				v-for="weather in showWeatherTabList"
				:key="weather.code"
			>
				{{ weather.name }}
			</div>
		</div>
		<div :class="['weather-wrapper', activeCode === 'bad' ? 'is-bad' : '']">
			<jt-weather-card
				v-for="weatherItem in showDataList"
				:key="weatherItem.adCode"
				:ad-code="adCode"
				:weather="weatherItem"
			/>
		</div>
	</div>
</template>

<script setup>
import { computed, ref, watch } from 'vue';
import { weatherTabList } from '../data.config';
import JtWeatherCard from '../../jt-weather-card/index.vue';
import { weatherMap } from '@/utils/weatherMap';

const props = defineProps({
	dataList: {
		type: Array,
		default: () => []
	},
	adCode: {
		type: String,
		default: ''
	}
});

// const showWeatherTabList = ref(weatherTabList);
let allDataList = computed(() => props.dataList);
const isFull = ref(false);
const activeCode = ref('all');

const showDataList = ref([]);
watch(
	() => props.dataList,
	(newVal) => {
		if (!newVal || !newVal.length) return;
		showDataList.value = JSON.parse(JSON.stringify(newVal));
	},
	{
		immediate: true
	}
);

const showWeatherTabList = computed(() => {
	let weatherTypeSet = new Set();
	allDataList.value.forEach((item) => {
		weatherTypeSet.add(weatherMap[item._weather].type);
	});

	return weatherTabList.filter((item) => {
		return weatherTypeSet.has(item.code) || item.code === 'all';
	});
});

const handleChange = (code) => {
	if (code === 'bad') {
		showDataList.value = allDataList.value.filter((item) => {
			return weatherMap[item._weather].isBad;
		});
	} else {
		showDataList.value = allDataList.value.filter((item) => {
			return code === 'all' || code === weatherMap[item._weather].type;
		});
	}

	activeCode.value = code;
};
</script>

<style scoped lang="less">
.badBackground(@height) {
	&.is-bad {
		&::after {
			content: '';
			position: fixed;
			left: 0px;
			right: 0px;
			bottom: 0;
			// top: @top;
			height: @height;
			width: 100vw;
			z-index: -1;
			background: linear-gradient(0deg, #fde6e6 1%, #ffffff 100%);
		}
	}
}

.weather-pannel {
	position: absolute;
	z-index: 1002;
	bottom: 0;
	width: 100vw;
	height: 500px;
	transition: height 0.2s;
	border-radius: 16px 16px 0 0;
	background-color: #fafbfb;
	padding: 42px 30px;

	&.full {
		height: 100vh;

		.weather-wrapper {
			.badBackground(80%);
		}
	}

	.weather-tabs {
		display: flex;
		margin-top: 20px;
		overflow-x: auto;
		.weather-tab-item {
			height: 40rpx;
			min-width: 128px;
			background-color: #edeeee;
			padding: 8px 16px;
			margin-right: 12px;
			color: #6b6b6b;
			font-size: 24px;
			border-radius: 40px;
			text-align: center;

			&.active {
				background-color: #e3eaf2;
				color: #1c58a2;
				&.is-bad {
					background-color: #fff3ef;
					color: #ff1d28;
				}
			}
		}
	}

	.center-line {
		position: absolute;
		top: 16px;
		left: 50%;
		display: inline-block;
		width: 96px;
		height: 10px;
		background-color: #d8d8d8;
		border-radius: 10px;
		transform: translateX(-50%);
	}

	.jt-btn {
		width: 100%;
	}

	.weather-wrapper {
		position: relative;
		height: calc(100% - 100px);
		overflow-y: auto;

		.badBackground(150px);
	}
}
</style>
