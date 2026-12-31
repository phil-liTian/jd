<template>
  <el-dialog v-model="showProxy" center title="规格编辑" width="1400px">
    <el-divider />
    <el-form label-width="120" ref="ruleFormRef" :model="innerFormData" :rules="rules">
      <!-- 规格项目列表 -->
      <el-form-item label="规格项目：">
        <div class="spec-list">
          <div v-for="(spec, specIndex) in innerFormData.specs" :key="specIndex" class="spec-item">
            <div class="spec-row">
              <span class="spec-label">规格{{ specIndex + 1 }}：</span>
              <el-input 
                v-model="spec.name" 
                placeholder="请输入规格名称（如：颜色、尺寸）" 
                style="width: 200px; margin-right: 10px"
                maxlength="20"
                :clearable="!isEditModeExistingSpec(specIndex)"
                @input="handleSpecNameInput(specIndex)"
                @blur="generateCombinations"
              />
              <el-button v-if="canRemoveSpec(specIndex)" type="danger" link @click="removeSpec(specIndex)">删除</el-button>
              <el-checkbox 
                v-if="specIndex === 0"
                v-model="spec.hasImage" 
                style="margin-left: 15px;"
              >
                配置图片
              </el-checkbox>
            </div>
            
            <div class="spec-values">
              <span class="spec-label">规格值：</span>
              <div class="value-list">
                <div v-for="(value, valueIndex) in spec.values" :key="valueIndex" class="value-item">
                  <el-input 
                    v-model="value.name" 
                    placeholder="规格值" 
                    style="width: 120px; margin-right: 10px"
                    maxlength="15"
                    :clearable="!isEditModeExistingSpecValue(specIndex, valueIndex)"
                    @input="handleSpecValueInput(specIndex, valueIndex)"
                    @blur="handleSpecValueBlur(specIndex, valueIndex)"
                  />
                  <mcCropper 
                    v-if="spec.hasImage"
                    :options="{ ...imageOptions, initImgUrl: value.image, autoCropWidth: 640, autoCropHeight: 640, fixedNumber: [640, 640], content: '建议尺寸：640x640px，图片格式支持：PNG、JPG、JPEG；最大支持4M'}"
                    @submit="(e) => handleSpecValueImageSubmit(value, e)"
                    :key="`${specIndex}-${valueIndex}`"
                    style="display: inline-block; vertical-align: middle; margin-right: 10px;"
                  />
                  <el-button v-if="canRemoveSpecValue(specIndex, valueIndex)" type="danger" link @click="removeSpecValue(specIndex, valueIndex)">删除</el-button>
                </div>
              </div>
              <el-button type="primary" link @click="addSpecValue(specIndex)" :disabled="isShanGao && spec.values.length >= 1">+ 添加规格值</el-button>
            </div>
          </div>
        </div>
        <el-button
          type="primary"
          @click="addSpec"
          style="margin-top: 10px"
          :disabled="innerFormData.specs.length >= 2 || disableAddSpec"
        >+ 添加规格项目</el-button>
      </el-form-item>
      
      <!-- 规格组合表格 -->
      <el-form-item label="规格组合：" v-if="specCombinations.length > 0">
        <!-- 批量设置区域 -->
        <div class="batch-set-area">
          <span>批量设置：</span>
          <div class="tools-btnArea">
            <el-button type="primary" link @click="showBatchSet(1)">价格</el-button>
            <el-button type="primary" link @click="showBatchSet(2)">库存</el-button>
          </div>
          <!-- 批量设置表单 -->
          <div class="tools-input" v-if="batchSetType > 0">
            <!-- 批量设置价格 -->
            <span class="pl_batchPrice" v-if="batchSetType === 1">
              划线价：
              <el-input-number 
                v-model="batchFormData.marketPrice" 
                :min="0.01" 
                :precision="2" 
                :max="9999999"
                controls-position="right"
                style="width: 140px; margin: 0 5px;"
              />
              <el-text type="danger">元</el-text>
              成本价：
              <el-input-number 
                v-model="batchFormData.costPrice" 
                :min="0.01" 
                :precision="2" 
                :max="9999999"
                controls-position="right"
                style="width: 140px; margin: 0 5px;"
              />
              <el-text type="danger">元</el-text>
              销售价：
              <el-input-number 
                v-model="batchFormData.sumPrice" 
                :min="0.01" 
                :precision="2" 
                :max="9999999"
                controls-position="right"
                style="width: 140px; margin: 0 5px;"
                @change="handleBatchSumPriceChange"
              />
              <el-text type="danger">元</el-text>
              需支付：
              <el-input-number 
                v-model="batchFormData.price" 
                :min="0" 
                :precision="2" 
                :max="batchFormData.sumPrice || 0"
                controls-position="right"
                style="width: 140px; margin: 0 5px;"
                @change="handleBatchPriceChange"
              />
              <el-text type="danger">元</el-text>
              <span v-if="!isGroup">
                积分：
                <el-input-number 
                  v-model="batchFormData.point" 
                  :min="0" 
                  :precision="0" 
                  :max="9999999"
                  :disabled="true"
                  controls-position="right"
                  style="width: 140px; margin: 0 5px;"
                />
                <el-text type="danger"> 积分</el-text>
              </span>
            </span>
            <!-- 批量设置库存 -->
            <el-input-number
              v-else-if="batchSetType === 2"
              v-model="batchFormData.stock"
              :min="1"
              :precision="0"
              :max="9999999"
              placeholder="请输入库存"
              controls-position="right"
              style="width: 150px; margin-right: 10px;"
            />
            <el-button type="primary" @click="applyBatchSet">确定</el-button>
            <el-button @click="cancelBatchSet">取消</el-button>
          </div>
        </div>
        
        <el-table 
          :data="specCombinations" 
          border 
          style="width: 100%; margin-top: 10px;"
          max-height="400"
          :row-key="(row) => row.specValues.join('|')"
          :span-method="tableSpanMethod"
        >
          <el-table-column 
            v-for="(spec, index) in innerFormData.specs" 
            :key="index"
            :label="spec.name" 
            :prop="`spec${index}`"
            min-width="120"
          >
            <template #default="{ row }">
              <div style="display: flex; align-items: center; gap: 6px;">
               <span>{{ row.specValues[index] }}</span>
                <!-- 规格1且已配置图片时展示对应规格值的图片 -->
                <el-image
                  v-if="index === 0 && spec.hasImage && getSpecValueImage(index, row.specValues[0])"
                  :src="formatImgUrl(getSpecValueImage(index, row.specValues[0]))"
                  style="width: 40px; height: 40px; border-radius: 4px; flex-shrink: 0;margin: 8px;"
                  fit="cover"
                  :preview-src-list="[formatImgUrl(getSpecValueImage(index, row.specValues[0]))]"
                  preview-teleported
                />
              </div>
            </template>
          </el-table-column>
          <el-table-column label="商品编码" width="150">
            <template #default="{ row }">
              <el-input 
                v-model="row.code" 
                placeholder="请输入编码" 
                maxlength="30"
                clearable
              />
            </template>
          </el-table-column>
          <el-table-column label="划线价（元）" width="230">
            <template #default="{ row, $index }">
              <el-input-number
                v-model="row.marketPrice"
                :min="0"
                :precision="2"
                :max="9999999"
                controls-position="right"
                style="width: 200px"
                :key="`market-${row.specValues.join('-')}`"
              />
            </template>
          </el-table-column>
          <el-table-column label="成本价（元）" width="230">
            <template #default="{ row, $index }">
              <el-input-number
                v-model="row.costPrice"
                :min="0"
                :precision="2"
                :max="9999999"
                controls-position="right"
                style="width: 200px"
                :key="`cost-${row.specValues.join('-')}`"
              />
            </template>
          </el-table-column>
          <el-table-column label="销售价（元）" width="230">
            <template #default="{ row, $index }">
              <el-input-number
                v-model="row.sumPrice"
                :min="0"
                :precision="2"
                :max="9999999"
                :disabled="isGroup"
                controls-position="right"
                style="width: 200px"
                @change="handleSumPriceChange(row)"
                :key="`sum-${row.specValues.join('-')}`"
              />
            </template>
          </el-table-column>
          <el-table-column label="需支付（元）" width="230">
            <template #default="{ row, $index }">
              <el-input-number
                v-model="row.price"
                :min="0"
                :precision="2"
                :max="row.sumPrice || 9999999"
                :disabled="isGroup"
                controls-position="right"
                style="width: 200px"
                @change="handlePriceChange(row)"
                :key="`price-${row.specValues.join('-')}`"
              />
            </template>
          </el-table-column>
          <el-table-column v-if="!isGroup" label="积分" width="230">
            <template #default="{ row, $index }">
              <el-input-number 
                v-model="row.point" 
                :precision="0"
                :max="9999999"
                :disabled="true"
                controls-position="right"
                style="width: 200px"
                :key="`point-${row.specValues.join('-')}`"
              />
            </template>
          </el-table-column>
          <el-table-column label="库存" width="140">
            <template #default="{ row }">
              <el-input-number
                v-model="row.stock"
                :min="0"
                :precision="0"
                :max="9999999"
                controls-position="right"
                style="width: 110px"
              />
            </template>
          </el-table-column>
          <el-table-column label="默认" width="80" align="center">
            <template #default="{ row }">
              <el-radio 
                v-model="row.isDefault" 
                :value="true"
                @change="handleDefaultChange(row)"
              />
            </template>
          </el-table-column>
          <el-table-column label="是否销售" width="100" align="center">
            <template #default="{ row }">
              <el-switch 
                v-model="row.isSale" 
                active-text="是"
                inactive-text="否"
                @change="handleIsSaleChange(row)"
              />
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      
      <el-form-item v-else>
        <el-text type="info">请先添加规格项目和规格值，系统将自动生成规格组合</el-text>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="sureHandler('sure')">确定</el-button>
      <el-button @click="sureHandler('cancel')">取消</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { useVModel } from '@vueuse/core'
