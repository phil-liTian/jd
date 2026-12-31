<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="180px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable @change="productChange" placeholder="请选择">
                    <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品子项">
                  <el-select v-model="searchData.prodItemId" style="width: 80%" clearable filterable placeholder="请选择">
                    <el-option v-for="item in productBirItemList" :key="item.id" :value="item.id" :label="item.prodItemName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="流水单号">
                  <el-input v-model="searchData.listNo" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="流水变更时间">
                  <el-date-picker
                    v-model="deductTime"
                    @change="onDatePick"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)]"
                    :shortcuts="dateShortcuts"
                    :picker-options="pickerOptions"
                    value-format="YYYY-MM-DD"
                    class="datepickertime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务侧一级单号">
                  <el-input v-model="searchData.refNo" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务侧二级单号">
                  <el-input v-model="searchData.oneBusRefNo" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="变更类型">
                  <el-select v-model="searchData.useType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="抵扣"></el-option>
                    <el-option :value="2" label="退还抵扣"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="抵扣项目">
                  <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="!customerid">
                <el-form-item label="客户">
                  <el-select-v2 v-model="searchData.customerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button :loading="isSearching" size="small" icon="search" round @click="searchFuc" :disabled="isSearching">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            v-if="
              table.pageData.length &&
              hasPermission
            "
            type="primary"
            @click="listExport"
            >导出流水单</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="listNo" width="200" label="流水单号" />
            <el-table-column prop="customerId" width="100" label="客户ID" v-if="!customerid" />
            <el-table-column prop="customerName" width="180" label="客户名称" v-if="!customerid" />
            <el-table-column prop="mallId" width="100" label="抵扣项目ID" />
            <el-table-column prop="mallName" width="180" label="抵扣项目名称" />
            <el-table-column width="160" label="项目使用环境">
              <template v-slot="scope">
                <span v-if="scope.row.mallEntType == 1">正式</span>
                <span v-else-if="scope.row.mallEntType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column prop="prodId" min-width="100" label="产品ID" />
            <el-table-column prop="prodName" min-width="180" label="产品名称" />
            <el-table-column prop="prodItemId" min-width="120" label="计费子产品ID" />
            <el-table-column prop="prodItemName" min-width="130" label="计费子产品名称" />
            <el-table-column min-width="160" label="产品抵扣模式">
              <template v-slot="scope">
                <span v-if="scope.row.deductionAttribute == 0">实时抵扣</span>
                <span v-else-if="scope.row.deductionAttribute == 3">记账抵扣</span>
              </template>
            </el-table-column>
            <el-table-column prop="deductTime" min-width="180" label="流水变更时间" />
            <el-table-column min-width="160" label="变更类型">
              <template v-slot="scope">
                <span v-if="scope.row.useType == 1">抵扣</span>
                <span v-else-if="scope.row.useType == 2">退还抵扣</span>
              </template>
            </el-table-column>
            <el-table-column prop="deductAmount" min-width="160" label="本次变更数量" />
            <el-table-column min-width="120" label="单位">
              <template v-slot="scope">
                <el-text v-if="scope.row.deductionUnit == 1">条</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 2">点</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 3">token</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 4">单</el-text>
              </template>
            </el-table-column>
            <el-table-column min-width="160" label="本次变更明细">
              <template v-slot="scope">
                <span class="blue-text" @click="check(scope)">查看</span>
              </template>
            </el-table-column>
            <el-table-column prop="refId" min-width="200" label="业务侧一级单号" />
            <el-table-column prop="oneBusRefId" min-width="200" label="业务侧二级单号" />
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-if="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            v-model:page="table.pageIndex"
            v-model:limit="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
    <el-dialog title="查看本次变更明细" v-model="dialogDetailVisible" width="45%" @close="dialogDetailVisible = false">
      <el-form :model="deductDetail" class="order-form">
        <el-form-item label="流水单号" label-width="220px">
          <el-text>{{ deductDetail.listNo }}</el-text>
        </el-form-item>
        <el-form-item label="流水单状态" label-width="220px">
          <span>变更成功</span>
        </el-form-item>
        <el-form-item label="变更数量" label-width="220px">
          <el-text>{{ deductDetail.deductAmount }}</el-text>
        </el-form-item>
      </el-form>
      <el-table :data="deductDetail.list">
        <el-table-column type="index" label="编号" width="100" />
        <el-table-column width="150" label="变更类型">
          <template v-slot="scope">
            <span v-if="scope.row.useType == 1">抵扣</span>
            <span v-else-if="scope.row.useType == 2">退还抵扣</span>
          </template>
        </el-table-column>
        <el-table-column prop="deductAmount" label="变更数量" width="150" />
        <el-table-column width="150" label="单位">
          <template v-slot="scope">
            <span v-if="scope.row.deductionUnit == 1">条</span>
            <span v-else-if="scope.row.deductionUnit == 2">点</span>
            <span v-else-if="scope.row.deductionUnit == 3">token</span>
            <span v-else-if="scope.row.deductionUnit == 4">单</span>
          </template>
        </el-table-column>
        <el-table-column width="200" prop="itemOrderNo" label="关联子订单号" />
        <el-table-column width="150" label="子订单类型">
          <template v-slot="scope">
            <span v-if="scope.row.itemOrderType == 1">付费</span>
            <span v-else-if="scope.row.itemOrderType == 2">免费</span>
          </template>
        </el-table-column>
        <el-table-column width="150" label="关联类型">
          <template v-slot="scope">
            <span v-if="scope.row.relationType == 1">履约关联</span>
            <span v-else-if="scope.row.relationType == 2">信用通道</span>
            <span v-else-if="scope.row.relationType == 3">到期续用</span>
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogDetailVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { GetChargeInvokeList, GetChargeInvokeDetailList, GetCustomerBirList } from '@/api/customer'
import { getProductBirList } from '@/api/order/product'
import { getMallList } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import dayjs from 'dayjs'
import { ElMessage } from 'element-plus'

