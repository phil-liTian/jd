<template>
  <div class="wrap">
    <van-cell-group inset>
      <div class="scanbox">
        <div class="dt">扫码领券</div>
        <div class="dd">
          <div>此二维码只可领取一次，拍照后请在有效期内</div>
          <div>使用<span class="f-orange">微信扫一扫</span>，右上角相册选择照片扫码</div>
        </div>
        <div class="dd code">
          <img class="qrcode-img" :src="ticketData.QrCode" />
        </div>
        <div class="dd">
          二维码有效期至<span class="f-orange">{{ ticketData.CVRValidity }}</span>
        </div>
      </div>
    </van-cell-group>
    <van-cell-group inset title="扫码领取下列优惠券 数量有限领完即止" class="martp12">
      <van-cell :value="`x${item.PutCount}`" center v-for="(item, index) in list" :key="index">
        <template #title>
          <div :class="'ticket-icon tit_dis ' + 'tuan' + item.Type">
            <i class="ticket-tuan"></i>
            <div class="sub_dis">
              <div>{{ item.CVRName }}</div>
              <div class="subt">{{ item.CouponDesc }}</div>
            </div>
          </div>
        </template>
      </van-cell>
    </van-cell-group>
    <div class="fixb_btn">
      <div class="button btn1" @click="handlebtmBtns('cancel')">放弃发券</div>
      <div class="button btn2" @click="handlebtmBtns('back')">已投放</div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
const use_Router = useRouter()
const route = useRoute()
const ticketData = ref<any>({
  ID: '',
  CVRValidity: '',
  QrCode: '',
  remarksText: route.query.remarksText,
})
const list = ref<any>([])
const getQrCode = (qrString: any) => {
  let codeStr = stringFormat('{0}service/CreateQrCode?code={1}&w={2}&h={3}', config.m2domain, qrString, 156, 156)
  return codeStr
}
const getData = async () => {
  const res: any = await getCouponSendV2SendCouponAgainAPI({ QRID: route.query.id, IsLTQrCode: true, SendRemark: ticketData.value.remarksText })
  if (res?.m === 1 && !isNullOrEmpty(res?.d)) {
    let { ID, CouponRecordList, QrCodeValidity, QrString } = res.d
    ticketData.value.ID = ID
    ticketData.value.QrCode = getQrCode(QrString)
    if (QrCodeValidity) {
      ticketData.value.CVRValidity = dayjs(QrCodeValidity).format('YYYY年MM月DD日')
      if (CouponRecordList && CouponRecordList.length) {
        list.value = CouponRecordList
      }
      setCookie('last_freeze-id', ID)
    }
  }
}
const handlebtmBtns = async (type: string) => {
  if (type === 'cancel') {
    // 放弃发券
    const res: any = await getCouponSendV2DoResetFrozenStockAPI({ ID: ticketData.value.ID, IsLongQrCode: false })
    if (res.m == 1) {
      use_Router.go(-1)
    }
  } else {
    use_Router.go(-1)
  }
}
onMounted(() => {
  getData()
})
</script>
<style lang="scss" scoped>
.wrap {
  margin-top: 12px;
  .tit_dis {
    display: flex;
    align-items: center;
    min-width: 300px;
    .sub_dis {
      display: flex;
      flex-direction: column;
      margin-left: 8px;
      .subt {
        color: #999;
        font-size: 12px;
      }
    }
  }
  .scanbox {
    margin: 10px 10px 0;
    border-radius: 10px;
    background-color: #fff;
    padding: 20px 0 10px;
    text-align: center;
  }
  .scanbox .dt,
  .scanbox .dd {
    margin-bottom: 10px;
  }
  .scanbox .dt {
    color: #000;
    font-size: 16px;
  }
  .scanbox .dd {
    color: #666;
  }
  .scanbox .code {
    margin: 15px 0;
    .qrcode-img {
      width: 156px;
      height: 156px;
    }
  }
}
.f-orange {
  color: #fe8b17;
}
</style>
