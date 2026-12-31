import { ref, computed } from 'vue';
import { defineStore } from 'pinia';
export const useChatStatusStore = defineStore('chatStatus', () => {
	const chatStatus = ref(0); // 0 欢迎语状态 1 ai会话状态 2 人工客服状态 3 等待ai回复过程中
	const doubleCount = computed(() => chatStatus.value * 2);
	function changeChatStatus(status: 0 | 1 | 2 | 3) {
		chatStatus.value = status;
		console.log(status, '<<<<<');
	}
	return { chatStatus, doubleCount, changeChatStatus };
});
