<template>
  <div class="label-selector" v-if="shouldShow">
    <el-form-item label="商品服务标签：">
      <el-switch 
        v-model="openServiceLabel" 
        @change="handleSwitchChange"
        :disabled="disabled || labelForceOn"
      />
      <el-col v-if="labelForceOn">
        <el-text type="danger">此标签为必选项，不可关闭</el-text>
      </el-col>
    </el-form-item>
    
    <el-form-item 
      v-if="openServiceLabel && labels.length > 0"
      label-width="150px"
    >
      <el-checkbox-group v-model="selectedLabels" :disabled="disabled">
        <div v-for="label in labels" :key="label.ID" class="label-item">
          <el-checkbox 
            :value="label.ID"
            :disabled="isLabelDisabled(label)"
          >
            {{ label.Name }}
            <el-tooltip :content="label.Desc" placement="top">
              <el-icon class="info-icon"><QuestionFilled /></el-icon>
            </el-tooltip>
          </el-checkbox>
        </div>
      </el-checkbox-group>
    </el-form-item>
  </div>
</template>

<script lang="ts" setup>
import { ref, watch, onMounted, computed } from 'vue'
import { QuestionFilled } from '@element-plus/icons-vue'
import { getLabelListAPI } from '../api'
import store from '@/store'

interface Label {
  ID: number
  Name: string
  Desc: string
  LabelScope: number
}

interface Props {
  modelValue: number[]
  disabled?: boolean
  openServiceLabel?: boolean // 编辑模式下商品已开启服务标签
  ispcl?: boolean // 是否公共商品库
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false,
  openServiceLabel: false,
  ispcl: false
})

const emit = defineEmits(['update:modelValue'])

const openServiceLabel = ref(false)
const labels = ref<Label[]>([])
const selectedLabels = ref<number[]>([])

// 根据 C# HandleLabelSwitch 逻辑计算 LabelForceOn
// 1. 存在 LabelScope.Universal(0) 的标签 => 强制开启
// 2. 非公共层 且 当前商户是商场自营 且 存在 LabelScope.MallSelfShopGeneral(3) 的标签 => 强制开启
const labelForceOn = computed(() => {
  if (labels.value.length === 0) return false
  // 存在全场通用标签
  if (labels.value.some(x => x.LabelScope === 1)) return true
  // 非公共层、且当前商户是商场自营商户，则看是否存在自营商户通用标签
  const isMallShop = store.getters.shopConfig?.IsMallShop
  if (!props.ispcl && isMallShop) {
    if (labels.value.some(x => x.LabelScope === 2)) return true
  }
  return false
})

// 组件是否可见：标签列表有数据 或 强制开启 或 商品已开启服务标签
const shouldShow = computed(() => {
  return labels.value.length > 0 || labelForceOn.value || props.openServiceLabel
})

// 判断标签是否禁用（强制选中且不能变更）
const isLabelDisabled = (label: Label): boolean => {
  // LabelScope.Universal(0) => 强制选中且禁用
  if (label.LabelScope === 1) {
    return true
  }
  
  // LabelScope.MallSelfShopGeneral(3) 且当前商户是商场自营 => 强制选中且禁用
  const isMallShop = store.getters.shopConfig?.IsMallShop
  if (label.LabelScope === 2 && isMallShop) {
    return true
  }
  
  return false
}

// 处理开关变化
const handleSwitchChange = (value: boolean) => {
  if (!value) {
    selectedLabels.value = []
  }
}

// 加载标签列表
const loadLabelList = async () => {
  try {
    const mallID = store.getters.mallId
    const shopID = store.getters.shopId
    const result:any = await getLabelListAPI({ 
      MallID: mallID,
      ShopID: shopID
    })
    
    if (result.Code === 1 && result.Data) {
      labels.value = result.Data
      
      // 初始化开关状态：labelForceOn 或 商品已开启OpenServiceLabel 时自动开启
      if (labelForceOn.value || props.openServiceLabel) {
        openServiceLabel.value = true
      }
      
      // 自动勾选必选标签（强制选中且不能变更的标签）
      labels.value.forEach(label => {
        if (isLabelDisabled(label)) {
          if (!selectedLabels.value.includes(label.ID)) {
            selectedLabels.value.push(label.ID)
          }
        }
      })
    }
  } catch (error) {
    console.error('加载标签列表失败:', error)
  }
}

// 监听modelValue变化
watch(() => props.modelValue, (newVal) => {
  if (newVal && Array.isArray(newVal)) {
    // 只有当值真正改变时才更新
    const currentLabels = selectedLabels.value.join(',')
    const newLabels = newVal.join(',')
    if (currentLabels !== newLabels) {
      selectedLabels.value = [...newVal]
    }
  } else if (selectedLabels.value.length > 0) {
    selectedLabels.value = []
  }
}, { immediate: true })

// 监听选中标签变化
watch(selectedLabels, (newVal) => {
  // 只有当值真正改变时才触发更新
  const parentValue = props.modelValue || []
  const currentLabels = parentValue.join(',')
  const newLabels = newVal.join(',')
  if (currentLabels !== newLabels) {
    emit('update:modelValue', [...newVal])
  }
}, { deep: true })

// 监听 openServiceLabel prop 变化（编辑模式下商品详情异步加载后更新）
watch(() => props.openServiceLabel, (newVal) => {
  if (newVal && !openServiceLabel.value) {
    openServiceLabel.value = true
  }
})

// 监听 labelForceOn computed 变化
watch(labelForceOn, (newVal) => {
  if (newVal && !openServiceLabel.value) {
    openServiceLabel.value = true
  }
})

onMounted(() => {
  loadLabelList()
})
</script>

<style scoped lang="scss">
.label-selector {
  .label-item {
    margin-right: 20px;
    margin-bottom: 10px;
    display: inline-block;
    
    .info-icon {
      margin-left: 4px;
      color: #909399;
      cursor: pointer;
      
      &:hover {
        color: #409eff;
      }
    }
  }
}
</style>