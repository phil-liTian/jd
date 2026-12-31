<template>
  <el-form ref="ruleFormRef" :model="formData" :rules="rules" label-width="80px" style="margin-top: 50px" v-if="filterStep === 3">
    <el-form-item label="字段名称">
      <el-input v-model="formData.filterConfig.fieldName" style="width: 60%" disabled></el-input>
    </el-form-item>
    <el-form-item label="关联字段" prop="reportRelate">
      <el-tree
        class="report-tree"
        ref="treeRef"
        :data="dataSource"
        empty-text=""
        node-key="key"
        :default-checked-keys="checkedNodes"
        show-checkbox
        default-expand-all
        :expand-on-click-node="false"
      >
        <template #default="{ node, data }">
          <span class="custom-tree-node">
            <span>{{ node.label }}</span>
            <cardFilter v-if="!data.children && node.checked" :propitem="node" :formData="formData" :filterDataType="filterDataType" />
          </span>
        </template>
      </el-tree>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref, computed } from 'vue'
import storGlobal from '@/stores/global'
import { inject } from 'vue'
import filterJs from './filter'
import comV3Js from '@/components/search/com_v3'
import cardFilter from './cardFilter.vue'

const globalStore = storGlobal()
const { behaviorMeta, attributeMeta } = globalStore
const operator = globalStore.operator

// 联动 初始根据卡片类型 得到tree

const behaviorMetaList = ref([])
const attributeMetaList = ref([])
const checkedNodes = ref([])
const ruleFormRef = ref()
const bookmarksList = inject('bookmarksList')
const reportHeight = ref()
const filterDataType = ref()
const treeRef = ref(null)

const filterParam = ref()
const filterGroupData = ref([])

const dataSource = ref([])

const props = defineProps({
  filterStep: Number,
})
const formData = reactive({
  filterType: '',
  filterConfig: {
    fieldName: '', //字段名称
    filterWidth: '',
  },
  reportRelate: [], //关联报表及字段
  location: 'Dashboard',
})
const rules = reactive({
  reportRelate: [{ required: true, trigger: 'change', message: '请选择关联报表引用的数据集字段' }],
})

const validate = async (type: any) => {
  const checkedNodes = treeRef.value.getCheckedNodes()
  const halfCheckedNodes = treeRef.value.getHalfCheckedNodes()
  let reportRelate = []
  reportRelate = checkedNodes
    .filter((f) => f.children?.length > 0)
    .map((m) => ({
      id: m.id,
      name: m.label,
      dataSets: [],
    }))
  reportRelate = reportRelate.concat(
    halfCheckedNodes.map((m) => ({
      id: m.id,
      name: m.label,
      dataSets: [],
    })),
  )
  if (reportRelate.length > 0) {
    reportRelate.forEach((element) => {
      element.dataSets = checkedNodes
        .filter((f) => f.parentId == element.id)
        .map((m) => ({
          id: m.wholeId,
          name: m.label,
          category: m.measure.category,
          prefilter: {
            operator: 'and',
            conditions: [
              {
                name: m.label,
                value: m.value,
                operator: m.measure.operator,
                mode: m.measure.mode,
                category: m.measure.category,
                code: m.measure.code,
                eventID: m.source == 'entity' ? null : m.eventIDs,
                dataType: m.measure.dataType,
              },
            ],
          },
        }))
        .filter((x) => x.prefilter.conditions[0].code)
    })
  }
  formData.reportRelate = reportRelate
  await ruleFormRef.value.validate((valid: boolean, fields: any) => {
    emit('validate', valid, type)
  })
}

const emit = defineEmits(['update:modelValue', 'update:filterStep', 'validate'])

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

  initFilterData()
}

const initData = (configData) => {
  Object.assign(formData, JSON.parse(JSON.stringify(configData)))
  filterDataType.value = formData.filterConfig.dataType
  filterDataType.value = formData.filterType === 'select' && formData.filterConfig.filterOption === '1' ? 'String' : filterDataType.value
  filterDataType.value = formData.filterType === 'date' ? 'Date' : filterDataType.value
  filterDataType.value = formData.filterType === 'condition' ? 'String' : filterDataType.value
  dataSource.value = []
  bookmarksList.value.forEach((element: { category: string; id: any; name: any; definition: string }) => {
    if (element.category === 'complexreport') {
      let data = {
        id: element.id,
        label: element.name,
        children: [],
      }
      const definition = JSON.parse(element.definition)
      definition.parameter.dataSets.forEach((ele: { category: string; definition: string; id: string }) => {
        data = filterJs.setDatas({ data, element, ele, formData })
      })
      dataSource.value.push(data)
    }
  })
  if (formData.reportRelate.length > 0) {
    checkedNodes.value = []
    formData.reportRelate.forEach((element) => {
      element.dataSets.forEach((ele: any) => {
        checkedNodes.value.push(ele.id)
      })
    })
  }
}
const initFilterData = async () => {
  return
  filterParam.value = {
    source: props.analysistype,
    eventIds: newids.map((x) => x.id),
    filter: filterparam.value,
  }
  filterGroupData.value = await comV3Js.getgroupData(filterParam.value, 'Filter')
}

onMounted(() => {
  initMetaData()
  reportHeight.value = document.body.clientHeight - 350
})

const setDatas = (val: any, data: any, element: any, category: string, id: string) => {
  const childData = {
    id: val,
    key: element.id + '' + val,
    label:
      category === 'entity' ? attributeMetaList.value.find((f) => f.value === val + '').label : behaviorMetaList.value.find((f) => f.value === val + '').label,
    parentId: element.id,
    parentLabel: element.name,
    value: null,
    datas: [],
    eventID: category === 'entity' ? null : [val],
    mode: '',
    operator: '',
    dataType: '',
    code: '',
    category: '',
    wholeId: id,
  }
  childData.datas = category === 'entity' ? JSON.parse(JSON.stringify(findEntity(val))) : JSON.parse(JSON.stringify(findEvents(val + '')))
  childData.value = childData.datas[0].value
  childData.mode = childData.datas[0].mode
  childData.operator = childData.datas[0].operator
  childData.category = childData.datas[0].category
  childData.dataType = childData.datas[0].dataType
  childData.code = childData.datas[0].value
  const i = formData.reportRelate.findIndex((f) => f.id === element.id)
  if (i > -1) {
    const idx = formData.reportRelate[i].dataSets.findIndex((f: { id: string }) => f.id === childData.wholeId)
    if (idx > -1) {
      const selectData = childData.datas.find((f) => f.value === formData.reportRelate[i].dataSets[idx].prefilter.conditions[0].value)
      childData.value = selectData.value
      childData.operator = selectData.operator
      childData.mode = selectData.mode
      childData.dataType = selectData.dataType
      childData.category = selectData.category
      childData.code = selectData.value
    }
  }
  data.children.push(childData)
}

const exportParam = () => {
  return formData
}

defineExpose({ exportParam, validate, initData })
</script>

<style lang="scss" scoped>
.custom-tree-node {
  flex: 1;
  display: flex;
  align-items: center;
  font-size: 14px;
  padding-right: 8px;
  > span {
    margin-right: 5px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}
</style>
<style lang="scss">
.report-tree.el-tree {
  width: 100%;
  .el-tree-node {
    .el-tree-node__content {
      margin: 4px 0 6px;
    }
    .custom-tree-node {
      width: calc(100% - 100px);
    }
  }
}
</style>
