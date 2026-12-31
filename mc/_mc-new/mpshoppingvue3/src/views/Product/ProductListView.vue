<template>
  <div class="product-list-view">
    <!-- 批量操作栏 -->
    <div class="batch-actions">
      <el-checkbox v-model="selectAll" @change="handleSelectAll">全选</el-checkbox>
      <el-button icon="Top" type="primary" size="small" @click="handleBatchOnSale(1)">批量上架</el-button>
      <el-button icon="Bottom" type="danger" size="small" @click="handleBatchOnSale(2)">批量下架</el-button>
    </div>

    <!-- 数据列表 -->
    <el-table
      v-loading="loading"
      :data="flattenedData"
      border
      stripe
      style="width: 100%"
      :span-method="objectSpanMethod"
      :row-key="getRowKey"
    >
      <el-table-column type="selection" width="55" :selectable="checkSelectable" align="center" />
      <el-table-column label="图片" width="100" align="center">
        <template #default="{ row }">
          <el-image
            v-if="row.isProduct"
            :src="row.ImageUrl"
            :preview-src-list="[row.ImageUrl]"
            fit="cover"
            style="width: 80px; height: 80px;"
          />
        </template>
      </el-table-column>
      <el-table-column prop="Name" label="商品标题" min-width="200" align="center" show-overflow-tooltip />
      <el-table-column prop="Code" label="商品编码" width="150" align="center" />
      <el-table-column label="商品库" width="100" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct">自建</span>
        </template>
      </el-table-column>
      <el-table-column prop="MarketPrice" label="市场价" width="100" align="center" />
      <el-table-column prop="Price" label="售价" width="120" align="center" />
      <el-table-column label="库存" width="100" align="center">
        <template #default="{ row }">
          <el-link
            v-if="row.isProduct || checkPermission('ProductEdit')"
            :underline="false"
            @click="handleUpdateStock(row)"
          >
            {{ row.StoreCount }}
          </el-link>
          <span v-else>{{ row.StoreCount }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="SpecName" label="规格名称" width="120" align="center" />
      <el-table-column prop="SaleCount" label="销售数量" width="100" align="center" />
      <el-table-column prop="Remark1" label="备用字段1" width="120" align="center" />
      <el-table-column prop="Rank" label="排序" width="100" align="center" sortable />
      <el-table-column prop="CreateTime" label="创建时间" width="180" align="center" />
      <el-table-column label="上架时间" width="180" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct && row.OnSaleStatus === 1">{{ formatTime(row.OnSaleTime) }}</span>
          <span v-else-if="row.isProduct && row.OnSaleStatus === 2">{{ formatTime(row.OnSaleTime) }}</span>
        </template>
      </el-table-column>
      <el-table-column label="下架时间" width="180" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct && row.OnSaleStatus === 0">{{ formatTime(row.OnSaleTime) }}</span>
          <span v-else-if="row.isProduct && row.OnSaleStatus === 3">{{ formatTime(row.OnSaleTime) }}</span>
        </template>
      </el-table-column>
      <el-table-column v-if="isDouYin" label="抖音上架状态" width="130" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct">{{ getDouYinStatusText(row.DouYinStatus) }}</span>
        </template>
      </el-table-column>
      <el-table-column v-if="isDouYin" label="仅直播间" width="100" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct">{{ row.OnlyLiveBroadcast ? '是' : '否' }}</span>
        </template>
      </el-table-column>
      <el-table-column v-if="isDouYin" label="抖音商品ID" width="150" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct">{{ row.ThirdProductID || '' }}</span>
        </template>
      </el-table-column>
      <el-table-column v-if="!isDouYin" label="状态" width="100" align="center">
        <template #default="{ row }">
          <el-dropdown v-if="row.isProduct" trigger="click">
            <el-button type="primary" size="small">
              {{ getStatusText(row.Status) }}
            </el-button>
            <template #dropdown>
              <el-dropdown-item @click="handleChangeStatus(row.ID, 1)">正常</el-dropdown-item>
              <el-dropdown-item @click="handleChangeStatus(row.ID, 2)">冻结</el-dropdown-item>
              <el-dropdown-item @click="handleChangeStatus(row.ID, -1)">删除</el-dropdown-item>
            </template>
          </el-dropdown>
        </template>
      </el-table-column>
      <el-table-column v-if="!isDouYin" label="上架状态" width="120" align="center">
        <template #default="{ row }">
          <span v-if="row.isProduct">
            {{ getOnSaleStatusText(row.OnSaleStatus) }}
            <el-link
              v-if="row.OnSaleStatus === 3 && row.RejectReason"
              type="danger"
              :underline="false"
              @click="handleShowRejectReason(row.RejectReason)"
            >
              查看驳回原因
            </el-link>
          </span>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="400" align="center" fixed="right">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
          <el-space v-if="row.isProduct">
            <el-button
              v-if="checkPermission('ProductEdit') && row.OnSaleStatus !== 1"
              type="primary"
              plain
              size="small"
              :icon="Edit"
              @click="handleEdit(row)"
            >
              编辑
            </el-button>
            <el-button icon="Top"
              v-if="checkPermission('ProductPublish') && row.OnSaleStatus === 1"
              type="warning"
              plain
              size="small"
              @click="handleCancelOnSale(row)"
            >
              撤回上架申请
            </el-button>
            <el-button icon="Top"
              v-if="checkPermission('ProductPublish') && row.OnSaleStatus === 0"
              type="success"
              plain
              size="small"
              @click="handleApplyOnSale(row)"
            >
              申请上架
            </el-button>
            <el-button icon="Top"
              v-if="checkPermission('ProductPublish') && row.OnSaleStatus === 3"
              type="success"
              plain
              size="small"
              @click="handleOnSale(row)"
            >
              上架
            </el-button>
            <el-button icon="Top"
              v-if="checkPermission('ProductPublish') && row.OnSaleStatus === 0"
              type="success"
              plain
              size="small"
              @click="handleOnSale(row)"
            >
              上架
            </el-button>
            <el-button icon="Top"
              v-if="checkPermission('ProductPublish') && row.OnSaleStatus === 2"
              type="success"
              plain
              size="small"
              @click="handleOnSale(row)"
            >
              上架
            </el-button>
            <el-button icon="Bottom"
              v-if="checkPermission('ProductPublish') && row.OnSaleStatus === 0"
              type="warning"
              plain
              size="small"
              @click="handleOffSale(row)"
            >
              下架
            </el-button>
            <el-button
              plain
              size="small"
              :icon="CopyDocument"
              @click="handleCopyProduct(row)"
            >
              复制商品
            </el-button>
            <el-button
              plain
              size="small"
              :icon="View"
              @click="handleView(row)"
            >
              查看
            </el-button>
          </el-space>
          </el-space>
        </template>
      </el-table-column>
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
    />

    <!-- 商品二维码弹窗 -->
    <el-dialog
      v-model="qrcodeDialogVisible"
      title="商品二维码"
      width="400px"
      @close="handleQrcodeDialogClose"
    >
      <div style="text-align: center; padding: 20px;">
        <el-image :src="qrcodeUrl" alt="商品二维码" style="max-width: 100%;" />
      </div>
    </el-dialog>

    <!-- 商品复制弹窗 -->
    <el-dialog
      v-model="copyDialogVisible"
      title="商品复制"
      width="500px"
      @close="handleCopyDialogClose"
    >
      <el-form label-width="150px">
        <el-form-item label="复制到：">
          <el-radio-group v-model="copyForm.copyType">
            <el-radio :value="2">复制到抖音商品列表</el-radio>
            <el-radio :value="1">复制到本商品列表</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="handleCopyDialogClose">取消</el-button>
        <el-button type="primary" @click="handleCopyConfirm">确定</el-button>
      </template>
    </el-dialog>

    <!-- 驳回原因弹窗 -->
    <el-dialog
      v-model="rejectDialogVisible"
      title="驳回原因"
      width="500px"
      @close="handleRejectDialogClose"
    >
      <div style="padding: 20px;">{{ rejectReason }}</div>
      <template #footer>
        <el-button type="primary" @click="handleRejectDialogClose">关闭</el-button>
      </template>
    </el-dialog>

    <!-- 库存更新弹窗 -->
    <el-dialog
      v-model="stockDialogVisible"
      title="更新库存"
      width="400px"
      @close="handleStockDialogClose"
    >
      <el-form label-width="100px">
        <el-form-item label="当前库存：">
          <el-input-number v-model="stockForm.currentStock" :min="0" disabled />
        </el-form-item>
        <el-form-item label="新库存：">
          <el-input-number v-model="stockForm.newStock" :min="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="handleStockDialogClose">取消</el-button>
        <el-button type="primary" @click="handleUpdateStockConfirm">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Edit, View, CopyDocument } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import * as API from './api'
