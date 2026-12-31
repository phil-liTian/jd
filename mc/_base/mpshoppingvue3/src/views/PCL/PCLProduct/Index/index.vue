<template>
  <el-card  >
    <h3>商品列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="是否上架" prop="OnSaleStatus">
            <el-select v-model="formData.OnSaleStatus" placeholder="全部" clearable>
              <el-option label="全部" :value="0" />
              <el-option label="已上架" :value="1" />
              <el-option label="下架" :value="3" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="所属渠道" prop="ChannelID">
            <el-select v-model="formData.ChannelID" placeholder="全部" clearable filterable>
              <el-option label="全部" :value="-2" />
              <el-option v-for="channel in channelList" :key="channel.ID" :label="channel.Name" :value="channel.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="Status">
            <el-select v-model="formData.Status" placeholder="全部" clearable>
              <el-option v-for="item in statusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品标题" prop="Name">
            <el-input v-model="formData.Name" placeholder="" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品编码" prop="Code">
            <el-input v-model="formData.Code" placeholder="" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商品Sku编码" prop="SkuCode">
            <el-input v-model="formData.SkuCode" placeholder="" clearable />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <!-- 商品组页面的按钮 -->
        <template v-if="groupId > 0">
          <el-button type="primary" icon="Plus" @click="handleAddForGroup"
            v-if="checkPermission('PCL_ProductEdit')">新增</el-button>
          <el-button type="primary" icon="Upload" @click="handleImportProjectProduct"
            v-if="checkPermission('PCL_ProductList')">导入项目商品</el-button>
        </template>
        <!-- 普通PCL商品页面的按钮 -->
        <template v-else>
          <el-button type="primary" icon="Plus" @click="handleAdd"
            v-if="checkPermission('PCL_ProductEdit')">新增</el-button>
          <el-button type="primary" icon="Upload" @click="handleImport"
            v-if="checkPermission('PCL_ProductList')">导入渠道商品</el-button>
          <el-button type="primary" icon="Setting" @click="handleChangePrice"
            v-if="checkPermission('PCL_ProductEdit')">调整渠道价</el-button>
          <el-button type="primary" icon="Upload" @click="handleImportTaxDialog"
            v-if="checkPermission('PCL_ProductList')">导入商品税率</el-button>
        </template>
        <el-button type="primary" icon="Download" @click="handleExport"
          v-if="checkPermission('PCL_ProductList')">导出Excel</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>

      <el-form-item label-width="0">
        <el-table ref="tableRef" :data="tableData.data" stripe style="width: 100%" :span-method="handleSpanMethod"
          @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" align="center" :selectable="handleSelectable" />
          <el-table-column label="图片" width="100" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">
                <el-image v-if="row.PhotoUrl" :src="row.PhotoUrl" style="width: 80px; height: 80px;" fit="cover" />
                <span v-else>-</span>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="Name" label="商品标题" min-width="200" show-overflow-tooltip>
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ row.Name }}</template>
            </template>
          </el-table-column>
          <el-table-column prop="Code" label="商品编码" width="150" show-overflow-tooltip>
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ row.Code }}</template>
            </template>
          </el-table-column>
          <el-table-column label="成本价" width="100" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ row.CostPriceDesc }}</template>
            </template>
          </el-table-column>
          <el-table-column label="市场价" width="100" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ row.MarketPriceDesc }}</template>
            </template>
          </el-table-column>
          <el-table-column label="售价" width="100" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ row.PriceDesc }}</template>
            </template>
          </el-table-column>
          <el-table-column label="库存" width="100" align="center">
            <template #default="{ row }">
              <el-button
                v-if="checkPermission('PCL_ProductEdit') && (!row.GroupID || (row.GroupID > 0 && row.MallID === 0))"
                link type="primary" @click="handleEditStoreCount(row)">
                {{ row.CurrentSpec.StoreCount }}
              </el-button>
              <span v-else>{{ row.CurrentSpec.StoreCount }}</span>
            </template>
          </el-table-column>
          <el-table-column label="规格名称" width="120" align="center" show-overflow-tooltip>
            <template #default="{ row }">
              <div>{{ row.CurrentSpec.PropertyValueNames || '-' }}</div>
              <div v-if="row.CurrentSpec.Status === 2 || row.CurrentSpec.Status === 4" class="text-xs text-gray-500">
                {{ getStatusName(row.CurrentSpec.Status) }}
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="ChannelName" label="所属渠道" width="150" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ row.ChannelName }}</template>
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" label="创建时间" width="180" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ formatTime(row.CreateTime) }}</template>
            </template>
          </el-table-column>
          <el-table-column label="上架时间" width="180" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">
                <span v-if="row.OnSaleStatus === 1">{{ formatTime(row.OnSaleTime) }}</span>
                <span v-else>-</span>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="下架时间" width="180" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">
                <span v-if="row.OnSaleStatus === 3">{{ formatTime(row.OnSaleTime) }}</span>
                <span v-else>-</span>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="100" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">
                <el-dropdown trigger="click" @command="(status: number) => handleChangeStatus(row, status)">
                  <el-button :type="row.Status === 0 || row.Status === -1 ? 'danger' : 'primary'" size="small">
                    {{ getStatusName(row.Status) }}
                    <el-icon class="el-icon--right"><arrow-down /></el-icon>
                  </el-button>
                  <template #dropdown>
                    <el-dropdown-menu>
                      <template v-if="row.GroupID > 0 && row.MallID > 0">
                        <el-dropdown-item :command="3">移除</el-dropdown-item>
                      </template>
                      <template v-else>
                        <el-dropdown-item :command="1">正常</el-dropdown-item>
                        <el-dropdown-item :command="0">冻结</el-dropdown-item>
                        <el-dropdown-item :command="-1">删除</el-dropdown-item>
                      </template>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="上架状态" width="100" align="center">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">{{ getOnSaleStatusName(row.OnSaleStatus) }}</template>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="240" align="center" fixed="right">
            <template #default="{ row }">
              <template v-if="row.IsFirstSpec">
                <el-space wrap style="margin:12px 0;">
                  <el-button v-if="row.Status === 1 && checkPermission('PCL_ProductEdit') && row.OnSaleStatus === 3"
                    icon="Edit" plain type="primary" size="small" @click="handleEdit(row)">
                    编辑
                  </el-button>
                  <el-button icon="View" plain type="primary" size="small" @click="handleView(row)"
                    v-if="checkPermission('PCL_ProductList')">
                    查看
                  </el-button>
                  <el-button v-if="row.Status === 1 && checkPermission('PCL_ProductEdit') && row.OnSaleStatus === 1"
                    icon="Bottom" plain type="danger" size="small" @click="handleOffline(row)">
                    下架
                  </el-button>
                  <el-button v-if="row.Status === 1 && checkPermission('PCL_ProductEdit') && row.OnSaleStatus === 3"
                    icon="Top" plain type="success" size="small" @click="handleOnSale(row)">
                    上架
                  </el-button>
                  <el-button icon="CopyDocument" plain type="primary" size="small" @click="handleCopy(row)"
                    v-if="checkPermission('PCL_ProductList')">
                    复制
                  </el-button>
                  <!-- groupId == 0 -->
                  <el-button v-if="checkPermission('FixData') && row.Status === 1" icon="Check" plain type="warning"
                    size="small" @click="handleFixSpec(row)">
                    修复规格异常
                  </el-button>
                  <el-button v-if="checkPermission('PCL_ProductEdit') && row.Status === 1" icon="Setting" plain
                    type="warning" size="small" @click="handleTaxConfig(row)">
                    税率配置
                  </el-button>
                </el-space>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-space>
          <el-checkbox v-model="isAllSelected" :indeterminate="isIndeterminate"
            @change="handleSelectAll">全选</el-checkbox>
          <el-button type="success" icon="Top" :disabled="selectedRows.length === 0" @click="handleBatchOnSale"
            v-if="checkPermission('PCL_ProductEdit')">批量上架</el-button>
          <el-button type="danger" icon="Bottom" :disabled="selectedRows.length === 0" @click="handleBatchOffline"
            v-if="checkPermission('PCL_ProductEdit')">批量下架</el-button>
          <el-text v-if="selectedRows.length > 0" type="info">已选 {{ selectedRows.length }} 件</el-text>
        </el-space>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount"
          @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 导入渠道商品弹窗 -->
  <ImportChannelDialog v-model:show="importDialogVisible" :jdChannelList="jdChannelList" @success="handleRefresh" />

  <!-- 调整渠道价弹窗 -->
  <ChannelScale v-model:show="showChannelScale" @success="handleRefresh" />

  <!-- 导入项目商品弹窗 -->
  <GroupImportProduct v-model:show="showGroupImport" :groupID="groupId" @success="handleRefresh" />

  <!-- 税率配置弹窗 -->
  <TaxConfigDialog v-model:show="taxDialogVisible" :productId="taxCurrentProductId" :taxData="taxCurrentData"
    @success="handleRefresh" />

  <!-- 编辑库存弹窗 -->
  <StoreCountDialog v-model:show="storeCountDialogVisible" :specID="storeCountSpecID"
    :currentStoreCount="storeCountCurrent" @success="handleRefresh" />

  <!-- 导入税率弹窗 -->
  <ImportTaxDialog v-model:show="importTaxDialogVisible" @success="handleRefresh" />

  <!-- 复制商品弹窗 -->
  <CopyProductDialog v-model:show="copyDialogVisible" :productId="copyProductId" />
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, watch, computed } from 'vue'
import { ArrowDown } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { useRouter, useRoute } from 'vue-router'
import {
  getProductListAPI,
  changeOnSaleStatusAPI,
  changeOnSaleStatusBatchAPI,
  exportProductAPI,
  getChannelListAPI,
  updateProductStatusAPI,
  removeFromGroupAPI,
  fixProductSpecDataAPI,
  productGetEntityAPI,
} from '../api'
import GroupImportProduct from '../components/GroupImportProduct.vue'
import ChannelScale from '../components/ChannelScale.vue'
import ImportChannelDialog from '../components/ImportChannelDialog.vue'
import TaxConfigDialog from '../components/TaxConfigDialog.vue'
import StoreCountDialog from '../components/StoreCountDialog.vue'
import ImportTaxDialog from '../components/ImportTaxDialog.vue'
import CopyProductDialog from '../components/CopyProductDialog.vue'
import type { ProductChannel, Product } from '../etypes'
import { formatImgUrl } from '@/utils/img'
const route = useRoute()
const router = useRouter()
const formRef = ref()
const tableRef = ref()

