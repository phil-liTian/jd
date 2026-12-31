<!--
 * @Author: phil
 * @Date: 2025-05-16 15:02:24
-->
<template>
	<div :class="getClass" @click="(e) => emits('click', e)" :style="diyStyle">
		<slot></slot>
	</div>
</template>
<script setup>
import { computed } from 'vue';

defineOptions({
	name: 'jt-btn'
});

const props = defineProps({
	backgroundColor: {
		type: String,
		default: '#1C58A2'
	},
	color: {
		type: String,
		default: '#FFFFFF'
	},
	type: {
		type: String,
		default: 'primary' // bordered 只有边框, primary
	},
	isround: {
		type: Boolean,
		default: false
	},
	size: {
		type: String,
		default: 'normal' // normal 正常, small 小
	}
});

const diyStyle = computed(() => {
	return {
		backgroundColor:
			props.type === 'primary' ? props.backgroundColor : 'transparent',
		color: props.color,
		borderRadius: props.isround ? '32px' : '0px'
	};
});

const getClass = computed(() => {
	return [
		'jt-btn',
		{ 'is-bordered': props.type === 'bordered' },
		`jt-btn-size-${props.size}`
	];
});

const emits = defineEmits(['click']);
</script>

<style lang="less" scoped>
.jt-btn {
	display: inline-flex;
	justify-content: center;
	align-items: center;
	color: #fff;
	min-width: 160px;
	padding: 15px 52px;
	font-size: 28px;
	color: #ffffff;
	text-align: center;
	line-height: 34px;
	font-weight: 500;

	&.is-bordered {
		border: 1px solid currentColor;
	}

	&-size-small {
		padding: 12px 16px;
		font-size: 24px;
	}
}

.jt-btn:active {
	background: v-bind('props.backgroundColor');
	opacity: 0.6;
}
</style>
