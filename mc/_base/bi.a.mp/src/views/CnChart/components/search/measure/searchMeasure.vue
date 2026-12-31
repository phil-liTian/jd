<template>
  <!--  指标-->
  <div class="searchItem search-measure">
    <div class="search-title">
      <h3>指标</h3>
    </div>
    <div class="measure-list">
      <VueDraggable class="drag-list" v-model="showFieldsList" draggable=".dragitem" handle=".dragrank" @update="dragupdate">
        <div class="measure-item dragitem" v-for="(mea, midx) in showFieldsList" :key="mea.timestamp">
          <div class="drag-icon dragrank"><i class="iconfont icontuozhuai" /></div>
          <el-popover
            v-model:visible="mea.visible"
            popper-class="mea-drag-pop nopadding"
            placement="bottom-start"
            width="110"
            trigger="click"
            :hide-after="0"
            @hide="hidepopoper"
          >
            <operates
              v-if="mea.visible"
              :fieldsList="showFieldsList"
              :field="mea"
              @changemea="(newOperateObj) => changemea(midx, newOperateObj)"
              @changeitem="(newitem) => changeitem(midx, newitem)"
              @changecustomitem="(newitem) => changecustomitem(midx, newitem)"
              @hidepoper="() => hidepoper(midx)"
            />
            <template #reference>
              <div class="mea-drag-pop-main drag-r dis_flex">
                <div class="data-type">
                  <i class="iconfont" :class="dataTypeIconDicts[mea.dataType] || 'iconAa'" />
                </div>
                <el-tooltip
                  v-model="mea.showTooltip"
                  popper-class="search-field-popper measure-field-popper"
                  placement="right-start"
                  :open-delay="0"
                  :transition="''"
                  :disabled="(mea.operateObj.aggname ? mea.name.length + mea.operateObj.aggname.length < 17 : mea.name.length < 17) && !mea.description"
                >
                  <template #content>
                    <div v-if="!(mea.operateObj.aggname ? mea.name.length + mea.operateObj.aggname.length < 17 : mea.name.length < 17)">
                      {{ eventsList && eventsList.length == 1 && mea.eventname ? mea.eventname + '的' : '' }}{{ mea.name }} {{ mea.operateObj.aggname }}
                    </div>
                    <div>{{ mea.description }}</div>
                  </template>
                  <div
                    class="mea-name"
                    @mouseleave="mea.showTooltip = !mea.showTooltip"
                    :style="{
                      width: `calc(100% - ${'24px'})`,
                    }"
                  >
                    <div class="name wordellipsis">
                      {{ mea.name }}
                    </div>
                    <div class="agg" v-if="mea.operateObj && mea.operateObj.aggname">
                      {{ mea.operateObj.aggname }}
                    </div>
                  </div>
                </el-tooltip>
                <div class="icon-caret">
                  <span class="close-btn">
                    <el-icon><Close @click="delmea(midx)" /></el-icon>
                  </span>
                  <el-icon><CaretBottom /></el-icon>
                </div>
              </div>
            </template>
          </el-popover>
        </div>
      </VueDraggable>
    </div>
    <VueDraggable
      class="dragAreato"
      :class="{
        dashedArea: isMove || (showFieldsList && showFieldsList.length),
        canMoveIn: isMove,
        unMoveIn: !unMove,
        isEmpty: !(showFieldsList && showFieldsList.length),
      }"
      v-model="checkFields"
      :group="dragoptions.group"
      :filter="dragoptions.filter"
      :sort="dragoptions.sort"
      dragtotype="measure"
    >
      <div class="undrag dragAreaInfos" v-if="!(showFieldsList && showFieldsList.length)">
        <img src="@/assets/images/emptys/dragto.png" alt="" />
        <span>拖到这里</span>
      </div>
      <div class="undrag dragAreaInfos_part" v-if="showFieldsList && showFieldsList.length">
        <span v-if="!undragtips">+ 拖到这里</span>
        <span v-if="undragtips">{{ undragtips }}</span>
      </div>
    </VueDraggable>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import _ from 'lodash'
