<template>
  <div class="app-container">
    <div class="mg-box">
<div class="mg-tit-bar" >{{ title }}<el-link @click="router.back()" type="primary"><el-icon><Back /></el-icon>返回</el-link></div>      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" style="max-width: 560px" size="large">
          <el-form-item label="订单号：" prop="tradeSerialNo">
            <el-col :span="20">
              <el-input v-model="searchForm.tradeSerialNo" clearable placeholder="请输入订单号" />
            </el-col>
          </el-form-item>
          <el-form-item label="手机号：" prop="mobile">
            <el-col :span="20">
              <el-input v-model="searchForm.mobile" clearable placeholder="请输入手机号" />
            </el-col>
          </el-form-item>
          <el-form-item label="消费商户：" prop="shopId">
            <el-col :span="20">
              <el-select v-model="searchForm.shopId" filterable remote clearable reserve-keyword placeholder="请输入商户名称" :remote-method="remoteShopData">
                <el-option v-for="item in shopList" :key="item.shopID" :label="item.shopName" :value="item.shopID" />
              </el-select>
            </el-col>
          </el-form-item>
          <el-form-item label="消费时间：" prop="consumeTime">
            <el-col :span="20">
              <el-date-picker
                v-model="searchForm.consumeTimes"
                :value-format="'YYYY-MM-DD HH:mm:ss'"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                style="width: 100%"
                :default-time="defaultTime"
              >
              </el-date-picker>
            </el-col>
            <el-col :offset="1" :span="2">
              <el-button size="default" plain type="primary" @click="handleSearch">
                <el-icon><Search /></el-icon>查询</el-button
              >
            </el-col>
          </el-form-item>
          <el-form-item> </el-form-item>
        </el-form>
      </div>
      <div class="mg-result-box" v-if="setupIndex >= 1">
        <el-table :data="consumeDataList" ref="consumeDataListRef" stripe style="width: 80%" highlight-current-row>
          <el-table-column label="订单号" prop="tradeNo" width="160"></el-table-column>
          <el-table-column label="消费商户" prop="shopName" width="160"></el-table-column>
          <el-table-column label="订单总金额" prop="amount" width="100"></el-table-column>
          <el-table-column label="消费时间" prop="tradeTime" width="160"></el-table-column>
          <el-table-column label="积分时间" prop="bonusTime" width="160"></el-table-column>
          <el-table-column label="积分渠道" prop="bonusChannelDesc" width="120"></el-table-column>
          <el-table-column label="会员卡号" prop="cardNo"></el-table-column>
          <el-table-column label="手机号" prop="mobile"></el-table-column>
          <el-table-column fixed="right" label="操作">
            <template v-slot="scope">
              <div v-if="!scope.row.created">
                <el-button link type="primary" size="small" v-if="!scope.row.selected && selectConsumeData == null" @click="selectConsume(scope, scope.$index)"
                  >选择</el-button
                >
                <el-button
                  link
                  type="primary"
                  size="small"
                  v-else-if="scope.row.selected && selectConsumeData != null"
                  @click="cancelSelectConsume(scope, scope.$index)"
                  >取消</el-button
                >
                <el-button link type="info" size="small" disabled v-else-if="!scope.row.selected && selectConsumeData != null">选择</el-button>
              </div>

              <el-button link type="primary" size="small" v-else disabled>已创建</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-result-box" style="padding-top: 20px" v-if="setupIndex == 2">
        <el-descriptions title="满赠权益" direction="vertical" :column="5" :size="large" border></el-descriptions>
        <el-table :data="imsRightsData.imsRightsList" style="width: 80%" v-if="imsRightsData.imsRightsList.length > 0" ref="imsDataListRef" stripe>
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
                <el-link v-if="scope.row.needCompensate" type="primary" @click="compensateDeal(scope.row)" :icon="Edit">是</el-link>
                <el-link v-else-if="!scope.row.needCompensate && scope.row.rightsStatus == 1" @click="compensateDeal(scope.row)" type="primary" :icon="Edit"
                  >否</el-link
                >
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
                <el-link v-if="scope.row.needCompensate" type="primary" @click="compensateDeal(scope.row)" :icon="Edit">{{
                  scope.row.realCompensateAmount
                }}</el-link>
                <el-link v-else>{{ scope.row.realCompensateAmount }}</el-link>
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
                <el-col :span="8">积分账户值：{{ imsRightsData.compensateBonus.accountBonus }}</el-col>
                <el-col :span="8">积分抵现：{{ imsRightsData.compensateBonus.cashBonus }}</el-col>
              </el-row>
              <el-row>
                <!-- <el-col :span="8" >待偿积分账户值：<span>{{ imsRightsData.compensateBonus.waitRepayBonus }}</span></el-col> -->
                <el-col :span="8">满赠累计：{{ imsRightsData.compensateBonus.imsBonus }}</el-col>
                <el-col :span="8">订单消费积分：{{ imsRightsData.compensateBonus.consumeBonus }}</el-col>
              </el-row>
            </el-descriptions-item>
            <el-descriptions-item label="累计">
              <el-row>
                <el-col :span="6">{{ imsRightsData.compensateBonus.totalBonus }}</el-col>
              </el-row>
              <el-row>
                <el-col :span="6">{{ (imsRightsData.compensateBonus.decBonus<=0 ?imsRightsData.compensateBonus.decBonus:-imsRightsData.compensateBonus.decBonus)}}</el-col>
              </el-row>
            </el-descriptions-item>
          </el-descriptions>
          <div class="compen-btm">
            <el-row justify="space-between" style="border-bottom: unset">
              <el-col :span="6" align="left"
                ><span>退货后预计积分账户剩余：{{ imsRightsData.compensateBonus.surplusBonus }}</span></el-col
              >
              <el-col :span="6" align="left"
                ><span>参考积分补偿金额：{{ formatAmount(imsRightsData.compensateBonus.estimateBonusAmount) }}</span></el-col
              >
              <el-col :span="12" align="left"
                ><span v-if="imsRightsData.compensateBonus.surplusBonus>=0">实际积分补偿金额：{{ formatAmount(imsRightsData.compensateBonus.realBonusAmount) }}</span>
              <span v-else>实际积分补偿金额：
                <el-input-number @change="changeRealBonusAmount" v-model="imsRightsData.compensateBonus.realBonusAmount" :min="0" :precision="2" />
                </span></el-col
              >
            </el-row>
            <el-row justify="space-between" :gutter="18" style="border-bottom: unset">
              <el-col :span="6" align="left"
                ><span>合计参考金额：{{ formatAmount(imsRightsData.estimateAmount) }}</span></el-col
              >
              <el-col :span="18" align="left"
                ><span>合计实付金额：{{ formatAmount(imsRightsData.realAmount) }}</span></el-col
              >
            </el-row>
            <el-row justify="space-between" :gutter="18" style="border-bottom: unset; padding-top: 10px">
              <el-col :span="10" align="left">
                <el-form-item label="备注：" prop="compensateRemark">
                  <el-input v-model="imsRightsData.compensateRemark" :rows="2" type="textarea" placeholder="不超过100字" />
                </el-form-item>
              </el-col>
              <el-col :span="14" align="left"></el-col>
            </el-row>
            <el-row justify="space-between" v-if="!imsRightsData.needCompensate" style="border-bottom: unset; padding-left: 70px">
              <el-col :span="10" align="left">
                <el-form-item label="">
                  <span style="color: red">当前消费单无需创建退货补偿订单</span>
                </el-form-item>
              </el-col>
              <el-col :span="14" align="left"></el-col>
            </el-row>
            <el-row justify="space-between" v-if="imsRightsData.needCompensate" style="border-bottom: unset; padding-left: 70px">
              <el-col :span="10" align="left">
                <el-form-item label="">
                  <el-button size="default" plain type="primary" @click="confirmCompensate()"> 确认</el-button>
                </el-form-item>
              </el-col>
              <el-col :span="14" align="left"></el-col>
            </el-row>
          </div>
        </div>
      </div>
    </div>

    <el-dialog v-model="showCompensateDialog" title="券补偿金额" width="500">
      <el-form :model="compensateForm">
        <el-form-item label="是否需要补偿">
          <el-switch @change="changeNeedCompensate" v-model="compensateForm.needCompensate" />
        </el-form-item>
        <div v-if="compensateForm.needCompensate">
          <el-form-item label="参考补偿金额">
            <el-input v-model="compensateForm.compensateAmount" disabled />
          </el-form-item>
          <el-form-item label="实际补偿金额">
            <el-input-number v-model="compensateForm.realCompensateAmount" :min="0" :precision="2" />
          </el-form-item>
        </div>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="showCompensateDialog = false">取消</el-button>
          <el-button type="primary" @click="updateCompensateAmount()"> 保存 </el-button>
        </div>
      </template>
    </el-dialog>

    <el-dialog v-model="dialogPayVisible" title="支付码" align="center" width="280">
      <div v-if="qrCodeUrl">
        <img :src="qrCodeUrl" alt="支付码" width="200" />
      </div>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { debounce } from 'lodash'
