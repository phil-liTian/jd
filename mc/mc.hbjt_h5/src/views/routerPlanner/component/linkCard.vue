<!--
 * @Author: phil
 * @Date: 2025-06-06 16:59:24
-->
<template>
	<div class="link-card">
		<div class="link-btn">
			<img
				src="https://i1.mallcoo.cn/sp_mall/8000t0df-82ed-47c8-b4cf-8669b4a435f3.png"
				alt=""
			/>
			<span>{{ linkType === 'ticket' ? '购票' : '点餐' }}</span>
		</div>
		<div class="link-m">
			{{
				linkType === 'ticket'
					? '一键购票，刷码入园——告别排队'
					: '指尖上的美食，一键下单，享受美味'
			}}
		</div>
		<div class="link-r">去看看</div>
		<jt-icon name="icon-youjiantou" size="large" />
	</div>
</template>

<script setup>
defineProps({
	linkType: {
		type: String,
		default: 'ticket'
	}
});
</script>

<style scoped lang="less">
.link-card {
	padding: 20px;
	background: #f6e8d5;
	border-radius: 16px;
	height: 104px;
	overflow: hidden;
	display: flex;
	align-items: center;

	.link-btn {
		display: flex;
		height: 64px;
		background-image: linear-gradient(
			112deg,
			#e5a56e 0%,
			#ae7246 51%,
			#96522c 100%
		);
		border-radius: 12px;
		width: 156px;
		padding-left: 12px;
		font-size: 30px;
		color: #ffffff;
		font-weight: 600;
		text-align: center;
		line-height: 64px;

		img {
			width: 58px;
			margin-right: 12px;
		}
	}

	.link-m {
		margin-left: 24px;
		font-size: 22px;
		color: #9b5931;
		text-align: justify;
		font-weight: 400;
		width: 273px;
		height: 60px;
	}

	.link-r {
		font-size: 28px;
		color: #9b5931;
		text-align: center;
		font-weight: 600;
	}

	.link-r::before {
		content: '';
		width: 1px;
		height: 24px;
		background: #d4c2a9;
		display: inline-block;
		margin: 0 24px 0 40px;
	}

	.jt-icon {
		margin-left: 5px;
		color: #9b5931;
	}
}
</style>
