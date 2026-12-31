<template>
  <div class="sku-select-container">
    <!-- 搜索表单 -->
    <el-form :inline="true" :model="searchForm">
      <el-form-item label="关键词：">
        <el-input
          v-model="searchForm.Keyword"
          placeholder="商品编码、商品名称、sku编码"
          clearable
          @keyup.enter="handleSearch"
        />
      </el-form-item>
      <el-form-item label="商户：">
        <el-select v-model="searchForm.ShopID" placeholder="请选择商户" clearable filterable>
          <el-option label="全部商户" :value="0" />
          <el-option
            v-for="item in shopOptions"
            :key="item.ID"
            :label="item.Name"
            :value="item.ID"
          />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
      </el-form-item>
    </el-form>

    <!-- SKU表格 -->
    <div v-loading="loading" class="sku-table-container">
      <div class="table-header">
        <div class="table-cell checkbox-cell">
          <el-checkbox v-model="selectAll" @change="handleSelectAll" />
        </div>
        <div class="table-cell" style="width: 140px">商品图片</div>
        <div class="table-cell" style="width: 110px">商品编码</div>
        <div class="table-cell" style="width: 280px">商户名</div>
        <div class="table-cell" style="width: 190px">商品名称</div>
        <div class="table-cell" style="width: 120px">规格名称</div>
        <div class="table-cell" style="width: 80px">库存</div>
        <div class="table-cell" style="width: 120px">销售价(元)</div>
      </div>

      <div class="table-body">
        <div v-if="tableData.length === 0" class="no-data">
          暂无数据
        </div>
        <div
          v-for="item in tableData"
          :key="item.ID"
          class="table-row"
        >
          <div class="table-cell checkbox-cell">
            <span v-if="item.IsSelected" class="selected-text">已参加</span>
            <el-checkbox
              v-else
              :model-value="selectedSkuIds.includes(item.ID)"
              @change="handleSelectItem(item, $event)"
            />
          </div>
          <div class="table-cell" style="width: 140px">
            <el-image :src="formatImgUrl(item.ProductPhoto)" fit="contain" style="width: 80px; height: 80px" />
          </div>
          <div class="table-cell" style="width: 110px">{{ item.ProductCode }}</div>
          <div class="table-cell" style="width: 280px">{{ item.ShopName }}</div>
          <div class="table-cell" style="width: 190px">{{ item.ProductName }}</div>
          <div class="table-cell" style="width: 120px">{{ item.PropertyValueNames }}</div>
          <div class="table-cell" style="width: 80px">{{ item.StoreCount }}</div>
          <div class="table-cell" style="width: 120px">¥{{ formatPrice(item.Price) }}</div>
        </div>
      </div>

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
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, defineEmits, defineProps } from 'vue'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import store from '@/store'
import * as API from './api'
import type { SkuSearchForm, SkuItem } from './etypes'
import { formatImgUrl } from '@/utils/img'

interface Props {
  excludeSkuIds?: number[]
}

interface Emits {
  (e: 'confirm', skus: SkuItem[]): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId)
const groupId = computed(() => store.getters.groupId)

// 搜索表单
const searchForm = reactive<SkuSearchForm>({
  Keyword: '',
  ShopID: 0,
  MallID: mallId.value,
  PageIndex: 1,
  PageSize: 10,
})

// 列表数据
const loading = ref(false)
const tableData = ref<SkuItem[]>([])
const pagination = reactive({
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0,
})

// 商户选项
const shopOptions = ref<any[]>([])

// 选中的SKU
const selectedSkuIds = ref<number[]>([])
const selectAll = ref(false)

// 格式化价格
const formatPrice = (price: number) => {
  return price.toFixed(2)
}

// 加载商户列表
const loadShopList = async () => {
  try {
    const res: any = await API.getShopListAPI({
      MallID: mallId.value,
    })
    if (res.Code === 1) {
      shopOptions.value = res.Data || []
    }
  } catch (error: any) {
    ElMessage.error(error.message || '加载商户列表失败')
  }
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      MallID: mallId.value,
      ShopID: shopId.value,
      GroupId: groupId.value,
    }
    
    const res: any = await API.getSkuListAPI(params)
    
    if (res.Code === 1) {
      tableData.value = (res.Data?.Skus || []).map((item: SkuItem) => ({
        ...item,
        IsSelected: props.excludeSkuIds?.includes(item.ID) || false,
      }))
      pagination.TotalCount = res.Data?.SkuCount || 0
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
  getList()
}

// 全选
const handleSelectAll = (checked: boolean) => {
  const availableItems = tableData.value.filter(item => !item.IsSelected)
  const availableIds = availableItems.map(item => item.ID)
  
  if (checked) {
    selectedSkuIds.value = [...new Set([...selectedSkuIds.value, ...availableIds])]
  } else {
    selectedSkuIds.value = selectedSkuIds.value.filter(id => !availableIds.includes(id))
  }
}

// 单选
const handleSelectItem = (item: SkuItem, checked: boolean) => {
  if (checked) {
    selectedSkuIds.value.push(item.ID)
  } else {
    const index = selectedSkuIds.value.indexOf(item.ID)
    if (index > -1) {
      selectedSkuIds.value.splice(index, 1)
    }
  }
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

// 确认选择
const handleConfirm = () => {
  const selectedSkus = tableData.value.filter(item => selectedSkuIds.value.includes(item.ID))
  emit('confirm', selectedSkus)
}

// 暴露确认方法
defineExpose({
  handleConfirm,
})

onMounted(() => {
  loadShopList()
  getList()
})
</script>

<style scoped lang="scss">
.sku-select-container {
  .sku-table-container {
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    overflow: hidden;
  }

  .table-header,
  .table-row {
    display: flex;
    align-items: center;
    min-height: 96px;
  }

  .table-header {
    background-color: #f5f7fa;
    font-weight: 600;
  }

  .table-cell {
    padding: 8px;
    display: flex;
    justify-content: center;
    align-items: center;
    text-align: center;
    border-right: 1px solid #ebeef5;
  }

  .table-cell:last-child {
    border-right: none;
  }

  .table-row {
    border-bottom: 1px solid #ebeef5;
  }

  .table-row:last-child {
    border-bottom: none;
  }

  .checkbox-cell {
    width: 40px;
  }

  .selected-text {
    color: #f56c6c;
    font-size: 12px;
  }

  .no-data {
    display: flex;
    justify-content: center;
    align-items: center;
    height: 96px;
    color: #909399;
  }
}
</style>