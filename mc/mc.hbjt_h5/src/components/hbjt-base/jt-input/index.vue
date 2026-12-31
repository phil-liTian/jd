<!--
 * @Author: phil
 * @Date: 2025-05-16 15:02:24
-->
<template>
	<div :class="getClass">
		<jt-icon name="icon-sousuo" v-if="searchFlag" :style="{ paddingRight: '20px',color:'#999999'}" />
		<slot name="prefix"></slot>
		<input
			class="search-input"
			:type="inputType"
			:placeholder="placeholder"
			v-model="curValue"
			@blur="handleBlur(false)"
			@focus="handleBlur(true)"
			@input="handleFind"
			@keyup.enter="handleEnter"
			@compositionstart="compositionstart"
			@compositionend="compositionend"
		/>
		<slot name="suffix"></slot>
		<jt-icon v-if="allowClear" :style="{ opacity: isShowClear ? 1 : 0 }" name="icon-qingkongbeifen" color="rgba(60, 60, 67, .6)"
			@click="clearInput" customClass="clear-btn" />
	</div>
</template>
<script setup>
import { computed, ref } from 'vue';
import { propTypes } from '@/utils/propTypes';
defineOptions({
	name: 'jt-input'
});

const emits = defineEmits([
	'update:value',
	'clear',
	'enter',
	'change',
	'compositionstart',
	'compositionend'
]);
const props = defineProps({
	value: propTypes.oneOfType[(propTypes.string, propTypes.number)],
	placeholder: {
		type: String,
		default: '请输入'
	},
	plain: {
		type: Boolean,
		default: false
	},
	showSearch: {
		type: Boolean,
		default: false
	},
	allowClear: {
		type: Boolean,
		default: true
	},
	inputType: {
		type: String,
		default: 'text'
	},
	searchFlag: {
		type: Boolean,
		default: false
	}
});
const focusState = ref(false);

const getClass = computed(() => {
	return ['jt-input', { is_plain: props.plain }];
});

const curValue = computed({
	get: () => {
		return props.value;
	},
	set: (val) => {
		emits('update:value', val);
	}
});

const isShowClear = computed(() => {
	return focusState.value && curValue.value !== '';
});

const compositionstart = () => {
	emits('compositionstart');
};
const compositionend = (e) => {
	emits('compositionend', e.target.value);
};

const handleBlur = (status) => {
	focusState.value = status;
};

const handleFind = (e) => {
	emits('change', e.target.value); //input事件
};
const handleEnter = (e) => {
	emits('enter', e.target.value); //回车事件
};

const clearInput = () => {
	emits('update:value', '');
	emits('clear');
};
</script>
<style lang="less">
.jt-input {
	display: flex;
	align-items: center;
	position: relative;
	width: 100%;
	background-color: #fff;
	border-radius: 34px;
	padding-left: 32px;

	&.is_plain {
		padding-left: 0;
		background-color: transparent;
	}

	.search-input {
		padding: 20px 0;
		width: 100%;
		border: 0px;
		background-color: transparent;
		padding-right: 20px;
		font-size: 26px;

		&::placeholder {
			font-size: 26px;
		}
	}

	.clear-btn {
		position: absolute;
		right: 15px;
		top: 50%;
		transform: translateY(-50%);
		user-select: none;

		&::after {
			position: absolute;
			content: '';
			left: -10px;
			top: -10px;
			width: 50px;
			height: 50px;
			pointer-events: none;
		}
	}
}

* {
	-webkit-tap-highlight-color: transparent;
}
</style>
