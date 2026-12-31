<template>
  <div class="app-container">
    <div class="mg-box" v-if="compensateOrder!=null">
      <div class="mg-tit-bar" >{{ title }}<el-link @click="router.back()" type="primary"><el-icon><Back /></el-icon>返回</el-link></div>
      <div class="mg-result-box"  style="padding-top: 20px">
        <el-descriptions title="消费信息" direction="vertical" :column="5" :size="large" border></el-descriptions>
        <el-table :data="compensateOrder.consumeDataList"  stripe  >
          <el-table-column label="订单号" prop="tradeNo" width="160"></el-table-column>
          <el-table-column label="消费商户" prop="shopName" width="160"></el-table-column>
          <el-table-column label="订单总金额" prop="amount" width="100"></el-table-column>
          <el-table-column label="消费时间" prop="tradeTime" width="160"></el-table-column>
          <el-table-column label="积分时间" prop="bonusTime" width="160"></el-table-column>
          <el-table-column label="积分渠道" prop="bonusChannelDesc" width="120"></el-table-column>
          <el-table-column label="会员卡号" prop="cardNo"></el-table-column>
          <el-table-column label="手机号" prop="mobile"></el-table-column>
        </el-table>
      </div>
      <div class="mg-result-box" style="padding-top: 20px">
        <el-descriptions title="满赠权益" direction="vertical" :column="5" :size="large" border></el-descriptions>
        <el-table :data="compensateOrder.imsRightsList"  v-if="compensateOrder.imsRightsList!=null && compensateOrder.imsRightsList.length > 0" ref="imsDataListRef" stripe>
          <el-table-column label="满赠活动名称" prop="planName"></el-table-column>
          <el-table-column label="权益类型" prop="rightsTypeName"></el-table-column>
          <el-table-column label="权益名称" prop="rightsName"></el-table-column>
          <el-table-column label="权益使用状态">
            <template v-slot="scope">
              <span v-if="scope.row.rightsType == 0">-</span>
              <div v-else>
                <el-tag v-if="scope.row.rightsStatus == 1" type="warning">已使用</el-tag>
                <el-tag v-else-if="scope.row.rightsStatus == 2" type="success">已过期</el-tag>
                <el-tag v-else type="info">待使用</el-tag>
              </div>
            </template>
          </el-table-column>
          <el-table-column label="是否需要补偿" width="120">
            <template v-slot="scope">
              <span v-if="scope.row.rightsType == 0">-</span>
              <div v-else>
                <el-link v-if="scope.row.needCompensate" disabled type="primary">是</el-link>
                <el-link v-else-if="!scope.row.needCompensate && scope.row.rightsStatus == 1" disabled>否</el-link>
                <el-link v-else type="info" disabled>否</el-link>
              </div>
            </template>
          </el-table-column>
          <el-table-column label="参考补偿金额" prop="compensateAmount" width="120">
            <template v-slot="scope">
              <span v-if="scope.row.rightsType == 0">-</span>
              <div v-else>
                {{ scope.row.compensateAmount }}
              </div>
            </template>
          </el-table-column>
          <el-table-column label="实际补偿金额" prop="realCompensateAmount" width="120">
            <template v-slot="scope">
              <span v-if="scope.row.rightsType == 0">-</span>
              <div v-else>
                <el-link v-if="scope.row.needCompensate" disabled type="primary">{{
                  scope.row.realCompensateAmount
                }}</el-link>
                <el-link v-else disabled>{{ scope.row.realCompensateAmount }}</el-link>
              </div>
            </template>
          </el-table-column>
        </el-table>
        <div style="padding-top: 20px; width: 80%">
          <el-descriptions title="积分账户" direction="vertical" :column="5" :size="large" border>
            <el-descriptions-item label="积分类别">
              <el-row>
                <el-col :span="8">账户分</el-col>
              </el-row>
              <el-row>
                <el-col :span="8">待扣分</el-col>
              </el-row>
            </el-descriptions-item>
            <el-descriptions-item label="内容" align="center" :span="3">
              <el-row>
                <el-col :span="8">积分账户值：{{ compensateOrder.compensateBonus.accountBonus }}</el-col>
                <el-col :span="8">积分抵现：{{ compensateOrder.compensateBonus.cashBonus }}</el-col>
              </el-row>
              <el-row>
                <!-- <el-col :span="8" >待偿积分账户值：
                  <span v-if="compensateOrder.compensateBonus.waitRepayBonus==0">{{ compensateOrder.compensateBonus.waitRepayBonus }}</span>
                  <span v-else style="color:red;">{{ compensateOrder.compensateBonus.waitRepayBonus }}</span>
                </el-col> -->
                <el-col :span="8">满赠累计：{{ compensateOrder.compensateBonus.imsBonus }}</el-col>
                <el-col :span="8">订单消费积分：{{ compensateOrder.compensateBonus.consumeBonus }}</el-col>
              </el-row>
            </el-descriptions-item>
            <el-descriptions-item label="累计">
              <el-row>
                <el-col :span="6">{{ compensateOrder.compensateBonus.totalBonus }}</el-col>
              </el-row>
              <el-row>
                <el-col :span="6">{{ (compensateOrder.compensateBonus.decBonus<=0 ?compensateOrder.compensateBonus.decBonus:-compensateOrder.compensateBonus.decBonus)}}</el-col>
              </el-row>
            </el-descriptions-item>
          </el-descriptions>
          <div class="compen-btm">
            <el-row justify="space-between" style="border-bottom: unset">
              <el-col :span="6" align="left"
                ><span>退货后预计积分账户剩余：{{ compensateOrder.compensateBonus.surplusBonus }}</span></el-col
              >
              <el-col :span="6" align="left"
                ><span>参考积分补偿金额：{{ formatAmount(compensateOrder.compensateBonus.estimateBonusAmount) }}</span></el-col
              >
              <el-col :span="12" align="left"
                ><span>实际积分补偿金额：{{ formatAmount(compensateOrder.compensateBonus.realBonusAmount) }}</span></el-col
              >
            </el-row>
            <el-row justify="space-between" :gutter="18" style="border-bottom: unset">
              <el-col :span="6" align="left"
                ><span>合计参考金额：{{ formatAmount(compensateOrder.estimateAmount) }}</span></el-col
              >
              <el-col :span="6" align="left"
                ><span>合计实付金额：{{ formatAmount(compensateOrder.realAmount) }}</span></el-col
              >
              <el-col :span="6" align="left" style="color:#409EFF;"
                >
                  <span v-if="compensateOrder.compensateStatus==1">状态：待确认</span>
                  <span v-else-if="compensateOrder.compensateStatus==2">状态：已完成</span>
                  <span v-else>状态：已撤销</span>
                  </el-col
              >
            </el-row>
            <el-row justify="space-between" :gutter="18" style="border-bottom: unset; padding-top: 10px">
              <el-col :span="10" align="left">
                <el-form-item label="备注：" prop="compensateRemark">
                  <el-input v-model="compensateOrder.compensateRemark" disabled :rows="2" type="textarea" />
                </el-form-item>
              </el-col>
              <el-col :span="14" align="left"></el-col>
            </el-row>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { debounce } from 'lodash'
