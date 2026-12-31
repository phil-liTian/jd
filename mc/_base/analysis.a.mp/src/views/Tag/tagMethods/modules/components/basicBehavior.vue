<template>
  <div>
    <div class="tag-behavior">
      <div class="behavior" v-for="(event, index) in tagDefinition.events" :key="index">
        <div class="event-row">
          <div class="event-col">
            <extDatetime
              :key="JSON.stringify(tagDefinition.timeRanges[0])"
              :proptimeidx="0"
              :propDate="tagDefinition.timeRanges"
              @timechange="
                time => {
                  onTimeSelected(time)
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
                <el-popover width="860" trigger="click" placement="bottom-start" popper-class="eventpopover" v-model="event.popVisible">
                  <PanelIndicator
                    v-if="event.popVisible"
                    :key="event.idskey"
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
          </template>
        </div>
        <div
          v-if="event && (!isGroupLabel || (isGroupLabel && event.groupProjectIDs && event.groupProjectIDs.length))"
          class="event-filter"
          :class="{ multiple: event.filter && event.filter.conditions.length > 1 }"
        >
          <filter-com
            :ref="'filter' + index"
            class="filtercontent"
            :eventlist="tagDefinition.events"
            :paramfilter="getparamfilter(event)"
            :ignoreFields="['_usersegment_name']"
            :key="event.id"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterCom from '@/components/search/filter'
import groupPopover from '@/views/Segment/groupPopover'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from '@/views/Segment/measurePopper.vue'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['definition', 'eventGroups'],
  data() {
    return {
      tagDefinition: {},
      events: [],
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
    this.tagDefinition = _.cloneDeep(this.definition)
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    // 初始化behavior数据
    if (this.tagDefinition.events.length) {
      this.tagDefinition.events.forEach(event => {
        let matched = this.events.find(x => x.id == event.id) || {}
        if (!event.measure && event.measures) {
          this.$set(event, 'measure', event.measures)
        }
        this.$set(event, 'popVisible', false)
        this.$set(event, 'groupProjectIDs', event.projectIDs || [])
        this.$set(event.measure, 'showname', '')
        this.assignEvent(matched, event)
      })
    } else {
      this.onEventAppended()
    }
  },
  methods: {
    onTimeSelected(timeRange) {
      this.tagDefinition.timeRanges[0] = timeRange
    },
    async onEventSelected(candidates, index) {
      let event = _.cloneDeep(this.tagDefinition.events[index])
      this.$set(event, 'popVisible', false)
      let candidate = this.events.find(x => x.id == candidates[0].id)
      this.resetEvent(event)
      await this.assignEvent(candidate, event)
      this.$set(this.tagDefinition.events, index, event)
    },
    async onEventAppended() {
      let event = { eventkey: 0 }
      let candidate = _.cloneDeep(this.events[0])
      this.$set(event, 'popVisible', false)

      this.resetEvent(event)
      await this.assignEvent(candidate, event)
      this.tagDefinition.events.push(event)
    },
    async assignEvent(candidate, origin) {
      candidate = await metadataJs.ensureHasDetail(candidate, { source: 'labelbehavior' })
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
      if (!origin.measure && origin.measures) origin.measure = origin.measures[0]
      if (!origin.measure) origin.measure = {}
      let firstMea = ''
      if (!origin.measure.code) {
        firstMea = measureOptions[0]
        let showname = firstMea.name
        if (firstMea.aggregations && firstMea.aggregations.length > 0) {
          const findAgg = firstMea.aggregations[0]
          showname = firstMea.name + '的' + findAgg.name
        }
        origin.measure.category = firstMea.category
        origin.measure.code = firstMea.code
        origin.measure.dataType = firstMea.dataType
        origin.measure.showname = showname
        origin.measure.values = []
        origin.measure.unitname = firstMea.unit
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
    },
    resetEvent(event) {
      event.filter = {
        operator: 'and',
        conditions: [],
      }
      if (event.measure) event.measure.code = null
    },
    changeMeasure(measure, idx) {
      this.$set(this.tagDefinition.events[idx].measure, 'category', measure.category)
      this.$set(this.tagDefinition.events[idx].measure, 'code', measure.code)
      this.$set(this.tagDefinition.events[idx].measure, 'dataType', measure.dataType)
      this.$set(this.tagDefinition.events[idx].measure, 'unitname', measure.unit)
      this.$set(this.tagDefinition.events[idx].measure, 'aggregation', measure.aggregation)
      this.$set(this.tagDefinition.events[idx].measure, 'showname', measure.showname)
    },
    getparamfilter(item) {
      let param = {}
      param.filter = item.filter
      param.source = this.source || 'labelbehavior'
      param.eventIds = (item.eventList &&
        item.eventList.map(x => {
          return x.id
        })) || [item.id]
      return param
    },
    async changeProjects(ids, index, event) {
      this.$set(event, 'groupProjectIDs', ids)
      const newids = event.idskey ? event.idskey + 1 : 1
      this.$set(event, 'idskey', newids)

      let candidate = this.events.find(x => !x.projectIDs.length || ids.every(y => x.projectIDs.includes(y)))
      let newevent = _.cloneDeep(this.tagDefinition.events[index])
      this.$set(newevent, 'popVisible', false)
      this.resetEvent(newevent)
      await this.assignEvent(candidate, newevent)
      this.$set(this.tagDefinition.events, index, newevent)
      // this.onEmitEvents()
    },

    exportParamBehavior() {
      let exportbehavior = _.cloneDeep(this.tagDefinition)
      exportbehavior.events.forEach((x, index) => (x.filter = this.$refs['filter' + index][0].exportfilter()))
      return exportbehavior
    },
  },
}
</script>

<style lang="scss" scoped>
.tag-behavior {
  display: flex;
  overflow: auto;
  .behavior {
    .event-row {
      display: flex;
      .event-col {
        margin-right: 10px;
      }
      > span {
        margin-right: 10px;
      }
    }
  }
}
.event-filter {
  margin-top: 10px;
  margin-left: 40px;
}
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
</style>

<style lang="scss">
.tag-behavior {
  .behavior {
    .datatimebox {
      height: 32px;
      padding: 0 9px;
      line-height: 32px;
      border-radius: 4px;
      border: 1px solid #dcdfe6;
    }
    .event-filter {
      .addbtn {
        margin-left: -40px;
      }
    }
  }
}
.event-filter.multiple {
  .qiebox {
    left: -4px;
  }
  .filtList {
    padding-left: 27px;
  }
}
</style>
