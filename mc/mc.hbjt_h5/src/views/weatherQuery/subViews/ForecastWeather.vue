<!--
 * @Author: phil
 * @Date: 2025-06-12 19:44:51
-->
<template>
	<div class="forecast-weather">
		<div class="weather-list" @scroll="handleWeatherScroll" ref="weatherRef">
			<div
				class="weather-item"
				v-for="(weatherItem, index) in dataList"
				:key="weatherItem.adcode"
			>
				<span>{{ showWeekStr(weatherItem, index) }}</span>
				<span>{{ showDateStr(weatherItem.date) }}</span>
				<div class="img-wrapper flexCenter">
					<img :src="weatherMap[showDayInfo(weatherItem).weather].url" alt="" />
				</div>
				<span>{{ showDayInfo(weatherItem).temperature }}℃</span>
			</div>
		</div>
		<div class="echart-wrapper" ref="echartRef" @scroll="handleEchartScroll">
			<div id="main"></div>
		</div>
	</div>
</template>

<script>
import { defineComponent, computed, watch, ref } from 'vue';
import * as echarts from 'echarts';
import { weatherMap } from '@/utils/weatherMap';

export default defineComponent({
	name: 'ComponentName',
	props: {
		dataList: {
			type: Array,
			default: () => []
		}
	},
	setup(props) {
		const echartRef = ref(null);
		const weatherRef = ref(null);
		const showDayInfo = computed(() => {
			return (item) => item.day || {};
		});

		const showWeekStr = computed(() => {
			return (item, index) => {
				if (index === 0) return '今天';
				if (index === 1) return '明天';
				return item.week.replace('星期', '周');
			};
		});

		const showDateStr = computed(() => {
			return (date) => {
				if (!date) return '';
				return date.slice(5).replace(/-/g, '/');
			};
		});

		const lowestList = computed(() => {
			return props.dataList.map((item) => item.night.temperature);
		});

		const highestList = computed(() => {
			return props.dataList.map((item) => item.day.temperature);
		});

		watch(
			() => props.dataList,
			(list) => {
				list.length && drawLine();
			}
		);

		const drawLine = () => {
			const chartDom = document.getElementById('main');
			const myChart = echarts.init(chartDom);

			const option = {
				color: ['#ED4F83', '#85BCF4'],
				grid: {
					left: '6%',
					top: '10%',
					right: '7%',
					bottom: '3%'
				},
				xAxis: [
					{
						type: 'category',
						boundaryGap: false,
						show: false
					}
				],
				yAxis: [
					{
						show: false,
						interval: 30
						// data: [10, 20, 30]
					}
				],
				series: [
					{
						name: '最低',
						type: 'line',
						stack: 'Weather',
						smooth: true,
						lineStyle: {
							width: 1
						},
						areaStyle: {
							opacity: 0.3,
							color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
								{
									offset: 0,
									color: '#F183A8'
								},
								{
									offset: 0.8,
									color: 'rgba(255,254,254,0)'
								}
							])
						},
						label: {
							show: true,
							position: 'top'
						},
						data: lowestList.value
					},
					{
						name: '最高',
						type: 'line',
						stack: 'Weather',
						smooth: true,
						lineStyle: {
							width: 1
						},
						areaStyle: {
							opacity: 0.3,
							color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
								{
									offset: 0,
									color: '#85BCF4'
								},
								{
									offset: 0.8,
									color: 'rgba(255,254,254,0)'
								}
							])
						},
						label: {
							show: true,
							position: 'top'
						},
						data: highestList.value
					}
				]
			};

			option && myChart.setOption(option);
		};

		const handleEchartScroll = (e) => {
			const target = e.target;
			weatherRef.value.scrollLeft = target.scrollLeft;
		};

		const handleWeatherScroll = (e) => {
			const target = e.target;
			echartRef.value.scrollLeft = target.scrollLeft;
		};

		return {
			echartRef,
			weatherRef,
			showDayInfo,
			weatherMap,
			showWeekStr,
			showDateStr,
			handleEchartScroll,
			handleWeatherScroll
		};
	}
});
</script>

<style lang="less" scoped>
.forecast-weather {
	height: 300px;
	.echart-wrapper {
		overflow-x: auto;
		-webkit-overflow-scrolling: touch;
		scrollbar-width: none;
		&::-webkit-scrollbar {
			display: none;
		}
		#main {
			height: 400px;
			width: 1120px;
		}
	}

	.weather-list {
		display: flex;
		flex-wrap: nowrap;
		overflow-x: auto;
		-webkit-overflow-scrolling: touch;
		scrollbar-width: none;
		&::-webkit-scrollbar {
			display: none;
		}
		margin-top: 60px;
		.weather-item {
			display: flex;
			flex-direction: column;
			align-items: center;
			padding: 40px 0;
			min-width: 140px;
			background-color: #f6f6f6;
			margin-right: 20px;
			border-radius: 70px;
			font-size: 26px;
			color: #626262;

			&:first-child {
				background: linear-gradient(0deg, #a5d2fe 0%, #84bcf4 100%);
				color: #fff;

				.img-wrapper {
					background-color: #fff;
				}
			}

			.img-wrapper {
				width: 76px;
				height: 76px;
				background-color: transparent;
				border-radius: 50%;
				margin: 8px 0;

				img {
					position: relative;
					width: 50px;
					height: 50px;
				}
			}
		}
	}
}
</style>
