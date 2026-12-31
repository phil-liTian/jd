<template>
  <div class="sameGroup filter">
    <div class="filterBox">
      <div class="qiebox" style="display: none" v-show="showFilter.length > 1">
        <div class="qieboxin">
          <span @click="andSwitch" v-text="andText == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div class="filtList" :style="{ 'margin-left': showFilter.length > 1 ? '' : '-24px' }" :key="showFilterkey">
        <div class="rowitem" v-show="showFilter.length > 0" v-for="(row, rowidx) in showFilter" :key="rowidx">
          <div class="col-list">
            <div class="colitem" v-for="(col, colidx) in row.groups" :key="rowidx + '-' + colidx">
              <span style="margin-right: 5px;">同一</span>
              <el-popover popper-class="grouppopover" placement="bottom-start" width="660" trigger="click" v-model="col.popVisible">
                <groupPopper
                  v-if="col.popVisible"
                  :groupdata="groupData"
                  @change-GroupName="v => changeGroupName(rowidx, colidx, v)"
                  :groupTemp="row.groups"
                  :rowindex="colidx"
                  :timepreset="grouppreset"
                  :key="popperkey"
                />
                <el-button class="groupshowname" placeholder="请选择" size="small" slot="reference">
                  {{ col.showname }}
                  <i class="el-icon-caret-bottom"></i>
                </el-button>
              </el-popover>

              <i v-if="row.groups.length > 1 || showFilter.length > 1" class="el-icon-close" @click="delFilterColum(rowidx, colidx)"></i>
              <i v-if="colidx == row.groups.length - 1" class="el-icon-plus" @click="addFilterColum(rowidx, colidx)"></i>
              <span v-if="colidx < row.groups.length - 1"> ，</span>
            </div>
          </div>
          <div class="event-row">
            <div class="event-col">
              <div class="grouptit">
                <el-popover popper-class="eventpopover" width="660" trigger="click" placement="bottom-start" disabled v-model="row.popVisible">
                  <PanelIndicator
                    v-if="row.popVisible"
                    :rowindex="0"
                    :conditionTemp="[{ id: row.id }]"
                    :conditiondata="eventGroups"
                    @add-eventName="
                      event => {
                        onEventSelected(event, rowidx)
                      }
                    "
                  />
                  <el-input
                    readonly
                    size="small"
                    slot="reference"
                    class="eventName"
                    v-model="row.name"
                    disabled
                    placeholder="请选择"
                    suffix-icon="el-icon-arrow-down"
                  ></el-input>
                </el-popover>
              </div>
            </div>
            <span>的</span>
            <div class="event-col">
              <measurePopper
                :key="row.measure.code + row.measure.aggregation"
                :propevent="row"
                :propmeasure="row.measure"
                :hasFixedMea="true"
                @changeMeasure="mea => changeMeasure(row, mea, rowidx)"
              />
            </div>
            <div class="event-col" v-if="row.groups.length > 1 && limitCode(row.measure)">
              <el-select :key="rowidx" size="small" class="operator" placeholder="请选择" v-model="row.measure.mode" @change="onOperatorSelected(rowidx)">
                <el-option label="数值" value="number"></el-option>
                <el-option label="占比" value="percentage"></el-option>
              </el-select>
              <span v-if="row.measure.mode == 'percentage'" style="margin: 0;">
                <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="640" trigger="click">
                  <ul>
                    <li>占比的 “ 分母 ” 取数规则为：基于当前筛选项中第一个 “ 同一场景 ” 字段聚合计算的指标统计值。</li>
                    <li>举个例子：单个用户在单个店铺的消费总次数占单个用户所有店铺消费总次数的比例。</li>
                  </ul>
                  <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
                </el-popover>
              </span>
            </div>
            <div class="event-col">
              <el-select :key="rowidx" size="small" class="operator" placeholder="请选择" v-model="row.measure.operator" @change="onOperatorSelected(rowidx)">
                <el-option v-for="ope in measureOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
              </el-select>
            </div>
            <div class="event-col">
              <template v-if="row.measure.operator == '[]'">
                <el-input
                  size="small"
                  class="values"
                  placeholder="请输入内容"
                  v-model.number="row.measure.values[0]"
                  @input="onNumberInput"
                  @keyup.native="setValues"
                ></el-input>
                <span class="dash">-</span>
                <el-input
                  size="small"
                  class="values"
                  :key="rowidx + 1"
                  placeholder="请输入内容"
                  v-model.number="row.measure.values[1]"
                  @input="onNumberInput"
                  @keyup.native="setValues"
                ></el-input>
              </template>
              <template v-else>
                <el-input
                  type="number"
                  size="small"
                  class="values"
                  placeholder="请输入内容"
                  v-model.number="row.measure.values[0]"
                  @input="onNumberInput"
                  @keyup.native="setValues"
                ></el-input>
              </template>
              <span v-if="row.measure.mode == 'percentage' && limitCode(row.measure)">%</span>
            </div>
          </div>
        </div>
      </div>
    </div>
    <el-button class="addbtn" type="text" @click="addFilterRow" size="small"><i class="plusicon">+</i>添加筛选</el-button>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterPopper from '@/components/search/filterPopper.vue'
