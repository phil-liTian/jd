<template>
	<div id="chat-page">
		<div
			@click.prevent="handleClick"
			:class="['chat-item', !item.isMy ? 'left' : 'right']"
			v-for="(item, index) in messageList"
			:key="item.id"
			:id="'chat' + item.id"
			v-key="item"
		>
			<div
				:class="[item.messageType != 3 ? 'chat-item-main' : 'chat-noice-main']"
				v-if="!item.isLoading"
			>
				<div
					class="chat-rich-text"
					v-if="item.messageType != 3"
					v-html="item.content"
				></div>
				<div
					class="chat-noice"
					v-if="item.messageType == 3"
					v-html="item.content"
				></div>
				<div
					v-if="
						!item.isMy &&
						stores.chatStatus == 3 &&
						index == messageList.length - 1
					"
				>
					<img
						class="chat-loading-img"
						src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif"
						alt=""
					/>
				</div>
			</div>
			<div class="chat-item-main chat-loading" v-if="item.isLoading">
				<div>思考中</div>
				<img
					src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif"
					alt=""
				/>
			</div>
			<div
				class="comment-btn"
				v-if="
					!item.isMy &&
					!item.isLoading &&
					(item.messageType == 0 || item.fromType == 2)
				"
			>
				<div
					@click="comment(1, index)"
					:class="[
						'iconfont',
						item.action == 1
							? 'icona-04_tubiao_yidianzan'
							: 'icona-03_tubiao_weidianzan'
					]"
				></div>
				<div
					@click="comment(2, index)"
					:class="[
						'iconfont',
						item.action == 2
							? 'icona-06_tubiao_diancai'
							: 'icona-05_tubiao_weidiancai'
					]"
				></div>
			</div>
		</div>
	</div>
</template>
<script lang="ts" setup>
const emit = defineEmits(['setTop', 'commentMessage']);
const stores = useChatStatusStore();
let { messageList } = defineProps<{
	messageList: Array<{
		isMy: boolean;
		content: string;
		isLoading?: boolean;
		chatLoading?: boolean;
		messageId?: string;
		[key: string]: any;
	}>;
}>();
let setTop = () => {
	emit('setTop');
};
const handleAnchorClick = (text: string) => {
	const telRegex = /^tel:(\d+)$/;
	const match = text.trim().match(telRegex);
	// @ts-ignore
	let wx = window.wx;
	if (match) {
		const phoneNumber = match[1]; // 提取电话号码部分
		// 使用H5的tel协议拨打电话
		try {
			window.location.href = `tel:${phoneNumber}`;
			console.log(`正在拨打电话: ${phoneNumber}`);
		} catch (error) {
			console.error('拨打电话失败:', error);
		}
	} else if (wx && wx.miniProgram) {
		wx.miniProgram.navigateTo({
			url: `/pages/index/index?url=${encodeURIComponent(text)}`
		});
	} else {
		window.location.href = text;
	}
};
let handleClick = (event: MouseEvent) => {
	const target = event.target as HTMLElement;
	if (target.tagName === 'A') {
		// 处理 a 标签的点击事件
		const anchor = target as HTMLAnchorElement;
		console.log('A tag clicked:', anchor.href);
		// 在这里可以执行你想要的操作
		handleAnchorClick(anchor.href);
	}
};
const comment = async (type, index) => {
	emit('commentMessage', { type, index });
};
onMounted(() => {
	const chatContainer = document.querySelector('#chat-page') as HTMLElement;
	const resizeObserver = new ResizeObserver(() => {
		console.log('高度变化');
		setTop();
	});
	// 监听聊天容器大小变化
	resizeObserver.observe(chatContainer);
});
</script>
<style lang="less" scoped>
@import '../assets/font/iconfont.less';
@import '../assets/main.less';
.chat-item {
	width: 100%;
	padding: 0 32px;
	margin-bottom: 40px;
	&:first-child {
		margin-top: 40px;
	}
	&:last-child {
		margin-bottom: 80px;
	}
	.chat-item-main {
		padding: 22px 32px;
		font-family: PingFangSC-Regular;
		font-size: 28px;
		color: #444444;
		line-height: 44px;
		font-weight: 400;
		max-width: 686px;
		background: #ffffff;
		border-radius: 30px;
		display: inline-block;
		&.chat-loading {
			font-family: PingFangSC-Regular;
			font-size: 30px;
			color: #444444;
			line-height: 44px;
			font-weight: 400;
			display: inline-flex;
			align-items: center;
			flex-direction: row;
			justify-content: center;
			img {
				width: 50px;
			}
		}
	}

	&.right {
		display: flex;
		justify-content: flex-end;
		.chat-item-main {
			background: #609be3;
			color: #fff;
		}
	}
}
.comment-btn {
	display: flex;
	align-items: center;
	border: 1px solid #88b4ea;
	border-radius: 23px;
	width: 144px;
	height: 46px;
	justify-content: space-between;
	margin-top: 12px;
	.iconfont {
		width: 50%;
		display: flex;
		text-align: center;
		justify-content: center;
		color: #609be3;
		&:first-child {
			border-right: 1px solid #88b4ea;
		}
	}
}
.chat-loading-img {
	width: 50px !important;
}
.chat-item-main {
	img {
		max-width: 100% !important;
	}
}
.chat-rich-text :deep(*) {
	margin: revert;
	padding: revert;
	font-size: revert;
	font-weight: revert;
	color: revert;
	text-decoration: revert;
	list-style: revert;
}
.chat-noice-main {
	display: flex;
	justify-content: center;
}
.chat-noice {
	padding: 5px 22px;
	font-family: PingFangSC-Regular;
	font-size: 24px;
	color: #1b58a2;
	line-height: 32px;
	font-weight: 400;
	background: #deedff;
	border-radius: 23px;
	display: inline-block;
}
.chat-rich-text :deep(a) {
	color: revert;
	text-decoration: revert;
}
.chat-rich-text :deep(p:first-child) {
	margin: 0;
}
.chat-rich-text :deep(h1) {
	// font-size: 2em;
	// margin: 0.67em 0;
	font-weight: bold;
	height: auto;
	line-height: 1.1;
	font-size: 1.2em;
	margin-bottom: 24px;
	margin-top: 0;
}
.chat-rich-text :deep(p) {
	margin-bottom: 24px;
	margin-top: 0;
}
.chat-rich-text :deep(h2) {
	// font-size: 2em;
	// margin: 0.67em 0;
	font-weight: bold;
	height: auto;
	line-height: 1.1;
	font-size: 1.2em;
	margin-bottom: 24px;
	margin-top: 0;
}
.chat-rich-text :deep(img) {
	max-width: 100%;
	max-height: 400px;
}
</style>
