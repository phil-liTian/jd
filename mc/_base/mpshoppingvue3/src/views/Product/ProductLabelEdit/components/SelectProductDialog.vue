<template>
  <el-dialog
    v-model="dialogVisible"
    title="选择商品"
    width="80%"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <!-- 搜索表单 -->
    <el-form :inline="true" :model="searchForm">
      <el-form-item label="关键词：">
        <el-input
          v-model="searchForm.Keyword"
          placeholder="商品编码、商品名称"
          clearable
          @keyup.enter="handleSearch"
        />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
      </el-form-item>
    </el-form>

    <!-- 商品表格 -->
    <div v-loading="loading">
      <el-table
        ref="tableRef"
        :data="tableData"
        border
        stripe
        style="width: 100%"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="55" align="center" :selectable="checkSelectable" />
        <el-table-column label="商品图片" align="center" width="120">
          <template #default="{ row }">
            <el-image :src="row.Photo" fit="contain" style="width: 80px; height: 80px" />
          </template>
        </el-table-column>
        <el-table-column prop="Code" label="商品编码" align="center" width="150" />
        <el-table-column prop="Name" label="商品名称" align="center" min-width="200" show-overflow-tooltip />
        <el-table-column prop="SumPrice" label="销售价(元)" align="center" width="120" />
        <el-table-column prop="StoreCount" label="库存" align="center" width="100" />
      </el-table>

      <!-- 分页 -->
      <el-pagination
        v-model:current-page="pagination.PageIndex"
        v-model:page-size="pagination.PageSize"
        :total="pagination.TotalCount"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange"
        @current-change="handlePageChange"
        style="margin-top: 20px; display: flex; justify-content: flex-end;"
      />
    </div>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import store from '@/store'
import * as API from '../api'
import type { ProductItem, ProductSearchParams } from '../etypes'
import { formatImgUrl } from '@/utils/img'

interface Props {
  show: boolean
  excludeProductIds?: number[]
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'confirm', products: ProductItem[]): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = computed({
  get: () => props.show,
  set: (value) => emit('update:show', value),
})

const tableRef = ref()
const loading = ref(false)

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId)
const groupId = computed(() => store.getters.groupId)

// 搜索表单
const searchForm = reactive<ProductSearchParams>({
  Keyword: '',
  MallID: mallId.value,
  ShopID: shopId.value,
  PageIndex: 1,
  PageSize: 10,
  ExcludeProductIDs: [],
})

// 列表数据
const tableData = ref<ProductItem[]>([])
const pagination = reactive({
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0,
})

// 选中的商品
const selectedProducts = ref<ProductItem[]>([])

// 检查是否可选
const checkSelectable = (row: ProductItem) => {
  return !props.excludeProductIds?.includes(row.Id)
}

// 监听显示状态
watch(
  () => props.show,
  (val) => {
    if (val) {
      searchForm.ExcludeProductIDs = props.excludeProductIds || []
      getList()
    }
  }
)

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      MallID: mallId.value,
      ShopID: shopId.value,
      PageIndex: pagination.PageIndex,
      PageSize: pagination.PageSize,
    }
    
    const res: any = await API.getProductsForSelectAPI(params)
    
    if (res.Code === 1 && res?.Data?.length) {
      tableData.value = res.Data || []
      pagination.TotalCount = res.Count || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  pagination.PageIndex = 1
  searchForm.PageIndex = 1
  getList()
}

// 选择变化
const handleSelectionChange = (selection: ProductItem[]) => {
  selectedProducts.value = selection
}

// 分页变化
const handleSizeChange = (size: number) => {
  pagination.PageSize = size
  getList()
}

const handlePageChange = (page: number) => {
  pagination.PageIndex = page
  getList()
}

// 确认
const handleConfirm = () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请至少选择一个商品')
    return
  }
  emit('confirm', selectedProducts.value)
  handleClose()
}

// 关闭
const handleClose = () => {
  dialogVisible.value = false
  searchForm.Keyword = ''
  selectedProducts.value = []
}
</script>