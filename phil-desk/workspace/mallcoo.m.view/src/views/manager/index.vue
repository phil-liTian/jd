<template>
  <div class="bg">
    <!-- <div class="header">
      <img class="back" src="https://i1.mallcoo.cn/sp_mall/7dsdk391-a9b5-489f-b4f3-23ee9976d942.png" />
      <span class="title">客户经理</span>
    </div> -->
    <template v-if="data.isHaveCM">
      <div class="middle">
        <div class="avater">
          <img class="img" :src="data.info.Avatar"></img>
        </div>
        <div class="careertag">
          <div class="inbox">
            <span>专属客户经理</span>
          </div>
        </div>
        <div class="info ellipsis">我是{{ data.info.NickName }}</div>
        <div class="info s">{{ data.info.Motto }}</div>
        <!-- <div class="collection">
          <img src="https://i1.mallcoo.cn/sp_mall/74sekdb9-4aa6-4765-be0a-35f1d6be73e2.png" />
          <span>{{ data.info.Land }}个赞</span>
        </div> -->
        <template v-for="(item, index) in data.info.Labels">
          <div :class="`tags t${index}`" v-if="item">{{ item }}</div>
        </template>
        
      </div>
      <div class="btm">
        <div class="top">
          <div class="box" @click="gotoMsg">
            <img src="https://i1.mallcoo.cn/sp_mall/7cs8kf4c-27a0-41e4-951d-12a1d2651eb5.png" />
            <span>给我留言</span>
          </div>
          <div class="line"></div>
          <div class="box" @click="callPhone(data.info.Mobile)">
            <img src="https://i1.mallcoo.cn/sp_mall/7ds6k5ee-1b95-4b9a-906f-88ec6cc52b56.png" />
            <span>给我来电</span>
          </div>
        </div>
        <div class="detail">
          <div style="margin-bottom: 10px">
            <img src="https://i1.mallcoo.cn/sp_mall/7as5ka2f-7fd2-4ee2-be6b-bcc3c14d6e60.png" />
            <span class="tit">详细资料</span>
          </div>
          <div v-if="data.info.Email">
            <span>邮箱：{{ data.info.Email }}</span>
          </div>
          <div v-if="data.info.WeChat || data.info.WXQRCode">
            <span>微信号：</span><span v-if="data.info.WXQRCode" @click="dialogShow=true" class="tel">添加好友</span
            ><span v-else-if="data.info.WeChat" @click="copyToClipboard">{{ data.info.WeChat }}</span>
          </div>
          <div>
            <span>说明：{{ data.info.Remark }} </span>
          </div>
        </div>
      </div>
    </template>
    <template v-else>
      <div class="nocm">
        <img src="https://i1.mallcoo.cn/sp_mall/7cs3k086-352d-4842-b1b4-0cf0c916e9bd.png" />
        <span class="tit">您还没有客户经理</span>
        <span>如需帮助，请拨打商场统一客服电话</span>
        <span class="tel" @click="callPhone(data.telphone)">{{ data.telphone }}</span>
        <div class="backbt">返回</div>
      </div>
    </template>
    <van-dialog v-model:show="dialogShow" confirm-button-text="关闭">
      <div class="dialog">
        <img :src="data.info.WXQRCode" />
        <div class="tips">长按识别二维码，添加为我好友吧</div>
      </div>
    </van-dialog>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import {  GetCMManager } from '@/api/manager'
import { MallGet } from '@/api/base'
import { useAppStore } from '@/stores/app'
import { formatImgUrl } from '@/utils/imgUtil'
const appStore = useAppStore()
import { useRoute, useRouter } from 'vue-router'
import { showToast } from 'vant'
import 'vant/es/toast/style'
import 'vant/es/dialog/style'
const router = useRoute()
const use_Router = useRouter()
const dialogShow = ref(false)
const data = reactive({
  isHaveCM: true,
  telphone: '',
  info: {},
})
const getCMManager = async () => {
  const res: any = await GetCMManager({ mallid: appStore.mid })
  if (res.m == 1) {
    data.info = res.d
    data.info.Avatar = formatImgUrl(data.info.Avatar, 160, 160, 1, 80, '_raw')
    data.info.WXQRCode = data.info.WXQRCode ? formatImgUrl(data.info.WXQRCode, 240, 240, 1, 80, '_raw') : ''
  } else {
    data.isHaveCM = false
  }
}
const mallGet = async () => {
  const res: any = await MallGet({ ID: appStore.mid })
  if (res.d) {
    data.telphone = res.d.Telphone
  }
}
const callPhone = (phone) => {
  window.location.href = `tel:${phone}`
}
const copyToClipboard = async () => {
  try {
    const textToCopy = ref(data.info.WeChat)
    await navigator.clipboard.writeText(textToCopy.value)
    showToast('复制成功')
  } catch (err) {
    showToast('复制失败')
  }
}
const gotoMsg = () => {
  use_Router.push({
    path: '/manager/message',
  })
}

onMounted(() => {
  // 初始进入后加载数据
  getCMManager()
  mallGet()
})
</script>