// 选中行
const selectedRows = ref<any[]>([])

// 全选状态
const isAllSelected = computed(() => {
  const selectableRows = tableData.value.data.filter((row: any) => row.IsFirstSpec && handleSelectable(row))
  return selectableRows.length > 0 && selectedRows.value.length === selectableRows.length
})

// 半选状态
const isIndeterminate = computed(() => {
  return selectedRows.value.length > 0 && !isAllSelected.value
})

// 获取商品组ID
const groupId = computed(() => {
  return route.query.groupID ? parseInt(route.query.groupID as string) : 0
})

// 搜索表单
const formData = ref({
  PageIndex: 1,
  PageSize: 10,
  OnSaleStatus: 0,
  ChannelID: -2,
  CategoryID: 0,
  ProductSource: 0,
  Status: null,
  Name: '',
  Code: '',
  SkuCode: '',
  GroupID: undefined,
  IsPCL: false,
  IsMall: false,
  MallID: store.getters.mallId,
  IsIncludeOffline: false,
  "sf": null,
  "sd": null,
  "ExcludePublic": false,
  "Floor": null,
  "DeliveryChannelType": 0,
  "ChannelSaleStatus": null,
  "OnlyLiveBroadcast": null,
  "ShopIDList": null
})

// 渠道列表
const channelList = ref<ProductChannel[]>([])
const jdChannelList = ref<ProductChannel[]>([])

