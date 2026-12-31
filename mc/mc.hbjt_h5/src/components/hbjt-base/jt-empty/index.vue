<!--
 * @Author: phil
 * @Date: 2025-06-05 14:48:23
-->
<template>
	<div class="jt-empty">
		<img
			src="https://i1.mallcoo.cn/sp_mall/8301e04a-dfdd-4dd6-94ca-2f7bce38d5fa.png"
			alt=""
		/>
		<span class="jt-empty-tip">暂无数据</span>
	</div>
</template>

<script setup>
defineOptions({
	name: 'JtEmpty'
});
</script>

<style scoped lang="less">
.jt-empty {
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	width: 100%;
	height: 100%;
	img {
		width: 50%;
	}

	&-tip {
		font-size: 24px;
		color: #999;
		margin-top: 10px;
	}
}
</style>
