<template>
  <el-row justify="space-between" style="margin-bottom: 10px">
    <div>
      <el-button style="margin-top: 10px" class="addBtn" type="primary" link @click="handleAdd">+ 第三方权益</el-button>
    </div>
  </el-row>

  <div class="coupon-groups">
    <div class="coupon-item" v-for="(item, index) in form.thirdBenefitList" :key="index">
      <div class="title">
        <span class="name"> {{ item.benefitName ? '【' + item.benefitName + '】' : '' }}{{ item.benefitCode }} </span>
        <el-popconfirm v-if="!readonly" title="是否确认删除" placement="bottom-start" @confirm="handleDelete(index)">
          <template #reference>
            <el-icon size="18" style="cursor: pointer">
              <Close />
            </el-icon>
          </template>
        </el-popconfirm>
      </div>
      <div class="content" v-if="item.benefitParams?.length > 0">
        <div class="content-item" v-for="(item2, index2) in item.benefitParams" :key="index2">
          {{ item2.desc }}：
          <el-popover v-if="!readonly" placement="bottom-start" :width="280" trigger="click" :visible="editingIndex === index && editingIndex2 === index2">
            <template #reference>
              <el-button @click="handleEditClick(index, index2)" style="font-size: 12px; vertical-align: baseline" type="primary" link>
                {{ item2.value }}
                <el-icon><i-ep-EditPen /></el-icon>
              </el-button>
            </template>
            <div>
              <div style="margin-bottom: 12px; font-weight: 500; color: #303133">编辑 {{ item2.desc }}</div>
              <el-input
                v-if="getEditInputType(getValType(item.benefitCode, item2.name)) === 'int'"
                v-model="editingValue"
                v-input.int
                :placeholder="`请输入${item2.desc}`"
                size="small"
                style="width: 100%; margin-bottom: 12px"
                clearable
              />
              <el-input
                v-else-if="getEditInputType(getValType(item.benefitCode, item2.name)) === 'float'"
                v-model="editingValue"
                v-input.float="2"
                :placeholder="`请输入${item2.desc}`"
                size="small"
                style="width: 100%; margin-bottom: 12px"
                clearable
              />
              <el-input v-else v-model="editingValue" :placeholder="`请输入${item2.desc}`" size="small" style="width: 100%; margin-bottom: 12px" clearable />
              <div style="text-align: right">
                <el-button size="small" @click="handleEditCancel">取消</el-button>
                <el-button type="primary" size="small" @click="handleEditConfirm(index, index2)">确定</el-button>
              </div>
            </div>
          </el-popover>
        </div>
      </div>
    </div>
  </div>

  <div style="margin-top: 10px; font-size: 14px">
    <div class="dis_flex"><el-checkbox v-model="hasCheck" label="发放次数限制" @change="handleCheckBox"></el-checkbox></div>
    <template v-if="hasCheck">
      <div style="margin-top: 10px">
        每人
        <el-select v-model="form.limitCycle" style="width: 100px">
          <el-option v-for="(item, index) in optionsLimitCycle" :key="index" :label="item.label" :value="item.value"></el-option>
        </el-select>
        可发放 <el-input style="width: 60px" v-model.number="form.cycleLimitTimes" v-input.int clearable></el-input> 次
      </div>
      <div style="margin-top: 10px">
        每人 活动期间 可发放 <el-input v-model.number="form.limitTimes" v-input.int style="width: 60px" clearable></el-input> 次
      </div>
    </template>
  </div>

  <Dialog ref="dialogRef" :selectData="form.thirdBenefitList.map((item) => item.benefitCode)" @confirm="handleSelect"></Dialog>
</template>

<script setup lang="ts">
import { ref, computed, watch, reactive, inject } from 'vue'
import Dialog from './Dialog/index.vue'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const dialogRef = ref<any>(null)
const hasCheck = ref(false)

// 编辑功能相关的响应式数据
const editingValue = ref('')
const editingIndex = ref(-1)
const editingIndex2 = ref(-1)

const injectReadonly = inject('readonly') as any
const readonly = computed(() => injectReadonly?.value || false)

const form = computed({
  get() {
    return props.modelValue || { thirdBenefitList: [], limitCycle: 'day', cycleLimitTimes: 0, limitTimes: 0 }
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

watch(
  () => form.value,
  (value) => {
    if (value?.cycleLimitTimes > 0 || value?.limitTimes > 0 || hasCheck.value) {
      hasCheck.value = true
    } else {
      hasCheck.value = false
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const optionsLimitCycle = reactive([
  {
    label: '每日',
    value: 'day',
  },
  {
    label: '每周',
    value: 'week',
  },
  {
    label: '每月',
    value: 'month',
  },
  {
    label: '每季度',
    value: 'season',
  },
  {
    label: '每年',
    value: 'year',
  },
])

const handleDelete = (index: number) => {
  form.value.thirdBenefitList.splice(index, 1)
}

const handleAdd = () => {
  dialogRef.value?.showData?.()
}

const handleSelect = (e: any) => {
  const { id, name, customParams, requestMap } = e
  const customParamsFilterData = customParams
    ? customParams
        .filter((item: any) => item.behavior === 1)
        .map((item: any) => ({
          name: item.name,
          desc: item.desc,
          value: item.value,
        }))
    : []
  const requestMapFilterData = requestMap
    ? requestMap
        .filter((item: any) => item.behavior === 1)
        .map((item: any) => ({
          name: item.thirdName,
          desc: item.desc,
          value: item.innerName,
        }))
    : []
  // benefitParams 不存 valType，改为组件内缓存维护
  saveValTypes(id, requestMap)
  form.value.thirdBenefitList.push({
    benefitCode: id,
    benefitName: name,
    benefitParams: [...customParamsFilterData, ...requestMapFilterData],
  })
}

// valType 缓存：键为 benefitCode + 参数名，不污染 benefitParams 数据结构
const valTypeMap = ref<Record<string, string>>({})

const getValType = (benefitCode?: string, name?: string) => {
  if (!benefitCode || !name) return undefined
  return valTypeMap.value[`${benefitCode}__${name}`]
}

// 从权益配置的 requestMap 中提取 valType 存入缓存；customParams 不返回 valType，默认 string（缓存未命中即 string）
const saveValTypes = (benefitCode: string, requestMap: any[]) => {
  requestMap?.forEach((item: any) => {
    if (item.valType) {
      valTypeMap.value[`${benefitCode}__${item.thirdName}`] = item.valType
    }
  })
}

// 根据 valType 获取编辑输入框类型
const getEditInputType = (valType?: string) => {
  switch (valType) {
    case 'long':
      return 'int'
    case 'double':
      return 'float'
    default:
      return 'string'
  }
}

// 编辑功能处理函数
const handleEditClick = (index: number, index2: number) => {
  editingIndex.value = index
  editingIndex2.value = index2
  editingValue.value = form.value.thirdBenefitList[index].benefitParams[index2].value
}

const handleEditConfirm = (index: number, index2: number) => {
  // 保存编辑的值
  form.value.thirdBenefitList[index].benefitParams[index2].value = editingValue.value
  // 重置编辑状态
  editingIndex.value = -1
  editingIndex2.value = -1
  editingValue.value = ''
}

const handleEditCancel = () => {
  // 取消编辑，重置编辑状态
  editingIndex.value = -1
  editingIndex2.value = -1
  editingValue.value = ''
}

const handleCheckBox = (value: any) => {
  if (!value) {
    form.value.limitCycle = 'day'
    form.value.cycleLimitTimes = 0
    form.value.limitTimes = 0
  }
}
</script>

<style lang="scss" scoped></style>
