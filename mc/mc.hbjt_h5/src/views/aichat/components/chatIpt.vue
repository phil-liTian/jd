<template>
	<div class="chatIpt" @click.stop>
		<div class="ipt_top" v-show="stores.chatStatus != 2">
			<div
				class="list"
				@click="commonFunctionClick(item.name)"
				v-for="item in commonFunctionArray"
				:key="item.name"
			>
				{{ item.name }}
			</div>
		</div>
		<div class="end_serve" @click="endServe" v-show="stores.chatStatus == 2">
			<div class="iconfont icona-013_tubiao_tuichu"></div>
			结束人工服务
		</div>
		<div class="ipt_main">
			<div class="ipt_content">
				<input
					class="ipt"
					v-model="ipt"
					ref="inputRef"
					@focus="handleFocus"
					@keyup.enter="sendMsg"
					type="text"
					placeholder="请在这里输入您的问题"
				/>
				<div
					@click="sendMsg"
					v-if="stores.chatStatus != 3"
					:class="['send', ipt.length > 0 ? 'active' : '']"
				>
					<div class="iconfont icona-08_tubiao_fasong"></div>
				</div>
				<div
					class="send active"
					v-if="stores.chatStatus == 3"
					@click="stopTask"
				>
					<div class="iconfont icon-stop icontubiaozantinganniukedianji"></div>
				</div>
			</div>
			<div
				@click="showMore = true"
				v-if="!showMore && stores.chatStatus == 2"
				class="add iconfont iconjia1"
			></div>
			<div
				@click="showMore = false"
				v-if="showMore && stores.chatStatus == 2"
				class="add iconfont iconclose1"
			></div>
		</div>
		<div class="extra_list" v-if="showMore && stores.chatStatus == 2">
			<div class="extra_li" @click="takePhoto">
				<div class="iconfont iconpaizhao"></div>
				<div>拍照</div>
			</div>
			<div class="extra_li" @click="uploadImage">
				<div class="iconfont icontupian"></div>
				<div>图片</div>
			</div>
			<div class="extra_li" @click="uploadFile">
				<div class="iconfont iconwenjian"></div>
				<div>文件</div>
			</div>
		</div>
		<div class="bottom_text">内容基于AI生成，仅供参考</div>
		<div
			class="bottom_serve"
			v-show="stores.chatStatus == 1"
			@click="startNewChat"
		>
			<div class="icon">
				<img
					src="https://i1.mallcoo.cn/sp_mall/8900w3bc-308a-4b02-9fac-070bed3ee2d5.png"
					alt=""
				/>
			</div>
			开启新会话
		</div>
	</div>
	<!-- ... 其他模板内容 ... -->
	<input
		type="file"
		ref="fileTakePhoto"
		style="display: none"
		@change="handleTakePhotoChange"
		accept="image/*"
		capture="environment"
	/>
	<input
		type="file"
		ref="fileInput"
		style="display: none"
		@change="handleFileChange"
		accept="*/*"
	/>
	<input
		type="file"
		ref="imageInput"
		style="display: none"
		@change="handleImageChange"
		accept="image/*"
	/>
</template>
<script setup lang="ts">
import Compressor from 'compressorjs';
const stores = useChatStatusStore();
const route = useRoute();
// const router = useRouter();
const emit = defineEmits([
	'setTop',
	'sendMsg',
	'endServe',
	'startNewChat',
	'stopTask'
]);
let ipt = ref('');
const inputRef = ref();
let showMore = ref(false);
const sendMsg = () => {
	if (ipt.value.length > 0) {
		if (stores.chatStatus == 0) {
			stores.changeChatStatus(1);
		}
		emit('sendMsg', {
			type: '1',
			value: ipt.value
		});
		ipt.value = '';
	}
	if (ipt.value) {
		emit('sendMsg', {
			type: '1',
			value: ipt.value
		});
		ipt.value = '';
	}
};
const startNewChat = () => {
	emit('startNewChat');
};
const stopTask = () => {
	emit('stopTask');
};
const commonFunctionArray = ref<{ name: string; value: string }[]>([
	{
		name: '服务区',
		value: `https://${location.hostname}/a/hbci/routerPlanner/serviceList`
		// value: 'https://m.mallcoo.cn/a/hbci/routerPlanner/serviceList'
	},
	{
		name: '高速救援',
		value: 'https://open.hbkjfz.com/highwayrescue/index.html'
	},
	{
		name: 'ETC服务',
		value: `https://${location.hostname}/a/hbci/routerPlanner/serviceList`
	},
	{
		name: '充电加油',
		value: `https://${location.hostname}/a/hbci/routerPlanner/serviceList`
	}
]);
const commonFunctionClick = (name: any) => {
	//@ts-ignore
	const wx = window.wx || {
		miniProgram: {}
	};
	if (name == '服务区') {
		// // 项目内
		// router.push({
		// 	path: `/a/hbci/routerPlanner/serviceList`,
		// 	query: {
		// 		mallId: route.query.mallId
		// 	}
		// });
		let url = `https://${window.location.hostname}/a/hbci/routerPlanner/serviceList`;
		// wx.miniProgram?.navigateTo({
		// 	url: `/pages/index/index?url=${encodeURIComponent(
		// 		`https://m.mallcoo.cn/a/custom/${route.query.mallId}/pathPlanning/index?path=${url}`
		// 	)}`
		// });
		wx.miniProgram?.navigateTo({
			url: `/views/web/index?path=${url}`
		});
	} else if (name == '高速救援') {
		window.location.href = 'https://open.hbkjfz.com/highwayrescue/index.html';
	} else if (name == 'ETC服务') {
		wx.miniProgram?.navigateTo({
			url: `/pages/index/index?url=${encodeURIComponent(
				`https://${location.hostname}/a/view/${
					route.query.mallId
				}/page/index?id=${
					location.hostname.includes('-t') ? 15041 : 32207
				}&_needlogin=1`
			)}`
		});
	} else if (name == '充电加油') {
		wx.miniProgram?.navigateTo({
			url: `/newPackage/middlePage/index`
		});
	}
};
const endServe = async () => {
	emit('endServe');
};

