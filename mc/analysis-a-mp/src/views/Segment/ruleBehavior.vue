<template>
  <div>
    <div class="behavior-content" :key="unique" style="padding-left: 15px;">
      <div class="behavior-connector" v-if="behaviorTemp.events.length > 1">
        <div class="connector-box">
          <span @click="onConnectorSwitched" v-text="behaviorTemp.operator == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <div class="behavior-list" v-if="behaviorTemp.events.length > 0">
        <div class="behavior" v-for="(event, index) in behaviorTemp.events" :key="index">
          <div class="datetime">
            <div class="event-col">
              <extDatetime
                :key="JSON.stringify(event.timeRange)"
                :proptimeidx="0"
                :propDate="[event.timeRange]"
                @timechange="
                  time => {
                    onTimeSelected(time, index)
                  }
                "
              />
            </div>
          </div>
          <div class="colitem" style="margin-right: 10px;" v-if="isGroupLabel">
            <choiceProject :propInfo="event" @changeProjects="ids => changeProjects(ids, index, event)" />
          </div>
          <div class="event-wrap" v-if="!isGroupLabel || (isGroupLabel && event.groupProjectIDs && event.groupProjectIDs.length)">
            <div class="event-row">
              <template v-if="needConsecutive(event.mode)">
                <span>连续</span>
                <div class="event-col">
                  <el-input
                    type="text"
                    size="small"
                    class="quantity"
                    v-model.number="event.measure.quantity"
                    @input="onNumberInput"
                    @keyup.native="setValues"
                  ></el-input>
                </div>
                <div class="event-col">
                  <el-select size="small" class="unit" v-model="event.measure.unit" @change="onUnitSelected(event.measure.unit, index)">
                    <el-option v-for="unit in measureUnits" :key="unit.code" :label="unit.name" :value="unit.code"></el-option>
                  </el-select>
                </div>
              </template>

              <div class="event-col">
                <el-select size="small" class="done" v-model="event.done" @change="onDoneSelected(event.done, index)">
                  <el-option value="done" label="做过"></el-option>
                  <el-option value="none" label="未做过"></el-option>
                </el-select>
              </div>
              <div class="event-col">
                <div :key="event.eventkey" class="grouptit">
                  <el-popover width="860" trigger="click" placement="bottom-start" popper-class="eventpopover" v-model="event.popVisible">
                    <PanelIndicator
                      v-if="event.popVisible"
                      :key="event.idskey"
                      :rowindex="0"
                      :conditionTemp="[{ id: event.id }]"
                      :conditiondata="eventGroups"
                      :groupProjectIDs="event.groupProjectIDs"
                      :source="source || 'segmentbehavior'"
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
                      placeholder="请选择"
                      suffix-icon="el-icon-arrow-down"
                    ></el-input>
                  </el-popover>
                </div>
              </div>

              <template v-if="!needConsecutive(event.mode) && event.done == 'done'">
                <span>的</span>
                <div class="event-col">
                  <measurePopper
                    :key="event.id + event.measure.code + event.measure.aggregation + event.idskey"
                    proptype="behavior"
                    :propevent="event"
                    :propmeasure="event.measure"
                    :eventGroups="eventGroups"
                    @changeMeasure="meacode => changeMeasure(meacode, index)"
                  />
                </div>

                <div class="event-col">
                  <el-select
                    :key="index"
                    size="small"
                    class="operator"
                    placeholder="请选择"
                    v-model="event.measure.operator"
                    @change="onOperatorSelected(index)"
                  >
                    <el-option v-for="ope in measureOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
                  </el-select>
                </div>
                <div v-if="!needValues(event.measure.operator)"></div>
                <div v-else class="event-col">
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
                  <span v-if="needTrend(event.mode)">%</span>
                </div>
              </template>
              <span v-if="!needConsecutive(event.mode) && event.done == 'done'">{{ event.measure.unitname }}</span>
              <span class="delete">
                <i class="el-icon-close" @click="onEventDeleted(index)"></i>
              </span>
            </div>
            <template v-if="needGroup(event.mode)">
              <div :key="event.eventkey" class="group-wrap">
                <span>在</span>
                <div class="group-row">
                  <div class="group-col" v-for="(group, groupIndex) in event.groups_temp" :key="group.name">
                    <span>同一</span>
                    <div class="event-col">
                      <el-popover popper-class="grouppopover" width="660" trigger="click" placement="bottom-start" v-model="group.popVisible">
                        <group-popover
                          v-if="group.popVisible"
                          :key="event.idskey"
                          :groupOptions="event.groupOptions"
                          :groupProjectIDs="event.groupProjectIDs"
                          @onGroupSelected="property => onGroupSelected(property, index, groupIndex)"
                        />

                        <el-input
                          readonly
                          size="small"
                          class="eventName"
                          slot="reference"
                          v-model="group.name"
                          placeholder="请选择"
                          suffix-icon="el-icon-arrow-down"
                        ></el-input>
                      </el-popover>
                    </div>
                    <span class="delete" v-if="event.groups.length > 1"> <i class="el-icon-close" @click="onGroupDeleted(index, groupIndex)"></i></span>
                  </div>
                  <span>场景下</span>
                  <el-button v-if="event.canAppendGroup" @click="onGroupAppended(index)">+</el-button>
                </div>
              </div>
            </template>

            <template v-if="needConsecutive(event.mode) && event.done == 'done'">
              <div class="consecutive-row">
                <span v-if="needConsecutive(event.mode)">每{{ event.measure.unitName }}的</span>
                <div class="consecutive-col">
                  <measurePopper
                    :key="event.id + event.measure.code + event.measure.aggregation + event.idskey"
                    proptype="behavior"
                    :propevent="event"
                    :propmeasure="event.measure"
                    :eventGroups="eventGroups"
                    @changeMeasure="meacode => changeMeasure(meacode, index)"
                  />
                </div>

                <template v-if="needTrend(event.mode)">
                  <div class="consecutive-col">
                    <el-select size="small" class="trend" v-model="event.measure.trend">
                      <el-option value="increase" label="上升"></el-option>
                      <el-option value="decrease" label="下降"></el-option>
                    </el-select>
                  </div>
                </template>

                <div class="consecutive-col">
                  <el-select :key="index" size="small" class="operator" placeholder="请选择" v-model="event.measure.operator">
                    <el-option v-for="ope in measureOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
                  </el-select>
                </div>
                <div v-if="!needValues(event.measure.operator)"></div>
                <div v-else class="consecutive-col">
                  <el-input
                    type="number"
                    size="small"
                    class="values"
                    placeholder="请输入内容"
                    v-model.number="event.measure.values[0]"
                    @input="onNumberInput"
                    @keyup.native="setValues"
                  ></el-input>
                  <template v-if="event.measure.operator == '[]'">
                    <span class="dash">-</span>
                    <el-input
                      type="number"
                      size="small"
                      class="values"
                      placeholder="请输入内容"
                      :key="index + 1"
                      v-model.number="event.measure.values[1]"
                      @input="onNumberInput"
                      @keyup.native="setValues"
                    ></el-input>
                  </template>
                  <span v-if="needTrend(event.mode)">%</span>
                </div>
                <span v-if="needConsecutive(event.mode)">{{ event.measure.unitname }}</span>
              </div>
            </template>

            <div v-if="event" class="event-filter" :class="{ multiple: event.filter && event.filter.conditions.length > 1 }">
              <filter-com
                :ref="'filter' + index"
                class="filtercontent"
                :eventlist="behaviorTemp.events"
                :ignoreFields="ignoreFields"
                :paramfilter="getparamfilter(event)"
                :key="event.id"
              />
            </div>
          </div>
        </div>
      </div>
    </div>

    <el-dropdown size="small" placement="bottom-start" @command="onEventAppended">
      <el-button type="text"><i class="plusicon">+</i>添加事件</el-button>
      <el-dropdown-menu slot="dropdown">
        <el-dropdown-item command="Common">{{ categoryname }}在过去做过某些事件</el-dropdown-item>
        <el-dropdown-item command="CommonGroup">{{ categoryname }}在过去同一条件下做过某些事件</el-dropdown-item>
        <el-dropdown-item command="Consecutive">{{ categoryname }}在过去连续一段时间做过某些事件</el-dropdown-item>
        <el-dropdown-item command="ConsecutiveTrend">{{ categoryname }}在过去连续一段时间做过某些事件的趋势</el-dropdown-item>
        <el-dropdown-item command="ConsecutiveGroup">{{ categoryname }}在过去连续一段时间同一条件下做过某些事件</el-dropdown-item>
        <el-dropdown-item command="ConsecutiveGroupTrend">{{ categoryname }}在过去连续一段时间同一条件下做过某些事件的趋势</el-dropdown-item>
      </el-dropdown-menu>
    </el-dropdown>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterCom from '@/components/search/filter'
