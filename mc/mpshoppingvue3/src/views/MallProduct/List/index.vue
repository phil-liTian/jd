<template>
  <el-card  >
      <h3>商品列表</h3>
    <el-divider />
    <!-- 搜索表单 -->
    <el-form ref="formRef" :model="formData" label-width="120px" class="search-form">
      <el-row :gutter="20">
        <el-col :span="8" v-if="isDouYin">
          <el-form-item label="抖音上架状态：" prop="ChannelSaleStatus">
            <el-select v-model="formData.ChannelSaleStatus" placeholder="请选择" clearable>
              <el-option label="全部" value="" />
              <el-option label="未同步" :value="0" />
              <el-option label="上架待审核" :value="1" />
              <el-option label="上架驳回" :value="2" />
              <el-option label="已上架" :value="3" />
              <el-option label="下架" :value="4" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8" v-else-if="!isApprovePage">
          <el-form-item label="是否上架：" prop="OnSaleStatus">
            <el-select v-model="formData.OnSaleStatus" placeholder="请选择">
              <el-option label="全部" :value="0" />
              <el-option label="已上架" :value="1" />
              <el-option label="已下架" :value="3" />
              <el-option label="上架待审核" :value="4" />
              <el-option label="上架驳回" :value="5" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户：" prop="ShopID">
            <el-select v-model="formData.ShopID" placeholder="请选择" filterable clearable>
              <el-option label="全部" :value="0" />
              <el-option v-for="item in shopList" :key="item.ID" :label="item.Name" :value="item.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="mallConfig?.IsUsePCL && !isApprovePage">
          <el-form-item label="商品库：" prop="ChannelID">
            <el-select v-model="formData.ChannelID" placeholder="请选择" filterable clearable>
              <el-option label="全部" :value="-2" />
              <el-option label="自建" :value="-1" />
              <el-option v-for="item in channelList" :key="item.ID" :label="item.GroupID > 0 ? `集团商品库-${item.Name}` : `公共商品库-${item.Name}`" :value="item.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品标题：" prop="Name">
            <el-input v-model="formData.Name" placeholder="请输入商品标题" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品编码：" prop="Code">
            <el-input v-model="formData.Code" placeholder="请输入商品编码" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户楼层：" prop="floor">
            <el-select v-model="formData.floor" placeholder="请选择" filterable clearable>
              <el-option v-for="item in floorList" :key="item" :label="item" :value="item" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品SKU编码：" prop="SkuCode">
            <el-input v-model="formData.SkuCode" placeholder="请输入SKU编码" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="isDouYin">
          <el-form-item label="仅直播间：" prop="OnlyLiveBroadcast">
            <el-select v-model="formData.OnlyLiveBroadcast" placeholder="请选择" clearable>
              <el-option label="全部" value="" />
              <el-option label="是" :value="true" />
              <el-option label="否" :value="false" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider />

    <!-- 操作按钮 -->
    <el-form-item label-width="0">
      <el-button v-if="isDouYin" type="primary" icon="Setting" @click="showDouYinConfigDialog">抖音配置</el-button>
      <el-button v-if="authRMIS && !isDouYin && !isApprovePage" type="primary" icon="Refresh" @click="sync3tpProduct">同步渠道商品</el-button>
      <el-button v-if="(authFulu || authRMIS) && !isDouYin && !isApprovePage" type="primary" icon="Upload" @click="showImportDialog">导入渠道商品</el-button>
      <el-button v-if="mallConfig?.IsUsePCL && !isDouYin && !isApprovePage" type="primary" icon="Setting" @click="showBatchPriceDialog">批量改价</el-button>
      <el-button v-if="mallConfig?.IsUsePCL && !isDouYin && !isApprovePage" type="primary" icon="Setting" @click="showBatchPointDialog">批量改积分</el-button>
      <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
      <el-button type="primary" icon="Refresh" @click="getProductList">刷新</el-button>
    </el-form-item>

    <!-- 商品列表 -->
    <el-table ref="tableRef" :data="flattenedTableData" stripe border style="width: 100%" @selection-change="handleSelectionChange" :span-method="objectSpanMethod" @sort-change="handleSortChange">
      <el-table-column type="selection" width="55" :selectable="checkSelectable" />
      <el-table-column label="图片" width="120" align="center">
        <template #default="scope">
          <el-image v-if="scope.row.isFirstSku" :src="formatImgUrl(getProductPhoto(scope.row.product.ID))" style="width: 80px; height: 80px;margin:8px 0" fit="cover" />
        </template>
      </el-table-column>
      <el-table-column prop="Name" label="商品标题" min-width="200" show-overflow-tooltip>
        <template #default="scope">{{ scope.row.isFirstSku ? scope.row.product.Name : '' }}</template>
      </el-table-column>
      <el-table-column prop="Code" label="商品编码" min-width="120" show-overflow-tooltip>
        <template #default="scope">{{ scope.row.isFirstSku ? scope.row.product.Code : '' }}</template>
      </el-table-column>
      <el-table-column label="商品库" min-width="120" align="center">
        <template #default="scope">{{ scope.row.isFirstSku ? getChannelName(scope.row.product.ChannelID) : '' }}</template>
      </el-table-column>
      <el-table-column label="商户名" min-width="120" align="center">
        <template #default="scope">{{ scope.row.isFirstSku ? getShopName(scope.row.product.ShopID) : '' }}</template>
      </el-table-column>
      <el-table-column label="市场价" width="100" align="center">
        <template #default="scope">{{ scope.row.isFirstSku ? getMarketPrice(scope.row.product) : '' }}</template>
      </el-table-column>
      <el-table-column label="售价" width="150" align="center">
        <template #default="scope">
          <template v-if="scope.row.isFirstSku">
            <div>{{ getPriceDesc(scope.row.product) }}</div>
            <el-button v-if="scope.row.product.ProductSource === 4" plain icon="Edit" type="primary" size="small" @click="showAdjustPrice(scope.row.product.ID)">调整售价</el-button>
          </template>
        </template>
      </el-table-column>
      <el-table-column label="库存" width="80" align="center">
        <template #default="scope">{{ scope.row.sku?.StoreCount ?? '' }}</template>
      </el-table-column>
      <el-table-column label="规格名称" min-width="120" show-overflow-tooltip>
        <template #default="scope">
          {{ scope.row.sku?.PropertyValueNames ?? '' }}
          <template v-if="scope.row.sku?.Status === 2 || scope.row.sku?.Status === 3">
            {{ scope.row.sku.Status === 2 ? '已删除' : '已冻结' }}
          </template>
        </template>
      </el-table-column>
      <el-table-column label="销售数量" width="100" align="center">
        <template #default="scope">{{ scope.row.sku?.SaleCount ?? '' }}</template>
      </el-table-column>
      <el-table-column prop="Remark1" label="备用字段1" min-width="100" show-overflow-tooltip>
        <template #default="scope">{{ scope.row.isFirstSku ? scope.row.product.Remark1 : '' }}</template>
      </el-table-column>
      <el-table-column label="上架时间" width="160" align="center">
        <template #default="scope">
          {{ scope.row.isFirstSku && scope.row.product.OnSaleStatus === 1 ? formatDate(scope.row.product.OnSaleTime) : '' }}
        </template>
      </el-table-column>
      <el-table-column label="下架时间" width="160" align="center">
        <template #default="scope">
          {{ scope.row.isFirstSku && scope.row.product.OnSaleStatus !== 1 ? formatDate(scope.row.product.OnSaleTime) : '' }}
        </template>
      </el-table-column>
      <el-table-column v-if="isDouYin" label="抖音上架状态" width="160" align="center">
        <template #default="scope">
          <template v-if="scope.row.isFirstSku">
            <div>{{ getDouYinSaleStatusText(scope.row.product) }}</div>
            <el-button v-if="getDouYinRejectReason(scope.row.product)" plain type="primary" size="small" icon="View" @click="showDouYinRejectReason(scope.row.product)">驳回原因</el-button>
          </template>
        </template>
      </el-table-column>
      <el-table-column v-if="isDouYin" label="仅直播间" width="100" align="center">
        <template #default="scope">
          {{ scope.row.isFirstSku ? (getProductExpand(scope.row.product.ID)?.OnlyLiveBroadcast ? '是' : '否') : '' }}
        </template>
      </el-table-column>
      <el-table-column v-if="isDouYin" label="抖音商品ID" width="150" align="center" show-overflow-tooltip>
        <template #default="scope">
          {{ scope.row.isFirstSku ? getDouYinProductId(scope.row.product) : '' }}
        </template>
      </el-table-column>
      <el-table-column v-if="!isDouYin" label="状态" width="120" align="center">
        <template #default="scope">
          <template v-if="scope.row.isFirstSku">
            {{ getOnSaleStatusText(scope.row.product.OnSaleStatus) }}
            <el-button v-if="scope.row.product.OnSaleStatus === 5 && getProductExpand(scope.row.product.ID)?.RejectReson" plain type="primary" size="small" icon="View" @click="showRejectReason(scope.row.product.ID)">驳回原因</el-button>
          </template>
        </template>
      </el-table-column>
      <el-table-column label="排序" width="180" align="center" prop="product.RankByMall" sortable="custom" :sort-orders="['ascending', 'descending']">
        <template #default="scope">
          <el-input-number v-if="scope.row.isFirstSku" v-model="scope.row.product.RankByMall" :min="0" :max="9999" :precision="0" size="small" @change="handleRankChange(scope.row.product)" />
        </template>
      </el-table-column>
      <el-table-column label="创建时间" width="160" align="center">
        <template #default="scope">{{ scope.row.isFirstSku ? formatDate(scope.row.product.CreateTime) : '' }}</template>
      </el-table-column>
      <el-table-column label="操作" width="180" fixed="right">
        <template #default="scope">
          <el-space wrap style="margin: 8px 0;">
          <template v-if="scope.row.isFirstSku">
            <el-button plain type="primary" size="small" icon="View" @click="viewProduct(scope.row.product)">查看</el-button>
            <el-button v-if="!isOffline(scope.row.product)" plain type="primary" size="small" icon="CopyDocument" @click="copyProductLink(scope.row.product)">复制链接</el-button>
            <template v-if="scope.row.product.OnSaleStatus === 4 && hasCheckPermission">
              <el-button plain type="primary" size="small" icon="Check" @click="approveProduct(scope.row.product.ID)">审核</el-button>
              <el-button plain type="danger" size="small" icon="Close" @click="showRejectDialog(scope.row.product.ID)">驳回</el-button>
            </template>
            <template v-if="!isOffline(scope.row.product) && !isApprovePage">
              <el-button plain :type="isDisplayOn(scope.row.product.ID) ? 'primary' : 'danger'" size="small" :icon="isDisplayOn(scope.row.product.ID) ? 'Hide' : 'View'" @click="toggleDisplay(scope.row.product)">
                {{ isDisplayOn(scope.row.product.ID) ? '隐藏商品' : '展示商品' }}
              </el-button>
            </template>
            <el-button v-if="isVipOnlyOn && !isOffline(scope.row.product) && !isApprovePage" plain type="primary" size="small" icon="User" @click="showVipRights(scope.row.product.ID)">会员权限</el-button>
          </template>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <!-- 批量操作 -->
    <div style="margin-top: 10px">
      <el-checkbox v-model="selectAll" @change="handleSelectAll">全选</el-checkbox>
      <template v-if="!isApprovePage">
        <el-button link type="primary" @click="batchDisplay(true)">批量显示</el-button>
        <el-button link type="primary" @click="batchDisplay(false)">批量隐藏</el-button>
      </template>
      <el-button v-if="isVipOnlyOn && !isApprovePage" link type="primary" @click="showBatchVipRights">批量调整会员权限</el-button>
      <template v-if="!isDouYin">
        <el-button link type="primary" @click="batchApprove">批量审核</el-button>
        <el-button link type="danger" @click="showBatchRejectDialog">批量驳回</el-button>
      </template>
    </div>

    <!-- 分页 -->
    <pagination style="margin-top: 12px;" v-model:page="formData.PageIndex" v-model:limit="formData.PageSize" :total="totalCount" @pagination="getProductList" />

    <!-- 弹窗组件 -->
    <AdjustPriceDialog ref="adjustPriceRef" @success="getProductList" />
    <VipRightsDialog ref="vipRightsRef" @success="getProductList" />
    <BatchPointDialog ref="batchPointRef" :channel-list="channelList" @success="getProductList" />
    <BatchPriceDialog ref="batchPriceRef" :channel-list="channelList" @success="getProductList" />
    <RejectDialog ref="rejectRef" @success="getProductList" />
    <ImportDialog ref="importRef" :shop-list="shopList" @success="getProductList" />
    <DouYinConfigDialog ref="douYinConfigRef" :is-group-mall="isGroupMall" :can-tiktok-sub-account="canTiktokSubAccount" />
  </el-card>

  <!-- 复制商品链接弹框 -->
  <el-dialog v-model="copyLinkDialogVisible" title="复制商品链接" width="600px">
    <el-form label-width="120px">
      <el-form-item label="商品链接">
        <el-input v-model="copyLinkData.productUrl" readonly>
          <template #append>
            <el-button icon="CopyDocument" @click="copyText(copyLinkData.productUrl, '商品链接')">复制</el-button>
          </template>
        </el-input>
      </el-form-item>
      <el-form-item label="小程序路径">
        <el-input v-model="copyLinkData.miniAppPath" readonly>
          <template #append>
            <el-button icon="CopyDocument" @click="copyText(copyLinkData.miniAppPath, '小程序路径')">复制</el-button>
          </template>
        </el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="copyLinkDialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted, TableColumnCtx } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import store from '@/store'
