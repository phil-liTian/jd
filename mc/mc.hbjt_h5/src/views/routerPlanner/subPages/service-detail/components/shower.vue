<template>
	<div class="toilet" :id="ServiceFacilities.SHOWER">
		<title-sm title="淋浴间" />
		<div class="content">
			<div class="title">共{{info.bathroomTotal}}间</div>
			<div class="sex">
				<div class="title">
					<jt-icon name="icon-nan" color="#1C58A2" size="large"></jt-icon>
					男・淋浴间・<span class="spanColor">{{info.bathroomQuantityMale}}间</span>
				</div>
				<div class="sub-title">
					<jt-tag class="custom-style" color="gray" background="#fff" border
						>{{info.bathroomPositionMale}}</jt-tag
					>
				</div>
				<div class="xian"></div>
				<div class="title">
					<jt-icon name="icon-nv" color="#DD205A" size="large"></jt-icon>
					女・淋浴间・<span style="color: #dd205a">{{info.bathroomQuantityFemale}}间</span>
				</div>
				<div class="sub-title">
					<jt-tag class="custom-style" color="gray" background="#fff" border
						>{{info.bathroomPositionFemale}}</jt-tag
					>
				</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import titleSm from './title-sm.vue';
import {ServiceFacilities} from '../data.config'
defineOptions({
	name: 'showerRoom'
});
defineProps({
	info:{
		type:Object,
		default:()=>{}
	}
})
</script>
<style lang="less" scoped>
.toilet {
	margin-top: 32px;
}

.content {
	padding: 32px;
	background-color: #fff;

	.title {
		font-size: 32px;
		color: #191919;
		text-align: left;
		line-height: 46px;
		font-weight: 600;
	}

	.sex {
		margin-top: 32px;

		.title {
			font-size: 28px;
			color: #191919;
			font-weight: 500;
			.spanColor {
				color: #1c58a2;
			}
		}

		.sub-title {
			margin-top: 8px;
			.custom-style {
				margin-left: 36px;
			}
		}

		.xian {
			width: 100%;
			height: 1px;
			background: #e4e4e6;
			margin: 32px 0;
		}
	}
}
</style>
