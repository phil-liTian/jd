<template>
	<div class="jt-weather-card">
		<div class="jt-weather-card-title">
			<jt-title size="middle">{{ weather.district || weather.city }}</jt-title>
			<span class="more" @click.stop="toMorePage">更多></span>
		</div>

		<div class="jt-weather-card-content">
			<div class="jt-weather-item">
				<div
					class="weather-item"
					v-for="(item, index) in weather.infos"
					:key="item.date"
				>
					<span :class="['title', index === 0 ? 'is-today' : '']">{{
						index === 0 ? '今天' : '明天'
					}}</span>
					<div class="weather">
						<img :src="weatherMap[item.weather].url" alt="" />
						<div>
							<span class="deg">{{ item.temperature }}℃</span>
							<span class="deg-range"
								>{{ item.weather }} {{ item.temperatureRange }}℃</span
							>
						</div>
					</div>
					<div class="env-view">
						<div>
							<img
								src="https://i1.mallcoo.cn/sp_mall/8e08k4db-1080-42c3-a98c-bc1d398df566.png"
								alt=""
							/>
							湿度{{ item.humidity }}%
						</div>
						<div>
							<img
								src="https://i1.mallcoo.cn/sp_mall/8a06kb01-68ec-4675-9147-0e51b79527e4.png"
								alt=""
							/>
							<div class="direction text-ellipsis">
								{{ item.windDirection }} {{ item.windPower }}
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import { useGo } from '@h/web/usePage';
import { weatherMap } from '@/utils/weatherMap';
defineOptions({ name: 'JtWeatherCard' });
const props = defineProps({
	weather: {
		type: Object,
		default: () => ({})
	},
	adCode: {
		type: String,
		default: ''
	}
});

const { go } = useGo();
const toMorePage = () => {
	const { adcode, district, city } = props.weather;
	go({
		name: 'weatherMore',
		query: { adcode, district: district || city, _adCode: props.adCode }
	});
};
</script>

<style scoped lang="less">
.jt-weather-card {
	height: 282px;
	background-color: #fff;
	border-radius: 16px;
	margin: 16px 0;
	padding: 0 22px;

	&-title {
		display: flex;
		justify-content: space-between;
		align-items: center;
		height: 61px;
		border-bottom: 1px solid #f3f3f3;

		.more {
			font-size: 20px;
			color: #666666;
		}
	}

	&-content {
		.jt-weather-item {
			display: flex;

			.weather-item {
				display: flex;
				flex-direction: column;
				flex: 1;
				padding-top: 32px;

				&:first-child {
					position: relative;
					margin-right: 40px;
					&::after {
						content: '';
						position: absolute;
						right: -40px;
						top: 50%;
						transform: translateY(-50%);
						width: 4px;
						height: 60px;
						background-color: #e1e1e1;
					}
				}
				&:not(:first-child) {
					margin-left: 40px;
				}
				.title {
					margin-bottom: 10px;
					font-size: 24px;
					&.is-today {
						color: #1c58a2;
					}
				}
				.weather {
					display: flex;
					align-items: center;
					margin-bottom: 20px;
					img {
						width: 64px;
						height: 64px;
						margin-right: 16px;
					}
					> div {
						display: flex;
						flex-direction: column;

						.deg {
							font-size: 32px;
							font-weight: 500;
						}

						.deg-range {
							font-size: 20px;
						}
					}
				}
				.env-view {
					display: flex;
					justify-content: space-between;
					font-size: 20px;

					> div {
						display: flex;
						align-items: center;
						.direction {
							width: 120px;
							text-overflow: ellipsis;
						}
						img {
							width: 27px;
							height: 27px;
							margin-right: 8px;
						}
					}
				}
			}
		}
	}
}
</style>
