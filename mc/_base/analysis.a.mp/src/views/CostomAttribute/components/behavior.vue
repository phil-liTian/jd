<template>
  <div class="rulebehavior ">
    <div class="behavior-content">
      <div class="behavior-list">
        <div class="behavior" v-for="(event, index) in behaviorTemp.events" :key="index">
          <el-select size="small" class="dateRange" v-model="dateRangeVal">
            <el-option value="part" label="指定时间范围内"></el-option>
            <el-option value="all" label="上线至今"></el-option>
          </el-select>
          <div class="datetime" v-if="dateRangeVal == 'part'">
            <div class="event-col">
              <extDatetime
                :key="JSON.stringify(event.timeRange)"
                :proptimeidx="0"
                :propDate="[event.timeRange]"
                :datetypes="['Absolute']"
                @timechange="
                  time => {
                    onTimeSelected(time, index)
                  }
                "
              />
            </div>
          </div>

          <div class="event-wrap">
            <div class="event-row">
              <span>用户</span>
              <div class="event-col">
                <el-select size="small" class="doneselect" v-model="event.hasDone" @change="onDoneSelected(event.hasDone, index)">
                  <el-option :value="true" label="做过"></el-option>
                  <el-option :value="false" label="未做过"></el-option>
                </el-select>
              </div>
              <div class="event-col">
                <div :key="event.eventkey" class="grouptit">
                  <el-popover popper-class="eventpopover" width="660" trigger="click" placement="bottom-start" :disabled="isEdit" v-model="event.popVisible">
                    <PanelIndicator
                      v-if="event.popVisible"
                      :rowindex="0"
                      :conditionTemp="[{ id: event.id }]"
                      :conditiondata="eventGroups"
                      @add-eventName="
                        event => {
                          onEventSelected(event, index)
                        }
                      "
                    />
                    <el-input
                      readonly
                      size="small"
                      slot="reference"
                      class="eventName"
                      v-model="event.name"
                      :disabled="isEdit"
                      placeholder="请选择"
                      suffix-icon="el-icon-arrow-down"
                    ></el-input>
                  </el-popover>
                </div>
              </div>
              <span>的</span>
              <div class="event-col">
                <measurePopper
                  :key="event.measure.code + event.measure.aggregation"
                  :propevent="event"
                  :propmeasure="event.measure"
                  @changeMeasure="mea => changeMeasure(event, mea, index)"
                />
              </div>
              <div class="event-col">
                <el-select :key="index" size="small" class="operator" placeholder="请选择" v-model="event.measure.operator" @change="onOperatorSelected(index)">
                  <el-option v-for="ope in measureOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
                </el-select>
              </div>
              <div class="event-col">
                <template v-if="event.measure.operator == '[]'">
                  <el-input
                    size="small"
                    class="values"
                    placeholder="请输入内容"
                    v-model.number="event.measure.values[0]"
                    @input="onNumberInput"
                    @keyup.native="setValues"
                  ></el-input>
                  <span class="dash">-</span>
                  <el-input
                    size="small"
                    class="values"
                    :key="index + 1"
                    placeholder="请输入内容"
                    v-model.number="event.measure.values[1]"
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
                    v-model.number="event.measure.values[0]"
                    @input="onNumberInput"
                    @keyup.native="setValues"
                  ></el-input>
                </template>
              </div>
              <span v-if="event.measure.unitname">{{ event.measure.unitname }}</span>
              <span class="delete" v-if="behaviorTemp.events.length > 1">
                <i class="el-icon-close" @click="onEventDeleted(index)"></i>
              </span>
            </div>
            <div v-if="event" class="event-filter" :class="{ multiple: event.filter && event.filter.conditions.length > 1 }">
              <filter-com :ref="'filter' + index" class="filtercontent" :eventlist="behaviorTemp.events" :paramfilter="getparamfilter(event)" :key="event.id" />
            </div>
          </div>
        </div>
      </div>
    </div>
    <div>
      <el-button type="text" @click="addEvent"><i class="plusicon">+</i>添加事件</el-button>
    </div>
    <div class="showbox">
      <span>显示为</span>
      <el-input v-model="behaviorTemp.title" size="small"></el-input>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import _ from 'lodash'
