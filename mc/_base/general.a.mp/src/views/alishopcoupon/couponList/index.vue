<template>
  <el-card style="margin: 0 12px">
    <h3>商家券列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="queryParams" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="支付宝活动ID">
            <el-input v-model="queryParams.thirdId" placeholder="请输入支付宝活动ID" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="活动名称">
            <el-input v-model="queryParams.activityName" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="活动状态">
            <el-select v-model="queryParams.state" placeholder="请选择活动状态" clearable>
              <el-option v-for="item in activeState" :key="item.vlaue" :label="item.name" :value="Number(item.value)" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券类型">
            <el-select v-model="queryParams.type" placeholder="请选择券类型" clearable>
              <el-option v-for="item in couponTypes" :key="item.value" :label="item.name" :value="Number(item.value)" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="券核销方">
            <el-select v-model="queryParams.verification" placeholder="请选择券核销方" clearable>
              <el-option v-for="item in verifyType" :key="item.value" :label="item.name" :value="Number(item.value)" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="领券有效期">
            <el-date-picker v-model="dateRange" type="datetimerange" range-separator="至" start-placeholder="开始日期"
              end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTime" />
          </el-form-item>
        </el-col>
      </el-row>

      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleQuery">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>

      <el-divider />

      <el-form-item label-width="0">
        <el-button plain type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button plain type="primary" icon="Refresh" @click="getList">刷新</el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="tableData.listLoading" :data="tableData.data" stripe style="width: 100%">
      <el-table-column prop="ruleNo" label="编号" width="200"/>
      <el-table-column prop="thirdId" label="支付宝活动ID" width="260"/>
      <el-table-column prop="activityName" label="活动名称" width="200"/>
      <el-table-column prop="type" label="券类型">
        <template #default="{ row }">
          {{ getCouponTypeName(row.type) }}
        </template>
      </el-table-column>
      <el-table-column label="总库存">
        <template #default="{ row }">
          {{ row.quantity }} <el-button link type="default" icon="EditPen"
            @click="handleAppendInventory(row)"></el-button>
        </template>
      </el-table-column>
      <el-table-column prop="usedQuantity" label="已投放" >
        <template #default="{ row }">
          {{ row.restQty + row.receiveQty }} 
        </template>
      </el-table-column>
      <el-table-column prop="restQty" label="剩余量" />
      <el-table-column prop="useQty" label="已核销" />
      <el-table-column prop="qtyLimitPerUser" width="180" label="每人领取上限">
        <template #default="{ row }">
          <template v-if="row.qtyLimitPerUser < 1">无上限</template>
          <template v-else>
            {{ row.qtyLimitPerUser }} <el-button link type="default" icon="EditPen"
              @click="handleEditQuantity(row)"></el-button>
          </template>
        </template>
      </el-table-column>
      <el-table-column label="领券有效期" width="180">
        <template #default="{ row }">
          {{ row.startTime }} 至 {{ row.endTime }}
        </template>
      </el-table-column>
      <el-table-column label="券使用有效期" width="180">
        <template #default="{ row }">
          {{ row.useTimeType === 2 ? row.waitDaysAfterReceive === 0 ?
            `券领取后立即生效，生效后${row.validDaysAfterReceive}内可用` :
            `券领取${row.waitDaysAfterReceive}天后生效，生效后${row.validDaysAfterReceive}内可用` :
            `${row.validBeginTime}至${row.validEndTime}`
          }}
        </template>
      </el-table-column>
      <el-table-column prop="verification" label="券核销方">
        <template #default="{ row }">
          {{ row.verification === 1 ? '项目' : '商户' }}
        </template>
      </el-table-column>
      <el-table-column prop="state" label="状态" width="180">
        <template #default="{ row }">
          <el-dropdown size="middle" trigger="click" @command="statusHandle($event, row.ruleNo)"
            v-if="row.state !== null">
            <el-button :type="getStateName(row.state)?.type" :disabled="row.state == 30">
              {{ getStateName(row.state)?.name }}
              <el-icon>
                <ArrowDown />
              </el-icon>
            </el-button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item v-for="(item, index) in statusOptions.filter(f => {
                  if (row.state == 1) {
                    //如果是草稿状态只有上线
                    return f.value == 20
                  } else {
                    return f.values.includes(row.state) && f.value != 1
                  }
                })" :key="index" :command="item.value" :disabled="item.value == -1">{{
                  item.label }}</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="200" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" @click="handleView(row, 'see')">查看</el-button>
          <el-button link type="primary" @click="handleView(row, 'edit')"
            v-if="![31, 21, 30].includes(row.state)">编辑</el-button>
          <el-button link type="primary" @click="handleView(row, 'detail')">领取记录</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
      @pagination="handlePagination" />
  </el-card>


  <!-- 修改总库存弹窗 -->
  <el-dialog v-model="quantityDialogVisible" title="更改数量" width="500px">
    <el-form :model="quantityForm">
      <el-table :data="quantityForm.data">
        <el-table-column prop="ruleNo" label="编号" />
        <el-table-column prop="thirdId" label="支付宝活动ID" />
        <el-table-column prop="activityName" label="活动名称" />
        <el-table-column prop="quantity" label="总库存" />
        <el-table-column prop="restQty" label="可用库存" />
      </el-table>
      <el-radio-group v-model="quantityForm.type" class="my-4">
        <el-radio :label="1">增加</el-radio>
        <!-- <el-radio v-if="quantityForm.diaType === 'perlimit'" :label="2">减少</el-radio> -->
      </el-radio-group>
      <el-form-item>
        <el-input-number v-model="quantityForm.addQuantity" :min="1" :precision="0" :max="quantityForm.data[0].restQty"
          placeholder="大于0的整数" />
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="quantityDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmEditQuantity" :loading="quantityLoading">确定</el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog center class="main-dialog" title="确定下线活动？" v-model="offLineDialogObj.show" width="800px"
    :before-close="offLineDialogVIsibleCloase" :close-on-click-modal="false"><span>确定要下线活动？活动一旦下线不再支持重新上线，请谨慎操作!</span>
    <template #footer>
      <el-button @click="offLineDialogVIsibleCloase">取 消</el-button>
      <el-button type="primary" @click="submitHandleCancleStatus">{{
        offLineDialogObj.time > 0 ? `${offLineDialogObj.time}秒倒计时确定` : '确定'
        }}</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import {
  alishopCouponGetActivityList,
  alishopCouponDeleteActivity,
  alishopCouponUpdateState,
  alishopCouponAppendInventory,
  alishopCouponUpdateQtyLimitPerUser,
  type GetActivityListRequest
} from '@/api/alishopcoupon'
interface ActivityItem {
  activityName: string
  ruleNo: string
  type: number
  state: number
  startTime: string
  endTime: string
  useStartTime: string
  useEndTime: string
  quantity: number
  usedQuantity: number
  remainingQuantity: number
  verifiedQuantity: number
  qtyLimitPerUser: number
  verification: number
}

