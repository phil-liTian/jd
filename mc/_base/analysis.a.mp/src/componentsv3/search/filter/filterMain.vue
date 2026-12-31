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
                <el-popover popper-class="grouppopover" placement="bottom-start" width="660" trigger="click" v-model="row.popVisible" :key="filterkey">
                  <filterPopper
                    v-if="row.popVisible"
                    :groupdata="filterGroupData"
                    @change-filtermame="item => changeFilterName(groupidx, item)"
                    :rowindex="rowidx"
                    :filterTemp="filterItem.filterList"
                    :multFilterTemp="showFilter.filters"
                    :operator="operator"
                  />
                  <el-button class="groupshowname" placeholder="请选择" size="small" slot="reference"
                    >{{ row.showname
                    }}<b v-if="row.hassame" :class="row.category == 'event' ? 'evtattr' : 'etyattr'" v-text="row.category == 'event' ? '事件' : '实体'"></b
                    ><i class="el-icon-caret-bottom"></i
                  ></el-button>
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
              <i class="el-icon-close" @click="delFilterColum(groupidx, rowidx)"></i>
              <i class="el-icon-plus" @click="addFilterRow(groupidx)"></i>
            </div>
          </div>
        </div>
      </div>
    </div>
    <el-button class="addbtn" type="text" @click="addGroupFilterRow" size="small"> <i class="plusicon">+</i>全局筛选</el-button>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterPopper from '@/components/search/filterPopper.vue'
import { bi_extFilter as extFilter, commlogicjs } from '@panasonic/bi-common'
import filterJS from './filter'

