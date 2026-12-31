<!--
 * @Author: phil
 * @Date: 2025-05-06 17:59:57
-->
<template>
	<div class="tcbl-sider-bar">
		<ul>
			<li>湖北省</li>
			<li
				:class="sideItem.code === activeCode ? 'active' : ''"
				v-for="sideItem in SiderBarList"
				:key="sideItem.code"
				:style="{
					backgroundColor: sideItem.code === activeCode ? sideItem.color : ''
				}"
				@click="handleClick(sideItem.code)"
			>
				<jt-icon
					size="xl"
					:name="`${sideItem.icon}`"
					:color="sideItem.code === activeCode ? '#fff' : '#6b6b6b'"
				/>
				{{ sideItem.name }}
			</li>
		</ul>
	</div>
</template>

<script setup>
import { computed } from 'vue';
import { SiderBarList } from '../data.config';
import { propTypes } from '@/utils/propTypes';
defineOptions({
	name: 'TcblSiderBar'
});
const emits = defineEmits(['update:value', 'back']);
const props = defineProps({
	value: propTypes.string.def('')
});

const activeCode = computed({
	get() {
		return props.value;
	},
	set(val) {
		emits('update:value', val);
	}
});

const handleClick = (code) => {
	if (code === activeCode.value) {
		activeCode.value = '';
		return;
	}
	emits('back');
	// 回到湖北省
	activeCode.value = code;
};
</script>

<style scoped lang="less">
// 激活的颜色
.tcbl-sider-bar {
	position: absolute;
	z-index: 1002;
	top: 240px;
	right: 20px;
	width: 78px;
	font-size: 18px;
	border-radius: 16px;
	background-color: #fff;

	> ul {
		padding-bottom: 3px;
		li {
			display: flex;
			flex-direction: column;
			align-items: center;
			height: 44px;
			white-space: nowrap;
			text-align: center;
			padding-top: 10px;
			color: #191919;

			&.active {
				border-radius: 12px;
				color: #fff;
				transition: all 0.2s;
			}

			&:first-child {
				border-bottom: 1px solid #e4e4e6;
				margin-bottom: 12px;
				font-size: 18px;
				color: #6b6b6b;
			}

			&:not(:first-child) {
				height: 86px;
				margin: 0 6px;
			}
		}
	}
}
</style>
