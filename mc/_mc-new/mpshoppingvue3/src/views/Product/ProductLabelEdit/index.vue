<template>
  <el-card  >
    <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
      <!-- 关联标签 -->
      <h3>关联标签</h3>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="关联标签" prop="LabelId">
            <el-select v-model="form.LabelId" placeholder="请选择标签" filterable @change="handleLabelChange">
              <el-option label="请选择标签" :value="0" />
              <el-option v-for="item in labelOptions" :key="item.Value" :label="item.Text" :value="item.Value" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 无标签图片提示 -->
      <el-row v-if="form.LabelId > 0 && labelPhotos.length === 0" :gutter="20">
        <el-col :span="8">
          <el-form-item label=" ">
            <el-alert type="error" :closable="false" title="当前暂无可用标签，可联系商家添加" show-icon />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 标签图片展示 -->
      <el-row v-if="labelPhotos.length > 0" :gutter="20">
        <el-col :span="24">
          <el-form-item label="标签图片">
            <div class="label-photo-list">
              <div v-for="photo in labelPhotos" :key="photo.uid" class="label-photo-item"
                @click="handleSelectPhoto(photo)">
                <el-image :src="photo.url" fit="contain" class="label-photo-img" />
                <div v-if="form.labelPhotoId === photo.uid" class="label-photo-check">
                  <el-icon color="#fff" size="16">
                    <Check />
                  </el-icon>
                </div>
              </div>
            </div>
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 图片预览弹窗 -->
      <el-dialog v-model="previewVisible" title="图片预览" width="800px">
        <el-image :src="previewImage" style="width: 100%; height: auto" />
      </el-dialog>

      <!-- 展示时间 -->
      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="展示时间" prop="TimeRange">
            <el-date-picker v-model="timeRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" format="YYYY-MM-DD HH:mm:ss" value-format="YYYY-MM-DD HH:mm:ss" />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 活动名称 -->
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="活动名称" prop="Name">
            <el-input v-model="form.Name" placeholder="请输入活动名称,限20个字" maxlength="20" show-word-limit />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 活动商品设置 -->
      <h3>活动商品设置</h3>
      <el-alert type="info" :closable="false" style="margin-bottom: 20px">
        最多选择200个商品,一个商品只能参加一个时间段里的一个活动。
      </el-alert>
      <el-form-item>
        <el-button type="primary" :icon="Plus" @click="handleOpenProductSelect">添加商品</el-button>
      </el-form-item>

      <!-- 已选商品列表 -->
      <el-table :data="selectedProducts" border stripe style="width: 100%">
        <el-table-column label="商品图片" align="center" width="120">
          <template #default="{ row }">
            <el-image :src="row.Photo" fit="contain" style="width: 80px; height: 80px" />
          </template>
        </el-table-column>
        <el-table-column prop="Code" label="商品编码" align="center" width="150" />
        <el-table-column prop="Name" label="商品名称" align="center" min-width="200" show-overflow-tooltip />
        <el-table-column prop="SumPrice" label="销售价(元)" align="center" width="120" />
        <el-table-column prop="StoreCount" label="库存" align="center" width="100" />
        <el-table-column label="操作" align="center" width="100" fixed="right">
          <template #default="{ row, $index }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="danger" link :icon="Delete" @click="handleRemoveProduct($index)">删除</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>

      <!-- 保存按钮 -->
      <el-form-item style="margin-top: 30px">
        <el-button type="primary" @click="handleSubmit" :loading="loading">保存</el-button>
        <el-button @click="handleBack">返回</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 商品选择弹窗 -->
  <SelectProductDialog v-model:show="selectDialogVisible" :exclude-product-ids="selectedProductIds"
    @confirm="handleProductSelect" />
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, Delete, Check } from '@element-plus/icons-vue'
import { useRoute, useRouter } from 'vue-router'
import store from '@/store'
import * as API from './api'
import type { ProductLabelEditForm, SelectedProduct, LabelItem } from './etypes'
import SelectProductDialog from './components/SelectProductDialog.vue'
import { formatImgUrl } from '@/utils/img'

const route = useRoute()
const router = useRouter()

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId)
const groupId = computed(() => store.getters.groupId)

const formRef = ref<FormInstance>()
const loading = ref(false)
const selectDialogVisible = ref(false)

// 表单数据
const form = ref<ProductLabelEditForm>({
  Name: '',
  LabelId: 0,
  StartTime: '',
  EndTime: '',
  // Status: 1,
  MallID: mallId.value,
  ShopID: shopId.value,
  itemIds: [],
  labelPhotoId: 0,
})

// 时间范围
const timeRange = ref<[string, string] | null>(null)

// 标签选项
const labelOptions = ref<LabelItem[]>([])

// 已选标签的图片列表
const labelPhotos = ref<any[]>([])

// 图片预览
const previewVisible = ref(false)
const previewImage = ref('')

// 已选商品
const selectedProducts = ref<SelectedProduct[]>([])

// 已选商品ID列表
const selectedProductIds = computed(() => selectedProducts.value.map(item => item.Id))

// 表单验证规则
const rules: FormRules = {
  LabelId: [{ required: true, message: '请选择关联标签', trigger: 'change' }],
  Name: [{ required: true, message: '请输入活动名称', trigger: 'blur' }],
}

