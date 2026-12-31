<template>
	<div :class="['jd-date-picker', label ? 'border' : '']">
		<span class="title" v-if="label">{{ label }}</span>
		<component :is="h(RangePicker, comProps, $slots)"></component>
	</div>
</template>
<script setup lang="ts">
import locale from 'ant-design-vue/es/date-picker/locale/zh_CN';
import { h, getCurrentInstance, computed, useAttrs } from 'vue';
import { RangePicker } from 'ant-design-vue';
const vm = getCurrentInstance();
const $attrs = useAttrs();
const setRef = (methods: any) => {
	if (vm) {
		vm.exposed = methods || {};
	}
};
defineOptions({
	name: 'jdDatePicker'
});

const { label = '' } = defineProps<{
	label?: string;
}>();
const comProps = computed(() => ({
	valueFormat: 'YYYY-MM-DD',
	...$attrs,
	ref: setRef,
	locale,
	bordered: !label
}));
</script>
<style lang="less" scoped>
.jd-date-picker {
	display: inline-block;
	.title {
		margin-left: 10px;
		font-size: 12px;
		color: #0c0d0e;
	}
}
.border {
	border: 1px solid #eaedf1;
	border-radius: 4px;
}
</style>
