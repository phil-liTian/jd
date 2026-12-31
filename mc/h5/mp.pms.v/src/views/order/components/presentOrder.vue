<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="主订单编号">
                <el-input v-model="searchData.orderNo" style="width: 80%" placeholder="请输入主订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="签约方式">
                <el-select v-model="searchData.signType" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="双签"></el-option>
                  <el-option :value="2" label="无合同"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单审核状态">
                <el-select v-model="searchData.orderApStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option value="0" label="待提交"></el-option>
                  <el-option value="1" label="销管审核"></el-option>
                  <el-option value="3" label="审批驳回"></el-option>
                  <el-option value="2" label="审批通过"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="赠送原因">
                <el-select v-model="searchData.otherReasonId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in sendReaList" :key="item.SendReaID" :value="item.SendReaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="运营区域">
                <el-select v-model="searchData.optAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="下单时间" class="timepicker">
                <el-date-picker
                  v-model="applyTime"
                  @change="onDatePick"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="关联项目">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联集团">
                <el-select-v2 v-model="searchData.groupId" :options="dataList.groupList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联BI项目组">
                <el-select-v2 v-model="searchData.projectId" :options="dataList.projectList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="下单人账号">
                <el-input v-model="searchData.applyName" style="width: 80%" placeholder="请输入下单人账号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单状态">
                <el-select v-model="searchData.isEnable" style="width: 80%" clearable placeholder="请选择">
                  <el-option value="1" label="正常"></el-option>
                  <el-option value="0" label="已作废"></el-option>
                </el-select>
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
        <el-button plain size="small" type="primary" @click="apply" v-if="checkPermission('AddGiveOrderManage')">申请开通</el-button>
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('ExportPmsOrder')" type="primary" @click="listExport">导出订单</el-button>
        <el-button plain size="small" @click="waitApClick" v-if="table.extensions.waitApCount > 0" type="primary"
          >待销管审批订单数<span class="box-number">({{ table.extensions.waitApCount }})</span></el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="orderNo" width="200" label="主订单编号" />
          <el-table-column width="120" label="订单审批状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.orderApStatus == 0" type="warning">待提交</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 1" type="warning">销管审批</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 2" type="success">审批通过</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 3" type="danger">审批驳回</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="giveStart" width="160" label="申请赠送开始时间" />
          <el-table-column prop="giveEnd" width="160" label="申请赠送结束时间" />
          <el-table-column prop="otherReason" width="120" label="赠送原因" />
          <el-table-column prop="remark" width="160" label="备注" />
          <el-table-column width="160" label="关联项目ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.malls }}</template>
                <span class="table-colum-longtxt">{{ scope.row.malls }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="关联集团ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.groups }}</template>
                <span class="table-colum-longtxt">{{ scope.row.groups }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="关联BI组项目组ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.projects }}</template>
                <span class="table-colum-longtxt">{{ scope.row.projects }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="运营区域">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.optAreas }}</template>
                <span class="table-colum-longtxt">{{ scope.row.optAreas }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="订单状态">
            <template v-slot="scope">
              <span v-if="scope.row.isEnable == 0">已作废</span>
              <span v-else-if="scope.row.isEnable == 1">正常</span>
            </template>
          </el-table-column>
          <el-table-column prop="applyName" width="160" label="下单人" />
          <el-table-column prop="applyTime" width="160" label="下单时间" />
          <el-table-column label="操作" width="150" fixed="right">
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
    <el-dialog title="操作记录" v-model="dialogHistoryVisible" width="45%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column prop="opTime" label="操作时间" width="200" />
        <el-table-column prop="opName" label="操作人" width="200" />
        <el-table-column prop="opTypeName" label="操作类型" width="180" />
        <el-table-column prop="opRemark" label="操作内容" width="250" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogHistoryVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogHistoryVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getPagerList, getHistoryList, orderMainDisable } from '@/api/order/index'
import { getBasicData } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'

const use_Router = useRouter()
const router = useRoute()
defineProps(['dataList'])

let applyTime = ref('')
let sendReaList: any = ref([])
let dialogHistoryVisible = ref(false)

const searchData = reactive({
  orderNo: '',
  signType: '',
  orderApStatus: '',
  otherReasonId: '',
  optAreaId: '',
  applyTime1: '',
  applyTime2: '',
  mallId: '',
  groupId: '',
  projectId: '',
  applyName: '',
  isEnable: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  extensions: {
    waitApCount: 0,
  },
  listLoading: false,
  emptyShow: false,
})

let historyTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
})

const paginationFuncOrder = (e: any) => {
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
    orderNo: '',
    signType: '',
    orderApStatus: '',
    otherReasonId: '',
    optAreaId: '',
    applyTime1: '',
    applyTime2: '',
    mallId: '',
    groupId: '',
    projectId: '',
    applyName: '',
    isEnable: '',
  })
  applyTime.value = ''
  searchFuc()
}

const waitApClick = () => {
  Object.assign(searchData, {
    orderNo: '',
    signType: '',
    orderApStatus: '1',
    otherReasonId: '',
    optAreaId: '',
    applyTime1: '',
    applyTime2: '',
    mallId: '',
    groupId: '',
    projectId: '',
    applyName: '',
    isEnable: '',
  })
  applyTime.value = ''
  searchFuc()
}

// 获取赠送原因数据
const getSendData = async () => {
  const res: any = await getBasicData({ code: '31' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    sendReaList.value = result.map((item: any) => {
      return {
        SendReaID: item.code,
        Name: item.name,
      }
    })
  }
}

//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await getHistoryList({
    refId: id,
    refType: 1,
  })
  if (res.d.bizCode === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d.data
  }
}

const onDatePick = (data: string[]) => {
  searchData.applyTime1 = data ? data[0] + ' 00:00:00' : ''
  searchData.applyTime2 = data ? data[1] + ' 23:59:59' : ''
}

// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 5 },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/order/export${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 5 },
  }
  var res: any = await getPagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = initOperate(5, res.d.data.data)
    table.total = res.d.data.totalCount
    table.extensions = res.d.data.extensions
  }
  table.emptyShow = !table.pageData.length
}
const apply = () => {
  use_Router.push({
    path: '/a/pms2/applys/order',
    query: {
      d: 'given',
    },
  })
}

const operate = (name: string, scope: { row: { id: number; orderNo: any; orderType: any } }) => {
  switch (name) {
    case '编辑':
      use_Router.push({
        path: '/a/pms2/applys/order',
        query: {
          id: scope.row.id,
          d: 'given',
        },
      })
      break
    case '查看子订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/product/manage?orderNo=${scope.row.orderNo}&orderType=${scope.row.orderType}`)
      break
    case '销管审批':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/applys/approve?id=${scope.row.id}&d=given&orderType=5`)
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '订单作废':
      ElMessageBox.confirm('主订单作废后，若该主订单下存在已生效子订单将同步作废', '订单作废', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        center: true,
      })
        .then(() => {
          ordeDisable(scope.row.id)
        })
        .catch(() => {})
      break
  }
}
//订单作废
const ordeDisable = async (id: number) => {
  const res: any = await orderMainDisable({
    id,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('提交成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}
onMounted(() => {
  // 初始进入后加载数据
  getSendData()
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.orderNo = router.query.orderNo && router.query.orderType === '5' ? router.query.orderNo : searchData.orderNo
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
.box-number {
  color: #f56c6c;
  margin-left: 5px;
}
</style>
