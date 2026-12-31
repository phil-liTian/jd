<template>
	<!-- #ifdef MP-BAIDU || MP-JD || MP-TOUTIAO || MP-XHS -->
	<view>
		<canvas canvas-id="tdcanvas" style="visibility:hidden;position:fixed;z-index:-999;left:9999px;"></canvas>
	</view>
	<!-- #endif -->
</template>

<script>
	export default { name: 'TdCanvas' }
</script>
