vue
<template>
  <div class="layer-method-container">
    <el-alert title="权益分层设置说明" type="primary" :closable="false" class="info-alert" show-icon size="small">
      <p>可以使用下面添加的属性进行权益分层设置（如使用会员等级属性设置不同的等级拥有不同的权益）。添加的属性将作为权益类型适用人群的筛选条件。</p>
    </el-alert>

    <div class="list-header">
      <h3 class="list-title">分层属性列表</h3>
      <div class="add-attribute-section">
        <el-button type="primary" @click="showAddDialog = true" :loading="buttonLoading" :disabled="props.isViewMode">添加属性</el-button>
      </div>
    </div>

    <div class="attributes-list">
      <div v-for="(attribute, index) in attributes" :key="attribute.id" class="attribute-item">
        <div class="attribute-info">
          <span class="attribute-name">{{ attribute.fieldDesc[getLocalesKey()] }} ({{ attribute.fieldName }})</span>
          <span class="attribute-type">{{ mapFieldTypeToTypeName(attribute.fieldType) }}</span>
        </div>

        <div class="attribute-actions">
          <el-switch v-model="attribute.bizStatus" active-color="#13ce66" inactive-color="#dcdfe6" :disabled="props.isViewMode" @change="(value) => handleSwitchChange(attribute, value)" />
          <el-button type="danger" size="small" icon="Delete" @click="removeAttribute(index)" class="delete-btn" v-if="!props.isViewMode" />
        </div>
      </div>

      <div v-if="attributes.length === 0" class="empty-state">
        <el-empty description="暂无分层属性，请添加属性" />
      </div>
    </div>

    <!-- 添加分层属性弹框 -->
    <el-dialog v-model="showAddDialog" title="添加分层属性" width="500px" :close-on-click-modal="false" :close-on-press-escape="false">
      <el-alert title="分层属性添加后方案发布成功后不能删除，请谨慎操作！" type="warning" :closable="false" show-icon style="margin-bottom: 20px" />

      <el-form :model="newAttributeForm" :rules="formRules" ref="attributeFormRef" label-width="100px">
        <el-form-item label="选择属性：" prop="selectedAttr" required>
          <el-select v-model="newAttributeForm.selectedAttr" placeholder="请选择属性" style="width: 100%" @change="onAttributeSelect" :loading="selectLoading">
            <el-option v-for="attr in availableAttributes" :key="attr.id" :label="attr.fieldName[getLocaleKey]" :value="attr.id"> {{ attr.fieldName[getLocaleKey] }}（{{ attr.metaCode }}) </el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="属性类型：" v-if="newAttributeForm.attrType">
          <span>{{ newAttributeForm.attrType }}</span>
        </el-form-item>
      </el-form>

      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelAdd">取消</el-button>
          <el-button type="primary" @click="confirmAdd" :disabled="!newAttributeForm.selectedAttr || selectLoading" :loading="confirmLoading"> 确定添加 </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, nextTick } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import { listLayerBenefit, draftListLayerBenefit, listRelationsLayerBenefit, createLayerBenefit, deleteLayerBenefit, updateLayerBenefit } from '@/api/loyalty'

interface AttributeItem {
  id: string
  name: string
  type: string
  enabled: boolean
}

interface RelationAttribute {
  id: number
  modelId: number
  metaCode: string
  fieldName: {
    zh_CN: string
    zh_HK: string
    en_US: string
  }
  fieldCategory: number
  fieldType: number
}

interface AvailableAttribute {
  id: number
  metaCode: string
  fieldName: {
    zh_CN: string
    zh_HK: string
    en_US: string
  }
  fieldCategory: number
  fieldType: number
}

interface NewAttributeForm {
  selectedAttr: number | null
  attrType: string | null
}

// 定义 Props
const props = defineProps<{
  isViewMode: boolean
  selectedLevelSystem: any
}>()

// 获取路由参数
const route = useRoute()
const progId = route.params.progId as string

// 获取当前语言环境键
const getLocaleKey = getLocalesKey()

// 分层属性数据
const attributes = ref<AttributeItem[]>([])
// 可用属性选项
const availableAttributes = ref<RelationAttribute[]>([])
// 加载状态
const selectLoading = ref(false)
const buttonLoading = ref(false)
const confirmLoading = ref(false)