interface ApiResponse<T> {
  bizCode: number
  data: {
    list: T[]
    total: number
  }
  msg: string
}

const router = useRouter()
const route = useRoute()
const formRef = ref()
const dateRange = ref<[string, string]>(['', ''])
const defaultTime: [Date, Date] = [
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 2, 1, 23, 59, 59),
]
// 表格数据结构
const tableData = ref<{
  data: ActivityItem[]
  pageIndex: number
  pageSize: number
  totalCount: number
  totalPage: number
  listLoading: boolean
}>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: false
})

// 查询参数
const queryParams = reactive<GetActivityListRequest>({
  activityName: '',
  thirdId: '',
  type: undefined,
  state: undefined,
  verification: undefined,
  startTime: '',
  endTime: '',
  pageIndex: 1,
  pageSize: 10,
  mallId: Number(route.query.mallID) || 0
})

// 修改总库存相关
const quantityDialogVisible = ref(false)
const quantityLoading = ref(false)
const quantityForm = ref<any>({
  data: [],
  type: 1,// 1.增加2.减少
  addQuantity: 1,
  ruleNo: '',
  diaType: 'stock'//perlimit
})
const limitForm = reactive({
  ruleNo: '',
  qtyLimitPerUser: 1
})
const activeState = ref<any>([
  { name: '全部', value: 0 },
  { name: '草稿', value: 1 },
  { name: '上线', value: 20 },
  { name: '上线中', value: 21 },
  { name: '上线失败', value: 22 },
  { name: '下线', value: 30 },
  { name: '下线中', value: 31 },
  { name: '下线失败', value: 32 }
])
const couponTypes = ref<any>([
  { name: '全部', value: 0 },
  { name: '兑换券', value: 3 },
  { name: '满减券', value: 1 },
  { name: '折扣券', value: 2 },

]
)
const verifyType = ref<any>([
  { name: '项目', value: 1 },
  { name: '商户', value: 2 },
  { name: '全部', value: 0 },
])
const statusOptions = ref<any>([
  { label: '上线', value: 20, values: [1, 22], type: 'success' },
  // { label: '草稿', value: 1, values: [1], type: 'success' },
  { label: '下线', value: 30, values: [20, 32], type: 'default' },
])
const offLineDialogObj = ref<any>({
  show: false,
  val: 0,
  id: 0,
  time: 5,
  setTimeInterval: null,
})
// 获取列表数据
const getList = async () => {
  try {
    tableData.value.listLoading = true
    const params = { ...queryParams }
    params.startTime = ''
    params.endTime = ''
    if (!isNullOrEmpty(dateRange.value) && dateRange.value?.length === 2) {
      params.startTime = dateRange.value[0]
      params.endTime = dateRange.value[1]
    }
    const res = await alishopCouponGetActivityList(params) as ApiResponse<ActivityItem>
    if (res.bizCode === 1) {
      tableData.value.data = res.data.data || []
      tableData.value.totalCount = res.data.totalCount || 0
      tableData.value.totalPage = Math.ceil(tableData.value.totalCount / tableData.value.pageSize)
    } else {
      ElMessage.error(res.msg || '获取列表失败')
      tableData.value.data = []
      tableData.value.totalCount = 0
      tableData.value.totalPage = 0
    }
  } catch (error) {
    // ElMessage.error('获取列表失败')
    tableData.value.data = []
    tableData.value.totalCount = 0
    tableData.value.totalPage = 0
  } finally {
    tableData.value.listLoading = false
  }
}

