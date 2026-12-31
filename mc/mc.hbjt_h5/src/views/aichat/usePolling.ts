import { ref, onUnmounted } from 'vue';

/**
 * 轮询钩子函数
 * @param fetchFn 获取数据的异步函数
 * @param shouldContinue 决定是否继续轮询的函数
 * @param interval 轮询间隔时间（毫秒）
 * @returns 轮询状态和控制方法
 */
export function usePolling<T>(
	fetchFn: () => Promise<T>,
	shouldContinue: () => boolean,
	interval: number = 5000
) {
	const isPolling = ref(false);
	const result = ref<T | null>(null);
	const loading = ref(false);
	const error = ref<Error | null>(null);
	let timer: any = null;

	// 执行一次轮询
	const poll = async () => {
		if (!isPolling.value) return;

		loading.value = true;
		error.value = null;

		try {
			const data = await fetchFn();
			result.value = data;
		} catch (err) {
			error.value = err as Error;
			// isPolling.value = false
		} finally {
			// loading.value = false
			// 检查是否应该继续轮询
			if (shouldContinue()) {
				timer = setTimeout(poll, interval);
			} else {
				isPolling.value = false;
			}
		}
	};

	// 开始轮询
	const startPolling = () => {
		if (isPolling.value) return;

		isPolling.value = true;
		poll(); // 立即开始第一次轮询
	};

	// 停止轮询
	const stopPolling = () => {
		isPolling.value = false;
		if (timer) {
			clearTimeout(timer);
			timer = null;
		}
	};

	// 组件卸载时清理
	onUnmounted(() => {
		stopPolling();
	});

	return {
		isPolling,
		result,
		loading,
		error,
		startPolling,
		stopPolling
	};
}