import { ElMessage } from 'element-plus'
import { mcCropper } from 'mc_cropper_v3'
import store from '@/store'
import { formatImgUrl } from '@/utils/img'

interface SpecValue {
  id?: number
  name: string
  image?: string
}

interface Spec {
  id?: number
  name: string
  hasImage?: boolean
  values: SpecValue[]
}

interface SpecCombination {
  specID?: number
  code?: string
  marketPrice?: number
  costPrice?: number
  sumPrice?: number
  price?: number
  point?: number
  stock?: number
  specValues: string[]
  option1ID?: number
  option2ID?: number
  option3ID?: number
  isDefault?: boolean
  isSale?: boolean
}

interface Props {
  show: Boolean
  formData?: {
    specs: Spec[]
    specCombinations: SpecCombination[]
  }
  imageOptions?: any
  isGroup?: boolean
  editMode?: boolean // 编辑/复制模式：已有规格和规格值不可删除
  isShanGao?: boolean // 山高权益平台：限制只能添加1个规格和1个规格值
  disableAddSpec?: boolean // 编辑模式：禁止新增规格项目（不影响规格值的添加）
}

const props = withDefaults(defineProps<Props>(), {
  imageOptions: () => ({}),
  isGroup: false,
  editMode: false,
  isShanGao: false,
  disableAddSpec: false
})

