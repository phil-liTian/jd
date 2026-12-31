<template>
  <el-container>
    <el-main>
      <el-form ref="searchFormRef" label-width="auto" size="large" :model="formHeader">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户ID" prop="userId">
              <el-input v-model="formHeader.userId" placeholder="用户ID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员卡号" prop="userCardId">
              <el-input v-model="formHeader.userCardId" clearable placeholder="会员卡号" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号码" prop="mobile">
              <el-input v-model="formHeader.mobile" clearable placeholder="手机号码" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="订单号" prop="tradeID">
              <el-input v-model="formHeader.tradeID" clearable placeholder="订单号" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="消费店铺" prop="shopName">
              <el-input v-model="formHeader.shopName" clearable placeholder="消费店铺" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="计划ID" prop="planId">
              <el-input v-model="formHeader.planId" clearable placeholder="计划ID" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="券名称" prop="couponName">
              <el-input v-model="formHeader.couponName" clearable placeholder="券名称" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="券模板编号" prop="couponRuleNo">
              <el-input v-model="formHeader.couponRuleNo" clearable placeholder="券模板编号" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="营销时间">
              <el-date-picker
                v-model="defaultTime"
                type="datetimerange"
                range-separator="~"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                unlink-panels
                format="YYYY-MM-DD HH:mm:ss"
                value-format="YYYY-MM-DD HH:mm:ss"
                :disabled-date="disabledDate"
                :default-time="defaultTime"
                :default-value="defaultTime"
                :clearable="false"
                :editable="false"
                @change="defaultTimePickHandle"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label=" ">
              <el-button round plain size="default" type="primary" @click="checkHandler">查询</el-button>
            </el-form-item>
          </el-col>
        </el-row>

        <el-row v-if="checkPermission(16)" justify="end" style="margin-bottom: 20px">
          <el-space :size="0">
            <el-button size="default" @click="handleExportList('ConsumeTrackCouponDisUnitExport')" type="primary">券码拆分导出</el-button>
            <el-popover
              placement="bottom-start"
              :width="200"
              content="导出报表同时按照营销计划触发ID、券码（编号） 分组。一次营销触发若发放多张券（多个券码），则存在多条数据。"
            >
              <template #reference>
                <el-button size="default" link circle>
                  <Icon id="icon-info" :size="16" />
                </el-button>
              </template>
            </el-popover>
            <el-button size="default" @click="handleExportList('ConsumeTrackOrderDisUnitExport')" type="primary">订单拆分导出</el-button>
            <el-popover
              placement="bottom-start"
              :width="200"
              content="导出报表同时按照营销计划触发ID、订单号分组。一次营销计划触发若涉及到多个订单，则存在多条数据。"
            >
              <template #reference>
                <el-button size="default" link circle>
                  <Icon id="icon-info" :size="16" />
                </el-button>
              </template>
            </el-popover>
            <el-button size="default" @click="handleExportList('ConsumeTrackOrderUnitExport')" type="primary">订单合并导出</el-button>
            <el-popover placement="bottom-start" :width="200" content="导出报表按照营销计划触发ID进行分组，即一次营销计划触发只有一条数据。">
              <template #reference>
                <el-button size="default" link circle>
                  <Icon id="icon-info" :size="16" />
                </el-button>
              </template>
            </el-popover>
          </el-space>
        </el-row>
      </el-form>
      <el-table :data="tableData.data" stripe border>
        <el-table-column prop="mallID" label="项目ID" />
        <el-table-column prop="userId" label="用户ID" width="120" />
        <el-table-column prop="userCardId" label="会员卡号" width="180" />
        <el-table-column prop="userCardLevelName" label="会员等级" width="120" />
        <el-table-column prop="mobile" label="手机号" width="150" />
        <el-table-column prop="name" label="姓名" width="120" />
        <el-table-column label="订单号/店铺ID/店铺/订单金额/交易时间/积分渠道" min-width="500">
          <template v-slot="scope">
            <el-row :gutter="10" v-for="items in scope.row.eventRecords" :key="items.tradeSerialNo">
              {{ `${items.tradeID}, ${items.shopID}, ${items.shopName}, ${items.paymentAmount}元, ${items.realEventTime}, ${items.bonusChannel}` }}
            </el-row>
          </template>
        </el-table-column>
        <el-table-column prop="totalAmount" label="订单总额" sortable width="120" />
        <el-table-column prop="planId" label="营销计划ID" width="120" />
        <el-table-column prop="planName" label="营销计划名称" width="120" />
        <el-table-column prop="guid" label="节点ID" width="120" />
        <el-table-column prop="guname" label="节点名称" width="150" />
        <el-table-column prop="eventTime" label="营销时间" sortable width="180" />
        <el-table-column label="券名称/券模板编号/数量" min-width="380">
          <template v-slot="scope">
            <el-row :gutter="10">
              <el-col :span="18" style="word-break: break-all" v-for="items in scope.row.coupons" :key="items.couponId">{{
                `${items.name}, (${items.ruleNo}), *${items.totalCount}`
              }}</el-col>
              <el-col v-if="scope.row.coupons.length" :span="6"> <el-button type="primary" link @click="lookCouponNo(scope.row)">查看券码</el-button> </el-col>
            </el-row>
          </template>
        </el-table-column>
        <el-table-column prop="bonus" label="积分" sortable />
        <el-table-column prop="reachedChanceIBRName" label="满赠机会" min-width="100" />
        <el-table-column prop="groupBuyChanceName" label="团购机会" min-width="100" />
        <el-table-column v-if="!isGroupProject" prop="giftBagName" label="套餐大礼包" min-width="120" />
        <el-table-column prop="gameChanceName" label="游戏机会" min-width="100" />
        <el-table-column prop="medalName" label="勋章" />
        <el-table-column prop="refund" label="是否退货退积分退还权益" min-width="200">
          <template v-slot="scope">{{ scope.row.refund ? '是' : '否' }}</template>
        </el-table-column>
        <el-table-column prop="refundResult" label="是否已退权益" min-width="150">
          <template v-slot="scope">
            {{ getRefundResult(scope.row.refundResult) }}
          </template>
        </el-table-column>
        <!-- <el-table-column prop="remark" label="备注" /> -->
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>
  <el-dialog v-model="dialogVisible" title="查看券码" width="800px" style="max-width: 90%">
    <div class="page-table">
      <el-table :data="couponTable" row-key="id" border stripe v-loading="tableData.isLoading" style="width: 100%">
        <el-table-column prop="name" label="券名称" min-width="100" />
        <el-table-column prop="ruleNo" label="券模板编号" min-width="160" />
        <el-table-column prop="totalCount" label="发券数量" min-width="60" />
        <el-table-column label="券码(编号)" min-width="200">
          <template #default="{ row }">
            <div class="eventMore">
              <div class="event-item" v-for="(item, index) in row.coupons" :key="index">
                <label>{{ item.VCode }}</label>
                （ <label>{{ item.CouponID }}</label
                >）
              </div>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-row justify="center">
          <el-button type="danger" link>若当前弹框中的“发券数量”与列表中的“ 发券数量”不一致，其原因是用户将部分券转赠给了他人。 </el-button>
          <el-button type="primary" @click="dialogVisible = false"> 关闭 </el-button>
        </el-row>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import Icon from '@/components/Icon.vue'
