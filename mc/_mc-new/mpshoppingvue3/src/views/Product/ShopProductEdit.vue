<template>
  <div class="shop-product-edit">
    <el-card>
      <template #header>
        <span>{{ isEdit ? '编辑商品' : '新增商品' }}</span>
      </template>
      
      <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
        <!-- 商品分组 -->
        <el-divider content-position="left">商品分组</el-divider>
        <el-form-item label="客户端分类" prop="customerCategoryIds">
          <el-checkbox-group v-model="form.customerCategoryIds">
            <el-checkbox v-for="category in customerCategories" :key="category.id" :value="category.id">
              {{ category.name }}
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <!-- 商品属性 -->
        <el-divider content-position="left">商品属性</el-divider>
        <el-form-item label="商品编码" prop="code">
          <el-input v-model="form.code" placeholder="请输入商品编码" />
        </el-form-item>
        
        <el-form-item label="商品名称" prop="name">
          <el-input v-model="form.name" placeholder="请输入商品名称" />
        </el-form-item>
        
        <el-form-item label="市场价" prop="marketPrice">
          <el-input-number v-model="form.marketPrice" :min="0" :precision="2" :step="0.01" />
        </el-form-item>
        
        <el-form-item label="商城价" prop="price">
          <el-input-number v-model="form.price" :min="0" :precision="2" :step="0.01" />
        </el-form-item>
        
        <el-form-item label="单位" prop="unit">
          <el-select v-model="form.unit" placeholder="请选择单位" :filterable="true">
            <el-option v-for="unit in unitOptions" :key="unit.value" :value="unit.value" :label="unit.label" />
          </el-select>
        </el-form-item>
        
        <el-form-item label="是否限购">
          <el-checkbox v-model="form.hasQtyLimit">开启限购</el-checkbox>
        </el-form-item>
        
        <el-form-item v-if="form.hasQtyLimit" label="限购数量" prop="qtyLimit">
          <el-input-number v-model="form.qtyLimit" :min="1" />
        </el-form-item>

        <!-- 商品定价 -->
        <el-divider content-position="left">商品定价</el-divider>
        
        <!-- 销售属性 -->
        <div v-for="(attribute, attrIndex) in saleAttributes" :key="attrIndex" class="attribute-section">
          <el-form-item :label="attribute.attributeName">
            <el-checkbox-group v-model="attribute.selectedValues">
              <el-checkbox 
                v-for="value in attribute.values" 
                :key="value.id" 
                :value="value.id"
                @change="handleAttributeValueChange"
              >
                {{ value.propertyValueName }}
              </el-checkbox>
            </el-checkbox-group>
            <el-button link type="primary" size="small" @click="openAddValueDialog(attribute)">
              <el-icon><Plus /></el-icon>
              添加属性值
            </el-button>
          </el-form-item>
        </div>

        <!-- SKU 表格 -->
        <div v-if="skuTableData.length > 0" class="sku-table-section">
          <el-table :data="skuTableData" border style="width: 100%">
            <el-table-column 
              v-for="col in skuColumns" 
              :key="col.prop" 
              :prop="col.prop" 
              :label="col.label"
            />
            <el-table-column label="库存" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.storeCount" :min="0" size="small" />
              </template>
            </el-table-column>
            <el-table-column label="售价" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.skuPrice" :min="0" :precision="2" :step="0.01" size="small" />
              </template>
            </el-table-column>
            <el-table-column label="商品条形码" width="180">
              <template #default="{ row }">
                <el-input v-model="row.itemSkuCode" size="small" />
              </template>
            </el-table-column>
          </el-table>
        </div>
        
        <div v-else class="sku-empty-tip">
          <el-alert type="info" :closable="false">
            请选择销售属性后自动生成规格表格
          </el-alert>
        </div>

        <!-- 图片与介绍 -->
        <el-divider content-position="left">图片与介绍</el-divider>
        
        <el-form-item label="商品图片">
          <div class="product-images">
            <div v-for="(photo, index) in productPhotos" :key="index" class="photo-item">
              <mc-upload
                v-model="photo.url"
                :limit="1"
                accept="image/*"
                list-type="picture-card"
                @success="handlePhotoSuccess($event, index)"
              />
              <div v-if="index > 0" class="photo-operations">
                <el-button link type="primary" size="small" @click="movePhotoLeft(index)">
                  <el-icon><ArrowLeft /></el-icon>
                </el-button>
                <el-button v-if="index < productPhotos.length - 1" link type="primary" size="small" @click="movePhotoRight(index)">
                  <el-icon><ArrowRight /></el-icon>
                </el-button>
                <el-button link type="danger" size="small" @click="removePhoto(index)">
                  <el-icon><Delete /></el-icon>
                </el-button>
              </div>
            </div>
            <el-button v-if="productPhotos.length < 5" @click="addPhoto">
              <el-icon><Plus /></el-icon>
              新增图片
            </el-button>
          </div>
          <div class="photo-tip">
            <el-text type="danger">最多可上传5张图片，图片尺寸限制：640*640；图片格式支持：PNG、JPG、GIF、JPEG、BMP；最大支持4M</el-text>
          </div>
        </el-form-item>
        
        <el-form-item label="商品简介" prop="content">
          <el-input v-model="form.content" type="textarea" :rows="20" placeholder="请输入商品简介" />
        </el-form-item>

        <!-- 物流服务 -->
        <el-divider content-position="left">物流服务</el-divider>
        <el-form-item label="运送方式" prop="deliverTypes">
          <el-checkbox-group v-model="form.deliverTypes">
            <el-checkbox 
              v-for="type in deliverTypeOptions" 
              :key="type.value" 
              :value="type.value"
              @change="handleDeliverTypeChange"
            >
              {{ type.label }}
            </el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        
        <el-form-item 
          v-if="showDeliverTemplate" 
          label="运费模版" 
          prop="deliverTemplateId"
        >
          <el-select v-model="form.deliverTemplateId" placeholder="请选择运费模版" :filterable="true">
            <el-option v-for="template in deliverTemplates" :key="template.id" :value="template.id" :label="template.name" />
          </el-select>
        </el-form-item>

        <!-- 排序 -->
        <el-divider content-position="left">排序</el-divider>
        <el-form-item label="排序">
          <el-input-number v-model="form.rank" :min="0" />
          <el-text type="danger">数值越大商品显示越靠前</el-text>
        </el-form-item>

        <!-- 备用字段 -->
        <el-divider content-position="left">备用字段</el-divider>
        <el-form-item label="备用字段1">
          <el-input v-model="form.remark1" />
        </el-form-item>
        <el-form-item label="备用字段2">
          <el-input v-model="form.remark2" />
        </el-form-item>

        <!-- 上下线设置 -->
        <el-divider content-position="left">上下线设置</el-divider>
        <el-form-item label="自动上线时间">
          <el-date-picker
            v-model="form.putawayStartTime"
            type="datetime"
            placeholder="请选择自动上线时间"
            format="YYYY-MM-DD HH:mm:00"
            value-format="YYYY-MM-DD HH:mm:ss"
          />
          <el-button link @click="form.putawayStartTime = ''">
            <el-icon><Close /></el-icon>
          </el-button>
        </el-form-item>
        <el-form-item label="自动下线时间">
          <el-date-picker
            v-model="form.putawayEndTime"
            type="datetime"
            placeholder="请选择自动下线时间"
            format="YYYY-MM-DD HH:mm:00"
            value-format="YYYY-MM-DD HH:mm:ss"
          />
          <el-button link @click="form.putawayEndTime = ''">
            <el-icon><Close /></el-icon>
          </el-button>
        </el-form-item>

        <!-- 操作按钮 -->
        <el-form-item>
          <el-button type="primary" :icon="Check" @click="handleSubmit">提交</el-button>
          <el-button @click="router.go(-1)">取消</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 添加属性值弹窗 -->
    <el-dialog v-model="addValueDialogVisible" title="添加销售属性值" width="500px">
      <el-form>
        <el-form-item label="属性值名称">
          <el-input v-model="newValueName" placeholder="请输入属性值名称" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="confirmAddValue">确定</el-button>
        <el-button @click="addValueDialogVisible = false">取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Check, Plus, Delete, ArrowLeft, ArrowRight, Close } from '@element-plus/icons-vue'