import type { ProductItem, ProductSpec } from './etypes'

interface Props {
  isDouYin?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  isDouYin: false
})

// 判断是否为抖音商品
const isDouYin = computed(() => props.isDouYin)

// 列表数据
const loading = ref(false)
const products = ref<ProductItem[]>([])
const specs = ref<ProductSpec[]>([])
const pagination = reactive({
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0
})

// 选择相关
const selectAll = ref(false)
const selectedIds = ref<number[]>([])

// 二维码弹窗
const qrcodeDialogVisible = ref(false)
const qrcodeUrl = ref('')

// 商品复制弹窗
const copyDialogVisible = ref(false)
const copyForm = reactive({
  productId: 0,
  shopId: store.getters.groupId,
  copyType: 1
})

// 驳回原因弹窗
const rejectDialogVisible = ref(false)
const rejectReason = ref('')

// 库存更新弹窗
const stockDialogVisible = ref(false)
const stockForm = reactive({
  specId: 0,
  currentStock: 0,
  newStock: 0
})

// 扁平化数据（用于表格显示）
const flattenedData = computed(() => {
  const result: any[] = []
  products.value.forEach(product => {
    const productSpecs = specs.value.filter(s => s.ProductID === product.ID)
    if (productSpecs.length === 0) {
      result.push({
        ...product,
        isProduct: true,
        specId: null
      })
    } else {
      productSpecs.forEach((spec, index) => {
        result.push({
          ...product,
          ...spec,
          isProduct: index === 0,
          specId: index === 0 ? null : spec.ID
        })
      })
    }
  })
  return result
})

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取行唯一标识
const getRowKey = (row: any) => {
  return row.isProduct ? `product_${row.ID}` : `spec_${row.specId}`
}

