<!--
 * @Author: phil
 * @Date: 2025-05-15 10:48:47
-->
<template>
	<div class="service-card">
		<img class="main-img" :src="getMainPicture(item)" alt="" />
		<div class="service-card-right">
			<span class="title">{{ item.serviceAreaName }}</span>
			<div class="base-info">
				<jt-tag
					v-if="
						item.oilStationProvideOilNum || item.oilType || item.hasOilStation
					"
				>
					<jt-icon name="icon-jiayou" /> {{ item.oilStationProvideOilNum }}
					{{ item.oilType && '|' }} {{ item.oilType }}</jt-tag
				>
				<div class="right-service">
					<jt-icon name="icon-chongdian" size="xl" v-if="item.hasChargePile" />
					<jt-icon name="icon-shiwu" size="xl" v-if="item.hasCatering" />
					<jt-icon name="icon-zhusu" size="xl" v-if="item.hasGuestRoom" />
					<jt-icon name="icon-shangchao" size="xl" v-if="item.hasConvenienceStore" />
				</div>
			</div>
			<div class="flex">
				{{ item.highWaySimpleName }}
				<template v-if="source === 'pannel'">
					<span class="line">|</span>
					<comm-weather :item="item" />
				</template>

				<span
					class="distance"
					v-if="item.distance !== null && source === 'list'"
					><span class="line">|</span>距您 {{ item.distance }} km</span
				>
			</div>
		</div>
	</div>
</template>

<script setup>
import { computed } from 'vue';
import CommWeather from './Comm-weather.vue';
import { DEF_SMALL_EMPTY_IMG } from '@u/const';
defineProps({
	item: {
		type: Object,
		default: () => ({})
	},
	source: {
		type: String,
		default: 'pannel'
	}
});

const getMainPicture = computed(() => {
	return (item) => {
		if (!item?.mainPicture) return DEF_SMALL_EMPTY_IMG;

		const mainPictureList = item.mainPicture?.split(',') || [];
		const mainPicture =
			mainPictureList?.length > 1
				? mainPictureList.filter((v) => v.includes('fileid'))[0]
				: mainPictureList?.[0];

		return mainPicture || DEF_SMALL_EMPTY_IMG;
	};
});
</script>

<style scoped lang="less">
.service-card {
	display: flex;
	padding-bottom: 17px;
	.main-img {
		width: 128px;
		height: 128px;
		border-radius: 10px;
		margin-right: 20px;
	}

	&-right {
		font-size: 24px;
		.title {
			font-size: 30px;
			font-weight: 500;
		}

		.base-info {
			display: flex;
			align-items: center;
			margin: 4px 0 15px;

			.right-service {
				margin-left: 24px;
				color: #0ca88d;
				.jt-icon {
					// width: 40px;
					// height: 40px;
					font-size: 40px;
					margin-right: 8px;
				}
			}
		}

		.flex {
			display: flex;
			align-items: center;

			.distance {
				color: #6b6b6b;
				font-size: 24px;
			}
		}

		.line {
			margin: 0 24px;
			color: #e4e4e6;
		}
	}
}
</style>