const emit = defineEmits(['update:show', 'update:formData'])

const showProxy = useVModel(props, 'show', emit)
const formDataProxy = useVModel(props, 'formData', emit)

const ruleFormRef = ref()

const innerFormData = ref<{
  specs: Spec[]
  specCombinations: SpecCombination[]
}>({
  specs: [],
  specCombinations: []
})

// 规则校验
const rules = {
  // 可根据需要添加表单校验规则
}

// 编辑模式下记录原始规格结构（用于判断哪些规格/规格值不可删除）
const originalSpecCount = ref(0)
const originalSpecValueCounts = ref<number[]>([])

// 批量设置状态
const batchSetType = ref<number>(0) // 0:不显示, 1:价格, 2:库存
const batchFormData = ref({
  marketPrice: undefined,
  costPrice: undefined,
  sumPrice: undefined,
  price: undefined,
  point: undefined,
  stock: undefined
})

// 商场配置
const mallConfig = computed(() => store.getters.mallConfig || {})

// 计算规格组合
const specCombinations = computed(() => {
  return innerFormData.value.specCombinations
})

// 监听外部数据变化
watch(
  () => formDataProxy.value,
  (newVal) => {
    if (newVal) {
      innerFormData.value.specs = JSON.parse(JSON.stringify(newVal.specs || []))
      innerFormData.value.specCombinations = JSON.parse(JSON.stringify(newVal.specCombinations || []))
      // 编辑模式下记录原始规格结构
      if (props.editMode && originalSpecCount.value === 0 && newVal.specs?.length > 0) {
        originalSpecCount.value = newVal.specs.length
        originalSpecValueCounts.value = newVal.specs.map((s: any) => (s.values || []).length)
      }
    }
  },
  { immediate: true, deep: true }
)

// 判断规格项是否可删除（编辑模式下已有规格不可删除）
const canRemoveSpec = (specIndex: number): boolean => {
  if (!props.editMode) return true
  return specIndex >= originalSpecCount.value
}

// 判断规格值是否可删除（编辑模式下已有规格值不可删除）
const canRemoveSpecValue = (specIndex: number, valueIndex: number): boolean => {
  if (!props.editMode) return true
  if (specIndex >= originalSpecCount.value) return true
  return valueIndex >= (originalSpecValueCounts.value[specIndex] || 0)
}

