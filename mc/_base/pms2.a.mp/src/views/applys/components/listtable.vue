<template>
  <div class="mg_row_content">
    <div class="mg_row_head">
      本次开通清单
      <div class="tit_r" v-if="listType === 'approve' || listType === 'additional' || listType === 'maint'">
        待拆分金额：{{ price }}（元）
        <el-button type="primary" size="small" plain @click="handleCheckPrice">自动拆分</el-button>
      </div>
    </div>
    <div class="mg_row_content">
      <el-table :data="tableData" style="width: 100%" :row-class-name="tableRowClassName" header-row-class-name="header_row_class_name" :span-method="objectSpanMethod" v-if="listType === 'detail'" max-height="600">
        <el-table-column prop="prodCode" label="编号" min-width="80" />
        <el-table-column prop="applyName" label="下单人" min-width="80" />
        <el-table-column prop="prodName" label="产品" min-width="80" />
        <el-table-column prop="prodLable" label="产品类型" min-width="80">
          <template #default="{ row }">
            <span>{{ prodLableOptions[row.prodLable] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="pricingAmount" label="产品基准价（元）" min-width="140">
          <template #default="{ row }">
            <span>{{ row.pricingModelType === 0 ? row.pricingAmount :
              `${row.pricingAmount}(${pricingModelTypeOptions[row.pricingModelType]})` }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="mallName" label="项目" min-width="140">
          <template #default="{ row }">
            <span>{{ row.mallName ? `[${row.mallId}]${row.mallName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="groupName" label="集团" min-width="140">
          <template #default="{ row }">
            <span>{{ row.groupName ? `[${row.groupId}]${row.groupName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="projectName" label="BI项目组" min-width="140">
          <template #default="{ row }">
            <span>{{ row.projectName ? `[${row.projectId}]${row.projectName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="onLineFileList" label="上线确认单" min-width="140">
          <template #default="{ row }">
            <el-button type="text" link v-if="row.onLineFileList && row.onLineFileList.length" @click="downloadFiles(row.onLineFileList)">点击下载</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="finalFileList" label="终验确认单" min-width="140">
          <template #default="{ row }">
            <el-button type="text" link v-if="row.finalFileList && row.finalFileList.length" @click="downloadFiles(row.finalFileList)">点击下载</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="delayOnlineRemark" label="延期上线说明" min-width="140" />
      </el-table>
      <el-table :data="tableData" style="width: 100%" :row-class-name="tableRowClassName" max-height="600" header-row-class-name="header_row_class_name" :span-method="objectSpanMethod"
        v-if="listType === 'approve' || listType === 'additional' || listType === 'maint' || listType === 'trial' || listType === 'given'">
        <el-table-column prop="prodCode" label="编号" min-width="80" />
        <el-table-column prop="prodId" label="产品ID" min-width="80" />
        <el-table-column prop="prodName" label="产品名称" min-width="80" />
        <el-table-column prop="prodLable" label="产品类型" min-width="80">
          <template #default="{ row }">
            <span>{{ prodLableOptions[row.prodLable] }}</span>
          </template>
        </el-table-column>
        <template v-if="listType === 'trial'">
          <el-table-column prop="useDay" label="试用时长（天）" min-width="140" />
        </template>
        <template v-if="listType === 'given'">
          <el-table-column prop="planOnlineTime" label="赠送开始时间" min-width="140" />
          <el-table-column prop="planFinalTime" label="赠送结束时间" min-width="140" />
        </template>
        <el-table-column prop="prodPricingModel" label="定价模式" min-width="80">
          <template #default="{ row }">
            <span>{{ prodPricingModelOptions[row.prodPricingModel] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="pricingAmount" label="产品基准价（元）" min-width="140">
          <template #default="{ row }">
            <span>{{ row.pricingModelType === 0 ? row.pricingAmount :
              `${row.pricingAmount}(${pricingModelTypeOptions[row.pricingModelType]})` }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="autoSplitPricing" label="是否自动拆分金额" min-width="140" v-if="listType === 'approve' || listType === 'additional' || listType === 'maint'">
          <template #default="{ row }">
            <span>{{ row.autoSplitPricing === 0 ? '否' : '是' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="categoryName" label="产品一级分类" min-width="140" />
        <el-table-column prop="categorySecondName" label="产品二级分类" min-width="140" />
        <el-table-column prop="mallName" label="项目" min-width="140">
          <template #default="{ row }">
            <span>{{ row.mallName ? `[${row.mallId}]${row.mallName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="groupName" label="集团" min-width="140">
          <template #default="{ row }">
            <span>{{ row.groupName ? `[${row.groupId}]${row.groupName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="projectName" label="BI项目组" min-width="140">
          <template #default="{ row }">
            <span>{{ row.projectName ? `[${row.projectId}]${row.projectName}` : '' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="projectMallName" label="关联项目" min-width="140">
          <template #default="{ row }">
            <span>{{ row.projectMallName && row.projectMallName.length > 20 ? `${row.projectMallName.slice(0, 20)}...` :
              row.projectMallName }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="customMadeRemark" label="备注" min-width="140" />
        <el-table-column prop="orderPrice" label="首年实施费用（元）" fixed="right" min-width="180" v-if="listType === 'approve' || listType === 'additional'">
          <template #default="{ row, $index }">
            <el-input-number style="width: 120px" :max="99999999.99" v-model="row.orderPrice" :precision="2" :controls="false" @change="(currentValue, oldValue) => handlePrice(currentValue, oldValue, $index)" />
          </template>
        </el-table-column>
        <el-table-column prop="maintPrice" label="维保费用（元）" fixed="right" min-width="160" v-if="listType === 'approve' || listType === 'additional'">
          <template #default="{ row, $index }">
            <el-input-number style="width: 120px" :max="99999999.99" v-model="row.maintPrice" :precision="2" :controls="false" @change="(currentValue, oldValue) => handleMaintPrice(currentValue, oldValue, $index)" />
          </template>
        </el-table-column>
        <el-table-column prop="orderPrice" label="拆分金额（元）" fixed="right" min-width="160" v-if="listType === 'maint'">
          <template #default="{ row, $index }">
            <el-input-number style="width: 120px" :max="99999999.99" v-model="row.orderPrice" :precision="2" :controls="false" @change="(currentValue, oldValue) => handlePrice(currentValue, oldValue, $index)" />
          </template>
        </el-table-column>
        <template v-if="listType === 'given'">
          <el-table-column prop="" label="调整赠送周期" min-width="140" fixed="right">
            <template #default="{ row, $index }">
              <el-button type="text" @click="changeWeek(row, $index)">调整周期</el-button>
            </template>
          </el-table-column>
        </template>
      </el-table>
    </div>

    <div class="mg_row_content" v-if="listType === 'approve' && formData.contractPost === 1">
      <el-form>
        <el-form-item label="合同补录提醒时间" label-width="175px" size="large" :rules="{ required: true, trigger: 'change', message: '请选择合同补录提醒时间' }">
          <el-date-picker v-model="ruleForm.contractReminderTime" type="datetime" value-format="YYYY-MM-DD HH:mm:ss" placeholder="请选择合同补录提醒时间" />
        </el-form-item>
      </el-form>
    </div>
    <div class="mg_row_content" v-if="listType === 'approve' || listType === 'additional' || listType === 'maint' || listType === 'trial' || listType === 'given'">
      <el-button type="primary" @click="approveHandle(1, 2)" :loading="loadingSubmit" v-if="checkPermission('PmsOrderApprove')">审批通过</el-button>
      <el-button @click="dialogTableVisible = true" v-if="checkPermission('PmsOrderApprove') && !isLimit">驳回</el-button>
      <el-button @click="editHandle" v-if="checkPermission('CheckPmsOrderDetail') && !isLimit">编辑订单</el-button>
      <el-button @click="approveHandle(2, '')" :loading="loadingSave" v-if="checkPermission('PmsOrderApprove') && !isLimit">暂存</el-button>
    </div>
  </div>
  <el-dialog v-model="dialogTableVisible" title="驳回">
    <el-form>
      <el-form-item label="驳回原因" label-width="128px" size="large" :rules="{ required: true, trigger: 'change', message: '请输入驳回原因' }">
        <el-input v-model="ruleForm.rejectReason" placeholder="请输入驳回原因" type="textarea" clearable maxlength="150" show-word-limit></el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogTableVisible = false">取消</el-button>
        <el-button type="primary" @click="approveHandle(1, 3)" :loading="loadingSubmit" v-if="checkPermission('PmsOrderApprove')"> 提交 </el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog v-model="week.visible" title="调整赠送周期">
    <el-form>
      <el-form-item label="赠送周期" label-width="128px" size="large" :rules="{ required: true, trigger: 'change', message: '请选择赠送周期' }">
        <el-date-picker v-model="week.timeRange" type="datetimerange" start-placeholder="开始时间" end-placeholder="结束时间" :default-time="defaultTimeRange" value-format="YYYY-MM-DD HH:mm:ss" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="week.visible = false">取消</el-button>
        <el-button type="primary" @click="setWeek" v-if="checkPermission('PmsOrderApprove')"> 提交 </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { reactive, ref, onMounted, nextTick, defineProps } from 'vue'
import { Approve } from '@/api/applys'
import { ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { downloadFile } from '@/utils/download'

const isLimit = useRoute().query.f === '1'
const orderType = useRoute().query.orderType
const aValue = useRoute().query.a

const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}

const router = useRouter()

const props = defineProps(['formData', 'groupContractProducts', 'listType'])

let loadingSave = ref(false)
let loadingSubmit = ref(false)

const prodLableOptions = {
  1: '项目产品',
  2: '集团产品',
  3: '数据产品',
}
const prodPricingModelOptions = {
  1: '时长定价',
  2: '用量定价',
  3: '人天定价',
  4: '按单定价',
}
const pricingModelTypeOptions = {
  1: '每日',
  2: '每月',
  3: '每年',
  4: '每条',
  5: '每人天',
  6: '每单',
}

const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])

const tableData = reactive([])

const tableRowClassName = ({ rowIndex }) => {
  if (rowIndex % 2 === 1) {
    return 'grey_row'
  }
}
const objectSpanMethod = ({ column }) => {
  if (column.property === 'needOrderPrice') {
    return {
      rowspan: 10,
      colspan: 1,
    }
  }
}

const ruleForm: any = reactive({
  contractReminderTime: '',
  approveStatus: '',
  orderId: props.formData.id,
  orderItemRequestList: [],
  rejectReason: '',
  tempStorage: '',
})

const approveHandle = async (tempStorage: number, approveStatus: any) => {
  ruleForm.approveStatus = approveStatus
  ruleForm.tempStorage = tempStorage
  if (props.listType === 'approve' || props.listType === 'maint') {
    ruleForm.orderItemRequestList = tableData.map((m) => {
      const { id, orderPrice, maintPrice } = m
      return {
        id,
        orderPrice,
        maintPrice,
      }
    })
  }
  if (tempStorage === 1) {
    loadingSubmit.value = true
  } else {
    loadingSave.value = true
  }
  const res: any = await Approve(ruleForm)
  loadingSubmit.value = false
  loadingSave.value = false
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    router.push({
      path: '/a/pms2/order/manage',
      query: {
        orderType: orderType,
      },
    })
  } else {
    ElMessage.error(res.d.msg)
  }
}

let dialogTableVisible = ref(false)

let price = ref(0)
let autoSplitPrice = ref(0)
let isSplitPrice = ref(true)

const handlePrice = (val, old, index) => {
  if (typeof val !== 'number') {
    nextTick(() => {
      tableData[index].orderPrice = old
    })
    return
  }
  const newval: number = val * 1000 - old * 1000
  price.value = Number(((price.value * 1000 - newval) / 1000).toFixed(2))
  isSplitPrice.value = true
}
const handleMaintPrice = (val, old, index) => {
  if (typeof val !== 'number') {
    nextTick(() => {
      tableData[index].maintPrice = old
    })
    return
  }
  const newval: number = val * 1000 - old * 1000
  price.value = Number(((price.value * 1000 - newval) / 1000).toFixed(2))
  isSplitPrice.value = true
}
const handleCheckPrice = () => {
  if (autoSplitPrice.value <= 0) return
  if (!isSplitPrice.value) return
  const noAutoSplitPrice = tableData.reduce((a, b) => a + (b.autoSplitPricing === 0 ? b.orderPrice : 0) * 1000, 0)
  let countPrice = 0
  tableData.forEach((f, i) => {
    if (f.autoSplitPricing === 1) {
      f.orderPrice = (((Number(props.formData.totalDecimal) * 1000 - noAutoSplitPrice) / autoSplitPrice.value) * f.pricingAmount).toFixed(2)
    }
    countPrice += Number(f.orderPrice) * 1000 + f.maintPrice * 1000
  })
  price.value = Number(((Number(props.formData.totalDecimal) * 1000 - countPrice) / 1000).toFixed(2))
  isSplitPrice.value = false
}
const week: any = reactive({
  visible: false,
  timeRange: [],
  index: '',
  id: '',
  records: [],
})
const changeWeek = (row: any, index: any) => {
  week.timeRange = [row.planOnlineTime, row.planFinalTime]
  week.index = index
  week.id = row.id
  week.visible = true
}
const setWeek = () => {
  tableData[week.index].planOnlineTime = week.timeRange[0]
  tableData[week.index].planFinalTime = week.timeRange[1]
  week.visible = false
  const i = week.records.findIndex((f) => f.id === week.id)
  const o = {
    id: week.id,
    startTime: week.timeRange[0],
    endTime: week.timeRange[1],
  }
  if (i > -1) {
    week.records[i] = o
  } else {
    week.records.push(o)
  }
  ruleForm.orderItemRequestList = week.records
}

const editHandle = () => {
  switch (props.listType) {
    case 'approve':
      router.push({ path: '/a/pms2/applys/add', query: { id: props.formData.id, d: props.listType, f: isLimit ? 1 : 0, a: aValue } })
      break
    case 'additional':
      router.push({ path: '/a/pms2/applys/add', query: { id: props.formData.id, d: props.listType } })
      break
    case 'trial':
      router.push({ path: '/a/pms2/applys/order', query: { id: props.formData.id, d: props.listType } })
      break
    case 'given':
      router.push({ path: '/a/pms2/applys/order', query: { id: props.formData.id, d: props.listType } })
      break
    case 'maint':
      router.push({ path: '/a/pms2/applys/add', query: { id: props.formData.id, d: 'renewal' } })
      break

    default:
      break
  }
}

onMounted(() => {
  let fullPrice = 0
  props.groupContractProducts.data.forEach((f, i) => {
    tableData.push(f)
    fullPrice += f.orderPrice * 1000 + f.maintPrice * 1000
    if (f.autoSplitPricing === 1) {
      autoSplitPrice.value += f.pricingAmount * 1000
    }
  })
  price.value = Number(((Number(props.formData.totalDecimal) * 1000 - fullPrice) / 1000).toFixed(2))
})
</script>

<style lang="scss">
.tit_r {
  display: inline-block;
  float: right;
  font-size: 14px;
  color: #f56c6c;
}
</style>
