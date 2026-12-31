<!--
 * @Author: phil
 * @Date: 2025-05-15 10:19:17
-->
<template>
	<div class="jt-tabs new-jt-tabs" v-if="newTabs">
		<div
			:class="['jt-tab-item', tab.code === active ? 'active' : '']"
			v-for="tab in dataList"
			@click="changeTab(tab)"
			:key="tab.key || tab.code"
		>
			{{ tab.name }}
		</div>
	</div>
	<div v-else class="jt-tabs" @click="onClick">
		<div class="jt-tabs-header" v-if="ishasTitle">
			<div
				:class="['jt-tab-title', { active: active === i.name }]"
				v-for="(i, idx) in tabList"
				:key="idx"
				@click.stop="(e) => click1(i, e)"
			>
				{{ i.title }}
			</div>
		</div>
		<div class="content">
			<slot></slot>
		</div>
	</div>
</template>

<script setup>
import { propTypes } from '@/utils/propTypes';
import { computed, onMounted, provide, useSlots, watch } from 'vue';
const emits = defineEmits(['click-tab', 'change']);
defineOptions({
	name: 'JtTabs'
});

const props = defineProps({
	newTabs: propTypes.bool.def(false),
	dataList: propTypes.array.def([])
});

const active = defineModel('active', {
	type: [String, Number],
	default: 0
});
const ishasTitle = computed(() => {
	return tabList.value.every((i) => i.title);
});

const slots = useSlots(); //symbol
const handlerSlotData = (slotData, arr = []) => {
	slotData.forEach((i) => {
		if (typeof i.type !== 'symbol' && i.type.name === 'JtTab') {
			arr.push(i);
		} else {
			i.children && handlerSlotData(i.children, arr);
		}
	});
	return arr;
};
const tabList = computed(() => {
	if (props.newTabs) return [];
	const filterData = handlerSlotData(slots.default());
	return filterData.map((item, index) => ({
		name: item.props.name ?? index,
		title: item.props.title ?? `Tab ${index + 1}`
	}));
});
provide('tabList', tabList);
provide('activeTabIndex', active);
watch(active, (val, oldV) => {
	if (props.newTabs) return;
	active.value = val;
	if (val !== oldV) {
		const item = tabList.value.find((item) => {
			return item.name == val;
		});
		emits('change', { name: item.name, title: item.title });
	}
});

const onClick = (e) => {
	//title插槽时使用
	if (!e.target.dataset.name && e.target.dataset.name !== 0) return;
	active.value = e.target.dataset.name;
	const item = tabList.value.find((item) => {
		return item.name == e.target.dataset.name;
	});
	emits('click-tab', { name: item.name, title: item.title, event: e.target });
};

const click1 = (item, e) => {
	active.value = item.name;
	emits('click-tab', { name: item.name, title: item.title, event: e });
};

const changeTab = (item) => {
	active.value = item.code;
	emits('change', item);
};

onMounted(() => {});
</script>

<style scoped lang="less">
.jt-tabs {
	width: 100%;

	&.new-jt-tabs {
		display: flex;
		overflow-x: auto;
		-ms-overflow-style: none;
        scrollbar-width: none;
        &::-webkit-scrollbar {
            display: none;
        }
		.jt-tab-item {
			margin-right: 48px;
			color: #6b6b6b;
			font-size: 28px;
			white-space: nowrap;

			&::after {
				content: '';
				display: block;
				width: 100%;
				height: 4px;
				background-color: transparent;
				border-radius: 4px;
				margin-top: 8px;
			}

			&.active {
				color: #1c58a2;
				font-weight: 500;
				&:after {
					background-color: currentColor;
				}
			}
		}
	}
}

.content {
	padding: 32px 0;
	display: flex;
}

.jt-tabs-header {
	display: flex;
}

.jt-tab-title {
	padding: 10px 24px;
	cursor: pointer;
	color: #6b6b6b;
	border-bottom: 2px solid transparent;
	//   transition: all 0.3s;
	font-size: 28px;
}

.jt-tab-title.active {
	color: #1c58a2;
	border-bottom: 2px solid #1c58a2;
	font-weight: 500;
}
</style>
