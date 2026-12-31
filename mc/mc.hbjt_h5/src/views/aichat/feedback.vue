<template>
	<div class="mod">
		<div class="mod2">
			<img
				src="//img10.360buyimg.com/ling/jfs/t1/293866/17/5461/79383/6854bf3dFd04554a5/68c90d36c5203f1e.png"
				class="main_img"
			/>
			<span class="line2 tit">谢谢您的反馈，我们会用心优化我们的服务！❤️</span>
		</div>
		<div class="feedback-module">
			<div class="feedback-container">
				<div class="feedback-header">
					<img
						src="//img14.360buyimg.com/ling/jfs/t1/308930/33/11067/1843/6854c172F8917bf3b/fcdcbceae98e279f.png"
						class="header-icon"
					/>
					<span class="header-title">反馈回复</span>
				</div>
				<div class="reply-section">
					<div class="timeline-line" />
					<div class="reply-content">
						<span class="timestamp">{{
							workOrderObj.actualFeedBackTime || ''
						}}</span>
						<div class="reply-message">
							<span class="message-text">{{
								workOrderObj.handleResultDesc
							}}</span>
							<div class="message-images" v-if="false">
								<img
									src="//img10.360buyimg.com/ling/jfs/t1/306198/33/12029/22796/6854c172F06b85d6c/5722d9dca8578cb6.png"
									class="message-image"
								/>
								<img
									src="//img20.360buyimg.com/ling/jfs/t1/303577/21/11973/30057/6854c172Fd4e15f4c/865504ecdebd2029.png"
									class="message-image"
								/>
								<img
									src="//img10.360buyimg.com/ling/jfs/t1/313263/30/10891/33291/6854c172Fd288ea8e/700e780d27a2603d.png"
									class="message-image"
								/>
							</div>
						</div>
					</div>
				</div>

				<div class="feedback-submit">
					<img
						src="//img10.360buyimg.com/ling/jfs/t1/290705/6/6313/790/6854c172F9be0f505/e08959799eef19e1.png"
						class="header-icon"
					/>
					<span class="header-title">提交反馈</span>
				</div>
				<span class="timestamp submit-time">{{
					workOrderObj.createTime || ''
				}}</span>
				<div class="issue-detail">
					<div class="detail-item">
						<span class="detail-label">问题描述：</span>
						<span class="detail-content line-clamp">{{
							workOrderObj.description
						}}</span>
					</div>
					<div class="detail-images" v-if="false">
						<img
							src="//img20.360buyimg.com/ling/jfs/t1/305866/18/12112/43106/6854c172F3315fd20/ef9874048c36079d.png"
							class="detail-image"
						/>
						<img
							src="//img14.360buyimg.com/ling/jfs/t1/295083/28/10336/48071/6854c172F53596cbc/0eb448f361271779.png"
							class="detail-image"
						/>
					</div>
					<div class="detail-item">
						<span class="detail-label">问题类型：</span>
						<span class="detail-content">{{ workOrderObj.complaintType }}</span>
					</div>
					<div class="detail-item">
						<span class="detail-label">问题单号：</span>
						<span class="detail-content">{{ workOrderObj.workOrderNo }}</span>
						<div class="copy-btn" @click="copy(workOrderObj.workOrderNo)">
							<span class="copy-text">复制</span>
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>
</template>

<script lang="ts" setup>
const route = useRoute();
import showToast from '@h/components/JtToast/showToast';
const workOrderObj = ref<{
	handleResultDesc: string;
	description: string;
	complaintType: string;
	workOrderNo: string;
	createTime: string;
	actualFeedBackTime: string;
}>({
	handleResultDesc: '',
	description: '',
	complaintType: '',
	workOrderNo: '',
	createTime: '',
	actualFeedBackTime: ''
});
defineOptions({ name: 'FeedBack' });
const getList = async () => {
	let data = {
		workOrderNo: route.query.workOrderId
	};
	let res = await getWordOrderListApi(data);
	if (res.bizCode == 1) {
		console.log(res);
		workOrderObj.value = res.data;
	} else {
		showToast(res.msg);
	}
};
const copy = async (text: string) => {
	try {
		await navigator.clipboard.writeText(text);
		showToast('复制成功');
	} catch (err) {
		showToast('复制失败');
		console.error('复制失败:', err);
	}
};
getList();
</script>

<style lang="less" scoped>
@import './assets/main.less';
/* 模块容器 */
.mod {
	width: 750px;
	height: 100%;
	overflow: hidden;
	//   height: 1448px;
	background-image: linear-gradient(
		180deg,
		rgba(237, 244, 252, 1) 0%,
		rgba(243, 248, 255, 1) 100%
	);
}
.feedback-module {
	display: flex;
	width: 686px;
	//   height: 1272px;
	font-family: PingFang SC;
	color: rgb(28, 88, 162);
	margin: 0 auto;
}

.feedback-container {
	display: flex;
	flex-direction: column;
	width: 686px;
	//   height: 1272px;
	//   margin: 0 auto;
	background-image: linear-gradient(
		180deg,
		rgba(219, 233, 249, 1) 0%,
		rgba(255, 244, 233, 0) 100%
	);
	border-radius: 32px;
}

