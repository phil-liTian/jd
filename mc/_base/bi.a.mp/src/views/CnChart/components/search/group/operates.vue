<template>
  <div class="meaoprates">
    <div class="ope-item" v-for="(opeitem, opeidx) in meaOprateList" :class="{ active: active == opeidx }" @click="active = opeidx" :key="opeidx">
      <el-popover
        v-model:visible="opeitem.opevisible"
        popper-class="mea-drag-ope-item nopadding"
        placement="right-start"
        :width="['groupset', 'groupformat'].includes(opeitem.code) ? 650 : opeitem.code == 'rename' ? 300 : 200"
        trigger="click"
        :hide-after="0"
        :teleported="false"
        @show="showpop(opeitem)"
        @hide="hidepop(opeidx)"
      >
        <!-- 分组设置 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'groupset'">
          <groupset
            :item="field"
            :eventIds="field.id ? [field.id] : []"
            :timepreset="grouppreset"
            :metaEnums="metaEnums"
            @saveset="(saveitem) => saveset(saveitem, opeitem)"
            @cancelset="cancelset(opeitem)"
          />
        </div>
        <!-- 分组格式 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'groupformat'">
          <groupformat :groupprop="field.operateObj" @namesetchange="namesetchange" @hidepopover="opeitem.opevisible = false" />
        </div>
        <!-- 分组过滤 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'groupfilter'">
          <div class="datafilter-item">
            <label>隐藏未知</label>
            <el-switch v-model="operateObj.hideUnknown" @change="setChange"> </el-switch>
          </div>
        </div>
        <!-- 重命名 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'rename'">
          <div class="rename-item">
            <label>重命名</label>
            <el-input v-model="operateObj.renameValue" size="small" @input="inputChange" />
          </div>
          <div class="rename-item">
            <label>原名</label>
            <span>{{ operateObj.originalValue }}</span>
          </div>
        </div>
        <template #reference>
          <div class="mea-item-name dis_flex">
            <span>{{ opeitem.name }}</span>
            <el-icon><ArrowRight /></el-icon>
          </div>
        </template>
      </el-popover>
    </div>
  </div>
</template>

<script setup lang="ts">
import { createApp, ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import _ from 'lodash'
import groupset from './groupset/setPopper.vue'
import groupformat from './groupformat.vue'
import datajs from '@/jsondatas/staticdata.js'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const grouppreset = globalStore.grouppreset
const metaEnums = globalStore.metaEnums

const props = defineProps<{
  fieldsList?: any
  field?: any
}>()
const emit = defineEmits(['changemeae', 'changeitem', 'hidepoper'])
let field = computed(() => props.field)

const copymeasure = ref('')
const operateObj = ref('')
const meaOprateList = ref([])
const active = ref(-1)
const unitDicts = datajs.unitDicts
const filterDicts = datajs.filterDicts
const initope = (mea) => {
  const allfield = props.fieldsList
    .filter((x) => x.code == mea.code)
    .map((x) => {
      return {
        code: x.code,
        aggregation: x.operateObj.aggregation,
        target: x.operateObj.target,
      }
    })
  let showOprates = mea.showOprates.map((x) => {
    if (x.code == 'aggmethod') {
      x.aggregations = x.aggregations.map((agg) => {
        allfield.forEach((s) => {
          if ((s.aggregation == agg.code && !agg.target) || (agg.target && s.aggregation == agg.code && s.target == agg.target)) {
            agg.selected = true
          }
        })
        return agg
      })
    }
    return x
  })

  if (field.value.dataType != 'String') {
    showOprates = showOprates.filter((x) => x.code != 'groupformat')
  }

  return showOprates
}
const showpop = (item) => {
  meaOprateList.value.forEach((x) => {
    x.opevisible = x.code == item.code
  })
}
const hidepop = (idx) => {
  meaOprateList.value[idx].opevisible = false
  emit('hidepoper')
}
// 分组设置
const cancelset = (item) => {
  item.opevisible = false
}
const saveset = (saveitem, opeitem) => {
  opeitem.opevisible = false
  field.value.meavisible = false
}
// 分组格式设置
const namesetchange = (item) => {
  operateObj.value.groupformat = item
  setChange()
}
const inputChange = () => {
  setChange()
}
// 设置修改 图表展示同步更新
const setChange = () => {
  emit('changeitem', copymeasure.value)
}

onMounted(() => {
  copymeasure.value = _.cloneDeep(field.value)
  meaOprateList.value = initope(copymeasure.value)
  operateObj.value = copymeasure.value.operateObj
})
</script>

<style lang="scss" scoped></style>
