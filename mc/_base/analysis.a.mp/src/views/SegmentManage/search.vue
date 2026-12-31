<template>
  <div class="search" :key="unique" v-if="segment && loadOK">
    <div class="condition">
      <div class="label">基础信息：</div>
      <div class="basicinfo" v-if="basicinfors">
        <div class="rowlist">
          <div class="label">分群对象：</div>
          <el-select size="small" v-model="segment.category" placeholder="请选择" :disabled="system == 'me'" @change="onCategoryChanged(segment.category)">
            <el-option v-for="option in metadata.categories" :key="option.code" :label="option.name" :value="option.code"></el-option>
          </el-select>
        </div>
        <div class="rowlist">
          <div class="label"><span class="required">*</span>分群名称：</div>
          <el-input size="small" v-model="basicinfors.nameCN" maxlength="30" @input="onNameChanged"></el-input>
        </div>
        <div class="rowlist">
          <div class="label">分群描述：</div>
          <el-input
            :rows="3"
            size="small"
            type="textarea"
            class="textarea"
            maxlength="100"
            placeholder="可输入备注信息，100字以内"
            v-model="basicinfors.content"
            @input="onNameChanged"
          ></el-input>
        </div>
      </div>
    </div>
    <div class="condition" v-if="segmentMeta">
      <div class="label rulelabel">分群规则：</div>
      <div class="ruleset">
        <div class="ruleitem">
          <div class="ruletitle">{{ categoryName }}属性满足</div>
          <div class="ruleentity">
            <rule-entity ref="entity" :entity="segment.filter.entity" :category="segment.category"></rule-entity>
          </div>
        </div>

        <div class="ruleitem">
          <div class="ruletitle">{{ categoryName }}行为满足</div>
          <div class="rulebehavior">
            <rule-behavior
              ref="behavior"
              v-if="eventGroups"
              :behavior="segment.filter.behavior"
              :eventGroups="eventGroups"
              :categoryname="categoryName"
            ></rule-behavior>
          </div>
        </div>

        <div class="ruleitem">
          <div class="ruletitle">{{ categoryName }}行为序列满足</div>
          <div class="rulebehavior">
            <rule-behavior-seque
              ref="sequence"
              v-if="eventGroups"
              :behavior="segment.filter.sequence"
              :eventGroups="eventGroups"
              :categoryname="categoryName"
            ></rule-behavior-seque>
          </div>
        </div>
      </div>
    </div>
    <div class="condition" v-if="segmentMeta">
      <div class="label rulelabel">取数限制：</div>
      <div class="ruleset">
        <rule-paging
          ref="paging"
          v-if="eventGroups"
          :rule="{ paging: segment.paging, sampling: segment.sampling }"
          :eventGroups="eventGroups"
          :categoryname="categoryName"
        ></rule-paging>
      </div>
    </div>
    <div class="condition" v-if="segmentMeta">
      <div class="label rulelabel">更新方式：</div>
      <div class="ruleset">
        <el-radio-group v-model="triggerRule.triggerMode">
          <el-radio label="regular">
            <span>例行</span>
            <div class="radio-box" v-if="triggerRule.triggerMode == 'regular'">
              <el-select v-model="triggerRule.triggerOn.unit" size="small">
                <el-option v-for="option in updateModesOptions" :key="option.value" :label="option.label" :value="option.value"></el-option>
              </el-select>
            </div>
          </el-radio>
          <el-radio label="immediate">
            <span>手动</span>
          </el-radio>
        </el-radio-group>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getSegmentMetadata } from '@/api/bi'
