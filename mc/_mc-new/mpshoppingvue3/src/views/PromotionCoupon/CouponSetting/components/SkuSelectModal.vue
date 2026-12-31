<template>
  <el-dialog v-model="showProxy" title="选择商品" width="900px" :close-on-click-modal="false" destroy-on-close>
    <el-form inline style="margin-bottom: 12px">
      <el-form-item label="关键词">
        <el-input v-model="keyword" placeholder="商品名称/编码" clearable style="width: 200px" @keyup.enter="handleSearch" />
      </el-form-item>
      <el-form-item label="商户">
        <el-select v-model="shopId" placeholder="全部商户" clearable filterable style="width: 200px">
          <el-option :value="0" label="全部商户" />
          <el-option v-for="s in shopList" :key="s.ID" :label="s.Name" :value="s.ID" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" round plain icon="Search" @click="handleSearch">查询</el-button>
      </el-form-item>
    </el-form>

    <el-table
      v-loading="loading"
      :data="productList"
      border
      style="width: 100%"
      @selection-change="handleSelectionChange"
      ref="tableRef"
    >
      <el-table-column type="selection" width="50" :selectable="isSelectable" />
      <el-table-column label="图片" width="70" align="center">
        <template #default="{ row }">
          <el-image v-if="row.PhotoFullUrl" :src="formatImgUrl(row.PhotoFullUrl)" style="width:40px;height:40px" fit="cover" />
        </template>
      </el-table-column>
      <el-table-column prop="ProductCode" label="商品编码" min-width="120" show-overflow-tooltip />
      <el-table-column prop="ShopName" label="商户名" min-width="120" show-overflow-tooltip />
      <el-table-column prop="ProductName" label="商品名称" min-width="150" show-overflow-tooltip />
      <el-table-column prop="PropertyValueNames" label="规格名称" min-width="100" show-overflow-tooltip />
      <el-table-column prop="StoreCount" label="库存" width="80" align="center" />
      <el-table-column prop="SumPrice" label="销售价(元)" width="100" align="center" />
    </el-table>

    <div style="margin-top: 12px; display: flex; justify-content: flex-end">
      <el-pagination
        v-model:current-page="pageIndex"
        :page-size="pageSize"
        :total="total"
        layout="total, prev, pager, next"
        @current-change="fetchProducts"
      />
    </div>

    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定（已选 {{ selected.length }} 件）</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { useVModel } from '@vueuse/core'
import { ElMessage } from 'element-plus'
import { getSkuForSelect, getShopsForSelect } from '../api'
import { formatImgUrl } from '@/utils/img'

interface Props {
  show: boolean
  mallId: number
  joinedProducts?: string[]
  shopIdList?: number[]
}

const props = withDefaults(defineProps<Props>(), {
  joinedProducts: () => [],
  shopIdList: () => []
})

const emit = defineEmits<{
  'update:show': [value: boolean]
  'confirm': [list: any[]]
}>()

const showProxy = useVModel(props, 'show', emit)
const tableRef = ref()
const keyword = ref('')
const shopId = ref(0)
const pageIndex = ref(1)
const pageSize = 5
const total = ref(0)
const loading = ref(false)
const productList = ref<any[]>([])
const shopList = ref<any[]>([])
const selected = ref<any[]>([])

const isSelectable = (row: any) => {
  return !props.joinedProducts.includes(row.PropertyValueIds)
}

const handleSelectionChange = (rows: any[]) => {
  selected.value = rows
}

const fetchProducts = async (page = 1) => {
  pageIndex.value = page
  loading.value = true
  try {
    const res: any = await getSkuForSelect({
      MallId: props.mallId,
      ShopId: shopId.value || undefined,
      Keyword: keyword.value || undefined,
      ShopIdList: props.shopIdList?.length ? props.shopIdList : undefined,
      IsSupportCoupon: true,
      PageIndex: pageIndex.value,
      PageSize: pageSize
    })
    if (res?.Code === 1) {
      productList.value = res.Data?.Products || []
      total.value = res.Data?.Total || 0
    } else {
      ElMessage.error(res?.Message || '获取商品失败')
    }
  } catch {
    ElMessage.error('获取商品失败')
  } finally {
    loading.value = false
  }
}

const fetchShops = async () => {
  try {
    const res: any = await getShopsForSelect(props.mallId)
    if (res?.Code === 1) {
      shopList.value = res.Data || []
    }
  } catch {
    console.error('获取商户列表失败')
  }
}

const handleSearch = () => {
  fetchProducts(1)
}

const handleConfirm = () => {
  if (selected.value.length === 0) {
    ElMessage.warning('请至少选择一件商品')
    return
  }
  emit('confirm', selected.value)
  showProxy.value = false
}

watch(showProxy, (val) => {
  if (val) {
    keyword.value = ''
    shopId.value = 0
    selected.value = []
    pageIndex.value = 1
    fetchShops()
    fetchProducts(1)
  }
})
</script>