// 查询操作
const handleQuery = () => {
  tableData.value.pageIndex = 1
  queryParams.pageIndex = 1
  getList()
}

// 重置操作
const handleReset = () => {
  formRef.value?.resetFields()
  dateRange.value = ['', '']
  Object.assign(queryParams, {
    activityName: '',
    ruleNo: '',
    type: undefined,
    state: undefined,
    verification: undefined,
    startTime: '',
    endTime: '',
    pageIndex: 1
  })
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: false
  }
  getList()
}

// 分页操作
const handlePagination = ({ page, limit }: { page: number; limit: number }) => {
  tableData.value.pageIndex = page
  tableData.value.pageSize = limit
  queryParams.pageIndex = page
  queryParams.pageSize = limit
  getList()
}

// 新增操作
const handleAdd = () => {
  router.push({
    name: 'alishopcoupon-creatConfig',
    query: { mallID: queryParams.mallId, type: 'add' }
  })
}

// 查看操作
const handleView = (row: ActivityItem, type: string) => {
  if (type === 'see') {
    router.push({
      name: 'alishopcoupon-creatConfig',
      query: { mallID: queryParams.mallId, ruleNo: row.ruleNo, type: 'see' }
    })
  } else if (type === 'edit') {
    router.push({
      name: 'alishopcoupon-creatConfig',
      query: { mallID: queryParams.mallId, ruleNo: row.ruleNo, type: 'edit' }
    })
  } else if (type === 'detail') {
    router.push({
      name: 'alishopcoupon-couponDetailsList',
      query: { mallID: queryParams.mallId, ruleNo: row.ruleNo }
    })
  }

}

// 编辑操作
const handleEdit = (row: ActivityItem) => {
  router.push({
    name: 'alishopcoupon-creatConfig',
    query: { mallID: queryParams.mallId, ruleNo: row.ruleNo, type: 'edit' }
  })
}

// 删除操作
const handleDelete = async (row: ActivityItem) => {
  try {
    await ElMessageBox.confirm('确认要删除该活动吗？', '提示', {
      type: 'warning'
    })
    await alishopCouponDeleteActivity(row.ruleNo)
    ElMessage.success('删除成功')
    getList()
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('删除失败')
    }
  }
}

// 更新状态操作
const handleUpdateState = async (row: ActivityItem, state: number) => {
  const action = state === 20 ? '上线' : '下线'
  try {
    await ElMessageBox.confirm(`确认要${action}该活动吗？`, '提示', {
      type: 'warning'
    })
    await alishopCouponUpdateState({ ruleNo: row.ruleNo, state })
    ElMessage.success(`${action}成功`)
    getList()
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error(`${action}失败`)
    }
  }
}

