<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="会员：" prop="member">
                <el-input v-model="searchForm.member" clearable placeholder="请输入会员卡号或手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单编号：" prop="orderNo">
                <el-input v-model="searchForm.orderNo" clearable placeholder="请输入订单编号" />
              </el-form-item>
            </el-col>
            
             <el-col :span="8">
              <el-form-item label="核销单号：" prop="verificationNo">
                <el-input v-model="searchForm.verificationNo" clearable placeholder="请输入核销单号" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
           <el-col :span="8">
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
            <el-col :span="8">
              <el-form-item label="商户：" prop="shopId">
                <el-select v-model="searchForm.shopId" filterable remote clearable reserve-keyword placeholder="请输入商户名称" :remote-method="remoteShopData">
                <el-option v-for="item in shopList" :key="item.shopID"
                 :label="item.shopName+'('+item.shopCode+')'" :value="item.shopID" />
              </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单状态：" prop="orderStatus">
                <el-select v-model="searchForm.orderStatus" placeholder="全部" clearable size="large">
                  <el-option label="全部" value="" />
                  <el-option label="核销成功" value="1" />
                  <el-option label="已撤销" value="3" />
                </el-select>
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
        <!-- <el-button plain type="primary" @click="goToRuleManage" v-if="checkPermission('couponVerificationRuleList')">
          <el-icon><Setting /></el-icon>券核销规则管理
        </el-button> -->
        <el-button plain type="primary" @click="handleExport">
          <el-icon><Download /></el-icon>导出
        </el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="orderDataList.data" ref="multipleTable" stripe>
          <el-table-column label="核销单号" prop="verificationNo" width="160"></el-table-column>
          <el-table-column label="订单编号" prop="orderNo" width="200"></el-table-column>
          <el-table-column label="UID" prop="uid" width="140"></el-table-column>
          <el-table-column label="会员卡号" prop="cardNo" width="180"></el-table-column>
          <el-table-column label="手机号" prop="mobile" width="130"></el-table-column>
          <el-table-column label="创建时间" prop="createTime" width="160"></el-table-column>
          <el-table-column label="商户" width="200">
            <template #default="scope">
              {{ scope.row.shopName }}({{ scope.row.shopCode }})
            </template>
          </el-table-column>
          <el-table-column label="订单金额" width="100">
            <template #default="scope">
              {{ formatAmount(scope.row.orderAmount) }}
            </template>
          </el-table-column>
           <el-table-column label="抵扣金额" width="100">
            <template #default="scope">
              {{ formatAmount(scope.row.deductionAmount) }}
            </template>
          </el-table-column>
          <el-table-column label="抵扣张数" width="100">
            <template #default="scope">
              <el-button link type="primary" @click="showCouponDetails(scope.row)">
                {{ scope.row.deductionCount }}
              </el-button>
            </template>
          </el-table-column>
          <el-table-column label="订单状态" prop="orderStatusName" width="130"></el-table-column>
          <el-table-column label="最后修改时间" prop="updateTime" width="160"></el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination v-model:current-page="orderDataList.pageIndex" v-model:page-size="orderDataList.pageSize"
            :page-sizes="[5,20, 30, 50, 100]"  :disabled="disabled" :background="background"
            layout="total, sizes, prev, pager, next, jumper" :total="orderDataList.totalCount" @size-change="handleSizeChange"
            @current-change="handleCurrentChange" />
      </div>
    </div>
  </div>

  <!-- 核销券明细对话框 -->
  <el-dialog
    v-model="couponDetailsVisible"
    title="核销券明细"
    width="60%"
    :before-close="handleDialogClose"
  >
    <el-table :data="currentCoupons" stripe style="width: 100%">
      <el-table-column label="券核销规则ID" prop="couponVerifyRuleId" width="120"></el-table-column>
      <el-table-column label="券标题" prop="couponTitle" min-width="180"></el-table-column>
      <el-table-column label="券模板编号" prop="couponTemplateCode" min-width="180"></el-table-column>
      <el-table-column label="券码" prop="vcode" width="180"></el-table-column>
      <el-table-column label="抵扣门槛" prop="deductible" width="120">
        <template #default="scope">
          {{ formatAmount(scope.row.deductible) }}
        </template>
      </el-table-column>
      <el-table-column label="抵扣金额" prop="deductionAmount" width="120">
        <template #default="scope">
          {{ formatAmount(scope.row.deductionAmount) }}
        </template>
      </el-table-column>
      <el-table-column label="券有效期" width="180">
        <template #default="scope">
          {{ scope.row.effectiveTimeStart }}<br />
          {{ scope.row.effectiveTimeEnd }}
        </template>
      </el-table-column>
      <!-- <el-table-column label="规则说明" prop="ruleDesc"></el-table-column> -->
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="couponDetailsVisible = false">关闭</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { debounce } from 'lodash'
import { Search, View, Setting, Download } from '@element-plus/icons-vue'
import { couponVerificationOrderList, exportCouponVerificationOrderList } from '@/api/pos'
import { shopDataList } from '@/api/common.ts'
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import config from '@/utils/config'
import { useRoute, useRouter } from 'vue-router'
import store from '@/stores'

