<template>
	<div>
		<div class="mg-tit-bar custom_style">
			{{ title || $route.meta.title }}
		</div>
		<div class="mg-tit-bar-custom" v-if="$slots.default">
			<slot></slot>
		</div>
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
<style scoped>
.custom_style {
	font-size: 18px;
	color: rgb(102, 102, 102);
	font-weight: 600;
}

.mg-tit-bar-custom {
	border-bottom: 1px solid #e4e7ed;
	padding: 15px 20px;
}
</style>