import { searchConsumeOrders, searchRightsByTrade, createCompensateOrder } from '@/api/pos.ts'
import { shopDataList } from '@/api/common.ts'
import config from '@/utils/config'
import QRCode from 'qrcode'
const route = useRoute()
const router = useRouter()
import store from '@/stores'
import { onMounted } from 'vue'
let mallId: number = store.getters.mallId
const title = ref(route.meta.title) //edit add

let defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

const searchForm = ref({
  mobile: '',
  cardNo: null,
  shopId: null,
  tradeSerialNo: null,
  consumeTimes: null,
})

const setupIndex = ref(0)
const consumeDataList = ref([])

let loadDataList = async () => {
  if (searchForm.value.consumeTimes) {
    searchForm.value.consumeStartTime = searchForm.value.consumeTimes[0]
    searchForm.value.consumeEndTime = searchForm.value.consumeTimes[1]
  }
  const res: any = await searchConsumeOrders({
    MallID: mallId,
    ...searchForm.value,
  })

  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : []
    consumeDataList.value = result
    setupIndex.value = 1
    selectConsumeData.value = null
  } else {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
  }
}

let changeNeedCompensate=(val)=>{
  if(val)
  {
    compensateForm.realCompensateAmount = compensateForm.compensateAmount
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

let handleSearch = async () => {
  await loadDataList()
}

const shopList = ref<any>([])
const remoteShopData = debounce(async (query: string) => {
  const res: any = await shopDataList({
    MallID: mallId,
    keyWord: query,
  })
  shopList.value = res.d.data || []
}, 100)

const consumeDataListRef = ref<InstanceType<typeof ElTable>>()
const selectConsumeData = ref<any>(null)
const selectConsume = async (consumeData, idx) => {
  // 设置选中行为"已选择"，并加重颜色
  console.log(idx)
  consumeData.row.selected = true
  selectConsumeData.value = consumeData.row
  // 为指定行添加背景色
  consumeDataListRef.value.setCurrentRow(consumeData)
  // load 权益信息
  await loadRights(consumeData.row)
}

const cancelSelectConsume = (consumeData, idx) => {
  selectConsumeData.value = null
  consumeData.row.selected = false
  setupIndex.value = 1
}

const imsRightsData = ref({})
const loadRights = async (consumeData: any) => {
  console.log(consumeData)
  const res: any = await searchRightsByTrade({
    MallID: mallId,
    id: consumeData.id,
    mobile: consumeData.mobile,
    tradeSerialNo: consumeData.tradeSerialNo,
    tradeID: consumeData.tradeID,
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    setupIndex.value = 2
    const result = res.d.data ? res.d.data : {}
    imsRightsData.value = result
  } else {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
  }
}

// 补偿金额
const showCompensateDialog = ref<boolean>(false)
const operRow = ref<any>({})
const compensateForm = ref<any>({
  needCompensate: true,
  compensateAmount: 0,
  realCompensateAmount: 0,
})
const compensateDeal = (row: any) => {
  operRow.value = row
  compensateForm.value = {
    needCompensate: row.needCompensate,
    compensateAmount: row.compensateAmount,
    realCompensateAmount: row.realCompensateAmount,
  }
  showCompensateDialog.value = true
}
const updateCompensateAmount = () => {
  imsRightsData.value.realAmount = imsRightsData.value.realAmount - operRow.value.realCompensateAmount
  operRow.value.needCompensate = compensateForm.value.needCompensate
  if (!compensateForm.value.needCompensate) {
    operRow.value.realCompensateAmount = 0
  } else {
    operRow.value.realCompensateAmount = compensateForm.value.realCompensateAmount
  }
  imsRightsData.value.realAmount = imsRightsData.value.realAmount + operRow.value.realCompensateAmount
  showCompensateDialog.value = false
}

const changeRealBonusAmount=(newVal,oldVal)=>{
  imsRightsData.value.realAmount = imsRightsData.value.realAmount -oldVal+ newVal
}

const qrCodeUrl = ref('')
const dialogPayVisible = ref(false)
const confirmCompensate = async () => {
  var submitForm = Object.assign(imsRightsData.value, {
    mallId: mallId,
    id: selectConsumeData.value.id,
    mobile: selectConsumeData.value.mobile,
    tradeSerialNo: selectConsumeData.value.tradeSerialNo,
  })
  const res: any = await createCompensateOrder(submitForm)
  if (res.m === 1 && res.d.bizCode == 1) {
    ElMessage({
      type: 'success',
      message: '补偿单创建成功',
    })
    await loadDataList()
    /**qrCodeUrl.value = await QRCode.toDataURL(config.mhost+"a/custom/"+mallId+"/pos/orderdetail?orderno=" + res.d.data, {
      width: 180, // 指定宽度
      margin: 1, // 边距
    })
    dialogPayVisible.value = true**/
  } else {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
  }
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
