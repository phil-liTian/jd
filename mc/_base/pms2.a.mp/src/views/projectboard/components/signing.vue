<template>
  <div>
    <div class="tit-bar">
      <span class="txt"
        >已签约产品<span class="txt blue" v-if="table.total > 0">({{ table.total }})</span></span
      >
    </div>
    <el-container class="tab-bar">
      <div class="tbox">
        <span
          >过期产品数<el-tooltip placement="top-start" content="已签约产品中过期未续保的产品数">
            <el-icon class="icon"><Warning /></el-icon> </el-tooltip
        ></span>
        <span class="red-l">
          {{ table.detail.expiredCount + table.detail.delayCount }}<span class="red-s">个 </span><span class="s"> (延期产品数</span
          ><span class="red-s" @click="delayCheck">{{ table.detail.delayCount }}个</span><span class="s"> 过期未延期产品数</span
          ><span class="red-s" @click="unDelayCheck">{{ table.detail.expiredCount }}个</span><span class="s">)</span>
        </span>
      </div>
      <div class="tbox">
        <span
          >累计延期时长<el-tooltip placement="top-start" content="已签约产品中过期未续保且当前操作为延期的产品，当前延期总时长">
            <el-icon class="icon"><Warning /></el-icon> </el-tooltip
        ></span>
        <span class="red-l">{{ table.detail.delayDays }}<span class="red-s">天</span></span>
      </div>
      <div class="tbox">
        <span
          >欠费金额<el-tooltip placement="top-start" content="已签约产品中过期未续保且当前操作为延期的产品造成的欠费金额之和">
            <el-icon class="icon"><Warning /></el-icon> </el-tooltip
        ></span>
        <span class="red-l">{{ toThousands(table.detail.delayFees) }}<span class="red-s">元</span></span>
      </div>
      <div class="tbox">
        <span
          >续约产品数<el-tooltip placement="top-start" content="当前产品服务类型为维保的产品数量">
            <el-icon class="icon"><Warning /></el-icon> </el-tooltip
        ></span>
        <span class="blue-l" @click="renewCheck">{{ table.detail.renewCount }}<span class="blue-s">个</span></span>
      </div>
      <div class="tbox">
        <span
          >停用产品数<el-tooltip placement="top-start" content="当前产品使用状态为已停用的产品数量">
            <el-icon class="icon"><Warning /></el-icon> </el-tooltip
        ></span>
        <span class="red-l" @click="stopCheck">{{ table.detail.stopCount }}<span class="red-s">个</span></span>
      </div>
      <div class="tbox">
        <span
          >本年度库存收入<el-tooltip placement="top-start" content="本年度维保库存收入额">
            <el-icon class="icon"><Warning /></el-icon> </el-tooltip
        ></span>
        <span class="blue-l">{{ toThousands(table.detail.yearIncome) }}<span class="blue-s">元</span></span>
      </div>
    </el-container>
    <div class="result-box">
      <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
        <el-table-column prop="prodId" width="130" label="产品ID" />
        <el-table-column prop="prodName" width="200" label="产品名称" />
        <el-table-column width="130" label="产品类型">
          <template v-slot="scope">
            <span v-if="scope.row.prodLable == 1">项目层产品</span>
            <span v-else-if="scope.row.prodLable == 2">集团层产品</span>
            <span v-else-if="scope.row.prodLable == 3">BI项目组产品</span>
          </template>
        </el-table-column>
        <el-table-column width="130" label="定价模式">
          <template v-slot="scope">
            <span v-if="scope.row.prodPricingModel == 1">时长定价</span>
            <span v-else-if="scope.row.prodPricingModel == 2">用量定价</span>
            <span v-else-if="scope.row.prodPricingModel == 3">人天定价</span>
            <span v-else-if="scope.row.prodPricingModel == 4">按单定价</span>
          </template>
        </el-table-column>
        <el-table-column width="320" label="产品服务起止时间">
          <template v-slot="scope">
            <el-tooltip placement="top" :disabled="!scope.row.showMaintStartEndTimes">
              <template #content
                ><span style="white-space: pre-wrap">{{ scope.row.maintStartEndTimes }}</span></template
              >
              <span class="table-colum-longtxt">{{ scope.row.maintStartEndTime }}</span>
            </el-tooltip>
          </template>
        </el-table-column>
        <el-table-column width="190" label="产品使用状态">
          <template v-slot="scope">
            <span class="yellow" v-if="scope.row.maintStatus == 0">未开始</span>
            <span class="green" v-else-if="scope.row.maintStatus == 1">正常</span>
            <span class="red" v-else-if="scope.row.maintStatus == 2">即将过期</span>
            <span v-else-if="scope.row.maintStatus == 3">已延期</span>
            <span class="red" v-else-if="scope.row.maintStatus == 4">已过期</span>
            <span class="red" v-else-if="scope.row.maintStatus == 5">已停用</span>
            <span class="yellow" v-else-if="scope.row.maintStatus == 99">待上线维保确认</span>
          </template>
        </el-table-column>
        <el-table-column width="190" label="当前服务类型">
          <template v-slot="scope">
            <span-yellow v-if="scope.row.orderType == 1">首签</span-yellow>
            <span v-else-if="scope.row.orderType == 2">续保</span>
            <span v-else-if="scope.row.orderType == 3">延期</span>
            <span v-else-if="scope.row.orderType == 4">试用</span>
            <span v-else-if="scope.row.orderType == 5">赠送</span>
          </template>
        </el-table-column>
        <el-table-column prop="nextMaintTime" width="200" label="续保最晚应签约时间" />
        <el-table-column label="操作" width="120" fixed="right">
          <template v-slot="scope">
            <el-popover placement="bottom-end" :width="100" trigger="hover" v-if="scope.row.operate.length > 0">
              <div class="popover-bts">
                <template v-for="(item, index) in scope.row.operate" :key="item.type">
                  <div>
                    <el-button type="text" size="small" @click="operate(item.name, item.type, scope)">{{ item.name }}</el-button>
                  </div>
                </template>
              </div>
              <template #reference>
                <el-button type="text" size="small"
                  >查看订单<el-icon class="el-icon--right"><ArrowDown /></el-icon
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
</template>
<script lang="ts" setup>
import { getSignList, getSignDetail } from '@/api/order/product'
import { ref, reactive, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { toThousands } from '@/utils/index'
import { react } from '@babel/types'
import { el } from 'element-plus/es/locale'
const use_Router = useRouter()
const router = useRoute()
let isDelayCheck = ref(false)
let isUnDelayCheck = ref(false)
let isRenewCheck = ref(false)
let isStopCheck = ref(false)
let isProbationToSignCheck = ref(false)
let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  detail: {
    delayCount: 0,
    delayDays: 0,
    delayFees: 0,
    expiredCount: 0,
    renewCount: 0,
    stopCount: 0,
    yearIncome: 0,
  },
  listLoading: false,
  emptyShow: false,
})

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList(null)
}
const getList = async (postData: any) => {
  table.listLoading = true
  var req = postData ? postData : { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  var res: any = await getSignList(req)
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.pageData.forEach((element) => {
      let operate = []
      element.showMaintStartEndTimes = false
      if (element.planOrderList) {
        element.maintStartEndTimes = ''
        let leng = element.planOrderList.length
        element.showMaintStartEndTimes = leng > 0
        element.planOrderList.forEach((ele, index) => {
          element.maintStartEndTimes +=
            index < leng - 1
              ? `${ele.startTime} ~ ${ele.endTime} ${getOrderTypeName(ele.orderType, false)}\n`
              : `${ele.startTime} ~ ${ele.endTime} ${getOrderTypeName(ele.orderType, false)}`
          operate.push({
            type: ele.orderType,
            name: getOrderTypeName(ele.orderType, true),
          })
        })
      } else {
        operate.push({
          type: element.orderType,
          name: getOrderTypeName(element.orderType, true),
        })
      }
      element.operate = operate.filter((item, index, self) => {
        return self.findIndex((t) => JSON.stringify(t) === JSON.stringify(item)) === index
      })
      element.maintStartEndTime =
        element.maintenanceStartTime && element.maintenanceEndTime ? `${element.maintenanceStartTime} ~ ${element.maintenanceEndTime}` : ''
    })
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
  table.listLoading = false
}

const getOrderTypeName = (orderType: number, isButton: boolean) => {
  let name = ''
  switch (orderType) {
    case 1:
      name = isButton ? '首签订单' : '首签'
      break
    case 2:
      name = isButton ? '维保订单' : '续保'
      break
    case 3:
      name = isButton ? '延期订单' : '延期'
      break
    case 4:
      name = isButton ? '试用订单' : '试用'
      break
    case 5:
      name = isButton ? '赠送订单' : '赠送'
      break
  }
  return name
}

const delayCheck = () => {
  isDelayCheck.value = !isDelayCheck.value
  isUnDelayCheck.value = false
  isRenewCheck.value = false
  isStopCheck.value = false
  isProbationToSignCheck.value = false
  table.pageIndex = 1
  let req = { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  if (isDelayCheck.value) {
    req.orderType = 3 //延期产品数
  }
  getList(req)
}
const unDelayCheck = () => {
  isUnDelayCheck.value = !isUnDelayCheck.value
  isDelayCheck.value = false
  isRenewCheck.value = false
  isStopCheck.value = false
  isProbationToSignCheck.value = false
  table.pageIndex = 1
  let req = { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  if (isUnDelayCheck.value) {
    req.maintStatus = 4 //过期未延期产品数
  }
  getList(req)
}
const renewCheck = () => {
  isRenewCheck.value = !isRenewCheck.value
  isUnDelayCheck.value = false
  isDelayCheck.value = false
  isStopCheck.value = false
  isProbationToSignCheck.value = false
  table.pageIndex = 1
  let req = { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  if (isRenewCheck.value) {
    req.orderType = 2 //续约产品数
  }
  getList(req)
}
const stopCheck = () => {
  isStopCheck.value = !isStopCheck.value
  isRenewCheck.value = false
  isUnDelayCheck.value = false
  isDelayCheck.value = false
  isProbationToSignCheck.value = false
  table.pageIndex = 1
  let req = { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  if (isStopCheck.value) {
    req.maintStatus = 5 //停用产品数
  }
  getList(req)
}

const probationToSignCheck = () => {
  isProbationToSignCheck.value = !isProbationToSignCheck.value
  isRenewCheck.value = false
  isUnDelayCheck.value = false
  isDelayCheck.value = false
  isStopCheck.value = false
  table.pageIndex = 1
  let req = { mallId: router.query.mallId, pageSize: table.pageSize, pageIndex: table.pageIndex }
  if (isProbationToSignCheck.value) {
    req.orderType = 6 //试用转付费
  }
  getList(req)
}

// 查询项目已签约产品使用明细
const getDetail = async () => {
  const res: any = await getSignDetail({ mallId: router.query.mallId })
  if (res.d.bizCode === 1) {
    let detail = res.d.data
    table.detail.delayCount = detail.delayCount ? detail.delayCount : 0
    table.detail.delayDays = detail.delayDays ? detail.delayDays : 0
    table.detail.delayFees = detail.delayFees ? detail.delayFees : 0
    table.detail.expiredCount = detail.expiredCount ? detail.expiredCount : 0
    table.detail.renewCount = detail.renewCount ? detail.renewCount : 0
    table.detail.stopCount = detail.stopCount ? detail.stopCount : 0
    table.detail.yearIncome = detail.yearIncome ? detail.yearIncome : 0
  }
}

const operate = (name: string, type: number, scope: { row: { prodId: number; prodLable: number; projectId: number; mallId: number } }) => {
  let param = `orderType=${type}&prodId=${scope.row.prodId}`
  param += scope.row.prodLable === 1 ? `&mallId=${scope.row.mallId}` : `&projectId=${scope.row.projectId}`
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/product/manage?${param}`)
}

onMounted(() => {
  // 初始进入后加载数据
  getList(null)
  getDetail()
})
defineExpose({
  probationToSignCheck,
})
</script>
<style scoped lang="scss">
.tit-bar {
  display: flex;
  padding: 47px 20px 0 20px;
  background-color: #fff;
  align-items: center;
  .txt {
    margin: 0px;
    font-size: 18px;
    color: #303133;
    font-weight: 500;
    &.blue {
      color: #409eff;
    }
  }
}
.tab-bar {
  padding: 20px;
  .tbox {
    background-image: linear-gradient(180deg, #eef4fd, #ffffff);
    border-radius: 4px;
    padding: 10px 20px;
    margin-right: 10px;
    min-width: 160px;
    display: flex;
    flex-direction: column;
    .icon {
      position: relative;
      top: 2px;
      margin: 0 2px;
      color: #747b86;
    }
    span {
      font-size: 14px;
      color: #444444;
      font-weight: 400;
      .s {
        font-size: 12px;
      }
      &.red-l {
        font-size: 24px;
        color: #f56c6c;
        font-weight: 500;
        margin-top: 1px;
      }
      .red-s {
        font-size: 12px;
        color: #f56c6c;
        font-weight: 500;
      }
      &.blue-l {
        font-size: 24px;
        color: #409eff;
        font-weight: 500;
        margin-top: 1px;
      }
      .blue-s {
        font-size: 12px;
        color: #409eff;
        font-weight: 500;
      }
    }
  }
}
.result-box {
  padding: 0 20px;
  span {
    font-size: 14px;
    color: #444444;
    font-weight: 400;
    &.yellow {
      color: #e6a23b;
      font-weight: 600;
    }
    &.green {
      color: #67c239;
      font-weight: 600;
    }
    &.red {
      color: #f56c6c;
      font-weight: 600;
    }
  }
}
</style>
