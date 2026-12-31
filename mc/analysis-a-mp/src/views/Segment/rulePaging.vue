<template>
  <div class="paging" :key="unique">
    <div class="paging-mode">
      <el-select size="small" class="mode" v-model="mode" @change="onModeSelected">
        <el-option value="top" label="TOP"></el-option>
        <el-option value="sampling" label="随机"></el-option>
      </el-select>

      <template v-if="mode == 'sampling'">
        <el-input type="number" size="small" class="sampling" placeholder="请输入数值" v-model.number="sampling" @input="onSamplingInput"></el-input>
        <span>{{ categoryname == '店铺' ? '家' : '人' }}</span>
      </template>
    </div>
    <div class="ruleitem" v-if="mode == 'top'">
      <div class="ruletitle">根据{{ categoryname }}过去做过某事件进行排序</div>
      <div class="rulebehavior">
        <div class="behavior" v-if="paging && paging.id">
          <div class="datetime">
            <div class="event-col">
              <extDatetime :key="JSON.stringify(paging.timeRange)" :proptimeidx="0" :propDate="[paging.timeRange]" @timechange="onTimeSelected" />
            </div>
          </div>

          <div class="colitem" style="margin-right: 10px;" v-if="isGroupLabel">
            <choiceProject :propInfo="paging" @changeProjects="ids => changeProjects(ids, paging)" />
          </div>
          <div class="event-wrap" v-if="!isGroupLabel || (isGroupLabel && paging.groupProjectIDs && paging.groupProjectIDs.length)">
            <div class="event-row">
              <div class="event-col">
                <div class="grouptit">
                  <el-popover width="660" trigger="click" placement="bottom-start" popper-class="eventpopover">
                    <PanelIndicator
                      :key="paging.idskey"
                      :rowindex="0"
                      :conditionTemp="[{ id: paging.id }]"
                      :conditiondata="eventGroups"
                      :groupProjectIDs="paging.groupProjectIDs || []"
                      :source="source || 'segmentbehavior'"
                      @add-eventName="onEventSelected"
                    />
                    <el-input
                      readonly
                      size="small"
                      slot="reference"
                      class="eventName"
                      v-model="paging.name"
                      placeholder="请选择"
                      suffix-icon="el-icon-arrow-down"
                    ></el-input>
                  </el-popover>
                </div>
              </div>
              <span>的</span>
              <div class="event-col">
                <measurePopper
                  :key="paging.measure.code + paging.measure.aggregation"
                  proptype="paging"
                  :propevent="paging"
                  :propmeasure="paging.measure"
                  :eventGroups="eventGroups"
                  @changeMeasure="meacode => changeMeasure(meacode)"
                />
              </div>
              <div class="event-col">
                <el-select size="small" class="operator" placeholder="请选择" v-model="paging.measure.operator" @change="onOperatorSelected">
                  <el-option v-for="ope in measureOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
                </el-select>
              </div>
              <div class="event-col">
                <el-input
                  type="number"
                  size="small"
                  class="values"
                  placeholder="请输入数值"
                  v-model.number="paging.measure.values[0]"
                  @input="value => onNumberInput(0, paging.measure.operator)"
                ></el-input>
                <template v-if="['top_percent_range', 'top_range'].includes(paging.measure.operator)">
                  <span class="dash">-</span>
                  <el-input
                    type="number"
                    size="small"
                    class="values"
                    placeholder="请输入数值"
                    v-model.number="paging.measure.values[1]"
                    @input="value => onNumberInput(1, paging.measure.operator)"
                  ></el-input>
                </template>
                <span class="percent" v-if="needPercent(paging.measure.operator)">%</span>
              </div>
              <div class="event-col">
                <el-select size="small" class="direction" v-model="paging.direction" @change="unique++">
                  <el-option value="asc" label="升序"></el-option>
                  <el-option value="desc" label="降序"></el-option>
                </el-select>
              </div>
              <span class="delete">
                <i class="el-icon-close" @click="onPagingDeleted"></i>
              </span>
            </div>
            <div class="event-filter" v-if="paging.id" :class="{ multiple: paging.filter && paging.filter.conditions.length > 1 }">
              <filter-com ref="filter" class="filtercontent" :paramfilter="getparamfilter()" :eventlist="[paging]" :ignoreFields="ignoreFields" />
            </div>
          </div>
        </div>
        <el-button v-if="!(paging && paging.id)" type="text" size="small" class="addPaging" @click="onPagingAdded"><i class="plusicon">+</i>添加排序</el-button>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import filterCom from '@/components/search/filter'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from './measurePopper.vue'
