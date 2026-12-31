<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="150px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable placeholder="请选择">
                    <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品使用状态">
                  <el-select v-model="searchData.prodStatus" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="0" label="未开始"></el-option>
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="2" label="预警"></el-option>
                    <el-option :value="3" label="手动停用"></el-option>
                    <el-option :value="4" label="过期停用"></el-option>
                    <el-option :value="5" label="过期占用信用"></el-option>
                    <el-option :value="6" label="停用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="!mallid">
                <el-form-item label="首次开通时间">
                  <el-date-picker
                    v-model="firstTime"
                    @change="onDatePick"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="mallid">
                <el-form-item label="客户">
                  <el-select-v2 v-model="searchData.customerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="!customerid && !mallid">
              <el-col :span="8">
                <el-form-item label="客户">
                  <el-select-v2 v-model="searchData.customerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            v-if="checkPermission('GetCustomerProductUseListEnable') && !customerid && !mallid"
            @click="changeStatus(1)"
            >启用</el-button
          >
          <el-button
            plain
            size="small"
            type="primary"
            v-if="checkPermission('GetCustomerProductUseListDisable') && !customerid && !mallid"
            @click="changeStatus(2)"
            >禁用</el-button
          >
          <el-button
            plain
            size="small"
            type="primary"
            v-if="
              table.pageData.length &&
              ((checkPermission('GetCustomerProductUseListExport') && !customerid && !mallid) ||
                (checkPermission('GetCustomer_ProductUseListExport') && customerid) ||
                (checkPermission('GetMallCustomerProductUseListRelationExport') && mallid))
            "
            @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="55"> </el-table-column>
            <el-table-column prop="customerId" width="100" label="客户ID" v-if="!customerid && !mallid" />
            <el-table-column prop="customerName" width="180" label="客户名称" v-if="!customerid && !mallid" />
            <el-table-column prop="prodId" width="100" label="产品ID" />
            <el-table-column prop="prodName" width="180" label="产品名称" />
            <el-table-column min-width="160" label="产品抵扣模式">
              <template v-slot="scope">
                <span v-if="scope.row.deductionAttribute == 0">实时抵扣</span>
                <span v-else-if="scope.row.deductionAttribute == 3">记账抵扣</span>
              </template>
            </el-table-column>
            <el-table-column prop="customerName" min-width="180" label="当前所属客户" v-if="mallid" />
            <el-table-column min-width="140" :label="mallid ? '客户产品使用状态' : '产品使用状态'">
              <template v-slot="scope">
                <span v-if="scope.row.prodStatus == 0">未开始</span>
                <span v-else-if="scope.row.prodStatus == 1">正常</span>
                <span v-else-if="scope.row.prodStatus == 2">预警</span>
                <span v-else-if="scope.row.prodStatus == 3">手动停用</span>
                <span v-else-if="scope.row.prodStatus == 4">过期停用</span>
                <span v-else-if="scope.row.prodStatus == 5">占用信用</span>
                <span v-else-if="scope.row.prodStatus == 6">停用</span>
              </template>
            </el-table-column>
            <el-table-column prop="totalEffectDeduction" min-width="180" label="项目历史付费总抵扣量" v-if="mallid" />
            <el-table-column prop="totalEffectDeductionFree" min-width="180" label="项目历史免费总抵扣量" v-if="mallid" />
            <el-table-column prop="totalEffectAmount" min-width="200" label="" v-if="!mallid">
              <template #header>
                <el-tooltip class="box-item" effect="dark" content="含税" placement="top-start">
                  <el-text
                    >当前产品资金剩余（元）<el-icon class="el-icon--right"> <QuestionFilled /> </el-icon
                  ></el-text>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="totalEffectFree" min-width="160" label="产品剩余免费抵扣量" v-if="!mallid" />
            <el-table-column prop="creditDurationHour" min-width="180" label="信用时长总额（小时）" v-if="!mallid" />
            <el-table-column prop="creditDurationSurplus" min-width="200" label="信用时长余额（小时）" v-if="!mallid" />
            <el-table-column min-width="120" label="单位">
              <template v-slot="scope">
                <el-text v-if="scope.row.deductionUnit == 1">条</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 2">点</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 3">token</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 4">单</el-text>
              </template>
            </el-table-column>
            <el-table-column prop="firstCustomerName" min-width="160" label="首签客户" v-if="mallid" />
            <el-table-column prop="firstTime" min-width="160" label="首签时间" v-if="mallid" />
            <el-table-column prop="firstTime" min-width="160" label="首次开通时间" v-if="!mallid" />
            <el-table-column label="操作" width="240" fixed="right" v-if="!mallid">
              <template v-slot="scope">
                <template v-for="(item, index) in scope.row.operate" :key="item.type">
                  <el-button v-if="index < 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                </template>
                <el-popover placement="bottom-end" :width="150" trigger="hover" v-if="scope.row.operate.length > 2">
                  <div class="popover-bts">
                    <template v-for="(item, index) in scope.row.operate" :key="item.type">
                      <el-button v-if="index >= 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                    </template>
                  </div>
                  <template #reference>
                    <el-button type="text" size="small"
                      >更多<el-icon class="el-icon--right"> <ArrowDown /> </el-icon
                    ></el-button>
                  </template>
                </el-popover>
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-if="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
    <el-dialog v-model="updateDialogVisible" :title="updateForm.type === 0 ? '设置资金余额预警' : '调整信用时长'" width="25%" @close="updateDialogCancel">
      <el-form :model="updateForm" ref="updateRuleRef" :rules="updateRules" class="order-form">
        <el-form-item label="设置预警额度" prop="alarmCount" label-width="120px" v-if="updateForm.type === 0">
          <el-input-number v-model="updateForm.alarmCount" placeholder="填写预警额度" :controls="false" :min="0" style="width: 60%" />
        </el-form-item>
        <el-form-item label="单位" prop="deductionUnit" label-width="120px" v-if="updateForm.type === 0">
          <el-text>元</el-text>
        </el-form-item>
        <el-form-item label="当前分配信用时长" label-width="220px" v-if="updateForm.type === 1">
          <el-text>{{ updateForm.creditDurationBase }} 小时</el-text>
        </el-form-item>
        <el-form-item label="当前信用用量告警阈值" label-width="220px" v-if="updateForm.type === 1">
          <el-text style="margin-right: 5px">{{ updateForm.warningCountBase }}</el-text>
          <el-text v-if="updateForm.deductionUnit == 1">条</el-text>
          <el-text v-else-if="updateForm.deductionUnit == 2">点</el-text>
          <el-text v-else-if="updateForm.deductionUnit == 3">token</el-text>
          <el-text v-else-if="updateForm.deductionUnit == 4">单</el-text>
        </el-form-item>
        <el-form-item label="调整信用时长" prop="creditDurationHour" label-width="220px" v-if="updateForm.type === 1">
          <el-input-number
            v-model="updateForm.creditDurationHour"
            placeholder="填写信用时长"
            :controls="false"
            :min="0"
            style="width: 80%; margin-right: 10px"
          />
          <el-text>小时</el-text>
        </el-form-item>
        <el-form-item label="调整信用告警阈值" prop="warningCount" label-width="220px" v-if="updateForm.type === 1">
          <el-input-number v-model="updateForm.warningCount" placeholder="调整信用告警阈值" :controls="false" :min="0" style="width: 80%; margin-right: 10px" />
          <el-text v-if="updateForm.deductionUnit == 1">条</el-text>
          <el-text v-else-if="updateForm.deductionUnit == 2">点</el-text>
          <el-text v-else-if="updateForm.deductionUnit == 3">token</el-text>
          <el-text v-else-if="updateForm.deductionUnit == 4">单</el-text>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="updateDialogCancel">取消</el-button>
          <el-button type="primary" @click="update(updateRuleRef)" :loading="loadingSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="操作记录" v-model="dialogHistoryVisible" width="45%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column prop="opTime" label="操作时间" width="200" />
        <el-table-column prop="opName" label="操作人" width="200" />
        <el-table-column prop="opTypeName" label="操作类型" width="180" />
        <el-table-column prop="opRemark" label="操作内容" width="250" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" @click="dialogHistoryVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import {
  GetUsePageList,
  GetMallProductUseList,
  GetCustomerBirList,
  CustomerDisable,
  CustomerEnable,
  UpdateAlarm,
  UpdateCredit,
  GetOpList,
} from '@/api/customer'
import { getProductBirList } from '@/api/order/product'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import checkPermission from '@/utils/permission'
const router = useRoute()
const customerid = router.query.customerid //客户层
const mallid = router.query.mallid //项目层