const router = useRoute()
const use_Router = useRouter()
const customerid = router.query.customerid //项目层

// 定义日期范围类型
type DateRange = [string, string]

// 搜索状态控制
const isSearching = ref(false)
let invokeTime = ref('')
// 默认查询当前时间内一个月的数据
const deductTime = ref<DateRange>([dayjs().subtract(1, 'week').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')])
const mallList = reactive([])
const productBirList = reactive([])
const productBirItemList = ref([])
const cmsUserList = reactive([])
let dialogDetailVisible = ref(false)

// 计算权限
const hasPermission = computed(() => {
  // 这里简化处理，实际应该根据项目中的权限检查逻辑来实现
  return true
})

const searchData = reactive({
  mallEntType: '',
  mallId: '',
  prodId: '',
  prodItemId: '',
  useType: '',
  refNo: '',
  oneBusRefNo: '',
  deductionAttribute: 1,
  customerId: '',
  deductTime1: '',
  deductTime2: '',
  listNo: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const deductDetail = reactive({
  id: 0,
  listNo: '',
  deductStatus: '',
  deductionAttribute: 0,
  deductAmount: '',
  list: [],
})

// 日期选择器配置
const pickerOptions = {
  firstDayOfWeek: 7,
  // 日期选择事件
  onPick: ({ maxDate, minDate }) => {
    // 当选择了开始日期，限制结束日期在开始日期后的半年内
    if (minDate && !maxDate) {
      const startDate = dayjs(minDate)
      const maxAllowedDate = startDate.add(6, 'month')
      const currentDate = dayjs()
      
      // 更新日期选择器的禁用日期函数
      pickerOptions.disabledDate = (time) => {
        const timeDay = dayjs(time)
        
        // 结束日期不能早于开始日期
        if (timeDay.isBefore(startDate)) {
          return true
        }
        
        // 结束日期不能超过开始日期后的半年，且不能超过当前日期
        const maxDate = maxAllowedDate.isAfter(currentDate) ? currentDate : maxAllowedDate
        if (timeDay.isAfter(maxDate)) {
          return true
        }
        
        return false
      }
    }
    
    // 当选择了结束日期，限制开始日期在结束日期前的半年内
    if (maxDate) {
      const endDate = dayjs(maxDate)
      const minAllowedDate = endDate.subtract(6, 'month')
      
      // 更新日期选择器的禁用日期函数
      pickerOptions.disabledDate = (time) => {
        const timeDay = dayjs(time)
        
        // 开始日期不能晚于结束日期
        if (timeDay.isAfter(endDate)) {
          return true
        }
        
        // 开始日期不能早于结束日期前的半年
        if (timeDay.isBefore(minAllowedDate)) {
          return true
        }
        
        return false
      }
    }
  },
  // 禁用日期
  disabledDate: (time) => {
    const currentDate = dayjs()
    const timeDay = dayjs(time)
    
    // 不能选择未来的日期
    if (timeDay.isAfter(currentDate)) {
      return true
    }
    
    // 如果是首次选择（两个日期都未选择）
    // 限制在当前日期的半年内
    const sixMonthsAgo = currentDate.subtract(6, 'month')
    if (timeDay.isBefore(sixMonthsAgo)) {
      return true
    }
    
    return false
  }
}

const paginationFuncOrder = async (e: any) => {
  // 如果正在查询中，直接返回
  if (isSearching.value) return
  
  try {
    // 设置查询状态，禁用按钮
    isSearching.value = true
    table.pageIndex = e.page
    table.pageSize = e.limit
    
    // 调用查询接口
    await getList()
  } catch (error) {
    console.error('分页查询出错:', error)
    ElMessage.error('分页查询失败，请重试')
  } finally {
    // 无论成功失败，都要重置查询状态
    isSearching.value = false
  }
}

const searchFuc = async () => {
  // 如果正在查询中，直接返回
  if (isSearching.value) return
  
  try {
    // 设置查询状态，禁用按钮
    isSearching.value = true
    table.pageIndex = 1
    
    // 调用查询接口
    await getList()
  } catch (error) {
    console.error('查询出错:', error)
    ElMessage.error('查询失败，请重试')
  } finally {
    // 无论成功失败，都要重置查询状态
    isSearching.value = false
  }
}

const resetSearchData = () => {
  Object.assign(searchData, {
    customerId: '',
    deductTime1: '',
    deductTime2: '',
    invokeTime1: '',
    invokeTime2: '',
    listNo: '',
    mallEntType: '',
    mallId: '',
    prodId: '',
    prodItemId: '',
    useType: '',
    refNo: '',
    oneBusRefNo: '',
    deductionAttribute: 1,
  })
  invokeTime.value = ''
  deductTime.value = [dayjs().subtract(1, 'week').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
  onDatePick(deductTime.value)
  
  // 重置日期选择器的禁用日期函数
  pickerOptions.disabledDate = (time) => {
    const currentDate = dayjs()
    const timeDay = dayjs(time)
    
    // 不能选择未来的日期
    if (timeDay.isAfter(currentDate)) {
      return true
    }
    
    // 限制在当前日期的半年内
    const sixMonthsAgo = currentDate.subtract(6, 'month')
    if (timeDay.isBefore(sixMonthsAgo)) {
      return true
    }
    
    return false
  }
  
  searchFuc()
}

const productChange = (id) => {
  let item = productBirList.find((f) => f.id == id)
  console.log(item)
  productBirItemList.value = item?.itemList ? item.itemList : []
  searchData.prodItemId = ''
}

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res?.d?.bizCode === 1) {
    const result = res.d?.data || []
    result.forEach((item) => {
      mallList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}
// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({
    pricingModel: 2,
    isSearchItem: 1,
    deductionAttribute: 3,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id,
        prodCode: item.prodCode,
        prodName: item.prodName,
        itemList: item.itemList,
      })
    })
  }
}
// 获取客户下拉列表
const getCmsList = async () => {
  const res: any = await GetCustomerBirList({})
  if (res?.d?.bizCode === 1) {
    const result = res.d?.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.id}]${item.customerName}`,
      })
    })
  }
}

// 日期选择处理函数
const onDatePick = (data) => {
  if (data && data.length === 2) {
    // 检查日期范围是否超过半年（按天数计算，半年按183天计算）
    const startDate = dayjs(data[0])
    const endDate = dayjs(data[1])
    const diffDays = endDate.diff(startDate, 'day') // 获取天数差值
    const HALF_YEAR_DAYS = 183 // 半年按183天计算
    
    if (diffDays > HALF_YEAR_DAYS) {
      // 如果超过半年，显示提示并重置为最近一个月
      ElMessage({
        message: '已超过半年时间范围，已重置为最近一个月的查询',
        type: 'warning'
      })
      
      // 重置为最近一个月
      const newEndDate = dayjs().format('YYYY-MM-DD')
      const newStartDate = dayjs().subtract(1, 'week').format('YYYY-MM-DD')
      
      deductTime.value = [newStartDate, newEndDate]
      searchData.deductTime1 = dayjs(newStartDate).format('YYYY-MM-DD') + ' 00:00:00'
      searchData.deductTime2 = dayjs(newEndDate).format('YYYY-MM-DD') + ' 23:59:59'
    } else {
      // 正常设置日期范围
      searchData.deductTime1 = dayjs(data[0]).format('YYYY-MM-DD') + ' 00:00:00'
      searchData.deductTime2 = dayjs(data[1]).format('YYYY-MM-DD') + ' 23:59:59'
      deductTime.value = data
    }
  } else {
    searchData.deductTime1 = ''
    searchData.deductTime2 = ''
    deductTime.value = ['', '']
  }
}

const dateShortcuts = [
  {
    text: '最近一周',
    value: () => [dayjs().subtract(7, 'day').toDate(), dayjs().toDate()],
  },
  {
    text: '最近一个月',
    value: () => [dayjs().subtract(1, 'month').toDate(), dayjs().toDate()],
  },
  {
    text: '最近三个月',
    value: () => [dayjs().subtract(3, 'month').toDate(), dayjs().toDate()],
  },
  {
    text: '最近半年',
    value: () => [dayjs().subtract(6, 'month').toDate(), dayjs().toDate()],
  },
]

// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url = url.substring(1)
    url = '?' + url
  }
  return url
}

// 导出
const listExport = () => {
  // 验证客户是否选择
  const currentCustomerId = customerid ? customerid : searchData.customerId
  if (!currentCustomerId) {
    ElMessage.error('请先选择客户')
    return
  }

  // 验证时间区间是否选择
  if (!searchData.deductTime1 || !searchData.deductTime2) {
    ElMessage.error('请先选择时间区间')
    return
  }

  // 验证时间区间是否超过一个月
  const startDate = dayjs(searchData.deductTime1)
  const endDate = dayjs(searchData.deductTime2)
  const diffDays = endDate.diff(startDate, 'day')
  const ONE_MONTH_DAYS = 31 // 一个月按31天计算

  if (diffDays > ONE_MONTH_DAYS) {
    ElMessage.error('导出时间区间不能超过一个月，请重新选择时间范围')
    return
  }
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  searchData.customerId = currentCustomerId
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customerChargeOrder/getChargeInvokeListExport${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.customerId = customerid ? customerid : searchData.customerId
  
  // 如果 deductTime1 和 deductTime2 为空，设置默认时间范围为当前时间内一个月
  if (!searchData.deductTime1 || !searchData.deductTime2) {
    const endDate = dayjs().format('YYYY-MM-DD') + ' 23:59:59'
    const startDate = dayjs().subtract(1, 'week').format('YYYY-MM-DD') + ' 00:00:00'
    searchData.deductTime1 = startDate
    searchData.deductTime2 = endDate
    deductTime.value = [dayjs().subtract(1, 'week').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
  }

  var req = {
    ...searchData,
    pageSize: table.pageSize,
    pageIndex: table.pageIndex,
  }
  var res: any = await GetChargeInvokeList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

const check = async (scope) => {
  deductDetail.id = scope.row.id
  deductDetail.listNo = scope.row.listNo
  deductDetail.deductAmount = scope.row.deductAmount
  var res: any = await GetChargeInvokeDetailList({ invokeId: deductDetail.id })
  if (res.m == 1 && res.d.bizCode == 1) {
    deductDetail.list = res.d.data
  }
  dialogDetailVisible.value = true
}

onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getProductBirData()
  getCmsList()
})
onActivated(() => {
  // 调用时机为首次挂载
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
.blue-text {
  color: #409eff;
}
.pm-con {
  padding: 0 20px;
}
:deep(.datepickertime){
  flex-grow:0;
  width:80%;
}
</style>