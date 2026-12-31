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
              <el-form-item label="订单状态:" prop="orderStatus">
                <el-select v-model="formHeaders.orderStatus" placeholder="请选择">
                  <el-option v-for="(item, index) in statusArr" :value="item.value" :label="item.label"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="平台:" prop="channel">
                <el-select v-model="formHeaders.channel" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="美团" :value="1"></el-option>
                  <el-option label="点评" :value="2"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="是否有退款:" prop="hasReturn">
                <el-select v-model="formHeaders.hasReturn" placeholder="请选择">
                  <el-option label="全部" :value="-1"></el-option>
                  <el-option label="是" :value="1"></el-option>
                  <el-option label="否" :value="0"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="退款状态:" prop="returnStatus">
                <el-select v-model="formHeaders.returnStatus" placeholder="请选择">
                  <el-option v-for="(item, index) in returnStatusArr" :value="item.value" :label="item.label"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="美团点评ID:" prop="mtDealGroupId">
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
              <el-form-item label="UID:" prop="userID">
                <el-input v-model="formHeaders.userID" placeholder="请输入"></el-input>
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
              <el-form-item label="购买成功时间:">
                <el-date-picker v-model="dateRangeObj.buyDate" type="daterange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间"></el-date-picker>
              </el-form-item>
            </el-col>
            <!-- <el-col :span="6">
              <el-form-item label="订单过期时间:">
                <el-date-picker v-model="dateRangeObj.orderExpireDate" type="daterange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间"></el-date-picker>
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button plain round @click="formBtnHanlder('search')" :icon="Search" type="primary">搜索</el-button>
              <el-button plain round @click="formBtnHanlder('reset')" :icon="RefreshLeft">重置</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <h1 style="margin-right: 12px">发券订单列表</h1>
            <el-button v-if="checkPermission('mtshop_order_export')" @click="formBtnHanlder('exoport')" type="primary">导出</el-button>
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column width="180" label="用户订单ID" property="mtOrderId" />
              <el-table-column label="订单状态" property="status">
                <template v-slot="scope">
                  {{ statusArr[scope.row.status].label }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="是否有退款" property="hasRefund">
                <template v-slot="scope">
                  <el-button link @click="tableBtnHanlder('refund', scope.row)" :type="scope.row.hasRefund ? 'primary' : 'info'">{{ scope.row.hasRefund ? '是' : '否' }}</el-button>
                </template>
              </el-table-column>
              <el-table-column width="130" label="退款状态" property="refundStatus">
                <template v-slot="scope">
                  {{ returnStatusArr.find((item) => item.value == scope.row.refundStatus)?.label }}
                </template>
              </el-table-column>
              <el-table-column label="发券数目" property="couponCount">
                <template v-slot="scope">
                  <el-button @click="tableBtnHanlder('opencount', scope.row)" type="primary" link>{{ scope.row.couponCount }}</el-button>
                </template>
              </el-table-column>
              <el-table-column label="订单金额" property="totalAmount" />
              <el-table-column width="130" label="用户实付金额" property="userPaidAmount" />
              <el-table-column width="130" label="商家优惠金额" property="shopAmount" />
              <el-table-column width="130" label="平台优惠金额" property="platformDiscountAmount" />
              <el-table-column label="平台" property="channel">
                <template v-slot="scope">
                  {{ scope.row.channel === 1 ? '美团' : '点评' }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="美团点评团单ID" property="mtdgId" />
              <el-table-column width="130" label="MP三方团单ID" property="mcdgId" />
              <el-table-column width="180" label="团单名称" property="productName" />
              <el-table-column label="团单类型" property="productType">
                <template v-slot="scope">
                  {{ scope.row.productType === 2 ? '代金券' : '团购' }}
                </template>
              </el-table-column>
              <el-table-column width="180" label="购买成功时间" property="buySuccessTime" />
              <!-- <el-table-column width="180" label="订单过期时间" property="expireTime" /> -->
              <el-table-column label="用户ID" property="userId">
                <template v-slot="scope">
                  {{ scope.row.userId > 0 ? scope.row.userId : '/' }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="手机号" property="mobile" />
              <el-table-column width="130" label="用户昵称" property="nickName" />
              <el-table-column width="180" label="美团点评OpenUserId" property="mtOpenUserId" />
              <el-table-column show-overflow-tooltip width="200" label="备注" property="desc" />
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
  </div>
  <el-dialog center title="发券信息" v-model="dialogObj.show">
    <el-form>
      <el-form-item label="数目：">{{ dialogObj.data?.length }} </el-form-item>
      <el-form-item>
        <el-table center :data="dialogObj.data" stripe highlight-current-row>
          <el-table-column label="券码" property="code">
            <template v-slot="scope">
              <el-button v-if="checkPermission('mtshop_coupon_view_code')" link @click="tableBtnHanlder('detail', scope.row)" type="primary">查看</el-button>
              <el-button v-else>/</el-button>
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
      <el-button type="primary" @click="dialogObj.show = false">关闭</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import checkPermission from '@/utils/permission'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import { dayjs } from 'element-plus'
const route = useRoute()
const router = useRouter()
const formHeadersRef = ref<FormInstance>()
const dateRangeObj = ref({
  buyDate: [],
  orderExpireDate: [],
})
const dialogObj = ref<any>({
  show: false,
  data: [],
  count: 1,
})
const formHeaders = ref({
  mallId: route.query.mallID,
  mtOrderId: '',
  orderStatus: '',
  channel: '',
  hasReturn: '',
  returnStatus: '',
  mcDealGroupId: '',
  mtDealGroupId: '',
  dealGruopName: '',
  buySuccessEndTime: '',
  buySuccessStartTime: '',
  expireEndTime: '',
  expireStartTime: '',
  mobile: '',
  userID: '',
  productType: '',
  pageIndex: 1,
  pageSize: 10,
})
const couponStatusArr = ref([
  { value: 0, label: '全部' },
  { value: 1, label: '未使用' },
  { value: 2, label: '已使用' },
  { value: 3, label: '已过期' },
  { value: 4, label: '已退款' }, //未消费退款
  { value: 5, label: '退款中' },
  { value: 6, label: '已退款' }, //已消费退款
])
const statusArr = ref([
  { value: 0, label: '全部' },
  { value: 1, label: '可使用' },
  { value: 2, label: '已完成' },
  { value: 3, label: '已经过期' },
])
const returnStatusArr = ref([
  { value: 0, label: '全部' },
  { value: -1, label: '非退款订单' },
  { value: 1, label: '退款中' },
  { value: 2, label: '退款成功' },
  { value: 3, label: '退款失败' },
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
  const res: any = await mtOrderGetOrderListPageAPI({ ...formHeaders.value })
  if (res?.bizCode === 1 && res?.data) {
    tableData.value = res.data
  }
}

onMounted(() => {
  getList()
})
const formBtnHanlder = async (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    formHeaders.value.buySuccessStartTime = ''
    formHeaders.value.buySuccessEndTime = ''
    formHeaders.value.expireStartTime = ''
    formHeaders.value.expireEndTime = ''
    dateRangeObj.value.buyDate = []
    dateRangeObj.value.orderExpireDate = []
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
    const res: any = await mtOrderOrderExportAPI({
      ...formHeaders.value,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize,
    })
  }
}
const tableBtnHanlder = async (type: string, data: any) => {
  if (type === 'opencount') {
    const res: any = await mtOrderGetBaseListByOrderAPI({
      orderId: data.id,
      mallId: route.query.mallID,
    })
    if (res?.bizCode === 1) {
      dialogObj.value = {
        show: true,
        data: res.data,
      }
    }
  } else if (type === 'detail') {
    //跳转到券吗明细
    router.push({
      name: 'meituan-couponDetailList',
      query: { code: data.code, mallID: route.query.mallID },
    })
  } else if (type === 'refund') {
    router.push({
      name: 'meituan-refundList',
      query: { mtOId: data.mtOrderId, mallID: route.query.mallID },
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
  formHeaders.value.pageIndex = 1
  getList()
}
watch(dateRangeObj.value, (newValue) => {
  if (newValue.buyDate.length > 0) {
    formHeaders.value.buySuccessStartTime = dayjs(newValue.buyDate[0]).format('YYYY-MM-DD 00:00:00')
    formHeaders.value.buySuccessEndTime = dayjs(newValue.buyDate[1]).format('YYYY-MM-DD 23:59:59')
  } else if (newValue.orderExpireDate.length > 0) {
    formHeaders.value.expireStartTime = dayjs(newValue.orderExpireDate[0]).format('YYYY-MM-DD 00:00:00')
    formHeaders.value.expireEndTime = dayjs(newValue.orderExpireDate[1]).format('YYYY-MM-DD 23:59:59')
  }
})
</script>
<style lang="scss"></style>
