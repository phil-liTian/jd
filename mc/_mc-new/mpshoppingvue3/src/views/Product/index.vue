<template>
  <div class="product-list">
    <!-- 查询表单 -->
    <el-card class="search-card" shadow="never">
      <el-form :inline="true" :model="searchForm" class="search-form">
        <el-form-item label="商品标题：">
          <el-input v-model="searchForm.Name" placeholder="请输入商品标题" clearable />
        </el-form-item>
        <el-form-item label="商品编码：">
          <el-input v-model="searchForm.Code" placeholder="请输入商品编码" clearable />
        </el-form-item>
        <el-form-item label="商品Sku编码：">
          <el-input v-model="searchForm.SkuCode" placeholder="请输入商品Sku编码" clearable />
        </el-form-item>
        <el-form-item v-if="isDouYin" label="抖音上架状态：">
          <el-select v-model="searchForm.ChannelSaleStatus" placeholder="请选择抖音上架状态" clearable>
            <el-option label="全部" value="" />
            <el-option label="未同步" :value="0" />
            <el-option label="上架待审核" :value="1" />
            <el-option label="上架驳回" :value="2" />
            <el-option label="已上架" :value="3" />
            <el-option label="下架" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item v-else label="是否上架：">
          <el-select v-model="searchForm.OnSaleStatus" placeholder="请选择是否上架" clearable>
            <el-option label="全部" value="" />
            <el-option v-for="item in onSaleStatusOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="需要预约：">
          <el-select v-model="searchForm.IsNeedReservation" placeholder="请选择是否需要预约" clearable>
            <el-option label="全部" value="" />
            <el-option label="是" :value="true" />
            <el-option label="否" :value="false" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态：">
          <el-select v-model="searchForm.Status" placeholder="请选择状态" clearable>
            <el-option label="全部" value="" />
            <el-option v-for="item in statusOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item v-if="isDouYin" label="仅直播间：">
          <el-select v-model="searchForm.OnlyLiveBroadcast" placeholder="请选择仅直播间" clearable>
            <el-option label="全部" value="" />
            <el-option label="是" :value="true" />
            <el-option label="否" :value="false" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
          <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 操作按钮栏 -->
    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      <el-button :icon="Download" @click="handleExport">导出Excel</el-button>
      <el-button v-if="!isDouYin && isMallShop" :icon="Upload" @click="handleImportTax">导入商品税率</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <!-- 数据列表 -->
    <el-card class="table-card" shadow="never">
      <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="name" label="商品标题" align="center" min-width="200" />
        <el-table-column prop="code" label="商品编码" align="center" width="150" />
        <el-table-column prop="skuCode" label="商品Sku编码" align="center" width="150" />
        <el-table-column prop="price" label="价格" align="center" width="100" />
        <el-table-column prop="stock" label="库存" align="center" width="100" />
        <el-table-column label="状态" align="center" width="100">
          <template #default="{ row }">
            <el-tag :type="getStatusType(row.status)">
              {{ getStatusText(row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isDouYin" label="抖音上架状态" align="center" width="120">
          <template #default="{ row }">
            <el-tag :type="getDouYinStatusType(row.douyinStatus)">
              {{ getDouYinStatusText(row.douyinStatus) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isDouYin" label="仅直播间" align="center" width="100">
          <template #default="{ row }">
            {{ row.onlyLiveBroadcast ? '是' : '否' }}
          </template>
        </el-table-column>
        <el-table-column label="需要预约" align="center" width="100">
          <template #default="{ row }">
            {{ row.isNeedReservation ? '是' : '否' }}
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="创建时间" align="center" width="180">
          <template #default="{ row }">
            {{ formatTime(row.createTime) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" align="center" width="300" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button plain size="small" :icon="View" @click="handleView(row)"> 查看 </el-button>
              <el-button plain size="small" :icon="Edit" @click="handleEdit(row)"> 编辑 </el-button>
              <el-button plain size="small" :icon="Setting" @click="handleTaxConfig(row)"> 税率配置 </el-button>
              <el-button type="danger" plain size="small" :icon="Delete" @click="handleDelete(row)"> 删除 </el-button>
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
    </el-card>

    <!-- 税率配置弹窗 -->
    <el-dialog v-model="taxDialogVisible" title="税率配置" width="600px" @close="handleTaxDialogClose">
      <el-form ref="taxFormRef" :model="taxForm" label-width="120px">
        <el-form-item label="商品分类编码：">
          <el-input v-model="taxForm.TaxCategoryCode" placeholder="请输入商品分类编码" clearable />
        </el-form-item>
        <el-form-item label="商品编码：">
          <el-input v-model="taxForm.TaxProductCode" placeholder="请输入商品编码，不填则以商品SKU编码为准" clearable />
        </el-form-item>
        <el-form-item label="税率：">
          <el-input-number v-model="taxForm.Tax" :min="0" :max="100" :precision="2" />
          <span style="margin-left: 10px">%</span>
        </el-form-item>
        <el-form-item label="增值税税率：">
          <el-input-number v-model="taxForm.VATTax" :min="0" :max="100" :precision="2" />
          <span style="margin-left: 10px">%</span>
          <div style="color: #888; font-size: 12px; margin-top: 5px">线上增值税开票目前仅支持诺诺平台，其他平台仅支持线下开票</div>
        </el-form-item>
        <el-form-item label="本产品暂不支持开票：">
          <el-checkbox v-model="taxForm.BanTax">本产品暂不支持开票</el-checkbox>
          <div style="color: #888; font-size: 12px; margin-top: 5px">（遇特殊原因无法开票时请勾选）</div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="handleTaxDialogClose">取消</el-button>
        <el-button type="primary" @click="handleSaveTax">保存</el-button>
      </template>
    </el-dialog>

    <!-- 导入税率弹窗 -->
    <el-dialog v-model="importDialogVisible" title="批量导入商品税率" width="600px" @close="handleImportDialogClose">
      <div style="color: #888; font-size: 12px; margin-bottom: 10px">以导出商品excel为模板，在指定列上填写税率相关信息，导入即可</div>
      <el-upload ref="uploadRef" :auto-upload="false" :on-change="handleFileChange" :limit="1" accept=".xlsx,.xls">
        <el-button :icon="Upload">选择文件</el-button>
        <template #tip>
          <div class="el-upload__tip">只能上传 xlsx/xls 文件</div>
        </template>
      </el-upload>
      <template #footer>
        <el-button @click="handleImportDialogClose">取消</el-button>
        <el-button type="primary" :icon="Upload" @click="handleImportExcel">导入Excel</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox, type FormInstance, type UploadRawFile } from 'element-plus'
import { Search, Refresh, RefreshLeft, Edit, Download, Delete, View, Plus, Setting, Upload } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import * as API from './api'
import type { SearchForm, ProductItem, TaxForm } from './etypes'
import router from '@/router'

// 判断是否为抖音商品
const isDouYin = computed(() => {
  const deliveryChannelType = store.getters.mallConfig?.DeliveryChannelType
  return deliveryChannelType === 3 || deliveryChannelType === 'TiktokApplet'
})

// 判断是否为商场门店
const isMallShop = computed(() => {
  return store.getters.mallConfig?.IsMallShop || false
})

// 上架状态选项
const onSaleStatusOptions = ref([
  { label: '上架', value: 1 },
  { label: '下架', value: 0 },
])

// 状态选项
const statusOptions = ref([
  { label: '上架', value: 1 },
  { label: '下架', value: 0 },
])

// 查询表单
const searchForm = reactive<SearchForm>({
  name: '',
  code: '',
  skuCode: '',
  status: undefined,
  isNeedReservation: undefined,
  channelSaleStatus: undefined,
  onSaleStatus: undefined,
  onlyLiveBroadcast: undefined,
  mallId: store.getters.mallId,
  shopId: store.getters.groupId,
  groupId: store.getters.groupId,
  pageIndex: 1,
  pageSize: 10,
})

// 列表数据
const loading = ref(false)
const tableData = ref<ProductItem[]>([])
const pagination = reactive({
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0,
})

// 税率配置弹窗
const taxDialogVisible = ref(false)
const taxFormRef = ref<FormInstance>()
const taxForm = reactive<TaxForm>({
  ProductId: 0,
  ShopId: store.getters.groupId,
  TaxCategoryCode: '',
  TaxProductCode: '',
  Tax: 0,
  VATTax: 0,
  BanTax: false,
})

// 导入税率弹窗
const importDialogVisible = ref(false)
const uploadRef = ref()
const selectedFile = ref<UploadRawFile | null>(null)

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取状态类型
const getStatusType = (status: number) => {
  return status === 1 ? 'success' : 'info'
}

// 获取状态文本
const getStatusText = (status: number) => {
  return status === 1 ? '上架' : '下架'
}

// 获取抖音状态类型
const getDouYinStatusType = (status?: number) => {
  const typeMap: Record<number, any> = {
    0: 'info',
    1: 'warning',
    2: 'danger',
    3: 'success',
    4: 'info',
  }
  return typeMap[status || 0] || 'info'
}

// 获取抖音状态文本
const getDouYinStatusText = (status?: number) => {
  const textMap: Record<number, string> = {
    0: '未同步',
    1: '上架待审核',
    2: '上架驳回',
    3: '已上架',
    4: '下架',
  }
  return textMap[status || 0] || ''
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      MallID: store.getters.mallId,
      ShopID: store.getters.groupId,
      GroupID: store.getters.groupId,
      PageIndex: pagination.PageIndex,
      PageSize: pagination.PageSize,
    }
    const res: any = await API.ProductShopProductListAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data.Data || []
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

// 查询
const handleSearch = () => {
  pagination.PageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  searchForm.Name = ''
  searchForm.Code = ''
  searchForm.SkuCode = ''
  searchForm.Status = undefined
  searchForm.IsNeedReservation = undefined
  searchForm.ChannelSaleStatus = undefined
  searchForm.OnSaleStatus = undefined
  searchForm.OnlyLiveBroadcast = undefined
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 导出 Excel
const handleExport = async () => {
  try {
    const params = {
      ...searchForm,
      MallID: store.getters.mallId,
      ShopID: store.getters.groupId,
      GroupID: store.getters.groupId,
    }
    const res: any = await API.ProductShopExportAPI(params)
    if (res.Code === 1) {
      ElMessage.success('导出成功')
      const blob = new Blob([res], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
      const url = window.URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `商品列表_${dayjs().format('YYYYMMDDHHmmss')}.xlsx`
      link.click()
      window.URL.revokeObjectURL(url)
    } else {
      ElMessage.error(res.Message || '导出失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '导出失败')
  }
}

// 新增
const handleAdd = () => {
  if (isDouYin.value) {
    router.push({
      name: 'ShopProduct-Add',
      query: { shopID: store.getters.groupId,mallId:store.getters.mallId,formtype:'douyin' },
    })
  } else {
    router.push({
      name: 'ShopProduct-Add',
      query: { shopID: store.getters.groupId,mallId:store.getters.mallId },
    })
  }
}

// 查看
const handleView = (row: ProductItem) => {
  router.push({
    name: 'ShopProduct-Detail',
    query: { id: row.id,mallId:store.getters.mallId,shopId:store.getters.shopId },
  })
}

// 编辑
const handleEdit = (row: ProductItem) => {
  router.push({
      name: 'ShopProduct-Add',
      query: { id: row.ID,mallId:store.getters.mallId,shopId:store.getters.shopId,fromtype:isDouYin.value? 'douyin':''},
    })
  // if (isDouYin.value) {
  //   router.push({
  //     name: 'ShopProduct-EditForDY',
  //     query: { id: row.ID },
  //   })
  // } else {
  //   router.push({
  //     name: 'ShopProduct-Add',
  //     query: { id: row.ID },
  //   })
  // }
}

// 删除
const handleDelete = async (row: ProductItem) => {
  try {
    await ElMessageBox.confirm('确定要删除该商品吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const res: any = await API.ProductDeleteAPI(row.ID, store.getters.mallId)
    if (res.Code === 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

// 税率配置
const handleTaxConfig = (row: ProductItem) => {
  taxForm.ProductId = row.ID
  taxForm.ShopId = row.ShopID
  taxForm.TaxCategoryCode = ''
  taxForm.TaxProductCode = ''
  taxForm.Tax = 0
  taxForm.VATTax = 0
  taxForm.BanTax = false
  taxDialogVisible.value = true
}

// 关闭税率配置弹窗
const handleTaxDialogClose = () => {
  taxDialogVisible.value = false
  taxForm.ProductId = 0
  taxForm.TaxCategoryCode = ''
  taxForm.TaxProductCode = ''
  taxForm.Tax = 0
  taxForm.VATTax = 0
  taxForm.BanTax = false
}

// 保存税率配置
const handleSaveTax = async () => {
  try {
    const res: any = await API.ProductSaveTaxAPI(taxForm)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      handleTaxDialogClose()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

// 导入商品税率
const handleImportTax = () => {
  selectedFile.value = null
  importDialogVisible.value = true
}

// 文件选择
const handleFileChange = (file: UploadRawFile) => {
  selectedFile.value = file
}

// 关闭导入弹窗
const handleImportDialogClose = () => {
  importDialogVisible.value = false
  selectedFile.value = null
}

// 导入 Excel
const handleImportExcel = async () => {
  if (!selectedFile.value) {
    ElMessage.warning('请选择文件')
    return
  }

  const formData = new FormData()
  formData.append('file', selectedFile.value)

  try {
    const res: any = await API.ProductImportTaxAPI(formData)
    if (res.Code === 1) {
      ElMessage.success('导入成功')
      handleImportDialogClose()
      getList()
    } else {
      ElMessage.error(res.Message || '导入失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '导入失败')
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

onMounted(() => {
  getList()
})
</script>

<style scoped>
.product-list {
  padding: 20px;
}

.search-card {
  margin-bottom: 20px;
}

.search-form {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.action-bar {
  margin-bottom: 20px;
  display: flex;
  gap: 10px;
}

.table-card {
  margin-bottom: 20px;
}

.el-pagination {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}
</style>
