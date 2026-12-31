<!--
 * @Author: phil
 * @Date: 2026-12-14 17:45:47
-->
<template>
  <div class="fixedcenter" :class="{ 'fixedcenter-gif-mid': isGifMid }">
    <div class="round" :class="{ animated: !isGifMid, infinite: !isGifMid }">
      <img v-if="isGifMid" :src="gifUrl" style="width: 206px" />
      <img v-else src="https://i1.mallcoo.cn/sp_mall/7bf1j653-8c6b-4205-b121-bf6d667e7f48.png" style="width: 120px" />
    </div>
    <p v-if="!isGifMid" class="word">正在为您准备精彩内容……AuthCode: {{ authCodeResult }}callbackUrl: {{ route.query.callbackUrl }}</p>
    <p style="overflow-wrap: anywhere">AuthCode: {{ authCodeResult }}</p>
    <p style="overflow-wrap: anywhere">callbackUrl: {{ route.query.callbackUrl }}</p>
    <p v-if="redirectError" style="color: #d93025; white-space: pre-wrap; overflow-wrap: anywhere">跳转失败：{{ redirectError }}</p>
  </div>
</template>

<script setup lang="ts">
import { useUserStore } from '@/stores/user'
import { nextTick, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'

const GIF_MIDS = ['12788', '12789']
const gifUrl = 'https://i1.mallcoo.cn/mc/83f6s225-5986-4b5f-835a-2ed5da8600e1_800x1_3_0_0.gif'
const route = useRoute()
const isGifMid = ref(GIF_MIDS.includes(route.query.mid as string))
const authCodeResult = ref('获取中…')
const redirectError = ref('')

onMounted(async () => {

	
  const userStore = useUserStore()
  const AuthCode = await userStore.wxGetCode()
  authCodeResult.value = String(AuthCode)
  await nextTick()
	console.log('AuthCode', AuthCode);

  const cburl = `${route.query.callbackUrl}&authcode=${AuthCode}`
  wx.miniProgram.redirectTo({
    url: cburl,
    fail: (error: unknown) => {
      redirectError.value = JSON.stringify(error, null, 2) ?? String(error)
    },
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

.fixedcenter-gif-mid {
	left: 0;
	top: 0;
	width: auto;
	right: 0;
	bottom: 0;
	transform: none;
	display: flex;
	flex-direction: column;
	justify-content: center;
	align-items: center;
	background: #fcfcfc;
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