import config from '@/utils/config'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
import { getMallFloorsAPI, MallConfigGetAPI } from '@/api/general'
import { getProductsAPI, getProductsForApproveAPI, getProductsForDYAPI, getChannelListAPI, getCategoryMapListAPI, productDisplayAPI, productExamineAPI, changeMallRankAPI, exportProductAPI, sync3tpProductAPI, getShopsAPI, getTiktokAppletConfigAPI } from './api'
import type { Product, Shop, ProductChannelModel } from './etypes'
import AdjustPriceDialog from './components/AdjustPriceDialog.vue'
import VipRightsDialog from './components/VipRightsDialog.vue'
import BatchPointDialog from './components/BatchPointDialog.vue'
import BatchPriceDialog from './components/BatchPriceDialog.vue'
import RejectDialog from './components/RejectDialog.vue'
import ImportDialog from './components/ImportDialog.vue'
import DouYinConfigDialog from './components/DouYinConfigDialog.vue'

const route = useRoute()
const router = useRouter()
const pageType = computed(() => {
  const path = route.path
  if (path.includes('Approve')) return 1
  if (path.includes('DouYin')) return 2
  return 0
})

const isDouYin = computed(() => pageType.value === 2)
const isApprovePage = computed(() => pageType.value === 1)
const hasCheckPermission = computed(() => checkPermission('MallProductCheck'))
const canTiktokSubAccount = computed(() => checkPermission('TiktokSubAccount'))