import ruleEntity from '@/views/Segment/ruleEntity'
import rulePaging from '@/views/Segment/rulePaging'
import ruleBehavior from '@/views/Segment/ruleBehavior'
import ruleBehaviorSeque from '@/views/Segment/ruleBehaviorSeque'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  props: ['basicinfors', 'parameter'],
  data() {
    return {
      unique: 0,
      metadata: null,
      properties: null,
      eventGroups: null,
      categoryName: null,
      operatorsReduced: null,

      segment: {},
      triggerRule: {
        triggerMode: 'regular',
        writeMode: 'override',
        triggerOn: {
          unit: 'day',
        },
      },
      updateModesOptions: [
        { label: '每日', value: 'day' },
        { label: '每周', value: 'week' },
        { label: '每月', value: 'month' },
        { label: '每年', value: 'year' },
      ],

      paramsIds: [],
      loadOK: false,
    }
  },
  components: { ruleEntity, rulePaging, ruleBehavior, ruleBehaviorSeque },
  computed: {
    ...mapState({
      operator: state => state.operator,
      segmentMeta: state => state.segmentMeta,
      system: state => state.system,
    }),
  },
  async created() {
    if (!this.segmentMeta) {
      let metadata = await getSegmentMetadata()
      this.$store.commit('setsegmentMeta', metadata.data)
      this.metadata = metadata.data
    } else {
      this.metadata = this.segmentMeta
    }

    let actors = ['user', 'shop']
    //固定数据 后面优化合到全局数据里面
    this.metadata = this.segmentMeta
    this.metadata.categories = this.metadata.categories.filter(x => actors.includes(x.code))
    this.operatorsReduced = this.operator
      .map(x => x.modes)
      .reduce((x, y) => x.concat(y))
      .map(x => x.operators)
      .reduce((x, y) => x.concat(y))

    this.resetSegment()
    this.segment.category = this.metadata.categories[0].code
    if (this.parameter) {
      this.segment = this.rectifySegment(JSON.parse(this.parameter.definition))
      this.triggerRule = this.parameter.triggerRule
      if (!this.triggerRule.triggerOn) {
        this.triggerRule.triggerOn = {
          unit: 'day',
        }
      }
    }

    await this.rectifyCategory(this.segment.category)
    this.unique++
    this.loadOK = true
  },
  methods: {
    async onCategoryChanged(category) {
      await this.rectifyCategory(category)
      this.resetSegment()
      this.segment.category = category
      this.unique++
    },
    onNameChanged() {
      this.$emit('onNameChanged', this.basicinfors)
    },
    onSearch() {
      let segment = this.mapToSegment()
      if (!segment) {
        this.$message.warning('配置规则不完整')
        return
      }
      this.$emit('onSearch', segment)
    },

    mapToSegment() {
      let entity = this.mapToEntity(this.$refs.entity.getFilter())
      let paging = this.mapToPaging(this.$refs.paging.getPaging())
      let sampling = this.$refs.paging.getSampling()
      let behavior = this.mapToBehavior(this.$refs.behavior.getBehavior())
      let sequence = this.$refs.sequence.getSequence()
      if (!entity && !behavior && !paging && !sequence) return null
      return {
        category: this.segment.category,
        sampling: sampling,
        paging: paging,
        filter: {
          entity: entity,
          behavior: behavior,
          sequence: sequence,
        },
      }
    },
    mapToEntity(entity) {
      return this.mapToFilter(entity)
    },
    mapToFilter(filter) {
      if (filter == null) return null

      let conditions = this.mapToConditions(filter.conditions)
      if (conditions.length == 0) return null

      return {
        operator: filter.operator,
        conditions: conditions,
      }
    },
    mapToPaging(paging) {
      if (!this.validateEvent(paging)) return null
      let result = {
        id: paging.id,
        measure: paging.measure,
        direction: paging.direction,
        timeRange: paging.timeRange,
      }
      if (paging.filter && paging.filter.conditions.length > 0) result.filter = this.mapToFilter(paging.filter)
      return result
    },
    mapToBehavior(behavior) {
      let events = behavior.events.filter(x => this.validateEvent(x))
      if (events.length == 0) return null

      events = events.map(x => {
        return {
          id: x.id,
          mode: x.mode,
          filter: this.mapToFilter(x.filter),
          groups: x.groups,
          measure: x.measure,
          hasDone: x.done == 'done',
          timeRange: x.timeRange,
        }
      })
      return {
        operator: behavior.operator,
        events: events,
      }
    },
    mapToConditions(conditions) {
      if (!conditions || conditions.length == 0) return []
      return conditions
        .map(x => {
          //标签 自定义分组
          let copyTagcombinations = []
          if (x.tagCombinations) {
            copyTagcombinations = JSON.parse(JSON.stringify(x.tagCombinations))
            copyTagcombinations = copyTagcombinations
              .map(tg => {
                tg.tags = tg.tags.map(t => {
                  let newt = {
                    mode: t.mode,
                    group: t.group,
                    value: t.value,
                  }
                  if (t.id) {
                    newt.id = t.id
                  }
                  return newt
                })
                delete tg.huopopover
                delete tg.qiepopover
                return tg
              })
              .filter(t => t.tags.length > 0)
          }
          return {
            code: x.code,
            mode: x.mode,
            values: x.values,
            tags: x.tags,
            tagCombinations: copyTagcombinations,
            operator: x.operator,
            dataType: x.dataType,
            category: x.category,
          }
        })
        .filter(x => this.validateCondition(x))
    },
    validateCondition(condition) {
      let matched = this.operatorsReduced.find(x => x.code == condition.operator)
      if (!matched) return false
      if (['Tag', 'Medal', 'TagEx', 'Segment'].includes(condition.dataType)) {
        return condition.tags.length >= matched.quantity || condition.tagCombinations.length >= matched.quantity
      }

      if (
        matched.quantity >
        condition.values.filter(x => {
          return x || x === 0
        }).length
      )
        return false
      return true
    },
    validateEvent(event) {
      if (!event) return false
      if (!event.id) return false
      if (!event.measure) return false
      if (!this.validateCondition(event.measure) && event.done != 'none') return false

      // 校验事件行为，连续模式下数量必填
      let consecutive = ['Consecutive', 'ConsecutiveTrend', 'ConsecutiveGroup', 'ConsecutiveGroupTrend']
      if (consecutive.includes(event.mode) && !event.measure.quantity) return false

      return true
    },

    resetSegment() {
      this.segment = {
        category: null,
        sampling: null,
        paging: {
          // !!!HACK: 必须保持这样的结构，否则在子组件里面无法绑定值
          measure: {
            values: [],
          },
          filter: {
            operator: 'and',
            conditions: [],
          },
        },
        filter: {
          entity: {
            operator: 'and',
            conditions: [],
          },
          behavior: {
            operator: 'and',
            events: [],
          },
          sequence: null,
        },
      }
    },
    rectifySegment(segment) {
      // if (!segment.sampling) segment.sampling = null
      if (!segment.paging) {
        segment.paging = {}
      } else {
        if (!this.paramsIds.includes(segment.paging.id)) {
          this.paramsIds.push(segment.paging.id)
        }
        // segment.paging.name = ''
        // segment.paging.measure.showname = ''
      }
      if (!segment.paging.measure)
        segment.paging.measure = {
          values: [],
        }
      if (!segment.paging.filter)
        segment.paging.filter = {
          operator: 'and',
          conditions: [],
        }
      if (!segment.filter.entity)
        segment.filter.entity = {
          operator: 'and',
          conditions: [],
        }
      if (!segment.filter.behavior) {
        segment.filter.behavior = {
          operator: 'and',
          events: [],
        }
      } else {
        segment.filter.behavior.events.forEach(event => {
          event.done = event.hasDone ? 'done' : 'none'
          if (!this.paramsIds.includes(event.id)) {
            this.paramsIds.push(event.id)
          }
        })
      }
      if (segment.filter.sequence) {
        segment.filter.sequence.events.forEach(event => {
          if (!this.paramsIds.includes(event.id)) {
            this.paramsIds.push(event.id)
          }
        })
      }

      return segment
    },
    async rectifyCategory(category) {
      let matched = this.metadata.categories.filter(x => x.code == category)[0]
      matched = await metadataJs.ensureHasDetail(matched, { source: 'segmententity' })
      this.categoryName = matched.name
      this.properties = matched.entities
      // 使用Promise.all处理异步操作
      const eventGroupsPromises = this.segmentMeta.eventGroups.map(async x => {
        const newevents = await Promise.all(
          x.events
            .filter(e => {
              return (matched.eventIDs && matched.eventIDs.includes(e.id)) || !matched.eventIDs
            })
            .map(async e => {
              if (this.paramsIds.includes(e.id)) {
                return await metadataJs.ensureHasDetail(e, { source: 'segmentbehavior' })
              }
              return e
            })
        )
        return {
          groupName: x.groupName,
          events: newevents,
        }
      })
      this.eventGroups = (await Promise.all(eventGroupsPromises)).filter(x => x.events.length > 0)
    },

    getSegment() {
      let segment = this.mapToSegment()
      if (!segment) {
        this.$message.warning('配置规则不完整')
        return
      }

      let triggerRule = {
        triggerMode: this.triggerRule.triggerMode,
        writeMode: this.triggerRule.writeMode,
      }
      if (triggerRule.triggerMode == 'regular') {
        triggerRule.triggerOn = this.triggerRule.triggerOn
      }
      return { segment, triggerRule }
    },
  },
  mounted() {
    const self = this
    // self.Event &&
    //   self.Event.$on('segmentSearch', function() {
    //     self.onSearch()
    //   })
  },
  destroyed() {
    // this.Event.$off('segmentSearch')
  },
}
</script>

