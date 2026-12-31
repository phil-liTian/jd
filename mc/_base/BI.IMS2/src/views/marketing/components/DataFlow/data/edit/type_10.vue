<template>
  <el-form ref="ruleformRef" :model="form" label-width="auto" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="分支方式：">
      <el-radio-group v-model="form.abTestGroup.mode">
        <el-radio style="margin-right: 7px" v-for="(item, index) in typeList" :key="index" :label="item.label" :value="item.value"></el-radio>
      </el-radio-group>
    </el-form-item>
    <template v-if="form.abTestGroup.mode === 1">
      <el-row v-for="(item, index) in form.abTestGroup.digits" :key="index">
        <el-form-item :label="'分支' + (index + 1) + '：'">
          <el-input
            v-model.number="form.abTestGroup.digits[index]"
            clearable
            style="width: 88px"
            v-input.int
            @input="handleInput"
            :disabled="form.abTestGroup.digits.length > 1 && index === form.abTestGroup.digits.length - 1"
          ></el-input
          >&nbsp;%
          <el-button v-if="form.abTestGroup.digits.length > 2" type="primary" link @click="handleDelete(index, 1)">
            <el-icon><i-ep-Close /></el-icon>
          </el-button>
        </el-form-item>
      </el-row>
      <el-form-item label=" ">
        <el-button type="primary" link @click="handleAdd">+ 添加分支</el-button>
      </el-form-item>
    </template>
  </el-form>
</template>

<script setup lang="ts">
import _common from '../../utils/index'
import _ from 'lodash'
import commonJS from '@/scripts/common'
import init_type_data from '../../init_type_data'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  modelValue: any
  data: any
  isShow: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
  data: {},
  isShow: false,
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const injectWorkflowData = inject('workflowData')
const workflowData = computed(() => injectWorkflowData.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const typeList = reactive([{ label: '按百分比', value: 1 }])

const getNodeCountByType = (type) => {
  return workflowDataSubmit.value.filter((item) => item.type === type).length
}

const getLastDigit = () => {
  const totalNum = form.value.abTestGroup.digits.reduce((total, currentValue, currentIndex, arr) => {
    if (currentIndex === arr.length - 1) {
      return +total + 0
    } else {
      return +total + currentValue
    }
  }, 0)
  let lastDigitIndex = form.value.abTestGroup.digits.length - 1
  let lastDigitNum = 100 - totalNum
  form.value.abTestGroup.digits[lastDigitIndex] = lastDigitNum > 0 ? lastDigitNum : 0 // 给最后一个分支赋值
}

const handleDelete = (index, type) => {
  if (readonly.value) return
  form.value.abTestGroup.digits.splice(index, 1)
  props.data.children.splice(index, 1)
  getLastDigit()
  // 更新索引
  props.data.children.forEach((item, index) => {
    item.index = index + 1
  })
  // 更新节点数据
  _common.updateNextChildrenParentId(workflowData.value)
}

const handleAdd = () => {
  if (readonly.value) return
  const totalNum = form.value.abTestGroup.digits.reduce((total, currentValue) => {
    return +total + currentValue
  }, 0)
  const lastDigitNum = 100 - totalNum
  form.value.abTestGroup.digits.push(lastDigitNum > 0 ? lastDigitNum : 0)
  addABNode()
}

const addABNode = async () => {
  const hasUuids = workflowDataSubmit.value.map((item) => item.id)
  const d_7 = init_type_data.find((item) => item.type === 7)?.data || {}
  const id = await commonJS.getUuid(hasUuids)
  props.data.children.push({
    id,
    parentId: [props.data.id],
    type: 7,
    title: `发资源${getNodeCountByType(7)}`,
    index: props.data.children.length + 1,
    nodeType: 'normal',
    parentNodeType: 'ab',
    children: [],
    config: _.cloneDeep(d_7),
    isNewNode: true,
  })

  // 更新节点数据
  _common.updateNextChildrenParentId(workflowData.value)
}

const validateForm = (cb: any) => {
  const someIsNull = form.value.abTestGroup.digits.some((item) => ['', 0].includes(item))
  const totalNum = form.value.abTestGroup.digits.reduce((total, currentValue) => {
    return +total + currentValue
  }, 0)
  if (totalNum !== 100) {
    ElMessage.error('所有分支总百分比必须等于100')
  } else if (someIsNull) {
    ElMessage.error('每条分支占比必须大于0')
  } else {
    cb()
  }
}

const handleInput = () => {
  getLastDigit()
}

defineExpose({
  validateForm,
})
</script>

<style lang="scss" scoped></style>
