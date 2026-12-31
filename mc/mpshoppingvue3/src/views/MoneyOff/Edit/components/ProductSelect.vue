<template>
  <el-dialog v-model="showProxy" title="选择商品" width="1200px" :close-on-click-modal="false">
    <div class="search-form">
      <el-form :model="searchForm" inline>
        <el-form-item label="商品名称：">
          <el-input v-model="searchForm.keyword" placeholder="请输入商品名称" clearable style="width: 200px"
            @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item label="商户：">
          <el-select v-model="searchForm.shopId" placeholder="请选择商户" clearable filterable style="width: 200px">
            <el-option v-for="shop in shopList" :key="shop.ID" :label="shop.Name" :value="shop.ID" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
          <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-table ref="tableRef" v-loading="loading" :data="productList" @selection-change="handleSelectionChange" border
      stripe style="width: 100%; margin-top: 20px">
      <el-table-column type="selection" width="85" :selectable="(row: any) => !row.IsJoin">
        <template #default="{ row }">
          <el-tag v-if="row.IsJoin" type="danger" size="small" style="margin-left: 6px">已参加</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="商品图片" width="100">
        <template #default="{ row }">
          <el-image v-if="row.PhotoFullUrl" :src="formatImgUrl(row.PhotoFullUrl)"
            style="width: 50px; height: 50px;margin: 8px 0;" fit="cover" />
        </template>
      </el-table-column>
      <el-table-column prop="ProductCode" label="商品编码" width="120" />
      <el-table-column label="商品名称" width="250">
        <template #default="{ row }">
          <span>{{ row.ProductName }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="ShopName" label="商户名" width="350" />
      <el-table-column prop="PropertyValueNames" label="规格名称" width="120" />
      <el-table-column prop="StoreCount" label="库存" width="100" />
      <el-table-column prop="SumPrice" label="销售价(元)" width="100" />
    </el-table>

    <el-pagination v-model:current-page="searchForm.pageIndex" v-model:page-size="searchForm.pageSize" :total="total"
      :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
      style="margin-top: 20px; justify-content: flex-end" @size-change="loadProductList"
      @current-change="loadProductList" />

    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">
        确定选择({{ tempSelectedList.length }}款)
      </el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { useVModel } from '@vueuse/core'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import { formatImgUrl } from '@/utils/img'
import store from '@/store'
import { getMoneyOffProductList } from '../api'
import { getShopsAPI } from '@/views/MallProduct/List/api'

interface Props {
  show: boolean
  mallId: number
  joinedProductIds?: string[]
  joinedShopIds?: number[]
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'confirm', products: any[]): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'show', emit)

const loading = ref(false)
const tableRef = ref()
const productList = ref<any[]>([])
const shopList = ref<any[]>([])
const tempSelectedList = ref<any[]>([])
const total = ref(0)

const searchForm = reactive({
  keyword: '',
  shopId: undefined as number | undefined,
  pageIndex: 1,
  pageSize: 10
})

watch(() => props.show, (val) => {
  if (val) {
    searchForm.pageIndex = 1
    tempSelectedList.value = []
    loadShopList()
    loadProductList()
  }
})

const loadShopList = async () => {
  try {
    const res: any = await getShopsAPI(props.mallId || store.getters.mallId, true, false)
    if (res.Code === 1) shopList.value = res.Data || []
  } catch {
    /* ignore */
  }
}

const loadProductList = async () => {
  loading.value = true
  try {
    const res: any = await getMoneyOffProductList({
      MallID: props.mallId || store.getters.mallId,
      ShopID: searchForm.shopId,
      Keyword: searchForm.keyword || undefined,
      PageIndex: searchForm.pageIndex,
      PageSize: searchForm.pageSize,
      includePCL: true,
      includeGroupPCL: true,
    })
    if (res.Code === 1) {
      const list: any[] = res.Data?.Products || []
      // 与原始 select-sku.js 逻辑一致：
      // PropertyValueIds 在 joinedProductIds 中，或 ShopId 在 joinedShopIds 中 → IsJoin = true
      const joinedPids = props.joinedProductIds || []
      const joinedSids = props.joinedShopIds || []
      list.forEach((item) => {
        item.IsJoin =
          (joinedPids.length > 0 && joinedPids.includes(item.PropertyValueIds)) ||
          (joinedSids.length > 0 && joinedSids.includes(Number(item.ShopId)))
      })
      productList.value = list
      total.value = res?.Data?.Total || 0
    } else {
      ElMessage.error(res.Message || '加载商品列表失败')
    }
  } catch {
    ElMessage.error('加载商品列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  searchForm.pageIndex = 1
  loadProductList()
}

const handleReset = () => {
  searchForm.keyword = ''
  searchForm.shopId = undefined
  handleSearch()
}

const handleSelectionChange = (selection: any[]) => {
  tempSelectedList.value = selection
}

const handleConfirm = () => {
  if (tempSelectedList.value.length === 0) {
    ElMessage.warning('请至少选择一件商品')
    return
  }
  emit('confirm', tempSelectedList.value)
  showProxy.value = false
}
</script>

<style scoped lang="scss">
.search-form {
  padding: 20px;
  background-color: #f5f7fa;
  border-radius: 4px;
}
</style>