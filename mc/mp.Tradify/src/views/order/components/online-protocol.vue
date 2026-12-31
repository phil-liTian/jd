<!--
 * @Author: phil
 * @Date: 2025-08-13 11:31:00
-->
<template>
	<a-modal destroyOnClose class="online-protocol" v-model:open="open" :bodyStyle="bodyStyle" :width="1000">
		<template #title>
			<div class="online-protocol-title">{{ title }}</div>
		</template>
		<template #closeIcon>
			<CloseOutlined style="color: #0c0d0e" />
		</template>
		<div class="online-protocol-body">
			<template v-if="content">
				<div v-html="content"></div>
			</template>
			<slot v-else></slot>
		</div>
		<template #footer>
			<div class="footer">
				<jd-button
					:disabled="!isRead"
					type="default"
					style="width: 200px; background-color: #fff; border-color: #eaedf1"
					color="#B6B6B6"
					@click="know"
				>
					<span :class="['footer-btn', isRead ? 'c-true' : 'c-false']">{{ !isRead ? '请先完整阅读协议' : '知道了' }}</span>
				</jd-button>
			</div>
		</template>
	</a-modal>
</template>
<script setup lang="ts">
import { CloseOutlined } from '@ant-design/icons-vue';
import { nextTick, ref, watch } from 'vue';

const open = defineModel();
const isRead = ref(false);
const bodyStyle = {
	height: '500px',
	'overflow-y': 'auto'
};
const { content = '', title = '线上服务协议' } = defineProps<{
	content?: string;
	title?: string;
}>();

const scrollHandler = (e: Event) => {
	if (isRead.value) return;
	const target = e.target as HTMLElement;
	const clientHeight = target?.clientHeight || 0;
	const scrollHeight = target?.scrollHeight || 0;
	const scrollTop = target?.scrollTop || 0;
	if (clientHeight + scrollTop >= scrollHeight - 5) {
		isRead.value = true;
	}
};
const emits = defineEmits(['complete']);
const know = () => {
	if (!isRead.value) return;
	open.value = false;
	emits('complete');
};
watch(open, async (val) => {
	await nextTick();
	let el = document.querySelector('.ant-modal-body');
	if (val) {
		el?.addEventListener('scroll', scrollHandler);
	} else {
		el?.removeEventListener('scroll', scrollHandler);
	}
});
</script>

<style scoped lang="less">
.online-protocol-title {
	padding-bottom: 8px;
	border-bottom: 1px solid #eaedf1;
	font-size: 16px;
	font-weight: 500;
	color: #0c0d0e;
}

.footer {
	display: flex;
	justify-content: center;
}

.footer-btn {
	font-weight: 500;
	font-size: 14px;
}

.c-false {
	color: #b6b6b6;
	cursor: not-allowed;
}

.c-true {
	color: #0c0d0e;
}

.online-protocol-body {
	font-size: 14px;
	line-height: 22px;
	color: #0c0d0e;
	font-weight: 400;
}
</style>