// 判断是否为编辑模式下已有的规格项（禁用 clearable）
const isEditModeExistingSpec = (specIndex: number): boolean => {
  if (!props.editMode) return false
  return specIndex < originalSpecCount.value
}

// 判断是否为编辑模式下已有的规格值（禁用 clearable）
const isEditModeExistingSpecValue = (specIndex: number, valueIndex: number): boolean => {
  if (!props.editMode) return false
  if (specIndex >= originalSpecCount.value) return false
  return valueIndex < (originalSpecValueCounts.value[specIndex] || 0)
}

// 添加规格项目
const addSpec = () => {
  // 编辑模式下禁止新增规格项目
  if (props.disableAddSpec) {
    ElMessage.warning('编辑模式下不允许新增规格项目')
    return
  }
  // 最多添加两个规格项目
  if (innerFormData.value.specs.length >= 2) {
    ElMessage.warning('最多只能添加两个规格项目')
    return
  }

  innerFormData.value.specs.push({
    name: '',
    hasImage: false,  // 默认不显示图片上传
    values: []
  })
  generateCombinations()
}

// 删除规格项目
const removeSpec = (index: number) => {
  innerFormData.value.specs.splice(index, 1)
  generateCombinations()
}

// 添加规格值
const addSpecValue = (specIndex: number) => {
  // 山高权益平台：每个规格最多只能添加1个规格值
  if (props.isShanGao && innerFormData.value.specs[specIndex].values.length >= 1) {
    ElMessage.warning('山高权益平台每个规格最多只能添加1个规格值')
    return
  }
  innerFormData.value.specs[specIndex].values.push({
    name: ''
  })
  // 不再在这里调用 generateCombinations，因为会在失去焦点时自动处理
}

// 删除规格值
const removeSpecValue = (specIndex: number, valueIndex: number) => {
  innerFormData.value.specs[specIndex].values.splice(valueIndex, 1)
  generateCombinations()  // 删除时仍然需要重新生成组合
}

