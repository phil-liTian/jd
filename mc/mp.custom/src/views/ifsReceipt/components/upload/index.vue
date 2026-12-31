<template>
	<div class="custom_upload">
		<div v-if="image" class="img_box">
			<img :src="image" class="img_style" />
			<i class="el-icon-delete-solid" style="cursor: pointer;" @click="delImage"></i>
		</div>
		<div v-else style="display: flex;">
			<el-button size="small" type="text" @click="onUpload">拍照</el-button>
			<el-upload class="upload-demo" action="#" :show-file-list="false" :http-request="onUploadFile">
				<el-button size="small" type="text" style="margin-left: 10px;">上传</el-button>
			</el-upload>
		</div>
		<el-dialog title="拍照" :visible.sync="value" width="950px" destroy-on-close :before-close="onCancel">
			<template v-if="!errorStatus">
				<div class="top-content">
					<video id="video" width="350px" height="350px" autoplay="autoplay" style=""></video>
					<canvas id="canvas" style="float:right;display:none;"></canvas>
					<div class="right">
						<h4 style="font-size:14px;">预览：</h4>
						<img v-if="imageBase" :src="imageBase" alt="" style="width:500px;" />
					</div>
				</div>
				<div>
					<el-button type="primary" @click="takePhoto">拍 照</el-button>
					<el-button type="primary" v-if="imageBase" @click="uploadTake">上 传</el-button>
				</div>
			</template>
			<!-- 错误时显示 -->
			<div class="modal-body photoerr" v-else>
				<ul class="photoErrTips">
					<li>拍照功能无法正常使用</li>
					<li>①在拍照功能打开时，浏览器会询问是否允许网站使用摄像头，请选择“允许”。</li>
					<li>如果禁止了，请在浏览器设置-安全与隐私-网站设置（不同浏览器路径可能不同）中，修改设置为允许。</li>
					<li>②检查是否有其他应用正在占用摄像头。</li>
					<li>③检查电脑的系统设置中，摄像头设备是否开启。</li>
				</ul>
			</div>
		</el-dialog>
	</div>

</template>
<script>
import { UpLoadDataUrl, UpLoad } from '@/api/upload'
let videoPromise = null
export default {
	data() {
		return {
			imageBase: '',
			value: false,
			errorStatus: false,
		}
	},
	props: {
		image: {
			type: String,
			default: ''
		}
	},
	methods: {
		delImage() {
			this.$emit('uploadSuccess','')
		},
		//拍照上传
		async uploadTake() {
			const formdata = new FormData
			formdata.append('fileName', 'aa.png')
			formdata.append('folder', 'sp_mall')
			formdata.append('data', this.imageBase)
			const { fullPath } = await UpLoadDataUrl(formdata)
			if (fullPath) {
				this.$emit('uploadSuccess', fullPath)
				this.onCancel()
			}

		},
		//直接上传
		async onUploadFile({ file }) {
			const formdata = new FormData
			formdata.append('fileName', file.name)
			formdata.append('folder', 'sp_mall')
			formdata.append('data', file)
			const { fullPath } = await UpLoad(formdata)
			if (fullPath) {
				this.$emit('uploadSuccess', fullPath)
			}

		},
		async onUpload() {
			this.value = true
			await this.$nextTick()
			const canvas = document.getElementById("canvas");
			const ctx = canvas.getContext('2d');
			ctx.clearRect(0, 0, canvas.width, canvas.height);
			const video = document.getElementById("video");
			videoPromise = navigator.mediaDevices.getUserMedia({
				video: { width: 4000 },
				audio: false
			});
			videoPromise.then((MediaStream) => {
				video.srcObject = MediaStream;
				video.play();
			}).catch(function (err) {
				this.errorStatus = true
			})
		},
		onCancel() {
			this.value = false
			videoPromise.then(function (MediaStream) {
				MediaStream.getTracks()[0].stop();
			})
			this.errorStatus = false
			this.imageBase = ''
		},
		takePhoto() {
			//获得Canvas对象
			const video = document.getElementById("video");
			const canvas = document.getElementById("canvas");
			const ctx = canvas.getContext('2d');
			canvas.width = video.videoWidth
			canvas.height = video.videoHeight
			ctx.drawImage(video, 0, 0, video.videoWidth, video.videoHeight);
			this.imageBase = canvas.toDataURL();
		}
	}
}
</script>
<style scoped>
.custom_upload {
	width: 100%;

	.img_box {
		/* position: relative; */
		width: 100%;
		height: 30px;
		display: flex;
		align-items: flex-end;

		.img_style {
			width: 50px;
			height: 30px;
		}
	}


	.top-content {
		display: flex;

		#video {}

		.right {
			flex-shrink: 0;
			flex: 1;
			margin-left: 20px;
		}
	}
}
</style>