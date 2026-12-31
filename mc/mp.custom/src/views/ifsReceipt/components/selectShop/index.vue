<template>
	<div>
		<el-button v-if="!shopName" @click="handleShowModal">选择商户</el-button>
		<span style="cursor: pointer;" v-else @click="handleShowModal">{{ shopName }}</span>
		<el-dialog title="选择商户" :visible.sync="isShow" width="1200px" @close="onClose">
			<iframe id="iframeID" v-if="isShow" style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto"
				:src="iframeUrl" @load="loadHandle"></iframe>
		</el-dialog>
	</div>
</template>
<script>
import { mapGetters } from "vuex";
// iframeUrl拼接参数说明：
// mallId: 商场ID
// status:  返回相应状态的商户列表， 默认: 正常和冻结，可选值 1:  正常  ， 0: 冻结 
// showDeleteBtn: 是否显现删除按钮， 默认：false , 可选值 ： true
// showCancelBtn: 是否显示取消按钮，默认：true, 可选值：false

// （删除按钮和取消按钮目前执行的逻辑是一样的，都会清空已选中的数据，如业务侧不想清空已选中数据，请通过 operationType 做下判断即可）

export default {
	data() {
		return {
			isShow: false,
			shopData: [],
		}
	},
	props: {
		shopName: {
			type: String,
			default: ''
		}
	},
	computed: {
		...mapGetters(["mallId"]),
		iframeUrl() {
			// 需要区分正式和测试domain https://mp-t.mallcoo.cn/a/commpage/shop?mallId=10008&status=1
			return `${process.env.VUE_APP_MPHost}a/commpage/shop?mallId=${this.mallId}&status=1`
		}
	},
	methods: {
		handleShowModal() {
			this.isShow = true
		},
		loadHandle() {
			var _iframe = document.getElementById('iframeID').contentWindow

			// 附初始值
			_iframe.postMessage(
				{
					type: 'mp-shopinfomessage',
					fromSource: {
						searchData: this.shopData,
					},
				},
				'*'
			)

			// 监听选中值
			window.addEventListener('message', this.handlerMessage)
		},
		handlerMessage(e) {
			let { type, fromSource, operationType } = e.data    // operationType返回值： 'confirm', 'cancel',  'delete', 分别对应 确定按钮，取消按钮，删除按钮
			if (type == 'mp-shopinfomessage') {
				console.log(operationType, 'fromSource')
				if (operationType === 'cancel') {
					this.isShow = false
					return
				}
				if (fromSource.length === 0) return
				if (fromSource.length > 1) {
					return this.$message.error('商户不能选多个')
				}
				// this.shopData = fromSource // 如果执行取消操作，此时不想清除已选中数据，此处不要赋值
				this.isShow = false
				this.$emit('getShop', fromSource[0])
			}
		},
		onClose() {
			window.removeEventListener('message', this.handlerMessage)
		}
	},
}
</script>