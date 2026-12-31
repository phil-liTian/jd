import { ref, onMounted, onUnmounted, computed, watch, nextTick, type Ref } from 'vue';
import { useResizeObserver } from '@vueuse/core';

/*
 * @Author: phil
 * @Date: 2025-08-28 16:12:10
 * @Description: 动态计算表格滚动高度
 */

interface UseTableScrollOptions {
	/** 表格容器元素引用 */
	tableContainerRef: Ref<HTMLElement | null>;
	/** 是否显示表单 */
	hasForm?: boolean;
	/** 是否显示标题 */
	hasTitle?: boolean;
	/** 额外的偏移量（像素） */
	extraOffset?: number;
	/** 最小表格高度（像素） */
	minHeight?: number;
	/** 最大表格高度（像素） */
	maxHeight?: number;
}

/**
 * 动态计算表格滚动高度
 * @param options 配置选项
 * @returns 表格滚动配置
 */
export function useTableScroll(options: UseTableScrollOptions) {
	const { tableContainerRef, hasForm = false, hasTitle = false, extraOffset = 0, minHeight = 200, maxHeight = Infinity } = options;

	const scrollY = ref<string | number>('100%');
	const tableHeight = ref<number>(0);

	// 计算表单高度
	const formHeight = computed(() => {
		if (!hasForm || !tableContainerRef.value) return 0;
		const formElement = tableContainerRef.value.querySelector('.jd-form');
		return formElement ? formElement.clientHeight : 0;
	});

	// 计算标题高度
	const titleHeight = computed(() => {
		if (!hasTitle || !tableContainerRef.value) return 0;
		const titleElement = tableContainerRef.value.querySelector('.jd-title');
		return titleElement ? titleElement.clientHeight : 0;
	});

	// 计算分页高度（预估）
	const paginationHeight = computed(() => {
		return 64; // 分页器的大致高度
	});

	// 计算可用高度
	const calculateTableHeight = () => {
		if (!tableContainerRef.value) return;
		nextTick(() => {
			const containerHeight = tableContainerRef.value!.clientHeight;
			const formHeightValue = formHeight.value;
			const titleHeightValue = titleHeight.value;

			// 计算表格可用高度
			let availableHeight = containerHeight - formHeightValue - titleHeightValue - paginationHeight.value - extraOffset;

			// 应用最小和最大高度限制
			availableHeight = Math.max(minHeight, Math.min(maxHeight, availableHeight));

			tableHeight.value = availableHeight;
			scrollY.value = availableHeight;
		});
	};

	// 监听容器大小变化
	const { stop } = useResizeObserver(tableContainerRef, () => {
		calculateTableHeight();
	});

	// 监听表单和标题的变化
	watch(
		[formHeight, titleHeight],
		() => {
			calculateTableHeight();
		},
		{ immediate: true }
	);

	// 组件挂载时计算一次
	onMounted(() => {
		calculateTableHeight();
	});

	// 组件卸载时停止监听
	onUnmounted(() => {
		stop();
	});

	return {
		/** 表格滚动配置 */
		scroll: computed(() => ({
			y: scrollY.value,
			x: '100%'
		})),
		/** 表格高度（像素） */
		tableHeight,
		/** 重新计算表格高度 */
		recalculate: calculateTableHeight
	};
}
