<!--
 * @Author: phil
 * @Date: 2025-08-11 11:32:56
-->
<template>
	<div class="tradify-header" :style="{ 'justify-content': back ? 'space-between' : 'flex-end' }">
		<jd-button v-if="back" @click="toBack">
			<LeftOutlined />
			{{ routeName }}
		</jd-button>
		<TradifyUser />
	</div>
</template>

<script setup>
import TradifyUser from '@/views/login/components/User.vue';
import { LeftOutlined } from '@ant-design/icons-vue';
import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
const route = useRoute()
const router = useRouter()
const routeName = computed(() => route.meta.title || '')
const back = computed(() => {
	return route.path.indexOf('detail') > -1
})
const toBack = () => {
	const url = route?.meta?.backName
	url && router.push({ name: url })
}
</script>

<style scoped lang="less">
.tradify-header {
	display: flex;
	align-items: center;
	// justify-content: flex-end space-between;
	height: 60px;
	border-bottom: 1px solid #eaedf1;
	padding-right: 16px;
	padding-left: 160px;
}
</style>