import measurePopper from './measurePopper.vue'
import comJs from '@/components/search/com'

export default {
  name: 'sameGroup',
  props: ['paramfilter', 'propevent', 'scenarioFilter'],
  data() {
    return {
      copyFilterModel: null,
      groupData: [],
      showFilter: [],

      measureOperators: [],
      popperkey: 0,
      showFilterkey: 0,
      andText: '',
    }
  },
  components: {
    filterPopper,
    measurePopper,
  },
  computed: {
    ...mapState({
      operator: state => state.operator,
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.measureOperators = this.operator.find(x => x.dataTypes.includes('Int')).modes[0].operators
    this.groupData = comJs.getgroupData(this, this.paramfilter, 'Filter')
    this.init()
  },
  methods: {
    andSwitch() {
      if (this.andText == 'and') {
        this.andText = 'or'
        this.copyFilterModel.operator = 'or'
      } else {
        this.andText = 'and'
        this.copyFilterModel.operator = 'and'
      }
      this.popperkey++
    },
    limitCode(measure) {
      return (
        ['fixed_event_id_count', 'fixed_time_day_count', 'fixed_time_month_count'].includes(measure.code) ||
        ['sum', 'distinct', 'count'].includes(measure.aggregation)
      )
    },
    init() {
      let filter = this.scenarioFilter || {
        events: [],
        operator: 'and',
      }
      this.copyFilterModel = JSON.parse(JSON.stringify(filter))
      const conditions = JSON.parse(JSON.stringify(filter.events))
      this.andText = filter.operator

      this.initFilt(conditions)
    },
    initFilt(conditions) {
      if (conditions.length) {
        this.showFilter = conditions.map((x, rowidx) => {
          let event = { ...x, eventkey: 0, popVisible: false }
          let candidate = this.propevent
          this.assignEvent(candidate, event)
          event.groups = x.groups.map(c => {
            const newitem = this.initItem({ rowidx, addtype: 'col', code: c })
            return newitem || { code: c }
          })

          return event
        })
      } else {
        this.showFilter = []
        this.addFilterRow()
      }
    },
    changeGroupName(rowidx, colidx, v) {
      this.$set(this.showFilter[rowidx], 'groups', v)
      this.popperkey++
    },
    addFilterColum(rowidx, colidx) {
      const newitem = this.getNewItem({ rowidx, addtype: 'col' })
      if (!newitem) return
      this.showFilter[rowidx].groups.push(newitem)
      if (this.showFilter[rowidx].groups.length > 1 && !this.showFilter[rowidx].measure.mode) {
        this.showFilter[rowidx].measure.mode = 'number'
      }
    },
    delFilterColum(rowidx, colidx) {
      if (colidx > 0) {
        this.showFilter[rowidx].groups.splice(colidx, 1)
        if (this.showFilter[rowidx].groups.length == 1 && this.showFilter[rowidx].measure.mode) {
          this.showFilter[rowidx].measure.mode = null
        }
      } else {
        this.showFilter.splice(rowidx, 1)
      }
    },
    addFilterRow() {
      let d = JSON.parse(JSON.stringify(this.groupData))
      if (!d[0] || !d[0].child[0]) return
      let first = this.getNewItem({ addtype: 'row' })

      let event = { eventkey: 0, popVisible: false }
      let candidate = this.propevent
      this.assignEvent(candidate, event)
      event.groups = [first]
      this.showFilter.push(event)
      this.popperkey++
      this.$emit('eventchange', this.showFilter)
    },
    getNewItem({ rowidx, addtype, code }) {
      let d = JSON.parse(JSON.stringify(this.groupData))
      if (!d[0] || !d[0].child[0]) return
      const groups = addtype == 'col' ? this.showFilter[rowidx].groups : []

      let allproperties = []
      d.forEach(x => {
        x.child.forEach(c => {
          allproperties = allproperties.concat(c.properties)
        })
      })

      const checkedCodes = groups.map(x => x.code)
      let first = allproperties.find(x => (checkedCodes.length && !checkedCodes.includes(x.code)) || (!checkedCodes.length && x.code == '_uid'))
      if (!first) {
        first = allproperties.find(x => !checkedCodes.includes(x.code))
      }

      if (first) {
        const findope = this.operator.filter(x => {
          return x.dataTypes.includes(first.dataType)
        })[0]
        if (!findope) {
          this.$alert('没有当前字段类型', '提示', {
            confirmButtonText: '确定',
          })
          return
        }
        const ope = findope.modes

        let operator = JSON.parse(JSON.stringify(ope[0].operators))
        if (first.dataType == 'Date') {
          first.dataOperators = ope
          first.operators = operator
        } else {
          first.operators = operator
        }

        this.$set(first, 'modeCode', ope[0].modeCode)
        this.$set(first, 'operator', operator[0].code)
        let event = d[0]
        first.eventID = event.id ? event.id : null
        first.showname = event.id ? event.groupName + '的' + first.name : first.name
        if (this.$commJs2.isSameGroup(first, d)) {
          first.hassame = true
        }
      }
      return first
    },
    initItem({ rowidx, addtype, code }) {
      let d = JSON.parse(JSON.stringify(this.groupData))
      if (!d[0] || !d[0].child[0]) return

      let allproperties = []
      d.forEach(x => {
        x.child.forEach(c => {
          allproperties = allproperties.concat(c.properties)
        })
      })

      let first = allproperties.find(x => x.code == code)
      if (first) {
        const findope = this.operator.filter(x => {
          return x.dataTypes.includes(first.dataType)
        })[0]
        if (!findope) {
          this.$alert('没有当前字段类型', '提示', {
            confirmButtonText: '确定',
          })
          return
        }
        const ope = findope.modes

        let operator = JSON.parse(JSON.stringify(ope[0].operators))
        if (first.dataType == 'Date') {
          first.dataOperators = ope
          first.operators = operator
        } else {
          first.operators = operator
        }

        this.$set(first, 'modeCode', ope[0].modeCode)
        this.$set(first, 'operator', operator[0].code)
        let event = d[0]
        first.eventID = event.id ? event.id : null
        first.showname = event.id ? event.groupName + '的' + first.name : first.name
        if (this.$commJs2.isSameGroup(first, d)) {
          first.hassame = true
        }
      }
      return first
    },

    // 事件指标
    changeMeasure(event, mea, index) {
      let measure = this.showFilter[index].measure
      this.$set(measure, 'code', mea.code)
      this.$set(measure, 'unitname', mea.unitname)
      this.$set(measure, 'aggregation', mea.aggregation)
      this.$set(measure, 'showname', mea.showname)
      this.$set(measure, 'category', mea.category)
      this.$set(measure, 'dataType', mea.dataType)
      this.$set(measure, 'target', mea.target)
    },
    assignEvent(candidate, origin) {
      if (!candidate) return
      this.$set(origin, 'id', candidate.id)
      this.$set(origin, 'name', candidate.name)
      this.$set(origin, 'eventList', [candidate])
      let measureOptions =
        (candidate.fixedMeasures &&
          candidate.fixedMeasures
            .concat(candidate.propertyGroups[0].properties.filter(x => x.usages && x.usages.includes('Measure')))
            .concat(
              candidate.propertyGroups[1].properties.filter(x => x.aggregations && x.aggregations.length > 0 && x.usages && x.usages.includes('Measure'))
            )) ||
        []
      //第一项添加空
      const slotInput = {
        name: 'slot-input',
        code: 'slot-input',
        disabled: true,
      }
      measureOptions.unshift(slotInput)
      this.$set(origin, 'measureOptions', measureOptions)
      this.$set(origin, 'showoptions', measureOptions)
      // measure
      if (!origin.measure) origin.measure = {}
      if (!origin.measure.code) {
        const findmea = origin.measureOptions.find(x => x.code == 'fixed_event_id_count') || origin.measureOptions[1]
        origin.measure.code = findmea.code
        origin.measure.values = []
        origin.measure.unitname = findmea.unit
        const findOpe = this.measureOperators.find(x => x.code == '>=') || this.measureOperators[0]
        origin.measure.operator = findOpe.code
        origin.measure.aggregation = findmea.aggregations ? findmea.aggregations[0].code : null

        let showname = findmea.name
        if (findmea.aggregations && findmea.aggregations.length > 0) {
          const findAgg = findmea.aggregations[0]
          showname = s.name + '的' + findAgg.name
        }
        origin.measure.showname = showname
      } else {
        const findmea = origin.measureOptions.find(mea => mea.code == origin.measure.code)
        if (!findmea) return
        origin.measure.unitname = findmea.unit
        let showname = findmea.name
        if (origin.measure.aggregation) {
          const findAgg = findmea.aggregations.find(agg => agg.code === origin.measure.aggregation)
          showname = findAgg ? findmea.name + '的' + findAgg.name : findmea.name
        }
        origin.measure.showname = showname
      }
      const measure_temp = origin.measure.aggregation ? [origin.measure.code, origin.measure.aggregation] : [origin.measure.code]

      this.$set(origin, 'measure_temp', measure_temp)
    },
    onNumberInput(value) {
      return value.replace(/[^\d]/g, '')
    },
    onOperatorSelected() {
      this.$forceUpdate()
    },
    setValues() {},

    eventChange() {
      this.showFilter = []
      this.addFilterRow()
    },

    exportParam() {
      const events = this.showFilter.map(x => {
        return {
          id: x.id,
          groups: x.groups.map(g => g.code),
          measure: {
            code: x.measure.code,
            values: x.measure.values,
            operator: x.measure.operator,
            aggregation: x.measure.aggregation,
            target: x.measure.target,
            mode: x.measure.mode,
          },
          hasDone: true,
        }
      })
      const scenarioFilter = {
        operator: this.andText,
        events,
      }
      return scenarioFilter
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.rowitem {
  flex-direction: column;
  .col-list {
    display: flex;
    flex-wrap: wrap;
  }
  .colitem {
    margin-bottom: 15px;
  }
}
.event-row {
  display: flex;
  flex-wrap: wrap;

  > span {
    margin-bottom: 10px;
    line-height: 32px;
  }

  > span.delete {
    > i {
      cursor: pointer;
      @include high_color1($highcolor-cheng);
      font-size: 16px;
    }
  }

  > .el-button {
    width: 37px;
    height: 32px;
    font-size: 24px;
    @include high_color1($highcolor-cheng);
    background: #f2f6fc;
    border-radius: 4px;
    border-radius: 4px;
    border: none;
    padding: 0 0 2px;
  }
  .event-col {
    display: flex;
    align-items: center;
    align-content: center;
    margin-right: 10px;
    margin-bottom: 10px;

    .el-cascader {
      width: 180px;
    }
    > span {
      margin: 0 10px;
    }

    .unit {
      width: 80px;
    }
    .quantity {
      width: 64px;
    }
    .done {
      width: 90px;
    }
    .doneselect {
      width: 90px;
    }

    .values,
    .operator {
      width: 110px;
    }
  }
}
</style>

<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
