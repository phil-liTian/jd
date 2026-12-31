<template>
  <div class="wrap">
    <van-cell-group>
      <van-cell v-if="ticketData.Number == 1" @click="handleReSelect" value="重新选券" is-link center>
        <template #title>
          <div :class="'ticket-icon tit_dis ' + 'tuan' + ticketData.Type">
            <i class="ticket-tuan"></i>
            <div class="subt">{{ ticketData.CVRName }}</div>
          </div>
        </template>
      </van-cell>
      <van-cell v-if="ticketData.Number > 1" title="查看券详情" :value="`x${ticketData.Number}`" is-link @click="gotoDetailPage"></van-cell>
      <van-cell title="发券备注" is-link :value="remarksText" @click="dialogObj.show = true"></van-cell>
    </van-cell-group>
    <van-cell-group inset class="martp12">
      <div class="scanbox">
        <div class="dt">扫码领券</div>
        <div class="dd">此二维码只可领取一次，扫码后请尽快确认领取</div>
        <div class="dd code">
          <van-image class="qrcode-img" :src="ticketData.QrCode" />
        </div>
        <div class="dd">
          网络不好？试试
          <span class="dis_ttt" @click="gotoQrLongPage">长效二维码</span>
        </div>
      </div>
    </van-cell-group>
    <van-cell-group inset class="martp12">
      <div class="scanbox">
        <div class="dt">指定用户发券</div>
        <div class="ssbox dd">
          <van-search v-model="searchContent" show-action left-icon="" placeholder="请输入会员卡号或者手机号码">
            <template #action>
              <div class="searchbtn" @click="searchHandler"><van-icon name="search" /></div>
            </template>
            <template #right-icon> <van-icon name="scan" @click="qrscanHandler" color="#4b9cff" /> </template>
          </van-search>
        </div>
      </div>
    </van-cell-group>
    <div class="fixb_btn">
      <div class="button btn1" @click="handlebtmBtns('over')">结束发券</div>
      <div class="button btn2" @click="handlebtmBtns('again')">再发一位</div>
    </div>
    <van-dialog v-model:show="dialogObj.show" title="发券备注" show-cancel-button @confirm="handleDialogConfirm">
      <van-cell-group inset>
        <van-field style="background: #f4f4f4" v-model="remarksText" rows="3" autosize label="" type="textarea" maxlength="50" placeholder="请输入发券备注说明（不多于50字）" show-word-limit />
        <div class="pop_sub">注意：添加发券备注后，如未选择结束发券，选择“再发一位”、“长效二维码发券”或使用“置顶用户发券”均包含发券备注。发券备注可在运营平台-猫管家发券配置-发券记录列表查看</div>
      </van-cell-group>
    </van-dialog>
  </div>
</template>
<script lang="ts" setup>
import { showConfirmDialog, showToast } from 'vant'
const use_Router = useRouter()
const route = useRoute()
const searchContent = ref('')
const dialogObj = ref({ show: false })
const getQrCode = (qrString: any) => {
  let codeStr = stringFormat('{0}service/CreateQrCode?code={1}&w={2}&h={3}', config.local, qrString, 156, 156)
  return codeStr
}
const ticketData = ref<any>({
  ID: route.query.id,
  QrCode: isNullOrEmpty(route.query.qrString) ? '' : getQrCode(route.query.qrString),
  Number: route.query.number,
  CVRName: route.query.title,
  SubTitle: route.query.subtitle,
  Type: route.query.couponType,
})
const remarksText = ref((route.query.remarksText as string) || '')
const gotoQrLongPage = () => {
  openNewPage(`${config.local}/m/butler/coupon/sendCouponLongQR?id=${ticketData.value.ID}&remarksText=${encodeURIComponent(remarksText.value)}`)
}
const searchHandler = () => {
  if (isNullOrEmpty(searchContent.value)) {
    showToast('请输入会员卡号或者手机号')
    return
  }
  openNewPage(`${config.local}/m/butler/coupon/sendCouponConfirm?id=${ticketData.value.ID}&cardphone=${encodeURIComponent(searchContent.value)}&remarksText=${encodeURIComponent(remarksText.value)}`)
}
const qrscanHandler = () => {
  scanQRCode(1, 1, '', function (result: any) {
    searchContent.value = result
    openNewPage(`${config.local}/m/butler/coupon/sendCouponConfirm?id=${ticketData.value.ID}&cardphone=${encodeURIComponent(searchContent.value)}&remarksText=${encodeURIComponent(remarksText.value)}`)
  })
}
// 发券备注
const handleDialogConfirm = () => {
  dialogObj.value.show = false
  if (!isNullOrEmpty(remarksText.value)) {
    handleSendAgain()
  }
}
const handleSendAgain = async () => {
  const res: any = await getCouponSendV2SendCouponAgainAPI({ QRID: ticketData.value.ID, Minutes: 10, IsLTQrCode: false, SendRemark: remarksText.value })
  if (res?.m === 1) {
    let { ID, QrString } = res.d
    ticketData.value.ID = ID
    ticketData.value.QrCode = getQrCode(QrString)
    setCookie('last_freeze-id', ID)
  } else {
    showConfirmDialog({
      title: '',
      message: '发券失败',
    }).then(() => {
      // on confirm
      openNewPage(`${config.local}/m/butler/coupon/sendRuleList`)
    })
  }
}
const handlebtmBtns = (type: string) => {
  if (type === 'over') {
    //结束发券
    openNewPage(`${config.local}/m/butler/home/index`)
  } else if (type === 'again') {
    //再发一位
    handleSendAgain()
  }
}
const handleReSelect = useDebounce(async () => {
  const res: any = await getCouponSendV2DoResetFrozenStockAPI({ ID: ticketData.value.ID, IsLongQrCode: false })
  if (res.m == 1) {
    openNewPage(`${config.local}/m/butler/coupon/sendRuleList?remarksText=${encodeURIComponent(remarksText.value)}`)
  }
})
const gotoDetailPage = () => {
  openNewPage(`${config.local}/m/butler/coupon/sendCouponDetail?id=${ticketData.value.ID}&remarksText=${encodeURIComponent(remarksText.value)}`)
}
</script>
<style lang="scss" scoped>
.wrap {
  margin-top: 12px;
  .tit_dis {
    display: flex;
    align-items: center;
    .subt {
      margin-left: 8px;
    }
  }
  .scanbox {
    // margin: 10px 10px 0;
    border-radius: 10px;
    background-color: #fff;
    padding: 20px 0 10px;
    text-align: center;
    .searchbtn {
      background: #4b9cff;
      color: #fff;
      size: 24px;
      padding: 0 12px;
    }
    .dis_ttt {
      color: $theme-color;
    }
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
      width: 150px;
      height: 150px;
    }
  }
  .pop_sub {
    font-size: 10px;
    color: #606266;
    margin-top: 10px;
    line-height: 16px;
  }
}
</style>
