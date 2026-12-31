<template>
  <el-dialog
    v-model="dialogVisible"
    title="选择商品"
    width="90%"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <!-- 搜索表单 -->
    <el-form :inline="true" :model="queryParams" class="search-form">
      <el-form-item label="商品编码">
        <el-input v-model="queryParams.productCode" placeholder="请输入商品编码" clearable />
      </el-form-item>
      <el-form-item label="商品名称">
        <el-input v-model="queryParams.productName" placeholder="请输入商品名称" clearable />
      </el-form-item>
      <el-form-item label="sku编码">
        <el-input v-model="queryParams.skuCode" placeholder="请输入sku编码" clearable />
      </el-form-item>
      <el-form-item label="商户">
        <el-select v-model="queryParams.merchantId" placeholder="请选择商户" clearable :filterable="true">
          <el-option label="全部" :value="0" />
          <el-option v-for="item in merchantOptions" :key="item.value" :label="item.text" :value="item.value" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <!-- 商品表格 -->
    <el-table
      ref="tableRef"
      v-loading="loading"
      :data="tableData"
      border
      stripe
      max-height="500"
      @selection-change="handleSelectionChange"
    >
      <el-table-column type="selection" width="55" align="center" />
      <el-table-column label="商品图片" width="100">
        <template #default="{ row }">
          <el-image :src="row.photo" fit="cover" style="width: 80px; height: 80px" />
        </template>
      </el-table-column>
      <el-table-column prop="productCode" label="商品编码" width="200" />
      <el-table-column prop="merchantName" label="商户名" width="150" />
      <el-table-column prop="productName" label="商品名称" min-width="200" />
      <el-table-column prop="skuName" label="规格名称" width="150" />
      <el-table-column prop="stock" label="库存" width="100" align="center">
        <template #default="{ row }">
          {{ row.stock || 0 }}
        </template>
      </el-table-column>
      <el-table-column prop="salePrice" label="销售价" width="120" align="right">
        <template #default="{ row }">
          ¥{{ (row.salePrice || 0).toFixed(2) }}
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <el-pagination
      v-model:current-page="queryParams.pageIndex"
      v-model:page-size="queryParams.pageSize"
      :total="total"
      :page-sizes="[10, 20, 50, 100]"
      layout="total, sizes, prev, pager, next"
      @size-change="loadList"
      @current-change="loadList"
    />

    <!-- 操作按钮 -->
    <template #footer>
      <el-button @click="handleClose">关闭</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import { ProductSelectSkuListAPI } from './api'
import { ElMessage } from 'element-plus'
import store from '@/store'

const dialogVisible = ref(false)
const loading = ref(false)
const tableData = ref([])
const selectedData = ref([])
const total = ref(0)
const tableRef = ref(null)
const merchantOptions = ref([])

const queryParams = reactive({
  shopId: store.getters.mallId,
  mallId: store.getters.mallId,
  groupId: store.getters.groupId,
  productCode: '',
  productName: '',
  skuCode: '',
  merchantId: 0,
  pageIndex: 1,
  pageSize: 10
})

const loadList = async () => {
  loading.value = true
  try {
    const res = await ProductSelectSkuListAPI(queryParams)
    if (res.Code === 1) {
      tableData.value = res.Data.list || []
      total.value = res.Data.total || 0
    } else {
      ElMessage.error(res.Message || '获取商品列表失败')
    }
  } catch (error) {
    ElMessage.error(error?.message || '获取商品列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  queryParams.pageIndex = 1
  loadList()
}

const handleReset = () => {
  queryParams.productCode = ''
  queryParams.productName = ''
  queryParams.skuCode = ''
  queryParams.merchantId = 0
  queryParams.pageIndex = 1
  loadList()
}

const handleSelectionChange = (selection) => {
  selectedData.value = selection
}

const handleConfirm = () => {
  if (selectedData.value.length === 0) {
    ElMessage.warning('请至少选择一个商品')
    return
  }
  emit('confirm', selectedData.value)
  dialogVisible.value = false
}

const handleClose = () => {
  dialogVisible.value = false
  selectedData.value = []
  tableRef.value?.clearSelection()
}

const open = () => {
  dialogVisible.value = true
  queryParams.pageIndex = 1
  loadList()
}

const emit = defineEmits(['confirm'])

defineExpose({
  open
})
</script>

<style scoped>
.search-form {
  margin-bottom: 15px;
}

.el-pagination {
  margin-top: 15px;
  display: flex;
  justify-content: flex-end;
}
</style>