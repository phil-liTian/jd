<template>
  <div class="app-container" id="parent">
    <div class="mg-box" @scroll="loadImg($event)">
      <div class="mg-con-box">
        <!-- 项目基础信息 -->
        <Base />
        <!-- 项目年度贡献金额 -->
        <Yearaccount />
        <!-- 已签约产品 -->
        <Signing ref="signing" id="target" />
        <!-- 尚未签约产品 -->
        <Nosigning />
        <!-- 试用/赠送产品 -->
        <Trailgiven @probationToSignCheck="probationToSignCheck" />
        <!-- 券、活动、团购、积分换礼每月创建数 -->
        <!-- <Mounthcreate /> -->
        <!-- MP后台账号每周登录次数 -->
        <Weeklogin />
        <!-- 客户满意度评分 -->
        <Customrate />
        <!-- 客户拜访信息 -->
        <Visitinfo />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { getCurrentInstance } from '@vue/runtime-core'
import Base from './components/base.vue'
import Yearaccount from './components/yearaccount.vue'
import Signing from './components/signing.vue'
import Nosigning from './components/nosigning.vue'
import Trailgiven from './components/trailgiven.vue'
import Mounthcreate from './components/mounthcreate.vue'
import Weeklogin from './components/weeklogin.vue'
import Customrate from './components/customrate.vue'
import Visitinfo from './components/visitinfo.vue'
const { proxy } = getCurrentInstance()

const probationToSignCheck = () => {
  proxy.$refs.signing.probationToSignCheck()
  let parent = document.getElementById('parent')
  let target = document.getElementById('target')
  window.scrollTo({
    top: target.offsetTop - parent.offsetTop,
    behavior: 'smooth',
  })
}
const loadImg = (event) => {
  let el = event.target
  console.log(el)
  if (Math.ceil(el.scrollTop + el.clientHeight) >= el.scrollHeight) {
    console.log('处于滚动条底部')
  }
}
</script>
