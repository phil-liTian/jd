<template>
  <el-form ref="ruleFormRef" :model="formData.filterConfig" :rules="rules" label-width="80px" style="margin-top: 50px" v-if="filterStep === 2">
    <el-form-item label="字段名称" prop="fieldName">
      <el-input v-model="formData.filterConfig.fieldName" placeholder="请输入字段名称" style="width: 60%" clearable></el-input>
    </el-form-item>
    <el-form-item label="筛选项" prop="filterOption" style="margin-top: -15px">
      <div class="my-4 flex items-center text-sm">
        <el-radio-group v-model="formData.filterConfig.filterOption" class="ml-4">
          <el-radio value="0">联想字段</el-radio>
          <el-radio value="1">关键字</el-radio>
        </el-radio-group>
      </div>
    </el-form-item>
    <el-form-item v-if="formData.filterConfig.filterOption === '0'" style="margin-top: -15px" prop="filterName">
      <el-select v-model="formData.filterConfig.filterName" placeholder="请选择" style="width: 20%" @change="filterNameChange">
        <el-option value="entity" label="实体"></el-option>
        <el-option value="event" label="事件"></el-option>
      </el-select>
    </el-form-item>
    <div style="display: flex">
      <el-form-item v-if="formData.filterConfig.filterOption === '0'" style="margin-top: -10px; width: 58%" prop="filterCode1">
        <el-select-v2
          v-if="formData.filterConfig.filterName"
          v-model="formData.filterConfig.filterCode1"
          :options="formData.filterConfig.filterName === 'entity' ? attributeMetaList : behaviorMetaList"
          @change="filterCode1Change"
          placeholder="请选择"
          clearable
          style="margin-right: 10px"
          filterable
        />
      </el-form-item>
      <el-form-item v-if="formData.filterConfig.filterOption === '0'" style="margin-top: -10px; width: 39%" prop="filterCode2" label-width="0">
        <el-select-v2
          v-if="formData.filterConfig.filterCode1"
          v-model="formData.filterConfig.filterCode2"
          filterable
          :options="filterCode2List"
          @change="filterCode2Change"
          placeholder="请选择"
          clearable
        />
      </el-form-item>
    </div>
    <el-form-item v-if="formData.filterConfig.filterOption == '1'" prop="keywords" style="margin-top: -25px">
      <div>
        <div class="flex gap-2">
          <el-tag v-for="item in formData.filterConfig.keywords" type="warning" style="margin-right: 10px" closable :key="item" @close="handleClose(item)">{{
            item
          }}</el-tag>
        </div>
        <div style="width: 100%; margin-top: 10px">
          <el-input v-model="keyWord" placeholder="请输入关键字" style="width: 100%" clearable @change="keyWordInput"></el-input>
        </div>
      </div>
    </el-form-item>
    <el-form-item label="选择类型" prop="selectType" style="margin-top: -10px">
      <div class="my-4 flex items-center text-sm">
        <el-radio-group v-model="formData.filterConfig.selectType" class="ml-4">
          <el-radio value="0">单选</el-radio>
          <el-radio value="1">多选</el-radio>
        </el-radio-group>
      </div>
    </el-form-item>
    <el-form-item label="显示样式" prop="dispalyType" style="margin-top: -20px">
      <div class="my-4 flex items-center text-sm">
        <el-radio-group v-model="formData.filterConfig.dispalyType" class="ml-4" fill="#ff8500" text-color="#ff8500">
          <el-radio value="0">下拉框</el-radio>
          <el-radio value="1">{{ formData.filterConfig.selectType == '0' ? '单选按钮' : '复选框' }}</el-radio>
          <el-radio value="2">按钮栏</el-radio>
        </el-radio-group>
      </div>
    </el-form-item>
    <el-form-item label="缺省文案" prop="defaultCont" v-if="formData.filterConfig.dispalyType === '0'" style="margin-top: -20px">
      <el-input v-model="formData.filterConfig.defaultCont" placeholder="如“请选择”" style="width: 60%" clearable></el-input>
    </el-form-item>
    <!-- <el-form-item label="显示“全部”选项" prop="showAll">
          <el-switch v-model="formData.showAll" class="ml-2" style="--el-switch-on-color: #ff8500;" />
        </el-form-item> -->
    <el-form-item label="显示名称" prop="showName" style="margin-top: -10px">
      <el-switch v-model="formData.filterConfig.showName" class="ml-2" style="--el-switch-on-color: #ff8500" />
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref, computed } from 'vue'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

import metadataJs from '@/script/metadataModules/index.js'

const { behaviorMeta, attributeMeta } = globalStore
const behaviorMetaList = ref([])
const attributeMetaList = ref([])
const filterCode2List = ref([])
const checkedNodes = ref([])
const ruleFormRef = ref()

const props = defineProps<{
  propcontent?: any
  filterStep: Number
}>()
const keyWord = ref('')
const formData = reactive({
  filterType: 'select',
  filterConfig: {
    fieldName: '', //字段名称
    filterOption: '0', //筛选项 0字段联想 1关键字
    filterName: 'entity',
    category: '',
    dataType: '',
    eventIDs: '',
    code: '',
    filterCode1: '',
    filterCode2: '',
    keywords: [], //关键字集合
    selectType: '0', //选择类型 0单选 1多选
    dispalyType: '0', //显示样式 0下拉框 1单选按钮 2按钮栏
    defaultCont: '', //默认文案
    showAll: false, //显示全部选项
    showName: false, //显示名称
    filterWidth: '',
  },
  reportRelate: [], //关联报表及字段
  location: 'Dashboard',
})
const rules = reactive({
  fieldName: [{ required: true, trigger: 'change', message: '请输入字段名称' }],
  filterOption: [{ required: true, trigger: 'change', message: '请选择筛选项' }],
  filterCode2: [{ required: true, trigger: 'change', message: '请选择联想字段' }],
  keywords: [{ required: true, trigger: 'change', message: '请至少添加一个关键字' }],
})

