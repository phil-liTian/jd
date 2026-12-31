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
              <el-form-item label="券码:" prop="code">
                <el-input v-model="formHeaders.code" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="历史券码:" prop="historyCode">
                <el-input v-model="formHeaders.historyCode" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="核销方:" prop="verification">
                <el-select v-model="formHeaders.verification" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="项目" :value="2"></el-option>
                  <el-option label="商家" :value="3"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="核销商户:" prop="useShopId">
                <el-select filterable v-model="formHeaders.useShopId" placeholder="请选择">
                  <el-option  v-for="(item, index) in shopList" :key="index" :value="item.value" :label="item.label"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="券使用状态:" prop="couponStatus">
                <el-select v-model="formHeaders.couponStatus" placeholder="请选择">
                  <el-option v-for="(item, index) in couponStatusArr" :value="item.value" :label="item.label"></el-option>
                </el-select>
              </el-form-item>
            </el-col>

            <el-col :span="6">
              <el-form-item label="UID:" prop="userId">
                <el-input v-model="formHeaders.userId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户手机号:" prop="mobile">
                <el-input v-model="formHeaders.mobile" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="团单名称:" prop="dealGruopName">
                <el-input v-model="formHeaders.dealGruopName" placeholder="请输入"></el-input>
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
              <el-form-item label="发券时间:" prop="name">
                <el-date-picker v-model="dateRangeObj.sendDate" type="daterange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间"></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="核销时间:" prop="name">
                <el-date-picker v-model="dateRangeObj.verifyDate" type="daterange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间"></el-date-picker>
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
            <h1 style="margin-right: 12px">券明细列表</h1>
            <el-button v-if="checkPermission('mtshop_coupon_export')" @click="formBtnHanlder('exoport')" type="primary">导出</el-button>
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column label="券码" width="200" property="code" />
              <el-table-column label="历史券码" property="productType">
                <template v-slot="scope">
                  <el-button link type="primary" @click="tableBtnsHandler('history', scope.row)">{{scope.row.oldCodeList?.length?'查看':'--'}}</el-button>
                </template>
              </el-table-column>
              <el-table-column width="180" label="用户订单ID" property="mtOrderId" />
              <el-table-column width="130" label="美团点评团单ID" property="mtdgId" />
              <el-table-column width="130" label="MP三方团单ID" property="mcdgId" />
              <el-table-column width="180" label="团单名称" property="productName" />
              <el-table-column label="团单类型" property="productType">
                <template v-slot="scope">
                  {{ scope.row.productType === 2 ? '代金券' : '团购' }}
                </template>
              </el-table-column>
              <el-table-column width="130" label="券使用状态" property="couponStatus">
                <template v-slot="scope">
                  {{ couponStatusArr[scope.row.couponStatus].label }}
                </template>
              </el-table-column>
              <el-table-column width="180" label="发券时间" property="sendTime" />
              <el-table-column width="180" label="券有效期" property="validityDesc" />
              <el-table-column width="130" label="用户手机号" property="mobile" />
              <el-table-column label="UID" property="userId">
                <template v-slot="scope">
                  {{ scope.row.userId > 0 ? scope.row.userId : '/' }}
                </template>
              </el-table-column>
              <el-table-column width="180" label="美团点评OpenUserId" property="mtOpenUserId" />
              <el-table-column label="可核销方" property="verificationDesc">
                <template v-slot="scope">
                  <el-button link @click="tableBtnsHandler('shop', scope.row)" :type="scope.row.verification == 3 ? 'primary' : 'info'">{{ scope.row.verification == 2 ? '项目' : `${scope.row.joinShops?.length}个商户` }}</el-button>
                </template>
              </el-table-column>
              <el-table-column width="170" label="核销时间" property="useTime" />
              <el-table-column width="180" label="核销方" property="verification">
                <template v-slot="scope">
                  <el-text :type="scope.row.verification == 3 ? 'primary' : 'info'">{{ scope.row.verification == 2 ? '项目' : `商户` }}</el-text>
                </template>
              </el-table-column>
              <el-table-column width="180" label="核销商户" property="">
                <template v-slot="scope">
                  <el-text type="info">{{ scope.row.verification == 2 ? '/' : scope.row.useShopId > 0 ? `${scope.row.useShopName}[${scope.row.useShopId}]` : '/' }}</el-text>
                </template>
              </el-table-column>
              <el-table-column width="130" label="核销账号" property="operatorName" />
              <el-table-column width="130" label="券生命周期" property="">
                <template v-slot="scope">
                  <el-button link type="primary" @click="tableBtnsHandler('coupon', scope.row)">查看</el-button>
                </template>
              </el-table-column>
              <el-table-column width="180" label="备注" property="desc">
                <template v-slot="scope">
                  <el-row v-for="(item, index) in scope.row.descArr" :key="index">{{ item }}</el-row>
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
  <el-dialog center title="券生命周期" v-model="dialogObj.show">
    <el-form>
      <el-form-item label="券码：">{{ dialogObj.data.code }} </el-form-item>
      <el-form-item label="用户订单ID：">{{ dialogObj.data.mtOrderId }} </el-form-item>
      <el-form-item label="美团点评团单ID:">{{ dialogObj.data.mtId }} </el-form-item>
      <el-form-item label="券码当前使用状态:">{{ dialogObj.data.couponStatusDesc }}</el-form-item>
      <el-form-item>
        <el-table center :data="dialogObj.data.couponLifeList" stripe highlight-current-row>
          <el-table-column label="节点" property="changeType">
            <template v-slot="scope">
              <el-text>{{ CouponChangeTypeObj[scope.row.changeType] || '/' }}</el-text>
            </template>
          </el-table-column>
          <el-table-column label="发生时间" property="createTime" />
          <el-table-column label="操作方" property="changeIdenType">
            <template v-slot="scope">
              <el-text>{{ CouponChangeIdenTypeObj[scope.row.changeIdenType] || '/' }}</el-text>
            </template>
          </el-table-column>
          <el-table-column label="操作方账号" property="creator">
            <template v-slot="scope">
              <el-text>{{ scope.row.creator }}</el-text>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="dialogObj.show = false">关闭</el-button>
    </template>
  </el-dialog>
  <el-dialog center title="可核销商户" v-model="dialogObj.shopObj.show">
    <el-space wrap>
      <el-button v-for="(item, index) in dialogObj.shopObj.data" :key="index" type="primary">{{ `${item.shopName}[${item.shopId}]` }}</el-button>
    </el-space>
    <template #footer>
      <el-button @click="dialogObj.shopObj.show = false">关闭</el-button>
    </template>
  </el-dialog>
  
  <el-dialog center title="历史券码" v-model="dialogObj.historyObj.show" width="800px">
    <el-table center :data="dialogObj.historyObj.data" stripe highlight-current-row>
      <el-table-column label="券码" property="code" min-width="180" />
      <el-table-column label="券码状态" property="status" min-width="120">
        <template v-slot="scope">
         已作废
        </template>
      </el-table-column>
      <el-table-column label="作废时间" property="abandonTime" min-width="180" />
    </el-table>
    <template #footer>
      <div style="text-align: center">
        <el-button type="primary" @click="dialogObj.historyObj.show = false">关闭</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { dayjs } from 'element-plus'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import checkPermission from '@/utils/permission'