// 追加库存操作
const handleAppendInventory = (row: ActivityItem) => {

  quantityForm.value = {
    data: [row],
    type: 1,
    addQuantity: 1,
    ruleNo: row.ruleNo,
    diaType: 'stock'
  }
  quantityDialogVisible.value = true

}





// 编辑总库存操作
const handleEditQuantity = (row: ActivityItem) => {
  quantityForm.value = {
    data: [row],
    type: 1,
    addQuantity: 1,
    ruleNo: row.ruleNo,
    diaType: 'perlimit'
  }
  quantityDialogVisible.value = true
}

const confirmEditQuantity = async () => {
  if (quantityForm.value.diaType === 'stock') {
    try {
      quantityLoading.value = true
      const res: any = await alishopCouponAppendInventory({
        ruleNo: quantityForm.value.ruleNo,
        stock: quantityForm.value.addQuantity
      })
      if (res?.bizCode === 1) {
        ElMessage.success('修改总库存成功')
        quantityDialogVisible.value = false
        getList()
      } else {
        ElMessage.error(res?.msg || '修改总库存失败')
      }

    } catch (error) {
      // ElMessage.error('修改总库存失败')
    } finally {
      quantityLoading.value = false
    }
  } else {
    confirmUpdateQtyLimit()
  }
}

const confirmUpdateQtyLimit = async () => {
  try {
    quantityLoading.value = true
    const res: any = await alishopCouponUpdateQtyLimitPerUser({
      ruleNo: quantityForm.value.ruleNo,
      qtyLimitPerUser: quantityForm.value.type === 1 ? quantityForm.value.addQuantity : `-${quantityForm.value.addQuantity}`
    })
    if (res?.bizCode === 1) {
      ElMessage.success('修改领取限制成功')
      quantityDialogVisible.value = false
      getList()
    } else {
      ElMessage.error(res.msg || '修改领取限制失败')
    }

  } catch (error) {
    // ElMessage.error('修改领取限制失败')
  } finally {
    quantityLoading.value = false
  }
}

// 券类型名称
const getCouponTypeName = (type: number) => {
  const typeMap: Record<number, string> = {
    1: '满减券',
    2: '折扣券',
    3: '兑换券'
  }
  return typeMap[type] || '-'
}

// 状态名称
const getStateName = (state: number) => {
  const stateMap: any = {
    1: { name: '草稿', type: 'success' },
    20: { name: '上线', type: 'success' },
    21: { name: '上线中', type: 'default' },
    22: { name: '上线失败', type: 'default' },
    30: { name: '下线', type: 'default' },
    31: { name: '下线中', type: 'default' },
    32: { name: '下线失败', type: 'default' }
  }
  return stateMap[state]
}

onMounted(() => {
  if (!queryParams.mallId) {
    ElMessage.warning('缺少项目ID参数')
    return
  }
  getList()
})
const statusHandle = (val: any, id: any) => {
  if (val == 30) {
    offLineDialogObj.value = {
      show: true,
      val,
      id,
      time: 5,
    }
    timeInterval()
  } else {
    ElMessageBox({
      title: '提示',
      message: '是否修改此状态?',
      type: 'warning',

    })
      .then(() => {
        handleStatusFun(val, id)
      })
      .catch(err => {
        console.log(err)
      })
  }
}
const timeInterval = () => {
  offLineDialogObj.value.setTimeInterval = setInterval(() => {
    offLineDialogObj.value.time -= 1
    if (offLineDialogObj.value.time < 1) {
      clearInterval(offLineDialogObj.value.setTimeInterval)
    }
  }, 1000)
}

const handleStatusFun = (val: any, id: any) => {
  alishopCouponUpdateState({
    ruleNo: id,
    state: val,
  })
    .then((res: any) => {
      if (res.bizCode == 1) {
        ElMessage.success('更改成功')

        setTimeout(() => {
          getList()
        }, 1000)
      } else {
        ElMessage.error(res?.msg || '更新失败，请重试')
      }
    })
    .catch((err: any) => {

      console.log(err)
    })
}
const offLineDialogVIsibleCloase = () => {
  offLineDialogObj.value.show = false
  clearInterval(offLineDialogObj.value.setTimeInterval)
  offLineDialogObj.value.time = 5
}
const submitHandleCancleStatus = () => {
  if (offLineDialogObj.value.time < 1) {
    handleStatusFun(offLineDialogObj.value.val, offLineDialogObj.value.id)
    offLineDialogVIsibleCloase()
  }
}
</script>

<style lang="scss" scoped></style>