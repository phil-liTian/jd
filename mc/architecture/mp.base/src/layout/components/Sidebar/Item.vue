<!--
 * @Author: phil
 * @Date: 2025-07-14 11:48:50
-->
<template>
	<el-menu-item
		class="el-item-bswl"
		:key="ckey"
		:index="index"
		:route="item"
		:data-title="item.name"
		:data-url="item.url"
		:data-target="item.target"
	>
		{{ item.name }}
	</el-menu-item>
</template>

<script setup>
import { ElMenuItem } from 'element-plus';
defineOptions({ name: 'SiderItem' });

defineProps({
	item: {
		type: Object,
		default: () => {}
	},
	ckey: String,
	index: String
});
</script>

<style scoped lang="less"></style>
