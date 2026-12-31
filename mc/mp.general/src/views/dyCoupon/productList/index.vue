<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="activeFormRef" :model="activeForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="所属项目" prop="mallId">
                <el-select filterable v-model="activeForm.mallId" class="wd-320" style="max-width: 100%" clearable
                  placeholder="请选择">
                  <el-option v-for="item in mallIDList" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音SKU ID" prop="dySkuId">
                <el-input class="wd-320" v-model="activeForm.dySkuId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商品 ID" prop="productId">
                <el-input class="wd-320" v-model="activeForm.productId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音SKU状态" prop="dyOnlineStatus">
                <el-select v-model="activeForm.dyOnlineStatus" class="wd-320" style="max-width: 100%" clearable
                  placeholder="请选择">
                  <el-option v-for="item in activeStatus" :key="item.id" :value="item.id"
                    :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音门店ID" prop="dyMdId">
                <el-input class="wd-320" v-model="activeForm.dyMdId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音商家ID" prop="dyAccountId">
                <el-input class="wd-320" v-model="activeForm.dyAccountId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" style="margin-right: 15px" @click="submitForm"
              :icon="Search">查询</el-button>
            <el-button size="default" plain type="primary" style="margin-right: 15px"
              @click="resetForm(activeFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box" v-if="checkPermission('dyshop_product_edit')">
        <el-button plain type="primary" @click="addActive">新增</el-button>
        <el-button plain type="primary" @click="handleShowUpdate">更新抖音侧商品信息</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="max-width: 100%">
          <el-table-column label="所属项目" width="180" prop="mallName"> </el-table-column>
          <el-table-column label="项目ID" width="100" prop="mallId"></el-table-column>
          <el-table-column label="抖音SKUID" width="180" prop="dySkuId"></el-table-column>
          <el-table-column label="抖音SKU名称" width="180" prop="dySkuName"></el-table-column>
          <el-table-column label="商品ID" width="180" prop="id"> </el-table-column>
          <el-table-column label="商品名称" width="180" prop="name"> </el-table-column>
          <el-table-column label="抖音原价" width="100" prop="dyOriginAmount"> </el-table-column>
          <el-table-column label="库存总数" width="100" prop="dyStockQty"> </el-table-column>
          <el-table-column label="抖音SKU状态" width="180">
            <template v-slot="scope">{{ activeStatus.find((item: any) => item.id === scope.row.dyOnlineStatus)?.name
              }}</template>
          </el-table-column>
          <el-table-column label="抖音商家ID" width="180" prop="dyAccountId"></el-table-column>
          <el-table-column label="抖音门店ID" width="180" prop="dyMdId"></el-table-column>
          <el-table-column label="可核销方" width="180" prop="verificationDesc"> </el-table-column>
          <el-table-column label="结算价" width="180" prop="settlePrice"> </el-table-column>
          <el-table-column label="备注" width="180">
            <template v-slot="scope">
              <el-tooltip :content="scope.row.desc" placement="bottom" effect="light"
                :disabled="scope.row.desc?.length < 10">
                <el-link type="primary" :underline="false">{{ scope.row.desc?.length > 10 ? scope.row.desc?.substring(0,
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
    <el-dialog title="更新抖音侧商品信息" v-model="showdyShopDialog" width="800px" center>
      <el-form>
        <el-form-item label="抖音商家：" prop="name">
          <el-select v-model="choosedyshop" style="width: 100%" clearable filterable :reserve-keyword="false"
            placeholder="请选择抖音商家" @change="handleMallSelect">
            <el-option v-for="(item, index) in dyshops" :key="index"
              :label="`${item.dyAccountName}[${item.dyAccountId}]`" :value="item.dyAccountId" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="default" @click="showdyShopDialog = false">取消</el-button>
          <el-button type="primary" @click="handleUpdateDyshops">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
import { ElMessage, FormInstance } from 'element-plus'
const activeFormRef = ref<FormInstance>()
const showdyShopDialog = ref(false)
const dyshops = ref<any>([])
const choosedyshop = ref('')
const use_Router = useRouter()
const activeStatus = ref<any>([
  { name: '全部', id: '' },
  { name: '下线', id: 2 },
  { name: '在线', id: 1 },
  { name: '封禁', id: 3 },
  { name: '待同步', id: 99 },
])
const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
function handleShowUpdate() {
  choosedyshop.value = ''
  showdyShopDialog.value = true
}
function handleMallSelect(e: any) {
  choosedyshop.value = e
}
//重置
async function resetForm(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
}
function submitForm() {
  getList()
}
const activeForm = ref({
  mallId: '',
  dyMdId: '',
  dyOnlineStatus: '',
  dySkuId: '',
  productId: '',
  dyAccountId: '',
})
const mallIDList: any = ref([])
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallIDList.value = res.data
  }
}

async function getList() {
  const res: any = await getdyProductListAPI({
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

async function getdyShops() {
  const res: any = await getdyShopListAPI({})
  if (res.bizCode === 1 && res?.data) {
    dyshops.value = res.data
  }
}
//
async function handleUpdateDyshops() {
  const res: any = await updatedyShopListAPI({ dyAccountId: choosedyshop.value })
  if (res.bizCode === 1) {
    ElMessage.success('更新成功！')
  } else {
    ElMessage.error(res?.msg || '更新失败，请重试')
  }
  showdyShopDialog.value = false
}
//新增任务
function addActive() {
  use_Router.push({
    name: 'dyCoupon-productEditor',
    query: {
      mallID: '',
    },
  })
}

//处理操作按钮
function handleActive(id: string, fixtype: String) {
  use_Router.push({
    name: 'dyCoupon-productEditor',
    query: {
      id: id,
    },
  })
}
//翻页
const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getList()
}
onMounted(() => {
  getList()
  getdyShops()
  getMallList()
})
</script>
<style lang="scss"></style>