import dayjs from 'dayjs'
import { DownLoadEmum } from '@/utils/enumData'
import { type FormInstance } from 'element-plus'

const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const projectID = ref(route.query.projectID)
const searchFormRef = ref<FormInstance>()
const defaultTime = ref<any>([dayjs().subtract(6, 'day').format('YYYY-MM-DD 00:00:00'), dayjs().format('YYYY-MM-DD 23:59:59')])
const formHeader = reactive<any>({
  userId: '',
  userCardId: '',
  mobile: '',
  tradeID: '',
  shopName: '',
  planId: '',
  couponName: '',
  couponRuleNo: '',
  eventBeginTime: defaultTime.value[0],
  eventEndTime: defaultTime.value[1],
  groupProjectID: '',
  projectID: projectID.value,
  lastId: 0,
})
const dialogVisible = ref(false)
const couponTable = ref([])
const tableData = reactive<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  isLoading: false,
})
const refundResultOptions = reactive([
  {
    label: '未退权益',
    value: 0,
  },
  {
    label: '已退权益',
    value: 1,
  },
  {
    label: '已退部分权益',
    value: 2,
  },
  {
    label: '退权益失败',
    value: 3,
  },
])
onMounted(() => {
  getListData()
})
const checkHandler = () => {
  getListData()
}
const getListData = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await getPurchaseTraceabilityListAPI({ pageIndex: tableData.pageIndex, pageSize: tableData.pageSize, ...formHeader })
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  tableData.isLoading = false
}
const handleExportList = async (type: any) => {
  const res: any = await exportPurchaseTraceabilityListAPI({ exportMode: DownLoadEmum[type], ...formHeader })
  if (res?.bizCode === 1) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
      type: 'success',
    }).then(() => {
      window.open($commonJS.getDownLoadUrl(), '_blank')
    })
  } else {
    ElMessage.error(res?.msg || '下载失败，请稍后重试！')
  }
}
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getListData()
}
//时间选择
function defaultTimePickHandle(res: any) {
  formHeader.eventBeginTime = `${res && res[0]}` || ''
  formHeader.eventEndTime = `${res && res[1]}` || ''
}
//设置只能搜索一个月内的数据
const disabledDate = (time: any) => {
  if (defaultTime.value && defaultTime.value[0]) {
    // 获取选择的开始日期
    const startDate = defaultTime.value[0].replace(/-/g, '/')
    // 允许的最大日期（开始日期后3个月）
    const maxDate = new Date(startDate)
    const nowDate = new Date()
    maxDate.setMonth(maxDate.getMonth() + 3)
    // 允许的最小日期（开始日期前3个月）
    const minDate = new Date(startDate)
    minDate.setMonth(minDate.getMonth() - 3)
    // 禁用超出开始日期一个月范围的日期
    return time.getTime() > nowDate.getTime() || time.getTime() > maxDate.getTime() || time.getTime() < minDate.getTime()
  }
  // 如果没有选择开始日期，则不禁用任何日期
  return false
}
const lookCouponNo = async (row: any) => {
  couponTable.value = []
  dialogVisible.value = true
  const res: any = await getCouponList({
    mallId: row.mallID,
    UID: row.userId,
    BusinessIDList: row.coupons.map((m: any) => m.batchID),
  })
  const result = res?.data?.GetCouponListByBusinessIDsDic
  couponTable.value = row.coupons.map((m: any) => {
    return {
      ...m,
      coupons: result[m.batchID]?.filter((f: any) => f.CouponRuleID === m.couponId),
    }
  })
}
const getRefundResult = (id) => {
  return refundResultOptions.find((item) => item.value === id)?.label || ''
}
</script>
<style lang="scss" scoped></style>