// 弹框显示控制
const showAddDialog = ref(false)

// 新增属性表单
const newAttributeForm = reactive<NewAttributeForm>({
  selectedAttr: null,
  attrType: null
})

// 表单验证规则
const formRules = {
  selectedAttr: [{ required: true, message: '请选择属性', trigger: 'change' }]
}

// 根据 fieldType 映射类型名称
const mapFieldTypeToTypeName = (fieldType: number): string => {
  switch (fieldType) {
    case 1:
      return '字符串'
    case 2:
      return '布尔'
    case 3:
      return '整型'
    case 4:
      return '长整型'
    case 5:
      return '浮点型'
    case 6:
      return '双精度浮点型'
    case 7:
      return '字节'
    case 8:
      return '短整型'
    case 9:
      return '日期时间'
    case 10:
      return '日期'
    case 11:
      return '高精度小数'
    case 12:
      return '枚举'
    default:
      return '未知类型'
  }
}
const isInitialized = ref(false)
// 获取分层属性列表
const fetchLayerAttributes = async () => {
  try {
    let response: any
    let param = {
      progId: route.query.progId,
      benefitId: props.selectedLevelSystem?.id
    }
    if (props.isViewMode) {
      response = await listLayerBenefit(param)
    } else {
      response = await draftListLayerBenefit(param)
    }

    if (response.bizCode == 1) {
      attributes.value = response.data.map((item: any) => ({
        ...item,
        bizStatus: item.bizStatus === 1 // 1 为启用(true)，2 为禁用(false)
      }))
      nextTick(() => {
        isInitialized.value = true
      })
    }
  } catch (error) {
    console.error('获取分层属性列表失败:', error)
  }
}

// 获取可选的属性列表
const fetchAvailableAttributes = async () => {
  if (!route.query.progId || !props.selectedLevelSystem?.id) {
    return
  }

  selectLoading.value = true
  try {
    const response = await listRelationsLayerBenefit({
      progId: route.query.progId,
      benefitId: props.selectedLevelSystem?.id
    })

    if (response.bizCode == 1) {
      availableAttributes.value = response.data.filter((item: RelationAttribute) => item.fieldType === 12)
    } else {
      availableAttributes.value = []
    }
  } catch (error) {
    console.error('获取可选属性列表失败:', error)
  } finally {
    selectLoading.value = false
  }
}

// 监听 selectedLevelSystem 变化，重新获取可用属性
watch(
  () => props.selectedLevelSystem,
  (newVal) => {
    if (newVal) {
      fetchAvailableAttributes()
    }
  },
  { immediate: true }
)

// 当切换体系时，刷新右侧分层属性列表
watch(
  () => props.selectedLevelSystem?.id,
  async (newId) => {
    if (newId) {
      isInitialized.value = false
      await fetchLayerAttributes()
    } else {
      attributes.value = []
    }
  },
  { immediate: true }
)

// 初始化数据
onMounted(async () => {
  await fetchLayerAttributes()
})

// 删除属性
const removeAttribute = async (index: number) => {
  if (props.isViewMode) {
    ElMessage.warning('查看模式下无法删除属性')
    return
  }

  const attributeToDelete = attributes.value[index]

  // 添加确认对话框
  ElMessageBox.confirm('确定要删除此分层属性吗？', '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(async () => {
      try {
        // 调用删除接口
        const response = await deleteLayerBenefit({
          id: attributeToDelete.id,
          progId: route.query.progId,
          benefitId: props.selectedLevelSystem?.id,
          layer: {
            modelId: attributeToDelete.modelId,
            modelFieldId: attributeToDelete.modelFieldId
          }
        })

        if (response.bizCode === 1) {
          // 从本地列表中移除
          attributes.value.splice(index, 1)
          ElMessage.success('属性删除成功')

          // 重新获取列表以确保数据同步
          await fetchLayerAttributes()
        }
      } catch (error) {
        console.error('删除分层属性失败:', error)
      }
    })
    .catch(() => {
      // 用户取消删除，不做任何操作
    })
}

// 属性选择变化时更新类型
const onAttributeSelect = () => {
  const selected = availableAttributes.value.find((attr) => attr.id === newAttributeForm.selectedAttr)
  if (selected) {
    newAttributeForm.attrType = mapFieldTypeToTypeName(selected.fieldType)
  } else {
    newAttributeForm.attrType = null
  }
}