const multipleSelection = ref([])
const firstTime = ref('')
const productBirList = reactive([])
const cmsUserList = reactive([])
const dialogHistoryVisible = ref(false)
const updateDialogVisible = ref(false)
let loadingSubmit = ref(false)
const updateRuleRef = ref()

const searchData = reactive({
  customerId: '',
  firstTime1: '',
  firstTime2: '',
  mallId: '',
  prodId: '',
  prodStatus: '',
})

const table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})
let historyTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
})
const updateForm = reactive({
  id: '',
  alarmCount: 0,
  creditDurationHour: 0,
  warningCount: 0,
  deductionUnit: 0,
  creditDurationBase: 0,
  warningCountBase: 0,
  type: 0, //0设置预警额度 1调整信用额度
})

const updateRules = reactive({
  alarmCount: [{ required: true, trigger: 'blur', message: '请填写预警额度' }],
  creditDurationHour: [{ required: true, trigger: 'blur', message: '请填写信用额度' }],
  warningCount: [{ required: true, trigger: 'blur', message: '请填写告警阈值' }],
})

const onDatePick = (data: string[]) => {
  searchData.firstTime1 = data ? data[0] + ' 00:00:00' : ''
  searchData.firstTime2 = data ? data[1] + ' 23:59:59' : ''
}

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    customerId: '',
    firstTime1: '',
    firstTime2: '',
    mallId: '',
    prodId: '',
    prodStatus: '',
  })
  firstTime.value = ''
  searchFuc()
}

// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({
    pricingModel: 2,
    deductionAttribute: 3,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id + '',
        prodCode: item.prodCode,
        prodName: item.prodName,
      })
    })
  }
}

// 获取客户下拉列表
const getCmsList = async () => {
  let postData = {}
  if (mallid) {
    postData.mallId = mallid
  }
  const res: any = await GetCustomerBirList(postData)
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.id}]${item.customerName}`,
      })
    })
  }
}

const update = async (updateRuleRef: any) => {
  await updateRuleRef.validate(async (valid: boolean, fields: any) => {
    if (valid) {
      loadingSubmit.value = true
      let data = {
        id: updateForm.id,
        alarmCount: updateForm.type === 0 ? updateForm.alarmCount : '',
        creditDurationHour: updateForm.type === 1 ? updateForm.creditDurationHour : '',
        warningCount: updateForm.type === 1 ? updateForm.warningCount : '',
      }
      const res: any = updateForm.type === 0 ? await UpdateAlarm(data) : await UpdateCredit(data)
      loadingSubmit.value = false
      if (res.m === 1 && res.d.bizCode === 1) {
        updateDialogCancel()
        getList()
      } else {
        ElMessage.error(res.d.msg)
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const updateDialogCancel = () => {
  updateDialogVisible.value = false
  updateForm.alarmCount = 0
  updateForm.creditDurationHour = 0
  updateForm.deductionUnit = 0
  updateForm.creditDurationBase = 0
  updateForm.warningCount = 0
  updateForm.warningCountBase = 0
  updateForm.id = ''
  updateForm.type = 0
}

const handleSelectionChange = (val: { id: number }[]) => {
  multipleSelection.value = val
}

const changeStatus = async (status: number) => {
  if (multipleSelection.value.length === 0) {
    ElMessage.error('请选择至少一个产品')
    return
  }
  let idList: any[] = []
  multipleSelection.value.forEach((ele: { id: number }) => {
    idList.push(ele.id)
  })
  var req = {
    idList: idList,
  }
  var res: any = status === 1 ? await CustomerEnable(req) : await CustomerDisable(req)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage(status === 1 ? '启用成功' : '禁用成功')
    getList()
    return
  }
  ElMessage.error(status === 1 ? '启用失败' : '禁用失败')
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customerChargeManage/${mallid ? 'mall/' : ''}export${obj2Param(req)}`
}

// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}
//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await GetOpList({
    refId: id,
    refType: 3,
  })
  if (res.m === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d
  }
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.customerId = customerid ? customerid : searchData.customerId
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }

  var res: any = mallid ? await GetMallProductUseList(req) : await GetUsePageList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {
      const element = orderList[index]
      element.operate = []
      if (!customerid && checkPermission('GetCustomerProductUseListWarning')) {
        element.operate.push({
          name: '设置预警额度',
        })
      }
      if (!customerid && checkPermission('GetCustomerProductUseListCredit')) {
        element.operate.push({
          name: '设置信用时长',
        })
      }

      if (!customerid) {
        element.operate.push({
          name: '操作记录',
        })
      }
      if ((checkPermission('GetCustomerProductUseListRelation') && !customerid) || (checkPermission('GetCustomer_ProductUseListRelation') && customerid)) {
        element.operate.push({
          name: '查看关联项目',
        })
      }
      if ((checkPermission('GetCustomerBillList') && !customerid) || (checkPermission('GetCustomer_BillList') && customerid)) {
        element.operate.push({
          name: '查看账单',
        })
      }
    }
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: any }) => {
  switch (name) {
    case '设置预警额度':
      updateForm.id = scope.row.id
      updateForm.deductionUnit = scope.row.deductionUnit
      updateForm.alarmCount = scope.row.alarmCount
      updateForm.type = 0
      updateDialogVisible.value = true
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '设置信用时长':
      updateForm.id = scope.row.id
      updateForm.type = 1
      updateForm.deductionUnit = scope.row.deductionUnit
      updateForm.creditDurationBase = scope.row.creditDurationHour
      updateForm.warningCountBase = scope.row.warningCount
      updateForm.creditDurationHour = scope.row.creditDurationHour
      updateForm.warningCount = scope.row.warningCount
      updateDialogVisible.value = true
      break
    case '查看关联项目':
      window.open(
        `${process.env.VUE_APP_LOCAL}a/pms2/customer/productUsage/${customerid ? 'customer/' : ''}relation?itemid=${scope.row.id}&prodid=${
          scope.row.prodId
        }&customerid=${customerid ? customerid : scope.row.customerId}&isCustomer=${customerid ? 1 : 0}`
      )
      break
    case '查看账单':
      window.open(
        `${process.env.VUE_APP_LOCAL}a/pms2/customer/bill/${customerid ? 'customer/' : ''}list?prodid=${scope.row.prodId}&customerid=${
          customerid ? customerid : scope.row.customerId
        }`
      )
      break
  }
}
onMounted(() => {
  // 初始进入后加载数据
  getProductBirData()
  getCmsList()
})
onActivated(() => {
  searchData.mallId = router.query.mid ? router.query.mid : searchData.mallId
  searchData.prodId = router.query.prodId ? router.query.prodId : searchData.prodId
  searchData.customerId = router.query.customerId ? router.query.customerId : searchData.customerId
  getList()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
.pm-con {
  padding: 0 20px;
}
</style>