import groupPopover from '@/views/Segment/groupPopover'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from './measurePopper.vue'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['behavior', 'eventGroups', 'categoryname', 'source', 'ignoreFields'],
  data() {
    return {
      unique: 0,
      events: [],
      measureUnits: [
        { code: 'hour', name: '小时' },
        { code: 'day', name: '天' },
        { code: 'week', name: '周' },
        { code: 'month', name: '月' },
        { code: 'year', name: '年' },
      ],
      measureOperators: [],
      behaviorTemp: [],
      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { filterCom, groupPopover, PanelIndicator, measurePopper, choiceProject },

  computed: {
    ...mapState({
      operator: state => state.operator,
      groupLabelProjects: state => state.groupLabelProjects,

      labelMeta: state => state.labelMeta, //临时代码
    }),
  },
  async created() {
    this.behaviorTemp = _.cloneDeep(this.behavior)
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    this.measureOperators = this.operator.find(x => x.dataTypes.includes('Int')).modes[0].operators
    // 初始化behavior数据
    this.behaviorTemp.events.forEach(event => {
      let matched = this.events.find(x => x.id == event.id) || {}
      if (!event.filter) {
        event.filter = {
          operator: 'and',
          conditions: [],
        }
      }
      this.$set(event, 'popVisible', false)

      this.assignEvent(matched, event)
    })
  },
  methods: {
    getBehavior() {
      let exportbehavior = _.cloneDeep(this.behaviorTemp)
      if (exportbehavior && exportbehavior.events) {
        exportbehavior.events.forEach((x, index) => (x.filter = this.$refs['filter' + index][0].exportfilter()))
      }
      return exportbehavior
    },
    onEmitEvents() {
      this.$emit(
        'onEventsChanged',
        this.behaviorTemp.events.map(x => {
          return {
            id: x.id,
            mode: x.mode,
            groups: x.groups,
            hasDone: x.done == 'done',
            propertyGroups: x.eventList[0].propertyGroups,
          }
        })
      )

      this.Event.$emit('realtimeEvent', { behavior: this.behaviorTemp })
    },
    onTimeSelected(timeRange, index) {
      this.behaviorTemp.events[index].timeRange = timeRange
    },
    onUnitSelected(unit, index) {
      let unitName = this.measureUnits.find(x => x.code == unit).name
      this.behaviorTemp.events[index].measure.unitName = unitName
    },
    onDoneSelected(done, index) {
      if (done == 'none') {
        this.behaviorTemp.events[index].measure.values = []
      }
      this.onEmitEvents()
    },
    onOperatorSelected(index) {
      this.behaviorTemp.events[index].measure.values = []
    },
    onConnectorSwitched() {
      if (this.behaviorTemp.operator == 'and') this.behaviorTemp.operator = 'or'
      else this.behaviorTemp.operator = 'and'
    },

    onEventDeleted(index) {
      this.behaviorTemp.events.splice(index, 1)
      this.onEmitEvents()
    },
    async onEventAppended(mode) {
      let event = { mode: mode, eventkey: 0 }
      let candidate = _.cloneDeep(this.events[0])
      candidate = await metadataJs.ensureHasDetail(candidate, { source: this.source || 'segmentbehavior' })

      this.$set(event, 'popVisible', false)

      this.resetEvent(event)
      this.assignEvent(candidate, event)
      this.behaviorTemp.events.push(event)
      this.onEmitEvents()
    },
    async onEventSelected(candidates, index) {
      let event = _.cloneDeep(this.behaviorTemp.events[index])
      this.$set(event, 'popVisible', false)
      let candidate = _.cloneDeep(this.events.find(x => x.id == candidates[0].id))
      candidate = await metadataJs.ensureHasDetail(candidate, { source: this.source || 'segmentbehavior' })
      this.resetEvent(event)
      this.assignEvent(candidate, event)
      this.$set(this.behaviorTemp.events, index, event)
      this.onEmitEvents()
    },

    onGroupDeleted(index, groupIndex) {
      let group = this.behaviorTemp.events[index].groups[groupIndex]
      let matched = this.behaviorTemp.events[index].groupOptions
        .map(x => x.properties)
        .reduce((x, y) => x.concat(y))
        .find(x => x.code == group)

      this.behaviorTemp.events[index].groups.splice(groupIndex, 1)
      this.behaviorTemp.events[index].groups_temp.splice(groupIndex, 1)
      matched.disabled = false
      this.behaviorTemp.events[index].canAppendGroup = true
      this.onEmitEvents()
    },
    onGroupAppended(index) {
      let matcheds = this.behaviorTemp.events[index].groupOptions
        .map(x => x.properties)
        .reduce((x, y) => x.concat(y))
        .find(x => !x.disabled)

      this.behaviorTemp.events[index].groups.push(matcheds.code)
      this.$set(matcheds, 'popVisible', false)
      this.behaviorTemp.events[index].groups_temp.push(matcheds)
      matcheds.disabled = true
      this.behaviorTemp.events[index].canAppendGroup = matcheds
      this.onEmitEvents()
    },
    onGroupSelected(property, index, groupIndex) {
      let that = this.behaviorTemp.events[index]
      let properties = that.groupOptions.map(x => x.properties).reduce((x, y) => x.concat(y))
      let origin = properties.find(x => x.code == that.groups[groupIndex])
      let matched = properties.find(x => x.code == property.code)

      this.$set(matched, 'popVisible', false)
      that.groups.splice(groupIndex, 1, matched.code)
      that.groups_temp.splice(groupIndex, 1, matched)

      origin.disabled = false
      matched.disabled = true
      this.onEmitEvents()
    },
    changeMeasure(measure, idx) {
      this.$set(this.behaviorTemp.events[idx].measure, 'code', measure.code)
      this.$set(this.behaviorTemp.events[idx].measure, 'unitname', measure.unit)
      this.$set(this.behaviorTemp.events[idx].measure, 'aggregation', measure.aggregation)
      this.$set(this.behaviorTemp.events[idx].measure, 'showname', measure.showname)
    },
    resetEvent(event) {
      event.filter = {
        operator: 'and',
        conditions: [],
      }
      event.groups = []

      if (event.measure) event.measure.code = null
      if (!event.done) event.done = 'done'
      if (!event.mode) event.mode = 'Common'
      if (!event.timeRange)
        event.timeRange = {
          mode: 'Absolute',
          start: this.moment()
            .subtract(14, 'days')
            .format('YYYY-MM-DD'),
          end: this.moment().format('YYYY-MM-DD'),
        }
    },
    assignEvent(candidate, origin) {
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
      // measure
      if (!origin.measure) origin.measure = {}
      let firstMea = ''
      if (!origin.measure.code) {
        firstMea = measureOptions[0]
        let showname = firstMea.name
        if (firstMea.aggregations && firstMea.aggregations.length > 0) {
          const findAgg = firstMea.aggregations[0]
          showname = firstMea.name + '的' + findAgg.name
        }

        origin.measure.code = firstMea.code
        origin.measure.showname = showname
        origin.measure.values = []
        origin.measure.unitname = firstMea.unit
        origin.measure.operator = this.measureOperators[0].code
        origin.measure.aggregation = firstMea.aggregations ? firstMea.aggregations[0].code : null
      } else {
        firstMea = measureOptions.find(x => x.code === origin.measure.code)
        if (firstMea) {
          let showname = firstMea.name
          if (origin.measure.aggregation) {
            const findAgg = firstMea.aggregations.find(ag => ag.code === origin.measure.aggregation)
            showname = firstMea.name + '的' + findAgg.name
          }
          origin.measure.showname = showname
        }
      }
      // trend
      if (!origin.measure.trend && this.needTrend(origin.mode)) origin.measure.trend = 'increase'

      // group
      if (this.needGroup(origin.mode)) {
        // 拷贝一下，避免和筛选条件同一个引用
        let groupOptions = candidate.propertyGroups
          .map(x => {
            return {
              groupName: x.groupName,
              properties: x.properties.filter(p => p.dataType == 'String'),
            }
          })
          .filter(x => x.properties.length > 0)
        groupOptions = _.cloneDeep(groupOptions)
        let properties = groupOptions.map(x => x.properties).reduce((x, y) => x.concat(y))

        if (origin.groups.length == 0 && groupOptions.length > 0) {
          origin.groups = [groupOptions[0].properties[0].code]
          origin.groups_temp = [groupOptions[0].properties[0]]
        } else {
          origin.groups_temp = origin.groups.map(x => properties.find(p => p.code == x) || {})
        }
        origin.groups_temp.forEach(g => {
          g.popVisible = false
        })

        groupOptions.forEach(group => {
          group.properties.forEach(property => {
            property.disabled = origin.groups.filter(g => g == property.code).length > 0
          })
        })
        this.$set(origin, 'groupOptions', groupOptions)
        origin.canAppendGroup = properties.length > origin.groups.length
      }

      // consecutive
      if (this.needConsecutive(origin.mode)) {
        if (!origin.measure.unit) origin.measure.unit = 'day'
        origin.measure.unitName = this.measureUnits.find(x => x.code == origin.measure.unit).name
      }
      if (origin && origin.projectIDs && origin.projectIDs.length) {
        this.$set(origin, 'groupProjectIDs', origin.projectIDs)
      }
    },
    needValues(operator) {
      return !['is_not_null', 'is_null', 'is_true', 'is_false'].includes(operator)
    },
    needTrend(mode) {
      return ['ConsecutiveTrend', 'ConsecutiveGroupTrend'].includes(mode)
    },
    needGroup(mode) {
      return ['CommonGroup', 'ConsecutiveGroup', 'ConsecutiveGroupTrend'].includes(mode)
    },
    needConsecutive(mode) {
      return ['Consecutive', 'ConsecutiveTrend', 'ConsecutiveGroup', 'ConsecutiveGroupTrend'].includes(mode)
    },
    setValues() {},
    onNumberInput(value) {
      return value.replace(/[^\d]/g, '')
    },

    changeProjects(ids, index, event) {
      this.$set(event, 'groupProjectIDs', ids)
      const newids = event.idskey ? event.idskey + 1 : 1
      this.$set(event, 'idskey', newids)

      let candidate = this.events.find(x => !x.projectIDs.length || ids.every(y => x.projectIDs.includes(y)))
      let newevent = _.cloneDeep(this.behaviorTemp.events[index])
      this.$set(newevent, 'popVisible', false)
      this.resetEvent(newevent)
      this.assignEvent(candidate, newevent)
      this.$set(this.behaviorTemp.events, index, newevent)
      this.onEmitEvents()
    },

    getparamfilter(item) {
      let param = {}
      param.filter = item.filter
      param.source = this.source || 'segmentbehavior'
      param.eventIds =
        item.eventList &&
        item.eventList.map(x => {
          return x.id
        })
      return param
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/ruleBehavior.scss';
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
</style>

<style lang="scss">
.event-filter.multiple {
  .qiebox {
    left: -4px;
  }
  .filtList {
    padding-left: 27px;
  }
}
</style>