/* 公共样式 */
.header-icon {
	flex-shrink: 0;
	width: 40px;
	height: 40px;
}

.header-title {
	flex-shrink: 0;
	margin-left: 24px;
	font-size: 32px;
	font-weight: 500;
	line-height: 1.44;
	color: rgb(28, 88, 162);
}

.timestamp {
	opacity: 0.5;
	font-size: 24px;
	line-height: 1.42;
	color: rgb(28, 88, 162);
}

/* 头部区域 */
.feedback-header {
	display: flex;
	align-items: center;
	align-self: flex-start;
	width: 192px;
	height: 40px;
	margin-top: 35px;
	margin-left: 32px;
}

/* 回复区域 */
.reply-section {
	display: flex;
	align-self: center;
	width: 603px;
	//   height: 492px;
	// margin-top: 8px;
	margin-left: 19px;
}

.timeline-line {
	align-self: flex-end;
	width: 2px;
	height: 100%;
	background-color: rgb(185, 209, 241);
}

.reply-content {
	display: flex;
	flex-direction: column;
	justify-content: flex-end;
	align-self: flex-start;
	width: 558px;
	// height: 425px;
	margin-left: 43px;
	margin-bottom: 76px;
	// margin-top: 16px;
}

.reply-message {
	display: flex;
	flex-direction: column;
	justify-content: center;
	flex-shrink: 0;
	width: 558px;
	min-height: 100px;
	padding: 20px 0;
	max-height: 380px;
	background-color: rgb(255, 255, 255);
	border-radius: 32px;
	box-shadow: 0px 2px 8px 0px rgba(245, 166, 35, 0.08);
	margin-top: 16px;
	// margin-bottom: 76px;
}

.message-text {
	display: -webkit-box;
	align-self: center;
	overflow: hidden;
	width: 510px;
	font-size: 28px;
	line-height: 1.2;
	color: rgb(68, 68, 68);
	word-break: break-word;
	-webkit-line-clamp: 6;
	-webkit-box-orient: vertical;
}

.message-images {
	display: flex;
	align-self: flex-start;
	width: 260px;
	height: 80px;
	margin-top: 18px;
	margin-left: 24px;
}

.message-image {
	width: 80px;
	height: 80px;
	margin-left: 10px;
}

.message-image:first-child {
	margin-left: 0;
}

/* 提交反馈区域 */
.feedback-submit {
	display: flex;
	align-items: center;
	align-self: flex-start;
	width: 192px;
	height: 40px;
	margin-top: 12px;
	margin-left: 32px;
}

.submit-time {
	align-self: center;
	width: 324px;
	margin-top: 3px;
	margin-left: -170px;
}

/* 问题详情区域 */
.issue-detail {
	display: flex;
	flex-direction: column;
	justify-content: center;
	align-items: center;
	align-self: center;
	width: 558px;
	// height: 372px;
	padding: 30px 24px;
	margin-top: 16px;
	margin-left: 64px;
	background-color: rgb(219, 233, 250);
	border-radius: 32px;
}

.detail-item {
	display: flex;
	align-items: center;
	align-self: flex-start;
	margin-left: 24px;
	margin-top: 22px;
}

.detail-item:first-child {
	width: 510px;
	// height: 117px;
	margin-top: -3px;
}

.detail-label {
	flex-shrink: 0;
	font-size: 28px;
	line-height: 1.39;
	color: rgb(28, 88, 162);
}

.detail-content {
	font-size: 28px;
	line-height: 1.39;
	color: rgb(28, 88, 162);
	white-space: wrap;
	width: 260px;
	white-space: pre-wrap;
	overflow-wrap: break-word;
	// overflow: hidden;
	// text-overflow: ellipsis;
}

.line-clamp {
	display: -webkit-box;
	overflow: hidden;
	width: 370px;
	word-break: break-all;
	-webkit-line-clamp: 3;
	-webkit-box-orient: vertical;
}

.detail-images {
	display: flex;
	width: 170px;
	height: 80px;
	margin-top: 15px;
	margin-left: -60px;
}

.detail-image {
	width: 80px;
	height: 80px;
	margin-left: 10px;
}

.detail-image:first-child {
	margin-left: 0;
}

.copy-btn {
	display: flex;
	justify-content: center;
	align-items: center;
	flex-shrink: 0;
	width: 76px;
	height: 34px;
	margin-left: 16px;
	background-color: rgb(185, 209, 241);
	border-radius: 17px;
}

.copy-text {
	font-size: 22px;
	line-height: 1.41;
	color: rgb(28, 88, 162);
}
.mod2 {
	display: flex;
	align-items: center;
	width: 686px;
	height: 148px;
	margin: 24px auto 16px auto;
}
.main_img {
	align-self: flex-start;
	width: 144px;
	height: 144px;
}
.tit {
	width: 510px;
	margin-top: 4px;
	margin-left: 32px;
	font-size: 40px;
	font-family: PingFang SC;
	font-weight: 500;
	line-height: 1.2;
	color: rgb(12, 53, 103);
}
.line2 {
	display: -webkit-box;
	overflow: hidden;
	word-break: break-all;
	webkit-line-clamp: 2;
	webkit-box-orient: vertical;
}
</style>
