<template>
  <el-card>
    <h3>{{ isDouYin ? '抖音商品列表' : '商品列表' }}</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="140px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item v-if="isDouYin" label="抖音上架状态" prop="ChannelSaleStatus">
            <el-select v-model="formData.channelSaleStatus" placeholder="全部" filterable>
              <el-option label="全部" value="" />
              <el-option label="未同步" :value="0" />
              <el-option label="上架待审核" :value="1" />
              <el-option label="上架驳回" :value="2" />
              <el-option label="已上架" :value="3" />
              <el-option label="下架" :value="4" />
            </el-select>
          </el-form-item>
          <el-form-item v-else label="是否上架" prop="onSaleStatus">
            <el-select v-model="formData.onSaleStatus" placeholder="全部" filterable>
              <el-option label="全部" value="" />
              <el-option label="申请上架" :value="4" />
              <el-option label="已上架" :value="1" />
              <el-option label="已下架" :value="3" />
              <el-option label="上架驳回" :value="5" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="需要预约" prop="needBooking">
            <el-select v-model="formData.needBooking" placeholder="全部" filterable>
              <el-option label="全部" value="" />
              <el-option label="是" value="true" />
              <el-option label="否" value="false" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="status">
            <el-select v-model="formData.status" placeholder="全部" filterable>
              <el-option label="全部" value="" />
              <el-option label="正常" :value="1" />
              <el-option label="禁用" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品标题" prop="name">
            <el-input v-model="formData.name" placeholder="请输入商品标题" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品编码" prop="code">
            <el-input v-model="formData.code" placeholder="请输入商品编码" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品Sku编码" prop="skuCode">
            <el-input v-model="formData.skuCode" placeholder="请输入商品Sku编码" />
          </el-form-item>
        </el-col>
        <el-col v-if="isDouYin" :span="8">
          <el-form-item label="仅直播间" prop="onlyLiveBroadcast">
            <el-select v-model="formData.onlyLiveBroadcast" placeholder="全部" filterable>
              <el-option label="全部" value="" />
              <el-option label="是" value="true" />
              <el-option label="否" value="false" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
        <el-button type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button v-if="isMallShop && !isDouYin" type="primary" icon="Upload" @click="handleImportTaxClick">
          导入商品税率
        </el-button>
        <el-button type="primary" icon="Refresh" @click="handleSearch">刷新</el-button>
        <el-button type="primary" v-if="!isDouYin"  @click="handleProductLabel">商品标签管理</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table
          ref="tableRef"
          :data="tableData.data"
          stripe
          style="width: 100%"
          @selection-change="handleSelectionChange"
          @sort-change="handleSortChange"
          :span-method="spanMethod"
        >
          <el-table-column type="selection" width="55" :selectable="checkSelectable" />
          <el-table-column prop="photo" label="图片" width="120">
            <template #default="{ row }">
              <el-image
                v-if="row.isFirst && row.photoUrl"
                :src="formatImgUrl(row.photoUrl)"
                style="width: 80px; height: 80px"
                fit="cover"
              />
            </template>
          </el-table-column>
          <el-table-column prop="name" label="商品标题" min-width="200" show-overflow-tooltip>
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.Name }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="code" label="商品编码" min-width="150" show-overflow-tooltip>
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.Code }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="productSource" label="商品库" width="100" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">自建</span>
            </template>
          </el-table-column>
          <el-table-column prop="MarketPrice" label="市场价" width="100" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.MarketPrice || '' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="price" label="售价" width="120" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">
                <el-col :span="24">{{ row.priceDesc }}</el-col>
                <el-col :span="24">
                <el-button
                  v-if="!isDouYin"
                  plain
                  icon="Edit"
                  type="primary"
                  size="small"
                  @click="handleAdjustPriceShow(row)"
                >
                  调整售价
                </el-button>
                </el-col>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="storeCount" label="库存" width="100" align="center">
            <template #default="{ row }">
              <el-button
                v-if="row.canEditStock"
                link
                type="primary"
                size="small"
                @click="handleUpdateStockShow(row)"
              >
                {{ row.storeCount }}
              </el-button>
              <span v-else>{{ row.storeCount || '-' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="specName" label="规格名称" width="150" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.specName }}
              <span v-if="row.specStatus === 2 || row.specStatus === 3" class="spec-status-text">
                {{ getSpecStatusText(row.specStatus) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="saleCount" label="销售数量" width="100" align="center" />
          <el-table-column prop="remark1" label="备用字段1" width="150" show-overflow-tooltip>
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.Remark1 }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="Rank" label="排序" width="100" align="center" sortable>
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.Rank }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" label="创建时间" width="180" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.CreateTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="OnSaleTime" label="上架时间" width="180" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">
                {{ row.isOnSale ? row.OnSaleTime : '' }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="offSaleTime" label="下架时间" width="180" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">
                {{ row.isOnSale ? '' : row.OnSaleTime }}
              </span>
            </template>
          </el-table-column>
          <el-table-column v-if="isDouYin" label="抖音上架状态" width="120" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">
                {{ getChannelSaleStatusText(row.deliveryChannel?.SaleStatus) }}
                <el-button
                  v-if="row.deliveryChannel?.SaleStatus === 2 && row.expand?.RejectReson"
                  plain
                  icon="View"
                  type="danger"
                  size="small"
                  @click="showRejectReason(row)"
                >
                  查看驳回原因
                </el-button>
              </span>
            </template>
          </el-table-column>
          <el-table-column v-if="isDouYin" label="仅直播间" width="100" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.expand?.OnlyLiveBroadcast ? '是' : '否' }}</span>
            </template>
          </el-table-column>
          <el-table-column v-if="isDouYin" prop="thirdProductId" label="抖音商品ID" width="150" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">{{ row.deliveryChannel?.ThirdProductID || '' }}</span>
            </template>
          </el-table-column>
          <el-table-column v-if="!isDouYin" label="状态" width="120" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">
                <el-dropdown @command="(cmd) => handleStatusChange(row, cmd)">
                  <el-button type="primary" link>
                    {{ getStatusText(row.Status) }}
                    <el-icon><ArrowDown /></el-icon>
                  </el-button>
                  <template #dropdown>
                    <el-dropdown-menu>
                      <el-dropdown-item :command="1" icon="Edit">启用</el-dropdown-item>
                      <el-dropdown-item :command="2" icon="VideoPause">禁用</el-dropdown-item>
                      <el-dropdown-item :command="3" icon="Delete">删除</el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </span>
            </template>
          </el-table-column>
          <el-table-column v-if="!isDouYin" label="上架状态" width="140" align="center">
            <template #default="{ row }">
              <span v-if="row.isFirst">
                {{ getOnSaleStatusText(row.OnSaleStatus) }}
                <el-button
                  v-if="row.OnSaleStatus === 5 && row.expand?.RejectReson"
                  plain
                  icon="View"
                  type="danger"
                  size="small"
                  @click="showRejectReason(row)"
                >
                  查看驳回原因
                </el-button>
              </span>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="260" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap v-if="row.isFirst" style="margin:8px 0">
                <el-button
                  v-if="
                    row.Status === 1 && 
                    hasProductEdit && 
                    row.OnSaleStatus !== 4 && 
                    row.OnSaleStatus !== 1 &&
                    (!isDouYin || row.deliveryChannel?.SaleStatus !== 1)
                  "
                  plain
                  type="primary"
                  size="small"
                  icon="Edit"
                  @click="handleEdit(row)"
                >
                  编辑
                </el-button>
                <el-button
                  v-if="row.Status === 1 && hasProductPublish && row.OnSaleStatus === 4"
                  plain
                  type="primary"
                  size="small"
                  icon="RefreshLeft"
                  @click="handleWithdrawOnSale(row)"
                >
                  撤回上架申请
                </el-button>
                <el-button
                  v-if="row.Status === 1 && hasProductPublish && row.OnSaleStatus === 1"
                  plain
                  type="primary"
                  size="small"
                  icon="Bottom"
                  @click="handleOffSale(row)"
                >
                  下架
                </el-button>
                <el-button
                  v-if="
                    row.Status === 1 &&
                    hasProductPublish &&
                    (row.OnSaleStatus === 3 || row.OnSaleStatus === 5) &&
                    hasProductChangeOnSale &&
                    !isDouYin
                  "
                  plain
                  type="primary"
                  size="small"
                  icon="Top"
                  @click="handleApplyOnSale(row)"
                >
                  申请上架
                </el-button>
                <el-button
                  v-if="
                    row.Status === 1 &&
                    hasProductPublish &&
                    (row.OnSaleStatus === 3 || row.OnSaleStatus === 5) &&
                    (
                      (!hasProductChangeOnSale && !isDouYin) ||
                      (isDouYin && (
                        row.deliveryChannel?.SaleStatus === 0 ||
                        row.deliveryChannel?.SaleStatus === 2 ||
                        row.deliveryChannel?.SaleStatus === 4
                      ))
                    )
                  "
                  plain
                  type="primary"
                  size="small"
                  icon="Top"
                  @click="handleOnSale(row)"
                >
                  上架
                </el-button>
                <el-button plain type="primary" size="small" icon="CopyDocument" @click="handleCopyLink(row)">复制商品链接</el-button>
                <el-button
                  v-if="(row.ProductSource3TP !== 1 && !isDouYin) || isDouYin"
                  plain
                  type="primary"
                  size="small"
                  icon="CopyDocument"
                  @click="handleCopyProduct(row)"
                >
                  复制商品
                </el-button>
                <el-button plain type="primary" size="small" icon="View" @click="handleView(row)">查看</el-button>
                <el-button
                  v-if="isMallShop && !isDouYin"
                  plain
                  type="primary"
                  size="small"
                  icon="Setting"
                  @click="handleTaxConfig(row)"
                >
                  税率配置
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-button type="primary" size="small" @click="handleBatchOnSale(1)">批量上架</el-button>
        <el-button type="primary" size="small" @click="handleBatchOffSale(2)">批量下架</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination
          v-model:page="tableData.pageIndex"
          v-model:limit="tableData.pageSize"
          :total="tableData.totalCount"
          @pagination="doPagination"
        />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 税率配置弹窗 -->
  <TaxConfigDialog
    :show="taxConfigVisible"
    :tax-config="currentTaxConfig"
    @update:show="taxConfigVisible = $event"
    @save="handleSaveTax"
  />

  <!-- 导入税率弹窗 -->
  <ImportTaxDialog 
    :show="importTaxVisible" 
    :mall-id="formData.mallID"
    @update:show="importTaxVisible = $event"
    @import="handleImportTax" 
  />

  <!-- 更新库存弹窗 -->
  <UpdateStockDialog
    :show="updateStockVisible"
    :stock-info="stockInfo"
    @update:show="updateStockVisible = $event"
    @save="handleUpdateStock"
  />

  <!-- 调整售价弹窗 -->
  <AdjustPriceDialog 
    :show="adjustPriceVisible" 
    :product-id="currentProductId"
    :mall-id="formData.mallID"
    :shop-id="formData.shopID"
    :is-mall="false"
    @update:show="adjustPriceVisible = $event"
    @save="handleAdjustPrice" 
  />



  <!-- 复制商品弹窗 -->
  <CopyProductDialog
    :show="copyProductVisible"
    :product-id="currentProductId"
    :shop-id="currentShopId"
    @update:show="copyProductVisible = $event"
    @confirm="handleCopyProductConfirm"
  />

  <!-- 复制商品链接弹窗 -->
  <CopyLinkDialog
    :show="copyLinkVisible"
    :product-link="copyLinkUrl"
    :mini-program-path="copyLinkMiniPath"
    @update:show="copyLinkVisible = $event"
  />
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'