// 状态选项
const statusOptions = [
  { label: '全部', value: null },
  { label: '正常', value: 1 },
  { label: '冻结', value: 0 },
  { label: '删除', value: -1 }
]

// 商品域数据
let productDomainData = ref<any>({
  Products: [],
  ProductSaleDescs: [],
  ProductChannelMapList: [],
  PhotoUrls: [],
  ProductExpands: []
})

// 表格数据
let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})

// 处理表格数据，展开规格信息
const processTableData = (domainData: any) => {
  const result: any[] = []
  const { Products, ProductSaleDescs, ProductChannelMapList, PhotoUrls } = domainData

  Products.forEach((product: any) => {
    // 从统一规格列表中筛选当前商品的规格
    const specs = ProductSaleDescs.filter((spec: any) => spec.ProductID === product.ID)

    // 从渠道映射列表中获取渠道信息
    const channelMaps = ProductChannelMapList.filter((map: any) => map.ProductID === product.ID)
    const channelName = channelMaps.length > 0 && channelMaps[0].ProductChannel
      ? channelMaps[0].ProductChannel.Name
      : product.ChannelName || ''

    // 获取商品图片
    const photo = PhotoUrls.find((p: any) => p.RID === product.ID)
    const photoUrl = photo ? formatImgUrl(photo.Url, 80, 80) : formatImgUrl(product.PhotoUrl, 80, 80) || ''

    // 判断是否为组商品
    const isGroupMallProduct = product.GroupID > 0 && product.MallID > 0

    if (specs.length > 0) {
      // 如果有规格，展开为多行
      specs.forEach((spec: any, index: number) => {
        const row = {
          ...product,
          ChannelName: channelName, // 使用从渠道映射中获取的渠道名称
          PhotoUrl: photoUrl, // 使用从PhotoUrls中获取的图片
          CurrentSpec: spec,
          IsFirstSpec: index === 0,
          SpecIndex: index,
          SpecCount: specs.length,
          CostPriceDesc: index === 0 ? getCostPriceDesc(product, specs, isGroupMallProduct) : null,
          PriceDesc: index === 0 ? getPriceDesc(product, specs, isGroupMallProduct) : null,
          MarketPriceDesc: index === 0 ? (product.MarketPrice === 0 ? '' : product.MarketPrice.toString()) : null
        }
        result.push(row)
      })
    } else {
      // 如果没有规格，创建一个默认规格行
      const row = {
        ...product,
        ChannelName: channelName,
        PhotoUrl: photoUrl,
        CurrentSpec: {
          ID: 0,
          StoreCount: product.StoreCount || 0,
          PropertyValueNames: '',
          Status: product.Status
        },
        IsFirstSpec: true,
        SpecIndex: 0,
        SpecCount: 1,
        CostPriceDesc: isGroupMallProduct ? '0' : (product.CostPrice?.toString() || '0'),
        PriceDesc: product.Price?.toString() || '0',
        MarketPriceDesc: product.MarketPrice === 0 ? '' : product.MarketPrice.toString()
      }
      result.push(row)
    }
  })

  return result
}

