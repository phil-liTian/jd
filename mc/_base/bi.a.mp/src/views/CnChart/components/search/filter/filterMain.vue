<template>
  <!--  筛选  -->
  <div :key="filterkey" class="new-filter-group">
    <div class="groupfilter">
      <div class="qiebox" style="display: none" v-show="showFilter && showFilter.filters.length > 1">
        <div class="qieboxin">
          <span @click="groupSwitch" v-text="showFilter.operator == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div
        class="filter"
        v-for="(filterItem, groupidx) in showFilter.filters"
        :key="groupidx"
        :style="{ 'margin-left': showFilter.filters.length > 1 ? '' : '4px' }"
      >
        <div class="filterBox">
          <div class="qiebox" style="display: none" v-show="filterItem && filterItem.filterList && filterItem.filterList.length > 1">
            <div class="qieboxin">
              <span @click="andSwitch(groupidx)" v-text="filterItem.operator == 'and' ? '且' : '或'"></span>
            </div>
          </div>
          <div
            class="filtList"
            v-if="filterItem && filterItem.filterList && filterItem.filterList.length > 0"
            :style="{ 'margin-left': filterItem.filterList.length > 1 ? '' : '-24px' }"
            :key="showFilterkey"
          >
            <div class="rowitem" v-for="(row, rowidx) in filterItem.filterList" :key="rowidx">
              <div class="colitem">
                <el-popover
                  popper-class="grouppopover"
                  placement="bottom-start"
                  width="660"
                  trigger="click"
                  :visible="row.popVisible"
                  :hide-after="0"
                  :key="filterkey"
                >
                  <filterPopper
                    v-if="row.popVisible"
                    :groupdata="filterGroupData"
                    @change-filtermame="(item) => changeFilterName(groupidx, item)"
                    :rowindex="rowidx"
                    :filterTemp="filterItem.filterList"
                    :operator="operator"
                  />
                  <template #reference>
                    <el-button class="groupshowname unprimary" placeholder="请选择" plain @click="row.popVisible = !row.popVisible">
                      {{ row.showname }}
                      <b v-if="row.hassame" :class="row.category == 'event' ? 'evtattr' : 'etyattr'" v-text="row.category == 'event' ? '事件' : '实体'"></b>
                      <el-icon><CaretBottom /></el-icon>
                    </el-button>
                  </template>
                </el-popover>
              </div>
              <extFilter
                :row="row"
                :rowidx="rowidx"
                :eventids="initeventid()"
                :enumsdata="initenums(row)"
                @changeitem="(i, item) => changeitem(groupidx, i, item)"
              ></extFilter>

              <span class="filt-unit" v-if="row.unit">{{ row.unit }}</span>
              <el-icon><Close @click="delFilterColum(groupidx, rowidx)" /></el-icon>
              <el-icon><Plus @click="addFilterRow(groupidx)" /></el-icon>
            </div>
          </div>
        </div>
      </div>
    </div>
    <el-button class="addbtn" type="primary" link @click="addGroupFilterRow"><i class="plusicon">+</i>全局筛选</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import filterPopper from '@/components/search/filterPopper.vue'
import { bi_extFilter as extFilter, commlogicjs } from '@/components/bi_common'
import filterJS from './filter'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const basicInfo = globalStore.basicInfo
const operator = globalStore.operator
const metaEnums = globalStore.metaEnums

const props = defineProps<{
  analysistype?: any
  paramfilter?: any
  eventlist?: any
  filterGroupData?: any
  showFilterList?: any
}>()
const emit = defineEmits(['eventchange'])

const copyFilterModel = ref()
const copyMetadata = ref()
const geolocations = ref([])
const filterkey = ref(0)
const showFilterkey = ref(0)
const showFilter = ref({
  operator: 'and',
  filters: [],
})

const init = () => {
  let filter = props.paramfilter.filter || {
    filters: [],
    operator: 'and',
  }
  copyFilterModel.value = JSON.parse(JSON.stringify(filter))
  let list = JSON.parse(JSON.stringify(filter.filters))
  showFilter.value = initFilt(list)
  if (!showFilter.value.filters.length) {
    addGroupFilterRow()
  }
}

const groupSwitch = () => {
  if (showFilter.value.operator == 'and') {
    showFilter.value.operator = 'or'
    copyFilterModel.value.operator = 'or'
  } else {
    showFilter.value.operator = 'and'
    copyFilterModel.value.operator = 'and'
  }
  filterkey.value++
}
const andSwitch = (idx) => {
  if (showFilter.value.filters[idx].operator == 'and') {
    showFilter.value.filters[idx].operator = 'or'
    copyFilterModel.value.operator = 'or'
  } else {
    showFilter.value.filters[idx].operator = 'and'
    copyFilterModel.value.operator = 'and'
  }
  filterkey.value++
}
const initFilt = (list) => {
  let showFilter = props.showFilterList
    ? JSON.parse(JSON.stringify(props.showFilterList))
    : {
        filters: [],
        operator: 'and',
      }
  if (!showFilter.filters.length) {
    addGroupFilterRow()
  }
  return showFilter
}
const addGroupFilterRow = () => {
  const rowlist = filterJS.getFilterItem(props.filterGroupData)
  const groupfirst = {
    filterList: [rowlist],
    operator: 'or',
  }
  showFilter.value.filters.push(groupfirst)
  filterkey.value++
  emit('eventchange', showFilter.value)
}
const addFilterRow = (idx) => {
  const rowlist = filterJS.getFilterItem(props.filterGroupData)
  showFilter.value.filters[idx].filterList.push(rowlist)
  filterkey.value++
  emit('eventchange', showFilter.value)
}
// add 全局筛选
const addGlobal = () => {}

