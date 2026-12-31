<template>
  <div class="spec-editor">
    <div class="spec-header">
      <el-button type="primary" :icon="Plus" @click="addSpec" :disabled="disabled">添加商品规格项目</el-button>
    </div>
    
    <div v-if="specs.length > 0" class="spec-list">
      <div v-for="(spec, specIndex) in specs" :key="specIndex" class="spec-item">
        <div class="spec-row">
          <el-input 
            v-model="spec.name" 
            placeholder="规格名称" 
            style="width: 200px; margin-right: 10px"
            :disabled="disabled"
          />
          <el-button type="danger" :icon="Delete" link @click="removeSpec(specIndex)" :disabled="disabled">删除</el-button>
        </div>
        
        <div v-for="(value, valueIndex) in spec.values" :key="valueIndex" class="spec-value-row">
          <el-input 
            v-model="value.name" 
            placeholder="规格值" 
            style="width: 150px; margin-right: 10px"
            :disabled="disabled"
          />
          <el-button type="danger" :icon="Delete" link @click="removeSpecValue(specIndex, valueIndex)" :disabled="disabled">删除</el-button>
        </div>
        
        <el-button type="primary" link @click="addSpecValue(specIndex)" :disabled="disabled">+ 添加规格值</el-button>
      </div>
    </div>
    
    <!-- 规格组合表格 -->
    <div v-if="specCombinations.length > 0" class="spec-combinations">
      <h4>规格组合</h4>
      <el-table :data="specCombinations" border stripe>
        <el-table-column 
          v-for="(spec, index) in specs" 
          :key="index"
          :label="spec.name" 
          :prop="`spec${index}`"
          min-width="120"
        />
        <el-table-column label="商品编码" width="150">
          <template #default="{ row }">
            <el-input v-model="row.code" placeholder="请输入编码" :disabled="disabled" />
          </template>
        </el-table-column>
        <el-table-column label="售价" width="120">
          <template #default="{ row }">
            <el-input-number 
              v-model="row.price" 
              :min="0" 
              :precision="2"
              :disabled="disabled"
              style="width: 100%"
            />
          </template>
        </el-table-column>
        <el-table-column label="成本价" width="120">
          <template #default="{ row }">
            <el-input-number 
              v-model="row.costPrice" 
              :min="0" 
              :precision="2"
              :disabled="disabled"
              style="width: 100%"
            />
          </template>
        </el-table-column>
        <el-table-column label="库存" width="120">
          <template #default="{ row }">
            <el-input-number 
              v-model="row.stock" 
              :min="0" 
              :precision="0"
              :disabled="disabled"
              style="width: 100%"
            />
          </template>
        </el-table-column>
        <el-table-column label="规格图片" width="120">
          <template #default="{ row }">
            <mcCropper 
              :options="{ ...imageOptions, initImgUrl: row.image }"
              @submit="(url) => handleImageSubmit(row, url)"
              :disabled="disabled"
            />
          </template>
        </el-table-column>
      </el-table>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { Plus, Delete } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'

interface SpecValue {
  name: string
  image?: string
}

interface Spec {
  name: string
  values: SpecValue[]
}

interface SpecCombination {
  code?: string
  price?: number
  costPrice?: number
  stock?: number
  image?: string
  specValues: string[]
}

interface Props {
  modelValue: string
  modelDataValue?: string
  disabled?: boolean
  imageOptions?: any
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false,
  imageOptions: () => ({})
})

const emit = defineEmits(['update:modelValue', 'update:modelDataValue'])

const specs = ref<Spec[]>([])
const specCombinations = ref<SpecCombination[]>([])

// 监听外部数据变化
watch(() => props.modelValue, (newVal) => {
  if (newVal && typeof newVal === 'string') {
    try {
      specs.value = JSON.parse(newVal)
    } catch (e) {
      console.error('解析规格数据失败:', e)
    }
  }
}, { immediate: true })

watch(() => props.modelDataValue, (newVal) => {
  if (newVal && typeof newVal === 'string') {
    try {
      specCombinations.value = JSON.parse(newVal)
    } catch (e) {
      console.error('解析规格组合数据失败:', e)
    }
  }
}, { immediate: true })

// 添加规格
const addSpec = () => {
  specs.value.push({
    name: '',
    values: []
  })
  generateCombinations()
}

// 删除规格
const removeSpec = (index: number) => {
  specs.value.splice(index, 1)
  generateCombinations()
}

// 添加规格值
const addSpecValue = (specIndex: number) => {
  specs.value[specIndex].values.push({
    name: ''
  })
  generateCombinations()
}

// 删除规格值
const removeSpecValue = (specIndex: number, valueIndex: number) => {
  specs.value[specIndex].values.splice(valueIndex, 1)
  generateCombinations()
}

// 生成规格组合
const generateCombinations = () => {
  if (specs.value.length === 0) {
    specCombinations.value = []
    return
  }
  
  const validSpecs = specs.value.filter(s => s.values.length > 0)
  if (validSpecs.length === 0) {
    specCombinations.value = []
    return
  }
  
  // 笛卡尔积生成所有组合
  const combinations: SpecCombination[] = []
  const cartesian = (specsArr: SpecValue[][], current: string[] = [], index: number = 0) => {
    if (index === specsArr.length) {
      combinations.push({
        specValues: [...current]
      })
      return
    }
    specsArr[index].forEach(item => {
      cartesian(specsArr, [...current, item.name], index + 1)
    })
  }
  
  const valuesArr = validSpecs.map(s => s.values)
  cartesian(valuesArr)
  
  // 尝试保留已有组合的数据
  const existingMap = new Map<string, SpecCombination>()
  specCombinations.value.forEach(combo => {
    const key = combo.specValues.join('|')
    existingMap.set(key, combo)
  })
  
  specCombinations.value = combinations.map(combo => {
    const key = combo.specValues.join('|')
    const existing = existingMap.get(key)
    return existing || combo
  })
}

// 处理图片上传
const handleImageSubmit = (row: SpecCombination, url: string) => {
  row.image = url
  emitModelData()
}

// 触发数据更新
const emitModelData = () => {
  emit('update:modelValue', JSON.stringify(specs.value))
  emit('update:modelDataValue', JSON.stringify(specCombinations.value))
}

// 监听数据变化
watch([specs, specCombinations], () => {
  emitModelData()
}, { deep: true })
</script>

<style scoped lang="scss">
.spec-editor {
  margin-top: 20px;
}

.spec-header {
  margin-bottom: 15px;
}

.spec-item {
  margin-bottom: 20px;
  padding: 15px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
}

.spec-row {
  display: flex;
  align-items: center;
  margin-bottom: 10px;
}

.spec-value-row {
  margin-left: 20px;
  margin-bottom: 10px;
}

.spec-combinations {
  margin-top: 30px;
  
  h4 {
    margin: 20px 0 10px;
    font-size: 14px;
    font-weight: 600;
  }
}
</style>