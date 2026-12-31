<!--
 * @Author: phil
 * @Date: 2025-06-30 20:23:52
-->
<template>
	<div class="merchant-detail">
		<div class="header">
			<img class="image" :src="formatImgUrl(info.photo) || bigDefaultImg" />
			<div class="logo">
				<div class="icon">
					<img :src="formatImgUrl(info.logo) || smallDefaultImg" />
				</div>
				<div class="title">{{ info.name }}</div>
			</div>
			<div class="time">
				<div class="left">
					营业时间：
					{{ info.businessHours ? '每天' + info.businessHours : '-' }}
				</div>
				<div class="call" @click="callPhone" v-if="info.phone">
					<jt-icon
						name="icon-daodianhuabeifen"
						color="#1C58A2"
						size="large"
					></jt-icon>
					<div>联系商家</div>
				</div>
			</div>
		</div>
		<div class="introduction" v-if="info.desc">
			<div class="title">商户简介</div>
			<div class="content" v-html="info.desc"></div>
		</div>
	</div>
</template>

<script setup>
import { ref } from 'vue';
import { formatImgUrl } from '@/utils/imgUtils.js';
import { useRoute } from 'vue-router';
import showToast from '@/hooks/components/JtToast/showToast';
import http from '@a/routePlan';
defineOptions({ name: 'merchantDetail' });
const info = ref({});
const smallDefaultImg =
	'https://i1.mallcoo.cn/sp_mall/8708f5c2-a599-4d8e-a37d-d1dedea4dc9d.png';
const bigDefaultImg =
	'https://i1.mallcoo.cn/sp_mall/800bf99a-be89-4803-bf12-2e94d5ee10bd.png';
// 拨号
const callPhone = () => {
	const phone = info.value.phone.replace(/\D/g, '');
	if (phone) {
		window.location.href = `tel:${phone}`;
	} else {
		showToast('暂无联系电话');
	}
};
const route = useRoute();
const getShopInfo = async () => {
	const params = route.query || {};
	info.value = await http.requestPostGetShopInfo(
		Object.assign(params, { shopId: params.id || params.shopId })
	);
};
getShopInfo();
</script>

<style scoped lang="less">
@import './index.less';
</style>
