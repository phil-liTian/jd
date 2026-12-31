<template>
	<el-dialog title="更改剩余量" :visible.sync="value" width="500px" destroy-on-close :before-close="onCancel"
		:modal="modal">
		<el-radio-group v-model="type">
			<el-radio :label="1">增加</el-radio>
			<el-radio :label="2">减少</el-radio>
		</el-radio-group>
		<el-input v-model.number="count" :maxlength="8" placeholder="大于0的整数" style="margin-top: 20px;" ></el-input>
		<span slot="footer" class="dialog-footer">
			<el-button @click="onCancel">取 消</el-button>
			<el-button type="primary" @click="onSubmit">确 定</el-button>
		</span>
	</el-dialog>

</template>
<script>
import { updateRemainCount } from '@/api/ifsReceipt-api'
let reg = /^[1-9]\d*$/
export default {
	props: {
		value: {
			type: Boolean,
			default: false
		},
		currentData: {
			type: Object,
			default: () => { }
		},
		modal: {
			type: Boolean, //是否显示遮罩
			default: true
		},
		status: {
			type: String,
			default: 'update'
		}
	},
	data() {
		return {
			type: 1,
			count: ''
		}
	},
	methods: {
		onCancel() {
			this.$emit('update:value', false)
			this.count = ''
		},
		async onSubmit() {
			if (!this.count) return this.$message.error('“剩余量”不能为空');
			if (!reg.test(this.count)) return this.$message.error('请输入大于0的整数');
			let count = 0
			if (this.type === 2) {
				//2 减少
				if (this.count > this.currentData.remainCount) return this.$message.error('输入的数值必须小于等于当前“剩余量”');
				count = -this.count
			} else {
				count = this.count
			}
			if (this.status === 'add') {
				this.$emit('update:value', false)
				this.$emit('save', {count})
				this.count = ''
				return
			}
			const { d: { bizCode, data } } = await updateRemainCount({ remainCountChange: count, id: this.currentData.id })
			if (bizCode == 1) {
				this.$emit('update:value', false)
				this.$emit('save', {data,count})
			}
			this.count = ''
		}
	}
}
</script>