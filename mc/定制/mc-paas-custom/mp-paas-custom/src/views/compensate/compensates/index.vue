<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row>
            <el-col :span="7">
              <el-form-item label="会员卡号：" prop="cardNo">
                <el-input v-model="searchForm.cardNo" clearable placeholder="请输入会员卡号" />
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="手机号：" prop="mobile">
                <el-input v-model="searchForm.mobile" clearable placeholder="请输入手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="10">
              <el-form-item label="消费时间：" prop="consumeTime">
                <el-date-picker
                  v-model="searchForm.consumeTimes"
                  :value-format="'YYYY-MM-DD HH:mm:ss'"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :default-time="defaultTime"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="7">
              <el-form-item label="订单号：" prop="serialNo">
                <el-input v-model="searchForm.serialNo" clearable placeholder="请输入订单号" />
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="状态：" prop="status">
                <el-select v-model="searchForm.status" placeholder="全部" clearable size="large">
                  <el-option label="全部" value="" />
                  <el-option label="待确认" value="1" />
                  <el-option label="成功" value="2" />
                  <el-option label="已撤销" value="3" />
                </el-select>
              </el-form-item>
            </el-col>

            <el-col :span="10">
              <el-form-item label="创建时间：" prop="createTime">
                <el-date-picker
                  v-model="searchForm.createTimes"
                  :value-format="'YYYY-MM-DD HH:mm:ss'"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :default-time="defaultTime"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="addCompanse" v-if="checkPermission('refundCompensationOrderAdd')"
          ><el-icon><Plus /></el-icon>新增补偿</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table :data="consumeDataList.data" ref="multipleTable" stripe>
          <el-table-column label="订单编号" prop="orderNo" width="130"></el-table-column>
          <el-table-column label="订单号" prop="tradeSerialNo" width="160"></el-table-column>
          <el-table-column label="消费商户" prop="shopName" width="160"></el-table-column>
          <el-table-column label="消费时间" prop="consumeTime" width="160"></el-table-column>
          <el-table-column label="手机号" prop="mobile" width="120"></el-table-column>
          <el-table-column label="会员卡号" prop="cardNo" width="160"></el-table-column>
          <el-table-column label="赠券/已使用/补偿券数量" width="180">
            <template v-slot="scope">
              {{ imsRightsList(scope.row.imsRightsList) }}
            </template>
          </el-table-column>
          <el-table-column label="补偿积分值" width="100">
            <template v-slot="scope">
              {{ scope.row.compensateBonus.surplusBonus >= 0 ? 0 : -scope.row.compensateBonus.surplusBonus }}
            </template>
          </el-table-column>
          <el-table-column label="参考/实付" width="110">
            <template v-slot="scope">
              {{ formatAmount(scope.row.estimateAmount) + '/' + formatAmount(scope.row.realAmount) }}
            </template>
          </el-table-column>
          <el-table-column label="订单状态" width="110">
            <template v-slot="scope">
              <el-tag v-if="scope.row.compensateStatus == 1" type="info">待确认</el-tag>
              <el-tag v-else-if="scope.row.compensateStatus == 2" type="success">成功</el-tag>
              <el-tag v-else type="warning">已撤销</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="创建时间/操作人" width="180">
            <template v-slot="scope">
              {{ scope.row.createTime }}<br />
              {{ scope.row.creator }}
            </template>
          </el-table-column>
          <el-table-column label="更新时间/操作人" width="180">
            <template v-slot="scope">
              {{ scope.row.updateTime }}<br />
              {{ scope.row.updator }}
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="240">
            <template v-slot="scope">
              <!-- <el-button link type="primary" v-if="scope.row.compensateStatus == 1 && checkPermission('refundCompensationOrderAdd')"  size="small" @click="payOrcode(scope.row.orderNo)"
                ><el-icon><ShoppingCart /></el-icon>支付码</el-button
              > -->
              <el-button link type="primary" size="small" @click="viewOrder(scope.row.id)" v-if="checkPermission('refundCompensationOrderLog')"
                ><el-icon><View /></el-icon>查看</el-button
              >
              <el-button link v-if="scope.row.compensateStatus == 1&&checkPermission('refundCompensationOrderCancel')" type="primary" size="small" @click="cancelCompensate(scope.row.id)"
                ><el-icon><Close /></el-icon>撤销</el-button
              >
              <el-button link type="primary" size="small" @click="showLog(scope.row.orderNo)" v-if="checkPermission('refundCompensationOrderLog')"
                ><el-icon><List /></el-icon>日志</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
      <el-pagination v-model:current-page="consumeDataList.pageIndex" v-model:page-size="consumeDataList.pageSize"
            :page-sizes="[5,20, 30, 50, 100]"  :disabled="disabled" :background="background"
            layout="total, sizes, prev, pager, next, jumper" :total="consumeDataList.totalCount" @size-change="handleSizeChange"
            @current-change="handleCurrentChange" />
      </div>
    </div>

    <el-dialog v-model="showCancelCompensateDialog" title="撤销退货补偿单" width="500">
      <el-form ref="cancelOrderFormRef" :model="cancelOrderForm" label-width="130">
        <el-form-item label="订单状态："> 待确认 </el-form-item>
        <el-form-item label=""> 如执行撤销，该笔赎回单关联的消费单将无法发起POS退货申请，是否确认撤销？ </el-form-item>
        <el-form-item label="撤销原因：" prop="cancelReason" :rules="{ required: true, message: '请输入撤销原因', trigger: 'blur' }">
          <el-input v-model="cancelOrderForm.cancelReason" clearable :rows="2" type="textarea" placeholder="请输入撤销原因" />
        </el-form-item>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="showCancelCompensateDialog = false">取消</el-button>
          <el-button type="primary" @click="doCancelCompensate(cancelOrderFormRef)"> 保存 </el-button>
        </div>
      </template>
    </el-dialog>

    <el-dialog v-model="dialogLogsVisible" title="操作日志" width="730">
      <el-table :data="logList">
        <el-table-column property="operatorName" label="操作人" width="150" />
        <el-table-column property="operatorTime" label="操作时间" width="160" />
        <el-table-column property="message" label="操作内容" width="340" />
      </el-table>
    </el-dialog>
    <el-dialog v-model="dialogPayVisible" title="支付码" align="center" width="280">
      <div v-if="qrCodeUrl">
        <img :src="qrCodeUrl" alt="支付码" width="200" />
      </div>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { Search, Plus } from '@element-plus/icons-vue'
