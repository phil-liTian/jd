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
import { getLabelListAPI, getLabelListForGroupAPI } from '../api'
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
  isMallShop?: boolean // 是否商场自营商户
  groupId?: number // 集团ID，>0 时使用集团标签接口
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false,
  openServiceLabel: false,
  ispcl: false,
  isMallShop: false,
  groupId: 0
})

const emit = defineEmits(['update:modelValue', 'update:openServiceLabel'])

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
  if (!props.ispcl && props.isMallShop) {
    if (labels.value.some(x => x.LabelScope === 2)) return true
  }
  return false
})

// 组件是否可见：仅当后端已返回标签数据时才展示（无标签配置则不展示，无论 openServiceLabel 是否为 true）
const shouldShow = computed(() => {
  return labels.value.length > 0
})

// 判断标签是否禁用（强制选中且不能变更）
const isLabelDisabled = (label: Label): boolean => {
  // LabelScope.Universal(1) => 强制选中且禁用
  if (label.LabelScope === 1) {
    return true
  }
  
  // LabelScope.MallSelfShopGeneral(2) 且当前商户是商场自营 => 强制选中且禁用
  if (label.LabelScope === 2 && props.isMallShop) {
    return true
  }
  
  return false
}

// 处理开关变化
const handleSwitchChange = (value: boolean) => {
  if (!value) {
    selectedLabels.value = []
  }
  emit('update:openServiceLabel', value)
}

// 加载标签列表
const loadLabelList = async () => {
  try {
    const mallId = store.getters.mallId
    let result: any
    if (props.groupId && props.groupId > 0) {
      result = await getLabelListForGroupAPI({ groupId: props.groupId })
    } else {
      result = await getLabelListAPI({ mallId })
    }
    
    if (result.Code === 1 && result.Data && result.Data.length > 0) {
      labels.value = result.Data
      
      // 初始化开关状态：labelForceOn 或 商品已开启OpenServiceLabel 时自动开启
      const shouldOpen = labelForceOn.value || props.openServiceLabel
      openServiceLabel.value = shouldOpen
      emit('update:openServiceLabel', shouldOpen)
      
      // 初始化选中标签：父组件已有值（编辑模式）与强制标签取并集
      const merged = new Set<number>(props.modelValue || [])
      labels.value.forEach(label => {
        if (isLabelDisabled(label)) {
          merged.add(label.ID)
        }
      })
      const mergedArr = Array.from(merged)
      selectedLabels.value = mergedArr
      emit('update:modelValue', mergedArr)
    } else {
      // 无标签配置，确保开关为关闭状态并同步给父组件
      labels.value = []
      openServiceLabel.value = false
      emit('update:openServiceLabel', false)
    }
  } catch (error) {
    console.error('加载标签列表失败:', error)
  }
}

// 监听modelValue变化（编辑模式下商品详情异步回填时同步到 selectedLabels）
watch(() => props.modelValue, (newVal) => {
  if (newVal && Array.isArray(newVal)) {
    // 合并强制标签（labels 已加载时）与父组件传入的值
    const merged = new Set<number>(newVal)
    labels.value.forEach(label => {
      if (isLabelDisabled(label)) {
        merged.add(label.ID)
      }
    })
    const mergedArr = Array.from(merged)
    const currentLabels = [...selectedLabels.value].sort().join(',')
    const newLabels = mergedArr.slice().sort().join(',')
    if (currentLabels !== newLabels) {
      selectedLabels.value = mergedArr
    }
  }
})

// 监听选中标签变化
watch(selectedLabels, (newVal) => {
  if (labels.value.length > 0) {
    emit('update:modelValue', [...newVal])
  }
}, { deep: true })

// 监听 openServiceLabel prop 变化（编辑模式下商品详情异步加载后更新）
watch(() => props.openServiceLabel, (newVal) => {
  // 只有在有标签数据的情况下才响应 prop 变化，避免无标签时误开启
  if (labels.value.length > 0 && newVal && !openServiceLabel.value) {
    openServiceLabel.value = true
    // 无需再 emit，父组件自己传进来的
  }
})

// 监听 labelForceOn computed 变化
watch(labelForceOn, (newVal) => {
  if (newVal && !openServiceLabel.value) {
    openServiceLabel.value = true
    emit('update:openServiceLabel', true)
  }
  // isMallShop 异步到位后重新合并强制标签
  if (labels.value.length > 0) {
    const merged = new Set<number>(props.modelValue || [])
    labels.value.forEach(label => {
      if (isLabelDisabled(label)) {
        merged.add(label.ID)
      }
    })
    const mergedArr = Array.from(merged)
    selectedLabels.value = mergedArr
    emit('update:modelValue', mergedArr)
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