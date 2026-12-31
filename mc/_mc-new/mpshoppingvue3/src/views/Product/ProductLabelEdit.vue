<template>
  <div class="product-label-edit">
    <el-card>
      <!-- 关联标签 -->
      <el-divider content-position="left">关联标签</el-divider>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
        <el-form-item label="关联标签" prop="labelId">
          <el-select
            v-model="form.labelId"
            placeholder="请选择标签"
            :filterable="true"
            @change="handleLabelChange"
          >
            <el-option label="请选择标签" :value="0" />
            <el-option
              v-for="label in labelOptions"
              :key="label.value"
              :label="label.text"
              :value="label.value"
            />
          </el-select>
        </el-form-item>

        <!-- 标签图片 -->
        <el-form-item v-if="labelPhotos.length > 0" label="标签图标" prop="labelPhotoId">
          <div class="label-photos">
            <div
              v-for="photo in labelPhotos"
              :key="photo.id"
              :class="['photo-item', { active: form.labelPhotoId === photo.id }]"
              @click="handleSelectPhoto(photo.id)"
            >
              <el-image :src="photo.url" fit="cover" />
            </div>
          </div>
          <div v-if="labelPhotos.length === 0" class="no-photos">当前暂无可用标签，可联系商场添加</div>
        </el-form-item>

        <!-- 展示时间 -->
        <el-form-item label="展示时间" prop="dateRange">
          <el-date-picker
            v-model="form.dateRange"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            value-format="YYYY-MM-DD HH:mm:ss"
            :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]"
          />
        </el-form-item>

        <!-- 活动名称 -->
        <el-form-item label="活动名称" prop="name">
          <el-input
            v-model="form.name"
            placeholder="请输入活动名称，限20个字"
            maxlength="20"
            show-word-limit
          />
        </el-form-item>
      </el-form>

      <!-- 活动商品设置 -->
      <el-divider content-position="left">活动商品设置</el-divider>
      <el-alert
        title="最多选择200个商品，一个商品只能参加一个时间段里的一个活动"
        type="info"
        :closable="false"
        show-icon
        style="margin-bottom: 20px"
      />
      <el-button type="primary" :icon="Plus" @click="handleOpenProductDialog">添加商品</el-button>

      <!-- 商品列表 -->
      <el-table v-loading="loading" :data="selectedProducts" border stripe style="margin-top: 20px">
        <el-table-column label="商品图片" width="100">
          <template #default="{ row }">
            <el-image :src="row.photo" fit="cover" style="width: 80px; height: 80px" />
          </template>
        </el-table-column>
        <el-table-column prop="code" label="商品编码" width="150" />
        <el-table-column prop="name" label="商品名称" min-width="200" />
        <el-table-column prop="sumPrice" label="销售价(元)" width="120" />
        <el-table-column prop="storeCount" label="库存" width="100" />
        <el-table-column label="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
            <el-button plain size="small" type="danger" :icon="Delete" @click="handleDeleteProduct(row.id)">
              删除
            </el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>

      <!-- 操作按钮 -->
      <div class="form-footer">
        <el-button @click="handleCancel">取消</el-button>
        <el-button type="primary" :icon="Check" @click="handleSubmit">保存</el-button>
      </div>
    </el-card>

    <!-- 商品选择弹窗 -->
    <el-dialog
      v-model="productDialogVisible"
      title="选择商品"
      width="75%"
      :close-on-click-modal="false"
    >
      <!-- 搜索表单 -->
      <el-form :inline="true" :model="productSearchParams">
        <el-form-item>
          <el-input
            v-model="productSearchParams.keyword"
            placeholder="商品编码、商品名称"
            clearable
            @keydown.enter="handleSearchProducts"
          />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearchProducts">搜索</el-button>
        </el-form-item>
      </el-form>

      <!-- 商品表格 -->
      <el-table
        v-loading="productDialogLoading"
        :data="productList"
        border
        stripe
        @selection-change="handleProductSelectionChange"
      >
        <el-table-column type="selection" width="55" :selectable="isProductSelectable" />
        <el-table-column label="商品图片" width="100">
          <template #default="{ row }">
            <el-image :src="row.photo" fit="cover" style="width: 80px; height: 80px" />
          </template>
        </el-table-column>
        <el-table-column prop="code" label="商品编码" width="150" />
        <el-table-column prop="name" label="商品名称" min-width="200" />
        <el-table-column prop="sumPrice" label="销售价(元)" width="120" />
        <el-table-column prop="storeCount" label="库存" width="100" />
      </el-table>

      <!-- 分页 -->
      <el-pagination
        v-model:current-page="productSearchParams.pageIndex"
        v-model:page-size="productSearchParams.pageSize"
        :total="productTotal"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next"
        @size-change="handleSearchProducts"
        @current-change="handleSearchProducts"
        style="margin-top: 20px"
      />

      <template #footer>
        <el-button @click="productDialogVisible = false">关闭</el-button>
        <el-button type="primary" @click="handleConfirmProductSelection">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus, Search, Delete, Check } from '@element-plus/icons-vue'
