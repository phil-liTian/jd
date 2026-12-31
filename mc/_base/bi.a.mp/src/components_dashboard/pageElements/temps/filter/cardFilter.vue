<template>
  <el-popover popper-class="grouppopover" placement="left" width="660" trigger="click" v-model:visible="propitem.popVisible" :hide-after="0">
    <filterPopper
      v-if="propitem.popVisible"
      :groupdata="filterGroupData"
      @change-filtermame="(item) => changeFilterName(item)"
      :rowindex="0"
      :filterTemp="[]"
      :operator="operator"
    />
    <template #reference>
      <el-button class="groupshowname unprimary" placeholder="请选择" size="small" plain :disabled="!filterGroupData.length">
        {{ nodedata.measure.showname }}
        <b v-if="propitem.hassame" :class="propitem.category == 'event' ? 'evtattr' : 'etyattr'" v-text="propitem.category == 'event' ? '事件' : '实体'"></b>
        <el-icon><CaretBottom /></el-icon>
      </el-button>
    </template>
  </el-popover>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import storGlobal from '@/stores/global'
import filterPopper from '@/components/search/filterPopper.vue'
const globalStore = storGlobal()
const operator = globalStore.operator
import comV3Js from '@/components/search/com_v3'
import filterJs from './filter'

const props = defineProps<{
  propitem?: any
  formData?: any
  filterDataType?: any
}>()
const nodedata = props.propitem.data
const filterGroupData = ref([])

const loadFilterData = async () => {
  let source = ''
  if (nodedata.source == 'event') {
    source = 'behavior'
  } else if (nodedata.source == 'entity' || nodedata.source == 'attribute') {
    source = 'attribute'
  } else if (nodedata.source == 'template') {
    source = nodedata.source
  } else if (nodedata.source == 'segment') {
    source = 'segmententity'
  } else if (nodedata.source == 'behavior') {
    source = 'behavior'
  }
  let filterParam = {
    source,
    eventIds: nodedata.eventIds,
  }
  if (source == 'template') {
    filterParam.usage = nodedata.templateUsage
  }
  const allGroupData = await comV3Js.getgroupData(filterParam, 'Filter')

  if (source == 'template') {
    filterGroupData.value = filterJs.initTemplateData(allGroupData, nodedata, props.filterDataType)
    const findDef = globalStore.templateList.find((t) => t.code == nodedata.templateCode)
    const findTimePicker = findDef && findDef.definition.components.find((c) => c.type == 'TimePicker')
    if (props.filterDataType && props.filterDataType == 'Date' && findTimePicker) {
      const carditem = {
        groupName: '卡片',
        child: [
          {
            groupCode: 'event',
            groupName: '卡片属性',
            properties: [
              {
                category: 'event',
                code: 'time',
                dataType: 'Date',
                name: '选择时间',
                usages: ['Filter'],
              },
            ],
          },
        ],
      }
      filterGroupData.value.unshift(carditem)
    }
  } else {
    filterGroupData.value = allGroupData
      .map((x) => {
        const newchild = x.child
          .map((c) => {
            const newxproperties = c.properties.filter((p) => p.dataType == props.filterDataType)
            return {
              ...c,
              properties: newxproperties,
            }
          })
          .filter((c) => c.properties.length)
        return {
          ...x,
          child: newchild,
        }
      })
      .filter((x) => x.child.length)
  }

  let allProperties = []
  filterGroupData.value.forEach((x) => {
    x.child.forEach((c) => {
      allProperties = allProperties.concat(c.properties)
    })
  })
}

const changeFilterName = (item) => {
  nodedata.measure.category = item[0].category
  nodedata.measure.dataType = item[0].dataType
  nodedata.measure.mode = item[0].dataType === 'Date' ? 'Normal' : ''
  nodedata.measure.operator = item[0].dataType === 'Date' ? 'day_between' : 'in'
  nodedata.measure.code = item[0].code
  nodedata.measure.showname = item[0].showname
  props.propitem.popVisible = false
}

const init = () => {
  // 如果没有选择属性 取第一个
  if (!nodedata.measure.code && allProperties.length) {
    const findpPropertie = allProperties[0]
    nodedata.measure = {
      operator: findpPropertie.dataType === 'Date' ? 'day_between' : 'in',
      mode: findpPropertie.dataType === 'Date' ? 'Normal' : '',
      dataType: findpPropertie.dataType,
      category: findpPropertie.category,
      code: findpPropertie.code,
    }
    nodedata.measure.showname = findpPropertie.name
  } else if (allProperties.length) {
    const findpPropertie = allProperties.find((x) => x.code == nodedata.measure.code)
    nodedata.measure.showname = (findpPropertie && findpPropertie.name) || ''
  }
}

onMounted(() => {
  loadFilterData()
})
</script>

<style lang="scss" scoped></style>
