<!--
 * @Author: phil
 * @Date: 2025-08-11 11:31:20
-->
<template>
	<div class="jd-button">
		<a-config-provider
			:theme="{
				token: {
					colorPrimary: color
				}
			}"
		>
			<a-button v-bind="myAttrs" :type="type" :class="customClass" @click="onClick">
				<slot></slot>
				<div class="count-down" v-if="!isEnd">{{ currentTimeFormat }}</div>
			</a-button>
		</a-config-provider>
	</div>
</template>

<script lang="ts">
import { defineComponent, type PropType, computed, watch, ref, onBeforeUnmount, useAttrs } from 'vue';
// import orderReq from '@/api/order'
import { getServeTime } from './index';
import authReq from '@/api/auth';
const widthArr = ['large', 'middle', 'small', 'auto', 'xs'] as const;
type WidthType = (typeof widthArr)[number];
// #1677ff 蓝色
// #FE451E 红色
let timer: ReturnType<typeof setInterval> | number = 0;
export default defineComponent({
	emits: ['click'],
	name: 'JdButton',
	props: {
		bold: {
			type: Boolean,
			default: false
		},
		type: {
			type: String,
			default: 'default'
		},
		color: {
			type: String,
			default: '#E2261C'
		},
		size: {
			type: String as PropType<WidthType>,
			default: 'auto',
			validator: (val: WidthType) => widthArr.includes(val)
		},
		payEndTime: {
			type: String,
			default: ''
		}
	},
	setup(props, { emit }) {
		const customClass = computed(() => [
			props.type === 'link' ? 'link' : props.size,
			props.bold ? 'bold' : '',
			props.payEndTime ? 'pay-btn' : ''
		]);

		const disabled = ref(false);

		const myAttrs = computed(() => {
			return { disabled: disabled.value, ...useAttrs() };
		});
		const isEnd = ref(true);
		const curretTime = ref(0);
		watch(
			() => props.payEndTime,
			async (newVal) => {
				if (newVal) {
					timer && clearInterval(timer);
					const timestamp = await getServeTime();
					const end = new Date(props.payEndTime).getTime();
					curretTime.value = end - timestamp;
					if (curretTime.value <= 0) return (curretTime.value = 0), (disabled.value = true);
					isEnd.value = false;
					timer = setInterval(() => {
						const res = curretTime.value - 1000;
						if (res > 0) {
							curretTime.value = res;
						} else {
							curretTime.value = 0;
							clearInterval(timer);
							isEnd.value = true; //倒计时结束
							disabled.value = true;
						}
					}, 1000);
				}
			},
			{ immediate: true }
		);
		onBeforeUnmount(() => {
			if (timer) {
				clearInterval(timer);
			}
		});
		const currentTimeFormat = computed(() => {
			const totalSeconds = Math.floor(curretTime.value / 1000);
			const days = Math.floor(totalSeconds / (24 * 3600));
			const hours = Math.floor((totalSeconds % (24 * 3600)) / 3600);
			const minutes = Math.floor((totalSeconds % 3600) / 60);
			const seconds = totalSeconds % 60;
			const pad = (num: number) => String(num).padStart(2, '0');
			return `${pad(days)}天 ${pad(hours)}:${pad(minutes)}:${pad(seconds)}`;
		});
		const onClick = () => {
			if (props.payEndTime && !disabled.value) {
				authReq.requestGetRealPersonData({});
			}
			emit('click');
		};
		return {
			customClass,
			onClick,
			currentTimeFormat,
			curretTime,
			isEnd,
			myAttrs
		};
	}
});
</script>

<style lang="less" scoped>
.jd-button {
	display: inline-block;

	.ant-btn {
		height: inherit;

		&.pay-btn {
			background: linear-gradient(274deg, rgba(226, 37, 27, 1) 0%, rgba(254, 69, 30, 1) 100%);
			padding: 2px 12px;
			width: 100px;
			font-size: 14px;
		}

		.count-down {
			font-size: 12px;
			font-weight: 400;
		}
	}
}

:deep(.ant-btn-primary:disabled) {
	opacity: 0.3;
	color: #fff;
	background-color: #fe451e;
	border: none;
	box-shadow: 0 2px 0 rgba(255, 80, 5, 0.08);
}

.link {
	// color: #2c68ff;
}

.bold {
	font-weight: bold;
}

.large {
	width: 344px;
}

.middle {
	width: 240px;
}

.small {
	width: 138px;
}

.auto {
	width: auto;
}

.xs {
	width: 58px;
	padding-left: 13px;
}
</style>