import {
  LabelGetLabelsForSelectAPI,
  LabelGetLabelPhotosAPI,
  ProductGetProductForSelectDataAPI,
  ProductGetProductLabelActivityAPI,
  ProductSaveProductLabelActivityAPI
} from './api'
import store from '@/store'

const router = useRouter()
const route = useRoute()

// 表单引用
const formRef = ref()

// 表单数据
const form = reactive({
  id: 0,
  labelId: 0,
  labelPhotoId: 0,
  name: '',
  dateRange: [] as [string, string] | []
})

// 表单验证规则
const rules = {
  labelId: [{ required: true, message: '请选择标签', trigger: 'change' }],
  labelPhotoId: [{ required: true, message: '请选择标签图标', trigger: 'change' }],
  dateRange: [{ required: true, message: '请选择展示时间', trigger: 'change' }],
  name: [
    { required: true, message: '请输入活动名称', trigger: 'blur' },
    { min: 1, max: 20, message: '活动名称长度为1-20个字符', trigger: 'blur' }
  ]
}

// 数据状态
const loading = ref(false)
const labelOptions = ref<any[]>([])
const labelPhotos = ref<any[]>([])
const selectedProducts = ref<any[]>([])

// 商品选择弹窗
const productDialogVisible = ref(false)
const productDialogLoading = ref(false)
const productList = ref<any[]>([])
const productTotal = ref(0)
const selectedProductRows = ref<any[]>([])
const productSearchParams = reactive({
  pageIndex: 1,
  pageSize: 10,
  mallId: store.getters.mallId,
  shopId: store.getters.mallId,
  keyword: '',
  startTime: '',
  endTime: ''
})

