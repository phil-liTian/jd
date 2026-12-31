<template>
	<div class="fixedcenter">
		<div class="round animated infinite">
			<img src="https://i1.mallcoo.cn/sp_mall/7bf1j653-8c6b-4205-b121-bf6d667e7f48.png" style="width:120px" />
		</div>
		<p class="word">正在为您准备精彩内容……</p>
	</div>
</template>

<script setup lang="ts">
import { useUserStore } from '@/stores/user'
import { onMounted } from 'vue'
import { useRoute } from "vue-router";
onMounted(async () => {
	let route = useRoute();
	const userStore = useUserStore()
	const AuthCode = await userStore.wxGetCode()
	const cburl = `${route.query.callbackUrl}&authcode=${AuthCode}`
	wx.miniProgram.redirectTo({
		url: cburl
	})
})
</script>

<style scoped lang="scss">
.fixedcenter {
	position: fixed;
	left: 50%;
	top: 50%;
	width: 100%;
	transform: translate(-50%, -50%);
}

.fixedcenter .word {
	margin-top: 80px;
	font-size: 14px;
	text-align: center;
	color: #666;
}

@keyframes round {
	0% {
		transform: translate3d(0)
	}

	40% {
		transform: translate3d(0, 40px, 0)
	}
}

.round {
	animation-name: round;
	transform-origin: center bottom;
	text-align: center;
}

.animated {
	animation-duration: 1s;
	animation-fill-mode: both
}

.animated.infinite {
	animation-iteration-count: infinite
}
</style>
