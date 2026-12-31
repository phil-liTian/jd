<!--
 * @Author: phil
 * @Date: 2025-06-12 15:46:45
-->
<template>
	<div class="weather-more">
		<img class="bg-img" v-if="bgUrl" :src="bgUrl" alt="" />
		<div class="weather-more-wrapper">
			<div class="location">
				<img :src="imgUrlMap.location" alt="" />
				{{ district }}
			</div>

			<!-- 今日信息 -->
			<div class="today-info">
				<img :src="weatherMap[realtimeInfo.weather || '晴天'].url" alt="" />
				<div>
					<jt-title>今天</jt-title>
					<span>{{ showDateStr }}</span>
				</div>
			</div>
			<!-- 今日天气信息 -->
			<div class="today-weather-info">
				<div class="deg">
					<span class="num">{{ realtimeInfo.temperature }}</span>
					<div>
						<span>℃</span>
						<span>{{ realtimeInfo.weather }}</span>
					</div>
				</div>
				<div class="other-info">
					<div>
						<img :src="imgUrlMap.temperature" /> {{ showTempuratureStr }}
					</div>
					<div class="wind">
						<img :src="imgUrlMap.wind" />
						<div class="text-ellipsis">
							{{ realtimeInfo.windDirection }}
							{{ realtimeInfo.windPower }}
						</div>
					</div>
					<div>
						<img :src="imgUrlMap.humidity" />{{ realtimeInfo.humidity }}%
					</div>
				</div>
			</div>

			<!-- 未来七天 -->
			<jt-title>未来7天天气预报</jt-title>

			<forecast-weather-card :dataList="showForecaseList" />
		</div>
	</div>
</template>

<script setup>
import { defineOptions, ref, computed } from 'vue';
import { useRoute } from '@h/web/usePage';
import { useDateFormat } from '@h/shared/useDateFormat';
import { weatherMap } from '@/utils/weatherMap';
import { weatherBgMap, imgUrlMap } from '../data.config';
import weatherQuery from '@a/weatherQuery';
import ForecastWeatherCard from '../subViews/ForecastWeather.vue';
defineOptions({
	name: 'WeatherMore'
});
const weatherData = ref({});
const { getRouteQuery } = useRoute();
const { district, adcode } = getRouteQuery();

const bgUrl = computed(() => {
	return weatherBgMap[weatherMap[realtimeInfo.value.weather]?.type];
});

const realtimeInfo = computed(() => {
	const { realtime } = weatherData.value;
	const firstInfo = realtime ? realtime[0] : {};
	return Object.assign(firstInfo, firstInfo.infos);
});

const showDateStr = computed(() => {
	const { updateTime } = realtimeInfo.value;
	if (!updateTime) return '';

	return useDateFormat(updateTime, 'MM月DD日,dddd');
});

const showForecaseList = computed(() => {
	const { forecast } = weatherData.value;
	if (!forecast || !forecast.length) return [];
	const firstCastInfo = forecast[0];
	if (!firstCastInfo || !firstCastInfo.infos) return [];
	return firstCastInfo.infos;
});

// 天气范围
const showTempuratureStr = computed(() => {
	if (!showForecaseList.value?.length) return '';
	const { day, night } = showForecaseList.value[0];

	return `${night.temperature}℃ - ${day.temperature}℃`;
});

const fetchData = async () => {
	const res = await weatherQuery.requestGetCityWeather({
		adcode,
		forecastDays: 1
	});
	weatherData.value = res;
};

fetchData();
</script>

<style scoped lang="less">
.weather-more {
	.bg-img {
		width: 100%;
		height: 100%;
	}

	&-wrapper {
		position: absolute;
		top: 0;
		left: 0;
		width: 100%;
		height: 100%;
		overflow-y: auto;
		padding: 50px 20px;

		.location {
			display: flex;
			align-items: center;
			font-weight: 500;
			font-size: 34px;
			img {
				width: 26px;
				height: 34px;
				margin-right: 10px;
			}
		}

		.today-info {
			display: flex;
			align-items: center;
			justify-content: center;
			margin-top: 34px;
			> div {
				display: flex;
				flex-direction: column;
				.jt-title {
					margin-bottom: 20px;
					font-size: 40px;
				}

				> span {
					color: #666666;
					font-size: 24px;
				}
			}
		}

		.today-weather-info {
			margin-bottom: 110px;
			.deg {
				display: flex;
				justify-content: center;
				.num {
					font-size: 180px;
					font-weight: 400;
					margin-right: 20px;
				}
				> div {
					display: flex;
					flex-direction: column;
					justify-content: space-between;
					padding: 50px 0;
				}
			}

			.other-info {
				display: flex;
				justify-content: center;
				img {
					width: 24px;
					height: 24px;
					margin-right: 4px;
				}

				.wind {
					max-width: 200px;
				}

				> div {
					display: flex;
					align-items: center;
					margin-right: 40px;
					font-size: 28px;
				}
			}
		}
	}
}
</style>
