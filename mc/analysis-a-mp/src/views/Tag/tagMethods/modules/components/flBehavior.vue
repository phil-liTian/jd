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
                    <el-popover width="660" trigger="click" placement="bottom-start" popper-class="eventpopover" v-model="event.popVisible" :disabled="isEdit">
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
                        :disabled="isEdit"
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

                <div v-if="event" class="event-col">
                  <template class="group-row" v-for="(group, groupIndex) in event.groups">
                    <el-select size="small" class="firstlast" v-model="event.moment" :disabled="groupIndex > 0">
                      <el-option value="first" label="首次发生"></el-option>
                      <el-option value="last" label="末次发生"></el-option>
                    </el-select>
                    <span>的</span>
                    <div class="group-col">
                      <el-popover
                        popper-class="grouppopover"
                        width="660"
                        trigger="click"
                        placement="bottom-start"
                        v-model="group.popVisible"
                        :disabled="group.isDisabled"
                        :key="groupIndex"
                      >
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
                          :disabled="group.isDisabled"
                          placeholder="请选择"
                          suffix-icon="el-icon-arrow-down"
                          :title="group.name && group.name.length > 11 ? group.name : false"
                        ></el-input>
                      </el-popover>
                    </div>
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
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'openfirstbehavior',
  props: ['behavior', 'tagid', 'metadata'],
  data() {
    return {
      isEdit: false,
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
      showRemarkFlag: null,
      propertyGroups: [],

      events: [],
      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { filterCom, groupPopover, PanelIndicator, choiceProject },
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  async created() {
    await this.initMetaData('user')
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    this.measureOperators = this.operator.find(x => x.dataTypes.includes('Int')).modes[0].operators
    this.behaviorTemp = await this.initBehavior(this.behavior)
  },
  methods: {
    async initBehavior(item) {
      let temp = {
        operator: 'and',
        events: [],
      }
      if (this.tagid && item && item.filter) {
        this.isEdit = true
        const def = _.cloneDeep(item.filter)
        def.behavior.events.map(async (evt, idx) => {
          const event = await this.initEvent(evt, idx, true)
          temp.events.push(event)
          const timeRange = evt.timeRange
        })
      } else {
        const event = await this.initEvent(null, -1)
        temp.events.push(event)
      }
      return temp
    },
    async initMetaData(category) {
      let matched = this.metadata.categories.filter(x => x.code == category)[0]
      matched = await metadataJs.ensureHasDetail(matched, { source: 'labelentity' })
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
    async initEvent(item, idx, isEdit) {
      let event =
        item && item.moment
          ? { eventkey: 0, moment: item.moment, groups: [], filter: item.filter, timeRange: item.timeRange, popVisible: false }
          : { eventkey: 0, moment: 'first', groups: [], popVisible: false }
      if (item && item.projectIDs) {
        event.groupProjectIDs = item.projectIDs
      }
      let candidate = item ? this.events.find(x => x.id == item.id) : this.events.find(x => x.id == 25001)
      if (!candidate) {
        candidate = this.events[0]
      }
      candidate = await metadataJs.ensureHasDetail(candidate, { source: 'labelbehavior' })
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

      if (event.groups && event.groups.length == 0 && groupOptions && groupOptions.length > 0) {
        event.groups =
          item && item.momentGroups
            ? item.momentGroups.map(x => {
                const groupitem = this.propertyGroups.find(grp => grp.code == x.code)
                return {
                  code: groupitem.code,
                  name: groupitem.name,
                  dataType: groupitem.dataType,
                  title: x.title,
                  popVisible: false,
                  isDisabled: isEdit,
                }
              })
            : [
                {
                  code: groupOptions[0].properties[0].code,
                  name: groupOptions[0].properties[0].name,
                  dataType: groupOptions[0].properties[0].dataType,
                  title: '',
                  popVisible: false,
                  isDisabled: isEdit,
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
      let event = await this.initEvent(candidate, idx)
      if (this.behaviorTemp.events[idx].groupProjectIDs) {
        event.groupProjectIDs = this.behaviorTemp.events[idx].groupProjectIDs
      }
      this.$set(this.behaviorTemp.events, idx, event)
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
      let showTitles = []
      let isSameTtile = false
      let events = this.behaviorTemp.events.map((x, i) => {
        const filter = this.$refs['filter' + i][0].exportfilter()
        const momentGroups = x.groups.map(g => {
          if (showTitles.includes(g.title)) {
            isSameTtile = true
          }
          showTitles.push(g.title)
          return {
            code: g.code,
            title: g.title,
            dataType: g.dataType,
          }
        })
        let timeRange = x.timeRange
        return {
          id: x.id,
          projectIDs: x.groupProjectIDs,
          hasDone: true,
          moment: x.moment,
          filter,
          groups: [],
          momentGroups,
          timeRange,
        }
      })
      let param = {
        behavior: {
          operator: 'and',
          events,
        },
      }
      if (isSameTtile) {
        this.$confirm('名称不能重复！', '提示', {
          confirmButtonText: '确定',
          showCancelButton: false,
          type: 'warning',
        })
        return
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
          margin: 0 10px;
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
