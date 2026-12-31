<template>
  <div class="ert-page-body">
    <div v-show="!pageLoading">
      <div class="ert-header">
        <div class="ert-logos">
          <img class="ert-logo" src="https://i1.mallcoo.cn/sp_mall/78hc39e9-64a9-4d05-a944-8779d6a44f47.png" alt="" />
          <img class="ert-mall-logo" :src="ertConfig.MallLogo" alt="" />
        </div>
        <img class="ert-name" src="https://i1.mallcoo.cn/sp_mall/7eh8387f-1a73-413d-8cfb-18e526be9c61.png" alt="" />
        <div class="ert-mall-name">{{ ertConfig.MallName }}</div>
      </div>

      <div class="ert-main ert-main--nologin" v-if="loginType === 0">
        <div class="ert-section">
          <div class="ert-section-name ert-section-name--sm"><span class="ert-section-text1">享道</span><span class="ert-section-text2">新用户</span></div>
          <div class="ert-section-bar ert-section-bar--sm">
            <div class="ert-section-bar-icon">赠送</div>
            <div class="ert-section-bar-text">{{ ertConfig.NewUserName }}</div>
          </div>
          <div class="ert-section-rule ert-section-rule--sm">{{ ertConfig.NewUserDesc }}</div>
        </div>

        <div class="ert-section-line"></div>

        <div class="ert-section">
          <div class="ert-section-name ert-section-name--sm"><span class="ert-section-text1">享道</span><span class="ert-section-text2">老用户</span></div>
          <div class="ert-section-bar ert-section-bar--sm">
            <div class="ert-section-bar-icon">赠送</div>
            <div class="ert-section-bar-text">{{ ertConfig.OldUserName }}</div>
            <img class="ert-section-bar-img" src="https://i1.mallcoo.cn/sp_mall/7bh035bf-083d-4a85-9049-c8bd30456edb.png" alt="" />
          </div>
          <div class="ert-section-rule ert-section-rule--sm">
            {{ ertConfig.OldUserDesc }}
          </div>
        </div>
      </div>

      <div class="ert-main" v-if="loginType === 1 && userType">
        <div class="ert-section" v-if="userType === 1">
          <div class="ert-section-name ert-section-name--lg"><span class="ert-section-text2">享道新用户</span></div>
          <div class="ert-section-bar ert-section-bar--lg">
            <div class="ert-section-bar-icon">赠送</div>
            <div class="ert-section-bar-text">{{ ertConfig.NewUserName }}</div>
          </div>
          <div class="ert-section-rule ert-section-rule--lg">
            {{ ertConfig.NewUserDesc }}
          </div>
        </div>

        <div class="ert-section" v-if="userType === 2">
          <div class="ert-section-name ert-section-name--lg"><span class="ert-section-text2">享道老用户</span></div>
          <div class="ert-section-bar ert-section-bar--lg">
            <div class="ert-section-bar-icon">赠送</div>
            <div class="ert-section-bar-text">{{ ertConfig.OldUserName }}</div>
          </div>
          <div class="ert-section-rule ert-section-rule--lg">
            {{ ertConfig.OldUserDesc }}
          </div>
        </div>
      </div>

      <div class="ert-footer" v-if="loginType === 0 || (loginType === 1 && userType)">
        <div class="ert-button" @click="handleGet">
          点击领取
          <div class="ert-hand-icon"></div>
        </div>
      </div>
    </div>
  </div>

  <!-- 领取成功弹窗 -->
  <div class="ert-mask" v-if="showSuccessDialog" @touchmove.prevent></div>
  <div class="ert-dialog" v-if="showSuccessDialog" @touchmove.prevent>
    <div class="ert-dialog-header">
      <img class="ert-success-img" src="https://i1.mallcoo.cn/sp_mall/7bh035bf-083d-4a85-9049-c8bd30456edb.png" alt="" />
    </div>
    <div class="ert-dialog-body">
      <div class="ert-success-title">领取成功</div>
      <div class="ert-success-desc">
        <div>权益已领取到</div>
        <div class="ert-user-mobile">{{ formatMobile(mobile) }}</div>
        <div>享道出行账号中</div>
      </div>
    </div>
    <div class="ert-dislog-footer ert-dislog-footer--success">
      <div class="ert-button" v-if="isWxMPH5" @click="handleGoTo">去享道出行使用</div>
      <div class="ert-button" v-else>
        <wx-open-launch-weapp
          style="position: absolute; top: 0; left: 0; width: 100%; height: 100%"
          id="launch-btn"
          :appid="ertConfig.AppId"
          :path="ertConfig.Path"
          ><component :is="'script'" type="text/wxtag-template" style="display: block">
            <div style="position: absolute; top: 0; left: 0; width: 100%; height: 100%"></div>
          </component>
        </wx-open-launch-weapp>
        去享道出行使用
      </div>
      <div class="ert-cancel-text"><span @click="showSuccessDialog = !showSuccessDialog">稍后再用</span></div>
    </div>
    <div class="ert-dialog-close" @click="showSuccessDialog = !showSuccessDialog"><span class="close-x-icon"></span></div>
  </div>

  <!-- 领取失败弹窗 -->
  <div class="ert-mask" v-if="showFailDialog" @touchmove.prevent></div>
  <div class="ert-dialog" v-if="showFailDialog" @touchmove.prevent>
    <div class="ert-dialog-header">
      <img class="ert-fail-img" src="https://i1.mallcoo.cn/sp_mall/76h33fcf-042c-455a-b802-296e9a201283.png" alt="" />
    </div>
    <div class="ert-dialog-body">
      <div class="ert-fail-title">领取失败</div>
      <div class="ert-fail-desc">
        <div>{{ errorTip }}</div>
      </div>
    </div>
    <div class="ert-dislog-footer ert-dislog-footer--fail">
      <div class="ert-button" @click="handleGoBack">点击返回</div>
    </div>
    <div class="ert-dialog-close" @click="showFailDialog = !showFailDialog"><span class="close-x-icon"></span></div>
  </div>