// 获取成本价描述（参考Products.cshtml逻辑）
const getCostPriceDesc = (product: any, specs: any[], isGroupMallProduct: boolean) => {
  if (isGroupMallProduct) {
    return '0'
  }
  // 使用第一个规格的成本价
  return specs[0]?.CostPrice?.toString() || product.CostPrice?.toString() || '0'
}

// 获取价格描述（参考Products.cshtml逻辑）
const getPriceDesc = (product: any, specs: any[], isGroupMallProduct: boolean) => {
  if (specs.length > 0) {
    // 如果有规格，显示第一个规格的价格（组商品显示总价）
    // 这里简化处理，直接使用规格价格
    return specs[0]?.Price?.toString() || product.Price?.toString() || '0'
  }
  // 如果没有规格，显示商品价格
  return product.Price?.toString() || '0'
}

// 格式化状态
const getStatusName = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '正常',
    0: '冻结',
    [-1]: '删除'
  }
  return statusMap[status] || '未知'
}

// 格式化上架状态
const getOnSaleStatusName = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '未上架',
    1: '已上架',
    3: '下架',
    4: '申请上架',
    5: '拒绝上架'
  }
  return statusMap[status] || '未知'
}

// 表格单元格合并方法
const handleSpanMethod = ({ row, column, rowIndex, columnIndex }: any) => {
  // 列索引映射：
  // 0: selection, 1: 图片, 2: 商品标题, 3: 商品编码, 
  // 4: 成本价, 5: 市场价, 6: 售价, 7: 库存, 
  // 8: 规格名称, 9: 所属渠道, 10: 创建时间, 
  // 11: 上架时间, 12: 下架时间, 13: 状态, 14: 上架状态, 15: 操作

  // 只合并第一行的单元格
  if (row.IsFirstSpec && row.SpecCount > 1) {
    // 需要合并的列索引（库存和规格名称不合并）
    const mergeColumns = [0, 1, 2, 3, 4, 5, 6, 9, 10, 11, 12, 13, 14, 15]
    if (mergeColumns.includes(columnIndex)) {
      return {
        rowspan: row.SpecCount,
        colspan: 1
      }
    }
  } else if (!row.IsFirstSpec && row.SpecCount > 1) {
    // 非第一行，隐藏合并的单元格
    const mergeColumns = [0, 1, 2, 3, 4, 5, 6, 9, 10, 11, 12, 13, 14, 15]
    if (mergeColumns.includes(columnIndex)) {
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

// 处理复选框是否可选
const handleSelectable = (row: any) => {
  // 参考Products.cshtml逻辑：只有非申请上架状态且非组商品才可选
  return row.OnSaleStatus !== 4 && (!row.GroupID || (row.GroupID > 0 && row.MallID === 0))
}

// 导入弹窗
const importDialogVisible = ref(false)

// 调整渠道价弹窗
const showChannelScale = ref(false)

// 导入项目商品弹窗
const showGroupImport = ref(false)

// 税率配置弹窗
const taxDialogVisible = ref(false)
const taxCurrentProductId = ref(0)
const taxCurrentData = ref<any>(null)

// 导入税率弹窗
const importTaxDialogVisible = ref(false)

// 编辑库存弹窗
const storeCountDialogVisible = ref(false)
const storeCountSpecID = ref(0)
const storeCountCurrent = ref(0)

// 复制商品弹窗
const copyDialogVisible = ref(false)
const copyProductId = ref(0)

// 格式化时间
const formatTime = (time: string, format: string = 'YYYY-MM-DD HH:mm:ss') => {
  if (!time) return ''
  return dayjs(time).format(format)
}

// 获取商品列表
const getProductListData = async () => {
  tableData.value.listLoading = true
  try {
    const result = await getProductListAPI(formData.value) as any
    if (result?.Code === 1) {
      productDomainData.value = {
        Products: result.Data?.Products || [],
        ProductSaleDescs: result.Data?.ProductSaleDescs || [],
        ProductChannelMapList: result.Data?.ProductChannelMapList || [],
        PhotoUrls: result.Data?.PhotoUrls || [],
        ProductExpands: result.Data?.ProductExpands || []
      }
      // 处理表格数据，展开规格信息
      tableData.value.data = processTableData(productDomainData.value)
      tableData.value.totalCount = result.Data?.ProductCount || 0
      // 清空选中
      selectedRows.value = []
      tableRef.value?.clearSelection()
    }
  } catch (error) {
    console.error('获取商品列表失败:', error)
    ElMessage.error('获取商品列表失败')
  } finally {
    tableData.value.listLoading = false
  }
}

// 获取渠道列表
const getChannelListData = async () => {
  try {
    const result = await getChannelListAPI(store.getters.mallId) as any
    if (result?.Code === 1) {
      channelList.value = result.Data?.ProductChannels || []
      // 筛选第三方渠道
      jdChannelList.value = channelList.value.filter(c =>
        c.SourceType !== 0 && c.SourceType !== 1
      )
    }
  } catch (error) {
    console.error('获取渠道列表失败:', error)
  }
}

// 调整渠道价
const handleChangePrice = () => {
  showChannelScale.value = true
}

// 查询
const handleSearch = () => {
  formData.value.PageIndex = 1
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getProductListData()
}

// 重置
const handleReset = () => {
  formRef.value.resetFields()
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getProductListData()
}

// 表格选中变化
const handleSelectionChange = (rows: any[]) => {
  // 仅保留 IsFirstSpec 的行（规格合并行，代表一个商品）
  selectedRows.value = rows.filter((row: any) => row.IsFirstSpec)
}

// 全选/取消全选
const handleSelectAll = (val: boolean) => {
  if (val) {
    tableRef.value?.clearSelection()
    tableData.value.data.forEach((row: any) => {
      if (row.IsFirstSpec && handleSelectable(row)) {
        tableRef.value?.toggleRowSelection(row, true)
      }
    })
  } else {
    tableRef.value?.clearSelection()
  }
}

// 批量上架
const handleBatchOnSale = async () => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请先选择商品')
    return
  }
  try {
    await ElMessageBox.confirm(`确认批量上架所选 ${selectedRows.value.length} 件商品吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const productIds = selectedRows.value.map((row: any) => row.ID)
    const result = await changeOnSaleStatusBatchAPI({
      ProductIDs: productIds,
      BatchOnSaleStatus: 1,
      MallID: store.getters.mallId,
      groupId: groupId.value
    }) as any
    // 旧接口成功返回空对象或 AlertMessage，新接口返回 { Code }
    if (result?.AlertMessage) {
      ElMessage.error(result.AlertMessage)
    } else if (result?.Code === 1 || (!result?.AlertMessage && !result?.Message)) {
      ElMessage.success('批量上架成功')
      tableRef.value?.clearSelection()
      getProductListData()
    } else {
      ElMessage.error(result?.Message || '批量上架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('批量上架失败:', error)
      ElMessage.error('批量上架失败')
    }
  }
}

// 批量下架
const handleBatchOffline = async () => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请先选择商品')
    return
  }
  try {
    await ElMessageBox.confirm(`确认批量下架所选 ${selectedRows.value.length} 件商品吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const productIds = selectedRows.value.map((row: any) => row.ID)
    const result = await changeOnSaleStatusBatchAPI({
      ProductIDs: productIds,
      BatchOnSaleStatus: 2,
      MallID: store.getters.mallId,
      groupId: groupId.value
    }) as any
    // 旧接口成功返回空对象或 AlertMessage，新接口返回 { Code }
    if (result?.AlertMessage) {
      ElMessage.error(result.AlertMessage)
    } else if (result?.Code === 1 || (!result?.AlertMessage && !result?.Message)) {
      ElMessage.success('批量下架成功')
      tableRef.value?.clearSelection()
      getProductListData()
    } else {
      ElMessage.error(result?.Message || '批量下架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('批量下架失败:', error)
      ElMessage.error('批量下架失败')
    }
  }
}

// 新增
const handleAdd = () => {
  router.push({ name: 'ShopProduct-Add', query: { ispcl: 1, pgtype: 'add' } })
}

// 商品组新增
const handleAddForGroup = () => {
  router.push({ name: 'PCL-ShopProduct-AddForGroup', query: { mgroupID: groupId.value } })
}

// 导入项目商品
const handleImportProjectProduct = () => {
  showGroupImport.value = true
}

// 导入渠道商品
const handleImport = () => {
  importDialogVisible.value = true
}

// 配置税率
const handleTaxConfig = (row: Product) => {
  const expand = productDomainData.value?.ProductExpands?.find((e: any) => e.ProductId === row.ID)
  taxCurrentProductId.value = row.ID
  taxCurrentData.value = expand ? {
    Tax: expand.Tax,
    VATTax: expand.VATTax,
    TaxCategoryCode: expand.TaxCategoryCode,
    BanTax: expand.BanTax
  } : null
  taxDialogVisible.value = true
}

// 导入税率弹框
const handleImportTaxDialog = () => {
  importTaxDialogVisible.value = true
}

// 修复规格异常
const handleFixSpec = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要修复规格异常吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const result = await fixProductSpecDataAPI(row.ID) as any

    if (result?.Code === 1) {
      ElMessage.success('修复规格异常成功')
      getProductListData()
    } else {
      ElMessage.error(result?.Message || '修复规格异常失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('修复规格异常失败:', error)
      ElMessage.error('修复规格异常失败')
    }
  }
}

// 导出Excel
const handleExport = async () => {
  const res:any = await exportProductAPI(formData.value) as Blob
  handlerExportCommon(res)

}

// 编辑
const handleEdit = (row: Product) => {
  router.push({ name: 'ShopProduct-Add', query: { id: row.ID, pgtype: 'edit', ispcl: 1 } })
}

// 查看
const handleView = (row: Product) => {
  router.push({ name: 'ShopProduct-Add', query: { id: row.ID, pgtype: 'view', ispcl: 1 } })
}

// 上架
const handleOnSale = async (row: Product) => {
  try {
    await ElMessageBox.confirm(`确定上架商品：${row.Name}？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const result = await changeOnSaleStatusAPI({
      id: row.ID,
      status: 1,
      shopID: 0,
      groupId: groupId.value
    }) as any

    // 旧接口返回 { success, err } 格式；新接口返回 { Code } 格式
    if (result?.success === true || result?.Code === 1) {
      ElMessage.success('上架成功')
      getProductListData()
    } else {
      ElMessage.error(result?.err || result?.Message || '上架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('上架失败:', error)
    }
  }
}

// 下架
const handleOffline = async (row: Product) => {
  try {
    await ElMessageBox.confirm(`确定下架商品：${row.Name}？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const result = await changeOnSaleStatusAPI({
      id: row.ID,
      status: 3,
      shopID: 0,
      groupId: groupId.value
    }) as any

    // 旧接口返回 { success, err } 格式；新接口返回 { Code } 格式
    if (result?.success === true || result?.Code === 1) {
      ElMessage.success('下架成功')
      getProductListData()
    } else {
      ElMessage.error(result?.err || result?.Message || '下架失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('下架失败:', error)
    }
  }
}

// 复制
const handleCopy = (row: Product) => {
  copyProductId.value = row.ID
  copyDialogVisible.value = true
}

// 状态改变（严格复现后端 ProductChangeStatus 逻辑）
// 1. 先调 GetEntity 获取完整商品对象
// 2. 修改 Status 字段
// 3. 调 UpdateOnSaleStatus 传入完整对象提交
const handleChangeStatus = async (row: Product, status: number) => {
  const statusMap: Record<number, string> = { 1: '正常', 0: '冻结', 3: '移除', [-1]: '删除' }
  const action = statusMap[status] || '修改'

  // 选择的状态与当前状态相同，直接提示
  if (row.Status === status) {
    ElMessage.warning(`当前商品状态已经是「${action}」，无需重复操作`)
    return
  }

  try {
    await ElMessageBox.confirm(`确定要将商品状态更改为「${action}」吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    // status === 3 为组商品移除，调用 removeFromGroupAPI
    if (status === 3) {
      const result = await removeFromGroupAPI({
        productID: row.ID,
        groupID: groupId.value,
        mallID: store.getters.mallId
      }) as any
      if (result?.success === true || result?.Code === 1) {
        ElMessage.success('移除成功')
        getProductListData()
      } else {
        ElMessage.error(result?.err || result?.Message || '移除失败')
      }
      return
    }

    // 第一步：获取完整商品实体（对应后端 ProductGetEntity_Get）
    const entityResult = await productGetEntityAPI({
      id: row.ID,
      mallid: store.getters.mallId
    }) as any
    if (!entityResult || entityResult?.AlertMessage) {
      ElMessage.error(entityResult?.AlertMessage || '获取商品信息失败')
      return
    }
    const productEntity = entityResult?.Data ?? entityResult

    // 第二步：修改 Status 字段
    productEntity.Status = status

    // 第三步：提交整个商品对象（对应后端 ProductUpdateEntity_Update）
    const result = await updateProductStatusAPI(productEntity) as any
    if (result?.success === true || result?.Code === 1) {
      ElMessage.success('状态修改成功')
      getProductListData()
    } else {
      ElMessage.error(result?.err || result?.Message || '状态修改失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('状态修改失败:', error)
      ElMessage.error('状态修改失败')
    }
  }
}

// 编辑库存
const handleEditStoreCount = (row: any) => {
  storeCountSpecID.value = row.CurrentSpec.ID
  storeCountCurrent.value = row.CurrentSpec.StoreCount
  storeCountDialogVisible.value = true
}

// 分页
const doPagination = (e: any) => {
  formData.value.PageIndex = e.page
  formData.value.PageSize = e.limit
  getProductListData()
}
// 初始化
onMounted(() => {
  getChannelListData()
  getProductListData()
})
</script>

<style scoped lang="scss">
.import-list {
  margin-top: 20px;
  max-height: 400px;
  overflow-y: auto;
}

.text-xs {
  font-size: 12px;
}

.text-gray-500 {
  color: #9ca3af;
}
</style>
