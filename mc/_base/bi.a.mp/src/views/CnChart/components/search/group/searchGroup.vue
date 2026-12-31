<template>
  <!--  分组-->
  <div class="searchItem search-group">
    <div class="search-title">
      <h3>分组</h3>
    </div>
    <div class="measure-list">
      <VueDraggable v-model="showFieldsList" draggable=".dragitem" handle=".dragrank" @update="dragupdate">
        <div class="measure-item dragitem" v-for="(mea, midx) in showFieldsList" :key="mea.timestamp">
          <div class="drag-icon dragrank"><i class="iconfont icontuozhuai" /></div>
          <el-popover
            v-model:visible="mea.meavisible"
            popper-class="mea-drag-pop nopadding"
            placement="bottom-start"
            width="110"
            trigger="click"
            :hide-after="0"
            @hide="hidepopoper"
          >
            <operates
              :key="mea.meavisible"
              :fieldsList="showFieldsList"
              :field="mea"
              @changemea="(newOperateObj) => changemea(midx, newOperateObj)"
              @changeitem="(newitem) => changeitem(midx, newitem)"
              @hidepoper="() => hidepoper(midx)"
            />
            <template #reference>
              <div class="popover-btn drag-r dis_flex">
                <div class="data-type">
                  <i class="iconfont" :class="dataTypeIconDicts[mea.dataType] || 'iconAa'" />
                </div>
                <el-tooltip
                  v-model="mea.showTooltip"
                  popper-class="search-field-popper measure-field-popper"
                  placement="right-start"
                  :open-delay="0"
                  :hide-after="0"
                  :transition="null"
                  :disabled="
                    (eventsList && eventsList.length > 1 && !mea.privateID ? !mea.name || mea.name_width < 167 : !mea.name || mea.name_width < 200) &&
                    !mea.description
                  "
                >
                  <template #content>
                    <div v-if="eventsList && eventsList.length > 1 && !mea.privateID ? !mea.name || mea.name_width >= 167 : !mea.name || mea.name_width >= 200">
                      {{ mea.name }}
                    </div>
                    <div>{{ mea.description }}</div>
                  </template>
                  <div class="mea-name" @mouseleave="mea.showTooltip = !mea.showTooltip">
                    <div class="agg publictag" v-if="eventsList && eventsList.length > 1 && !mea.privateID">公用</div>
                    <div class="name wordellipsis">
                      {{ mea.operateObj.renameValue || mea.code }}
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
      dragtotype="group"
    >
      <div class="undrag dragAreaInfos" v-if="!(showFieldsList && showFieldsList.length)">
        <img src="@/assets/images/emptys/dragto.png" alt="" />
        <span v-if="!undragtips">拖到这里</span>
        <span v-if="undragtips">{{ undragtips }}</span>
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
import datajs from '@/jsondatas/staticdata.js'
import comV3Js from '@/components/search/com_v3'
import searchJs from '../searchjs'
import { commlogicjs } from '@/components/bi_common'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const grouppreset = globalStore.grouppreset
const dataTypeIconDicts = datajs.dataTypeIconDicts
/**
 * 指标
 */

const props = defineProps<{
  analysistype?: any
  propevents?: any
  propgroups?: any
  propsetting?: any
  eventsList?: any
  measuresList?: any
}>()
const emit = defineEmits(['groupChange'])
let eventsList = computed(() => props.eventsList)

const showFieldsList: any = ref([])
const checkFields = ref([])
const groupData = ref([])
const dragoptions = reactive({
  group: { name: 'article', pull: 'false', put: 'false' },
  sort: false,
  disabled: false,
  filter: '.undrag',
})
const isMove = ref(false)
const unMove = ref(true)
const undragtips = ref('')
const setprop = ref({
  value: 'code',
  label: 'name',
  children: 'aggregations',
})

