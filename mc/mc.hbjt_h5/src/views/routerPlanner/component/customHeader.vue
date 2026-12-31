<!--
 * @Author: phil
 * @Date: 2025-05-22 11:25:39
-->
<template>
	<div class="custom-header">
		<slot></slot>
		<jt-input :placeholder="placeholder" v-model:value="curKeyword" searchFlag/>
		<jt-more v-model:code="code" v-model:show="show" :dataList="props.tabList">
			<jt-tabs
				newTabs
				:dataList="showMore ? props.tabList.slice(0, 5) : props.tabList"
				v-model:active="code"
			/>
			<jt-icon
				v-if="showMore"
				name="icon-youjiantou"
				size="large"
				@click="show = !show"
			/>
		</jt-more>
	</div>
</template>

<script setup>
import { propTypes } from '@/utils/propTypes';
import { computed, ref } from 'vue';
import jtMore from '@c/hbjt-business/jt-more/index.vue';
const emits = defineEmits(['update:value', 'change', 'update:keyword']);
defineOptions({ name: 'customHeader' });
const props = defineProps({
	placeholder: propTypes.string.def('请输入服务区名称'),
	tabList: propTypes.array.def([]),
	value: propTypes.oneOfType[(String, Number)],
	showMore: propTypes.bool.def(false), // 是否显示更多按钮
	keyword: propTypes.string.def('') // 关键字
});
const show = ref(false);
const code = computed({
	get: () => props.value,
	set: (val) => {
		if (show.value) show.value = false;
		emits('update:value', val);
		emits('change', val);
	}
});

const curKeyword = computed({
	get: () => props.keyword,
	set: (val) => {
		emits('update:keyword', val);
		emits('change', val);
	}
});
</script>

<style lang="less">
.custom-header {
	position: relative;
	// min-height: 272px;
	background-image: linear-gradient(180deg, #cbdbef 0%, #f2f2f2 100%);
	padding: 28px 0;

	.jt-input {
		margin: 0 32px 48px;
		width: calc(100% - 64px);
		.icon-sousuo {
			color: #999;
			font-size: 28px;
		}
	}
	.jt-tabs {
		display: flex;
		align-items: center;
		margin: 0 32px;
		padding-right: 60px;
		overscroll-behavior: none;
	}

	.jt-more {
		.jt-icon {
			position: absolute;
			right: 32px;
			bottom: 16px;
		}
	}

	::-webkit-scrollbar {
		display: none; /* Chrome, Safari */
	}
}
</style>
