<template>
  <!--  筛选  -->
  <div v-if="!(opt && opt.hideGroupTips)" class="groupfilter-tips">
    条件组逻辑： <span class="qie" :class="{ active: showFilter.operator == 'and' }" @click="groupSwitch">且</span><span class="huo" :class="{ active: showFilter.operator == 'or' }" @click="groupSwitch">或</span> 满足以下所有条件组
  </div>
  <div class="groupfilter" :key="groupkey">
    <div class="filter" v-for="(groupItem, groupidx) in showFilter.filters" :key="groupidx">
      <div class="filterBox">
        <groupFilterItem :propertyFields="propertyFields" :groupItem="groupItem" :triggerId="triggerId" :isDisabled="isDisabled" />
        <span v-if="!isDisabled" class="del-group-btn" @click="delFilterColum(groupidx)"><span>删除条件组</span></span>
      </div>
      <div class="ope-box" v-if="groupidx < showFilter.filters.length - 1"><span @click="groupSwitch" v-text="showFilter.operator == 'and' ? '且' : '或'"></span>满足</div>
    </div>
  </div>
  <div class="addbtn" v-if="!isDisabled">
    <el-button type="primary" link @click="addGroupFilterRow"><i class="plusicon">+</i>添加条件组</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import _ from 'lodash'
import filterJS from './filter'
import groupFilterItem from './groupFilterItem.vue'

const props = defineProps<{
  isDisabled?: any
  propFilter: any
  propertyFields: any
  opt?: any
  triggerId?: any
}>()
const emit = defineEmits(['eventchange'])

const groupkey = ref(0)
const showFilter = ref({
  operator: 'and',
  filters: [{ operator: 'and', conditions: [] }]
})

const initFilter = (item: any) => {
  showFilter.value.filters = item[0].filter
  showFilter.value.operator = item[0].operator
}
if (props.propFilter && props.propFilter.filters.length) {
  initFilter(props.propFilter.filters)
}

const groupSwitch = () => {
  if (showFilter.value.operator == 'and') {
    showFilter.value.operator = 'or'
  } else {
    showFilter.value.operator = 'and'
  }
}

const addGroupFilterRow = () => {
  const rowlist = filterJS.getFilterItem({ propertyFields: props.propertyFields })

  const groupfirst = {
    conditions: [rowlist],
    operator: 'or'
  }
  showFilter.value.filters.push(groupfirst as any)
}
const delFilterColum = (idx: number) => {
  showFilter.value.filters.splice(idx, 1)
  groupkey.value++
}

const exportfilter = () => {
  let filter = showFilter.value.filters
    .map((x, i) => {
      return {
        operator: x.operator,
        conditions: x.conditions.map((c) => {
          let outputParam = {}
          if (c.subjectType == 3) {
            outputParam = {
              name: c.name,
              path: c.path,
              outputParam: c.outputParam,
              targets: c.targets
            }
          }
          return {
            fqn: c.fqn,
            dataType: c.dataType,
            operator: c.operator,
            values: c.values,
            ...outputParam
          }
        })
      }
    })
    .filter((x) => x.conditions.length)
  return filter?.length
    ? {
        operator: showFilter.value.operator,
        filter
      }
    : null
}

onMounted(() => {})

defineExpose({ exportfilter })
</script>
<style lang="scss" scoped>
@import './filterCom.scss';
</style>