// 表格合并单元格
const objectSpanMethod = ({ row, column, rowIndex, columnIndex }: any) => {
  if (row.isProduct) {
    const productSpecs = specs.value.filter(s => s.ProductID === row.ID)
    if (productSpecs.length > 1) {
      return {
        rowspan: productSpecs.length,
        colspan: 1
      }
    }
  }
  return {
    rowspan: 1,
    colspan: 1
  }
}

// 检查是否可选择
const checkSelectable = (row: any) => {
  return row.isProduct && row.OnSaleStatus !== 1
}

// 获取状态文本
const getStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '正常',
    2: '冻结',
    '-1': '删除'
  }
  return statusMap[status] || '未知'
}

// 获取上架状态文本
const getOnSaleStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '下架',
    1: '申请上架',
    2: '上架',
    3: '驳回上架'
  }
  return statusMap[status] || '未知'
}

// 获取抖音状态文本
const getDouYinStatusText = (status?: number) => {
  const statusMap: Record<number, string> = {
    0: '未同步',
    1: '上架待审核',
    2: '上架驳回',
    3: '已上架',
    4: '下架'
  }
  return statusMap[status || 0] || '未知'
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      MallID: store.getters.mallId,
      ShopID: store.getters.groupId,
      GroupID: store.getters.groupId,
      PageIndex: pagination.PageIndex,
      PageSize: pagination.PageSize
    }
    const res: any = await API.ProductShopProductListAPI(params)
    if (res.Code === 1) {
      products.value = res.Data.Data || []
      specs.value = res.Data.Specs || []
      pagination.TotalCount = res.Data.TotalCount || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 全选
const handleSelectAll = (checked: boolean) => {
  selectedIds.value = checked
    ? products.value.filter(p => p.OnSaleStatus !== 1).map(p => p.ID)
    : []
}

// 批量上架/下架
const handleBatchOnSale = async (status: number) => {
  if (selectedIds.value.length === 0) {
    ElMessage.warning('请选择商品')
    return
  }

  try {
    await ElMessageBox.confirm(
      status === 1 ? '确定要批量上架吗？' : '确定要批量下架吗？',
      '提示',
      {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )

    const res: any = await API.ProductBatchChangeOnSaleStatusAPI({
      ids: selectedIds.value,
      status,
      ShopID: store.getters.groupId
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      selectedIds.value = []
      selectAll.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '操作失败')
    }
  }
}

// 编辑
const handleEdit = (row: any) => {
  if (isDouYin.value) {
    window.open(`/ShopProduct/UpdateForDY?id=${row.ID}&shopID=${row.ShopID}`, '_blank')
  } else {
    window.open(`/ShopProduct/Update?id=${row.ID}&shopID=${row.ShopID}`, '_blank')
  }
}

// 查看
const handleView = (row: any) => {
  if (isDouYin.value) {
    window.open(`/MallProduct/ShowForDY?id=${row.ID}&shopID=${row.ShopID}`, '_blank')
  } else {
    window.open(`/MallProduct/NewShow?id=${row.ID}&shopID=${row.ShopID}`, '_blank')
  }
}

// 复制商品
const handleCopyProduct = (row: any) => {
  copyForm.productId = row.ID
  copyForm.shopId = row.ShopID
  copyForm.copyType = 1
  copyDialogVisible.value = true
}

// 复制确认
const handleCopyConfirm = async () => {
  try {
    const res: any = await API.ProductCopyProductAPI({
      productId: copyForm.productId,
      shopId: copyForm.shopId,
      copyType: copyForm.copyType
    })

    if (res.Code === 1) {
      ElMessage.success('复制成功')
      handleCopyDialogClose()
      getList()
    } else {
      ElMessage.error(res.Message || '复制失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '复制失败')
  }
}

// 关闭复制弹窗
const handleCopyDialogClose = () => {
  copyDialogVisible.value = false
  copyForm.productId = 0
  copyForm.shopId = store.getters.groupId
  copyForm.copyType = 1
}

// 显示驳回原因
const handleShowRejectReason = (reason: string) => {
  rejectReason.value = reason
  rejectDialogVisible.value = true
}

// 关闭驳回原因弹窗
const handleRejectDialogClose = () => {
  rejectDialogVisible.value = false
  rejectReason.value = ''
}

// 更新库存
const handleUpdateStock = (row: any) => {
  stockForm.specId = row.ID
  stockForm.currentStock = row.StoreCount
  stockForm.newStock = row.StoreCount
  stockDialogVisible.value = true
}

// 确认更新库存
const handleUpdateStockConfirm = async () => {
  try {
    const res: any = await API.ProductUpdateStockAPI({
      specId: stockForm.specId,
      stock: stockForm.newStock
    })

    if (res.Code === 1) {
      ElMessage.success('更新成功')
      handleStockDialogClose()
      getList()
    } else {
      ElMessage.error(res.Message || '更新失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '更新失败')
  }
}

// 关闭库存弹窗
const handleStockDialogClose = () => {
  stockDialogVisible.value = false
  stockForm.specId = 0
  stockForm.currentStock = 0
  stockForm.newStock = 0
}

// 改变状态
const handleChangeStatus = async (id: number, status: number) => {
  try {
    await ElMessageBox.confirm('确定要改变状态吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res: any = await API.ProductChangeStatusAPI({
      id,
      status,
      ShopID: store.getters.groupId
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '操作失败')
    }
  }
}

// 申请上架
const handleApplyOnSale = async (row: any) => {
  try {
    const res: any = await API.ProductApplyOnSaleAPI({
      productId: row.ID,
      ShopID: store.getters.groupId
    })

    if (res.Code === 1) {
      ElMessage.success('申请成功')
      getList()
    } else {
      ElMessage.error(res.Message || '申请失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '申请失败')
  }
}

// 撤回上架申请
const handleCancelOnSale = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要撤回上架申请吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res: any = await API.ProductCancelOnSaleAPI({
      productId: row.ID,
      ShopID: store.getters.groupId
    })

    if (res.Code === 1) {
      ElMessage.success('撤回成功')
      getList()
    } else {
      ElMessage.error(res.Message || '撤回失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '撤回失败')
    }
  }
}

// 上架
const handleOnSale = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要上架吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res: any = await API.ProductChangeOnSaleStatusAPI({
      productId: row.ID,
      status: 2,
      ShopID: store.getters.groupId
    })

    if (res.Code === 1) {
      ElMessage.success('上架成功')
      getList()
    } else {
      ElMessage.error(res.Message || '上架失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '上架失败')
    }
  }
}

// 下架
const handleOffSale = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要下架吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res: any = await API.ProductChangeOnSaleStatusAPI({
      productId: row.ID,
      status: 0,
      ShopID: store.getters.groupId
    })

    if (res.Code === 1) {
      ElMessage.success('下架成功')
      getList()
    } else {
      ElMessage.error(res.Message || '下架失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '下架失败')
    }
  }
}

// 显示二维码
const handleShowQrcode = (row: any) => {
  qrcodeUrl.value = `/api/shopping/Product/Qrcode?id=${row.ID}`
  qrcodeDialogVisible.value = true
}

// 关闭二维码弹窗
const handleQrcodeDialogClose = () => {
  qrcodeDialogVisible.value = false
  qrcodeUrl.value = ''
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

// 权限检查
const checkPermission = (permissionKey: string) => {
  return (window as any).checkPermission?.(permissionKey) || true
}

// 监听 isDouYin 变化
watch(() => props.isDouYin, () => {
  getList()
}, { immediate: true })
</script>

<style scoped>
.product-list-view {
  padding: 20px;
}

.batch-actions {
  margin-bottom: 20px;
  padding: 15px;
  background: #f5f7fa;
  border-radius: 4px;
  display: flex;
  align-items: center;
  gap: 15px;
}

.el-pagination {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}
