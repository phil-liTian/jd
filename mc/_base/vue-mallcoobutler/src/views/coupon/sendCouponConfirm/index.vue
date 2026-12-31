<template>
  <div class="wrap">
    <van-cell-group inset title="会员信息">
      <van-cell :title="item.tit" :value="item.value" v-for="(item, index) in userData.list" :key="index"></van-cell>
    </van-cell-group>
    <van-cell-group inset title="券发放">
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
      <div class="button btn2" @click="handlebtmBtns">确定发券</div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { showConfirmDialog } from 'vant'
const use_Router = useRouter()
const route = useRoute()
const list = ref<any>()
const userData = ref<any>({ id: route.query.id || '', cardphone: route.query.cardphone || '', remarksText: route.query.remarksText || '' })
onMounted(() => {
  getUserData()
})
const getUserData = async () => {
  let postData: any = {}
  if (isMobile(userData.value.cardphone)) {
    postData.Mobile = userData.value.cardphone
  } else {
    postData.CardNo = userData.value.cardphone
  }
  const res: any = await getCouponSendV2GetUserDataAPI(postData)
  if (res?.m === 1 && res?.d) {
    let { UserName, UserMobile, UserCardTitle, UserCard } = res.d
    userData.value.list = [
      { tit: '用户名', value: UserName },
      { tit: '手机号', value: UserMobile.substr(0, 3) + '****' + UserMobile.substr(7) },
      { tit: '会员等级', value: UserCardTitle },
      { tit: '会员卡号', value: UserCard },
    ]
    getcouponData()
  } else {
    showConfirmDialog({
      message: '查找失败',
      confirmButtonText: '扫码发券',
      cancelButtonText: '放弃',
    })
      .then(async () => {
        // on confirm
        const res: any = await getCouponSendV2DoResetFrozenStockAPI({
          ID: userData.value.id,
          IsLongQrCode: false,
        })
        openNewPage(`${config.m2Domain}/home`)
      })
      .catch(() => {
        use_Router.go(-1)
      })
  }
}
const getcouponData = async () => {
  const res: any = await getCouponSendV2GetCouponListAPI({ ID: userData.value.id, IsLongQrCode: false })
  if (res?.m === 1 && !isNullOrEmpty(res?.d)) {
    let { CouponRecordList } = res.d
    if (CouponRecordList?.length) {
      list.value = CouponRecordList
    }
  }
}
const handlebtmBtns = () => {
  openNewPage(`${config.local}/m/butler/coupon/sendCouponResult?id=${userData.value.id}&cardphone=${encodeURIComponent(userData.value.cardphone)}&remarksText=${encodeURIComponent(userData.value.remarksText)}`)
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