const fileInput = ref<HTMLInputElement | null>(null);
const imageInput = ref<HTMLInputElement | null>(null);
const fileTakePhoto = ref<HTMLInputElement | null>(null);

const takePhoto = () => {
	// 实现拍照功能
	// 实现上传图片功能
	if (fileTakePhoto.value) {
		fileTakePhoto.value.click();
	}
};

const uploadImage = () => {
	// 实现上传图片功能
	if (imageInput.value) {
		imageInput.value.click();
	}
};
const uploadFile = () => {
	// 实现上传文件功能
	if (fileInput.value) {
		fileInput.value.click();
	}
};
const uploadFileToserver = (file?: File, type = 1) => {
	// 实现上传文件功能
	if (
		file ||
		(fileInput.value &&
			fileInput.value.files &&
			fileInput.value.files.length > 0)
	) {
		const fileToUpload = file || fileInput.value!.files![0];
		const formData = new FormData();
		formData.append('file', fileToUpload);
		formData.append('folder', 'sp_mall');
		formData.append('authType', '3');
		// 这里使用 fetch API 来上传文件
		fetch(`${import.meta.env.VITE_APP_API_UPLOAD}`, {
			method: 'POST',
			body: formData,
			headers: {
				accept: '*/*',
				SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427'
			}
		})
			.then((response) => response.json())
			.then((data) => {
				console.log('文件上传成功：', data);
				// 这里可以添加上传成功后的处理逻辑，比如将文件信息添加到聊天消息中
				if (type == 1) {
					emit('sendMsg', {
						type: '1',
						value: `![图片](${data.fullPath})`
					});
				} else {
					emit('sendMsg', {
						type: '1',
						value: `[${data.fileName}.${data.fileType}](${data.fullPath})`
					});
				}
			})
			.catch((error) => {
				console.error('文件上传失败：', error);
			});
	} else {
		console.error('没有选择文件');
	}
};
const blobToFile = (blob, fileName) => {
	return new File([blob], fileName, {
		type: blob.type,
		lastModified: new Date().getTime()
	});
};
const handleImageObj = (file) => {
	new Compressor(file, {
		// 保持原始宽高比
		strict: true,
		// 自动修正照片方向
		checkOrientation: true,
		// 压缩质量，0-1之间
		quality: 0.8,
		// 成功回调
		success(result) {
			// result是处理后的Blob对象
			uploadFileToserver(blobToFile(result, file.name));
		},
		error(err) {
			console.error('图片压缩失败:', err);
		}
	});
};
const handleFileChange = (event: Event) => {
	const target = event.target as HTMLInputElement;
	if (target.files && target.files.length > 0) {
		uploadFileToserver(target.files[0], 2);
	}
};

