<template>
  <el-dialog v-model="dialogVisible" title="选择商品" width="1000px" :close-on-click-modal="false" @close="handleClose">
    <!-- 搜索表单 -->
    <el-form :inline="true" :model="searchForm" style="margin-bottom: 10px;">
      <el-form-item label="关键词">
        <el-input v-model="searchForm.keyword" placeholder="商品编码/商品名称" clearable style="width: 200px" @keyup.enter="handleSearch" />
      </el-form-item>
      <el-form-item label="商户">
        <el-select v-model="searchForm.shopId" placeholder="全部商户" clearable filterable style="width: 200px">
          <el-option label="全部商户" :value="0" />
          <el-option v-for="item in shopOptions" :key="item.ID" :label="item.Name" :value="item.ID" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
      </el-form-item>
    </el-form>

    <!-- 商品表格 -->
    <el-table
      ref="tableRef"
      v-loading="loading"
      :data="tableData"
      border
      max-height="400"
      style="width: 100%"
    >
      <el-table-column width="85" align="center">
        <template #header>
          <el-checkbox v-model="selectAll" @change="handleSelectAll" />
        </template>
        <template #default="{ row }">
          <span v-if="isJoined(row)" style="color: #f56c6c; font-size: 12px;">已选择</span>
          <el-checkbox v-else :model-value="isSelected(row)" @change="(val: boolean) => handleSelectItem(row, val)" />
        </template>
      </el-table-column>
      <el-table-column label="商品图片" width="100" align="center">
        <template #default="{ row }">
          <el-image :src="formatImgUrl(row.PhotoFullUrl)" style="width: 50px; height: 50px;" fit="cover" />
        </template>
      </el-table-column>
      <el-table-column prop="ProductCode" label="商品编码" width="110" align="center" />
      <el-table-column prop="ShopName" label="商户名" width="200" align="center" show-overflow-tooltip />
      <el-table-column prop="ProductName" label="商品名称" min-width="180" align="center" show-overflow-tooltip />
      <el-table-column prop="PropertyValueNames" label="规格名称" width="120" align="center" />
      <el-table-column prop="StoreCount" label="库存" width="80" align="center" />
      <el-table-column prop="SumPrice" label="销售价(元)" width="100" align="center" />
    </el-table>

    <!-- 分页 -->
    <el-pagination
      v-model:current-page="searchForm.pageIndex"
      v-model:page-size="searchForm.pageSize"
      :total="total"
      :page-sizes="[5, 10, 20]"
      layout="total, sizes, prev, pager, next"
      style="margin-top: 10px; justify-content: flex-end;"
      @size-change="loadList"
      @current-change="loadList"
    />

    <template #footer>
      <span style="margin-right: 20px; color: #409eff;">已选 {{ selectedList.length }} 个商品</span>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { Search } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getSkuForSelect, getProductShops } from '../api'
import { formatImgUrl } from '@/utils/img'

interface SelectProductItem {
  PhotoFullUrl: string
  ProductCode: string
  ProductID: number
  ProductName: string
  PropertyValueNames: string
  PropertyValueIds: string
  ShopId: number
  ShopName: string
  StoreCount: number
  SumPrice: number
  // 后端标记是否已参与（对应原 select-sku.js 中的 item.IsJoin）
  IsJoin?: boolean
}

const emit = defineEmits<{
  confirm: [list: SelectProductItem[]]
}>()

const dialogVisible = ref(false)
const loading = ref(false)
const tableData = ref<SelectProductItem[]>([])
const total = ref(0)
const shopOptions = ref<any[]>([])
const selectAll = ref(false)

// 已加入的商品/商户（不可选）
const joinedProductIds = ref<string[]>([])
const joinedShopIds = ref<number[]>([])

// 跨页选择列表
const selectedList = ref<SelectProductItem[]>([])

const mallId = ref(0)

const searchForm = reactive({
  keyword: '',
  shopId: 0,
  pageIndex: 1,
  pageSize: 5
})

// 判断是否已参加（不可选）：与原 select-sku.js 一致
// (_joinedShops 命中 || item.IsJoin) || _joinedProducts 命中 → 已选择
const isJoined = (row: SelectProductItem) => {
  if ((joinedShopIds.value.length > 0 && joinedShopIds.value.includes(row.ShopId)) || row.IsJoin) {
    return true
  }
  if (joinedProductIds.value.length > 0 && joinedProductIds.value.includes(row.PropertyValueIds)) {
    return true
  }
  return false
}

// 判断是否已被选中
const isSelected = (row: SelectProductItem) => {
  return selectedList.value.some(s => s.PropertyValueIds === row.PropertyValueIds)
}

// 全选/取消全选
const handleSelectAll = (checked: boolean) => {
  for (const row of tableData.value) {
    if (isJoined(row)) continue
    if (checked) {
      if (!isSelected(row)) {
        selectedList.value.push(row)
      }
    } else {
      const idx = selectedList.value.findIndex(s => s.PropertyValueIds === row.PropertyValueIds)
      if (idx > -1) {
        selectedList.value.splice(idx, 1)
      }
    }
  }
}

// 单选
const handleSelectItem = (row: SelectProductItem, checked: boolean) => {
  if (checked) {
    if (!isSelected(row)) {
      selectedList.value.push(row)
    }
  } else {
    const idx = selectedList.value.findIndex(s => s.PropertyValueIds === row.PropertyValueIds)
    if (idx > -1) {
      selectedList.value.splice(idx, 1)
    }
  }
}

// 加载商品列表
const loadList = async () => {
  loading.value = true
  try {
    const res = await getSkuForSelect({
      mallId: mallId.value,
      keyword: searchForm.keyword,
      shopId: searchForm.shopId || undefined,
      pageIndex: searchForm.pageIndex,
      pageSize: searchForm.pageSize,
      ShopIdList: []
    }) as any
    if (res?.Code === 1 && res.Data) {
      tableData.value = res.Data.Products || []
      total.value = res.Data.Total || 0
    } else {
      tableData.value = []
      total.value = 0
    }
  } catch {
    tableData.value = []
    total.value = 0
  } finally {
    loading.value = false
    // 更新全选状态
    const availableRows = tableData.value.filter(r => !isJoined(r))
    selectAll.value = availableRows.length > 0 && availableRows.every(r => isSelected(r))
  }
}

// 加载商户下拉列表
const loadShops = async () => {
  try {
    const res = await getProductShops(mallId.value) as any
    if (res?.Code === 1) {
      shopOptions.value = res.Data || []
    }
  } catch {
    shopOptions.value = []
  }
}

// 搜索
const handleSearch = () => {
  searchForm.pageIndex = 1
  loadList()
}

// 打开弹窗
const open = async (
  _mallId: number,
  _joinedProductIds: string[] = [],
  _joinedShopIds: number[] = []
) => {
  mallId.value = _mallId
  joinedProductIds.value = _joinedProductIds
  joinedShopIds.value = _joinedShopIds
  selectedList.value = []
  searchForm.keyword = ''
  searchForm.shopId = 0
  searchForm.pageIndex = 1
  selectAll.value = false

  dialogVisible.value = true
  await loadShops()
  await loadList()
}

// 确定
const handleConfirm = () => {
  if (selectedList.value.length === 0) {
    ElMessage.warning('请选择商品')
    return
  }
  emit('confirm', selectedList.value)
  dialogVisible.value = false
}

// 关闭
const handleClose = () => {
  dialogVisible.value = false
}

defineExpose({ open })
</script>

<style scoped lang="scss">
.el-pagination {
  display: flex;
}
</style>