import {
  getProductList,
  getProductListForDY,
  exportProductList,
  changeProductStatus,
  changeOnSaleStatus,
  changeOnSaleStatusBatch,
  getProductEntity,
  updateProductEntity,
  applyOnSale,
  updateStoreCount,
  adjustPrice,
  saveTax,
  importTaxExcel,
  getShopShowConfig,
  getChannelList
} from './api'
import type {
  ProductSearchForm,
  ProductInfo,
  ProductSpecInfo,
  ProductExpand,
  ProductDeliveryChannel,
  ProductDomain,
  TaxConfig,
  UpdateStoreCountRequest,
  OnSaleStatus,
  ProductStatus,
  ChannelSaleStatus,
  ProductSpecExpenses
} from './etypes'
import { GetPriceDesc } from './utils/productHelper'
import TaxConfigDialog from './components/TaxConfigDialog.vue'
import ImportTaxDialog from './components/ImportTaxDialog.vue'
import UpdateStockDialog from './components/UpdateStockDialog.vue'
import AdjustPriceDialog from './components/AdjustPriceDialog.vue'
import CopyProductDialog from './components/CopyProductDialog.vue'
import CopyLinkDialog from './components/CopyLinkDialog.vue'

const route = useRoute()
const router = useRouter()
const formRef = ref()
const tableRef = ref()
const pageType = computed(() => {
  const path = route.path
    if (path.includes('DouYinProductList')) return 2
  if (path.includes('ProductList')) return 1
  return 0
})
const ispcl = ref(route.query.iscl === '1' || false)
// 是否抖音页面
const isDouYin = ref(
   pageType.value === 2
)

