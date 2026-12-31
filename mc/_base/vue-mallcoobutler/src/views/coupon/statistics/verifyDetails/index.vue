<template>
  <div class="wrap" v-if="showPage">
    <van-cell-group inset>
      <van-cell center>
        <template #title>
          <div :class="'ticket-icon tit_dis ' + 'tuan' + couponDetail.Type">
            <i class="ticket-tuan"></i>
            <div class="sub_dis">
              <div>{{ couponDetail.CardVoucherRuleName }}</div>
              <div class="subt">{{ couponDetail.subtitle }}</div>
            </div>
          </div>
        </template>
        <template #right-icon> <i :class="'ticktstate state' + couponDetail.UseState"></i> </template>
      </van-cell>
      <van-cell :title="`券码：${couponDetail.VCodeShow}`"></van-cell>
      <van-cell :title="`简介：${couponDetail.Desc}`"></van-cell>
      <van-cell :title="`有效期：${couponDetail.CouponDesc}`"></van-cell>
      <van-cell :title="`使用时段：${couponDetail.UsePartTime}`"></van-cell>
      <van-cell>
        <template #title>
          <view v-html="`使用须知：${couponDetail.UseDesc}`"></view>
        </template>
      </van-cell>
    </van-cell-group>
    <van-cell-group inset title="券归属信息">
      <van-field readonly label="用户昵称：" v-model="couponDetail.NickName" input-align="right"></van-field>
      <van-field readonly label="手机号码：" v-model="couponDetail.Mobile" input-align="right"></van-field>
    </van-cell-group>
    <van-cell-group inset title="券操作记录">
      <van-steps direction="vertical" :active="0">
        <van-step v-for="(item, index) in setpsList" :key="index">
          <div class="stepdis">
            <div>{{ item.change }}</div>
            <div v-if="index === 0">{{ item.shop }}{{ item.ChangePeople }}</div>
          </div>
          <div class="stepdis">
            <div>{{ item.ChangeTime }}</div>
            <div v-if="index === 0">{{ item.channel }}</div>
          </div>
        </van-step>
      </van-steps>
    </van-cell-group>
  </div>
  <div class="fixb_btn" v-if="showBtmbtns">
    <div class="button btn2" @click="handlebtmBtns">撤销核销</div>
  </div>
</template>
<script lang="ts" setup>
import { showToast, showDialog } from '@nutui/nutui'
// import { showToast, showLoadingToast } from 'vant'
const use_Router = useRouter()
const route = useRoute()
const couponDetail = ref<any>({})
const setpsList = ref<any>([])
const showBtmbtns = ref(false)
const showPage = ref(false)
const changeType = ref<any>({
  1: '领取',
  2: '核销',
  3: '过期',
  4: '撤销核销',
  5: '退券',
  6: '冻结',
  7: '删除',
  8: '转赠',
  9: '恢复',
  10: '合并',
  11: '口令核销',
})
const channelType = ref<any>({
  1: '猫管家',
  2: '后台',
  3: '口令核销',
  4: '会员系统',
  5: '停车',
  6: '开放平台',
  7: '团购',
  8: 'C端用户',
  9: '活动',
  10: '优惠',
  11: '抽奖',
  12: '签到',
  13: '打印发券',
  14: '后台发券',
  15: '积分换礼',
  16: '问卷调查',
  17: '兑换码',
  18: '满赠',
  19: '盒子',
  20: '收单',
})
onMounted(() => {
  getVerifyDetail()
  checkRevoke()
})
//获取券详情
const getVerifyDetail = async () => {
  showToast.loading('加载中', {
    forbidClick: true,
    duration: 800,
  })
  const res: any = await verifyStatisticsGetVerifyDetailAPI({ VCode: route.query.vcode || '' })
  if (res.m === 1) {
    showPage.value = true
    const resultCoupon = res.d.GetQuerySingleCoupon
    resultCoupon.VCodeShow = resultCoupon.VCode?.replace(/(.{4})(?!$)/g, '$1 ')
    const steps = res.d.GetListByIDOrVCodeList
    steps?.sort((a: any, b: any) => {
      return Date.parse(b.ChangeTime) - Date.parse(a.ChangeTime) //时间正序
    })
    let shop = ''
    steps.forEach((item: any) => {
      item.change = changeType.value[item.ChangeType]
      if (item.OperationType == 2) {
        //商场
        shop = '商场'
      } else if (item.OperationType == 3) {
        //商户
        shop = item.ShopName
      }
      item.shop = shop
      item.channel = channelType.value[item.ChangeChannel]
    })
    couponDetail.value = resultCoupon
    setpsList.value = steps
  } else {
    showPage.value = true
    showToast.fail(res?.e || '券信息获取失败')
  }
}
const checkRevoke = async () => {
  // 先检查有没有权限
  const res: any = await CouponCancelCheckAPI({ VCode: route.query.vcode || '' })
  showBtmbtns.value = res?.m == 1
}
const handlebtmBtns = () => {
  openNewPage(`${config.local}/m/butler/coupon/cancelVerify?vcode=${route.query.vcode || ''}`)
}
</script>
<style lang="scss" scoped>
.wrap {
  margin-top: 12px;
  padding-bottom: 64px;

  .tit_dis {
    display: flex;
    align-items: center;
    min-width: 200px;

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

  .stepdis {
    display: flex;
    justify-content: space-between;
    font-size: 14px;
  }
}
</style>
