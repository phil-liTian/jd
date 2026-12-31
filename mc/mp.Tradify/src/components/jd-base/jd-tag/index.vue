<template>
	<div :class="['jd-tag', blod ? 'blod' : '']">
		<div class="slot" v-if="$slots.default">
			<slot></slot>
		</div>
		<span class="text">{{ title }}</span>
	</div>
</template>

<script setup lang="ts">
defineOptions({
	name: 'jdTag'
});
interface Props {
	blod?: boolean;
	fontSize?: string;
	title: string;
}
const { blod = false, fontSize = '12px' } = defineProps<Props>();
</script>
<style lang="less" scoped>
.jd-tag {
	padding: 3px 8px;
	border: 1px solid #eaedf1;
	background-color: #f6f8fa;
	display: inline-block;
	border-radius: 4px;

	.text {
		color: #0c0d0e;
		font-size: v-bind(fontSize);
	}

	.slot {
		margin-right: 4px;
		display: inline-block;
	}
}

.blod {
	font-weight: bold;
}
</style>
