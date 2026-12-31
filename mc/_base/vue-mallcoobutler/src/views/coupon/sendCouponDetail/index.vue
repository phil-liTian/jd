<template>
  <div class="wrap">
    <van-cell-group inset v-if="list?.length">
      <template #title>
        <div class="tit_dis">本次发放下列优惠券<van-button size="small" type="primary" @click="handlereset" plain>重新选券</van-button></div>
      </template>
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
  </div>
</template>
<script lang="ts" setup>
const use_Router = useRouter()
const route = useRoute()
const list = ref<any>()
onMounted(() => {
  getData()
})
const getData = async () => {
  const res: any = await getCouponSendV2GetCouponListAPI({ ID: route.query.id, IsLongQrCode: false })
  if (res?.m === 1 && res?.d?.CouponRecordList?.length) {
    list.value = res?.d?.CouponRecordList
  }
}
const handlereset = async () => {
  const res: any = await getCouponSendV2DoResetFrozenStockAPI({ ID: route.query.id, IsLongQrCode: false })
  if (res.m == 1) {
    openNewPage(`${config.local}/m/butler/coupon/sendRuleList?remarksText=${encodeURIComponent((route.query.remarksText as string) || '')}`)
  }
}
</script>
<style lang="scss" scoped>
.wrap {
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
