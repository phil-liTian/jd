<template>
  <el-form-item label="运费模板：" required>
    <el-select
      v-model="selectedTemplate"
      filterable
      placeholder="请选择运费模板"
      style="width: 400px"
      :disabled="disabled"
      @change="handleChange"
    >
      <el-option
        v-for="item in templateList"
        :key="item.ID"
        :label="item.Name"
        :value="item.ID"
      >
        <div class="template-option">
          <span class="name">{{ item.Name }}</span>
          <span class="price">{{ item.Fee }}元</span>
        </div>
      </el-option>
    </el-select>
    <el-col>
      <el-text type="info">选择合适的运费模板，运费将在用户下单时自动计算</el-text>
    </el-col>
  </el-form-item>
</template>

<script lang="ts" setup>
import { ref, watch, onMounted } from 'vue'
import store from '@/store'
import { getDeliverTemplateListAPI } from '../api'
interface DeliverTemplate {
  ID: number
  Name: string
  Fee: number
  TransportFormTypeList: number[]
}
const route = useRoute()
interface Props {
  modelValue: number
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false
})

const emit = defineEmits(['update:modelValue'])

const selectedTemplate = ref<number>(0)
const templateList = ref<DeliverTemplate[]>([])

// 加载运费模板列表
const loadTemplateList = async () => {
  try {
    // 这里应该调用真实的API，示例使用模拟数据
    const result:any = await getDeliverTemplateListAPI({
      MallID: store.getters.mallId,
      ShopID: store.getters.shopId,
      Status:1,
      TierType:route.query.ispcl === '1'?2:1,
      PageIndex:1,
      PageSize:1000,
    }
    )
    
    if (result.Code === 1 && result.Data) {
      templateList.value = result.Data
    }
  } catch (error) {
    console.error('加载运费模板列表失败:', error)
  }
}



// 处理变化
const handleChange = (value: number) => {
  emit('update:modelValue', value)
}

// 监听modelValue变化
watch(() => props.modelValue, (newVal) => {
  if (newVal) {
    selectedTemplate.value = newVal
  }
}, { immediate: true })

onMounted(() => {
  loadTemplateList()
})
</script>

<style scoped lang="scss">
.template-option {
  display: flex;
  justify-content: space-between;
  align-items: center;
  
  .name {
    flex: 1;
  }
  
  .price {
    color: #f56c6c;
    font-weight: 500;
  }
}
</style>