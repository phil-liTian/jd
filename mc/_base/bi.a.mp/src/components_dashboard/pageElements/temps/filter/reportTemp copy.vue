<template>
  <el-form ref="ruleFormRef" :model="formData" :rules="rules" label-width="80px" size="large" style="margin-top: 50px" v-if="filterStep === 3">
    <el-form-item label="字段名称">
      <el-input v-model="formData.filterConfig.fieldName" style="width: 60%" disabled></el-input>
    </el-form-item>
    <el-form-item label="关联字段" prop="reportRelate">
      <el-tree
        class="report-tree"
        ref="treeRef"
        style="max-width: 600px"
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
            <el-select-v2
              v-if="!data.children && node.checked"
              v-model="data.value"
              filterable
              @change="treeSelect($event, data, node)"
              size="small"
              :options="data.datas"
              placeholder="请选择"
              style="width: 150px; margin-left: 15px"
            />
            <!-- <el-popover popper-class="grouppopover" placement="bottom-start" width="660" trigger="click" :visible="node.popVisible" :hide-after="0">
              <filterPopper
                v-if="node.popVisible"
                :groupdata="filterGroupData"
                @change-filtermame="(item) => changeFilterName(groupidx, item)"
                :rowindex="0"
                :filterTemp="filterItem.filterList"
                :operator="operator"
              />
              <template #reference>
                <el-button class="groupshowname unprimary" placeholder="请选择" plain @click="node.popVisible = !node.popVisible">
                  {{ row.showname }}
                  <b v-if="row.hassame" :class="row.category == 'event' ? 'evtattr' : 'etyattr'" v-text="row.category == 'event' ? '事件' : '实体'"></b>
                  <el-icon><CaretBottom /></el-icon>
                </el-button>
              </template>
            </el-popover> -->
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
import filterPopper from '@/components/search/filterPopper.vue'

const globalStore = storGlobal()
const { behaviorMeta, attributeMeta } = globalStore
const operator = globalStore.operator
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

interface Tree {
  id: number
  key: string
  wholeId: string
  label: string
  value: string
  children?: Tree[]
  datas?: any[]
  parentId: number
  parentLabel: string
  operator: string
  mode: string
  dataType: string
  code: string
  category: string
  eventID: string
}

const treeSelect = (val: any, data: any) => {
  const selectData = data.datas.find((f: { value: any }) => f.value === val)
  data.value = val
  data.code = val
  data.mode = selectData.mode
  data.operator = selectData.operator
  data.eventID = selectData.eventID
  data.dataType = selectData.dataType
  data.category = selectData.category
}

const dataSource = ref<Tree[]>([])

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
          category: m.category,
          prefilter: {
            operator: 'and',
            conditions: [
              {
                id: m.id,
                key: m.key,
                name: m.label,
                value: m.value,
                operator: m.operator,
                mode: m.mode,
                category: m.category,
                code: m.code,
                eventID: m.eventID,
                dataType: m.dataType,
              },
            ],
          },
        }))
    })
  }
  formData.reportRelate = reportRelate
  console.log(formData.reportRelate)
  await ruleFormRef.value.validate((valid: boolean, fields: any) => {
    emit('validate', valid, type)
  })
}

const findEntity = (val: string) => {
  let entity: any[] = attributeMeta
    .find((f) => f.code === val)
    ?.entities.filter((f) => f.dataType === filterDataType.value)
    .map((m: { name: any; code: any; category: any; dataType: any }) => ({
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
    const findEventData = element.events.find((f: { id: string }) => f.id + '' === val)
    findEventData?.propertyGroups.forEach((ele: any) => {
      ele.properties.forEach((e: any) => {
        if (e.dataType === filterDataType.value) {
          events.push({
            label: e.name,
            value: e.code,
            eventID: val ? [val] : null,
            category: e.category,
            dataType: e.dataType,
            operator: e.dataType === 'Date' ? 'day_between' : 'in',
            mode: e.dataType === 'Date' ? 'Normal' : '',
          })
        }
      })
    })
  })
  return events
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
  console.log(configData)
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
        const childDefinition = JSON.parse(ele.definition)
        if (ele.category === 'event') {
          childDefinition.parameter.events?.forEach((ele2: { id: string }) => {
            setDatas(ele2.id, data, element, ele.category, ele.id)
          })
        } else if (ele.category === 'entity') {
          setDatas(childDefinition.parameter.category, data, element, ele.category, ele.id)
        } else {
          data = filterJs.setDatas({ data, element, ele })
        }
      })
      dataSource.value.push(data)
    }
  })
  console.log(dataSource.value)
  if (formData.reportRelate.length > 0) {
    checkedNodes.value = []
    formData.reportRelate.forEach((element) => {
      element.dataSets.forEach((ele: any) => {
        checkedNodes.value.push(ele.prefilter.conditions[0].key)
      })
    })
  }
  console.log(checkedNodes.value)
}
const initFilterData = () => {
  return
  filterParam.value = {
    source: props.analysistype,
    eventIds: newids.map((x) => x.id),
    filter: filterparam.value,
  }
  filterGroupData.value = comV3Js.getgroupData(filterParam.value, 'Filter')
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
  console.log(childData.datas)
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
}
</style>
<style lang="scss">
.report-tree.el-tree {
  .el-tree-node {
    .el-tree-node__content {
      margin-top: 10px;
    }
  }
}
</style>
