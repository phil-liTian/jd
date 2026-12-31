<template>
  <div>
    <van-popup v-model:show="orderAcceptObj.show" :round="true">
      <div class="popaccept">
        <div class="tit">受理成功</div>
        <div class="stit">订单受理成功，是否立即发货？</div>
        <div class="dinforbox">
          <div class="box_flex">
            <div class="name">{{ orderAcceptObj.name }}</div>
            <div class="addr">{{ orderAcceptObj.address }}</div>
          </div>
          <span class="fc_default copybtn" @click="handleAddreCopy('accept')">复制</span>
        </div>
        <button class="bgcolor2" @click="handelDelivery">去发货</button>
        <button class="bgcolor3" @click="orderAcceptObj.show = false">取消<em>（暂不发货）</em></button>
      </div>
    </van-popup>
    <van-popup v-model:show="pickupObj.show" :round="true">
      <div class="popaccept">
        <div class="tit">确认提货</div>
        <van-field input-align="right" center v-model="pickupObj.couponCode" label-width="48" label="提货码:" placeholder="请输入或扫描提货码"
          ><template #button>
            <van-button size="normal" icon="scan" @click="handleOffline('qrscan')"></van-button>
          </template>
        </van-field>
        <div class="veritip"><van-icon class="icon" name="warning-o" />确认提货后将无法撤销</div>
        <div class="btn_fix">
          <nut-button class="btns" type="default" size="small" @click="pickupObj.show = false">取消</nut-button>
          <nut-button class="btns" type="primary" size="small" @click="handleConfirmDialog">确定</nut-button>
        </div>
      </div>
    </van-popup>
  </div>
</template>
<script lang="ts" setup>
const use_Router = useRouter()
import { showToast } from '@nutui/nutui'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
const route = useRoute()
const emit = defineEmits(['refreshdetails'])
const orderId = ref('')
const pickupObj = ref<any>({ show: false, couponCode: route.query.couponCode || '' })
const orderAcceptObj = ref<any>({ show: false, name: '', address: '', copydata: '' })
async function handleAddreCopy(type: any) {
  try {
    await toClipboard(orderAcceptObj.value.copydata + '')
    showToast.success('复制成功')
  } catch {
    showToast.fail('复制失败')
  }
}

const handelDelivery = () => {
  const url = `${config.local}/m/butler/shopping/order/delivery?deliveryType=1&orderid=${orderId.value}`
  openNewPage(url)
  orderAcceptObj.value.show = false
}
const handleOrderAccept = async (itemdata: any) => {
  orderId.value = itemdata.ID
  const res: any = await shoppingOrderAcceptApi({ mallID: useUserStore().mid, OrderID: itemdata.ID })
  if (res.Code === 1) {
    if (itemdata.DeliverType == 1) {
      showToast.success('受理成功')
    } else {
      const name = itemdata.Receiver + ' ' + itemdata.ReceiverPhone
      const address = itemdata.Province + itemdata.City + itemdata.District + itemdata.ReceiveAddress
      orderAcceptObj.value = {
        show: true,
        name,
        address,
        isJDSend: itemdata.TransportFormType == 4,
        copydata: `${name}${address}`,
      }
    }
    emit('refreshdetails')
  } else {
    showToast.fail(res?.Message || '未受理成功')
  }
}
const handleOffline = (type: string) => {
  if (type === 'qrscan') {
    scanQRCode(1, 1, '', function (result: any) {
      pickupObj.value.couponCode = result
    })
  }
}
const handleConfirmDialog = async (type: string) => {
  if (isNullOrEmpty(pickupObj.value.couponCode)) {
    showToast.fail('请输入提货码')
    return
  }
  const res: any = await getshoppingOrderIdByCodeApi({
    sVcode: pickupObj.value.couponCode,
    mallId: useUserStore().mid,
    shopId: useUserStore().sid,
  })
  if (res.Code === 1) {
    const url = `${config.local}#shopping/order/selfExpressOrderList?sVcode=${pickupObj.value.couponCode}`
    openNewPage(url)
  } else {
    showToast.fail(res?.Message || '订单已提货')
  }
}
const handlePickupShow = () => {
  pickupObj.value.show = true
}
defineExpose({
  handleOrderAccept,
  handlePickupShow,
})
</script>
<style lang="scss" scoped>
.popaccept {
  padding: 20px 10px 14px;
  width: 300px;

  .tit {
    color: #000;
    font-size: 18px;
    text-align: center;
  }

  .stit {
    font-size: 16px;
    color: #666;
    margin-top: 12px;
    text-align: center;
  }

  [class^='bgcolor'] {
    padding: 10px 0;
    text-align: center;
    border-radius: 5px;
    color: #fff;
    margin-top: 10px;
    width: 100%;
    font-size: 16px;

    em {
      font-size: 12px;
    }
  }

  .bgcolor1 {
    background: #5aace2;
  }

  .bgcolor2 {
    background: #67c239;
  }

  .bgcolor3 {
    background: #eee;
    color: #666;
  }

  .veritip {
    color: #999;
    font-size: 12px;
    margin: 9px 0 25px;
    text-align: center;

    .icon {
      font-size: 12px;
      margin-right: 4px;
    }
  }
}

.dinforbox {
  border-radius: 6px;
  background: #f8f8f8;
  padding: 10px 12px;
  margin-top: 12px;
  display: flex;
  align-items: center;
  justify-content: space-between;

  .name {
    font-size: 14px;
    color: #333;

    .fc_default {
      font-size: 12px;
      float: right;
    }
  }

  .addr {
    font-size: 12px;
    color: #999;
    margin-top: 4px;
    line-height: 16px;
  }

  .copybtn {
    margin-left: 10px;
    color: $theme-color;
    font-size: 14px;
  }
}

.popself {
  padding: 20px 10px 18px;
}

.btn_fix {
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 12px;

  .btns {
    width: 120px;

    &_long {
      width: 320px;
      margin-top: 12px;
    }

    &:first-child {
      margin-right: 10px;
    }
  }
}
</style>
