<!--
 * @Author: phil
 * @Date: 2025-06-03 10:41:55
-->
<template>
	<div class="loading" v-show="loading">
		<div class="loading-spinner"></div>
		<slot></slot>
	</div>
</template>

<script setup>
defineOptions({ name: 'JtLoading' });
defineProps({
	loading: {
		type: Boolean,
		default: false
	}
});
</script>

<style scoped lang="less">
.loading {
	display: flex;
	justify-content: center;
	align-items: center;
	height: 100%;
	color: #6b6b6b;
	font-size: 24px;

	&-spinner {
		width: 40px;
		height: 40px;
		border: 4px solid #f3f3f3;
		border-top: 4px solid #3498db;
		border-radius: 50%;
		animation: spin 1s linear infinite;
	}
}

@keyframes spin {
	0% {
		transform: rotate(0deg);
	}
	100% {
		transform: rotate(360deg);
	}
}
</style>
