<template>
    <div class="toilet" :id="ServiceFacilities.WC">
        <title-sm title="卫生间" />
        <div class="content">
            <div class="title">
                <jt-icon v-for="(i,idx) in repeatCount" :key="idx" name="icon-xingji" color="#FF8101"></jt-icon>
                {{ info.wcLevel }}
            </div>
            <div class="sex">
                <div class="title">
                    <jt-icon name="icon-nan" color="#1C58A2" size="large"></jt-icon>
                    男・卫生间
                </div>
                <div class="sub-title">
                    <div>
						<template v-if="info.malePitSite>0">
							蹲位数
							<jt-tag color="white" border borderColor="#D8D8D8">{{info.malePitSite}}个</jt-tag>
						</template>
						<template v-else>有蹲位</template>
                    </div>
                    <div>
						<template v-if="info.maleUrinal>0">
							小便位
							<jt-tag color="white" border borderColor="#D8D8D8">{{info.maleUrinal}}个</jt-tag>
						</template>
						<template v-else>
							有小便位
						</template>
                    </div>
                </div>
                <div class="xian"></div>
                <div class="title">
                    <jt-icon name="icon-nv" color="#DD205A" size="large"></jt-icon>
                    女・卫生间
                </div>
                <div class="sub-title">
                    <div>
						<template v-if="info.femalePitSite">
							蹲位数
							<jt-tag color="white" border borderColor="#D8D8D8">{{info.femalePitSite}}个</jt-tag>
						</template>
						<template v-else>
							有蹲位数
						</template>
                    </div>
                </div>
                <div class="other">
                    <jt-icon name="icon-disanweishengjian" color="#9A5C08" size="large"></jt-icon>
					<template v-if="info.thirdBathroomQuantity>0">
						<span>第三・卫生间</span>
						<jt-tag color="white" border borderColor="#D8D8D8">{{info.thirdBathroomQuantity}}个</jt-tag>
					</template>
					<template v-else>有第三卫生间</template>
                </div>
            </div>
        </div>
    </div>
</template>
<script setup>
import titleSm from './title-sm.vue'
import {computed} from 'vue'
import {ServiceFacilities} from '../data.config'
defineOptions({
	name: 'toileT'
});

const props = defineProps({
	info: {
		type: Object,
		default: () => {}
	}
});
const numMap = {
	一: 1,
	二: 2,
	三: 3,
	四: 4,
	五: 5
};

const repeatCount = computed(() => {
	const count = props.info.wcLevel || '0';
	const num = numMap[count?.slice(0, 1)];
	return num;
});
</script>
<style lang="less" scoped>
.toilet {
	margin-top: 32px;
}

.content {
	padding: 32px;
	background-color: #fff;

	.title {
		font-size: 24px;
		color: #ff8101;
		font-weight: 500;
		margin-bottom: 32px;
	}

	.sex {
		margin-top: 16px;

		.title {
			font-size: 28px;
			color: #191919;
			font-weight: 600;
			margin-bottom: 24px;
		}

		.sub-title {
			margin-top: 13px;
			font-size: 26px;
			color: #191919;
			font-weight: 400;
			display: flex;
			gap: 28px;
		}

		.xian {
			width: 100%;
			height: 1px;
			background: #e4e4e6;
			margin: 32px 0;
		}

		.other {
			margin-top: 66px;
			font-size: 28px;
			color: #191919;
			font-weight: 500;
			span {
				margin: 0 10px 0 5px;
			}
		}
	}
}
</style>