// 是否商场自营
const isMallShop = ref(store.getters.shopId >0)

// 是否有修改上架权限
const hasProductChangeOnSale = ref(false)

// 是否有商品编辑权限
const hasProductEdit = ref(false)

// 是否有商品上架权限
const hasProductPublish = ref(false)

// 是否有抖音权限
const authTiktok = ref(false)

const formData = ref<ProductSearchForm>({
  mallID: store.getters.mallId,
  shopID: store.getters.shopId,
  deliveryChannelType:isDouYin.value?24:0,
  onSaleStatus: undefined,
  needBooking: '',
  status: undefined,
  name: '',
  code: '',
  skuCode: '',
  channelSaleStatus: undefined,
  onlyLiveBroadcast: '',
  pageIndex: 1,
  pageSize: 10,
  groupId: store.getters.groupId,
  sf: '',
  sd: '',
  sortField: '',
  sortOrder: ''
})

let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true
})

const selectedRows = ref<any[]>([])

// 税率配置
const taxConfigVisible = ref(false)
const currentTaxConfig = ref<TaxConfig>({
  tax: 0,
  taxCode: '',
  pCode: '',
  vatTax: 0,
  banTax: false
})
const currentProductId = ref<number>(0)
const currentShopId = ref<number>(0)

// 导入税率
const importTaxVisible = ref(false)

