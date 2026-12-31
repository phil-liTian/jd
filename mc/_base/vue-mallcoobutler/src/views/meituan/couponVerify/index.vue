<template>
  <div class="wrap">
    <div class="handlescan">
      <div class="hd" @click="handleScan">
        <van-icon name="scan" class="hd_scan" />
        <p>扫码核销</p>
      </div>
      <div class="men-bd">
        <p class="mword">扫描券码快速核销</p>
        <div class="minboxinner">
          <div class="minbox">
            <van-field @focus="handleInputFocus(true)" @blur="handleInputFocus(false)" v-model="vcode" placeholder="请扫码或输入用户券码核销" class="mentioninpu" />
            <div v-if="inputfocus || vcode !== ''" @click="getOrderId" :class="['combtn', { disabled: vcode == '' }]">确认</div>
          </div>
        </div>
      </div>
      <p class="menlink" v-if="checkPermission('mtshop_coupon_use_list')" @click="handleGoorderList">查看核销记录<van-icon name="arrow" /></p>
    </div>
  </div>
</template>
<script lang="ts" setup>
import checkPermission from '@/utils/permission'
import { showToast } from '@nutui/nutui'
const vcode = ref('')
const route = useRoute()
const router = useRouter()
const inputfocus = ref('')
const use_Router = useRouter()
onMounted(() => {})
const getOrderId = async () => {
  const url = `${config.local}/m/butler/meituan/checkDetail?code=${vcode.value}`
  openNewPage(url)
}
const handleInputFocus = isfocus => {
  inputfocus.value = isfocus
}
const handleGoorderList = () => {
  openNewPage(`${config.local}/m/butler/meituan/verifyList`, router)
}
const handleScan = () => {
  scanQRCode(1, 1, '', function (result: any) {
    vcode.value = result
  })
}
</script>
<style lang="scss" scoped>
.wrap {
  width: 100%;
  min-width: 320px;
  margin: 0 auto;
  position: relative;
  height: 100vh;
  .handlescan {
    padding-top: 100px;
    position: relative;
    min-height: 100%;
    top: auto;
    bottom: auto;
    background: #fff;
    text-align: center;
    .hd {
      font-size: 18px;
      color: #fff;
      margin: 0 auto;
      width: 176px;
      height: 176px;
      border-radius: 100%;
      background-color: #5aace2;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      .hd_scan {
        font-size: 32px;
      }
    }
    .men-bd {
      text-align: center;
      font-size: 14px;
      margin-top: 50px;
      color: #666;
      .minboxinner {
        padding: 60px 30px;
        .minbox {
          position: relative;
          border: 1px #ccc solid;
          border-radius: 200px;
          display: flex;
          align-items: center;
          justify-content: space-between;
          padding: 6px 20px 6px 20px;
          height: 44px;
          .combtn {
            width: 80px;
            height: 40px;
            line-height: 40px;
            background: #ff8500;
            color: #fff;
            font-size: 14px;
            border-radius: 20px;
            margin-right: -14px;
            &.disabled {
              color: #666;
              background: #eee;
            }
          }
          .mentioninpu {
            font-size: 16px;
            background: #fff;
            flex: 1;
            min-width: 0;
            &::-webkit-input-placeholder {
              text-align: center;
            }
          }
        }
      }
    }
    .menlink {
      color: #999;
      font-size: 13px;
      padding: 20px 0;
    }
  }
}
</style>
