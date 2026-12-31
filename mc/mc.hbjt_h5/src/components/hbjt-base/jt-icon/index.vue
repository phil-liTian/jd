<!--
 * @Author: phil
 * @Date: 2025-05-20 11:47:56
-->
<template>
	<span
		:class="[
			'jt-icon',
			'iconfont',
			`iconfont-${props.size}`,
			customClass,
			name
		]"
	></span>
</template>

<script setup>
defineOptions({
	name: 'jt-icon'
});

const props = defineProps({
	name: { type: String, required: true },
	size: { type: String, default: 'def' },
	color: { type: String, default: '' },
	customClass: { type: String, default: '' }
});
</script>
<style lang="less" scoped>
@import '../../../assets/iconfont/iconfont.css';
.iconfont {
	width: 1em;
	height: 1em;
	vertical-align: -0.15em;
	fill: currentColor;
	overflow: hidden;
	display: inline-block;
	color: v-bind('props.color');

	&.iconfont-xxl {
		font-size: 60px;
	}

	&.iconfont-xl {
		font-size: 40px;
	}

	&.iconfont-large {
		font-size: 36px;
	}

	&.iconfont-def {
		font-size: 32px;
	}

	&.iconfont-middle {
		font-size: 24px;
	}

	&.iconfont-small {
		font-size: 20px;
	}
}
</style>