<style lang="scss" scoped>
.search {
  border-radius: 10px;
  padding: 20px 15px 100px !important;
}
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 15px;
  .eventName {
    width: 180px;
    input {
      cursor: pointer;
    }
  }
  > .label {
    flex-shrink: 0;
    width: 110px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
    font-weight: bold;
  }
  > .label.rulelabel {
    line-height: 40px;
  }
  .basicinfo {
    flex: 1;
    padding-bottom: 5px;
    .rowlist {
      flex: 1;
      display: flex;
      margin-bottom: 10px;
      .label {
        width: 80px;
        text-align: right;
        margin-right: 10px;
        > span.required {
          color: red;
        }
      }
      .el-input,
      .el-select,
      .el-cascader {
        width: 506px;
      }
      .el-textarea {
        width: 506px;
      }
    }
  }
  .ruleset {
    flex: 1;
    width: calc(100% - 110px);
    .ruletitle {
      height: 40px;
      font-size: 14px;
      line-height: 40px;
      background: #f5f7fa;
      padding-left: 15px;
      border-bottom: 1px solid #e8ecf6;
    }
    .ruleentity {
      padding: 15px 0 0 50px;
    }
    .rulebehavior {
      padding: 15px 0 0 25px;
    }
    .ruleitem {
      border: 1px solid #e9ecef;
      border-radius: 4px;
      margin-bottom: 20px;
      padding-bottom: 15px;
    }
    ::v-deep .el-radio-group {
      .el-radio {
        width: 200px;
        height: 32px;
        display: flex;
        align-items: center;
        .el-radio__label {
          display: flex;
          align-items: center;
        }
        .radio-box {
          margin-left: 20px;
          .el-select {
            width: 100px;
            margin-right: 10px;
          }
        }
      }
    }
  }
}
.search-button {
  margin-top: 15px;
  margin-bottom: 10px;
  .el-button {
    width: 64px;
    margin-left: 120px;
    border-radius: 20px;
  }
}
</style>
