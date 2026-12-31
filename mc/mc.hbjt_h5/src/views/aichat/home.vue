<template>
	<div class="page_main" @touchmove.stop>
		<div
			class="chat-main"
			ref="chatMainRef"
			@touchmove="handleTouchMove"
			@scroll="handleScroll"
		>
			<Transition name="fade">
				<welcome-container
					v-if="!!(stores.chatStatus === 0 || messageList.length == 0)"
					@sendMsg="sendMsg"
				/>
			</Transition>
			<Transition name="fade">
				<chat-page
					@setTop="setTop"
					@commentMessage="commentMessage"
					:messageList="messageList"
					v-if="stores.chatStatus !== 0 && messageList.length > 0"
				/>
			</Transition>
		</div>
		<div class="ipt">
			<chat-ipt
				@setTop="setTop"
				@sendMsg="sendMsg"
				@endServe="endServer"
				@startNewChat="startNewChat"
				@stopTask="stopTask"
			/>
		</div>
	</div>
</template>
<script setup lang="ts">
import * as Showdown from 'showdown';
import { usePolling } from './usePolling';
defineOptions({ name: 'AiChat' });
const converter = new Showdown.Converter();
const stores = useChatStatusStore();
const chatMainRef = ref();
const conversationId = ref('');
const sessionId = ref('');
const allocationId = ref('');
const mpUserId = ref('');
const taskId = ref('');
const route = useRoute();
const mallId = ref(route.query.mallId);
const uuid = ref(route.query.uuid || getCookie('_uuid'));
let controller = new AbortController();
let signal = controller.signal;
const setTopStatus = ref(true);
interface Message {
	isMy: boolean;
	content: string;
	isLoading?: boolean | undefined;
	messageId?: string;
	[key: string]: any;
	messageType?: string | number;
	responseId?: string;
	from?: 1 | 2 | 3;
}
let messageList = ref<Array<Message>>([]);
let setTop = () => {
	console.log(loadingMore.value, '1111');
	if (loadingMore.value || !setTopStatus.value) return;
	nextTick(() => {
		chatMainRef.value.scrollTop = chatMainRef.value.scrollHeight * 999;
	});
};