const mallConfig = ref<any>({})
const tiktokConfig = ref<any>({})
const authFulu = computed(() => mallConfig.value?.AllowThirdProductTypeList?.includes(10))
const authRMIS = computed(() => mallConfig.value?.AllowThirdProductType === 4)
const isGroupMall = computed(() => mallConfig.value?.GroupID > 0)
const isVipOnlyOn = computed(() => mallConfig.value?.IsVipOnly === true)

const formRef = ref()
const formData = reactive({
  MallID: store.getters.mallId,
  PageIndex: 1,
  PageSize: 20,
  ShopID: 0,
  Name: '',
  Code: '',
  SkuCode: '',
  OnSaleStatus: 1,
  ChannelSaleStatus: '' as string | number,
  DeliveryChannelType: 0,
  ChannelID: -2,
  floor: '',
  OnlyLiveBroadcast: '' as string | boolean,
  sf: '',
  sd: '',
  IsMall: true,
  IsIncludeOffline:true
})

const tableData = ref<Product[]>([])
const totalCount = ref(0)
const selectedProducts = ref<number[]>([])
const selectAll = ref(false)
const shopList = ref<Shop[]>([])
const channelList = ref<ProductChannelModel[]>([])
const floorList = ref<string[]>([])
const productSaleDescs = ref<any[]>([])
const productSpecExpenses = ref<any[]>([])
const photoUrls = ref<any[]>([])
const productExpands = ref<any[]>([])
const categoryMaps = ref<any[]>([])
const productDeliveryChannels = ref<any[]>([])

