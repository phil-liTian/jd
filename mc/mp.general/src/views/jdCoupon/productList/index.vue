<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="activeFormRef" :model="activeForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="所属商场" prop="mallId">
                <el-select filterable v-model="activeForm.mallId" class="wd-320" style="max-width: 100%"
                  placeholder="请选择">
                  <el-option v-for="(item, index) in mallIDList" :key="item.id" :value="item.id"
                    :label="item.nameN"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="SKU ID" prop="jdSkuId">
                <el-input class="wd-320" v-model="activeForm.jdSkuId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商品 ID" prop="jdWareId">
                <el-input class="wd-320" v-model="activeForm.jdWareId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态" prop="jdStatus">
                <el-select v-model="activeForm.jdStatus" class="wd-320" style="max-width: 100%" clearable
                  placeholder="请选择">
                  <el-option v-for="(item, index) in activeStatus" :key="item.id" :value="item.id"
                    :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item lable="">
            <el-button size="default" round @click="submitForm" :icon="Search">查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button type="primary" v-if="checkPermission('jdshop_sku_update')" @click="addActive">新增</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="max-width: 100%">
          <el-table-column label="所属商场" width="200">
            <template v-slot="scope">{{ `[${scope.row.mallId}]${scope.row.mallName}` }}</template>
          </el-table-column>
          <el-table-column label="SKUID" width="180" prop="jdSkuId"></el-table-column>
          <el-table-column label="SKU名称" width="180" prop="jdSkuName"></el-table-column>
          <el-table-column label="商品ID" width="180" prop="jdWareId"> </el-table-column>
          <el-table-column label="商品名称" width="300" prop="jdWareTitle"> </el-table-column>
          <el-table-column label="库存总数" width="180" prop="jdStockNum"> </el-table-column>
          <el-table-column label="京东状态" width="180">
            <template v-slot="scope">{{ activeStatus.find((item: any) => item.id === scope.row.jdStatus)?.name
              }}</template>
          </el-table-column>
          <el-table-column label="京东门ID" width="180" prop="jdShopId"></el-table-column>
          <el-table-column label="可核销方" width="180">
            <template v-slot="scope">{{ verificationData.find((item: any) => item.id === scope.row.verification)?.name
              }}</template>
          </el-table-column>
          <el-table-column label="结算价" width="180" prop="settlePrice"> </el-table-column>
          <el-table-column label="备注" width="180">
            <template v-slot="scope">
              <el-tooltip :content="scope.row.desc" placement="bottom" effect="light"
                :disabled="scope.row.desc.length < 10">
                <el-link type="primary" :underline="false">{{ scope.row.desc.length > 10 ? scope.row.desc.substring(0,
        10) : scope.row.desc }}</el-link></el-tooltip>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="100">
            <template v-slot="scope">
              <el-button link type="primary" v-if="checkPermission('jdshop_sku_update')" size="small"
                @click="handleActive(scope.row.id, 'editor')">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
          @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
const use_Router = useRouter()
const activeStatus = ref<any>([
  { name: '下架', id: 2 },
  { name: '上架', id: 1 },
  { name: '删除', id: 4 },
  { name: '全部', id: 0 },
])
const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
function submitForm() {
  getData()
}
const activeForm = ref<any>({
  mallId: '',
  jdSkuId: '',
  jdStatus: '',
  jdWareId: '',
})
const mallIDList: any = ref([])
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallIDList.value = res.data.map((item: any) => ({
      nameN: `[${item.id}]${item.name}`,
      ...item,
    }))
  }
}
const verificationData: any = ref([
  {
    id: 2,
    name: '商场',
  },
  {
    id: 3,
    name: '商家',
  },
])
async function getData() {
  const res: any = await getProductListAPI({
    pageIndex: tableData.value.pageIndex,
    pageSize: tableData.value.pageSize,
    ...activeForm.value,
  })
  if (res.bizCode === 1) {
    let result = res.data
    tableData.value.data = result?.data || []
    tableData.value.totalCount = result?.totalCount || 0
  }
}
//新增任务
function addActive() {
  use_Router.push({
    name: 'jdCoupon-productEditor',
    query: {
      mallID: '',
    },
  })
}

//处理操作按钮
function handleActive(id: string, fixtype: String) {
  use_Router.push({
    name: 'jdCoupon-productEditor',
    query: {
      id: id,
    },
  })
}
//翻页
const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getData()
}
onMounted(() => {
  getData()
  getMallList()
})
</script>
<style lang="scss"></style>