import { VueDraggable } from 'vue-draggable-plus'
import operates from './operates.vue'
import bus from '@/plugin/bus.ts'
import datajs from '@/jsondatas/staticdata'
import searchJs from '../searchjs'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

const dataTypeIconDicts = datajs.dataTypeIconDicts
/**
 * 指标
 */

const props = defineProps<{
  analysistype?: any
  propevents?: any
  propsetting?: any
  eventsList?: any
}>()
const emit = defineEmits(['measureChange'])
let eventsList = props.eventsList

const showFieldsList: any = ref([])
const checkFields = ref([])
const isMove = ref(false)
const unMove = ref(true)
const undragtips = ref('')
const dragoptions: any = reactive({
  group: { name: 'article', pull: 'false', put: 'false' },
  sort: false,
  disabled: false,
  filter: '.undrag',
})
const setprop = {
  value: 'code',
  label: 'name',
  children: 'aggregations',
}

const init = () => {
  if (props.propevents) {
    globalStore.setIsInitNewName(false)
    getShowFieldsList()
  } else {
    emit('measureChange', [])
  }
}
const getShowFieldsList = () => {
  if (props.propevents) {
    if (props.analysistype == 'behavior') {
      showFieldsList.value = searchJs.initBehaviorMeasure({ propevents: props.propevents, setting: props.propsetting, analysistype: props.analysistype })
    } else if (props.analysistype == 'attribute') {
      showFieldsList.value = searchJs.initAttributeMeasure({ propevents: props.propevents, setting: props.propsetting, analysistype: props.analysistype })
    }
  }
}
// 字段开始拖动时 校验是否可拖拽到指标
const dragStart = (item) => {
  if (isCanDrag(item)) {
    isMove.value = true
    unMove.value = true
    dragoptions.group = item.options.group.name
    undragtips.value = ''
  } else {
    dragoptions.group = { name: 'article', pull: 'false', put: 'false' }
    unMove.value = false
  }
}
// 字段拖到指标 自动选择字段可用的聚合方式，
const dragEnd = (item) => {
  undragtips.value = ''
  isMove.value = false
  unMove.value = true
  let newitem = ''
  if (item.addtype && item.addtype == 'custom') {
    const findfiekd = showFieldsList.value.find((x) => x.id == item.field.id)
    if (findfiekd) return
    newitem = item.field
  } else if (item.dragtotype == 'measure' && item) {
    checkFields.value.shift()
    newitem = item.field
  }
  if (newitem) {
    let pushitm = searchJs.dragMeasureEnd(showFieldsList.value, newitem)

    pushitm.id = item.id
    pushitm.eventname = item.eventname
    globalStore.setIsInitNewName(true)
    showFieldsList.value.push(pushitm)

    searchJs.reInitMeasureList(showFieldsList.value)
  }
}
const isCanDrag = (item) => {
  // 校验是否可拖拽 1，指标是否已选；2， usages 字段包含 Measure
  if (!item.field.usages.includes('Measure')) {
    undragtips.value = '所选字段不支持添加指标'
    return false
  }

  const aggregations = item.field.aggregations
  const allSelected = showFieldsList.value
    .filter((x) => (x.id == item.id || !item.id) && x.code == item.field.code)
    .map((x) => {
      return {
        code: x.code,
        aggregation: x.operateObj.aggregation,
        target: x.operateObj.target,
      }
    })
  // 多事件数量大于已选指标数量且是公用属性也可拖拽
  if ((aggregations && aggregations.length && aggregations.length > allSelected.length) || !(allSelected && allSelected.length)) {
    return true
  } else {
    undragtips.value = '所选字段指标已存在'
    return false
  }
}
// 事件改变 得到最新列表
const initFields = () => {
  getShowFieldsList()
  showFieldsList.value = showFieldsList.value.filter((x) => {
    return props.analysistype == 'behavior' ? eventsList.includes(x.id) || x.code === 'Expression' : true
  })
  if (eventsList.length == 1) {
    searchJs.reInitMeasureList(showFieldsList.value)
  }
}
const seachendChange = (item) => {
  showFieldsList.value.forEach((x, i) => {
    x.fullAlias = item[i].fullAlias
  })
}
// 操作
const changemea = (idx, newOperateObj) => {
  showFieldsList.value[idx].visible = false
  showFieldsList.value[idx].operateObj = newOperateObj
  emit('measureChange', showFieldsList.value)
}
const changecustomitem = (idx, item) => {
  showFieldsList.value[idx] = item
  showFieldsList.value[idx].visible = false
  emit('measureChange', showFieldsList.value)
}
const hidepoper = (idx) => {
  // showFieldsList.value[idx].visible = false
}
const changeitem = (idx, item) => {
  showFieldsList.value[idx].operateObj = item.operateObj
  emit('measureChange', showFieldsList.value)
}
const delmea = (idx) => {
  globalStore.setIsInitNewName(true)
  showFieldsList.value[idx].visible = false
  showFieldsList.value.splice(idx, 1)
}
const dragupdate = (item) => {
  // 顺序改变时 暂存的同步改变
  emit('measureChange', showFieldsList.value)
}