// 核销券明细对话框相关
const couponDetailsVisible = ref(false)
const currentCoupons = ref([])

// 显示券明细
const showCouponDetails = (row) => {
  if (row.coupons && Array.isArray(row.coupons)) {
    currentCoupons.value = row.coupons
  } else {
    // 如果没有数据，显示空数组
    currentCoupons.value = []
  }
  couponDetailsVisible.value = true
}

// 关闭对话框
const handleDialogClose = () => {
  couponDetailsVisible.value = false
}

const shopList = ref<any>([])
const remoteShopData = debounce(async (query: string) => {
  const res: any = await shopDataList({
    MallID: mallId,
    keyWord: query,
  })
  shopList.value = res.d.data || []
}, 100)

// 格式化金额：如果大于两位小数四舍五入保留两位小数，如果小于等于两位小数原始输出
const formatAmount = (amount) => {
  if (!amount && amount !== 0) return ''
  
  // 转换为数字确保处理正确
  const num = Number(amount)
  if (isNaN(num)) return amount
  
  // 获取小数位数
  const decimalPlaces = (num.toString().split('.')[1] || '').length
  
  // 如果小数位数大于2，四舍五入保留两位小数
  if (decimalPlaces > 2) {
    return num.toFixed(2)
  }
  
  // 如果小数位数小于等于2，原样输出
  return amount
}

const route = useRoute()
const router = useRouter()
let mallId: number = store.getters.mallId
const title = ref(route.meta.title)

let defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

let goToRuleManage = () => {
  // 跳转到券核销规则管理页面
  router.push({
    name: 'coupon-verificationRule',
    query: {
      mallId: mallId,
    },
  })
}

const searchForm = ref({
  member: null,
  orderNo: null,
  verificationNo: null,
  merchant: null,
  orderStatus: null,
  createTimes: null,
})

const orderDataList = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

let loadDataList = async () => {
  // 处理日期范围
  let params = { ...searchForm.value }
  if (params.createTimes && params.createTimes.length === 2) {
    params.createStartTime = params.createTimes[0]
    params.createEndTime = params.createTimes[1]
    delete params.createTimes
  }

  const res: any = await couponVerificationOrderList({
    MallID: mallId,
    pageIndex: orderDataList.value.pageIndex,
    pageSize: orderDataList.value.pageSize,
    ...params,
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    orderDataList.value = Object.assign(orderDataList.value, {
      data: result.data,
      totalCount: result.totalCount ? result.totalCount : 0,
    })
  } else {
    orderDataList.value = Object.assign(orderDataList.value, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
  console.log(orderDataList.value)
}

let handleSearch = async () => {
  orderDataList.value.pageIndex = 1
  await loadDataList()
}

onMounted(async () => {
  await loadDataList()
})

// 分页
const background = ref(false)
const disabled = ref(false)

const handleSizeChange = async (val: number) => {
  console.log(`${val} items per page`)
  orderDataList.value.pageSize = val
  orderDataList.value.pageIndex = 1
  await loadDataList()
}
const handleCurrentChange = async (val: number) => {
  console.log(`current page: ${val}`)
  orderDataList.value.pageIndex = val
  await loadDataList()
}

const handleExport = async () => {
    // 处理日期范围
  let params = { ...searchForm.value }
  if (params.createTimes && params.createTimes.length === 2) {
    params.createStartTime = params.createTimes[0]
    params.createEndTime = params.createTimes[1]
    delete params.createTimes
  }
    const res: any = await exportCouponVerificationOrderList({
      MallID: mallId,
      ...params,
    })
    if (res.m != 1 || res.d.bizCode != 1) {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
    return
  }
  window.open(`${config.local}/a/home/export/mlist?mallID=${mallId}`)
}
</script>
<style lang="scss">
.mt10 {
  margin-top: 16px;
}
</style>