import filterCom from '@/components/search/filter'
import groupPopover from '@/views/Segment/groupPopover'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from './measurePopper.vue'

export default {
  name: 'rulebehavior',
  props: ['behavior'],
  data() {
    return {
      isEdit: false,
      dateRangeVal: 'part',
      checked: false,
      eventGroups: null,
      events: [],
      measureUnits: [
        { code: 'hour', name: '小时' },
        { code: 'day', name: '天' },
        { code: 'week', name: '周' },
        { code: 'month', name: '月' },
      ],
      props: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      measureOperators: [],
      behaviorTemp: {},
    }
  },
  components: { filterCom, groupPopover, PanelIndicator, measurePopper },
  computed: {
    ...mapState({
      operator: state => state.operator,
      featureMeta: state => state.featureMeta,
    }),
  },
  created() {
    this.initMetaData('user')
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    this.measureOperators = this.operator.find(x => x.dataTypes.includes('Int')).modes[0].operators

    this.behaviorTemp = this.initBehavior(this.behavior)
  },
  methods: {
    initBehavior(item) {
      let temp = {}
      if (item.id) {
        this.isEdit = true
        const def = JSON.parse(item.definition)
        temp.id = item.id
        temp.title = def.title

        temp.events = def.filter.behavior.events.map(x => {
          const timeRange = x.timeRange
          if (timeRange.mode === 'Relative' && timeRange.relative && timeRange.relative.unit === 'All') {
            this.dateRangeVal = 'all'
          }
          let event = {
            id: x.id,
            hasDone: x.hasDone,
            filter: x.filter,
            measure: x.measure,
            timeRange: x.timeRange,
            popVisible: false,
            eventkey: 0,
          }
          let candidate = this.events.find(evt => evt.id === x.id)
          this.resetEvent(event)
          this.assignEvent(candidate, event)
          return event
        })
      } else {
        temp = {
          operator: 'and',
          events: [],
        }
        let candidate = this.events[0]
        let event = { eventkey: 0, popVisible: false }
        this.resetEvent(event)
        this.assignEvent(candidate, event)
        temp.events.push(event)
      }
      return temp
    },
    initMetaData(category) {
      let matched = this.featureMeta.categories.filter(x => x.code == category)[0]
      this.eventGroups = this.featureMeta.eventGroups
        .map(x => {
          return {
            groupName: x.groupName,
            events: x.events
              .map(e => {
                e.propertyGroups = e.propertyGroups.map(pg => {
                  return {
                    groupName: pg.groupName,
                    properties: pg.properties.filter(p => p.usages.includes('Group')),
                  }
                })
                return e
              })
              .filter(e => matched.eventIDs.includes(e.id)),
          }
        })
        .filter(x => x.events.length > 0)
    },
    addEvent() {
      let event = { eventkey: 0, popVisible: false }
      let candidate = this.events[0]
      this.resetEvent(event)
      this.assignEvent(candidate, event)
      this.behaviorTemp.events.push(event)
    },
    resetEvent(event, idx) {
      if (!event.filter) {
        event.filter = {
          operator: 'and',
          conditions: [],
        }
      } else {
        const conditions = event.filter.conditions.map(x => {
          return x
        })
        event.filter = {
          operator: 'and',
          conditions,
        }
      }
      event.groups = []
      // if (!event.measure) event.measure.code = null
      if (!event.hasDone && event.hasDone !== false) event.hasDone = true
      const findidxevt = (idx || idx === 0) && this.behaviorTemp && this.behaviorTemp.events && this.behaviorTemp.events[idx]
      if (findidxevt) {
        event.timeRange = findidxevt.timeRange
      } else if (!event.timeRange)
        event.timeRange = {
          mode: 'Absolute',
          start: this.moment()
            .subtract(14, 'days')
            .format('YYYY-MM-DD'),
          end: this.moment().format('YYYY-MM-DD'),
        }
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
        const findmea = origin.measureOptions[1]
        origin.measure.code = origin.measureOptions[1].code
        origin.measure.values = []
        origin.measure.unitname = origin.measureOptions[1].unit
        origin.measure.operator = this.measureOperators[0].code
        origin.measure.aggregation = origin.measureOptions[1].aggregations ? origin.measureOptions[1].aggregations[0].code : null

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
    onEventSelected(candidates, idx) {
      let event = _.cloneDeep(this.behaviorTemp.events[idx])
      this.$set(event, 'popVisible', false)
      let candidate = this.events.find(x => x.id == candidates[0].id)
      this.resetEvent(event, idx)
      this.assignEvent(candidate, event)
      this.$set(this.behaviorTemp.events, idx, event)
      // this.onEmitEvents()
    },
    onEventDeleted(idx) {
      this.behaviorTemp.events.splice(idx, 1)
    },

    changeMeasure(event, mea, index) {
      let measure = this.behaviorTemp.events[index].measure
      this.$set(measure, 'code', mea.code)
      this.$set(measure, 'unitname', mea.unitname)
      this.$set(measure, 'aggregation', mea.aggregation)
      this.$set(measure, 'showname', mea.showname)
      this.$set(measure, 'category', mea.category)
      this.$set(measure, 'dataType', mea.dataType)
      this.$set(measure, 'target', mea.target)
    },

    onEmitEvents() {
      this.$emit(
        'onEventsChanged',
        this.behaviorTemp.events.map(x => {
          return {
            id: x.id,
            mode: x.mode,
            groups: x.groups,
            hasDone: x.hasDone,
            propertyGroups: x.eventList[0].propertyGroups,
          }
        })
      )

      this.Event.$emit('realtimeEvent', { behavior: this.behaviorTemp })
    },
    onTimeSelected(timeRange, index) {
      this.behaviorTemp.events[index].timeRange = timeRange
    },
    onDoneSelected(done, index) {
      if (done) {
        this.behaviorTemp.events[index].measure.values = []
      }
      // this.onEmitEvents()
    },
    //指标模糊匹配
    matchSoftly(node, keyword) {
      return this.$commonJs.matchSoftly(node.text, keyword)
    },
    onNumberInput(value) {
      return value.replace(/[^\d]/g, '')
    },
    onOperatorSelected() {},
    setValues() {},

    getparamfilter(item) {
      let param = {}
      param.filter = item.filter
      param.source = 'feature'
      param.eventIds =
        item.eventList &&
        item.eventList.map(x => {
          return x.id
        })
      return param
    },
    exportParam() {
      let events = this.behaviorTemp.events.map((x, i) => {
        const filter = this.$refs['filter' + i][0].exportfilter()

        let timeRange = x.timeRange
        if (this.dateRangeVal === 'all') {
          timeRange = { mode: 'Relative', relative: { unit: 'All', defines: [{}] } }
        }

        let measure = {
          code: x.measure.code,
          operator: x.measure.operator,
          values: x.measure.values,
        }
        if (x.measure.aggregation) {
          measure.aggregation = x.measure.aggregation
        }
        return {
          id: x.id,
          mode: 'Common',
          hasDone: x.hasDone,
          measure,
          groups: [],
          filter,
          timeRange,
        }
      })
      let param = {
        title: this.behaviorTemp.title,
        filter: {
          behavior: {
            operator: 'and',
            events,
          },
        },
      }
      return param
    },
  },
  mounted() {
    const _this = this
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/ruleBehavior.scss';
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.showbox {
  display: flex;
  margin-top: 10px;
  span {
    flex-shrink: 0;
    width: 60px;
  }
  .el-input {
    width: 250px;
  }
}
.dateRange {
  margin-right: 10px;
  flex-shrink: 0;
  height: 32px;
}
</style>
