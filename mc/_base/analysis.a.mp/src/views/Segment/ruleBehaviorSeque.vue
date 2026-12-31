<template>
  <div>
    <div class="behavior-content" v-if="behaviorTemp.events && behaviorTemp.events.length" style="padding-left: 15px;">
      <div class="datetime">
        <extDatetime
          :key="JSON.stringify(behaviorTemp.timeRange)"
          :proptimeidx="0"
          :propDate="[behaviorTemp.timeRange]"
          @timechange="
            time => {
              onTimeSelected(time, 0)
            }
          "
        />
        <div class="colitem" style="margin-right: 10px;" v-if="isGroupLabel">
          <choiceProject :propInfo="behaviorTemp" @changeProjects="ids => changeProjects(ids, behaviorTemp)" />
        </div>
        <span>用户依次做过</span>
      </div>
      <div
        class="behavior-list"
        v-if="behaviorTemp.events.length > 0 && (!isGroupLabel || (isGroupLabel && behaviorTemp.groupProjectIDs && behaviorTemp.groupProjectIDs.length))"
        :key="behaviorTemp.events.length"
      >
        <div class="behavior" v-for="(event, index) in behaviorTemp.events" :key="index">
          <div class="event-wrap">
            <div class="event-row">
              <div class="event-col">
                <span>{{ index + 1 }}、</span>
                <div :key="event.eventkey" class="grouptit">
                  <el-popover width="660" trigger="click" placement="bottom-start" popper-class="eventpopover" v-model="event.popVisible">
                    <PanelIndicator
                      v-if="event.popVisible"
                      :key="event.idskey"
                      :rowindex="0"
                      :conditionTemp="[{ id: event.id }]"
                      :conditiondata="eventGroups"
                      :groupProjectIDs="behaviorTemp.groupProjectIDs || []"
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
              <span class="delete">
                <i class="el-icon-close" @click="onEventDeleted(index)"></i>
              </span>
            </div>
            <div class="event-filter" :class="{ multiple: event.filter && event.filter.conditions.length > 1 }">
              <filter-com
                :ref="'filter' + index"
                class="filtercontent"
                :eventlist="behaviorTemp.events"
                :paramfilter="getparamfilter(event)"
                :ignoreFields="ignoreFields"
                @eventchange="eventchange"
                :key="event.id"
              />
            </div>
          </div>
        </div>
      </div>
    </div>

    <el-button
      v-if="
        behaviorTemp.events.length < 5 &&
          (!isGroupLabel ||
            (isGroupLabel && behaviorTemp.groupProjectIDs && behaviorTemp.groupProjectIDs.length) ||
            (isGroupLabel && !behaviorTemp.groupProjectIDs.length && !behaviorTemp.events.length))
      "
      type="text"
      @click="onEventAppended"
      :style="{ 'padding-left': behaviorTemp.events.length ? '225px' : 0 }"
    >
      <i class="plusicon">+</i>添加事件
    </el-button>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterCom from '@/components/search/filter'
