<template>
	<div :class="['welcome-main']">
		<div class="title" v-html="detailObj.openingStatement"></div>
		<div class="question_list" v-if="detailObj.suggestedQuestions.length > 0">
			<div class="top">
				<div
					class="list"
					@click="sendMsg(item)"
					v-for="item in suggestedQuestions1"
					:key="item"
				>
					{{ item }}
				</div>
			</div>
			<div class="top">
				<div
					class="list"
					@click="sendMsg(item)"
					v-for="item in suggestedQuestions2"
					:key="item"
				>
					{{ item }}
				</div>
			</div>
		</div>
	</div>
</template>
<script setup lang="ts">
const emit = defineEmits(['sendMsg']);
const route = useRoute();
// let { show } = defineProps<{
// 	show: boolean;
// }>();
const stores = useChatStatusStore();
const sendMsg = (msg: string) => {
	stores.changeChatStatus(1);
	emit('sendMsg', {
		type: '1',
		value: msg
	});
};
const detailObj = ref<{
	openingStatement: string;
	suggestedQuestions: string[];
}>({
	openingStatement: '你好，我是 楚小驿~',
	suggestedQuestions: [
		'沪渝高速上哪个服务区有司机之家？',
		'野三关服务区有充电吗',
		'恩施服务区有哪些商户',
		'有什么玩的地方推荐'
	]
});
const suggestedQuestions1 = ref<string[]>([
		'沪渝高速上哪个服务区有司机之家？',
		'野三关服务区有充电吗'
	]),
	suggestedQuestions2 = ref<string[]>([
		'恩施服务区有哪些商户',
		'有什么玩的地方推荐'
	]);
const getUserInfo = async () => {
	const res = await getSuggestInfoApi({ mallId: route?.query?.mallId });
	if (res.bizCode == 1) {
		detailObj.value = res.data;
		suggestedQuestions1.value = res.data.suggestedQuestions.slice(
			0,
			Math.floor(res.data.suggestedQuestions.length / 2)
		);
		suggestedQuestions2.value = res.data.suggestedQuestions.slice(
			Math.floor(res.data.suggestedQuestions.length / 2),
			res.data.suggestedQuestions.length
		);
	}
};

onMounted(async () => {
	await getUserInfo();
});
</script>
<style lang="less" scoped>
@import '../assets/main.less';
body {
	background: #eef5fd;
}
.welcome-main {
	width: 750px;
	height: 1120px;
	background: url('https://i1.mallcoo.cn/sp_mall/811a3e3c-81ad-4605-a147-7b8a2e16c154.png')
		no-repeat center center;
	background-size: 100% 100%;
	overflow: auto;
	position: absolute;
	left: 0;
	top: 0;
}
.title {
	font-family: PingFangSC-Medium;
	font-size: 44px;
	color: #191919;
	text-align: center;
	font-weight: 500;
	margin: 841px auto 0 auto;
	line-height: 62px;
	height: 62px;
	.name {
		color: #1c58a2;
	}
}
.question_list {
	//   width: 100%;
	height: 176px;
	min-width: 80%;
	margin-top: 25px;
	padding-left: 32px;
	.top {
		display: flex;
		// width: 750px;
		overflow: auto;
		margin-bottom: 12px;
		.list {
			flex: 0 0 auto;
			background: #ffffff;
			border-radius: 18px;
			font-family: PingFangSC-Regular;
			font-size: 26px;
			color: #1c58a2;
			text-align: center;
			line-height: 36px;
			font-weight: 400;
			padding: 23px;
			margin-right: 12px;
		}
	}
}
</style>