<style lang="scss">
.header {
  width: 100%;
  background-color: #fff;
  padding: 12px 0;
  position: relative;
  .back {
    width: 11px;
    height: 20px;
    margin-left: 14px;
  }
  .title {
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    font-size: 18px;
    color: #333;
    font-weight: 500;
  }
}
.middle {
  position: relative;
  height: 220px;
  width: 100%;
  background-image: linear-gradient(-42deg, #2d353c 0%, #1e2428 100%);
  .avater {
    position: absolute;
    margin: 35px 0 0 50%;
    transform: translateX(-50%);
    width: 86px;
    height: 86px;
    background: linear-gradient(132deg, #ffefcb 0%, #dcb669 23%, #ffefd0 44%, #d0a75f 69%, #fff6e6 100%);
    border-radius: 86px;
    .img {
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      width: 80px;
      height: 80px;
      border-radius: 80px;
    }
  }
  .careertag {
    position: absolute;
    margin: 105px 0 0 50%;
    transform: translateX(-50%);
    background-image: linear-gradient(166deg, #f2e7d9 0%, #e1cbb1 100%);
    border-radius: 19px;
    width: 60px;
    height: 20px;
    .inbox {
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      width: 57px;
      height: 17px;
      border-radius: 80px;
      background: linear-gradient(166deg, #6f6d6d 0%, #424242 100%);

      span {
        position: absolute;
        width: 100%;
        left: 50%;
        top: 50%;
        transform: translate(-50%, -50%);
        font-size: 7px;
        color: #ffe2bd;
        text-align: center;
        font-weight: 600;
      }
    }
  }
  .info {
    position: absolute;
    margin: 135px 0 0 50%;
    transform: translateX(-50%);
    font-size: 16px;
    color: #fff;
    font-weight: 600;
    text-align: center;
    &.ellipsis {
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
      width: 80%;
    }
    &.s {
      margin-top: 158px;
      font-size: 12px;
      display: -webkit-box;
      -webkit-box-orient: vertical;
      -webkit-line-clamp: 3;
      overflow: hidden;
      text-overflow: ellipsis;
    }
  }
  .collection {
    position: absolute;
    top: 158px;
    right: 17px;
    display: flex;
    flex-direction: column;
    align-items: center;
    img {
      width: 20px;
      height: 16px;
    }
    span {
      font-size: 7px;
      color: #fff;
      font-weight: 600;
      margin-top: 3px;
    }
  }
  .tags {
    position: absolute;
    background-image: linear-gradient(132deg, #a48a66 0%, #897457 100%);
    border-radius: 18px;
    padding: 3px 5px;
    font-size: 8px;
    color: #fff;
    font-weight: 600;
    &.t0 {
      top: 27px;
      right: 61px;
    }
    &.t1 {
      top: 115px;
      left: 62px;
    }
    &.t2 {
      top: 117px;
      right: 60px;
    }
    &.t3 {
      top: 29px;
      left: 62px;
    }
    &.t4 {
      top: 67px;
      left: 38px;
    }
  }
}
.btm {
  position: relative;
  background: #f5f5f5;
  height: 100%;
  border-radius: 16px 16px 0 0;
  margin-top: -18px;
  .top {
    width: 100%;
    height: 90px;
    background: #fff;
    border-radius: 16px 16px 4px 4px;
    display: flex;
    justify-content: space-evenly;
    align-items: center;
    .box {
      display: flex;
      align-items: center;
    }
    img {
      width: 40px;
      height: 40px;
    }
    span {
      font-size: 14px;
      color: #333;
      margin-left: 11px;
    }
    .line {
      width: 2px;
      height: 53px;
      background: #eee;
    }
  }
  .detail {
    background: #fff;
    margin-top: 10px;
    padding: 18px 14px;

    img {
      width: 18px;
      height: 16px;
      margin-right: 7px;
    }
    span {
      font-size: 14px;
      color: #666;
      line-height: 20px;
      &.tel {
        color: #3aa0ff;
      }
      &.tit {
        font-size: 16px;
        color: #333;
      }
    }
  }
}
.nocm {
  margin: 92px 0 0 50%;
  transform: translateX(-50%);
  display: flex;
  flex-direction: column;
  text-align: center;
  align-items: center;
  img {
    width: 109px;
    height: 82px;
    margin-bottom: 17px;
  }
  span {
    font-size: 12px;
    color: #999;
    line-height: 16px;
    &.tit {
      font-size: 14px;
      color: #333;
      margin-bottom: 5px;
    }
    &.tel {
      color: #3aa0ff;
    }
  }
  .backbt {
    border: 1px solid rgba(255, 133, 0, 1);
    border-radius: 8px;
    font-size: 16px;
    color: #ff8500;
    padding: 10px 20px;
    margin-top: 32px;
    width: 117px;
  }
}
.dialog {
  text-align: center;
  padding: 40px 10px 10px 10px;
  .tips {
    margin-top: 10px;
    color: #333;
    font-size: 14px;
  }
}

</style>
