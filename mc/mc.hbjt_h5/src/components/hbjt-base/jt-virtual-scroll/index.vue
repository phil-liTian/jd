<!--
 * @Author: phil
 * @Date: 2025-06-03 10:18:23
-->
<template>
	<div class="jt-virtual-scroll" ref="container">
		<div
			class="jt-virtual-scroll-phantom"
			:style="{ height: totalHeight + 'px' }"
		></div>
		<div
			class="jt-virtual-scroll-content"
			:style="{ transform: `translateY(${startOffset}px)` }"
		>
			<slot :visibleData="visibleData"></slot>

			<Loading :loading="loading" class="jt-virtual-scroll-content-loading">
				<span :style="{ marginLeft: '10px' }">数据加载中...</span>
			</Loading>
			<div
				v-if="!showLoading && !loading && visibleData.length"
				class="jt-virtual-scroll-complete"
			>
				没有更多数据了～
			</div>
		</div>

		<jt-empty v-if="!visibleData.length && !loading" />
	</div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, watch } from 'vue';
import Loading from './components/Loading.vue';
import { throttle } from '@/utils';
// let lastScrollPosition = window.pageYOffset;
defineOptions({ name: 'JtVirtualScroll' });
const emits = defineEmits(['loadMore']);

const loading = ref(true);
const props = defineProps<{
	listData: Array<[]>;
	itemHeight: number;
	usePage: boolean;
	totalCount: number;
}>();

const container = ref<HTMLElement | null>(null);
const startIndex = ref(0);
const endIndex = ref(0);
const visibleCount = ref(0);

const totalHeight = computed(() => {
	return (
		(props.usePage ? props.totalCount : props.listData.length) *
		props.itemHeight
	);
});

const visibleData = computed(() => {
	return props.listData.slice(startIndex.value, endIndex.value);
});

const startOffset = computed(() => startIndex.value * props.itemHeight);

watch(
	() => startOffset.value,
	() => {
		if (endIndex.value * props.itemHeight >= totalHeight.value) {
			loading.value = false;
		}
	}
);

const showLoading = computed(() => {
	return endIndex.value * props.itemHeight < totalHeight.value;
});

const updateVisibleRange = () => {
	if (!container.value) return;

	const scrollTop = container.value.scrollTop;

	startIndex.value = Math.floor(scrollTop / props.itemHeight);
	endIndex.value = Math.min(
		startIndex.value + visibleCount.value,
		props.listData.length
	);
	setTimeout(() => {
		loading.value = false;
	}, 10);
};

const emitThrottle = throttle(() => emits('loadMore'), 300);
const onScroll = () => {
	if (props.usePage) {
		if (!container.value) return;
		const scrollTop = container.value.scrollTop;
		if (scrollTop >= props.itemHeight * (props.listData.length - 4)) {
			emitThrottle();
		}
	}

	loading.value = showLoading.value;
	updateVisibleRange();
};

watch(
	() => props.listData,
	() => {
		updateVisibleRange();
	}
);

onMounted(() => {
	if (container.value) {
		container.value.addEventListener('scroll', onScroll);
		visibleCount.value =
			Math.ceil(container.value.clientHeight / props.itemHeight) + 6;
	}
});

onUnmounted(() => {
	if (container.value) {
		container.value.removeEventListener('scroll', onScroll);
	}
});
</script>

<style scoped lang="less">
.jt-virtual-scroll {
	height: 100%;
	position: relative;
	-webkit-overflow-scrolling: touch;
	overscroll-behavior: none;
	overflow-y: auto;

	&-phantom {
		position: absolute;
		left: 0;
		top: 0;
		right: 0;
		z-index: -1;
	}

	&-content {
		position: relative;
		left: 0;
		right: 0;
		top: 0;
		z-index: 1;
		// padding-bottom: 50px;

		&-loading {
			margin-top: 30px;
		}

		.jt-virtual-scroll-complete {
			text-align: center;
			color: #6b6b6b;
			font-size: 24px;
		}
	}

	&-item {
		box-sizing: border-box;
		padding: 10px;
		border-bottom: 1px solid #e8e8e8;
	}
}
</style>