export default {
  props: ['analysistype', 'paramfilter', 'eventlist', 'filterGroupData', 'showFilterList'],
  data() {
    return {
      copyFilterModel: null,
      showFilter: {
        operator: 'and',
        filters: [],
      },
      copyMetadata: null,

      geolocations: [], //项目
      filterkey: 0,
      showFilterkey: 0,
    }
  },
  components: {
    filterPopper,
    extFilter,
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      operator: state => state.operator,
      metaEnums: state => state.metaEnums,
    }),
  },
  watch: {},
  async created() {
    this.geolocations = this.basicInfo.geolocations
    this.init()
  },
  methods: {
    groupSwitch() {
      if (this.showFilter.operator == 'and') {
        this.showFilter.operator = 'or'
        this.copyFilterModel.operator = 'or'
      } else {
        this.showFilter.operator = 'and'
        this.copyFilterModel.operator = 'and'
      }
      this.filterkey++
    },
    andSwitch(idx) {
      if (this.showFilter.filters[idx].operator == 'and') {
        this.showFilter.filters[idx].operator = 'or'
        this.copyFilterModel.operator = 'or'
      } else {
        this.showFilter.filters[idx].operator = 'and'
        this.copyFilterModel.operator = 'and'
      }
      this.filterkey++
    },
    init() {
      let filter = this.paramfilter.filter || {
        filters: [],
        operator: 'and',
      }
      this.copyFilterModel = JSON.parse(JSON.stringify(filter))
      let list = JSON.parse(JSON.stringify(filter.filters))
      this.showFilter = this.initFilt(list)
      if (!this.showFilter.filters.length) {
        this.addGroupFilterRow()
      }
    },
    initFilt(list) {
      let showFilter = this.showFilterList
        ? JSON.parse(JSON.stringify(this.showFilterList))
        : {
            filters: [],
            operator: 'and',
          }
      if (!showFilter.filters.length) {
        this.addGroupFilterRow()
      }
      return showFilter
    },
    addGroupFilterRow() {
      const rowlist = filterJS.getFilterItem(this)
      const groupfirst = {
        filterList: [rowlist],
        operator: 'or',
      }
      this.showFilter.filters.push(groupfirst)
      this.filterkey++
      this.$emit('eventchange', this.showFilter)
    },
    addFilterRow(idx) {
      const rowlist = filterJS.getFilterItem(this)
      this.showFilter.filters[idx].filterList.push(rowlist)
      this.filterkey++
      this.$emit('eventchange', this.showFilter)
    },
    // add 全局筛选
    addGlobal() {},

    //名称修改
    changeFilterName(idx, item) {
      this.showFilter.filters[idx].filterList = item
      this.showFilterkey++
      this.$emit('eventchange', this.showFilter)
    },
    initeventid() {
      const ids = (this.eventlist && (this.paramfilter?.eventIds ?? null)) || null
      return this.analysistype == 'behavior' ? ids : null
    },
    initenums(row) {
      const enumsDatas = commlogicjs.initEnumsData(row.enums, this.metaEnums)
      return enumsDatas
    },
    changeitem(groupidx, i, item) {
      this.showFilter.filters[groupidx].filterList[i] = item
    },
    delFilterColum(groupidx, idx) {
      this.showFilter.filters[groupidx].filterList.splice(idx, 1)
      this.showFilter.filters = this.showFilter.filters.filter(x => x.filterList.length)
      this.filterkey++
    },
    reset() {
      this.showFilter = {
        operator: 'and',
        filters: [],
      }
    },

    exportFilterTemp() {
      return _.cloneDeep(this.showFilter)
    },
    exportfilter() {
      let filters = []
      let copyshowFilter = _.cloneDeep(this.showFilter)
      if (this.showFilter) {
        filters = copyshowFilter.filters.map(g => {
          let conditions = g.filterList.map(x => {
            if (x.operator == 'day_inrange') {
              let day_val = x.values.map(v => {
                let value = v[0] + '' + v[1]
                return value
              })
              x.values = day_val
            }
            let vals = x.values && x.values.filter(x => x !== 'undefined' && x !== null && x !== '')
            let values =
              vals &&
              vals.map(v => {
                return typeof v == 'number' ? v : v.trim()
              })
            if (x.enumsvalues && x.enumsvalues.length > 0) {
              values = x.enumsvalues
                .filter(val => val !== 'undefined' && val !== null && val !== '')
                .map(val => {
                  const valcodes = String(val).split('[,,*]')
                  return String(val).includes('[,,*]') ? valcodes[0] : val
                })
            }
            if (x.dataType == 'Geo') {
              let geo = this.geolocations.find(g => {
                return g.id == x.geoValue
              })
              let tudo = [geo.latitude, geo.longitude]
              values = tudo.concat(values)
            }
            let copyTags = []
            if (x.tags) {
              copyTags = JSON.parse(JSON.stringify(x.tags))
              copyTags = copyTags.map(tg => {
                delete tg.visible
                delete tg.newvalue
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
                .map(tg => {
                  tg.tags = tg.tags.map(t => {
                    let newt = {
                      mode: t.mode,
                      group: t.group,
                      value: t.value,
                    }
                    if (t.id) {
                      newt.id = t.id
                    }
                    return newt
                  })
                  delete tg.huopopover
                  delete tg.qiepopover
                  return tg
                })
                .filter(t => t.tags.length > 0)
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
              quantity: x.operators.filter(o => o.code == x.operator)[0].quantity,
            }
          })
          conditions = conditions.filter(x => {
            if (x.quantity == 0) {
              return true
            }
            if (['Tag', 'Medal', 'TagEx', 'Segment'].includes(x.dataType)) return x.tags.length >= x.quantity || x.tagCombinations.length >= x.quantity
            if (x.dataType == 'Geo') return x.values.length >= 2 + x.quantity
            return x.values.length >= x.quantity
          })

          return {
            operator: g.operator,
            conditions,
          }
        })
      }
      filters = filters.filter(x => x.conditions.length)
      let filter = null
      if (filters.length && this.showFilterList && this.showFilterList.filters.length) {
        filter = {
          operator: this.showFilter.operator,
          filters,
        }
      }
      return filter
    },
  },
  mounted() {},
}
</script>
<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