const route = useRoute()
const router = useRouter()
const formHeadersRef = ref<FormInstance>()
const formHeaders = ref<any>({
  mtOrderId: '',
  mallId: route.query?.mallID,
  mtDealGroupId: '',
  mcDealGroupId: '',
  code: route.query.code || '',
  historyCode:'',
  verification: '',
  useShopId: '',
  couponStatus: '',
  sendEndtTime: '',
  sendStartTime: '',
  useStartTime: '',
  useEndTime: '',
  userId: '',
  mobile: '',
  dealGruopName: '',
  productType: '',
  pageIndex: 1,
  pageSize: 10,
})
const CouponChangeIdenTypeObj = ref<any>({
  0: '',
  1: '美团点评',
  2: '项目/商户',
  3: '团单规则',
  4: '项目审核',
})
const CouponChangeTypeObj = ref<any>({
  0: '',
  1: '用户购买',
  2: '核销',
  3: '撤销核销',
  4: '过期',
  5: '退款中',
  6: '退款 （已消费退）',
  7: '状态变更',
})
const couponStatusArr = ref([
  { value: 0, label: '全部' },
  { value: 1, label: '未使用' },
  { value: 2, label: '已使用' },
  { value: 3, label: '已过期' },
  { value: 4, label: '未消费退款' }, //未消费退款
  { value: 5, label: '退款中' },
  { value: 6, label: '已消费退款' }, //已消费退款
])
const dateRangeObj = ref({
  sendDate: [],
  verifyDate: [],
})
const dialogObj = ref<any>({
  show: false,
  data: [],
  shopObj: {
    show: false,
    data: [],
  },
  historyObj: {
    show: false,
    data: []
  }
})
const shopList = ref<any>([])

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
  const res: any = await mtOrderGetCouponListPageAPI({ ...formHeaders.value })
  if (res?.bizCode === 1 && res?.data) {
    res.data.data.forEach((item: any) => {
      item.descArr = item.desc?.split('/n')
    })
    tableData.value = res.data
  }
}

