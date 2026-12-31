<template>
  <div class="wrap">
    <van-cell-group inset v-if="list.length" :title="queryObj.isSuccess ? '发券成功' : '发券失败'">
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
    <div v-if="queryObj.showPage && list.length < 1" class="no-data-con">
      <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
      <span class="no-data-text">无效操作，请重新选择优惠券发放！</span>
    </div>
    <div class="fixb_btn">
      <div class="button btn1" @click="handlebtmBtns('home')">返货首页</div>
      <div class="button btn2" @click="handlebtmBtns('again')">再发一位</div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { showToast, showConfirmDialog } from 'vant'
const use_Router = useRouter()
const route = useRoute()
const queryObj = ref({
  id: route.query.id || '',
  cardphone: (route.query.cardphone as string) || '',
  remarksText: (route.query.remarksText as string) || '',
  successURL: `${config.local}/m/butler/coupon/sendRuleList`,
  isSuccess: false,
  showPage: false,
})
const list = ref<any>([])

onMounted(() => {
  sendCouponResult()
})
const handlebtmBtns = (type: string) => {
  if (type === 'over') {
    //结束发券
    openNewPage(`${config.local}/home/index`)
  } else if (type === 'again') {
    //再发一位
    handleSendAgain()
  }
}
const handleSendAgain = async () => {
  const res: any = await getCouponSendV2SendCouponAgainAPI({ QRID: queryObj.value.id, Minutes: 10, IsLTQrCode: false, SendRemark: queryObj.value.remarksText })
  if (res?.m === 1) {
    let { ID, QrString, CouponRecordList } = res.d
    let number = CouponRecordList.reduce((prev: any, current: any, next: any) => {
      return prev + current.PutCount
    }, 0)
    setCookie('last_freeze-id', ID)
    if (number == 1) {
      const dres: any = await getCouponSendV2GetCouponListAPI({ ID, IsLongQrCode: false })
      if (dres?.m === 1 && dres?.d) {
        let { CouponRecordList } = dres.d
        let title = ''
        let subTitle = ''
        let type = ''
        if (CouponRecordList && CouponRecordList.length) {
          let { CVRName, SubTitle, Type } = CouponRecordList[0]
          title = CVRName
          subTitle = SubTitle || ''
          type = Type
        }
        openNewPage(
          `${config.local}/m/butler/coupon/sendCouponQR?id=${ID}&qrString=${encodeURIComponent(QrString)}&number=${number}&title=${encodeURIComponent(title)}&subtitle=${encodeURIComponent(
            subTitle
          )}&couponType=${type}&remarksText=${encodeURIComponent(queryObj.value.remarksText)}`,
          use_Router
        )
      }
    } else {
      openNewPage(`${config.local}/m/butler/coupon/sendCouponQR?id=${ID}&qrString=${encodeURIComponent(QrString)}&number=${number}&remarksText=${encodeURIComponent(queryObj.value.remarksText)}`)
    }
  } else {
    showConfirmDialog({
      title: '',
      message: '发券失败',
    }).then(() => {
      // on confirm
      use_Router.go(-2)
    })
  }
}
const sendCouponResult = async () => {
  let postData: any = {}
  if (isMobile(queryObj.value.cardphone)) {
    postData.Mobile = queryObj.value.cardphone
  } else {
    postData.CardNo = queryObj.value.cardphone
  }
  const res: any = await getCouponSendV2GetUserDataAPI(postData)
  if (res?.m === 1 && res?.d) {
    let { UserID, UserName, NickName, UserCard: CardNumber, UserMobile: PhoneNumber } = res.d
    const sendRes: any = await getCouponSendV2SendCouponDataAPI({
      id: queryObj.value.id,
      UserID,
      UserName,
      NickName,
      CardNumber,
      PhoneNumber,
    })
    if (sendRes?.m === 1 && res?.d) {
      let { SuccessList, FaileList } = res.d
      if (SuccessList?.length) {
        list.value = SuccessList
        queryObj.value.isSuccess = true
      }
      if (FaileList?.length) {
        list.value = FaileList
        queryObj.value.isSuccess = false
      }
    } else {
      showToast(getErrorDesc(res.m, res.e))
    }
    queryObj.value.showPage = true
  }
}
const getErrorDesc = (errorCode: any, errorMsg: any) => {
  let errorTip = ''
  switch (errorCode) {
    case 625:
      errorTip = '券已发完'
      break
    case 674:
      errorTip = errorMsg || '发放失败，请重试！'
      break
    default:
      errorTip = '哎呀，暂时没有发放的券哦'
  }
  return errorTip
}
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
}
</style>