</template>

<script lang="ts" setup>
import { showToast } from 'vant'
import { formatImgUrl } from '@/utils/imgUtil'
import { goAuthPage, goBack } from '@/utils/route'
import { GetConfigInfo, GetFirstOrder, GetCoupon } from '@/api/park'
import { ref, reactive, onMounted, nextTick } from 'vue'
import { useUserStore } from '@/stores/user'
import { useAppStore } from '@/stores/app'

const userStore = useUserStore()
const appStore = useAppStore()

// 手机号bugFixed
let realMobile = userStore.mobile || ''
if(realMobile) {
  const match = realMobile.match(/(\d+)&/)
  if (match) {
    realMobile = match[1]
  }
}


const loginType = ref(-1)
const showSuccessDialog = ref(false)
const showFailDialog = ref(false)
const userType = ref(0) // 用户类型： 1:新用户 2：老用户
const mobile = ref(realMobile) // 用户手机号
const errorTip = ref('')
const pageLoading = ref(true) // 防止页面抖动
const isApply = ref(false) // 是否申请中

// 享道出行配置
const ertConfig = reactive({
  MallID: '',
  MallName: '',
  MallLogo: '',
  NewUserName: '',
  NewUserDesc: '',
  OldUserName: '',
  OldUserDesc: '',
  AppId: '',
  Path: '',
})

const isWxMPH5 = ref(appStore.isWxMPH5)

const handleGoTo = () => {
  wx.miniProgram.navigateTo({
    url: `/pages/redirect/redirect?mallId=${appStore.mid}&appId=${ertConfig.AppId}&path=${encodeURIComponent(ertConfig.Path)}`,
  })
}

const handleGoBack = () => {
  showFailDialog.value = false
  goBack()
}

const handleGet = () => {
  if (loginType.value === 0) {
    goAuthPage({
      url: location.href,
    })
  } else if (loginType.value == 1) {
    getCoupon()
  }
}

const getConfigInfo = () => {
  return new Promise<void>(async (resolve) => {
    try {
      const res: any = await GetConfigInfo({
        MallID: appStore.mid,
      })
      if (res.m === 1) {
        if (res.d) {
          res.d.MallLogo = formatImgUrl(res.d.MallLogo, 121, 48, 3, 80, '_raw')
        }
        Object.assign(ertConfig, res.d || {})
      }
    } catch(e) {}
    resolve()
  })
}