import PanelIndicator from '@/components/search/PanelIndicator'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['behavior', 'eventGroups', 'categoryname', 'source', 'ignoreFields'],
  data() {
    return {
      events: [],
      measureOperators: [],
      behaviorTemp: [],

      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { filterCom, PanelIndicator, choiceProject },

  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  async created() {
    this.behaviorTemp = this.behavior ? _.cloneDeep(this.behavior) : {}
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    this.measureOperators = this.operator.find(x => x.dataTypes.includes('Int')).modes[0].operators
    // 初始化behavior数据
    if (this.behaviorTemp.events) {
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
    } else {
      this.behaviorTemp = {
        events: [],
        timeRange: {
          mode: 'Absolute',
          start: this.moment()
            .subtract(14, 'days')
            .format('YYYY-MM-DD'),
          end: this.moment().format('YYYY-MM-DD'),
        },
      }
    }

    if (this.isGroupLabel) {
      this.$set(this.behaviorTemp, 'groupProjectIDs', (this.behaviorTemp.events && this.behaviorTemp.events[0] && this.behaviorTemp.events[0].projectIDs) || [])
    }
  },
  methods: {
    getSequence() {
      let exportbehavior = _.cloneDeep(this.behaviorTemp)
      exportbehavior.events.forEach((x, index) => (x.filter = this.$refs['filter' + index][0].exportfilter()))
      const events = exportbehavior.events.map(x => {
        return this.isGroupLabel && exportbehavior.groupProjectIDs
          ? {
              id: x.id,
              projectIDs: exportbehavior.groupProjectIDs,
              filter: x.filter,
            }
          : {
              id: x.id,
              filter: x.filter,
            }
      })
      return events && events.length
        ? {
            events,
            timeRange: exportbehavior.timeRange,
          }
        : null
    },
    onEmitEvents() {
      this.$emit(
        'onEventsChanged',
        this.behaviorTemp.events.map(x => {
          return {
            id: x.id,
            groups: x.groups,
            propertyGroups: x.eventList[0].propertyGroups,
          }
        })
      )

      this.Event.$emit('realtimeEvent', { behavior: this.behaviorTemp })
    },
    onTimeSelected(timeRange, index) {
      this.behaviorTemp.timeRange = timeRange
    },

    onEventDeleted(index) {
      this.behaviorTemp.events.forEach((x, index) => (x.filter = this.$refs['filter' + index][0].exportfilter()))
      this.behaviorTemp.events.splice(index, 1)
    },
    async onEventAppended() {
      this.behaviorTemp.events.forEach((x, index) => (x.filter = this.$refs['filter' + index][0].exportfilter()))
      let event = { eventkey: 0 }
      let candidate = _.cloneDeep(this.events[0])
      candidate = await metadataJs.ensureHasDetail(candidate, { source: this.source || 'segmentbehavior' })
      this.$set(event, 'popVisible', false)

      this.resetEvent(event)
      this.assignEvent(candidate, event)

      if (!this.behaviorTemp.events || this.behaviorTemp.events.length == 0) {
        this.behaviorTemp.events = []
        this.behaviorTemp.timeRange = {
          mode: 'Absolute',
          start: this.moment()
            .subtract(14, 'days')
            .format('YYYY-MM-DD'),
          end: this.moment().format('YYYY-MM-DD'),
        }
        this.behaviorTemp.events.push(event)
      } else {
        this.behaviorTemp.events.push(event)
      }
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
    resetEvent(event) {
      event.filter = {
        operator: 'and',
        conditions: [],
      }
    },
    assignEvent(candidate, origin) {
      this.$set(origin, 'id', candidate.id)
      this.$set(origin, 'name', candidate.name)
      this.$set(origin, 'eventList', [candidate])
      if (origin && origin.projectIDs && origin.projectIDs.length) {
        this.$set(origin, 'groupProjectIDs', origin.projectIDs)
      }
    },

    changeProjects(ids, behaviorTemp) {
      this.$set(behaviorTemp, 'groupProjectIDs', ids)
      const newids = behaviorTemp.idskey ? behaviorTemp.idskey + 1 : 1
      this.$set(behaviorTemp, 'idskey', newids)

      this.behaviorTemp.events = []
      this.onEventAppended()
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
    eventchange() {
      this.behaviorTemp.events.forEach((x, index) => (x.filter = this.$refs['filter' + index][0].exportfilter()))
    },
  },
}
</script>

<style lang="scss" scoped>
@import '@/assets/style/pages/ruleBehavior.scss';
.behavior-content {
  display: block;
}
.behavior-list {
  padding-left: 210px;
  padding-top: 15px;
  .event-col {
    > span {
      margin-left: -30px !important;
    }
  }
}
.datetime {
  display: flex;
  align-items: center;
  align-content: center;
  margin-right: 10px;
  margin-bottom: 10px;
  .datatimebox {
    height: 32px;
    padding: 0 9px;
    line-height: 32px;
    border-radius: 4px;
    border: 1px solid #dcdfe6;
    margin-right: 10px;
  }
}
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
