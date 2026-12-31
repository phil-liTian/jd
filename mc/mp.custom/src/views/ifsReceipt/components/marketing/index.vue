<template>
	<el-dialog :title="title" :visible.sync="isShow" width="90%" height="650px" :before-close="() => $emit('update:isShow', false)" destroy-on-close	>
		<iframe v-if="isShow" id="iframeID" style="width: 100%; min-height: 650px; border: 0 none; overflow-y: auto" :src="url"></iframe>
	</el-dialog>
</template>
<script>
export default{
	props:{
		isShow:{
			type:Boolean,
			default:false
		},
		title:{
			type:String,
			default:''
		},
		url:{
			type:String,
			default:''
		}
	},

}
</script>