//名称修改
const changeFilterName = (idx, item) => {
  showFilter.value.filters[idx].filterList = item
  filterkey.value++
  emit('eventchange', showFilter.value)
}
const initeventid = () => {
  const ids = (props.eventlist && (props.paramfilter?.eventIds ?? null)) || null
  return props.analysistype == 'behavior' ? ids : null
}
const initenums = (row) => {
  const enumsDatas = commlogicjs.initEnumsData(row.enums, metaEnums)
  return enumsDatas
}
const changeitem = (groupidx, i, item) => {
  showFilter.value.filters[groupidx].filterList[i] = item
}
const delFilterColum = (groupidx, idx) => {
  showFilter.value.filters[groupidx].filterList.splice(idx, 1)
  showFilter.value.filters = showFilter.value.filters.filter((x) => x.filterList.length)
  filterkey.value++
}
const reset = () => {
  showFilter.value = {
    operator: 'and',
    filters: [],
  }
}

const exportFilterTemp = () => {
  return _.cloneDeep(showFilter.value)
}
const exportfilter = () => {
  let filters = []
  let copyshowFilter = _.cloneDeep(showFilter.value)
  if (showFilter.value) {
    filters = copyshowFilter.filters.map((g) => {
      let conditions = g.filterList.map((x) => {
        if (x.operator == 'day_inrange') {
          let day_val = x.values.map((v) => {
            let value = v[0] + '' + v[1]
            return value
          })
          x.values = day_val
        }
        let vals = x.values && x.values.filter((x) => x !== 'undefined' && x !== null && x !== '')
        let values =
          vals &&
          vals.map((v) => {
            return typeof v == 'number' ? v : v.trim()
          })
        if (x.enumsvalues && x.enumsvalues.length > 0) {
          values = x.enumsvalues
            .filter((val) => val !== 'undefined' && val !== null && val !== '')
            .map((val) => {
              const valcodes = String(val).split('[,,*]')
              return String(val).includes('[,,*]') ? valcodes[0] : val
            })
        }
        if (x.dataType == 'Geo') {
          let geo = geolocations.value.find((g) => {
            return g.id == x.geoValue
          })
          let tudo = [geo.latitude, geo.longitude]
          values = tudo.concat(values)
        }
        let copyTags = []
        if (x.tags) {
          copyTags = JSON.parse(JSON.stringify(x.tags))
          copyTags = copyTags.map((tg) => {
            delete tg.visible
            if (tg.mode === 'current') {
              delete tg.preset
            }
            return tg
          })
        }
        //标签 自定义分组
        let copyTagcombinations = []
        if (x.tagCombinations) {
          copyTagcombinations = JSON.parse(JSON.stringify(x.tagCombinations))
          copyTagcombinations = copyTagcombinations
            .map((tg) => {
              tg.tags = tg.tags.map((t) => {
                return {
                  mode: t.mode,
                  group: t.group,
                  value: t.value,
                  id: t.id,
                }
              })
              delete tg.huopopover
              delete tg.qiepopover
              return tg
            })
            .filter((t) => t.tags.length > 0)
        }
        return {
          eventID: x.eventID ? x.eventID : null,
          code: x.code,
          mode: x.modeCode,
          operator: x.operator,
          dataType: x.dataType,
          category: x.category,
          tags: copyTags,
          tagCombinations: copyTagcombinations,
          values: values,
          quantity: x.operators.filter((o) => o.code == x.operator)[0].quantity,
        }
      })
      conditions = conditions.filter((x) => {
        if (x.quantity == 0) {
          return true
        }
        if (['Tag', 'Medal', 'TagEx'].includes(x.dataType)) return x.tags.length >= x.quantity || x.tagCombinations.length >= x.quantity
        if (x.dataType == 'Geo') return x.values.length >= 2 + x.quantity
        return x.values.length >= x.quantity
      })

      return {
        operator: g.operator,
        conditions,
      }
    })
  }
  filters = filters.filter((x) => x.conditions.length)
  let filter = null
  if (filters.length) {
    filter = {
      operator: showFilter.value.operator,
      filters,
    }
  }
  return filter
}

onMounted(() => {
  geolocations.value = basicInfo.geolocations
  init()
})

defineExpose({ exportFilterTemp, exportfilter, reset })
</script>
<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