// 生成规格组合（笛卡尔积）
const generateCombinations = () => {
  const validSpecs = innerFormData.value.specs.filter(s => s.name && s.values.some(v => v.name))

  if (validSpecs.length === 0) {
    innerFormData.value.specCombinations = []
    return
  }

  const valuesArr = validSpecs.map(s => s.values.filter(v => v.name))

  if (valuesArr.some(arr => arr.length === 0)) {
    innerFormData.value.specCombinations = []
    return
  }

  // 笛卡尔积生成所有新组合（记录索引以便编辑模式下按位置匹配）
  const combinations: (SpecCombination & { _indices?: number[] })[] = []
  const cartesianWithIndex = (specsArr: SpecValue[][], current: string[] = [], indices: number[] = [], index: number = 0) => {
    if (index === specsArr.length) {
      combinations.push({ specValues: [...current], _indices: [...indices] })
      return
    }
    specsArr[index].forEach((item, itemIdx) => {
      cartesianWithIndex(specsArr, [...current, item.name], [...indices, itemIdx], index + 1)
    })
  }
  cartesianWithIndex(valuesArr)

  // 精确匹配 map（旧维度完整 key）
  const exactMap = new Map<string, SpecCombination>()
  innerFormData.value.specCombinations.forEach(combo => {
    exactMap.set(combo.specValues.join('|'), combo)
  })

  // 编辑模式下，建立按组合顺序索引的旧数据 map，用于规格值文字修改后仍能匹配到旧数据
  // 思路：笛卡尔积按相同的 spec 顺序生成，旧的第 N 个组合对应新的第 N 个组合（位置对应）
  const oldComboByOrderIndex = new Map<number, SpecCombination>()
  if (props.editMode && innerFormData.value.specCombinations.length > 0) {
    const oldCombos = innerFormData.value.specCombinations
    oldCombos.forEach((combo, i) => {
      oldComboByOrderIndex.set(i, combo)
    })
  }

  const oldDim = innerFormData.value.specCombinations.length > 0
    ? innerFormData.value.specCombinations[0].specValues.length
    : 0
  const newDim = validSpecs.length

  // 前缀合并 map：key = 前 newDim 个规格值拼接，value = 同前缀的所有旧组合
  // 用于：规格维度减少时（newDim < oldDim）合并旧数据
  const prefixGroupMap = new Map<string, SpecCombination[]>()
  if (newDim < oldDim) {
    innerFormData.value.specCombinations.forEach(combo => {
      const prefixKey = combo.specValues.slice(0, newDim).join('|')
      if (!prefixGroupMap.has(prefixKey)) {
        prefixGroupMap.set(prefixKey, [])
      }
      prefixGroupMap.get(prefixKey)!.push(combo)
    })
  }

  // 前缀继承 map：key = 前 oldDim 个规格值拼接，value = 旧组合
  // 用于：规格维度增加时（newDim > oldDim）继承旧数据到新组合
  const prefixInheritMap = new Map<string, SpecCombination>()
  if (newDim > oldDim && oldDim > 0) {
    innerFormData.value.specCombinations.forEach(combo => {
      const prefixKey = combo.specValues.slice(0, oldDim).join('|')
      // 只取第一条（避免重复，正常情况下旧维度下 key 唯一）
      if (!prefixInheritMap.has(prefixKey)) {
        prefixInheritMap.set(prefixKey, combo)
      }
    })
  }

  innerFormData.value.specCombinations = combinations.map(combo => {
    const exactKey = combo.specValues.join('|')
    const exact = exactMap.get(exactKey)

    if (exact) {
      const result: SpecCombination = { ...exact, specValues: [...combo.specValues] }
      validSpecs.forEach((_, idx) => { (result as any)[`spec${idx}`] = combo.specValues[idx] })
      return result
    }

    // 编辑模式下：按笛卡尔积顺序索引匹配旧数据（仅当规格值数量未变时使用，用于规格值文字修改后仍能保留对应的价格/库存/编码等）
    if (props.editMode && combo._indices) {
      // 只有旧组合数量与新组合数量相同时才使用顺序索引匹配（说明只是改了文字没有新增/删除规格值）
      const oldComboCount = oldComboByOrderIndex.size
      if (oldComboCount === combinations.length) {
        let orderIdx = 0
        const dims = valuesArr.map(arr => arr.length)
        for (let d = 0; d < combo._indices.length; d++) {
          let multiplier = 1
          for (let dd = d + 1; dd < dims.length; dd++) {
            multiplier *= dims[dd]
          }
          orderIdx += combo._indices[d] * multiplier
        }
        const oldByOrder = oldComboByOrderIndex.get(orderIdx)
        if (oldByOrder) {
          const result: SpecCombination = {
            ...oldByOrder,
            specValues: [...combo.specValues],
          }
          validSpecs.forEach((_, idx) => { (result as any)[`spec${idx}`] = combo.specValues[idx] })
          return result
        }
      }
    }

    // 规格维度减少：将同前缀的多条旧组合合并为一条
    if (newDim < oldDim) {
      const group = prefixGroupMap.get(exactKey)
      if (group && group.length > 0) {
        const first = group[0]
        // 库存：求和；价格/编码等字段：取第一条
        const mergedStock = group.reduce((sum, c) => sum + (c.stock || 0), 0)
        const result: SpecCombination = {
          ...first,
          specValues: [...combo.specValues],
          stock: mergedStock,
          isDefault: first.isDefault,
        }
        validSpecs.forEach((_, idx) => { (result as any)[`spec${idx}`] = combo.specValues[idx] })
        return result
      }
    }

    // 规格维度增加：用旧的前缀 key（前 oldDim 个维度）继承旧数据，新增的维度无数据
    if (newDim > oldDim && oldDim > 0) {
      const prefixKey = combo.specValues.slice(0, oldDim).join('|')
      const inherited = prefixInheritMap.get(prefixKey)
      if (inherited) {
        const result: SpecCombination = {
          ...inherited,
          specValues: [...combo.specValues],
          // 新增维度的组合不继承 isDefault，由后面的逻辑统一处理
          isDefault: false,
          isSale: true,
        }
        validSpecs.forEach((_, idx) => { (result as any)[`spec${idx}`] = combo.specValues[idx] })
        return result
      }
    }

    // 全新组合（无任何可继承的旧数据）- 新增规格的组合字段为空
    const result: SpecCombination = {
      specValues: [...combo.specValues],
      code: '',
      marketPrice: undefined,
      costPrice: undefined,
      sumPrice: undefined,
      price: undefined,
      point: undefined,
      stock: undefined,
      isDefault: false,
      isSale: true
    }
    validSpecs.forEach((_, idx) => { (result as any)[`spec${idx}`] = combo.specValues[idx] })
    return result
  })

  // 清理临时 _indices 字段
  innerFormData.value.specCombinations.forEach(c => {
    delete (c as any)._indices
  })

  // 确保始终有且只有一条默认：优先保留原有 isDefault=true 的行；若无则设第一条为默认
  const hasDefault = innerFormData.value.specCombinations.some(c => c.isDefault)
  if (!hasDefault && innerFormData.value.specCombinations.length > 0) {
    innerFormData.value.specCombinations[0].isDefault = true
    innerFormData.value.specCombinations[0].isSale = true
  }
}

