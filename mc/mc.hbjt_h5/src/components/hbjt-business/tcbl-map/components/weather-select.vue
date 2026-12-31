<!--
 * @Author: phil
 * @Date: 2025-06-11 20:39:36
-->
<template>
	<div class="weather-select">
		<jt-more
			v-model:show="showMore"
			v-model:code="adCode"
			:dataList="dataList"
			field-name="district"
		>
			<div v-if="showName" class="city-name" @click="showMore = !showMore">
				{{ showName }} <span class="triangle"></span>
			</div>
		</jt-more>
	</div>
</template>

<script setup>
import { ref, computed } from 'vue';
import JtMore from '@/components/hbjt-business/jt-more/index.vue';
const props = defineProps({
	dataList: {
		type: Array,
		default: () => []
	},
	value: {
		type: String,
		default: ''
	}
});
defineEmits(['update:value']);
const adCode = defineModel('value');

const showMore = ref(false);

const showName = computed(() => {
	const item = props.dataList.find((item) => item.code === adCode.value);

	return item ? item.district : '';
});
</script>

<style scoped lang="less">
.weather-select {
	position: absolute;
	z-index: 1001;
	top: 20px;
	font-size: 26px;
	.city-name {
		display: flex;
		align-items: center;
		padding: 6px 14px;
		background-color: #fff;
		margin-left: 24px;
		border-radius: 8px;

		.triangle {
			width: 0;
			height: 0;
			border-left: 10px solid transparent;
			border-right: 10px solid transparent;
			border-top: 12px solid #333;
			margin-left: 8px;
		}
	}
}
</style>
