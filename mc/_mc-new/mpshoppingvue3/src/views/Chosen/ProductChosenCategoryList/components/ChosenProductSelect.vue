<template>
  <el-dialog
    v-model="dialogVisible"
    :title="dialogTitle"
    width="80%"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <!-- 搜索表单 -->
    <el-form :model="searchForm" label-width="100px">
      <el-row :gutter="20">
        <!-- 自建模式下显示商户选择 -->
        <el-col v-if="isSelfCreated" :span="8">
          <el-form-item label="选择商户">
            <el-select v-model="searchForm.shops" placeholder="全部" filterable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option v-for="shop in shopList" :key="shop.ID" :label="shop.Name" :value="shop.ID" />
            </el-select>
          </el-form-item>
        </el-col>

        <!-- 商品库选择 -->
        <el-col :span="8">
          <el-form-item label="商品库">
            <el-select v-model="searchForm.pclChannnels" placeholder="全部" filterable style="width: 100%">
              <el-option label="全部" :value="-2" />
              <el-option v-if="isSelfCreated" label="自建" :value="-1" />
              <el-option
                v-for="channel in channelList"
                :key="channel.ID"
                :label="channel.GroupID > 0 ? `集团商品库-${channel.Name}` : `公共商品库-${channel.Name}`"
                :value="channel.ID"
              />
            </el-select>
          </el-form-item>
        </el-col>

        <!-- 自建模式下显示销售渠道选择 -->
        <el-col v-if="isSelfCreated" :span="8">
          <el-form-item label="销售渠道">
            <el-select v-model="searchForm.channelType" placeholder="全部" filterable style="width: 100%">
              <el-option label="全部" :value="0" />
              <el-option label="通用渠道" :value="1" />
              <el-option label="抖音小程序" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>

        <!-- 关键词搜索 -->
        <el-col :span="8">
          <el-form-item>
            <el-input v-model="searchForm.keyword" :placeholder="placeholder" style="width: 100%" />
          </el-form-item>
        </el-col>

        <!-- 搜索按钮 -->
        <el-col :span="8">
          <el-form-item>
            <el-button type="primary" :icon="Search" @click="handleSearch">搜索</el-button>
            <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-text type="danger">请勾选您需要添加的商品</el-text>
      </el-form-item>
    </el-form>

    <!-- 商品列表表格 -->
    <el-table
      ref="tableRef"
      :data="flattenedTableData"
      border
      v-loading="loading"
      @selection-change="handleSelectionChange"
      :span-method="objectSpanMethod"
      max-height="800"
    >
      <el-table-column type="selection" width="55" :selectable="checkSelectable" />
      <el-table-column label="图片" width="80" align="center">
        <template #default="scope">
          <el-image v-if="scope.row.isFirstSku" :src="formatImgUrl(getProductPhoto(scope.row.product.ID))" style="width: 60px; height: 60px" fit="cover" />
        </template>
      </el-table-column>
      <el-table-column prop="Name" label="商品名称" min-width="200" align="center" show-overflow-tooltip>
        <template #default="scope">{{ getProductName(scope.row) }}</template>
      </el-table-column>
      <el-table-column prop="Code" label="商品编码" width="120" align="center" show-overflow-tooltip>
        <template #default="scope">{{ getProductCode(scope.row) }}</template>
      </el-table-column>
      <el-table-column label="售价" width="120" align="center">
        <template #default="scope">{{ getPriceDesc(scope.row) }}</template>
      </el-table-column>
      <el-table-column label="市场价" width="100" align="center">
        <template #default="scope">{{ getMarketPrice(scope.row) }}</template>
      </el-table-column>
      <el-table-column label="库存" width="80" align="center">
        <template #default="scope">{{ scope.row.sku?.StoreCount ?? '' }}</template>
      </el-table-column>
      <el-table-column label="规格名称" min-width="150" align="center" show-overflow-tooltip>
        <template #default="scope">
          {{ scope.row.sku?.PropertyValueNames ?? '' }}
          <template v-if="scope.row.sku?.Status === 2 || scope.row.sku?.Status === 3">
            {{ scope.row.sku.Status === 2 ? '已删除' : '已冻结' }}
          </template>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <el-pagination
      v-model:current-page="searchForm.pageIndex"
      v-model:page-size="searchForm.pageSize"
      :page-sizes="[10, 20, 30, 50]"
      :total="total"
      layout="total, sizes, prev, pager, next, jumper"
      @size-change="handleSizeChange"
      @current-change="handlePageChange"
      style="margin-top: 20px; justify-content: flex-end"
    />

    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" @click="handleConfirm">选择</el-button>
        <el-button @click="handleClose">关闭</el-button>
      </div>
      <!-- <el-text type="danger" size="small">请勾选您需要添加的商品</el-text> -->
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import * as API from '../api'
import { formatImgUrl } from '@/utils/img'

