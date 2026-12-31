<!--
 * @Author: phil
 * @Date: 2025-05-15 16:05:58
-->
<template>
	<div class="scenicspots-card">
		<img
			:src="info.mainPicture || DEF_SMALL_EMPTY_IMG"
			class="main-img"
			alt=""
		/>

		<div class="scenicspots-card-right">
			<div class="title">
				<span>{{ info.serviceAreaName }}</span>
				<span>￥{{ info.scenicStartingPrice }}起</span>
			</div>
			<div class="star">
				<div class="left">
					<jt-icon name="icon-xingji" size="middle" color="#FF8101"></jt-icon>
					{{ info.scenicScore }}
				</div>
				<div class="tags text-ellipsis">
					<template v-for="(i, idx) in info.scenicTags" :key="idx">
						<jt-tag
							class="text-ellipsis"
							color="white"
							borderColor="#D8D8D8"
							style="color: #6b6b6b"
							border
							>{{ i }}</jt-tag
						>
					</template>
				</div>
			</div>

			<div class="desc" v-html="info.serviceAreaBrief"></div>
		</div>
	</div>
</template>

<script setup>
// import CommWeather from './Comm-weather.vue';
import { DEF_SMALL_EMPTY_IMG } from '@u/const';
import { computed } from 'vue';
const props = defineProps({
	item: {
		type: Object,
		default: () => ({})
	}
});

const info = computed(() => {
	const html = props.item.serviceAreaBrief;
	const res = html.replace(/<img[\s\S]*?>/gi, '');
	const str = props.item.scenicTags;
	const arr = str.split(/\s*[,，]\s*/);
	return {
		...props.item,
		serviceAreaBrief: res,
		scenicTags: arr
	};
});
</script>

<style scoped lang="less">
.scenicspots-card {
	display: flex;
	padding-bottom: 16px;
	.main-img {
		width: 128px;
		height: 128px;
		border-radius: 10px;
		margin-right: 20px;
	}
	.scenicspots-card-right {
		flex: 1;
		.title {
			font-size: 30px;
			color: #191919;
			font-weight: 500;
			width: 100%;
			display: flex;
			justify-content: space-between;
			span:first-child {
				width: 360px;
				text-overflow: ellipsis;
				overflow: hidden;
				white-space: nowrap;
			}
			span:last-child {
				font-size: 24px;
				color: #ff8101;
				text-align: right;
				font-weight: 500;
			}
		}
		.star {
			display: flex;
			align-items: center;
			margin-top: 5px;
			.left {
				font-size: 24px;
				color: #ff8101;
				font-weight: 500;
				flex-shrink: 0;
				display: flex;
				align-items: center;
			}
			.left::after {
				content: '';
				display: inline-block;
				width: 2px;
				height: 20px;
				background: #e4e4e6;
				margin: 0 16px;
			}
			.tags {
				width: 280px;
				// overflow: hidden;
				// text-overflow: ellipsis;
				// white-space: nowrap;

				.jt-tag {
					max-width: 100%;
					margin-right: 4px;
					white-space: nowrap;
				}
			}
		}
	}

	.desc {
		margin-top: 11px;
		color: #b2b2b2;
		font-size: 20px;
		word-break: break-all;
		display: -webkit-box;
		-webkit-line-clamp: 2; /* 显示2行 */
		-webkit-box-orient: vertical;
		overflow: hidden;
		text-overflow: ellipsis;
	}
}
</style>