const { startPolling, stopPolling } = usePolling(
	async () => {
		const res = await getKfMessagesApi({
			conversationId: conversationId.value,
			sessionId: sessionId.value,
			uuid: uuid.value,
			mallId: mallId.value,
			responseId: allocationId.value
		});
		if (res.bizCode == 1 && res.data.length > 0) {
			let responseList = res.data;
			responseList = responseList.map((item) => {
				let obj = {
					isMy: false,
					...item,
					messageType: item.fromType == 4 ? 3 : 1
				};
				mpUserId.value = item.mpUserId ? item.mpUserId : mpUserId.value;
				return obj;
			});
			messageList.value = [...messageList.value, ...responseList];
			setTop();
		} else if (res.bizCode == -2) {
			stores.changeChatStatus(1);
			stopPolling();
			if (res.data) {
				let responseArr = res.data.map((item) => {
					return {
						isMy: false,
						...item,
						messageType: item.fromType == 4 ? 3 : 1
					};
				});
				messageList.value = [...messageList.value, ...responseArr];
			}
		}
	},
	() => {
		return true; // 或者根据返回数据决定是否继续轮询
	},
	2000
);
const endServer = async () => {
	let data = {
		conversationId: conversationId.value,
		sessionId: sessionId.value,
		uuid: uuid.value,
		mallId: mallId.value,
		mpUserId: mpUserId.value
	};
	try {
		let res = await stopManualApi(data);
		if (res.bizCode == 1) {
			// messageList.value.push({
			// 	isMy: false,
			// 	content: '人工客服服务结束',
			// 	messageType: 3 // 提示类消息
			// });
			let responseArr = res.data.map((item) => {
				return {
					isMy: false,
					...item,
					messageType: item.fromType == 4 ? 3 : 1
				};
			});
			messageList.value = [...messageList.value, ...responseArr];
			stores.changeChatStatus(1);
			stopPolling();
		} else {
			messageList.value.push({
				isMy: false,
				content: res.msg,
				messageType: 3 // 提示类消息
			});
		}
	} catch (error) {
		console.log(error);
		messageList.value.push({
			isMy: false,
			content: '人工客服服务结束',
			messageType: 3 // 提示类消息
		});
		stores.changeChatStatus(1);
		stopPolling();
	}
};
const sendMsg = async (e: { value: string; type: string }) => {
	if (stores.chatStatus == 3 || stores.chatStatus == 0) {
		return;
	}
	setTopStatus.value = true;
	setTop();
	if (stores.chatStatus == 1) {
		stores.changeChatStatus(3);
		messageList.value = [
			...messageList.value,
			{ isMy: true, content: converter.makeHtml(e.value) },
			{ isMy: false, isLoading: true, content: '' }
		];
		sendMsgToAI(e);
	} else if (stores.chatStatus == 2) {
		messageList.value = [
			...messageList.value,
			{ isMy: true, content: converter.makeHtml(e.value) }
		];
		sendMsgToPerson(e);
	}
};
const sendMsgToAI = async (e: { value: string; type: string }) => {
	let messageObj = {
		isMy: false,
		content: '',
		originContent: '',
		messageType: 0,
		responseId: ''
	};
	let oldMsg = [...messageList.value];
	try {
		controller = new AbortController();
		signal = controller.signal;
		streamChatCompletion(
			{
				content: e.value,
				contentType: e.type,
				uuid: uuid.value,
				mallId: mallId.value,
				conversationId: ''
			},
			// onMessage
			async (message: any) => {
				messageObj.originContent += message.answer;
				messageObj = { ...messageObj, ...message };
				sessionId.value = message.sessionId
					? message.sessionId
					: sessionId.value;
				conversationId.value = message.conversation_id
					? message.conversation_id
					: conversationId.value;
				taskId.value = message.task_id;
				// 将Markdown转换为HTML
				let htmlContent = converter.makeHtml(messageObj.originContent);
				// const parser = new DOMParser()
				// htmlContent = parser.parseFromString(htmlContent, 'text/html')
				messageObj.content = htmlContent;
				// console.log(messageObj);
				messageList.value = [...oldMsg, messageObj].filter((item: Message) => {
					return !item?.isLoading;
				});

				// setTop()
			},
			// onError
			() => {
				messageList.value = [...messageList.value].filter((item: Message) => {
					return !item?.isLoading;
				});
				if (messageObj.messageType == 1) {
					allocationId.value = messageObj.responseId;
					stores.changeChatStatus(2);
					startPolling();
				} else {
					stores.changeChatStatus(1);
				}
				taskId.value = '';
				console.log('接口返回错误');
			},
			// onComplete
			() => {
				messageList.value = [...messageList.value].filter((item: Message) => {
					return !item?.isLoading;
				});
				taskId.value = '';
				console.log('聊天完成', messageList.value);
				if (messageObj.messageType == 1) {
					allocationId.value = messageObj.responseId;
					stores.changeChatStatus(2);
					startPolling();
				} else {
					stores.changeChatStatus(1);
				}
			},
			{
				signal
			}
		);
	} catch (error) {
		console.log(error, '接口返回错误》》》');
	}
};
const sendMsgToPerson = async (e: { value: string; type: string }) => {
	let data = {
		content: e.value,
		conversationId: conversationId.value,
		contentType: e.type,
		mallId: mallId.value,
		messageType: 1,
		sessionId: sessionId.value,
		uuid: uuid.value,
		allocationId: allocationId.value
	};
	try {
		let res = await insertChatMessageApi(data);
		if (res.bizCode == 1) {
			return;
		} else if (res.bizCode == -2) {
			messageList.value.push({
				isMy: false,
				content: res.msg,
				messageType: 3 // 提示类消息
			});
			stores.changeChatStatus(1);
			stopPolling();
		} else {
			messageList.value.push({
				isMy: false,
				content: '网络错误',
				messageType: 3 // 提示类消息
			});
		}
		// stores.changeChatStatus(1);
		// stopPolling();
	} catch (error) {
		console.log(error, '消息发送失败');
		// stores.changeChatStatus(1);
		// stopPolling();
		messageList.value.push({
			isMy: false,
			content: '网络错误',
			messageType: 3 // 提示类消息
		});
	}
};

const commentMessage = async (e) => {
	if (messageList.value[e.index].action == e.type) {
		messageList.value[e.index].action = 0;
		return;
	}
	let data = {
		action: e.type,
		messageId: messageList.value[e.index].id,
		messageRefId:
			messageList.value[e.index].message_id ||
			messageList.value[e.index].messageId ||
			'',
		desc: '',
		mallId: mallId.value,
		tags: []
	};
	try {
		let res = await messageCommentApi(data);
		messageList.value[e.index].action = e.type;
		console.log(res);
	} catch (error) {
		console.log(error);
	}
};
// 获取历史记录
// const getKfMessages = () => {
//   let data = {
//     uuid: uuid.value,
//     mallId: mallId.value,
//     conversationId: conversationId.value,
//     sessionId: sessionId.value,
//   }
//   let res = getKfMessagesApi(data)
// }
// getKfMessages()

