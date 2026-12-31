<!--
 * @Author: phil
 * @Date: 2025-05-16 10:37:22
-->
<template>
	<div class="service-detail">
		<!-- 头部-->
		<div class="head">
			<div class="head-img"></div>
			<div class="info">
				<div class="title">
					<div class="title-big">
						<div>英山服务区(武汉-上海)）</div>
						<div>
							<jt-icon
								name="#icon-qiehuan"
								color="#191919 "
								size="20px"
							></jt-icon>
						</div>
					</div>

					<div class="title-sm">
						<span>沪武高速</span>
						<span>距您 347.3KM</span>
					</div>
				</div>
				<div class="weather">
					<jt-icon
						name="icon-a-1qingtian"
						color="#FFD111 "
					></jt-icon>
					<span>晴天 26</span>
				</div>
				<div class="introduce">
					<div class="characters">
						英山服务区位于湖北黄冈英山县的沪武高速（区内设有餐厅、超市、住宿等，还配备
						8 个充电桩，能为往来武汉与上海的旅客提供 后面看不见了
						<jt-icon
							name="icon-a-11xue"
							color="#FFD111 "
							size="40px"
						></jt-icon>
					</div>

					<div class="btns">
						<jt-btn
							type="primary"
							backgroundColor="#F2F2F2"
							isround
							color="#191919"
							class="btn-class"
						>
							<div class="texts">
								<jt-icon name="icon-daodianhuabeifen" size="large"></jt-icon>
								<span class="text">电话</span>
							</div>
						</jt-btn>
						<jt-btn
							type="primary"
							backgroundColor="#F2F2F2"
							isround
							color="#191919"
							class="btn-class"
						>
							<div class="texts">
								<jt-icon name="icon-daohangbeifen" size="large"></jt-icon>
								<span class="text">导航</span>
							</div>
						</jt-btn>
					</div>
				</div>
			</div>
		</div>
		<!-- 中间 -->
		<div class="link-box">
			<div class="one">
				ic
				<span>点餐</span>
			</div>
			<div class="two">指尖上的美食，一键下单，享受美味</div>
			<div class="three">去看看</div>
			<div class="fore">></div>
		</div>

		<!-- tab部分 -->
		<div class="list-tab">
			<jt-tabs
				v-model:active="active"
				@click-tab="clickTab"
				@change="changeTab"
			>
				<jt-tab title="服务设施">
					<div class="btn-list">
						<template v-for="(i, idx) in btnlist" :key="idx">
							<div class="item">{{ i }}</div>
						</template>
						<div class="right-icon" @click="show = true">></div>
					</div>
					<!-- 分类 -->
					<div class="fenlei">
						<!-- 加油 -->
						<refuelDetail></refuelDetail>
						<!-- 充电 -->
						<charge-module></charge-module>
						<!-- 停车 -->
						<stopCar></stopCar>
						<!-- 厕所 -->
						<toileT></toileT>
						<!-- 餐饮 -->
						<Catering></Catering>
						<!-- 便利店 -->
						 <base-com title="便利店" icon="shangchao" :texts="['提供便利店服务']"></base-com>
						 <!-- 司机之家 -->
						 <base-com title="司机之家" icon="shangchao" :texts="['休息、餐饮、热水、洗浴、洗衣、网络、简单维修、宣传咨询']"></base-com>
						<!-- 客房 -->
						 <base-com title="客房" icon="zhusu" :texts="['标准间、双人间','180起']">
							<template #tag>
								<jt-tag color="white" border borderColor="#D8D8D8">共四间</jt-tag>
							</template>
						</base-com>
						<!-- 汽修 -->
						 <base-com title="汽修" icon="shangchao" :texts="['经营能提供一般性零件更换，维护维修，充气补胎，更换轮胎，更换机油，汽车保养等服务。']">
							<template #header>
								<jt-tag class="custom-style" color="darkgreen">排位数量 3个</jt-tag>
							</template>
						</base-com>
						<!-- 淋浴间 -->
						 <showerRoom></showerRoom>
						 <!-- 自助项目 -->
						<base-com title="自助项目" icon="shangchao" :texts="['自助按摩椅、按摩椅、自动售货机。']"></base-com>
						<!-- 其他 -->
						 <otherMod></otherMod>
					</div>
				</jt-tab>
					<jt-tab title="商户列表" >
						<div>第二的内容</div>
					</jt-tab>
			</jt-tabs>
		</div>

	</div>
</template>

<script setup>
import { ref, reactive, toRefs } from 'vue';
import refuelDetail from './components/refuel.vue';
import chargeModule from './components/charge.vue';
import stopCar from './components/stopCar.vue';
import toileT from './components/toilet.vue';
import Catering from './components/catering.vue';
import baseCom from './components/baseCom.vue';
import showerRoom from './components/shower.vue';
import otherMod from './components/otherMod.vue';
defineOptions({
	name: 'ServiceDetail'
});
const state = reactive({
	btnlist: ['加油', '充电', '停车', '卫生间', '餐饮', '加油5']
});
const { btnlist } = toRefs(state);
const show = ref(false);
const active = ref(0);
const clickTab = () => {

};

const changeTab = () => {

};
</script>

<style scoped lang="less">
@import './index.less';
</style>