// 领取权益
const getCoupon = async () => {
  if (isApply.value) return
  isApply.value = true
  try {
    const res: any = await GetCoupon({
      MallID: appStore.mid,
      Mobile: mobile.value,
    })
    if (res.m === 1) {
      showSuccessDialog.value = !showSuccessDialog.value
    } else {
      showFailDialog.value = !showFailDialog.value
      errorTip.value = res.e
    }
  } catch (e) {
    showToast('网络请求异常，请稍后重试')
  }
  isApply.value = false
}

// 获取用户类型
const getFirstOrder = () => {
  return new Promise<void>(async (resolve) => {
    if (userStore.token) {
      try {
        const res: any = await GetFirstOrder({
          MallID: appStore.mid,
          Mobile: mobile.value,
        })
        if (res.m === 1) {
          loginType.value = 1
          userType.value = res.d.userType
        } else if (res.m === 320 || res.m === 311) {
          loginType.value = 0
        }
      } catch(e) {}
    } else {
      loginType.value = 0
    }
    resolve()
  })
}

// 手机号脱敏
const formatMobile = (str: string) => {
  return str.replace(/^(.{3})(?:\d+)(.{4})$/, '$1****$2')
}

onMounted(() => {
  Promise.all([getConfigInfo(), getFirstOrder()]).then(async () => {
    await nextTick()
    pageLoading.value = false
  })
})
</script>

<style lang="scss" scoped>
$ert-color1: #f93e00;
$ert-color2: #056d63;
$ert-color3: #ffe640;
$ert-color4: #f99000;

@font-face {
  font-family: 'Lenovo-XiaoxinChaokuGB';
  src: url('/src/assets/fonts/Lenovo-XiaoxinChaokuGB.ttf') format('truetype');
}

@function px_2_vw($px) {
  @return calc($px / 750 * 100vw);
}

@keyframes fingerHandle {
  0% {
    transform: none;
  }
  70% {
    transform: scale3d(0.8, 0.8, 0.8);
  }
  100% {
    transform: none;
  }
}
@keyframes circleHide {
  0% {
    opacity: 0;
    transform: scale3d(0, 0, 0);
  }
  70% {
    opacity: 1;
    transform: scale3d(1.2, 1.2, 1.2);
  }
  100% {
    opacity: 0;
    transform: scale3d(0, 0, 0);
  }
}