// 监听时间范围变化
const handleTimeRangeChange = () => {
  if (timeRange.value) {
    form.value.StartTime = timeRange.value[0]
    form.value.EndTime = timeRange.value[1]
  } else {
    form.value.StartTime = ''
    form.value.EndTime = ''
  }
}

// 标签变化
const handleLabelChange = async (labelId: number) => {
  if (labelId > 0) {
    try {
      const res: any = await API.getLabelDetailAPI({
        labelId: labelId,
        mallId: mallId.value,
      })
      if (res.Code === 1 && res?.Data.length > 0) {
        // 根据接口数据结构，提取图片URL
        labelPhotos.value = res.Data.map((item: any) => ({
          name: `标签图片_${item.ID}`,
          url: item.Url,
          status: 'success',
          uid: item.ID,
        }))
        // 新增时（labelPhotoId 为 0）默认选中第一个
        if (!form.value.labelPhotoId) {
          form.value.labelPhotoId = labelPhotos.value[0].uid
        }
      } else {
        labelPhotos.value = []
      }
    } catch (error: any) {
      ElMessage.error(error.message || '加载标签详情失败')
      labelPhotos.value = []
    }
  } else {
    labelPhotos.value = []
  }
}

// 选中标签图片
const handleSelectPhoto = (photo: any) => {
  form.value.labelPhotoId = photo.uid
}

// 图片预览
const handlePicturePreview = (file: any) => {
  previewImage.value = file.url
  previewVisible.value = true
}

// 加载标签列表
const loadLabelList = async () => {
  try {
    const res: any = await API.getLabelListAPI({
      MallID: mallId.value,
      ShopID: shopId.value,
    })
    if (res.Code === 1) {
      labelOptions.value = res.Data || []
    }
  } catch (error: any) {
    ElMessage.error(error.message || '加载标签列表失败')
  }
}

// 加载详情
const loadDetail = async () => {
  const id = route.query.id as string
  if (!id) return

  loading.value = true
  try {
    const res: any = await API.getProductLabelDetailAPI({
      id: parseInt(id),
      mallId: mallId.value,
      shopId: shopId.value,
    })

    if (res.Code === 1) {
      const data = res.Data.Activity
      form.value.Name = data.Name || ''
      form.value.LabelId = data.LabelId || 0
      form.value.StartTime = data.StartTime || ''
      form.value.EndTime = data.EndTime || ''
      // form.value.Status = data.Status || 1
      form.value.itemIds = data.itemIds || []
      form.value.labelPhotoId = data.LabelPhotoId

      if (form.value.StartTime && form.value.EndTime) {
        timeRange.value = [form.value.StartTime, form.value.EndTime]
      }

      if (form.value.LabelId > 0) {
        await handleLabelChange(form.value.LabelId)
      } else {
        labelPhotos.value = []
      }

      // 加载已选商品
      if (res.Data.ProductList.length > 0) {
        selectedProducts.value = res.Data.ProductList
      }
    }
  } catch (error: any) {
    ElMessage.error(error.message || '加载详情失败')
  } finally {
    loading.value = false
  }
}

// 打开商品选择弹窗
const handleOpenProductSelect = () => {
  if (selectedProducts.value.length >= 200) {
    ElMessage.warning('最多只能选择200个商品')
    return
  }
  selectDialogVisible.value = true
}

// 商品选择确认
const handleProductSelect = (products: SelectedProduct[]) => {
  const remainingSlots = 200 - selectedProducts.value.length
  const addProducts = products.slice(0, remainingSlots)

  selectedProducts.value.push(...addProducts)

  if (products.length > remainingSlots) {
    ElMessage.warning(`最多只能选择200个商品,已添加${remainingSlots}个`)
  }
}

// 移除商品
const handleRemoveProduct = (index: number) => {
  selectedProducts.value.splice(index, 1)
}

// 提交保存
const handleSubmit = async () => {
  if (!formRef.value) return

  try {
    await formRef.value.validate()

    handleTimeRangeChange()

    if (!form.value.StartTime || !form.value.EndTime) {
      ElMessage.warning('请选择展示时间')
      return
    }

    if (selectedProducts.value.length === 0) {
      ElMessage.warning('请至少选择一个商品')
      return
    }

    loading.value = true
    const data = {
      ...form.value,
      itemIds: selectedProductIds.value,
      MallID: mallId.value,
      ShopID: shopId.value,
      id:route.query.id
    }

    const res: any = await API.saveProductLabelAPI(data)

    if (res.Code === 1 || res.success) {
      ElMessage.success('保存成功')
      handleBack()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    if (error !== false) {
      ElMessage.error(error.message || '保存失败')
    }
  } finally {
    loading.value = false
  }
}

// 返回
const handleBack = () => {
  router.back()
}

onMounted(() => {
  loadDetail()

  loadLabelList()
})
</script>

<style scoped lang="scss">
:deep(.el-form-item__tip) {
  color: #999;
  font-size: 12px;
  margin-top: 5px;
}

.label-photo-list {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}

.label-photo-item {
  position: relative;
  width: 100px;
  height: 100px;
  border: 2px solid #dcdfe6;
  border-radius: 4px;
  cursor: pointer;
  overflow: hidden;
  transition: border-color 0.2s;

  &:hover {
    border-color: #409eff;
  }

  .label-photo-img {
    width: 100%;
    height: 100%;
  }

  .label-photo-check {
    position: absolute;
    top: 0;
    right: 0;
    width: 24px;
    height: 24px;
    background-color: #67c23a;
    border-bottom-left-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;
  }
}
</style>