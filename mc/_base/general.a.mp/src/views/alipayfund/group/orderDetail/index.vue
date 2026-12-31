<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ route.meta.title }}</div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="120px" >
            <strong>订单基本信息</strong>
            <el-row :gutter="24">
              <el-col :span="6">
                <el-form-item label="用户ID："> {{ orderData.userId }} </el-form-item>
                <el-form-item label="手机号："> {{ orderData.mobile }} </el-form-item>
                <el-form-item label="支付完成时间："> {{ orderData.payTime }} </el-form-item>
                <el-form-item label="奖励内容：">
                  <div v-for="items in orderData.bonusDetailDtos">
                    充值满{{ items.amount }}元，可得奖励:
                    <div class="rewardView">
                      <template v-if="items.sendCoupons?.length">
                        <el-tag style="margin: 5px 10px" v-for="coupon in items.sendCoupons"> 券： {{ coupon.name }}*1
                        </el-tag>
                      </template>
                      <el-tag style="margin: 5px 10px" v-if="items.sendPoints?.points"> 积分： {{ items.sendPoints?.points
                        }} 积分 </el-tag>
                      <template v-if="items.sendLotterys?.length">
                        <el-tag style="margin: 5px 10px" v-for="lottery in items.sendLotterys"> 抽奖机会：{{ lottery.name
                          }}*{{ lottery.sendCount }} </el-tag>
                      </template>
                    </div>
                  </div>
                </el-form-item>
                <el-form-item label="发放状态："> {{ orderData.payBonusSendStatusDesc }} </el-form-item>
                <el-form-item label="订单类型："> {{ orderData.orderTypeDesc }} </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-form-item label="发放明细：">
                <div class="mg-result-box">
                  <el-table style="width: 1100px; max-width: 100%" :data="optionsBonus" ref="multipleTable" stripe
                    highlight-current-row>
                    <el-table-column prop="rewardType" label="奖励类型" width="120" show-overflow-tooltip></el-table-column>
                    <el-table-column prop="name" label="奖励名称" width="180" show-overflow-tooltip></el-table-column>
                    <el-table-column prop="sendStateDesc" label="发放状态" width="180"
                      show-overflow-tooltip></el-table-column>
                    <el-table-column prop="rewardAmount" label="触发奖励阶梯" width="180"
                      show-overflow-tooltip></el-table-column>
                    <el-table-column prop="sendMsg" width="180" label="发放备注"></el-table-column>
                    <el-table-column prop="returnStateDesc" label="退还状态" width="180"
                      show-overflow-tooltip></el-table-column>
                    <el-table-column prop="returnMsg" width="180" label="退还备注"></el-table-column>
                  </el-table>
                </div>
              </el-form-item>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import type { FormInstance, FormRules, TabsPaneContext } from 'element-plus'

const route = useRoute()
const use_Router = useRouter()
const mallId = ref(route.query.mallID || 0)
const id = ref(route.query.id || 0)
const groupId = ref(route.query.mgroupID || 0)

//奖励明细
const optionsBonus = ref<any>([])
const orderData = ref<any>({
  userId: 0,
})

const getData = async () => {
  const res: any = await getOrderDetail({
    id: id.value, mallId: mallId.value,
    groupId:groupId.value
  })
  if (res?.bizCode === 1) {
    let sendCoupons: any = []
    let sendLottery: any = []
    let sendPoint: any = []
    res.data.bonusDetailDtos.forEach((item: any) => {
      if (item?.sendCoupons) {
        sendCoupons.push(
          ...item.sendCoupons.map((coupon: any) => ({
            rewardType: '券',
            name: coupon.name,
            sendStateDesc: coupon.sendStateDesc,
            sendMsg: coupon.sendMsg,
            returnStateDesc: coupon.returnStateDesc,
            returnMsg: coupon.returnMsg,
            rewardAmount: item.amount,
          }))
        )
      }
      if (item?.sendLotterys) {
        sendLottery.push(
          ...item.sendLotterys.map((lottery: any) => ({
            rewardType: '抽奖机会',
            name: lottery.name,
            sendStateDesc: lottery.sendStateDesc,
            sendMsg: lottery.sendMsg,
            returnStateDesc: lottery.returnStateDesc,
            returnMsg: lottery.returnMsg,
            rewardAmount: item.amount,
          }))
        )
      }
      if (item?.sendPoints) {
        sendPoint.push({
          rewardType: '积分',
          name: item.sendPoints.points + '积分',
          sendStateDesc: item.sendPoints.sendStateDesc,
          sendMsg: item.sendPoints.sendMsg,
          returnStateDesc: item.sendPoints.returnStateDesc,
          returnMsg: item.sendPoints.returnMsg,
          rewardAmount: item.amount,
        })
      }
    })
    optionsBonus.value = sendCoupons.concat(sendLottery)
    if (sendPoint) {
      optionsBonus.value.push(...sendPoint)
    }
    orderData.value = res.data
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss" scoped>
.rewardView {
  display: flex;
  width: 1000px;
  align-items: center;
  flex-wrap: wrap;
  margin-left: 40px;
}
</style>
