<!--
 * @Author: phil
 * @Date: 2025-05-15 10:56:45
-->
<template>
	<div :class="getClass" :style="{ background }">
		<slot></slot>
	</div>
</template>

<script setup>
import { computed } from 'vue';
defineOptions({
	name: 'JtTag'
});

const props = defineProps({
	color: {
		type: String,
		default: 'green'
	},
	border: {
		type: Boolean,
		default: false
	},
	borderColor: {
		type: String,
		default: '#D8D8D8'
	},
	background: {
		type: String,
		default: ''
	}
});

const getClass = computed(() => {
	return [
		'jt-tag',
		`jt-tag-${props.color}`,
		props.border && props.borderColor && 'is-border'
	];
});
</script>

<style scoped lang="less">
.jt-tag {
	display: inline-block;
	padding: 4px 5px;
	border-radius: 6px;
	font-size: 22px;
	color: #191919;

	&.is-border {
		border: 1px solid v-bind('props.borderColor');
	}

	&-white {
		background: #ffffff;
		color: #191919;
	}

	&-green {
		background: #e8fbf8;
		color: #0ca88d;
	}

	&-darkgreen {
		background: #c1f3ea;
		color: #0ca88d;
	}

	&-orange {
		background-color: #ffebd6;
		color: #ff8101;
	}

	&-gray {
		background: #ffffff;
		color: #6b6b6b;
	}
}
</style>