// 获取标签选项
const loadLabelOptions = async () => {
  try {
    const res: any = await LabelGetLabelsForSelectAPI(store.getters.mallId)
    if (res.Code === 1) {
      labelOptions.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取标签列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取标签列表失败')
  }
}

// 获取标签图片
const loadLabelPhotos = async () => {
  if (form.labelId === 0) {
    labelPhotos.value = []
    return
  }
  try {
    const res: any = await LabelGetLabelPhotosAPI(store.getters.mallId, form.labelId)
    if (res.Code === 1) {
      labelPhotos.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取标签图片失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取标签图片失败')
  }
}

// 标签变化
const handleLabelChange = () => {
  form.labelPhotoId = 0
  loadLabelPhotos()
}

// 选择标签图片
const handleSelectPhoto = (photoId: number) => {
  form.labelPhotoId = photoId
}

// 打开商品选择弹窗
const handleOpenProductDialog = () => {
  productDialogVisible.value = true
  productSearchParams.pageIndex = 1
  productSearchParams.keyword = ''
  productSearchParams.startTime = form.dateRange[0] || ''
  productSearchParams.endTime = form.dateRange[1] || ''
  handleSearchProducts()
}

// 搜索商品
const handleSearchProducts = async () => {
  productDialogLoading.value = true
  try {
    const res: any = await ProductGetProductForSelectDataAPI(productSearchParams)
    if (res.Code === 1) {
      productList.value = res.Data2 || []
      productTotal.value = res.Data?.totalCount || 0
    } else {
      ElMessage.error(res.Message || '获取商品列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取商品列表失败')
  } finally {
    productDialogLoading.value = false
  }
}

// 商品是否可选
const isProductSelectable = (row: any) => {
  return !row.isSelected
}

// 商品选择变化
const handleProductSelectionChange = (selection: any[]) => {
  selectedProductRows.value = selection
}

// 确认商品选择
const handleConfirmProductSelection = () => {
  if (selectedProductRows.value.length === 0) {
    ElMessage.warning('请选择商品')
    return
  }

  const maxProducts = 200
  const totalProducts = selectedProducts.value.length + selectedProductRows.value.length
  if (totalProducts > maxProducts) {
    ElMessage.warning(`最多选择${maxProducts}个商品`)
    return
  }

  selectedProductRows.value.forEach((item) => {
    const exists = selectedProducts.value.find((p) => p.id === item.id)
    if (!exists) {
      selectedProducts.value.push({
        id: item.id,
        code: item.code,
        name: item.name,
        sumPrice: item.sumPrice,
        storeCount: item.storeCount,
        photo: item.photo
      })
    }
  })

  productDialogVisible.value = false
}

// 删除商品
const handleDeleteProduct = (productId: number) => {
  const index = selectedProducts.value.findIndex((p) => p.id === productId)
  if (index !== -1) {
    selectedProducts.value.splice(index, 1)
  }
}

// 提交表单
const handleSubmit = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid: boolean) => {
    if (!valid) return

    if (selectedProducts.value.length === 0) {
      ElMessage.warning('请选择商品')
      return
    }

    if (selectedProducts.value.length > 200) {
      ElMessage.warning('最多选择200个商品')
      return
    }

    const postData = {
      id: form.id,
      labelId: form.labelId,
      labelPhotoId: form.labelPhotoId,
      name: form.name,
      startTime: form.dateRange[0] || '',
      endTime: form.dateRange[1] || '',
      shopId: store.getters.mallId,
      itemIds: selectedProducts.value.map((p) => p.id)
    }

    try {
      const res: any = await ProductSaveProductLabelActivityAPI(postData)
      if (res.Code === 1) {
        ElMessage.success('保存成功')
        setTimeout(() => {
          router.push('/Product/ProductLabel')
        }, 1000)
      } else {
        ElMessage.error(res.Message || '保存失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '保存失败')
    }
  })
}

// 取消
const handleCancel = () => {
  router.go(-1)
}

// 获取活动详情
const loadActivityDetail = async () => {
  const id = route.query.id || route.params.id
  if (!id) return

  loading.value = true
  try {
    const res: any = await ProductGetProductLabelActivityAPI({
      id: Number(id),
      shopId: store.getters.mallId
    })
    if (res.Code === 1) {
      const data = res.Data.Activity
      form.id = data.id || 0
      form.labelId = data.labelId || 0
      form.labelPhotoId = data.labelPhotoId || 0
      form.name = data.name || ''
      form.dateRange = [data.startTime || '', data.endTime || '']
      selectedProducts.value = res.Data.ProductList || []
      await loadLabelPhotos()
    } else {
      ElMessage.error(res.Message || '获取活动详情失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取活动详情失败')
  } finally {
    loading.value = false
  }
}

// 初始化
onMounted(() => {
  loadLabelOptions()
  const id = route.query.id || route.params.id
  if (id) {
    loadActivityDetail()
  }
})
</script>

<style scoped lang="scss">
.product-label-edit {
  .label-photos {
    display: flex;
    flex-wrap: wrap;
    gap: 10px;

    .photo-item {
      width: 120px;
      height: 120px;
      border: 2px solid #e9e9e9;
      cursor: pointer;
      transition: all 0.3s;

      &:hover {
        border-color: #00adfe;
      }

      &.active {
        border-color: #00adfe;
        box-shadow: 0 0 10px rgba(0, 173, 254, 0.5);
      }

      .el-image {
        width: 100%;
        height: 100%;
      }
    }
  }

  .no-photos {
    color: #909399;
    font-size: 14px;
  }

  .form-footer {
    margin-top: 40px;
    text-align: center;
    padding-top: 20px;
    border-top: 1px solid #e5e5e5;

    .el-button {
      margin: 0 10px;
    }
  }

  .el-pagination {
    justify-content: flex-end;
  }
}
</style>