const validate = async () => {
  await ruleFormRef.value.validate((valid: boolean, fields: any) => {
    emit('validate', valid)
  })
}

const keyWordInput = (val: any) => {
  if (val) {
    formData.filterConfig.keywords.push(val)
  }
  keyWord.value = ''
}
const filterNameChange = () => {
  formData.filterConfig.filterCode1 = null
  formData.filterConfig.filterCode2 = null
  formData.filterConfig.eventIDs = ''
  formData.filterConfig.category = ''
  formData.filterConfig.dataType = ''
  formData.filterConfig.code = ''
}
const filterCode1Change = async (val: any) => {
  formData.filterConfig.filterCode2 = null
  formData.filterConfig.code = ''
  filterCode2List.value = []
  if (formData.filterConfig.filterName === 'entity') {
    filterCode2List.value = JSON.parse(JSON.stringify(await findEntity(val)))
  }
  if (formData.filterConfig.filterName === 'event') {
    formData.filterConfig.eventIDs = val
    filterCode2List.value = JSON.parse(JSON.stringify(findEvents(val)))
  }
}
const filterCode2Change = (val: any) => {
  const data = filterCode2List.value.find((f) => f.value === val)
  formData.filterConfig.category = data.category
  formData.filterConfig.dataType = data.dataType
  formData.filterConfig.code = val
}

const findEntity = async (val: string) => {
  let event = attributeMeta.find((f) => f.code === val)
  event = await metadataJs.ensureHasDetail(event, { source: 'attribute' })

  let entity: any[] = event?.entities.map((m: { name: any; code: any; category: any; dataType: any }) => ({
    label: m.name,
    value: m.code,
    category: m.category,
    dataType: m.dataType,
    operator: m.dataType === 'Date' ? 'day_between' : 'in',
    mode: m.dataType === 'Date' ? 'Normal' : '',
  }))
  return entity
}

const findEvents = (val: string) => {
  let events: any[] = []
  behaviorMeta.forEach((element) => {
    const findEventData = element.events
      .find((f: { id: string }) => f.id + '' === val)
      ?.propertyGroups.find((f: { groupCode: string }) => f.groupCode === 'event')
      ?.properties.map((m: { name: any; code: any; category: any; dataType: any }) => ({
        label: m.name,
        value: m.code,
        eventID: val ? [val] : null,
        category: m.category,
        dataType: m.dataType,
        operator: m.dataType === 'Date' ? 'day_between' : 'in',
        mode: m.dataType === 'Date' ? 'Normal' : '',
      }))
    events = findEventData ? findEventData : events
  })
  return events
}
const handleClose = (tag: string) => {
  formData.filterConfig.keywords.splice(formData.filterConfig.keywords.indexOf(tag), 1)
}

const emit = defineEmits(['update:modelValue', 'update:filterType', 'update:filterStep', 'validate'])

const initMetaData = () => {
  attributeMeta.forEach((element) => {
    attributeMetaList.value.push({
      label: element.name,
      value: element.code,
    })
  })
  behaviorMeta.forEach((element) => {
    element.events.forEach((ele: { name: any; id: string }) => {
      behaviorMetaList.value.push({
        label: ele.name,
        value: ele.id + '',
      })
    })
  })
}

onMounted(() => {
  initMetaData()
  if (props.propcontent) {
    const content = JSON.parse(JSON.stringify(props.propcontent))
    formData.filterConfig.filterName = content.filterConfig.filterName
    filterCode1Change(content.filterConfig.filterCode1)
    Object.assign(formData, content)
  }
})

const exportParam = () => {
  if (formData.filterConfig.filterOption === '0') {
    formData.filterConfig.keywords = []
  } else {
    formData.filterConfig.filterName = ''
    formData.filterConfig.filterCode1 = ''
    formData.filterConfig.filterCode2 = ''
    formData.filterConfig.eventIDs = ''
    formData.filterConfig.category = ''
    formData.filterConfig.dataType = ''
    formData.filterConfig.code = ''
  }
  return formData
}

const initReportRelate = (data) => {
  formData.reportRelate = JSON.parse(JSON.stringify(data))
}

const reductionFormData = () => {
  Object.assign(formData, {
    filterType: 'select',
    filterConfig: {
      fieldName: '', //字段名称
      filterOption: '0', //筛选项 0字段联想 1关键字
      filterName: 'entity',
      category: '',
      dataType: '',
      eventIDs: '',
      code: '',
      filterCode1: '',
      filterCode2: '',
      keywords: [], //关键字集合
      selectType: '0', //选择类型 0单选 1多选
      dispalyType: '0', //显示样式 0下拉框 1单选按钮 2按钮栏
      defaultCont: '', //默认文案
      showAll: false, //显示全部选项
      showName: false, //显示名称
      filterWidth: '',
    },
    reportRelate: [], //关联报表及字段
    location: 'Dashboard',
  })
}

defineExpose({ exportParam, validate, initReportRelate, reductionFormData })
</script>

<style lang="scss" scoped>
.custom-tree-node {
  flex: 1;
  display: flex;
  align-items: center;
  font-size: 14px;
  padding-right: 8px;
}
</style>