import choiceProject from '@/views/Tag/tagTree/components/choiceProject.vue'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['rule', 'eventGroups', 'categoryname', 'source', 'ignoreFields'],
  data() {
    return {
      unique: 0,
      mode: 'top',
      paging: null,
      sampling: null,

      events: [],
      boolGather: ['is_not_null', 'is_null', 'is_true', 'is_false'],
      measureOperators: [
        { code: 'top', name: 'TOP' },
        { code: 'top_range', name: 'TOP区间' },
        { code: 'top_percent', name: 'TOP占比' },
        { code: 'top_percent_range', name: 'TOP占比区间' },
      ],

      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { filterCom, PanelIndicator, measurePopper, choiceProject },

  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  methods: {
    getMode() {
      return this.mode
    },
    setFilter() {
      setTimeout(() => {
        this.paging.filter = this.$refs && this.$refs.filter.exportfilter()
      }, 200)
    },
    getPaging() {
      return this.mode == 'top'
        ? this.paging && this.paging.id
          ? {
              id: this.paging.id,
              projectIDs: this.paging.groupProjectIDs || [],
              filter: this.$refs.filter.exportfilter(),
              measure: this.paging.measure,
              direction: this.paging.direction,
              timeRange: this.paging.timeRange,
            }
          : this.paging
        : null
    },
    getSampling() {
      return this.mode == 'sampling' ? this.sampling : null
    },

    async onPagingAdded() {
      let candidate = this.events[0]

      this.resetPaging()
      await this.eventAssign(candidate)
      this.unique++
    },
    onPagingDeleted() {
      this.resetPaging()
      this.unique++
    },

    onModeSelected() {
      this.unique++
      if (this.mode == 'top') {
        this.setFilter()
      }
    },
    onTimeSelected(timeRange) {
      this.paging.timeRange = timeRange
    },
    async onEventSelected(candidates) {
      let candidate = this.events.find(x => x.id == candidates[0].id)

      this.resetPaging()
      await this.eventAssign(candidate)
      this.unique++
    },
    changeMeasure(measure) {
      this.$set(this.paging.measure, 'code', measure.code)
      this.$set(this.paging.measure, 'unitname', measure.unit)
      this.$set(this.paging.measure, 'aggregation', measure.aggregation)
      this.$set(this.paging.measure, 'showname', measure.showname)
    },

    onOperatorSelected() {
      this.unique++

      if (this.mode == 'top') {
        this.setFilter()
      }
      this.paging.measure.values = []
    },

    resetPaging() {
      this.paging.id = null
      this.paging.filter = {
        operator: 'and',
        conditions: [],
      }
      this.paging.measure = null

      if (!this.paging.direction) this.paging.direction = 'desc'
      if (!this.paging.timeRange)
        this.paging.timeRange = {
          mode: 'Absolute',
          start: this.moment()
            .subtract(14, 'days')
            .format('YYYY-MM-DD'),
          end: this.moment().format('YYYY-MM-DD'),
        }
    },
    async eventAssign(candidate) {
      candidate = await metadataJs.ensureHasDetail(candidate, { source: this.source || 'segmentbehavior' })
      let origin = this.paging
      origin.id = candidate.id
      this.$set(origin, 'name', candidate.name)
      origin.filterOptions = [{ child: candidate.propertyGroups }]
      origin.measureOptions = candidate
      const alloptions = candidate.fixedMeasures.concat(candidate.propertyGroups[0].properties)
      // measure
      if (!origin.measure) {
        let showname = alloptions[0].name
        if (alloptions[0].aggregations && alloptions[0].aggregations.length > 0) {
          const findAgg = alloptions[0].aggregations[0]
          showname = alloptions[0].name + '的' + findAgg.name
        }
        origin.measure = {
          code: alloptions[0].code,
          showname,
          values: [],
          operator: this.measureOperators[0].code,
          aggregation: alloptions[0].aggregation,
        }
      } else {
        let findmea = alloptions.find(x => x.code === origin.measure.code)
        let showname = findmea.name
        if (findmea.aggregations && findmea.aggregations.length > 0) {
          const findAgg = findmea.aggregations.find(ag => ag.code === origin.measure.aggregation)
          showname = findmea.name + '的' + findAgg.name
        }
        this.$set(origin.measure, 'showname', showname)
      }

      origin.measure_temp = [origin.measure.code]
      if (origin.measure.aggregation) origin.measure_temp.push(origin.measure.aggregation)

      this.Event.$emit('realtimeEvent', { paging: this.paging })
    },
    onSamplingInput() {
      if (!this.sampling) return
      this.sampling = this.sampling.toString().replace(/[^\d]/g, '')
    },
    onNumberInput(index, mode) {
      if (!this.paging.measure.values[index]) return
      if (['top_range', 'top'].includes(mode)) {
        this.paging.measure.values[index] = this.paging.measure.values[index].toString().replace(/[^\d]/g, '')
      }
    },
    needPercent(operator) {
      return ['top_percent', 'top_percent_range'].includes(operator)
    },

    async changeProjects(ids, paging) {
      this.$set(paging, 'groupProjectIDs', ids)
      const newids = paging.idskey ? paging.idskey + 1 : 1
      this.$set(paging, 'idskey', newids)

      let candidate = this.events.find(x => !x.projectIDs.length || ids.every(y => x.projectIDs.includes(y)))
      this.resetPaging()
      await this.eventAssign(candidate)
      this.unique++
    },

    getparamfilter() {
      let param = {}
      param.filter = this.paging.filter
      param.source = this.source || 'segmentbehavior'
      param.eventIds = [this.paging.id]
      return param
    },
  },
  async created() {
    this.paging = this.rule.paging
    this.sampling = this.rule.sampling
    this.mode = this.sampling ? 'sampling' : 'top'
    // 初始化paging数据
    this.events = this.eventGroups.map(x => x.events).reduce((x, y) => x.concat(y))
    if (!this.paging.id) return
    let candidate = this.events.find(x => x.id == this.paging.id)
    this.eventAssign(candidate)

    if (this.isGroupLabel && this.paging.projectIDs) {
      this.paging.groupProjectIDs = this.paging.projectIDs
    }
  },
}
</script>

<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.paging-mode {
  display: flex;
  padding-top: 4px;
  margin-bottom: 10px;

  .mode {
    width: 90px;
  }

  .sampling {
    width: 100px;
    margin: 0 10px;
  }
}

.ruleitem {
  border: 1px solid #e9ecef;
  border-radius: 4px;
  margin-bottom: 20px;
  padding-bottom: 15px;
}

.ruletitle {
  height: 40px;
  font-size: 14px;
  line-height: 40px;
  background: #f5f7fa;
  padding-left: 15px;
  border-bottom: 1px solid #e8ecf6;
}

.rulebehavior {
  padding: 10px 0 0 30px;
}

.behavior {
  display: flex;

  .datetime {
    .event-col {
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
      }
    }
  }
}

.event-row {
  display: flex;
  flex-wrap: wrap;

  > span {
    margin-right: 10px;
    margin-bottom: 10px;
  }
  > span.delete {
    > i {
      cursor: pointer;
      color: #5f99ff;
      font-size: 16px;
    }
  }
  .event-col {
    display: flex;
    align-items: center;
    align-content: center;
    margin-right: 10px;
    margin-bottom: 10px;

    .datatimebox {
      width: 200px;
      height: 32px;
      padding: 0 10px;
      line-height: 32px;
      border-radius: 4px;
      border: 1px solid #dcdfe6;
    }

    .el-cascader {
      width: 180px;
    }
    > span {
      margin: 0 10px;
    }
    > span.percent {
      margin-right: 0;
    }
    .done,
    .direction {
      width: 100px;
    }
    .values,
    .operator {
      width: 127px;
    }
  }
}
.addPaging {
  font-size: 14px;
}

.event-filter {
  padding-left: 25px;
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