// 表格合并规格1列（仅合并第一列，即规格1，当有多个规格维度时）
const tableSpanMethod = ({ rowIndex, columnIndex }: { rowIndex: number; columnIndex: number }) => {
  // 只合并第一列（规格1），且至少有2个规格维度
  if (columnIndex !== 0 || innerFormData.value.specs.length < 2) {
    return { rowspan: 1, colspan: 1 }
  }
  const combos = innerFormData.value.specCombinations
  const currentVal = combos[rowIndex]?.specValues?.[0]
  // 如果和上一行相同，则被合并（隐藏）
  if (rowIndex > 0 && combos[rowIndex - 1]?.specValues?.[0] === currentVal) {
    return { rowspan: 0, colspan: 0 }
  }
  // 计算当前值连续��现的行数
  let span = 1
  for (let r = rowIndex + 1; r < combos.length; r++) {
    if (combos[r]?.specValues?.[0] === currentVal) {
      span++
    } else {
      break
    }
  }
  return { rowspan: span, colspan: 1 }
}

// 根据规格索引和规格值名称获取对应图片
const getSpecValueImage = (specIndex: number, valueName: string): string => {
  const spec = innerFormData.value.specs[specIndex]
  if (!spec) return ''
  const found = spec.values.find(v => v.name === valueName)
  return found?.image || ''
}

// 处理规格值图片上传
const handleSpecValueImageSubmit = (value: SpecValue, e: any) => {
  value.image = e.fullPath || ''
}

// 处理默认规格变化：选中默认时，清除其他行的默认，且强制该行 isSale=true
const handleDefaultChange = (row: SpecCombination) => {
  innerFormData.value.specCombinations.forEach(combo => {
    combo.isDefault = combo === row
  })
  if (row.isDefault) {
    row.isSale = true
  }
}

// 处理是否销售变化：默认行不可取消销售
const handleIsSaleChange = (row: SpecCombination) => {
  if (row.isDefault && !row.isSale) {
    ElMessage.warning('默认SKU不可隐藏销售')
    row.isSale = true
  }
}