const handleImageChange = (event: Event) => {
	const target = event.target as HTMLInputElement;
	if (target.files && target.files.length > 0) {
		handleImageObj(target.files[0]);
	}
};
const handleTakePhotoChange = (event: Event) => {
	const target = event.target as HTMLInputElement;
	if (target.files && target.files.length > 0) {
		handleImageObj(target.files[0]);
	}
};
const handleFocus = () => {
	// 延迟执行，确保在键盘弹出后执行
	setTimeout(() => {
		// emit('setTop');
		inputRef.value.scrollIntoView({
			behavior: 'smooth',
			block: 'center'
		});
	}, 300);
};
</script>
<style lang="less" scoped>
@import '../assets/font/iconfont.less';
@import '../assets/main.less';
.chatIpt {
	padding-top: 20px;
	// overflow: hidden;
	position: relative;
	.end_serve {
		margin-left: 30px;
		display: inline-flex;
		justify-content: center;
		align-items: center;
		font-family: PingFangSC-Regular;
		background: #deedff;
		border-radius: 40px;
		font-size: 26px;
		color: #ef3d1e;
		text-align: center;
		font-weight: 500;
		padding: 16px;
	}
	.ipt_top {
		display: flex;
		width: 750px;
		overflow: auto;
		padding-left: 30px;
		.list {
			flex: 0 0 auto;
			width: 172px;
			height: 64px;
			margin-right: 12px;
			display: flex;
			justify-content: center;
			align-items: center;
			background: #dbe9fa;
			border-radius: 40px;
			font-family: PingFangSC-;
			font-size: 26px;
			color: #1c58a2;
			text-align: center;
			font-weight: 500;
		}
	}
	.ipt_main {
		width: 100%;
		box-sizing: border-box;
		height: 94px;
		margin-top: 20px;
		display: flex;
		align-items: center;
		padding: 0 30px;
		.add {
			flex: 0 0 auto;
			width: 54px;
			height: 54px;
			border: 2px solid #b9d1f1;
			display: flex;
			align-items: center;
			justify-content: center;
			border-radius: 50%;
			margin-left: 16px;
			font-weight: 600;
		}
		.ipt_content {
			height: 94px;
			position: relative;
			flex: 1;
			.ipt {
				width: 100%;
				border: none;
				outline: none;
				box-sizing: border-box;
				padding-right: 84px;
				// width: 688px;
				border-radius: 47px;
				box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.07);
				height: 94px;
				background: #ffffff;
				padding-left: 38px;
				color: #b6b6b6;
				// margin-left: 30px;
				font-family: PingFangSC-Regular;
				font-size: 28px;
				color: #333333;
				font-weight: 400;
			}
			.send {
				width: 54px;
				height: 54px;
				background-image: linear-gradient(-45deg, #428aff 0%, #1c58a2 100%);
				position: absolute;
				right: 20px;
				top: 50%;
				transform: translateY(-50%);
				border-radius: 50%;
				display: flex;
				align-items: center;
				justify-content: center;
				opacity: 0.5;
				.iconfont {
					font-size: 54px;
					color: #ffffff;
				}
				.icon-stop {
					font-size: 32px;
				}
				&.active {
					opacity: 1;
				}
			}
		}
	}
}
.bottom_text {
	opacity: 0.5;
	font-family: PingFangSC-Regular;
	font-size: 20px;
	color: #1c58a2;
	text-align: center;
	font-weight: 400;
	line-height: 28px;
	margin-top: 12px;
	// padding-bottom: calc(15px + constant(safe-area-inset-bottom));
	// padding-bottom: calc(15px + env(safe-area-inset-bottom));
	padding-bottom: 15px;
}
.extra_list {
	display: flex;
	// justify-content: space-around;
	margin-top: 30px;
	padding: 0 30px;
	.extra_li {
		display: flex;
		flex-direction: column;
		align-items: center;
		font-family: PingFangSC-Regular;
		font-size: 24px;
		color: #191919;
		text-align: center;
		font-weight: 400;
		line-height: 33px;
		margin-right: 18px;
		&:last-child {
			margin-right: 0;
		}
		.iconfont {
			flex: 0 0 auto;
			width: 216px;
			height: 140px;
			// margin-right: 12px;
			display: flex;
			justify-content: center;
			align-items: center;
			border-radius: 40px;
			font-family: PingFangSC-;
			font-size: 48px;
			background: #ffffff;
			border-radius: 16px;
			margin-bottom: 12px;
		}
		.iconjilu1 {
			font-size: 38px;
		}
	}
}
.bottom_serve {
	position: absolute;
	top: -70px;
	left: 50%;
	transform: translateX(-50%);
	font-family: PingFangSC-Regular;
	font-size: 26px;
	color: #1c58a2;
	text-align: center;
	font-weight: 400;
	background: #ffffff;
	box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.07);
	border-radius: 32px;
	padding: 14px 27px;
	display: flex;
	align-items: center;
	.icon {
		margin-right: 6px;
		width: 30px;
		display: flex;
		align-items: center;
		img {
			width: 100%;
		}
		// height: 32px;
	}
}
</style>