// 将商品数据按SKU展开，用于表格展示
interface FlattenedRow {
  product: Product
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
interface SpanMethodProps {
  row: FlattenedRow
  column: TableColumnCtx<FlattenedRow> & { label: string }
  rowIndex: number
  columnIndex: number
}

// 不合并的列 label 集合（库存、规格名称、销售数量这3列按 SKU 维度展示，不合并）
const noMergeLabels = new Set(['库存', '规格名称', '销售数量'])

const objectSpanMethod = ({ row, column }: SpanMethodProps) => {
  // 通过 column.label 判断是否需要合并，避免因 v-if 动态列导致列索引偏移
  if (noMergeLabels.has(column.label)) {
    return { rowspan: 1, colspan: 1 }
  }
  if (row.isFirstSku) {
    return { rowspan: row.skuCount, colspan: 1 }
  }
  return { rowspan: 0, colspan: 0 }
}

const tableRef = ref()
const adjustPriceRef = ref()
const vipRightsRef = ref()
const batchPointRef = ref()
const batchPriceRef = ref()
const rejectRef = ref()
const importRef = ref()
const douYinConfigRef = ref()

const copyLinkDialogVisible = ref(false)
const copyLinkData = ref({ productUrl: '', miniAppPath: '' })

onMounted(async () => {
  formData.DeliveryChannelType = isDouYin.value ? 24 : 0
  // 抖音模式下 OnSaleStatus 设为0（全部），状态通过 ChannelSaleStatus 筛选
  if (isDouYin.value) formData.OnSaleStatus = 0
  await init()
})

const init = async () => {
  const configRes: any = await MallConfigGetAPI({ mallID: store.getters.mallId })
  if (configRes?.Code === 1) mallConfig.value = configRes.Data || {}
  const tiktokRes: any = await getTiktokAppletConfigAPI(store.getters.mallId)
  if (tiktokRes?.Code === 1) tiktokConfig.value = tiktokRes.Data || {}
  await Promise.all([getShopList(), getChannelList(), getFloorList(), getProductList()])
}

const getShopList = async () => {
  const res: any = await getShopsAPI(store.getters.mallId, true, true)
  if (res?.Code === 1) shopList.value = res.Data || []
}

const getChannelList = async () => {
  const res: any = await getChannelListAPI({ MallID: store.getters.mallId, IncludeGroup: true, PageSize: 999 })
  if (res?.Code === 1) channelList.value = res.Data?.ProductChannels || []
}

const getFloorList = async () => {
  const res: any = await getMallFloorsAPI({ mallID: store.getters.mallId })
  if (res?.Code === 1) floorList.value = res.Data || []
}

const getProductList = async () => {
  const apiFunc = isDouYin.value ? getProductsForDYAPI : isApprovePage.value ? getProductsForApproveAPI : getProductsAPI
  const params: any = {
    ...formData,
    // ChannelID=-2 表示"全部"，直接传-2，不转 undefined
    ChannelID: formData.ChannelID,
    // 空字符串转 null，与参考参数保持一致
    ChannelSaleStatus: formData.ChannelSaleStatus === '' ? null : formData.ChannelSaleStatus,
    OnlyLiveBroadcast: formData.OnlyLiveBroadcast === '' ? null : formData.OnlyLiveBroadcast,
    Floor: formData.floor === '' ? null : formData.floor,
    floor: undefined,
    sf: formData.sf === '' ? null : formData.sf,
    sd: formData.sd === '' ? null : formData.sd,
    // 抖音模式必须传 IsIncludeOffline: true，否则已下架商品会被过滤
    IsIncludeOffline:true ,// isDouYin.value ? true : false,
    GroupID: store.getters.groupId || 0,
    IsPCL: false,
    ExcludePublic: false,
    Channnels:-2
  }
  const res: any = await apiFunc(params)
  if (res?.Code === 1 && res.Data) {
    photoUrls.value = res.Data.PhotoUrls || []
    tableData.value = res.Data.Products || []
    totalCount.value = res.Data.ProductCount || 0
    productSaleDescs.value = res.Data.ProductSaleDescs || []
    productSpecExpenses.value = res.Data.ProductSpecExpenses || []
    productExpands.value = res.Data.ProductExpands || []
    productDeliveryChannels.value = res.Data.ProductDeliveryChannels || []

    // 额外调用接口获取商品分类映射（用于判断商品展示/隐藏状态）
    // 与 cshtml 逻辑一致：MallProductController 中先获取商品列表，再根据商品ID列表获取 CategoryMaps
    const productIDList = (res.Data.Products || []).map((p: any) => p.ID)
    if (productIDList.length > 0) {
      const mapRes: any = await getCategoryMapListAPI({ MallID: formData.MallID, ProductIDList: productIDList })
      categoryMaps.value = mapRes?.Code === 1 && mapRes.Data ? mapRes.Data : []
    } else {
      categoryMaps.value = []
    }
  }
}

const handleSearch = () => { formData.PageIndex = 1; getProductList() }
const handleReset = () => { formRef.value?.resetFields(); formData.OnSaleStatus = 1; formData.ChannelID = -2; handleSearch() }
const handleExport = async () => {
  const exportParams: any = { ...formData }
  if (route.query.pageType === 'approve') {
    exportParams.OnSaleStatus = 4
  }
  const res: any = await exportProductAPI(exportParams)
  handlerExportCommon(res)
}

const handleSelectionChange = (selection: FlattenedRow[]) => {
  // 只收集第一个SKU行的商品ID，避免重复
  const productIds = new Set<number>()
  selection.forEach(item => {
    if (item.isFirstSku) {
      productIds.add(item.product.ID)
    }
  })
  selectedProducts.value = Array.from(productIds)
  selectAll.value = selectedProducts.value.length === tableData.value.length
}
const handleSelectAll = (val: string | number | boolean) => {
  const isChecked = !!val
  flattenedTableData.value.forEach(row => {
    if (checkSelectable(row)) {
      tableRef.value?.toggleRowSelection(row, isChecked)
    }
  })
}

const checkSelectable = (row: FlattenedRow) => {
  // 只有第一个SKU行可以被选中
  if (!row.isFirstSku) return false
  return row.product.OnSaleStatus !== 3 && row.product.OnSaleStatus !== 5
}
const isOffline = (row: Product) => row.OnSaleStatus === 3 || row.OnSaleStatus === 5
const getProductPhoto = (productId: number) => photoUrls.value.find(p => p.RID === productId)?.Url || ''
const getChannelName = (channelId: number) => { if (!channelId) return '自建'; const c = channelList.value.find(c => c.ID === channelId); return c ? (c.GroupID > 0 ? `集团商品库-${c.Name}` : `公共商品库-${c.Name}`) : '自建' }
const getShopName = (shopId: number) => shopList.value.find(s => s.ID === shopId)?.Name || ''
const getMarketPrice = (row: Product) => { const spec = productSaleDescs.value.find(s => s.ProductID === row.ID && s.IsDefault); if (!spec) return row.MarketPrice || ''; const expense = productSpecExpenses.value.find(e => e.ProductSpecID === spec.ID); return expense?.MarketPrice || row.MarketPrice || '' }
const getPriceDesc = (row: Product) => { const spec = productSaleDescs.value.find(s => s.ProductID === row.ID && s.IsDefault); if (!spec) return ''; const expense = productSpecExpenses.value.find(e => e.ProductSpecID === spec.ID); if (!expense) return ''; return expense.Price > 0 && expense.Points > 0 ? `${expense.Price}元 + ${expense.Points}积分` : expense.Price > 0 ? `${expense.Price}元` : expense.Points > 0 ? `${expense.Points}积分` : '' }
const getSpecInfo = (productId: number, field: string) => { const specs = productSaleDescs.value.filter(s => s.ProductID === productId); return specs.length ? specs[0][field] || '' : '' }
const getProductExpand = (productId: number) => productExpands.value.find(e => e.ProductId === productId)
const getOnSaleStatusText = (status: number) => ({ 1: '已上架', 3: '已下架', 4: '上架待审核', 5: '上架驳回' }[status] || '')
const isDisplayOn = (productId: number) => categoryMaps.value.find(m => m.ProductID === productId)?.IsDisplayOnList ?? true
const formatDate = (date: string) => date ? dayjs(date).format('YYYY-MM-DD HH:mm:ss') : ''

// 抖音相关方法
const getDouYinSaleStatusText = (row: Product) => {
  const channel = productDeliveryChannels.value.find(c => c.ProductID === row.ID)
  if (!channel) return ''
  const statusMap: Record<number, string> = { 0: '未同步', 1: '上架待审核', 2: '上架驳回', 3: '已上架', 4: '下架' }
  return statusMap[channel.SaleStatus] || ''
}
const getDouYinRejectReason = (row: Product) => {
  const channel = productDeliveryChannels.value.find(c => c.ProductID === row.ID)
  if (channel?.SaleStatus === 2) {
    const expand = getProductExpand(row.ID)
    return expand?.RejectReson || ''
  }
  return ''
}
const getDouYinProductId = (row: Product) => {
  const channel = productDeliveryChannels.value.find(c => c.ProductID === row.ID)
  return channel?.ThirdProductID || ''
}
const showDouYinRejectReason = (row: Product) => {
  const expand = getProductExpand(row.ID)
  if (expand?.RejectReson) ElMessageBox.alert(expand.RejectReson, '驳回原因', { confirmButtonText: '关闭', type: 'warning' })
}

// 会员权限
const showVipRights = async (productId: number) => {
  await ElMessageBox.confirm('若商品已上架销售，更改会员权限可能会导致客诉，请谨慎操作!', '提示', { confirmButtonText: '确认修改', cancelButtonText: '取消', type: 'warning' })
  vipRightsRef.value?.open([productId], store.getters.mallId)
}
const showBatchVipRights = async () => {
  if (!selectedProducts.value.length) { ElMessage.warning('请选择商品'); return }
  await ElMessageBox.confirm('若商品已上架销售，更改会员权限可能会导致客诉，请谨慎操作!', '提示', { confirmButtonText: '确认修改', cancelButtonText: '取消', type: 'warning' })
  vipRightsRef.value?.open(selectedProducts.value, store.getters.mallId)
}

const viewProduct = (row: Product) => {
  // 公共库商品（ProductSource === 4）跳转到商场商品详情页，避免权限问题跳转到登录
  if (row.ProductSource === 4) {
    router.push({
      name: 'MallProduct-NewShow',
      query: { id: row.ID, mallID: store.getters.mallId,pgtype:'view' }
    })
  } else {
    router.push({
      name: `MallProduct-NewShow`,
      query: { id: row.ID, mallID: store.getters.mallId, pgtype: 'view',fromtype:isDouYin.value ?'douyin':'' }
    })
  }
}
const copyProductLink = (row: Product) => {
  const productUrl = `${config.mdomain}/v/shopping/detail/detail?id=${row.ID}&mid=${store.getters.mallId}`
  const miniAppPath = `pages/index/index?url=${encodeURIComponent(productUrl)}`
  copyLinkData.value = { productUrl, miniAppPath }
  copyLinkDialogVisible.value = true
}

const copyText = async (text: string, label: string) => {
  try {
    await navigator.clipboard.writeText(text)
    ElMessage.success(`${label}复制成功`)
  } catch {
    ElMessage.error('复制失败')
  }
}

const showAdjustPrice = async (productId: number) => {
  try {
    await ElMessageBox.confirm('商品已上架销售，更改售价可能会导致客诉，请谨慎操作！', '提示', {
      confirmButtonText: '确认修改',
      cancelButtonText: '取消',
      type: 'warning',
    })
    adjustPriceRef.value?.open(productId, store.getters.mallId, true)
  } catch {
    // 取消操作，不处理
  }
}

const toggleDisplay = async (row: Product) => {
  const action = isDisplayOn(row.ID) ? '隐藏' : '展示'
  await ElMessageBox.confirm(`确定${action}该商品？`, '提示', { type: 'warning' })
  const res: any = await productDisplayAPI({ MallID: store.getters.mallId, ProductIDs: [row.ID], IsDisplayOn: !isDisplayOn(row.ID) })
  if (res?.Code === 1) { ElMessage.success(res.Message || '操作成功'); getProductList() } else ElMessage.error(res?.Message || '操作失败')
}

const batchDisplay = async (isDisplay: boolean) => {
  if (!selectedProducts.value.length) { ElMessage.warning('请选择商品'); return }
  await ElMessageBox.confirm(`确定${isDisplay ? '展示' : '隐藏'}所选商品？`, '提示', { type: 'warning' })
  const res: any = await productDisplayAPI({ MallID: store.getters.mallId, ProductIDs: selectedProducts.value, IsDisplayOn: isDisplay })
  if (res?.Code === 1) { ElMessage.success(res.Message || '操作成功'); getProductList() } else ElMessage.error(res?.Message || '操作失败')
}

const approveProduct = async (id: number) => {
  await ElMessageBox.confirm('确定审核通过？', '提示', { type: 'warning' })
  const res: any = await productExamineAPI({ MallID: store.getters.mallId, ProductIDs: [id], IsPass: true, RejectReson: '' })
  if (res?.Code === 1) { ElMessage.success('审核成功'); getProductList() } else ElMessage.error(res?.Message || '审核失败')
}

const batchApprove = async () => {
  if (!selectedProducts.value.length) { ElMessage.warning('请选择商品'); return }
  await ElMessageBox.confirm('确定批量审核所选商品？', '提示', { type: 'warning' })
  const res: any = await productExamineAPI({ MallID: store.getters.mallId, ProductIDs: selectedProducts.value, IsPass: true, RejectReson: '' })
  if (res?.Code === 1) { ElMessage.success('审核成功'); getProductList() } else ElMessage.error(res?.Message || '审核失败')
}

const showRejectDialog = (productId: number) => rejectRef.value?.open(productId, false)
const showBatchRejectDialog = () => { if (!selectedProducts.value.length) { ElMessage.warning('请选择商品'); return }; rejectRef.value?.open(-1, true, selectedProducts.value) }

const handleRankChange = async (row: Product) => {
  const res: any = await changeMallRankAPI({ MallID: store.getters.mallId, ID: row.ID, RankByMall: row.RankByMall })
  if (res?.Code === 1) ElMessage.success('修改成功')
  else ElMessage.error(res?.Message || '修改失败')
}

const handleSortChange = ({ prop, order }: { prop: string; order: string | null }) => {
  const fieldMap: Record<string, string> = {
    'product.RankByMall': 'RankByMall',
  }
  formData.sf = order ? (fieldMap[prop] ?? prop) : ''
  formData.sd = order === 'ascending' ? 'asc' : order === 'descending' ? 'desc' : ''
  formData.PageIndex = 1
  getProductList()
}

const showRejectReason = (productId: number) => {
  const expand = getProductExpand(productId)
  if (expand?.RejectReson) ElMessageBox.alert(expand.RejectReson, '驳回原因', { confirmButtonText: '关闭', type: 'warning' })
}

const sync3tpProduct = async () => {
  await ElMessageBox.confirm('确定需手动同步商品库商品？同步过程异步处理，为避免服务器造成压力，每天仅支持1次数据同步', '提示', { type: 'warning' })
  const res: any = await sync3tpProductAPI({ mallId: store.getters.mallId })
  if (res?.Code===1) ElMessage.success('同步任务提交成功，请稍后')
  else ElMessage.error(res?.Exception?.Message || '同步失败')
}

const showImportDialog = () => importRef.value?.open(authRMIS.value ? 'RMIS' : 'Fulu')
const showBatchPointDialog = async () => {
  await ElMessageBox.confirm('商品已上架销售，更改售价可能会导致客诉，请谨慎操作！', '提示', { confirmButtonText: '确定修改', cancelButtonText: '取消', type: 'warning' })
  batchPointRef.value?.open()
}
const showBatchPriceDialog = async () => {
  await ElMessageBox.confirm('商品已上架销售，更改售价可能会导致客诉，请谨慎操作！', '提示', { confirmButtonText: '确定修改', cancelButtonText: '取消', type: 'warning' })
  batchPriceRef.value?.open()
}
const showDouYinConfigDialog = () => douYinConfigRef.value?.open(tiktokConfig.value)
</script>

<style scoped lang="scss">
.cardStyle {
  :deep(.el-card__header) {
    padding: 10px 20px;
    border-bottom: 1px solid #ebeef5;
  }
}
.search-form {
  :deep(.el-form-item) {
    margin-bottom: 15px;
  }
}
</style>