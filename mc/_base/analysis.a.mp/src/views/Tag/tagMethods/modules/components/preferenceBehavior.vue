<template>
  <div class="rulebehavior openfirstbehavior tag-behavior">
    <div class="behavior-content">
      <div class="behavior-list">
        <div class="behavior" v-for="(event, index) in behaviorTemp.events" :key="index">
          <div class="event-wrap">
            <div class="event-row">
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
              <div class="event-col" style="margin-right: 10px;" v-if="isGroupLabel">
                <choiceProject :propInfo="event" @changeProjects="ids => changeProjects(ids, index, event)" />
              </div>
              <template v-if="!isGroupLabel || (isGroupLabel && event.groupProjectIDs && event.groupProjectIDs.length)">
                <div class="event-col">
                  用户做过
                </div>
                <div class="event-col">
                  <div :key="event.eventkey" class="grouptit">
                    <el-popover width="660" trigger="click" placement="bottom-start" popper-class="eventpopover" v-model="event.popVisible">
                      <PanelIndicator
                        v-if="event.popVisible"
                        :rowindex="0"
                        :conditionTemp="[{ id: event.id }]"
                        :conditiondata="eventGroups"
                        :groupProjectIDs="event.groupProjectIDs"
                        source="labelbehavior"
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
                        :title="event.name && event.name.length > 11 ? event.name : false"
                      ></el-input>
                    </el-popover>
                  </div>
                </div>
                <!-- <i class="wenhao iconfont iconwenhao4">
                <span>用户若在所选时间范围内做过“CRM会员消费”事件，并且按“首次发生”的“店铺名称”分组设置，则生成的自定义属性为“首次消费店铺：店铺名称”</span>
              </i> -->
                <measurePopper
                  :key="event.id + event.measure.code + event.measure.aggregation + event.idskey"
                  proptype="behavior"
                  :propevent="event"
                  :propmeasure="event.measure"
                  :eventGroups="eventGroups"
                  @changeMeasure="meacode => changeMeasure(meacode, index)"
                />

                <div v-if="event" class="event-col">
                  <template v-for="(group, groupIndex) in event.groups">
                    <span style="margin-left: 0;">的前</span>
                    <el-select size="small" style="width: 100px;margin-right: 10px;" v-model="event.numbers">
                      <el-option :value="1" label="1"></el-option>
                      <el-option :value="2" label="2"></el-option>
                      <el-option :value="3" label="3"></el-option>
                      <el-option :value="4" label="4"></el-option>
                      <el-option :value="5" label="5"></el-option>
                    </el-select>
                    <span style="margin-left: 0;">名</span>
                    <div class="group-col">
                      <el-popover popper-class="grouppopover" width="660" trigger="click" placement="bottom-start" v-model="group.popVisible" :key="groupIndex">
                        <group-popover
                          v-if="group.popVisible"
                          :groupOptions="event.groupOptions"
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
                          :title="group.name && group.name.length > 11 ? group.name : false"
                        ></el-input>
                      </el-popover>
                    </div>
                    <el-checkbox v-model="isShowMeasureNumber" style="margin:0 10px;"></el-checkbox>
                    <span style="margin-left: 0;">存储统计值</span>
                    <!-- <span>分组</span> -->
                    <!-- <span>显示为</span>
                  <el-input v-model="group.title" size="small"></el-input>
                  <span class="delete" v-if="event.groups.length > 1"> <i class="el-icon-close" @click="onGroupDeleted(index, groupIndex)"></i></span> -->
                  </template>
                </div>
              </template>
            </div>

            <div v-if="event" class="event-group">
              <div class="group-box"></div>
              <!-- <el-button class="addbtn" type="text" @click="addGroup"><i class="plusicon">+</i>添加分组</el-button> -->
            </div>

            <div v-if="event" class="event-filter" :class="{ multiple: event.filter && event.filter.conditions.length > 1 }">
              <filter-com
                :ref="'filter' + index"
                class="filtercontent"
                :eventlist="behaviorTemp.events"
                :paramfilter="getparamfilter(event)"
                :ignoreFields="['_usersegment_name']"
                :key="event.id"
              />
            </div>
          </div>
        </div>
      </div>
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
import measurePopper from '@/views/Segment/measurePopper.vue'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'openfirstbehavior',
  props: ['behavior', 'tagid', 'metadata'],
  data() {
    return {
      eventGroups: null,
      events: [],
      props: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      measureOperators: [],
      behaviorTemp: {},
      showRemarkFlag: null,
      propertyGroups: [],
      isShowMeasureNumber: false,

      events: [],
      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { filterCom, groupPopover, PanelIndicator, measurePopper, choiceProject },
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  async created() {
    this.initMetaData('user')
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    this.measureOperators = this.operator.find(x => x.dataTypes.includes('Int')).modes[0].operators
    this.behaviorTemp = await this.initBehavior(this.behavior)
  },
  methods: {
    async initBehavior(item) {
      let temp = {
        events: [],
      }
      if (this.tagid && item) {
        const def = _.cloneDeep(item)
        const event = await this.initEvent(def, 0)
        temp.events.push(event)
      } else {
        const event = await this.initEvent(null, -1)
        temp.events.push(event)
      }
      return temp
    },
    initMetaData(category) {
      let matched = this.metadata.categories.filter(x => x.code == category)[0]
      this.eventGroups = this.metadata.eventGroups
        .map(x => {
          return {
            groupName: x.groupName,
            events: x.events.filter(e => {
              return matched.eventIDs.includes(e.id)
            }),
          }
        })
        .filter(x => x.events.length > 0)
    },
    async initEvent(item, idx, ev) {
      const eventComp = item && !ev && item.components.find(x => x.type == 'Event')
      const groupComp = item && !ev && item.components.find(x => x.type == 'Group')
      const numberPickerComp = item && !ev && item.components.find(x => x.type == 'NumberPicker')
      const timePickerComp = item && !ev && item.components.find(x => x.type == 'TimePicker')

      this.isShowMeasureNumber = (item && !ev && item.isShowMeasureNumber) || false
      let event =
        item && !ev
          ? {
              eventkey: 0,
              measure: eventComp.events[0].measures[0],
              groups: groupComp.groups,
              filter: eventComp.filter,
              timeRange: timePickerComp.timeRange,
              numbers: numberPickerComp.numbers[0],
              popVisible: false,
            }
          : { eventkey: 0, groups: [], numbers: 1, popVisible: false }
      if (eventComp && eventComp.events[0] && eventComp.events[0].projectIDs) {
        event.groupProjectIDs = eventComp.events[0].projectIDs
      }
      let candidate = item && !ev ? this.events.find(x => x.id == eventComp.events[0].id) : ev ? item : this.events.find(x => x.id == 25001)
      if (!candidate) {
        candidate = _.cloneDeep(this.events[0])
      }
      candidate = await metadataJs.ensureHasDetail(candidate, { source: this.source || 'labelbehavior' })

      let groupOptions =
        candidate &&
        candidate.propertyGroups
          // .filter(x => x.groupCode === 'event')
          .map(x => {
            return {
              groupName: x.groupName,
              properties: x.properties.filter(p => ['String', 'Date', 'Int', 'Double'].includes(p.dataType) && p.usages.includes('Group')),
            }
          })
          .filter(x => x.properties.length > 0)
      groupOptions = _.cloneDeep(groupOptions) || []
      this.propertyGroups = groupOptions.length > 0 && groupOptions.map(x => x.properties).reduce((x, y) => x.concat(y))

      if (event.groups && groupOptions && groupOptions.length > 0) {
        event.groups =
          item && groupComp.groups
            ? groupComp.groups.map(x => {
                const groupitem = this.propertyGroups.find(grp => grp.code == x.code)
                return {
                  code: groupitem.code,
                  category: groupitem.category,
                  name: groupitem.name,
                  dataType: groupitem.dataType,
                  title: x.title,
                  popVisible: false,
                }
              })
            : [
                {
                  code: groupOptions[0].properties[0].code,
                  category: groupOptions[0].properties[0].category,
                  name: groupOptions[0].properties[0].name,
                  dataType: groupOptions[0].properties[0].dataType,
                  title: '',
                  popVisible: false,
                },
              ]
      }

      groupOptions.forEach(group => {
        group.properties.forEach(property => {
          property.disabled = event.groups.filter(g => g == property.code).length > 0
        })
      })
      this.$set(event, 'groupOptions', groupOptions)
      event.canAppendGroup = this.propertyGroups.length > event.groups.length
      if (candidate) {
        this.$set(event, 'id', candidate.id)
        this.$set(event, 'name', candidate.name)
        const newcandidate = [candidate].map(x => {
          const propertyGroups = x.propertyGroups
            .map(g => {
              const properties = g.properties.filter(p => ['Double'].includes(p.dataType))
              return {
                ...g,
                properties,
              }
            })
            .filter(g => g.properties && g.properties.length)
          return {
            ...x,
            propertyGroups,
          }
        })
        this.$set(event, 'eventList', newcandidate)
      }

      // measure
      let measureOptions =
        (candidate.fixedMeasures &&
          candidate.fixedMeasures
            .concat(candidate.propertyGroups[0].properties.filter(x => x.usages && x.usages.includes('Measure')))
            .concat(
              candidate.propertyGroups[1].properties.filter(x => x.aggregations && x.aggregations.length > 0 && x.usages && x.usages.includes('Measure'))
            )) ||
        []

      if (!event.measure) event.measure = {}
      let firstMea = ''
      if (!event.measure.code) {
        firstMea = measureOptions[0]
        let showname = firstMea.name
        if (firstMea.aggregations && firstMea.aggregations.length > 0) {
          const findAgg = firstMea.aggregations[0]
          showname = firstMea.name + '的' + findAgg.name
        }
        event.measure.category = firstMea.category
        event.measure.code = firstMea.code
        event.measure.dataType = firstMea.dataType
        event.measure.showname = showname
        event.measure.values = []
        event.measure.unitname = firstMea.unit
        event.measure.aggregation = firstMea.aggregations ? firstMea.aggregations[0].code : null
      } else {
        firstMea = measureOptions.find(x => x.code === event.measure.code)
        let showname = firstMea && firstMea.name
        if (event.measure.aggregation && firstMea) {
          const findAgg = firstMea.aggregations.find(ag => ag.code === event.measure.aggregation)
          showname = firstMea.name + '的' + findAgg.name
        }
        event.measure.showname = showname
      }

      this.resetEvent(event, idx)
      return event
    },
    resetEvent(event, idx) {
      if (!event.filter) {
        event.filter = {
          operator: 'and',
          conditions: [],
        }
      }
      // if (event.measure) event.measure.code = null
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

    onTimeSelected(timeRange, index) {
      this.behaviorTemp.events[index].timeRange = timeRange
    },
    async onEventSelected(candidates, idx) {
      let candidate = this.events.find(x => x.id == candidates[0].id)
      let event = await this.initEvent(candidate, idx, 'event')
      if (this.behaviorTemp.events[idx].groupProjectIDs) {
        event.groupProjectIDs = this.behaviorTemp.events[idx].groupProjectIDs
      }
      this.$set(this.behaviorTemp.events, idx, event)
    },
    changeMeasure(measure, idx) {
      this.$set(this.behaviorTemp.events[idx].measure, 'category', measure.category)
      this.$set(this.behaviorTemp.events[idx].measure, 'code', measure.code)
      this.$set(this.behaviorTemp.events[idx].measure, 'dataType', measure.dataType)
      this.$set(this.behaviorTemp.events[idx].measure, 'unitname', measure.unit)
      this.$set(this.behaviorTemp.events[idx].measure, 'aggregation', measure.aggregation)
      this.$set(this.behaviorTemp.events[idx].measure, 'showname', measure.showname)
    },
    addGroup() {
      const firstgroup = this.propertyGroups[0]
      if (!firstgroup) return
      const groupitem = {
        code: firstgroup.code,
        name: firstgroup.name,
        dataType: firstgroup.dataType,
        title: '',
        popVisible: false,
      }
      this.behaviorTemp.events[0].groups.push(groupitem)
    },
    onGroupDeleted(idx, groupidx) {
      this.behaviorTemp.events[idx].groups.splice(groupidx, 1)
    },
    onGroupSelected(property, index, groupIndex) {
      const newitem = {
        code: property.code,
        name: property.name,
        dataType: property.dataType,
        title: '',
        popVisible: false,
      }
      this.$set(this.behaviorTemp.events[index].groups, groupIndex, newitem)
    },

    changeProjects(ids, index, event) {
      this.$set(event, 'groupProjectIDs', ids)
      const newids = event.idskey ? event.idskey + 1 : 1
      this.$set(event, 'idskey', newids)

      // let candidate = this.events.find(x => !x.projectIDs.length || ids.every(y => x.projectIDs.includes(y)))
      let newevent = _.cloneDeep(this.behaviorTemp.events[index])
      this.$set(newevent, 'popVisible', false)
      this.resetEvent(newevent)
      // this.assignEvent(candidate, newevent)
      this.$set(this.behaviorTemp.events, index, newevent)
      // this.onEmitEvents()
    },

    getparamfilter(item) {
      let param = {}
      param.filter = item.filter
      param.source = 'labelbehavior'
      param.eventIds = [item.id]
      return param
    },
    exportParamBehavior() {
      const firstItem = this.behaviorTemp.events[0]
      const events = [
        {
          id: firstItem.id,
          projectIDs: firstItem.groupProjectIDs,
          measures: [
            {
              code: firstItem.measure.code,
              text: firstItem.measure.showname,
              dataType: firstItem.measure.dataType,
              category: firstItem.measure.category,
              aggregation: firstItem.measure.aggregation,
            },
          ],
        },
      ]
      const groups = firstItem.groups.map(x => {
        return {
          eventID: null,
          code: x.code,
          mode: '',
          preset: 'raw_value',
          dataType: x.dataType,
          category: x.category,
          ranges: [],
        }
      })

      const filter = this.$refs['filter0'][0].exportfilter()
      const components = [
        { events, groups: null, filter, code: 'C100', type: 'Event' },
        { groups, source: 'Event', eventIDs: [firstItem.id], code: 'C101', type: 'Group' },
        {
          numbers: [firstItem.numbers],
          code: 'C102',
          type: 'NumberPicker',
        },
        {
          timeRange: firstItem.timeRange,
          code: 'C103',
          type: 'TimePicker',
        },
      ]

      let param = {
        components,
        isShowMeasureNumber: this.isShowMeasureNumber,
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
.openfirstbehavior {
  .event-group {
    .group-box {
      .group-row {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        margin-bottom: 10px;
        > span {
          &:first-of-type {
            margin-left: 15px;
          }
        }
        .el-input {
          flex: 1;
          max-width: 250px;
        }
        .delete {
          margin-left: 0;
          width: 20px;
          cursor: pointer;
          text-align: center;
          @include high_color1($highcolor-cheng);
        }
      }
    }
  }
  .addbtn {
    margin-left: 15px;
  }
  .event-filter {
    margin-left: 15px;
  }
  .dateRange {
    margin-right: 10px;
    flex-shrink: 0;
    height: 32px;
  }
}
</style>
<style lang="scss">
.tag-behavior {
  .event-filter {
    .addbtn {
      margin-left: -40px;
    }
  }
}
</style>