import { compensateOrderList, cancelCompensateOrder, compensateOrderLogList } from '@/api/pos.ts'

const route = useRoute()
const router = useRouter()
import store from '@/stores'
import QRCode from 'qrcode'
import config from '@/utils/config'
import { onMounted } from 'vue'
let mallId: number = store.getters.mallId
const title = ref(route.meta.title) //edit add

let defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]
let addCompanse = () => {
  router.push({
    name: 'compensate-editCompensate',
    query: {
      mallId: mallId,
    },
  })
}

const qrCodeUrl = ref('')
const dialogPayVisible = ref(false)
const payOrcode = async (orderNo: string) => {
  console.log(config.mhost+"a/custom/"+mallId+"/pos/orderdetail?orderno="+orderNo)
  qrCodeUrl.value = await QRCode.toDataURL(config.mhost+"a/custom/"+mallId+"/pos/orderdetail?orderno="+orderNo,{
  width: 180, // 指定宽度
  margin: 1,  // 边距
})
  dialogPayVisible.value = true
}

let viewOrder = (id) => {
  router.push({
    name: 'compensate-viewCompensate',
    query: {
      mallId: mallId,
      id: id,
    },
  })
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

const logList = ref([])
const dialogLogsVisible = ref(false)
const showLog = async (orderNo: string) => {
  let res = await compensateOrderLogList({ mallId: mallId, orderNo: orderNo })
  logList.value = res.d.data
  dialogLogsVisible.value = true
}

const searchForm = ref({
  mobile: null,
  cardNo: null,
  status: null,
  consumeTimes: null,
  createTimes: null,
})

const consumeDataList = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

let loadDataList = async () => {
  const res: any = await compensateOrderList({
    MallID: mallId,
    pageIndex: consumeDataList.value.pageIndex,
    pageSize: consumeDataList.value.pageSize,
    ...searchForm.value,
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    consumeDataList.value = Object.assign(consumeDataList.value, {
      data: result.data,
      totalCount: result.totalCount ? result.totalCount : 0,
    })
  } else {
    consumeDataList.value = Object.assign(consumeDataList.value, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
  console.log(consumeDataList.value)
}

let handleSearch = async () => {
  consumeDataList.value.pageIndex = 1
  await loadDataList()
}

onMounted(async () => {
  await loadDataList()
})

const showCancelCompensateDialog = ref(false)
const cancelOrderForm = ref<any>({})
const cancelCompensate = async (id: number) => {
  showCancelCompensateDialog.value = true
  cancelOrderForm.value = { mallId: mallId, cancelReason: '', id: id }
}
const cancelOrderFormRef = ref<FormInstance>()
const doCancelCompensate = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.validate(async (valid, fields) => {
    if (valid) {
      let res: any = await cancelCompensateOrder(cancelOrderForm.value)
      if (res.m != 1 || res.d.bizCode != 1) {
        ElMessage({
          type: 'error',
          message: res.e || res.d.msg,
        })
        return
      }
      ElMessage({
        type: 'success',
        message: '操作成功',
      })
      showCancelCompensateDialog.value = false
      consumeDataList.value.pageIndex = 1
      await loadDataList()
    }
  })
}

// 分页
const background = ref(false)
const disabled = ref(false)

const handleSizeChange = async (val: number) => {
  console.log(`${val} items per page`)
  consumeDataList.value.pageSize = val
  consumeDataList.value.pageIndex = 1
  await loadDataList()
}
const handleCurrentChange = async (val: number) => {
  console.log(`current page: ${val}`)
  consumeDataList.value.pageIndex = val
  await loadDataList()
}

let imsRightsList = (data) => {
  if (data == null || data.length == 0) return '-'
  // 查询data集合中rightsType!=0的数量
  let count = 0
  let usedCount = 0
  let comCount = 0
  for (let i = 0; i < data.length; i++) {
    if (data[i].rightsType != 0) {
      count += 1
      if (data[i].rightsStatus == 1) usedCount += 1
      if (data[i].needCompensate) comCount += 1
    }
  }
  return count + '/' + usedCount + '/' + comCount
}
</script>
<style lang="scss">
.mt10 {
  margin-top: 16px;
}
</style>