import { compensateOrderDetail } from '@/api/pos.ts'

const route = useRoute()
const router = useRouter()
import store from '@/stores'
import { onMounted } from 'vue'
let mallId: number = store.getters.mallId
const title = ref(route.meta.title) //edit add

onMounted(async() => {
  console.log(route.query.id)
  await loadRefundOrder()
})


const compensateOrder = ref(null)
const loadRefundOrder = async () => {
  const res: any = await compensateOrderDetail({
    MallID: mallId,
    id: route.query.id
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    compensateOrder.value = result
  } else {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
  }
}

let formatAmount = (amount) => {
  // 将输入转换为数字
  let num = Number(amount);
  // 检查是否为有效数字
  if (isNaN(num)) {
    return "";
  }
  // 如果是整数，直接返回
  if (Number.isInteger(num)) {
    return num.toString();
  }
  // 获取小数位数
  const decimalPlaces = (num.toString().split('.')[1] || '').length;
  // 如果小数位数不超过两位，直接返回
  if (decimalPlaces <= 2) {
    return num.toString();
  }
  // 如果小数位数超过两位，四舍五入到两位小数
  return num.toFixed(2);
}
</script>
<style lang="scss" scoped>
.mt10 {
  margin-top: 16px;
}
.el-select__input-wrapper input {
  width: 300px !important;
}
.app-container {
  text-align: center;
  .el-row {
    padding: 0 20px;
    line-height: 50px;
    border-bottom: 1px solid #eeeeee;
  }
}
::v-deep .el-descriptions__cell {
  padding: 0 !important;
}
::v-deep .el-descriptions__label {
  padding: 6px 20px !important;
}
.compen-btm span {
  font-size: 14px;
  font-weight: 600;
}
</style>
