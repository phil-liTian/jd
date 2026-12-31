<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form>
            <el-form-item label="客户名称：" label-width="220px" v-if="!isCustomer">
              <el-text>{{ relationForm.customerName }}</el-text>
            </el-form-item>
            <el-form-item label="客户产品资金剩余：" label-width="220px" v-if="!isCustomer">
              <el-text>{{ relationForm.totalEffectAmount }}元</el-text>
            </el-form-item>
            <el-form-item label="客户产品信用欠费：" label-width="220px" v-if="!isCustomer">
              <el-text>{{ relationForm.creditAmount }}元</el-text>
            </el-form-item>
            <el-form-item label="客户产品剩余免费抵扣量：" label-width="220px">
              <el-text>{{ relationForm.totalEffectFree }}单</el-text>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            v-if="
              (checkPermission('CustomerProductRelationChangeStatus') && !isCustomer) || (checkPermission('Customer_ProductRelationChangeStatus') && isCustomer)
            "
            @click="changeStatusMulti(1)"
            >启用</el-button
          >
          <el-button
            plain
            size="small"
            type="primary"
            v-if="
              (checkPermission('CustomerProductRelationChangeStatus') && !isCustomer) || (checkPermission('Customer_ProductRelationChangeStatus') && isCustomer)
            "
            @click="changeStatusMulti(2)"
            >禁用</el-button
          >
          <el-button
            plain
            size="small"
            type="primary"
            v-if="
              table.pageData.length &&
              ((checkPermission('GetCustomerProductUseListRelationExport') && !isCustomer) ||
                (checkPermission('GetCustomer_ProductUseListRelationExport') && isCustomer))
            "
            @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="55"> </el-table-column>
            <el-table-column prop="prodId" width="100" label="产品ID" />
            <el-table-column prop="prodName" width="240" label="产品名称" />
            <el-table-column min-width="200" label="产品抵扣关联状态">
              <template v-slot="scope">
                <span v-if="scope.row.deductionStatus == 1">启用</span>
                <span v-else-if="scope.row.deductionStatus == 2">禁用</span>
              </template>
            </el-table-column>
            <el-table-column prop="mallId" min-width="180" label="项目ID" />
            <el-table-column prop="mallName" min-width="250" label="项目名称" />
            <el-table-column min-width="200" label="项目使用环境">
              <template v-slot="scope">
                <span v-if="scope.row.mallEntType == 1">正式</span>
                <span v-else-if="scope.row.mallEntType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column prop="firstUseTime" min-width="250" label="首次关联时间" />
            <el-table-column label="操作" width="140" fixed="right">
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
import { GetItemUsePageList, GetCustomerItemUsePageList, ChangeStatus, GetOpList } from '@/api/customer'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import checkPermission from '@/utils/permission'
const router = useRoute()
const isCustomer = router.query.isCustomer == 1

const multipleSelection = ref<{ id: number }[]>([])
const dialogHistoryVisible = ref(false)
const relationForm = reactive({
  creditAmount: '',
  customerId: '',
  customerName: '',
  totalCount: '',
  totalEffectAmount: '',
  totalEffectFree: '',
})
const searchData = reactive({
  customerId: '',
  itemId: '',
  prodId: '',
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

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}
const handleSelectionChange = (val: { id: number }[]) => {
  multipleSelection.value = val
}

const changeStatusMulti = (status: number) => {
  if (multipleSelection.value.length === 0) {
    ElMessage.error('请选择至少一个产品')
    return
  }
  const idList = multipleSelection.value.map(ele => ele.id)
  changeStatus(status, idList)
}

const changeStatus = async (status: number, idList: number[]) => {
  var req = {
    idList: idList,
    deductionStatus: status,
    customerId: searchData.customerId,
    prodId: searchData.prodId,
  }
  var res: any = await ChangeStatus(req)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(status === 1 ? '启用成功' : '禁用成功')
    getList()
    return
  }
  ElMessage.error(status === 1 ? '启用失败' : '禁用失败')
}
const getInfo = async () => {
  var res: any = await GetItemUsePageList(searchData)
  if (res.m === 1 && res.d.bizCode === 1) {
    relationForm.creditAmount = res.d.data.creditAmount
    relationForm.customerId = res.d.data.customerId
    relationForm.customerName = res.d.data.customerName
    relationForm.totalCount = res.d.data.totalCount
    relationForm.totalEffectAmount = res.d.data.totalEffectAmount
    relationForm.totalEffectFree = res.d.data.totalEffectFree
  }
}
// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customerChargeManage/getCustomerItemUsePageListExport${obj2Param(req)}`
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
    refType: 8,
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
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }

  var res: any = await GetCustomerItemUsePageList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {
      const element = orderList[index]
      element.operate = []

      if (
        ((checkPermission('CustomerProductRelationChangeStatus') && !isCustomer) || (checkPermission('Customer_ProductRelationChangeStatus') && isCustomer)) &&
        element.deductionStatus == 1
      ) {
        element.operate.push({
          name: '禁用关联',
        })
      }
      if (
        ((checkPermission('CustomerProductRelationChangeStatus') && !isCustomer) || (checkPermission('Customer_ProductRelationChangeStatus') && isCustomer)) &&
        element.deductionStatus == 2
      ) {
        element.operate.push({
          name: '启用关联',
        })
      }
      element.operate.push({
        name: '操作记录',
      })
    }
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: any }) => {
  switch (name) {
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '禁用关联':
      changeStatus(2, [scope.row.id])
      break
    case '启用关联':
      changeStatus(1, [scope.row.id])
      break
  }
}
onMounted(() => {
  // 初始进入后加载数据
  searchData.customerId = router.query.customerid ? router.query.customerid : searchData.customerId
  searchData.itemId = router.query.itemid ? router.query.itemid : searchData.itemId
  searchData.prodId = router.query.prodid ? router.query.prodid : searchData.prodId
  getList()
  getInfo()
})
onActivated(() => {
  // getList()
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