.ert-page-body {
  position: relative;
  min-height: 100vh;
  background-image: url(https://i1.mallcoo.cn/sp_mall/7dh63522-cb08-495f-b4e4-62489fa09b2f.png);
  background-color: #3ad1cc;
  background-repeat: no-repeat;
  background-size: 100vw auto;
  padding-bottom: px_2_vw(96);
}

.ert-header {
  padding-top: px_2_vw(108);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  width: 100%;
  .ert-logos {
    img {
      height: px_2_vw(48);
      object-fit: contain;
    }
    .ert-logo {
      margin-right: px_2_vw(17);
    }
  }
  .ert-name {
    width: px_2_vw(330);
    margin-top: px_2_vw(40);
  }
  .ert-mall-name {
    margin-top: px_2_vw(2);
    font-size: px_2_vw(48);
    font-weight: 600;
    color: $ert-color2;
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;
    max-width: 92%;
  }
}

.ert-main {
  position: relative;
  width: px_2_vw(686);
  margin: px_2_vw(362) auto px_2_vw(64);
  padding-bottom: px_2_vw(64);
  border-bottom-left-radius: px_2_vw(48);
  border-bottom-right-radius: px_2_vw(48);

  &::before {
    content: '';
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: px_2_vw(196);
    background-repeat: no-repeat;
    background-size: cover;
    background-image: url(https://i1.mallcoo.cn/sp_mall/7fh53262-1456-4de8-a15d-7fce4e8a9cfb.png);
  }
  &::after {
    content: '';
    position: absolute;
    left: 0;
    width: 100%;
    bottom: 0;
    box-sizing: border-box;
    top: px_2_vw(196);
    border-style: solid;
    border-color: rgba(#fff, 0.7);
    border-width: 0 px_2_vw(4) px_2_vw(4) px_2_vw(4);
    border-bottom-left-radius: px_2_vw(48);
    border-bottom-right-radius: px_2_vw(48);
    background-image: linear-gradient(180deg, #ffedda 0%, #ffffff 100%);
  }

  &--nologin {
    margin-top: px_2_vw(107);
    margin-bottom: px_2_vw(40);
    &::before {
      background-image: url(https://i1.mallcoo.cn/sp_mall/76h53bc0-cf29-406a-850a-1686a45cfa07.png);
    }
  }

  .ert-section {
    &:first-child {
      padding-top: px_2_vw(116);
    }
  }
}

.ert-section {
  padding: 0 px_2_vw(28);
  position: relative;
  z-index: 1;

  &:first-child {
    padding-top: px_2_vw(103);
  }
  .ert-section-name {
    font-weight: 400;
    font-family: 'Lenovo-XiaoxinChaokuGB';
    letter-spacing: px_2_vw(2);
    &--sm {
      font-size: px_2_vw(64);
    }
    &--lg {
      font-size: px_2_vw(70);
    }
    .ert-section-text1 {
      color: $ert-color2;
    }
    .ert-section-text2 {
      position: relative;
      background-image: linear-gradient(to left, $ert-color1, $ert-color4);
      background-clip: text;
      -webkit-text-fill-color: transparent;
      &::after {
        content: '';
        position: absolute;
        bottom: 0;
        left: 0;
        width: 100%;
        height: px_2_vw(18);
        background-color: $ert-color3;
        z-index: -1;
        border-radius: px_2_vw(8);
      }
    }
  }
  .ert-section-bar {
    position: relative;
    display: flex;
    align-items: center;
    margin-top: px_2_vw(30);
    border-radius: px_2_vw(24);
    background: #cfece3;

    &--sm {
      height: px_2_vw(82);
      .ert-section-bar-icon {
        width: px_2_vw(180);
        height: px_2_vw(82);
        background-size: px_2_vw(180) auto;
        font-size: px_2_vw(48);
        padding-left: px_2_vw(32);
        background-image: url(https://i1.mallcoo.cn/sp_mall/74he3adf-1d33-40b1-a7e0-8836727d364a.png);
      }
      .ert-section-bar-text {
        font-size: px_2_vw(32);
      }
    }

    &--lg {
      height: px_2_vw(96);
      .ert-section-bar-icon {
        width: px_2_vw(210);
        height: px_2_vw(96);
        background-size: px_2_vw(210) auto;
        font-size: px_2_vw(56);
        padding-left: px_2_vw(35);
        background-image: url(https://i1.mallcoo.cn/sp_mall/70hd3ccb-5853-445c-a951-7a82f77861ac.png);
      }
      .ert-section-bar-text {
        font-size: px_2_vw(36);
      }
    }

    .ert-section-bar-icon {
      display: flex;
      align-items: center;
      font-weight: 400;
      color: $ert-color2;
      letter-spacing: px_2_vw(1.75);
      background-repeat: no-repeat;
      box-sizing: border-box;
      font-family: 'Lenovo-XiaoxinChaokuGB';
    }
    .ert-section-bar-text {
      flex: 1;
      min-width: 0;
      font-weight: 600;
      color: $ert-color2;
      text-align: center;
    }

    .ert-section-bar-img {
      position: absolute;
      bottom: 75%;
      right: px_2_vw(62);
      width: px_2_vw(127);
      z-index: -1;
    }
  }

  .ert-section-rule {
    &--sm {
      font-size: px_2_vw(26);
    }
    &--lg {
      font-size: px_2_vw(28);
    }
    font-weight: 400;
    color: #15675f;
    text-align: justify;
    line-height: px_2_vw(40);
    margin-top: px_2_vw(24);
    word-break: break-all;
    white-space: pre-line;
  }
}

.ert-footer {
  padding: 0 px_2_vw(32);
}

.ert-button {
  position: relative;
  height: px_2_vw(96);
  background-image: linear-gradient(90deg, #f99000 0%, #f93800 100%);
  border: px_2_vw(4) solid #ffe640;
  box-shadow: 0 px_2_vw(10) 0 0 #ffe640;
  border-radius: px_2_vw(48);
  color: #fff6f6;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: px_2_vw(48);
  letter-spacing: px_2_vw(4);
  font-weight: 400;
  font-family: 'Lenovo-XiaoxinChaokuGB';
  cursor: pointer;
}

.ert-hand-icon {
  position: absolute;
  right: px_2_vw(48);
  bottom: px_2_vw(-60);
  width: px_2_vw(116);
  height: px_2_vw(116);
  background: url(https://i1.mallcoo.cn/sp_mall/77hb3e95-f362-4332-bc36-d66f5eccf33e.png) center center / 100% auto no-repeat;
  animation: fingerHandle 1s ease infinite both;
}

.ert-section-line {
  position: relative;
  height: px_2_vw(2);
  margin: px_2_vw(40) px_2_vw(32) px_2_vw(48);
  background: #e9dccf;
  z-index: 1;
}

.ert-mask {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(#000, 0.5);
  z-index: 1000;
}

.ert-dialog {
  position: fixed;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  z-index: 1001;
  background-image: linear-gradient(180deg, #ffe9d4 0%, #ffffff 100%);
  border: px_2_vw(4) solid rgba(#fff, 0.7);
  border-radius: px_2_vw(48);
  width: px_2_vw(622);
  user-select: none;
  -webkit-user-drag: none;
  &::before {
    content: '';
    position: absolute;
    top: px_2_vw(32);
    right: 0;
    width: px_2_vw(136);
    height: px_2_vw(170);
    background-image: url(https://i1.mallcoo.cn/sp_mall/7ch833da-0e0c-442d-858c-863f96de3b40.png);
    background-size: cover;
    background-repeat: no-repeat;
    z-index: -1;
  }
  .ert-dialog-header {
    position: relative;
    img {
      position: absolute;
      left: 50%;
      transform: translateX(-50%);
      pointer-events: none;
      user-select: none;
      -webkit-user-drag: none;
      &.ert-success-img {
        top: px_2_vw(-79);
        width: px_2_vw(138);
      }

      &.ert-fail-img {
        top: px_2_vw(-71);
        width: px_2_vw(152);
      }
    }
  }
  .ert-dialog-body {
    padding-top: px_2_vw(109);
    .ert-success-title {
      color: #f94200;
      font-size: px_2_vw(72);
      font-family: 'Lenovo-XiaoxinChaokuGB';
      text-align: center;
    }
    .ert-fail-title {
      color: #056d63;
      font-size: px_2_vw(72);
      font-family: 'Lenovo-XiaoxinChaokuGB';
      text-align: center;
    }
    .ert-success-desc {
      margin-top: px_2_vw(40);
      font-size: px_2_vw(30);
      color: #a15033;
      text-align: center;
      font-weight: 400;
      word-break: break-all;
      div:not(:first-child) {
        margin-top: px_2_vw(16);
      }
      .ert-user-mobile {
        font-size: px_2_vw(40);
        color: #f94200;
        font-weight: 600;
      }
    }
    .ert-fail-desc {
      margin-top: px_2_vw(40);
      font-size: px_2_vw(30);
      color: #056d63;
      text-align: center;
      font-weight: 400;
      word-break: break-all;
    }
  }

  .ert-dislog-footer {
    margin-top: px_2_vw(64);
    &--success {
      margin-bottom: px_2_vw(64);
    }
    &--fail {
      margin-bottom: px_2_vw(74);
    }
    .ert-button {
      width: px_2_vw(526);
      margin: 0 auto;
    }
    .ert-cancel-text {
      margin-top: px_2_vw(48);
      font-size: px_2_vw(30);
      color: #f95d00;
      font-weight: 600;
      text-align: center;
    }
  }

  .ert-dialog-close {
    position: absolute;
    bottom: px_2_vw(-184);
    left: 50%;
    transform: translateX(-50%);
    display: flex;
    align-items: center;
    justify-content: center;
    width: px_2_vw(104);
    height: px_2_vw(104);
    border-radius: 50%;
    background-color: rgba(#2b2f32, 0.6);
    cursor: pointer;
    .close-x-icon {
      position: relative;
      width: px_2_vw(50);
      height: px_2_vw(50);
    }
    .close-x-icon:before,
    .close-x-icon:after {
      content: '';
      position: absolute;
      top: 50%;
      left: 0;
      width: 100%;
      height: px_2_vw(4);
      background-color: rgba(#fff, 0.7);
    }
    .close-x-icon:before {
      transform: rotate(45deg);
    }
    .close-x-icon:after {
      transform: rotate(-45deg);
    }
  }
}
</style>
