<template>
  <!--  筛选  -->
  <div class="searchItem search-filter">
    <div class="search-title">
      <h3>筛选</h3>
      <i v-if="showFilterData && showFilterData.filters.length" class="highcolor1 curpointer iconfont iconshezhi" @click="addFilter" />
    </div>
    <div v-if="showFilterData && showFilterData.filters.length" class="searchItem-data" @click="addFilter">
      <filterMini :key="filterminikey" :propsfilter="showFilterData" />
    </div>
    <div v-if="!showFilterData || !(showFilterData && showFilterData.filters.length)" class="searchItem-nodata" @click="addFilter">
      <i class="iconfont iconjia2"></i>
      <span>筛选条件</span>
    </div>

    <el-dialog class="thmemBottomMenu minw1100" title="筛选" v-model="dialogFilter" width="60%">
      <filterMain
        v-show="dialogFilter"
        :key="dialogFilter + '1'"
        ref="filtermainRef"
        :analysistype="analysistype"
        :paramfilter="filterParam"
        :eventlist="eventlist"
        :filterGroupData="filterGroupData"
        :showFilterList="showFilterData"
      />
      <div class="dialog-footer">
        <el-button class="cancel" @click="dialogFilter = false">取 消</el-button>
        <el-button class="cancel" @click="reset">重 置</el-button>
        <el-button type="primary" @click="save">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import filterMain from './filterMain.vue'
import filterMini from './filterMini.vue'
import comV3Js from '@/components/search/com_v3'
import filterJS from './filter'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const { behaviorMeta, attributeMeta } = globalStore

/**
 * 查询
 */

const props = defineProps<{
  analysistype?: any
  propfilter?: any
  eventsList?: any
}>()
const emit = defineEmits(['eventchange'])

const filterparam = ref()
const showFilterData = ref()
const filterminikey = ref(1)
const dialogFilter = ref(false)
const filterParam = ref()
const eventlist = ref([])
const filterGroupData = ref([])
const filtermainRef = ref(null)

const init = async () => {
  if (props.propfilter && !props.propfilter.filters && props.propfilter.conditions) {
    filterparam.value = {
      operator: 'and',
      filters: [props.propfilter],
    }
  } else {
    filterparam.value = props.propfilter
  }

  const newids = props.eventsList.map((item) => {
    const newid = item.split('_')[1] || item
    const id = props.analysistype == 'behavior' ? newid && Number(newid) : newid
    return {
      id,
      metaType: item.split('_')[0],
    }
  })
  filterParam.value = {
    source: props.analysistype,
    eventIds: newids.map((x) => x.id),
    filter: filterparam.value,
  }
  eventlist.value = newids.map((item) => {
    let fidevent = ''
    if (item.metaType == 'behavior') {
      behaviorMeta.find((x) => {
        fidevent = x.events.find((ev) => ev.id == item.id)
        return fidevent
      })
    } else if (item.metaType == 'entity') {
      fidevent = attributeMeta.find((ev) => ev.code == item.id)
    }
    if (fidevent) return fidevent
  })
  filterGroupData.value = await comV3Js.getgroupData(filterParam.value, 'Filter')
  setTimeout(() => {
    if (filterparam.value) {
      showFilterData.value = filterJS.recompileFilter(filterGroupData.value, filterparam.value)
    }
  }, 100)
}
const addFilter = () => {
  if (!props.eventsList.length) {
    ElMessage({
      message: '请选择数据集',
      type: 'error',
    })
    return
  }
  dialogFilter.value = true
}
const reset = () => {
  filtermainRef.value.reset()
}
const save = () => {
  showFilterData.value = filtermainRef.value.exportFilterTemp()
  filterminikey.value++
  dialogFilter.value = false
}

const exportParam = () => {
  let param = ''
  if (filtermainRef.value) {
    param = filtermainRef.value.exportfilter()
  } else {
    param = filterparam.value
  }
  return param
}

onMounted(() => {
  init()
})
defineExpose({ exportParam })
</script>

<style lang="scss" scoped></style>