// 规格值输入实时拦截：过滤单引号、双引号、英文逗号
const handleSpecValueInput = (specIndex: number, valueIndex: number) => {
  const spec = innerFormData.value.specs[specIndex]
  const original = spec.values[valueIndex].name
  const filtered = original.replace(/['",]/g, '')
  if (filtered !== original) {
    spec.values[valueIndex].name = filtered
    ElMessage.warning('规格值不能包含单引号、双引号或英文逗号')
  }
}

// 规格名称输入拦截：实时过滤超出 20 个字符（maxlength 已限制，此处做双重保障）
const handleSpecNameInput = (specIndex: number) => {
  const spec = innerFormData.value.specs[specIndex]
  if (spec.name.length > 20) {
    spec.name = spec.name.slice(0, 20)
    ElMessage.warning('规格名称不能超过 20 个字符')
  }
  // 编辑模式下已有规格名称不允许清空
  if (isEditModeExistingSpec(specIndex) && !spec.name.trim()) {
    ElMessage.warning('编辑模式下规格名称不能为空')
    // 从原始数据恢复
    const originalSpec = formDataProxy.value?.specs?.[specIndex]
    if (originalSpec) {
      spec.name = originalSpec.name
    }
  }
}

// 处理规格值失去焦点：检测同一规格内重复值；所有规格值均不允许引号和英文逗号
const handleSpecValueBlur = (specIndex: number, valueIndex: number) => {
  const spec = innerFormData.value.specs[specIndex]
  const current = spec.values[valueIndex].name.trim()
  
  // 编辑模式下已有规格值不允许清空
  if (isEditModeExistingSpecValue(specIndex, valueIndex) && !current) {
    ElMessage.warning('编辑模式下规格值不能为空')
    // 从原始数据恢复
    const originalSpec = formDataProxy.value?.specs?.[specIndex]
    const originalValue = originalSpec?.values?.[valueIndex]
    if (originalValue) {
      spec.values[valueIndex].name = originalValue.name
    }
    return
  }
  
  if (!current) {
    generateCombinations()
    return
  }
  // 所有规格值均不允许单引号或双引号
  if (current.includes("'") || current.includes('"')) {
    ElMessage.warning('规格值不能包含单引号或双引号')
    spec.values[valueIndex].name = ''
    generateCombinations()
    return
  }
  // 所有规格值均不允许英文逗号
  if (current.includes(',')) {
    ElMessage.warning('规格值不能包含英文逗号')
    spec.values[valueIndex].name = ''
    generateCombinations()
    return
  }
  const isDuplicate = spec.values.some(
    (v, idx) => idx !== valueIndex && v.name.trim() === current
  )
  if (isDuplicate) {
    ElMessage.warning(`规格值"${current}"已存在，请勿重复添加`)
    spec.values[valueIndex].name = ''
  }
  generateCombinations()
}

// ---- 精度计算工具函数（严格对应 priceUtil.js） ----
const accAdd = (arg1: number, arg2: number): number => {
  let r1 = 0, r2 = 0
  try { r1 = arg1.toString().split('.')[1].length } catch { r1 = 0 }
  try { r2 = arg2.toString().split('.')[1].length } catch { r2 = 0 }
  const m = Math.pow(10, Math.max(r1, r2))
  return (Math.round(arg1 * m) + Math.round(arg2 * m)) / m
}
const accSub = (arg1: number, arg2: number): number => {
  let r1 = 0, r2 = 0
  try { r1 = arg1.toString().split('.')[1].length } catch { r1 = 0 }
  try { r2 = arg2.toString().split('.')[1].length } catch { r2 = 0 }
  const m = Math.pow(10, Math.max(r1, r2))
  const n = r1 >= r2 ? r1 : r2
  return parseFloat(((arg1 * m - arg2 * m) / m).toFixed(n))
}
const accMul = (arg1: number, arg2: number): number => {
  const s1 = arg1.toString(), s2 = arg2.toString()
  const n1 = s1.split('.')[1]?.length ?? 0
  const n2 = s2.split('.')[1]?.length ?? 0
  const n = n1 + n2
  return Number(s1.replace('.', '')) * Number(s2.replace('.', '')) / Math.pow(10, n)
}
const accDiv = (arg1: number, arg2: number): number => {
  const s1 = arg1.toString(), s2 = arg2.toString()
  const n1 = s1.split('.')[1]?.length ?? 0
  const n2 = s2.split('.')[1]?.length ?? 0
  const n = n1 - n2
  const result = Number(s1.replace('.', '')) / Number(s2.replace('.', ''))
  return n >= 0 ? result / Math.pow(10, n) : result * Math.pow(10, -n)
}

// 对应 priceUtil.js setPrice：根据 sumPrice 修正 price，确保积分必须是整数
// 规则：
//   price=0 → 不修正（全积分）
//   sumPrice < 1 → price = sumPrice（全金额，不计积分）
//   sumPrice >= 1 且有小数 → price 整数部分 + sumPrice 小数部分
//   sumPrice >= 1 且无小数 → price 取整
const normalizePrice = (sumPrice: number, price: number): number => {
  if (price === 0) return 0
  if (sumPrice < 1) return sumPrice
  const sumStr = sumPrice.toString()
  const dotIdx = sumStr.indexOf('.')
  if (dotIdx >= 0) {
    const decimal = parseFloat('0.' + sumStr.split('.')[1])
    return accAdd(Math.floor(price), decimal)
  }
  return Math.floor(price)
}

// 对应 priceUtil.js convertToBonus：计算积分
// 积分 = ceil((sumPrice - price) / productMoney * productBonus)
const convertToBonus = (row: SpecCombination) => {
  const productMoney = mallConfig.value?.ProductMoney
  const productBonus = mallConfig.value?.ProductBonus
  if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) return

  const sumPrice = row.sumPrice ?? 0
  let price = row.price ?? 0

  if (price > sumPrice) {
    ElMessage.warning('需支付金额不能大于该规格的销售价')
    row.price = sumPrice
    row.point = 0
    return
  }

  price = normalizePrice(sumPrice, price)
  row.price = price

  const point = Math.ceil(accMul(accDiv(accSub(sumPrice, price), productMoney), productBonus))
  row.point = point
}

// 处理销售价变化
const handleSumPriceChange = (row: SpecCombination) => {
  // 填写销售价后，需支付默认展示为销售价（仅当需支付未填写时）
  if (row.sumPrice !== undefined && row.price === undefined) {
    row.price = row.sumPrice
  }
  if ((row.price ?? 0) > (row.sumPrice ?? 0)) {
    row.price = row.sumPrice
  }
  convertToBonus(row)
}

// 处理需支付变化
const handlePriceChange = (row: SpecCombination) => {
  convertToBonus(row)
}

// 批量设置：对应 convertToBonus 逻辑
const convertToBonusBatch = () => {
  const productMoney = mallConfig.value?.ProductMoney
  const productBonus = mallConfig.value?.ProductBonus
  if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) return

  const sumPrice = batchFormData.value.sumPrice ?? 0
  let price = batchFormData.value.price ?? 0

  if (price > sumPrice) {
    ElMessage.warning('需支付金额不能大于该规格的销售价')
    batchFormData.value.price = sumPrice
    batchFormData.value.point = 0
    return
  }

  price = normalizePrice(sumPrice, price)
  batchFormData.value.price = price

  const point = Math.ceil(accMul(accDiv(accSub(sumPrice, price), productMoney), productBonus))
  batchFormData.value.point = point
}