// 更新库存
const updateStockVisible = ref(false)
const stockInfo = ref({
  specID: 0,
  oldStoreCount: 0,
  newStoreCount: 0
})

// 调整售价
const adjustPriceVisible = ref(false)

// 复制商品
const copyProductVisible = ref(false)

// 复制链接弹框
const copyLinkVisible = ref(false)
const copyLinkUrl = ref('')
const copyLinkMiniPath = ref('')

// 查询
const handleSearch = () => {
  formData.value.pageIndex = 1
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true
  }
  getList()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  handleSearch()
}

// 获取列表
const getList = async () => {
  tableData.value.listLoading = true
  // 初始化权限信息
  const IsEdit = isDouYin.value
    ? checkPermission('TiktokProduct')
    : checkPermission('ProductEdit')
  hasProductEdit.value = IsEdit
  hasProductPublish.value = checkPermission('ProductPublish')
  authTiktok.value = checkPermission('TiktokProduct')
  
  try {
    const apiFunc = isDouYin.value ? getProductListForDY : getProductList
    const res: any = await apiFunc(formData.value)

    if (res?.Code === 1) {
      const data = res.Data || {}
      const products = data.Products || []
      const productSaleDescs = data.ProductSaleDescs || []
      const photoUrls = data.PhotoUrls || []
      const productExpands = data.ProductExpands || []
      const productDeliveryChannels = data.ProductDeliveryChannels || []
      const productSpecExpenses = data.ProductSpecExpenses || []

      // 构建表格数据 - 一个商品多行展示(按规格)
      const tableRows: any[] = []
      products.forEach((product: ProductInfo) => {
        // 查找图片
        const photo = photoUrls.find((p: any) => p.RID === product.ID)
        const photoUrl = photo ? photo.Url : ''
        // 查找规格列表
        const specs = productSaleDescs.filter((s: ProductSpecInfo) => s.ProductID === product.ID)
        const expand = productExpands.find((e: ProductExpand) => e.ProductId === product.ID)
        const deliveryChannel = productDeliveryChannels.find(
          (d: ProductDeliveryChannel) => d.ProductID === product.ID
        )

        // 计算价格描述 - 参考原cshtml: ProductHelperCore.GetPriceDesc
        const priceDesc = GetPriceDesc(product, specs, productSpecExpenses)

        // 处理规格，参考原cshtml逻辑
        specs.forEach((spec: ProductSpecInfo, index: number) => {
          const row: any = {
            // 保留原商品对象所有属性
            ...product,
            // 规格相关属性
            specID: spec.ID,
            specName: spec.PropertyValueNames,
            storeCount: spec.StoreCount,
            saleCount: spec.SaleCount,
            price: spec.Price,
            specStatus: spec.Status,
            // 图片
            photoUrl,
            // 扩展信息
            expand,
            // 配送渠道信息
            deliveryChannel,
            // 是否第一行标记
            isFirst: index === 0,
            // 该商品的规格总数（用于 rowspan 合并）
            skuCount: specs.length,
            // 上架状态判断
            isOnSale: product.OnSaleStatus === 1,
            // 价格描述 - 使用GetPriceDesc方法计算
            priceDesc: priceDesc
          }

          // 判断是否可以编辑库存
          // 参考原cshtml: IsEdit && productDeliveryChannel.SaleStatus != Delivering(1)
          row.canEditStock = hasProductEdit.value && deliveryChannel?.SaleStatus !== 1

          tableRows.push(row)
        })
      })

      tableData.value.data = tableRows
      tableData.value.totalCount = data.ProductCount || 0
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// rowspan 合并：除"库存"、"规格名称"、"销售数量"三列外，其余列按商品的规格数合并
const spanMethod = ({ row, columnIndex }: { row: any; columnIndex: number }) => {
  // 不合并的列索引：
  // 7=库存, 8=规格名称, 9=销售数量
  // 注意：抖音/非抖音条件列不影响前面列的索引
  const noMergeCols = [7, 8, 9]

  if (noMergeCols.includes(columnIndex)) {
    // 这三列每行独立显示
    return { rowspan: 1, colspan: 1 }
  }

  // 其余列：第一行占 skuCount 行，其他行隐藏
  const skuCount = row.skuCount || 1
  if (row.isFirst) {
    return { rowspan: skuCount, colspan: 1 }
  } else {
    return { rowspan: 0, colspan: 0 }
  }
}

// 分页
const doPagination = (e: any) => {
  formData.value.pageIndex = e.page
  formData.value.pageSize = e.limit
  getList()
}

// 选择变化
const handleSelectionChange = (selection: any[]) => {
  selectedRows.value = selection
}

// 排序变化
const handleSortChange = ({ prop, order }: { prop: string; order: string | null }) => {
  if (!prop || !order) {
    formData.value.sortField = ''
    formData.value.sortOrder = ''
  } else {
    formData.value.sortField = prop
    formData.value.sortOrder = order === 'ascending' ? 'asc' : 'desc'
  }
  // 重新查询列表
  getList()
}

// 判断是否可选择
// 参考原cshtml: disabled="@isApplyOnSale" - 申请上架中的商品不可选择
const checkSelectable = (row: any) => {
  return row.OnSaleStatus !== 4
}

// 导出
const handleExport = async () => {
  const res: any = await exportProductList(formData.value)
  handlerExportCommon(res)
}

// 新增
const handleAdd = () => {
   router.push({
      name: 'ShopProduct-Add',
      query: { shopID: store.getters.shopId,mallId:store.getters.mallId,fromtype:isDouYin.value?'douyin':'',pgtype:'add' }
    })
}

// 商品标签
const handleProductLabel = () => {
  router.push({
    name: 'Product-ProductLabel',
    query: { shopID: formData.value.shopID,mallID:store.getters.mallId }
  })
}

// 导入税率
const handleImportTaxClick = () => {
  importTaxVisible.value = true
}

const handleImportTax = async (file: File) => {
  try {
    const fileData = new FormData()
    fileData.append('file', file)
    const res: any = await importTaxExcel(fileData, formData.value.mallID!)
    if (res?.Code === 1) {
      ElMessage.success('导入成功')
      importTaxVisible.value = false
      getList()
    } else {
      ElMessage.error(res?.Message || '导入失败')
    }
  } catch (error) {
    ElMessage.error('导入失败')
  }
}

// 状态改变
// 严格按照 ProductChangeStatus 逻辑：先 GetEntity，再修改 Status，再 UpdateOnSaleStatus
const handleStatusChange = async (row: any, status: number) => {
  const statusText = status === 1 ? '启用' : status === 2 ? '禁用' : '删除'
  try {
    await ElMessageBox.confirm(`确认将该商品${statusText}吗？`, '提示', {
      type: 'warning'
    })

    // Step1: 获取商品实体
    const entityRes: any = await getProductEntity(row.ID, formData.value.mallID!)
    if (entityRes?.Code !== 1 || !entityRes.Data) {
      ElMessage.error(entityRes?.Message || '获取商品信息失败')
      return
    }

    // Step2: 修改 Status，提交完整实体
    const item = entityRes.Data
    item.Status = status
    const updateRes: any = await updateProductEntity(item)

    if (updateRes?.Code === 1) {
      ElMessage.success('状态修改成功')
      getList()
    } else {
      ElMessage.error(updateRes?.Message || '状态修改失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

// 上架
// 严格按照 ProductChangeOnSaleStatus 逻辑：先 GetEntity，再改 OnSaleStatus，再 UpdateOnSaleStatus
const handleOnSale = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认将该商品上架吗？', '提示', {
      type: 'warning'
    })

    // Step1: 获取商品实体
    const entityRes: any = await getProductEntity(row.ID, formData.value.mallID!)
    if (entityRes?.Code !== 1 || !entityRes.Data) {
      ElMessage.error(entityRes?.Message || '获取商品信息失败')
      return
    }

    // Step2: 修改 OnSaleStatus = OnSale(1)，提交完整实体
    const item = entityRes.Data
    item.OnSaleStatus = 1
    const updateRes: any = await updateProductEntity(item)

    if (updateRes?.Code === 1) {
      ElMessage.success('上架成功')
      getList()
    } else {
      ElMessage.error(updateRes?.Message || '上架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

// 下架
// 严格按照 ProductChangeOnSaleStatus 逻辑：先 GetEntity，再改 OnSaleStatus=Offline(3)，再 UpdateOnSaleStatus
const handleOffSale = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认将该商品下架吗？', '提示', {
      type: 'warning'
    })

    // Step1: 获取商品实体
    const entityRes: any = await getProductEntity(row.ID, formData.value.mallID!)
    if (entityRes?.Code !== 1 || !entityRes.Data) {
      ElMessage.error(entityRes?.Message || '获取商品信息失败')
      return
    }

    // Step2: 修改 OnSaleStatus = Offline(3)，提交完整实体
    const item = entityRes.Data
    item.OnSaleStatus = 3
    const updateRes: any = await updateProductEntity(item)

    if (updateRes?.Code === 1) {
      ElMessage.success('下架成功')
      getList()
    } else {
      ElMessage.error(updateRes?.Message || '下架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

// 申请上架
const handleApplyOnSale = async (row: any) => {
  try {
    const res: any = await applyOnSale(row.ID, formData.value.mallID!)
    if (res?.Code === 1) {
      ElMessage.success('申请上架成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '申请上架失败')
    }
  } catch (error) {
    ElMessage.error('申请上架失败')
  }
}

// 撤回上架申请
// 严格按照 ProductChangeOnSaleStatus 逻辑：先 GetEntity，再改 OnSaleStatus=Offline(3)，再 UpdateOnSaleStatus
const handleWithdrawOnSale = async (row: any) => {
  try {
    // Step1: 获取商品实体
    const entityRes: any = await getProductEntity(row.ID, formData.value.mallID!)
    if (entityRes?.Code !== 1 || !entityRes.Data) {
      ElMessage.error(entityRes?.Message || '获取商品信息失败')
      return
    }

    // Step2: 修改 OnSaleStatus = Offline(3)，提交完整实体
    const item = entityRes.Data
    item.OnSaleStatus = 3
    const updateRes: any = await updateProductEntity(item)

    if (updateRes?.Code === 1) {
      ElMessage.success('撤回成功')
      getList()
    } else {
      ElMessage.error(updateRes?.Message || '撤回失败')
    }
  } catch (error) {
    ElMessage.error('撤回失败')
  }
}

// 编辑
const handleEdit = (row: any) => {
   router.push({
      name: 'ShopProduct-Add',
      query: { id: row.ID, shopID: row.ShopID,mallID:store.getters.mallId,fromtype:isDouYin.value?'douyin':'',pgtype:'edit' }

    })
}

// 复制链接
const handleCopyLink = (row: any) => {
  const url = `${config.mdomain}/a/shopping/${formData.value.mallID}/Product/Detail?id=${row.ID}`
  copyLinkUrl.value = url
  copyLinkMiniPath.value = `pages/index/index?url=${encodeURIComponent(url)}`
  copyLinkVisible.value = true
}

// 复制商品
const handleCopyProduct = (row: any) => {
  currentProductId.value = row.ID
  currentShopId.value = row.ShopID
  
  // 参考原cshtml: 如果authTiktok && item.DeliverType == Coupon,则显示复制选择弹窗
  if (authTiktok.value && row.DeliverType === 1) { // DeliverType.Coupon = 1
    copyProductVisible.value = true
  } else {
      router.push({
      name: 'ShopProduct-Add',
      query: { id: row.ID, shopID: row.ShopID,mallID:store.getters.mallId,fromtype:isDouYin.value?'douyin':'',pgtype:'copy' }
    })

    // 直接打开复制页面
    // window.open(
    //   `/ShopProduct/Copy?id=${row.ID}&shopID=${row.ShopID}`,
    //   '_blank'
    // )
  }
}

const handleCopyProductConfirm = (copyType: number) => {
  // if (copyType === 2) {
  //   // 抖音复制
  //   window.open(
  //     `/ShopProduct/TiktokCopy?id=${currentProductId.value}&shopID=${currentShopId.value}`,
  //     '_blank'
  //   )
  // } else {
  //   // 本列表复制
  //   window.open(
  //     `/ShopProduct/Copy?id=${currentProductId.value}&shopID=${currentShopId.value}`,
  //     '_blank'
  //   )
  // }
  router.push({
    name: 'ShopProduct-Add',
    query: { shopID: currentShopId.value, mallID: store.getters.mallId, fromtype: isDouYin.value ? 'douyin' : '',id:currentProductId.value,pgtype:'copy' }
  })
}

// 查看
const handleView = (row: any) => {
  //  router.push({
  //    name: 'MallProduct-ShowForDY',
  //     query: { id: row.ID, shopID: row.ShopID,mallID:store.getters.mallId,fromtype:isDouYin.value'douyin':'' }
  //   })
      router.push({
      name: 'ShopProduct-Add',
      query: { id: row.ID, shopID: row.ShopID ,mallID:store.getters.mallId,pgtype:'view',fromtype:isDouYin.value?'douyin':''}
     })

}

// 税率配置
const handleTaxConfig = (row: any) => {
  currentProductId.value = row.ID
  currentTaxConfig.value = {
    tax: row.expand?.Tax || 0,
    taxCode: row.expand?.TaxCategoryCode || '',
    pCode: row.expand?.TaxProductCode || '',
    vatTax: row.expand?.VATTax || 0,
    banTax: row.expand?.BanTax || false
  }
  taxConfigVisible.value = true
}

const handleSaveTax = async (data: any) => {
  try {
    const res: any = await saveTax({
      productId: currentProductId.value,
      ...data,
      shopId: formData.value.shopID
    })

    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      taxConfigVisible.value = false
      getList()
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 更新库存
const handleUpdateStockShow = (row: any) => {
  stockInfo.value = {
    specID: row.specID,
    oldStoreCount: row.storeCount,
    newStoreCount: 0
  }
  updateStockVisible.value = true
}

const handleUpdateStock = async (data: UpdateStoreCountRequest) => {
    const req: UpdateStoreCountRequest = {
      specID: stockInfo.value.specID,
      storeCount: data.storeCount,
      mallID: formData.value.mallID!,
      groupId: formData.value.groupId,
      shopID: formData.value.shopID,
    }
    const res: any = await updateStoreCount(req)
    if ((res?.Code === 1)) {
      ElMessage.success('库存修改成功')
      updateStockVisible.value = false
      getList()
    } else {
      ElMessage.error(res?.Message || '库存修改失败')
    }
}

// 调整售价
// 对应原始 ProductListView.cshtml:
// ProductSource3TP === RMIS(2) → App.showTips('商场自营商品不支持调整售价')
// 否则 → 打开调整售价弹框
const handleAdjustPriceShow = async (row: any) => {
  if (row.ProductSource3TP === 4) {
    ElMessage.warning('商场自营商品不支持调整售价')
    return
  }
  currentProductId.value = row.ID
  adjustPriceVisible.value = true
}

const handleAdjustPrice = async (data: any) => {
  try {
    const res: any = await adjustPrice({
      mallID: formData.value.mallID,
      productID: currentProductId.value,
      AdjustPriceInfoList: data
    })

    if (res?.Code === 1) {
      ElMessage.success('调整售价成功')
      adjustPriceVisible.value = false
      getList()
    } else {
      ElMessage.error(res?.Message || '调整售价失败')
    }
  } catch (error) {
    ElMessage.error('调整售价失败')
  }
}

// 批量上架
const handleBatchOnSale = async (status: number) => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请选择商品')
    return
  }

  const productIds = selectedRows.value.map((row) => row.ID)

  try {
    await ElMessageBox.confirm('确认批量上架所选商品吗？', '提示', {
      type: 'warning'
    })

    const res: any = await changeOnSaleStatusBatch({
      MallID: formData.value.mallID,
      ProductIDs: productIds,
      BatchOnSaleStatus: 1
    })

    if (res?.Code === 1 || !res?.AlertMessage) {
      ElMessage.success('批量上架成功')
      getList()
    } else {
      ElMessage.error(res?.AlertMessage || '批量上架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

// 批量下架
const handleBatchOffSale = async (status: number) => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请选择商品')
    return
  }

  const productIds = selectedRows.value.map((row) => row.ID)

  try {
    await ElMessageBox.confirm('确认批量下架所选商品吗？', '提示', {
      type: 'warning'
    })

    const res: any = await changeOnSaleStatusBatch({
      MallID: formData.value.mallID,
      ProductIDs: productIds,
      BatchOnSaleStatus: 2
    })

    if (res?.Code === 1 || !res?.AlertMessage) {
      ElMessage.success('批量下架成功')
      getList()
    } else {
      ElMessage.error(res?.AlertMessage || '批量下架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

// 显示驳回原因
const showRejectReason = (row: any) => {
  const reason = row.rejectReason || row.expand?.RejectReson || ''
  ElMessageBox.alert(reason, '驳回原因', {
    type: 'warning',
    customClass: 'reject-reason-dialog'
  })
}

// 获取状态文本
const getStatusText = (status: number) => {
  const map: any = {
    1: '正常',
    2: '禁用',
    3: '删除'
  }
  return map[status] || '-'
}

// 获取上架状态文本
const getOnSaleStatusText = (status: number) => {
  const map: any = {
    1: '已上架',
    3: '下架',
    4: '上架待审核',
    5: '上架驳回'
  }
  return map[status] || '-'
}

// 获取抖音上架状态文本
const getChannelSaleStatusText = (status: number) => {
  const map: any = {
    0: '待上架',
    1: '上架待审核',
    2: '上架驳回',
    3: '已上架',
    4: '下架'
  }
  return map[status] || '-'
}

// 获取规格状态文本
const getSpecStatusText = (status: number) => {
  const map: any = {
    2: '禁用',
    3: '删除'
  }
  return map[status] || ''
}

// 获取商户配置
const fetchShopShowConfig = async () => {
  const shopId = Number(route.query.shopID)
  const mallId = store.getters.mallId
  
  // 如果shopId > 0,则获取商户配置
  if (shopId > 0) {
    try {
      const res: any = await getShopShowConfig(mallId, shopId)
      if (res?.Code === 1 && res.Data) {
        // 根据返回的接口更新hasProductChangeOnSale
        hasProductChangeOnSale.value = res.Data.IsProductChangeOnSale || false
        // 根据返回的接口更新IsMallShop
        isMallShop.value = res.Data.IsMallShop || false
      }
    } catch (error) {
      console.error('获取商户配置失败:', error)
    }
  }
}

onMounted(async () => {
  // 先获取商户配置（含 IsProductChangeOnSale、IsMallShop）
  await fetchShopShowConfig()

  // 如果链接地址参数中有fromtype=douyin,则调用ProductChannel/GetList
  if (pageType.value === 2) {
    try {
      await getChannelList({ pageSize: 10 })
    } catch (error) {
      console.error('获取渠道列表失败:', error)
    }
  }

  // 初始化查询
  getList()
})
</script>

<style scoped lang="scss">
.reject-reason-dialog {
  .el-message-box__message {
    white-space: pre-wrap;
    word-break: break-all;
    max-height: 400px;
    overflow-y: auto;
  }
}

.spec-status-text {
  color: #f56c6c;
  margin-left: 4px;
}
</style>