// 取消添加
const cancelAdd = () => {
  showAddDialog.value = false
  // 重置表单
  newAttributeForm.selectedAttr = null
  newAttributeForm.attrType = null
}

// 确认添加
const confirmAdd = async () => {
  if (!newAttributeForm.selectedAttr) {
    ElMessage.warning('请选择属性')
    return
  }

  // 获取选中的属性信息
  const selectedAttr = availableAttributes.value.find((attr) => attr.id === newAttributeForm.selectedAttr)

  if (selectedAttr) {
    // 检查是否已经存在相同的属性
    const exists = attributes.value.some((attr) => attr.id === selectedAttr.id.toString())
    if (exists) {
      ElMessage.warning('该属性已存在，请勿重复添加')
      return
    }

    // 创建新属性对象
    const newAttribute: AttributeItem = {
      id: selectedAttr.id.toString(),
      name: selectedAttr.fieldName[getLocaleKey],
      type: mapFieldTypeToTypeName(selectedAttr.fieldType),
      enabled: true
    }

    // 调用创建分层权益接口
    confirmLoading.value = true
    try {
      const response = await createLayerBenefit({
        id: null,
        progId: route.query.progId,
        benefitId: props.selectedLevelSystem?.id,
        layer: {
          modelId: selectedAttr.modelId,
          modelFieldId: selectedAttr.id
        }
      })

      if (response.bizCode === 1) {
        // 添加到本地列表
        attributes.value.push(newAttribute)
        ElMessage.success('属性添加成功')

        // 关闭对话框并重置表单
        showAddDialog.value = false
        newAttributeForm.selectedAttr = null
        newAttributeForm.attrType = null
        fetchLayerAttributes()
      }
    } catch (error) {
      console.error('创建分层权益失败:', error)
    } finally {
      confirmLoading.value = false
    }
  }
}

// 处理开关状态变化
const handleSwitchChange = async (attribute: any, newValue: boolean) => {
  // 只有在初始化完成后才处理用户交互
  if (!isInitialized.value) {
    return
  }

  if (props.isViewMode) {
    ElMessage.warning('查看模式下无法修改状态')
    return
  }

  try {
    const bizStatusValue = newValue ? 1 : 2
    const response = await updateLayerBenefit({
      id: attribute.id,
      progId: route.query.progId,
      benefitId: props.selectedLevelSystem?.id,
      layer: {
        modelId: attribute.modelId,
        modelFieldId: attribute.modelFieldId,
        bizStatus: bizStatusValue
      }
    })

    if (response.bizCode === 1) {
      attribute.bizStatus = bizStatusValue
      ElMessage.success(newValue ? '启用成功' : '禁用成功')
      fetchLayerAttributes()
    }
  } catch (error) {
    console.error('更新分层属性状态失败:', error)
  }
}
</script>

<style scoped>
.layer-method-container {
  padding: 20px;
  min-height: 400px;
}

.info-alert {
  margin-bottom: 20px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
  border: 1px solid #e6f0ff;
  border-radius: 6px;
}
.info-alert :deep(.el-alert__title) {
  font-size: 14px !important;
}

.info-alert :deep(.el-alert__description) {
  font-size: 12px !important;
}
.list-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.list-title {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.add-attribute-section {
  margin-bottom: 0;
}

.attributes-list {
  width: 100%;
}

.attribute-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 15px;
  border: 1px solid #dcdfe6;
  border-radius: 6px;
  margin-bottom: 10px;
  background-color: #fff;
  transition: all 0.3s ease;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
}

.attribute-item:hover {
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
  transform: translateY(-1px);
}

.attribute-info {
  display: flex;
  align-items: center;
  flex: 1;
}

.attribute-name {
  font-weight: bold;
  margin-right: 15px;
  color: #303133;
}

.attribute-type {
  color: #909399;
  background-color: #f4f4f5;
  padding: 2px 8px;
  border-radius: 4px;
  font-size: 12px;
  border: 1px solid #e4e7ed;
}

.attribute-actions {
  display: flex;
  align-items: center;
  gap: 15px;
}

.delete-btn {
  margin-left: 10px;
}

.empty-state {
  text-align: center;
  padding: 40px 0;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}
</style>
