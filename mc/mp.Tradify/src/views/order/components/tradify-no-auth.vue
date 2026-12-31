<!--
 * @Author: phil
 * @Date: 2025-08-11 11:37:41
-->
<template>
	<div class="tradify-no-auth">
		<jd-title>订单中心</jd-title>

		<img src="https://i1.mallcoo.cn/sp_mall/862ajf2f-4b00-44de-ae92-1ef31a3d0fc2.png" />
		<span>实名认证后可查看订单信息</span>
		<jd-button @click="handleToVerifyPage" :disabled="getCompanyInfo.status === '10'" color="#FE451E" size="middle" type="primary">{{
			['0', '30'].includes(getCompanyInfo.status) ? '实名认证' : '实名中'
		}}</jd-button>
	</div>
</template>

<script setup>
import { useAppStoreWithOut } from '@/store/modules/app';
import { enterpriseNamePath } from '@u/const';

const { getCompanyInfo } = useAppStoreWithOut();

const handleToVerifyPage = () => {
	window.open(enterpriseNamePath);
};
</script>

<style scoped lang="less">
.tradify-no-auth {
	display: flex;
	align-items: center;
	flex-direction: column;
	height: 300px;
	color: #999999;
	font-size: 14px;
	text-align: center;

	.jd-title {
		position: absolute;
		left: 60px;
		top: 80px;
		color: #0c0d0e;
	}

	img {
		width: 72px;
		height: 72px;
		margin-bottom: 20px;
	}

	> .jd-button {
		margin-top: 30px;
	}
}
</style>
