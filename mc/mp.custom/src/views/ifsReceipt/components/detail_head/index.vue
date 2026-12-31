<template>
	<div class="detail_head">
		<div>{{ title }}</div>
	</div>

</template>
<script>
export default {
	props: {
		title: {
			type: String,
			default: ''
		}
	}
}
</script>
<style lang="scss" scoped>
.detail_head {
	border-bottom: 1px solid #DDDFE6;

	div {
		width: 150px;
		height: 0;
		border-bottom: 30px solid #EEEEEE;
		border-right: 17px solid transparent;
		margin-right: 10px;
		line-height: 30px;
		text-align: center;
		border-top-left-radius: 5px;
		border-top-right-radius: 30px;
	}
}
</style>