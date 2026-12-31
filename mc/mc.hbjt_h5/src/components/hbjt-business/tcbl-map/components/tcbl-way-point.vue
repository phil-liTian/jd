<!--
 * @Author: phil
 * @Date: 2025-05-13 13:41:09
-->
<template>
	<div class="tcbl-way-point">
		<div class="child">
			<div
				class="item"
				v-for="(i, idx) in filterData"
				:key="idx"
				@click="toPoint"
			>
				<div class="left">
					<div class="circle" :style="styleMap(idx)"></div>
				</div>
				<div class="right" :style="{color:initTwoColor(i,idx)}">{{ i.text }}</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import { reactive, toRefs, computed, onBeforeUnmount, watch } from 'vue';
import { useGo } from '@h/web/usePage';
import eventBus from '@u/eventBus';
import { useAppStoreWithOut } from '@s/modules/app';
defineOptions({
	name: 'TcblWayPoint'
});

const store = useAppStoreWithOut();
const { go } = useGo();
const props = defineProps({
	to: {
		type: String,
		default: 'passingPoint'
	}
});
const colorMap = {
	0: '#1C58A2',
	1: '#D8D8D8',
	2: '#FF3B30'
};
const styleMap = (idx) => {
	if (positions.value.length === 2) {
		return {
			backgroundColor: idx === 0 ? colorMap[0] : colorMap[2]
		};
	} else {
		let params = {
			backgroundColor: colorMap[idx]
		};
		if (idx === 1) {
			(params.width = '4px'),
				(params.height = '32px'),
				(params['border-radius'] = 0);
		}
		return params;
	}
};
const initTwoColor = (i,idx)=>{
	//文案是 你想去哪 的颜色
	const leg = filterData.value.length-1
	if(i.text ==='你想去哪儿' && idx === leg && !i.lat && !i.lng){
		return '#C6C6C6'
	}
	return '#191919'
}
const filterData = computed(() => {
	if (positions.value.length <= 2) {
		return positions.value;
	} else {
		const start = positions.value[0];
		const end = positions.value.slice(-1);
		const arr = positions.value.slice(1, -1);
		let text = `经${arr.length}地：${arr.map((i) => i.text).join('、')}`;
		const obj = {
			id: 'a123',
			text: text
		};
		const res = [start, obj, ...end];
		return res;
	}
});
const state = reactive({
	positions: [
		{
			id: 1,
			text: props.value || '我的位置',
			lng: '', //经度
			lat: '' //纬度
		},
		{
			id: 2,
			text: '你想去哪儿',
			lng: '', //经度
			lat: '' //纬度
		}
	]
});

watch(
	() => store.getWayPoint,
	(list) => {
		state.positions = list;
	}
);
const { positions } = toRefs(state);

const toPoint = () => {
	if(!positions.value[0].lat && !positions.value[0].lng){
		positions.value[0] = {
			...positions.value[0],
			...store.getLocation
		}
	}
	store.setWayPoint(positions.value);
	go(
		{
			name: props.to
		},
		'replace'
	);
};

const setPositions = () => {
	store.getWayPoint.length > 0 && (positions.value = store.getWayPoint);
};
setPositions();
//订阅 修改删除点事件、
const delPoint = (index) => {
	positions.value = positions.value.filter((_, idx) => idx != index);
	store.setWayPoint(positions.value);
};
eventBus.on('del-point', delPoint);
onBeforeUnmount(() => {
	eventBus.off('del-point', delPoint);
});
</script>

<style scoped lang="less">
.tcbl-way-point {
	position: absolute;
	top: 0px;
	background-color: #fff;
	z-index: 1000;
	box-sizing: border-box;
	width: 100%;
}

.child {
	margin: 32px;
	min-height: 161px;
	background: #f7f7f7;
	border: 1px solid #e4e4e6;
	border-radius: 10px;

	.item {
		height: 80px;
		display: flex;
		align-items: center;
		position: relative;

		.left {
			width: 60px;
			height: 80px;
			position: relative;

			.circle {
				width: 12px;
				height: 12px;
				border-radius: 50%;
				position: absolute;
				inset: 0;
				margin: auto;
			}
		}

		.right {
			flex: 1;
			font-size: 26px;
			color: #191919;
			text-align: left;
			line-height: 38px;
			font-weight: 500;
			overflow: hidden;
			white-space: nowrap;
			text-overflow: ellipsis;
		}
	}

	.item:not(:last-child)::after {
		content: '';
		position: absolute;
		bottom: 0;
		right: 0;
		width: calc(100% - 60px);
		height: 1px;
		background-color: #e4e4e6;
	}
}
</style>
