<template>
  <div class="layered-definition" v-if="rfmList && rfmList.length">
    <div class="layered-definition-item" v-for="(item, index) in rfmList" :key="item.id + index">
      <span class="rfm-type">{{ item.mode }}</span>
      <div class="event-col">
        <extDatetime
          :key="JSON.stringify(item.timeRange)"
          :proptimeidx="0"
          :propDate="[item.timeRange]"
          @timechange="
            time => {
              onTimeSelected(time, index)
            }
          "
        />
      </div>
      <span class="wordstips" style="flex-shrink:0;width: 30px;text-align: center;">完成</span>
      <div class="event-col" style="margin-right: 10px;" v-if="isGroupLabel">
        <choiceProject :key="item.groupProjectIDs && String(item.groupProjectIDs)" :propInfo="item" @changeProjects="ids => changeProjects(ids, 0, item)" />
      </div>
      <template v-if="!isGroupLabel || (isGroupLabel && item.groupProjectIDs && item.groupProjectIDs.length)">
        <div class="event-col">
          <div class="grouptit">
            <el-popover width="860" trigger="click" placement="bottom-start" popper-class="eventpopover" v-model="item.popVisible">
              <PanelIndicator
                v-if="item.popVisible"
                :key="item.idskey"
                :rowindex="0"
                :conditionTemp="[{ id: item.id }]"
                :conditiondata="item.eventGroups"
                :groupProjectIDs="item.groupProjectIDs"
                :source="source || 'behavior'"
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
                v-model="item.name"
                placeholder="请选择"
                suffix-icon="el-icon-arrow-down"
              ></el-input>
            </el-popover>
          </div>
        </div>
        <div class="event-col">
          <!-- 筛选 -->
          <rfmFilter
            :ref="'filterRef' + index"
            :analysistype="analysistype"
            :propfilter="item && item.filter"
            :eventsList="item.eventsList"
            :propSearchParam="item"
            :ignoreFields="ignoreFields"
          />
        </div>
        <div class="event-col" v-if="item.mode == 'R'">
          <el-select v-model="item.measure.aggregation" size="small" placeholder="请选择" style="width:120px;">
            <el-option label="首次" value="days_since_first" />
            <el-option label="末次" value="days_since_last" />
          </el-select>
        </div>
        <div class="event-col">
          <measurePopper
            :key="item.id + item.measure.code + item.measure.aggregation + item.measure.target"
            :propevent="item"
            :propmeasure="item.measure"
            @changeMeasure="meacode => changeMeasure(meacode, index)"
          />
        </div>
        <span v-if="item.mode == 'R'" style="flex-shrink:0;width: 70px;">距今的天数</span>
      </template>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import filterCom from '@/components/search/filter'