const hidepopoper = () => {
  showFieldsList.value.forEach((x) => {
    x['visible'] = false
    x['opevisible'] = false
    x['timestamp']++
  })
}

const exportNameParam = () => {
  let param = []
  showFieldsList.value.forEach((x) => {
    let item = ''
    if (x.code == 'Expression') {
      item = x.expression
      param.push(item)
    } else {
      item = {
        aggregation: x.operateObj.aggregation,
        aggname: x.operateObj.aggname,
        category: x.category,
        code: x.code,
        dataType: x.dataType,
        text: x.name,
      }
      const findidx = param.findIndex((p) => p.id == x.id)
      if (findidx >= 0) {
        param[findidx].measures.push(item)
      } else {
        param.push({ id: x.id, name: x.eventname, measures: [item] })
      }
    }
  })

  return param
}
const exportParam = () => {
  if (props.analysistype == 'behavior') {
    let param = []
    showFieldsList.value.forEach((x, i) => {
      let item = ''
      if (x.code == 'Expression') {
        item = x.expression
        item.expression.sequence = i
        param.push(item)
      } else {
        item = {
          category: x.category,
          code: x.code,
          dataType: x.dataType,
          text: x.name,
          sequence: i,
        }
        if (x.operateObj.aggregation) {
          item.aggregation = x.operateObj.aggregation
        }
        if (x.operateObj.target) {
          item.target = x.operateObj.target
        }
        const findidx = param.findIndex((p) => p.id === x.id)
        if (findidx >= 0) {
          param[findidx].measures.push(item)
        } else {
          param.push({ id: x.id, measures: [item] })
        }
      }
    })
    return param
  } else if (props.analysistype == 'attribute') {
    let param = []
    showFieldsList.value.forEach((x, i) => {
      let item = {
        category: x.category,
        code: x.code,
        dataType: x.dataType,
        text: x.name,
        sequence: i,
      }
      if (x.operateObj.aggregation) {
        item.aggregation = x.operateObj.aggregation
      }
      if (x.operateObj.target) {
        item.target = x.operateObj.target
      }
      const findidx = param.findIndex((p) => p.id === x.id)
      if (findidx >= 0) {
        param[findidx].measures.push(item)
      } else {
        param.push({ id: x.id, measures: [item] })
      }
    })
    return param
  }
}

watch(
  () => showFieldsList.value.length,
  (newLen, oldLen) => {
    emit('measureChange', showFieldsList.value)
  },
)
watch(
  () => props.eventsList.length,
  (newLen, oldLen) => {
    initFields()
    eventsList = props.eventsList
  },
)

onMounted(() => {
  bus.on('drag-start-measure', (item) => {
    dragStart(item)
  })
  bus.on('drag-end-measure', (item) => {
    dragEnd(item)
  })
  bus.on('seachend-change-props', (item) => {
    seachendChange(item)
  })
  init()
})
onBeforeUnmount(() => {
  bus.off('drag-start-measure')
  bus.off('drag-end-measure')
  bus.off('seachend-change-props')
})
defineExpose({ exportNameParam, exportParam })
</script>

<style lang="scss"></style>