import store from '@/store'
import * as API from './api'
import McUpload from '@/components/McUpload.vue'

const route = useRoute()
const router = useRouter()

const formRef = ref()
const isEdit = computed(() => route.query.id && route.query.id !== '0')

const form = reactive({
  id: route.query.id ? Number(route.query.id) : 0,
  mallId: store.getters.mallId,
  shopId: route.query.shopId ? Number(route.query.shopId) : store.getters.shopId,
  productTypeId: route.query.typeid ? Number(route.query.typeid) : 0,
  code: '',
  name: '',
  marketPrice: 0,
  price: 0,
  unit: '',
  hasQtyLimit: false,
  qtyLimit: 0,
  isNeedBooking: false,
  content: '',
  deliverTypes: [],
  deliverTemplateId: '',
  rank: 0,
  remark1: '',
  remark2: '',
  putawayStartTime: '',
  putawayEndTime: '',
  customerCategoryIds: []
})

const rules = {
  code: [{ required: true, message: '请输入商品编码', trigger: 'blur' }],
  name: [{ required: true, message: '请输入商品名称', trigger: 'blur' }],
  price: [{ required: true, message: '请输入商城价', trigger: 'blur' }],
  customerCategoryIds: [{ required: true, message: '请选择客户端分类', trigger: 'change' }],
  deliverTypes: [{ required: true, message: '请选择运送方式', trigger: 'change' }],
  content: [{ required: true, message: '请输入商品简介', trigger: 'blur' }]
}

