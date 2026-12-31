<template>
  <div class="wrap">
    <div class="handlescan">
      <div class="hd" @click="handleScan">
        <van-icon name="scan" class="hd_scan" />
        <p>扫码核销</p>
      </div>
      <div class="men-bd">
        <p class="mword">扫描提货码快速核销</p>
        <div class="minboxinner">
          <div class="minbox">
            <van-field @focus="handleInputFocus(true)" @blur="handleInputFocus(false)" v-model="vcode" type="number" placeholder="请输入自提码" class="mentioninpu" />
            <button v-if="inputfocus || vcode !== ''" @click="getOrderId" :class="['combtn', { disabled: vcode == '' }]">确认</button>
          </div>
        </div>
      </div>
      <p class="menlink" @click="handleGoorderList">查看自提订单列表<van-icon name="arrow" /></p>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
const vcode = ref('')
const inputfocus = ref('')
const use_Router = useRouter()
onMounted(() => {})
const getOrderId = async () => {
  const res: any = await shoppingBaseCodeGetOrderDetailsApi({
    sVcode: vcode.value,
    mallId: useUserStore().mid,
    shopId: useUserStore().sid,
  })
  if (res?.Code === 1) {
    if (res?.Data?.UnPickUpList) {
      openNewPage(`${config.local}#shopping/order/selfExpressOrderList?sVcode=${encodeURIComponent(vcode.value)}`)
    } else {
      showToast.fail(res?.Message || '订单已提货')
    }
  } else {
    showToast.fail(res?.Message || '券码错误，请核准后尝试')
  }
}
const handleGoorderList = () => {
  openNewPage(`${config.local}#shopping/order/orderManager?deliveryTypeInfor=1`)
}
const handleInputFocus = isfocus => {
  inputfocus.value = isfocus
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
        padding: 60px 50px;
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
