<template>
  <div class="product-list-view">
    <el-table
      ref="tableRef"
      :data="productList"
      @selection-change="handleSelectionChange"
      border
      stripe
      highlight-current-row
    >
      <el-table-column type="selection" width="55" align="center" />
      <el-table-column label="图片" width="100" align="center">
        <template #default="{ row }">
          <el-image
            :src="getProductPhoto(row.PhotoUrl)"
            :preview-src-list="[getProductPhoto(row.PhotoUrl)]"
            fit="cover"
            style="width: 80px; height: 80px"
            :preview-teleported="true"
          />
        </template>
      </el-table-column>
      <el-table-column prop="Code" label="商品编码" min-width="120" />
      <el-table-column v-if="isSelfCreated" label="商户名" min-width="150">
        <template #default="{ row }">
          {{ row.ShopName || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="商品库" min-width="150">
        <template #default="{ row }">
          <span v-if="row.ProductChannel">
            <span v-if="row.GroupID > 0">集团商品库<br /></span>
            <span v-else>公共商品库<br /></span>
            {{ row.ProductChannel.Name }}
          </span>
          <span v-else>自建</span>
        </template>
      </el-table-column>
      <el-table-column label="销售渠道" min-width="100">
        <template #default="{ row }">
          <span v-if="!row.DeliveryChannel">通用渠道</span>
          <span v-else-if="row.DeliveryChannel.ChannelType === 2">抖音小程序</span>
          <span v-else>通用渠道</span>
        </template>
      </el-table-column>
      <el-table-column prop="Name" label="商品名称" min-width="200" show-overflow-tooltip />
      <el-table-column label="价格" width="100" align="right">
        <template #default="{ row }">
          {{ formatPrice(row.Price) }}
        </template>
      </el-table-column>
      <el-table-column label="积分" width="100" align="right">
        <template #default="{ row }">
          {{ row.Points || 0 }}
        </template>
      </el-table-column>
      <el-table-column label="创建时间" width="180">
        <template #default="{ row }">
          {{ formatDate(row.CreateTime) }}
        </template>
      </el-table-column>
    </el-table>
    
    <div class="pagination-container">
      <el-pagination
        v-model:current-page="pagination.currentPage"
        v-model:page-size="pagination.pageSize"
        :page-sizes="[10, 20, 50, 100]"
        :total="pagination.total"
        layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>
    
    <div v-if="productList.length === 0" class="empty-state">
      <el-empty description="暂无数据" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import * as API from './api'
import type { ProductItem, ProductSearchForm } from './etypes'
import store from '@/store'
import dayjs from 'dayjs'

// Props
interface Props {
  isPCL?: boolean
  searchParams?: ProductSearchForm
}

const props = withDefaults(defineProps<Props>(), {
  isPCL: false,
  searchParams: () => ({})
})

// Emits
const emit = defineEmits<{
  select: [products: ProductItem[]]
}>()

// 状态
const isSelfCreated = computed(() => !props.isPCL)

const tableRef = ref()
const productList = ref<ProductItem[]>([])
const selectedProducts = ref<ProductItem[]>([])

const pagination = reactive({
  currentPage: 1,
  pageSize: 20,
  total: 0
})

// 获取商品列表
const getProductList = async () => {
  try {
    const params = {
      ...props.searchParams,
      mallID: store.getters.mallId,
      pageIndex: pagination.currentPage,
      pageSize: pagination.pageSize
    }
    
    const res: any = await API.GetProductListAPI(params)
    
    if (res.Code === 1) {
      productList.value = res.Data?.list || res.Data || []
      pagination.total = res.Data?.total || 0
    } else {
      ElMessage.error(res.Message || '获取商品列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取商品列表失败')
  }
}

// 选择变化
const handleSelectionChange = (selection: ProductItem[]) => {
  selectedProducts.value = selection
}

// 确认选择
const confirmSelect = () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请至少选择一个商品')
    return
  }
  
  emit('select', selectedProducts.value)
}

// 页码变化
const handleSizeChange = (size: number) => {
  pagination.pageSize = size
  pagination.currentPage = 1
  getProductList()
}

const handleCurrentChange = (page: number) => {
  pagination.currentPage = page
  getProductList()
}

// 获取商品图片
const getProductPhoto = (url: string) => {
  if (!url) return '/assets/img/default-product.png'
  return url
}

// 格式化价格
const formatPrice = (price: number) => {
  if (price === null || price === undefined) return ''
  return parseFloat(price as any).toFixed(2)
}

// 格式化日期
const formatDate = (date: string) => {
  if (!date) return ''
  return dayjs(date).format('YYYY-MM-DD HH:mm:ss')
}

// 暴露方法给父组件
defineExpose({
  confirmSelect,
  getProductList,
  clearSelection: () => {
    tableRef.value?.clearSelection()
    selectedProducts.value = []
  }
})

// 初始化
onMounted(() => {
  getProductList()
})
</script>

<style scoped>
.product-list-view {
  width: 100%;
}

.pagination-container {
  display: flex;
  justify-content: center;
  margin-top: 20px;
  margin-bottom: 20px;
}

.empty-state {
  padding: 40px 0;
  text-align: center;
}
</style>