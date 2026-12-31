<template>
	<div class="merchant-item" @click="toDetailPage">
		<img class="img" :src="formatImgUrl(item.logo) || smallDefaultImg" />
		<div class="merchant-right">
			<jt-title> {{ item.name ||item.secondaryName }} </jt-title>
			<span class="tip"> {{ typeMap[item.shopType] }} </span>
			<div class="f-tags">
				<jt-tag
					v-if="item.hasPromotion"
					:style="{
						backgroundImage:
							'linear-gradient(106deg, #FF7357 5%, #FA2C19 100%)',
						color: '#fff'
					}"
					>优惠</jt-tag>
					<jt-tag
					v-if="item.hasGroupon"
					:style="{
						backgroundImage:
							'linear-gradient(106deg, #FF7357 5%, #FA2C19 100%)',
						color: '#fff'
					}"
					>团购</jt-tag>
					<jt-tag
					v-if="item.hasActivity"
					:style="{
						backgroundImage:
							'linear-gradient(106deg, #FF7357 5%, #FA2C19 100%)',
						color: '#fff'
					}"
					>活动</jt-tag>
					<!-- hasOrderDishes  暂时不确定 先空着 -->
				<jt-tag v-for="(item,idx) in item.tagList" :key="idx" color="orange">{{ item }}</jt-tag>
			</div>
		</div>
	</div>
</template>

<script setup>
import { useGo } from '@/hooks/web/usePage';
import { formatImgUrl } from '@/utils/imgUtils.js'
const { go } = useGo();
const smallDefaultImg = 'https://i1.mallcoo.cn/sp_mall/8708f5c2-a599-4d8e-a37d-d1dedea4dc9d.png'
const typeMap = {
	1:'普通',
	2:'餐饮',
	3:'影院',
	4:'KTV',
	5:'冰场' 
}
const props = defineProps({
	item:{
		type:Object,
		default:()=>{}
	}
})

const toDetailPage = () => {
	go({ name: 'merchantDetail',query:{ id: props.item.id } });
};
</script>

<style scoped lang="less">
.merchant-item {
	display: flex;
	background-color: #fff;
	border-radius: 16px;
	padding: 32px;

	.img {
		width: 144px;
		height: 144px;
		border-radius: 2px;
		flex-shrink: 0;
	}

	.merchant-right {
		margin-left: 24px;
		.tip {
			color: #6b6b6b;
			font-size: 24px;
		}

		.f-tags {
			
			.jt-tag {
				margin-right: 12px;
				margin-bottom: 5px;
			}
		}
	}
}
</style>
