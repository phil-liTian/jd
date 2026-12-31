<template>
	<div class="jt-more">
		<div class="relative">
			<slot></slot>
		</div>

		<div class="mask" v-if="show" @click="show = !show"></div>
		<div :class="['popup-view', show ? 'h-auto' : '']">
			<div class="more-view">
				<div
					:class="[
						'more-item',
						'text-ellipsis',
						item.code === curCode ? 'active' : ''
					]"
					v-for="item in dataList"
					:key="item.code"
					@click="handleChange(item.code)"
				>
					{{ item[fieldName] }}
				</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import { computed } from 'vue';
defineOptions({ name: 'jt-more' });
const props = defineProps({
	show: {
		type: Boolean,
		default: false
	},
	dataList: {
		type: Array,
		default: () => []
	},
	code: {
		type: [String, Number],
		default: ''
	},
	fieldName: {
		type: String,
		default: 'name'
	},
	fieleCode: {
		type: String,
		default: 'code'
	}
});
const emits = defineEmits(['update:show', 'update:code', 'change']);

const show = computed({
	get() {
		return props.show;
	},
	set(val) {
		emits('update:show', val);
	}
});

const curCode = computed({
	get() {
		return props.code;
	},
	set(val) {
		emits('update:code', val);
	}
});

const handleChange = (code) => {
	show.value = false;
	curCode.value = code;
	const matchItem = props.dataList.find((item) => item.code === code);
	if (!matchItem) return;
	// 触发父组件的change事件
	emits('change', { code, name: matchItem.name, type: matchItem.type });
};
</script>

<style scoped lang="less">
.jt-more {
	position: relative;
	.mask {
		position: absolute;
		left: 0px;
		height: 100vh;
		width: 100vw;
		background: rgba(0, 0, 0, 0.75);
		z-index: 2;
	}

	.default {
		padding: 16px 32px;
	}

	.popup-view {
		position: absolute;
		left: 0px;
		// top: 0;
		width: 100vw;
		// height: 0;
		background-color: #e2e8f0;
		border-radius: 0 0 16px 16px;
		z-index: 2;
		transition: max-height 0.2s ease-in-out;
		max-height: 0;
		overflow: hidden;

		&.h-auto {
			max-height: 1000px; // 根据实际内容调整这个值
		}

		.more-view {
			display: flex;
			flex-wrap: wrap;
			max-height: 800px;
			overflow-y: auto;
			padding: 16px 32px;

			.more-item {
				width: 162px;
				height: 64px;
				background-color: #fff;
				border-radius: 32px;
				margin-bottom: 12px;
				padding: 0 6px;
				font-size: 28px;
				text-align: center;
				line-height: 64px;
				color: #191919;
				white-space: nowrap;
				&:not(:nth-child(4n)) {
					margin-right: 12px;
				}

				&.active {
					background-color: #1c58a2;
					color: #fff;
				}
			}
		}
	}
}
</style>