// 处理批量设置销售价变化
const handleBatchSumPriceChange = () => {
  // 填写销售价后，需支付默认展示为销售价（仅当需支付未填写时）
  if (batchFormData.value.sumPrice !== undefined && batchFormData.value.price === undefined) {
    batchFormData.value.price = batchFormData.value.sumPrice
  }
  if ((batchFormData.value.price ?? 0) > (batchFormData.value.sumPrice ?? 0)) {
    batchFormData.value.price = batchFormData.value.sumPrice
  }
  convertToBonusBatch()
}

// 处理批量设置需支付变化
const handleBatchPriceChange = () => {
  convertToBonusBatch()
}

// 显示批量设置
const showBatchSet = (type: number) => {
  batchSetType.value = type
  // 重置批量设置数据
  batchFormData.value = {
    marketPrice: undefined,
    costPrice: undefined,
    sumPrice: undefined,
    price: undefined,
    point: undefined,
    stock: undefined
  }
}

// 取消批量设置
const cancelBatchSet = () => {
  batchSetType.value = 0
}

// 应用批量设置
const applyBatchSet = () => {
  if (batchSetType.value === 1) {
    innerFormData.value.specCombinations.forEach(combo => {
      if (batchFormData.value.marketPrice !== undefined) combo.marketPrice = batchFormData.value.marketPrice
      if (batchFormData.value.costPrice !== undefined) combo.costPrice = batchFormData.value.costPrice
      if (batchFormData.value.sumPrice !== undefined) combo.sumPrice = batchFormData.value.sumPrice
      if (batchFormData.value.price !== undefined) combo.price = batchFormData.value.price
      convertToBonus(combo)
    })
  } else if (batchSetType.value === 2) {
    if (batchFormData.value.stock !== undefined) {
      innerFormData.value.specCombinations.forEach(combo => {
        combo.stock = batchFormData.value.stock
      })
    }
  }
  batchSetType.value = 0
  ElMessage.success('批量设置成功')
}

// 确认/取消处理
const sureHandler = async (type: string) => {
  if (type === 'sure') {
    // 校验规格名称不能为空
    for (let i = 0; i < innerFormData.value.specs.length; i++) {
      if (!innerFormData.value.specs[i].name.trim()) {
        ElMessage.warning(`请输入规格${i + 1}的名称`)
        return
      }
      for (let j = 0; j < innerFormData.value.specs[i].values.length; j++) {
        if (!innerFormData.value.specs[i].values[j].name.trim()) {
          ElMessage.warning(`请输入规格${i + 1}的第${j + 1}个规格值`)
          return
        }
      }
    }
    
    // 触发数据更新
    emit('update:formData', JSON.parse(JSON.stringify(innerFormData.value)))
    showProxy.value = false
  } else {
    showProxy.value = false
  }
}
</script>

<style scoped lang="scss">
.spec-list {
  width: 100%;
}

.spec-item {
  margin-bottom: 20px;
  padding: 15px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  background-color: #f9f9f9;
}

.spec-row {
  display: flex;
  align-items: center;
  margin-bottom: 10px;
}

.spec-label {
  font-weight: 600;
  color: #606266;
  min-width: 80px;
}

.spec-values {
  margin-left: 20px;
  padding-top: 10px;
  border-top: 1px solid #e4e7ed;
}

.value-list {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-bottom: 10px;
}

.value-item {
  display: flex;
  align-items: center;
}

// 批量设置区域样式
.batch-set-area {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  margin-bottom: 10px;
  padding: 10px;
  background-color: #f5f7fa;
  border-radius: 4px;
  
  .tools-btnArea {
    display: flex;
    gap: 5px;
    margin-left: 10px;
  }
  
  .tools-input {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 5px;
    margin-left: 15px;
    
    .pl_batchPrice {
      display: flex;
      align-items: center;
      flex-wrap: wrap;
      gap: 5px;
    }
  }
}

:deep(.el-dialog__body) {
  max-height: 70vh;
  overflow-y: auto;
}
</style>