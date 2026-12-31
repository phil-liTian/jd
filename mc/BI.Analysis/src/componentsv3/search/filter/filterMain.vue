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
import { bi_extFilter as extFilter, commlogicjs } from 'bi_common'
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

      geolocations: [], //商场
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
      // list.forEach((x, idx) => {
      //   d.forEach(g => {
      //     g.child.forEach(c => {
      //       let properties = JSON.parse(JSON.stringify(c.properties))
      //       let l = properties.filter(p => {
      //         return p.code == x.code && (!x.eventID || g.id == x.eventID) && (!x.category || x.category == p.category)
      //       })[0]
      //       if (l) {
      //         const findope = this.operator.filter(k => {
      //           return k.dataTypes.includes(l.dataType)
      //         })[0]
      //         if (!findope) {
      //           this.$alert('没有当前字段类型', '提示', {
      //             confirmButtonText: '确定',
      //           })
      //           return
      //         }
      //         const ope = findope.modes
      //         let operator = []
      //         if (l.dataType == 'Date') {
      //           let mod = ope.filter(k => {
      //             return k.modeCode == x.mode || k.modeCode == x.modeCode
      //           })
      //           operator = mod[0] ? mod[0].operators : []
      //           l.dataOperators = ope
      //           l.operators = operator
      //         } else {
      //           operator = ope[0].operators
      //           l.operators = operator
      //         }

      //         if (l.dataType == 'Geo') {
      //           let geo = this.geolocations.find(g => {
      //             return g.latitude == x.values[0] && g.longitude == x.values[1]
      //           })
      //           if (geo) {
      //             this.$set(l, 'geoValue', geo.id)
      //           } else {
      //             this.$alert('该项目绑定的商场未配置地图坐标', '提示', {
      //               confirmButtonText: '确定',
      //             })
      //           }

      //           x.values.splice(0, 2)
      //         }

      //         l.mode = x.mode
      //         this.$set(l, 'modeCode', x.mode)
      //         l.operator = x.operator
      //         let curoperator = operator.find(op => {
      //           return op.code == x.operator
      //         })
      //         l.canAutoComplete = curoperator.canAutoComplete
      //         l.canMultiple = curoperator.canMultiple
      //         l.quantity = curoperator.quantity
      //         l.tagCombinations = x.tagCombinations

      //         let vals = []
      //         if (l.operator == 'day_inrange') {
      //           x.values.forEach(va => {
      //             let list1 = typeof va == 'string' ? [va.substring(0, 2), va.substring(2, 4)] : []
      //             vals.push(list1)
      //           })
      //         } else {
      //           vals = x.values
      //         }
      //         // 如果是枚举属性 从枚举列表查找是否有对应code 组成 enumsvalues
      //         if (l.enums && l.enums.length > 0) {
      //           const enumsDatas = commlogicjs.initEnumsData(l.enums, this.metaEnums)
      //           let enumsvals = JSON.parse(JSON.stringify(vals))
      //           const newvals = vals.map((val, validx) => {
      //             const findval = enumsDatas.find(fd => {
      //               const fdcodes = fd.code.split('[,,*]')
      //               return fdcodes.includes(val)
      //             })
      //             if (findval) {
      //               enumsvals[validx] = findval.code
      //               return findval.nameCN
      //             } else {
      //               return val
      //             }
      //           })
      //           this.$set(l, 'enumsvalues', enumsvals)
      //           this.$set(l, 'values', newvals)
      //         } else {
      //           if (x.dataType == 'String') {
      //             const newvals = _.cloneDeep(vals)
      //             if (!['regex_match', 'regex_not_match'].includes(x.operator)) {
      //               this.$set(l, 'enumsvalues', newvals)
      //             }
      //           }
      //           this.$set(l, 'values', vals)
      //         }

      //         // l.tags = x.tags
      //         l.tags =
      //           x.tagGroups ||
      //           (x.tags &&
      //             x.tags.map(t => {
      //               return {
      //                 mode: 'current',
      //                 ...t,
      //               }
      //             }))
      //         l.eventID = g.id ? g.id : null
      //         l.showname = g.id ? g.groupName + '的' + l.name : l.name
      //         l.popVisible = false
      //         if (this.$commJs2.isSameGroup(l, d)) {
      //           l.hassame = true
      //         }
      //         showFilter.push(l)
      //       }
      //     })
      //   })
      // })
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
      return filterJS.exportfilter(this.showFilter)
    },
  },
  mounted() {},
}
</script>
<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
