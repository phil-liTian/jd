<!--
 * @Author: phil
 * @Date: 2025-06-06 16:59:24
-->
<template>
	<div :class="['jt-title', `jt-title-${size}`]">
		<slot></slot>
	</div>
</template>

<script setup>
defineOptions({ name: 'JtTitle' });
defineProps({
	size: {
		type: String,
		default: 'def'
	}
});
</script>

<style scoped lang="less">
.jt-title {
	font-size: 34px;
	color: #191919;
	font-weight: 500;
	&-large {
		font-size: 40px;
	}

	&-middle {
		font-size: 28px;
	}
}
</style>
