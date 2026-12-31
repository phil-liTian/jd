<template>
  <div style="padding: 10px">
    <el-container style="background: #fff">
      <el-main>
        <el-form label-width="120" ref="formHeadersRef" :model="formHeaders">
          <el-row>
            <el-col :span="6">
              <el-form-item label="用户订单ID:" prop="mtOrderId">
                <el-input v-model="formHeaders.mtOrderId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="退款ID:" prop="mtReturnOrderId">
                <el-input v-model="formHeaders.mtReturnOrderId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="是否已消费退:" prop="ynConsumReturn">
                <el-select v-model="formHeaders.ynConsumReturn" placeholder="请选择">
                  <el-option label="全部" :value="null"></el-option>
                  <el-option label="是" :value="1"></el-option>
                  <el-option label="否" :value="0"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="美团点评团单ID:" prop="mtDealGroupId">
                <el-input v-model="formHeaders.mtDealGroupId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="MP三方团单ID:" prop="mcDealGroupId">
                <el-input v-model="formHeaders.mcDealGroupId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="团单名称:" prop="dealGruopName">
                <el-input v-model="formHeaders.dealGruopName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户手机号:" prop="mobile">
                <el-input v-model="formHeaders.mobile" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="UID:" prop="userId">
                <el-input v-model="formHeaders.userId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="退券状态:" prop="couponStatus">
                <el-select v-model="formHeaders.couponStatus" placeholder="请选择">
                  <el-option v-for="(item, index) in refundStatusArr" :value="item.value" :label="item.label"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="团单类型:" prop="productType">
                <el-select v-model="formHeaders.productType" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="代金券" :value="2"></el-option>
                  <el-option label="团购" :value="1"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="退款发起时间:" prop="name">
                <el-date-picker v-model="dateRangeObj.refundDate" type="daterange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间"></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button plain round @click="formBtnHanlder('search')" :icon="Search" type="primary">搜索</el-button>
              <el-button plain round @click="formBtnHanlder('reset')" :icon="RefreshLeft">重置</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <h1 style="margin-right: 12px">退单列表</h1>
            <el-button v-if="checkPermission('mtshop_return_order_export')" @click="formBtnHanlder('exoport')" type="primary">导出</el-button>
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column width="180" label="退单ID" property="mtReturnId" />
              <el-table-column width="180" label="用户订单ID" property="mtOrderId" />
              <el-table-column label="退券数目" property="refundCount">
                <template v-slot="scope">
                  <el-button @click="tableBtnsHandler('coupon', scope.row)" type="primary" link>{{ scope.row.refundCount }}</el-button>
                </template>
              </el-table-column>
              <el-table-column width="150" label="退券状态" property="refundCouponStatus">
                <template v-slot="scope">
                  <el-text type="info" link>{{ refundStatusArr.find((item: any) => item.value == scope.row.refundCouponStatus)?.label }}</el-text>
                </template>
              </el-table-column>
              <el-table-column width="170" label="退券发起时间" property="requestTime" />
              <el-table-column width="130" label="是否已消费退" property="ynConsumReturn">
                <template v-slot="scope">
                  {{ scope.row.ynConsumReturn ? '是' : '否' }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="美团点评团单ID" property="mtdgId" />
              <el-table-column width="130" label="MP三方团单ID" property="mcdgId" />
              <el-table-column width="170" label="团单名称" property="productName" />
              <el-table-column label="团单类型" property="productType">
                <template v-slot="scope">
                  {{ scope.row.productType === 2 ? '代金券' : '团购' }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="用户ID" property="userId">
                <template v-slot="scope">
                  {{ scope.row.userId > 0 ? scope.row.userId : '/' }}
                </template>
              </el-table-column>
              <el-table-column width="180" label="手机号" property="mobile" />
              <el-table-column width="130" label="用户昵称" property="nickName" />
              <el-table-column width="180" label="美团点评OpenUserId" property="mtOpenUserId" />
              <el-table-column width="170" label="已消费退单申请渠道" property="applyRefundChannelDesc" />
              <el-table-column width="130" label="申请退款原因" property="applyRefundReason" />
              <el-table-column width="130" label="审批人账号" property="auditOperatorName" />
              <el-table-column width="130" label="审批人姓名" property="auditOperatorMpName" />
              <el-table-column label="备注" property="desc" />
              <el-table-column label="操作" property="">
                <template v-slot="scope">
                  <el-button v-if="scope.row.refundCouponStatus === 3" @click="tableBtnsHandler('verify', scope.row)" type="primary" link>审核</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
  </div>
  <el-dialog center title="审核" v-model="dialogObj.verifyObj.show">
    <el-form>
      <el-form-item label="审核结果：">
        <el-radio-group v-model="dialogObj.verifyObj.type">
          <el-radio :value="1">通过</el-radio>
          <el-radio :value="2">驳回</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="总投放库存：">
        <el-input type="texteare" row="4" v-model="dialogObj.verifyObj.reamrk" placeholder="请输入"></el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogObj.verifyObj.show = false">取消</el-button>
      <el-button type="primary" @click="dialogBtnHanderl">确定</el-button>
    </template>
  </el-dialog>
  <el-dialog center title="退券信息" v-model="dialogObj.couponObj.show">
    <el-form>
      <el-form-item label="数目：">{{ dialogObj.couponObj.data?.length }} </el-form-item>
      <el-form-item>
        <el-table center :data="dialogObj.couponObj.data" stripe highlight-current-row>
          <el-table-column label="券码" property="code">
            <template v-slot="scope">
              <el-button link @click="tableBtnsHandler('detail', scope.row)" type="primary">{{ scope.row.code }}</el-button>
            </template>
          </el-table-column>
          <el-table-column label="使用状态" property="couponStatus">
            <template v-slot="scope">
              {{ couponStatusArr.find((item: any) => item.value === scope.row.couponStatus)?.label }}
            </template>
          </el-table-column>
          <el-table-column label="备注" property="desc" />
        </el-table>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="dialogObj.couponObj.show = false">关闭</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { dayjs } from 'element-plus'
import { Search, Download, RefreshLeft } from '@element-plus/icons-vue'
import checkPermission from '@/utils/permission'
const route = useRoute()
const router = useRouter()
const formHeadersRef = ref<FormInstance>()
const dateRangeObj = ref({
  refundDate: [],
})
const dialogObj = ref<any>({
  show: false,
  couponObj: { show: false, data: null },
  verifyObj: { show: false, type: 1, remark: '' },
})
const formHeaders = ref<any>({
  mtOrderId: route.query.mtOId || '',
  mallId: route.query?.mallID,
  mtReturnOrderId: '',
  requestEndTime: '',
  requestStartTime: '',
  ynConsumReturn: '',
  mtDealGroupId: '',
  mcDealGroupId: '',
  dealGruopName: '',
  mobile: '',
  userId: '',
  couponStatus: '',
  productType: '',
  pageIndex: 1,
  pageSize: 10,
})

const refundStatusArr = ref([
  // { value: 0, label: '全部' },
  // { value: -1, label: '非退款订单' },
  // { value: 1, label: '退款中' },
  // { value: 2, label: '退款成功' },
  // { value: 3, label: '退款失败' },

  { value: 1, label: '未消费自动通过' },
  { value: 2, label: '已消费退款审核' },
  { value: 3, label: '已消费审核驳回' },
  { value: 4, label: '已消费退审核通过' }, //未消费退款
  { value: 5, label: '退款失败' }, //未消费退款
  { value: 6, label: '退款取消' }, //未消费退款
])
const couponStatusArr = ref([
  { value: 0, label: '全部' },
  { value: 1, label: '未使用' },
  { value: 2, label: '已使用' },
  { value: 3, label: '已过期' },
  { value: 4, label: '已退款' }, //未消费退款
  { value: 5, label: '退款中' },
  { value: 6, label: '已退款' }, //已消费退款
])

const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
//获取列表数据
const getList = async () => {
  const res: any = await mtOrderGetReturnOrderListPageAPI({ ...formHeaders.value })
  if (res?.bizCode === 1 && res?.data) {
    res.data?.data.forEach((item: any) => {
      let applyDesc = '/'
      if (item.applyRefundChannel === 1) {
        applyDesc = '用户申请退款'
      } else if (item.applyRefundChannel == 2) {
        applyDesc = '客服申请退款'
      }
      item.applyRefundChannelDesc = applyDesc
    })
    tableData.value = res.data
  }
}

onMounted(() => {
  // getMallList()
  getList()
})
const formBtnHanlder = async (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    formHeaders.value.requestEndTime = ''
    formHeaders.value.requestStartTime = ''
    dateRangeObj.value.refundDate = []
    if (!formHeadersRef.value) return
    formHeadersRef.value.resetFields()
    handleSearch()
  } else if (type === 'exoport') {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'success',
    })
      .then(() => {
        // 跳转到下载中心
        var url = `${config.local}/Export/ExportExcelList?mallID=${route.query.mallID}&groupID=6`
        window.open(url)
        console.log('跳转到下载中心')
      })
      .catch(() => {})
    const res: any = await mtOrderReturnOrderExportAPI({
      ...formHeaders.value,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize,
    })
  }
}
const dialogBtnHanderl = async () => {
  if (isNullOrEmpty(dialogObj.value.remark)) {
  }
}

const tableBtnsHandler = async (type: any, data: any) => {
  if (type === 'coupon') {
    //查看券生命周期
    const res: any = await mtOrderGetPopListByReturnOrderAPI({
      mallId: route.query.mallID,
      returnOrderId: data.id,
    })
    if (res?.bizCode === 1) {
      dialogObj.value.couponObj = {
        show: true,
        data: res.data,
      }
    }
  } else if (type === 'verify') {
  } else if (type === 'detail') {
    router.push({
      name: 'meituan-couponDetailList',
      query: { code: data.code, mallID: route.query.mallID },
    })
  }
}
const handleSearch = () => {
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
watch(dateRangeObj.value, (newValue) => {
  if (newValue.refundDate.length > 0) {
    formHeaders.value.requestStartTime = dayjs(newValue.refundDate[0]).format('YYYY-MM-DD 00:00:00')
    formHeaders.value.requestEndTime = dayjs(newValue.refundDate[1]).format('YYYY-MM-DD 23:59:59')
  }
})
</script>
<style lang="scss"></style>