const unitOptions = [
  { label: '件', value: '件' },
  { label: '个', value: '个' },
  { label: '套', value: '套' },
  { label: '双', value: '双' },
  { label: '瓶', value: '瓶' }
]

const deliverTypeOptions = [
  { label: '自提', value: 1 },
  { label: '快递', value: 2 },
  { label: '配送', value: 4 }
]

const customerCategories = ref([])
const saleAttributes = ref([])
const skuTableData = ref([])
const skuColumns = computed(() => {
  if (saleAttributes.value.length === 0) return []
  return saleAttributes.value.map(attr => ({
    prop: `attr_${attr.attributeId}`,
    label: attr.attributeName
  }))
})

const deliverTemplates = ref([])
const showDeliverTemplate = computed(() => form.deliverTypes.includes(2))

const productPhotos = ref([
  { url: '', width: 0, height: 0 },
  { url: '', width: 0, height: 0 },
  { url: '', width: 0, height: 0 },
  { url: '', width: 0, height: 0 },
  { url: '', width: 0, height: 0 }
].filter(p => p.url !== ''))

const addValueDialogVisible = ref(false)
const currentAttribute = ref(null)
const newValueName = ref('')

const fetchCustomerCategories = async () => {
  try {
    const res: any = await API.ProductCustomerCategoryListAPI({
      mallID: store.getters.mallId
    })
    if (res.Code === 1) {
      customerCategories.value = res.Data || []
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取客户端分类失败')
  }
}

const fetchDeliverTemplates = async () => {
  try {
    const res: any = await API.DeliverTemplateListAPI({
      mallID: store.getters.mallId
    })
    if (res.Code === 1) {
      deliverTemplates.value = res.Data || []
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取运费模版失败')
  }
}

const fetchProductDetail = async () => {
  if (!isEdit.value) return
  
  try {
    const res: any = await API.ProductDetailAPI({
      id: form.id,
      mallID: store.getters.mallId
    })
    
    if (res.Code === 1 && res.Data) {
      const data = res.Data
      Object.assign(form, {
        code: data.Code || '',
        name: data.Name || '',
        marketPrice: data.MarketPrice || 0,
        price: data.Price || 0,
        unit: data.Unit || '',
        hasQtyLimit: data.HasQtyLimit || false,
        qtyLimit: data.QtyLimit || 0,
        content: data.Desc || '',
        deliverTypes: data.DeliverTypes || [],
        deliverTemplateId: data.DeliverTemplateId || '',
        rank: data.Rank || 0,
        remark1: data.Remark1 || '',
        remark2: data.Remark2 || '',
        putawayStartTime: data.PutawayStartTime || '',
        putawayEndTime: data.PutawayEndTime || '',
        customerCategoryIds: data.CustomerCategoryIds || []
      })
      
      if (data.ProductPhotos && data.ProductPhotos.length > 0) {
        productPhotos.value = data.ProductPhotos.map((p: any) => ({
          url: p.Url || '',
          width: p.Width || 0,
          height: p.Height || 0
        }))
      }
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取商品详情失败')
  }
}

const handleAttributeValueChange = () => {
  generateSkuTable()
}

const generateSkuTable = () => {
  const selectedAttrs = saleAttributes.value.filter(attr => attr.selectedValues && attr.selectedValues.length > 0)
  
  if (selectedAttrs.length === 0) {
    skuTableData.value = []
    return
  }
  
  const combinations: any[] = []
  
  const generateCombinations = (attrs: any[], current: any = {}, index: number = 0) => {
    if (index >= attrs.length) {
      combinations.push({ ...current })
      return
    }
    
    const attr = attrs[index]
    attr.selectedValues.forEach((valueId: any) => {
      const value = attr.values.find((v: any) => v.id === valueId)
      if (value) {
        current[`attr_${attr.attributeId}`] = value.propertyValueName
        generateCombinations(attrs, current, index + 1)
      }
    })
  }
  
  generateCombinations(selectedAttrs)
  
  skuTableData.value = combinations.map((combo: any) => ({
    ...combo,
    storeCount: 0,
    skuPrice: form.price,
    itemSkuCode: ''
  }))
}

const openAddValueDialog = (attribute: any) => {
  currentAttribute.value = attribute
  newValueName.value = ''
  addValueDialogVisible.value = true
}

const confirmAddValue = () => {
  if (!newValueName.value.trim()) {
    ElMessage.warning('请输入属性值名称')
    return
  }
  
  if (currentAttribute.value) {
    const newValueId = Date.now()
    currentAttribute.value.values.push({
      id: newValueId,
      propertyValueName: newValueName.value
    })
  }
  
  addValueDialogVisible.value = false
  newValueName.value = ''
}

const handleDeliverTypeChange = () => {
  if (!showDeliverTemplate.value) {
    form.deliverTemplateId = ''
  }
}

const handlePhotoSuccess = (response: any, index: number) => {
  if (response && response.url) {
    productPhotos.value[index].url = response.url
  }
}

const addPhoto = () => {
  if (productPhotos.value.length < 5) {
    productPhotos.value.push({ url: '', width: 0, height: 0 })
  } else {
    ElMessage.warning('最多只能上传5张图片')
  }
}

const movePhotoLeft = (index: number) => {
  if (index > 0) {
    const temp = productPhotos.value[index]
    productPhotos.value[index] = productPhotos.value[index - 1]
    productPhotos.value[index - 1] = temp
  }
}

const movePhotoRight = (index: number) => {
  if (index < productPhotos.value.length - 1) {
    const temp = productPhotos.value[index]
    productPhotos.value[index] = productPhotos.value[index + 1]
    productPhotos.value[index + 1] = temp
  }
}

const removePhoto = (index: number) => {
  productPhotos.value.splice(index, 1)
}

const handleSubmit = async () => {
  if (!await formRef.value?.validate()) return
  
  if (form.putawayStartTime && form.putawayEndTime) {
    const start = new Date(form.putawayStartTime).getTime()
    const end = new Date(form.putawayEndTime).getTime()
    if (end <= start) {
      ElMessage.error('自动下线时间必须大于自动上线时间')
      return
    }
  }
  
  const photos = productPhotos.value
    .filter(p => p.url !== '')
    .map((p, index) => ({
      rank: index + 1,
      url: p.url,
      width: p.width,
      height: p.height
    }))
  
  if (photos.length === 0) {
    ElMessage.error('商品至少需要一张图片')
    return
  }
  
  const skuData = skuTableData.value
    .filter(row => row.storeCount > 0 && row.skuPrice > 0)
    .map((row: any) => ({
      storeCount: row.storeCount,
      skuPrice: row.skuPrice,
      code: row.itemSkuCode,
      propertyNames: Object.keys(row)
        .filter(key => key.startsWith('attr_'))
        .map(key => row[key])
        .join(',')
    }))
  
  try {
    const res: any = await API.ProductShopProductDoEditAPI({
      id: form.id,
      mallID: form.mallId,
      shopID: form.shopId,
      productTypeID: form.productTypeId,
      ...form,
      photos,
      skuData
    })
    
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      router.go(-1)
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败')
  }
}

onMounted(() => {
  fetchCustomerCategories()
  fetchDeliverTemplates()
  fetchProductDetail()
})
</script>

<style scoped>
.shop-product-edit {
  padding: 20px;
}

.attribute-section {
  margin-bottom: 20px;
}

.sku-table-section {
  margin: 20px 0;
}

.sku-empty-tip {
  margin: 20px 0;
}

.product-images {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.photo-item {
  position: relative;
  display: inline-block;
}

.photo-operations {
  margin-top: 5px;
  text-align: center;
}

.photo-tip {
  margin-top: 10px;
}
</style>