interface Props {
  modelValue: boolean
  mallId: number
  isPcl?: boolean
  contentType?: number // 1=商品, 2=品牌
  categoryId?: number
  categoryName?: string
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  isPcl: false,
  contentType: 1,
  categoryId: 0,
  categoryName: ''
})

const emit = defineEmits(['update:modelValue', 'confirm'])

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

// 根据内容类型设置弹框标题和搜索提示
const dialogTitle = computed(() => {
  return props.contentType === 1 ? '选择商品' : '选择品牌'
})

const placeholder = computed(() => {
  return props.contentType === 1 ? '商品编码、商品名称' : '品牌名称、英文名、拼音'
})

const isSelfCreated = computed(() => !props.isPcl)

// 搜索表单
const searchForm = reactive({
  mallId: props.mallId,
  shops: 0,
  pclChannnels: -2,
  channelType: 0,
  keyword: '',
  pageIndex: 1,
  pageSize: 30
})

// 商品列表
const tableData = ref<any[]>([])
const total = ref(0)
const loading = ref(false)
const tableRef = ref()
const selectedProducts = ref<number[]>([])

// 商户列表
const shopList = ref<any[]>([])

// 商品库列表
const channelList = ref<any[]>([])

// SKU相关数据
const productSaleDescs = ref<any[]>([])
const productSpecExpenses = ref<any[]>([])
const photoUrls = ref<any[]>([])

// 将商品数据按SKU展开，用于表格展示
interface FlattenedRow {
  product: any
  sku: any
  isFirstSku: boolean
  rowIndex: number
  skuCount: number
}

const flattenedTableData = computed<FlattenedRow[]>(() => {
  const result: FlattenedRow[] = []
  tableData.value.forEach(product => {
    const specs = productSaleDescs.value.filter(s => s.ProductID === product.ID)
    if (specs.length === 0) {
      // 没有SKU的情况，也要显示一行
      result.push({
        product,
        sku: null,
        isFirstSku: true,
        rowIndex: result.length,
        skuCount: 1
      })
    } else {
      specs.forEach((spec, index) => {
        result.push({
          product,
          sku: spec,
          isFirstSku: index === 0,
          rowIndex: result.length,
          skuCount: specs.length
        })
      })
    }
  })
  return result
})

// 单元格合并方法
const objectSpanMethod = ({ row, columnIndex }: any) => {
  // 不合并的列：库存(6)、规格名称(7)
  const mergeColumns = [0, 1, 2, 3, 4, 5, 8]
  
  if (mergeColumns.includes(columnIndex)) {
    if (row.isFirstSku) {
      return {
        rowspan: row.skuCount,
        colspan: 1
      }
    } else {
      return {
        rowspan: 0,
        colspan: 0
      }
    }
  }
  return {
    rowspan: 1,
    colspan: 1
  }
}