let nextCursor = null;
let loadingMore = ref(false);
let limit = 20;
let isAll = false;
const handleTouchMove = () => {
	// 检测到滑动事件时，将 setTopStatus 设置为 false，不允许setTop
	if (setTopStatus.value) {
		setTopStatus.value = false;
	}
};
const handleScroll = () => {
	const chatMain = chatMainRef.value;
	if (chatMain.scrollTop <= 10 && stores.chatStatus == 1) {
		getHistroyList(nextCursor);
	}
};

const handleHistroyData = (data: any) => {
	return data.reverse().map((item: any) => {
		return {
			...item,
			isMy: item.fromType == 1 ? true : false,
			content: converter.makeHtml(item.content),
			messageType: item.fromType == 4 ? 3 : 1,
			message_id: item.id
		};
	});
};
const getHistroyList = async (cursor = null) => {
	if (loadingMore.value || isAll) return;
	loadingMore.value = true;
	let data = {
		uuid: uuid.value,
		mallId: mallId.value,
		limit: limit,
		cursor: cursor ? cursor : null
	};
	console.log(route.query);
	try {
		let res = await getHistroyListApi(data);
		if (res.bizCode == 1 && res.data) {
			if (res.data.data.length < limit) {
				isAll = true;
			}
			messageList.value = [
				...handleHistroyData(res.data.data),
				...messageList.value
			] as Message[];
			nextCursor = res.data.nextCursor;
			// 记录当前内容高度
			const oldHeight = chatMainRef.value.scrollHeight;
			// 等待DOM更新
			await nextTick();
			// 计算新增内容的高度并调整滚动位置
			const newHeight = chatMainRef.value.scrollHeight;
			const heightDiff = newHeight - oldHeight;
			// 将滚动位置调整为：原位置 + 新增内容的高度
			chatMainRef.value.scrollTop = heightDiff;
			if (cursor) {
				setTimeout(() => {
					loadingMore.value = false;
				}, 100);
			} else {
				loadingMore.value = false;
			}
			// loadingMore.value = false;
		} else {
			console.log('暂无数据');
			loadingMore.value = false;
		}
	} catch (error) {
		console.log(error);
		loadingMore.value = false;
	}
};
const getUserSession = async () => {
	let data = {
		uuid: uuid.value,
		mallId: mallId.value
	};
	try {
		let res = await getUserSessionApi(data);
		if (res.bizCode == 1 && res.data) {
			sessionId.value = res.data.sessionId;
			conversationId.value = res.data.conversationId;
			if (res.data.lastCustomStatus == 1) {
				allocationId.value = res.data.responseId;
				stores.changeChatStatus(2);
				startPolling();
			}
		}
		console.log(res);
	} catch (error) {
		console.log(error);
	}
};
const startNewChat = async () => {
	let data = {
		sessionId: sessionId.value,
		conversationId: conversationId.value
	};

	let res = await startNewChatApi(data);
	if (res.bizCode == 1) {
		await getUserSession();
		stores.changeChatStatus(0);
		messageList.value = [];
	}
};
const stopTask = async () => {
	controller.abort();
	if (!taskId.value) return;
	let data = {
		uuid: uuid.value,
		taskId: taskId.value
	};
	try {
		let res = await stopTaskApi(data);
		if (res.bizCode == 1) {
			stores.changeChatStatus(1);
		}
	} catch (error) {
		console.log(error);
	}
};
onMounted(async () => {
	await getUserSession();
	await getHistroyList();
});
</script>
<style lang="less" scoped>
@import './assets/main.less';

.page_main {
	display: flex;
	flex-direction: column;
	height: 100vh;
	background: #f3f9ff !important;
	padding-bottom: env(safe-area-inset-bottom) !important;
	padding-bottom: constant(safe-area-inset-bottom) !important;
	box-sizing: border-box;
	.chat-main {
		flex: 1;
		overflow: auto;
		position: relative;
	}

	.ipt {
		flex: 0 0 auto;
	}
}
/* 渐入渐出动画 */
.fade-enter-active,
.fade-leave-active {
	transition: opacity 0.5s ease;
}

.fade-enter-from,
.fade-leave-to {
	opacity: 0;
}
</style>