import PanelIndicator from '@/components/search/PanelIndicator'
import rfmFilter from '@/componentsv3/search/filter/rfmFilter.vue'
import measurePopper from './measurePopper.vue'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['propRule', 'metadata', 'source', 'ignoreFields'],
  data() {
    return {
      rfmList: [],
      analysistype: this.source || 'behavior',
      eventsList: [],
      dataTypeObj: {
        R: ['Date'],
        F: ['Date', 'Double'],
        M: ['Double'],
      },
      tabList: [],

      events: [],
      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { filterCom, PanelIndicator, rfmFilter, measurePopper, choiceProject },

  computed: {
    ...mapState({
      operator: state => state.operator,
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  methods: {
    async init() {
      const eventsList = this.conditionData.map(x => x.events).reduce((x, y) => x.concat(y))
      // 如果有定义
      if (this.propRule?.events.length) {
        // 使用 Promise.all 处理异步操作
        const promises = this.propRule.events.map(async x => {
          // const eventGroups = this.filterEventGroups(x.mode)
          // const eventsList = eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))

          let findFirstEvent = _.cloneDeep(eventsList.find(c => c.id == x.id))
          findFirstEvent = await metadataJs.ensureHasDetail(findFirstEvent, { source: this.source || 'behavior' })
          const tablist = this.initList(findFirstEvent, x.mode)

          let allMeas = []
          tablist.forEach(c => {
            allMeas = allMeas.concat(c.children)
          })
          let firstMea = allMeas.find(c => c.code == x.measure.code)
          let showname = firstMea && firstMea.name
          if (firstMea && firstMea.aggregations && firstMea.aggregations.length > 0) {
            const findAgg = firstMea.aggregations.find(c => c.code == x.measure.aggregation && (!x.measure.target || c.target == x.measure.target))
            showname = firstMea.name + '的' + findAgg.name
          }
          const measure = {
            code: x.measure.code,
            showname,
            dataType: x.measure.dataType,
            aggregation: x.measure.aggregation,
            target: x.measure.target,
          }
          return {
            mode: x.mode,
            id: x.id,
            groupProjectIDs: x.groupProjectIDs || x.projectIDs || [],
            name: findFirstEvent.name,
            eventsList: [findFirstEvent.id],
            eventList: [findFirstEvent],
            tabList: tablist,
            filter: x.filter,
            measure: _.cloneDeep(measure),
            timeRange: x.timeRange,
            popVisible: false,
            eventGroups: this.conditionData,
          }
        })
        // 等待所有异步操作完成
        this.rfmList = await Promise.all(promises)
      } else {
        // 使用 Promise.all 处理异步操作
        let findFirstEvent = _.cloneDeep(eventsList[0])
        findFirstEvent = await metadataJs.ensureHasDetail(findFirstEvent, { source: this.source || 'behavior' })

        const promises = ['R', 'F', 'M'].map(async x => {
          // const eventGroups = this.filterEventGroups(x)
          // const eventsList = eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))

          const tablist = this.initList(findFirstEvent, x)

          let firstMea = tablist[0]?.children[0] || {}
          let showname = firstMea && firstMea.name
          if (firstMea && firstMea.aggregations && firstMea.aggregations.length > 0) {
            const findAgg = firstMea.aggregations[0]
            showname = firstMea.name + '的' + findAgg.name
          }

          const measure = {
            code: firstMea && firstMea.code,
            showname,
            dataType: firstMea && firstMea.dataType,
            aggregation: x == 'R' ? 'days_since_last' : firstMea && firstMea.aggregations && firstMea.aggregations.length ? firstMea.aggregations[0].code : '',
          }
          return {
            mode: x,
            id: findFirstEvent.id,
            name: findFirstEvent.name,
            eventsList: [findFirstEvent.id],
            eventList: [findFirstEvent],
            tabList: tablist,
            filter: null,
            measure: _.cloneDeep(measure),
            timeRange: { mode: 'Relative', relative: { unit: 'Day', defines: [{ unitValue: '-180' }] } },
            popVisible: false,
            eventGroups: this.conditionData,
          }
        })

        // 等待所有异步操作完成
        this.rfmList = await Promise.all(promises)
      }
    },
    filterEventGroups(mode) {
      return this.conditionData
      const eventGroups = this.conditionData
        .map(c => {
          const events = c.events.filter(e => {
            const findGroupEvent = e.propertyGroups.find(x => x.groupCode === 'event')
            if (findGroupEvent && findGroupEvent.properties && findGroupEvent.properties.length) {
              const findproperties = findGroupEvent.properties.find(p =>
                mode == 'F' ? !this.dataTypeObj[mode].includes(p.dataType) : this.dataTypeObj[mode].includes(p.dataType)
              )
              return findproperties
            } else {
              return false
            }
          })
          return {
            groupName: c.groupName,
            events,
          }
        })
        .filter(c => c.events.length)
      return eventGroups
    },
    onTimeSelected(timeRange, index) {
      this.rfmList[index].timeRange = timeRange
    },
    onEventSelected(candidates, index) {
      let item = _.cloneDeep(this.rfmList[index])
      this.$set(item, 'popVisible', false)
      let findEvent = this.eventsList.find(x => x.id == candidates[0].id)
      const newevent = this.resetEvent(findEvent, item)
      this.$set(this.rfmList, index, newevent)
    },
    resetEvent(event, item) {
      const tablist = this.initList(event, item.mode)
      let firstMea = tablist[0]?.children[0] || {}
      let showname = firstMea && firstMea.name
      if (firstMea && firstMea.aggregations && firstMea.aggregations.length > 0) {
        const findAgg = firstMea.aggregations[0]
        showname = firstMea.name + '的' + findAgg.name
      }

      const measure = {
        code: firstMea && firstMea.code,
        showname,
        aggregation:
          item.mode == 'R' ? 'days_since_last' : firstMea && firstMea.aggregations && firstMea.aggregations.length ? firstMea.aggregations[0].code : '',
      }
      return {
        ...item,
        mode: item.mode,
        id: event.id,
        name: event.name,
        eventsList: [event.id],
        eventList: [event],
        tabList: tablist,
        filter: null,
        measure: _.cloneDeep(measure),
        timeRange: item.timeRange,
      }
    },
    changeMeasure(measure, idx) {
      this.$set(this.rfmList[idx].measure, 'code', measure.code)
      this.$set(this.rfmList[idx].measure, 'showname', measure.showname)
      this.$set(this.rfmList[idx].measure, 'dataType', measure.dataType)
      this.$set(this.rfmList[idx].measure, 'target', measure.target)
      if (this.rfmList[idx].mode == 'R') {
      } else {
        this.$set(this.rfmList[idx].measure, 'aggregation', measure.aggregation)
      }
    },

    changeProjects(ids, index, event) {
      this.$set(event, 'groupProjectIDs', ids)
      const newids = event.idskey ? event.idskey + 1 : 1
      this.$set(event, 'idskey', newids)

      // let candidate = this.events.find(x => !x.projectIDs.length || ids.every(y => x.projectIDs.includes(y)))
      let findEvent = this.eventsList.find(x => x.id == event.id)
      let newevent = _.cloneDeep(this.rfmList[index])
      this.$set(newevent, 'popVisible', false)
      this.resetEvent(findEvent, newevent)
      // this.assignEvent(candidate, newevent)
      this.$set(this.rfmList, index, newevent)
      // this.onEmitEvents()
      this.rfmList.forEach(x => {
        this.$set(x, 'groupProjectIDs', ids)
      })
    },

    initList(curEvent, mode) {
      let list = []
      const fixedMeasures = curEvent?.fixedMeasures ?? ''
      if (fixedMeasures && fixedMeasures.length > 0) {
        const fixedMeasuresObj = {
          name: '固定指标',
          children: this.formatMeasures(fixedMeasures, mode),
        }
        if (mode == 'F') {
          fixedMeasuresObj.children = fixedMeasuresObj.children.filter(x => ['fixed_event_id_count', 'fixed_time_day_count'].includes(x.code))
        }
        if (fixedMeasuresObj.children.length) {
          list.push(fixedMeasuresObj)
        }
      }

      const propertyGroups = curEvent?.propertyGroups ?? []
      let findEvent = propertyGroups.find(x => x.groupCode === 'event')
      if (findEvent && findEvent.properties && findEvent.properties.length) {
        const propertyObj = {
          name: '事件指标',
          children: this.formatMeasures(findEvent.properties, mode),
        }
        if (propertyObj.children.length) {
          list.push(propertyObj)
        }
      }
      return list
    },
    formatMeasures(measures, mode) {
      return measures
        .filter(x => (mode == 'F' ? !this.dataTypeObj[mode].includes(x.dataType) : this.dataTypeObj[mode].includes(x.dataType)))
        .map(x => {
          if (x.dataType == 'Date' && x.aggregations) delete x.aggregations
          return x
        })
    },

    exportDefinition() {
      const _this = this
      const param = this.rfmList.map((x, idx) => {
        const measure = {
          code: x.measure.code,
          dataType: x.measure.dataType,
        }
        if (x.measure.aggregation) {
          measure.aggregation = x.measure.aggregation
        }
        if (x.measure.target) {
          measure.target = x.measure.target
        }
        const filter = _this.$refs['filterRef' + idx][0].exportParam()
        return {
          mode: x.mode,
          id: x.id,
          projectIDs: x.groupProjectIDs,
          measure,
          filter,
          timeRange: x.timeRange,
        }
      })

      return param
    },
  },
  created() {
    // 标签
    if (this.metadata) {
      const findCategories = this.metadata.categories.find(x => x.code == 'user')
      this.conditionData = this.metadata.eventGroups
        .map(x => {
          const events = x.events.filter(c => findCategories.eventIDs.includes(c.id))
          return {
            ...x,
            events,
          }
        })
        .filter(x => x.events.length)
    } else {
      this.conditionData = this.behaviorMeta
        .map(x => {
          const events = x.events.filter(c => c.actors.includes(this.propRule.category))
          return {
            ...x,
            events,
          }
        })
        .filter(x => x.events.length)
    }

    this.eventsList = this.conditionData.map(x => x.events).reduce((x, y) => x.concat(y))
    this.init()
  },
}
</script>

<style lang="scss" scoped>
.layered-definition {
  .layered-definition-item {
    display: flex;
    align-items: center;
    margin-bottom: 10px;
    .rfm-type {
      display: block;
      width: 32px;
      height: 32px;
      line-height: 32px;
      text-align: center;
      background: #5f99ff;
      color: #fff;
      font-weight: bold;
      margin-right: 10px;
      border-radius: 5px;
    }
    .wordstips {
      margin-right: 10px;
    }
  }
  .event-col {
    display: flex;
    align-items: center;
    align-content: center;
    margin-right: 10px;
    .datatimebox {
      height: 32px;
      padding: 0 9px;
      line-height: 32px;
      border-radius: 4px;
      border: 1px solid #dcdfe6;
    }
  }
}
</style>

<style lang="scss">
.layered-definition {
  .new-filter-group {
    height: 100%;
    padding: 0 20px;
    .filter {
      margin-left: 44px;
      .addbtn {
        // margin-left: 0;
      }
    }
    .groupfilter {
      height: 100%;
      position: relative;
      margin-left: 40px;
      > .qiebox {
        width: 30px;
        height: 100%;
        position: absolute;
        box-sizing: border-box;
        top: 0;
        left: -15px;
        .qieboxin {
          width: 100%;
          height: 100%;
          // border-top: 1px solid #E9ECEF;
          border-left: 1px solid #e8ecf6;
          // border-bottom: 1px solid #E9ECEF;
          span {
            width: 30px;
            height: 30px;
            display: inline-block;
            text-align: center;
            line-height: 30px;
            font-size: 12px;
            background: #efefef;
            border: 1px solid #e8ecf6;
            position: absolute;
            top: 50%;
            left: -15px;
            margin-top: -15px;
            cursor: pointer;
          }
        }
      }
    }
    > .addbtn {
      font-size: 14px;
      margin-left: 20px;
    }
  }
}
</style>
