/*
 * @Author: phil
 * @Date: 2025-06-05 11:25:16
 */
// 处理pannel中的逻辑

import { ref } from 'vue';

export const usePannel = () => {
	// 规划方案列表
	const planList = ref<Array<{ distance: string; duration: string }>>([]);
	// 路线规划侧边栏缓存数据对象
	const drivingPlanPool = ref(new Map());

	return {
		planList,
		drivingPlanPool
	};
};