onMounted(() => {
  getShopList()
  getList()
})
//获取当前项目下的所有商户
const getShopList = async () => {
  const res: any = await getShopListByMallId({
    mallId: route.query?.mallID,
    status: 1,
  })
  if (res.bizCode === 1 && res?.data) {
    const result = res.data.map((item: any) => {
      return { value: item.id, label: `${item.name}[${item.id}]` }
    })
    shopList.value = result
  }
}
const formBtnHanlder = async (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    formHeaders.value.sendEndtTime = ''
    formHeaders.value.sendStartTime = ''
    formHeaders.value.useEndTime = ''
    formHeaders.value.useStartTime = ''
    dateRangeObj.value.sendDate = []
    dateRangeObj.value.verifyDate = []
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
    const res: any = await mtOrderCouponExportAPI({
      ...formHeaders.value,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize,
    })
    if (res?.bizCode == 1) {
    }
  }
}
const tableBtnsHandler = async (type: any, data: any) => {
  if (type === 'coupon') {
    //查看券生命周期
    const res: any = await mtgetLifeListByCouponAPI({
      couponId: data.id,
      mallId: route.query.mallID,
    })
    if (res.bizCode === 1) {
      res.data.couponStatusDesc = couponStatusArr.value.find((item: any) => item.value === res.data.couponStatus)?.label
      dialogObj.value = {
        show: true,
        data: res.data,
        shopObj: {
          show: false,
          data: [],
        },
        historyObj:{
          show:false,
          data:[]
        }
      }
    }
  } else if (type === 'shop') {
    dialogObj.value.shopObj = {
      show: true,
      data: data.joinShops,
    }
  } else if (type === 'history') {
    // 这里需要调用获取历史券码的接口
    // 模拟数据
    if(data.oldCodeList?.length === 0){
      return
    }
    dialogObj.value.historyObj = {
      show: true,
      data: data.oldCodeList
    }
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
  if (newValue.sendDate.length > 0) {
    formHeaders.value.sendStartTime = dayjs(newValue.sendDate[0]).format('YYYY-MM-DD 00:00:00')
    formHeaders.value.sendEndtTime = dayjs(newValue.sendDate[1]).format('YYYY-MM-DD 23:59:59')
  } else if (newValue.verifyDate.length > 0) {
    formHeaders.value.useStartTime = dayjs(newValue.verifyDate[0]).format('YYYY-MM-DD 00:00:00')
    formHeaders.value.useEndTime = dayjs(newValue.verifyDate[1]).format('YYYY-MM-DD 23:59:59')
  }
})
</script>
<style lang="scss"></style>