const init = () => {
  if (props.propgroups) {
    if (props.analysistype == 'behavior') {
      showFieldsList.value = searchJs.initBehaviorGroupEcho({
        propevents: props.propevents,
        propgroups: props.propgroups,
        setting: props.propsetting,
        analysistype: props.analysistype,
      })
    } else if (props.analysistype == 'attribute') {
      showFieldsList.value = searchJs.initAttributeGroupEcho({
        propevents: props.propevents,
        propgroups: props.propgroups,
        setting: props.propsetting,
        analysistype: props.analysistype,
      })
    }
  }
}
// 字段开始拖动时 校验是否可拖拽到分组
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
  if (item.dragtotype == 'group' && item) {
    checkFields.value.shift()
    const newitem = item.field
    const pushitem = searchJs.dragGroupEnd(showFieldsList.value, newitem, grouppreset)
    pushitem.id = item.id
    pushitem.eventname = item.eventname
    pushitem.privateID = (item.field && item.field.privateID) || null // 是否公用属性 null/公用，25001/私有
    showFieldsList.value.push(pushitem)

    // 如果多事件 未重命名的指标前缀加上事件名称
    initNewGroup()
  }
}
const isCanDrag = (item) => {
  // 校验当前分组 所属事件是否已选指标
  const measuresIds = props.measuresList.map((x) => x.id)
  if (!measuresIds.length || (item.id && !measuresIds.includes(item.id))) {
    undragtips.value = `请先添加 "${item.id ? item.eventname : ''}" 事件指标`
    return false
  }
  // 校验是否可拖拽 1，是否非固定指标，2，usages字段包含 Group，3，是否已选
  if (!(item.field.fieldType === 'property' && item.field.usages.includes('Group'))) {
    undragtips.value = '所选字段不支持添加分组'
    return false
  } else {
    const allSelected = showFieldsList.value.find((x) => ((item.id && x.id == item.id) || !item.id) && x.code == item.field.code)
    if (allSelected) {
      undragtips.value = '所选字段分组已存在'
      return false
    } else {
      return true
    }
  }
}
const eventCascadChange = (midx, code) => {}
// 事件改变 得到最新列表
const initFields = () => {
  showFieldsList.value = showFieldsList.value.filter((x) => eventsList.value.includes(x.id))
}
const initNewGroup = () => {
  const neweventlist = eventsList.value
    .map((x) => x)
    .map((x) => {
      const findevt = props.measuresList.find((m) => m.id == x)
      return {
        id: x,
        eventname: findevt && findevt.eventname,
      }
    })
  showFieldsList.value = searchJs.checkGroup(props.analysistype, showFieldsList.value, groupData.value, neweventlist)
}
const seachendChange = (item) => {
  showFieldsList.value.forEach((x, i) => {
    x.fullAlias = item[i].fullAlias
  })
}

// 操作
const changemea = (idx, newOperateObj) => {
  showFieldsList.value[idx].meavisible = false
  showFieldsList.value[idx].operateObj = newOperateObj
  emit('groupChange', showFieldsList.value)
}
const changeitem = (idx, item) => {
  item.name_width = searchJs.getStringWidth(item.name)
  showFieldsList.value[idx].operateObj = item.operateObj
  emit('groupChange', showFieldsList.value)
}
const delmea = (idx) => {
  showFieldsList.value[idx].meavisible = false
  showFieldsList.value.splice(idx, 1)
}
const dragupdate = (item) => {
  emit('groupChange', showFieldsList.value)
}
const hidepopoper = (idx) => {
  showFieldsList.value.forEach((x) => {
    x['opevisible'] = false
    x['meavisible'] = false
    x['timestamp']++
  })
}
const hidepoper = (idx) => {
  // showFieldsList.value[idx].meavisible = false
}

const exportParam = () => {
  const copygroupTemp = _.cloneDeep(showFieldsList.value).map((x) => {
    x.eventID = x.eventID || x.privateID || null
    return x
  })
  let newgroups = commlogicjs.initGroupPreset(copygroupTemp, 'bi')
  newgroups = newgroups.length === 0 || newgroups[0].code === 'all_currency' ? [] : newgroups
  showFieldsList.value = showFieldsList.value.filter((x) => {
    const findcode = newgroups.find((c) => (!c.eventID || (c.eventID && (c.eventID == x.eventID || c.eventID == x.privateID))) && c.code == x.code)
    return findcode
  })
  return newgroups
}

// 指标控制查询按钮是否可用
watch(
  () => showFieldsList.value.length,
  (newLen, oldLen) => {
    emit('groupChange', showFieldsList.value)
  },
)
// 事件修改触发
watch(
  () => eventsList.value.length,
  (newLen, oldLen) => {
    initFields()
  },
)
// 如果分组是公用的，则正常显示，如果不是公用的，则加事件名前缀，且为所有符合的事件各加分组
watch(
  () => props.measuresList,
  async (newLen, oldLen) => {
    let param = {
      source: props.analysistype,
      eventIds: props.analysistype == 'behavior' ? [...new Set(props.measuresList.map((x) => x.id))] : [...new Set(props.measuresList.map((x) => x.category))],
    }
    groupData.value = await comV3Js.getgroupData(param, 'Group')
    initNewGroup()
  },
)

onMounted(() => {
  init()
  bus.on('drag-start-group', (item) => {
    dragStart(item)
  })
  bus.on('drag-end-group', (item) => {
    dragEnd(item)
  })
  bus.on('seachend-change', (item) => {
    seachendChange(item)
  })
})
onBeforeUnmount(() => {
  bus.off('drag-start-group')
  bus.off('drag-end-group')
  bus.off('seachend-change')
})
defineExpose({ exportParam })
</script>

<style lang="scss" scoped></style>