// 获取商户列表
const getShopList = async () => {
  if (!isSelfCreated.value) return
  try {
    const res: any = await API.GetShopListAPI(props.mallId)
    if (res.Code === 1) {
      shopList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取商户列表失败', error)
  }
}

// 获取商品库列表
const getChannelList = async () => {
  try {
    const res: any = props.isPcl
      ? await API.GetChannelListPCLAPI({ PageSize: 999 })
      : await API.GetChannelListAPI({ MallID: props.mallId, IncludeGroup: true, PageSize: 999 })
    if (res.Code === 1) {
      channelList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取商品库列表失败', error)
  }
}

// 搜索商品
const searchProducts = async () => {
  try {
    loading.value = true
    const params = {
      MallID: searchForm.mallId,
      ShopID: searchForm.shops,
      ChannnelId: searchForm.pclChannnels,
      ChannelType: searchForm.channelType,
      Keyword: searchForm.keyword,
      PageIndex: searchForm.pageIndex,
      PageSize: searchForm.pageSize,
      Name: searchForm.keyword
    }

    // 使用MallProduct的搜索接口以获取完整的SKU数据
    const res: any = await API.SearchProductAPI(params)

    if (res.Code === 1 && res.Data) {
      photoUrls.value = res.Data.PhotoUrls || []
      tableData.value = res.Data.Products || []
      total.value = res.Data.ProductCount || 0
      productSaleDescs.value = res.Data.ProductSaleDescs || []
      productSpecExpenses.value = res.Data.ProductSpecExpenses || []
    } else {
      ElMessage.error(res.Message || '搜索失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '搜索失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  searchForm.pageIndex = 1
  searchProducts()
}

// 重置
const handleReset = () => {
  searchForm.shops = 0
  searchForm.pclChannnels = -2
  searchForm.channelType = 0
  searchForm.keyword = ''
  searchForm.pageIndex = 1
  searchProducts()
}

// 分页大小变化
const handleSizeChange = (size: number) => {
  searchForm.pageSize = size
  searchForm.pageIndex = 1
  searchProducts()
}

// 页码变化
const handlePageChange = (page: number) => {
  searchForm.pageIndex = page
  searchProducts()
}

// 选择变化
const handleSelectionChange = (selection: FlattenedRow[]) => {
  // 只收集第一个SKU行的商品ID，避免重复
  const productIds = new Set<number>()
  selection.forEach(item => {
    if (item.isFirstSku) {
      productIds.add(item.product.ID)
    }
  })
  selectedProducts.value = Array.from(productIds)
}

// 可选择性控制
const checkSelectable = (row: FlattenedRow) => {
  // 只有第一个SKU行可以被选中
  return row.isFirstSku
}

// 获取商品图片
const getProductPhoto = (productId: number) => {
  return photoUrls.value.find(p => p.RID === productId)?.Url || ''
}

// 获取商品名称
const getProductName = (row: FlattenedRow) => {
  return row.isFirstSku ? row.product.Name : ''
}

// 获取商品编码
const getProductCode = (row: FlattenedRow) => {
  return row.isFirstSku ? row.product.Code : ''
}

// 获取价格
const getPriceDesc = (row: FlattenedRow) => {
  if (!row.isFirstSku) return ''
  const spec = productSaleDescs.value.find(s => s.ProductID === row.product.ID && s.IsDefault)
  if (!spec) return ''
  const expense = productSpecExpenses.value.find(e => e.ProductSpecID === spec.ID)
  if (!expense) return ''
  return expense.Price > 0 && expense.Points > 0 
    ? `${expense.Price}元 + ${expense.Points}积分` 
    : expense.Price > 0 
      ? `${expense.Price}元` 
      : expense.Points > 0 
        ? `${expense.Points}积分` 
        : ''
}

// 获取市场价
const getMarketPrice = (row: FlattenedRow) => {
  if (!row.isFirstSku) return ''
  const spec = productSaleDescs.value.find(s => s.ProductID === row.product.ID && s.IsDefault)
  if (!spec) return row.product.MarketPrice || ''
  const expense = productSpecExpenses.value.find(e => e.ProductSpecID === spec.ID)
  return expense?.MarketPrice || row.product.MarketPrice || ''
}

// 确认选择
const handleConfirm = () => {
  if (selectedProducts.value.length === 0) {
    ElMessage.warning('请至少勾选一个商品')
    return
  }

  // 构造批量添加的数据
  const postDataList = selectedProducts.value.map((productId) => {
    const product = tableData.value.find(p => p.ID === productId)
    if (!product) return null
    
    const spec = productSaleDescs.value.find(s => s.ProductID === product.ID && s.IsDefault)
    const expense = spec ? productSpecExpenses.value.find(e => e.ProductSpecID === spec.ID) : null
    
    return {
      ItemID: product.ID,
      Title: product.Name,
      Name: product.Name,
      Code: product.Code,
      Photo: getProductPhoto(product.ID),
      ContentType: props.contentType,
      Type: props.contentType === 1 ? 1 : 2,
      Price: expense?.Price || product.Price,
      Point: expense?.Points || product.Point,
      MarketPrice: expense?.MarketPrice || product.MarketPrice,
      CategoryID: props.categoryId,
      CategoryName: props.categoryName,
      MallID: props.mallId,
      IsDisplayOnIndex: true, // 默认开启首页展示
      ProductSource: product.ProductSource || 0
    }
  }).filter(item => item !== null)

  emit('confirm', postDataList)
  handleClose()
}

// 关闭弹框
const handleClose = () => {
  dialogVisible.value = false
}

// 监听弹框打开
watch(
  () => props.modelValue,
  (newVal) => {
    if (newVal) {
      // 弹框打开时初始化数据
      getShopList()
      getChannelList()
      searchProducts()
    }
  }
)
</script>

<style scoped lang="scss">
.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-bottom: 10px;
}
</style>