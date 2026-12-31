<!--
 * @Author: phil
 * @Date: 2025-06-03 15:46:27
-->
<template>
	<div
		class="custom-info-window scenicpots-view def"
		id="scenicpots"
		data-type="scenicpot"
	>
		<div class="left brown">
			<img class="scenicpots-img" alt="" />
		</div>
		<div class="scenic-name text-ellipsis"></div>
	</div>
</template>

<script setup>
defineOptions({ name: 'JtScenicpots' });
</script>

<style scoped lang="less">
.scenicpots-view {
	height: 60px;
	.left {
		padding-left: 0px;
	}
}
</style>
