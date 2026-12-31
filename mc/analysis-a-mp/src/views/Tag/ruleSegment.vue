<template>
  <div class="segment" :key="unique" v-if="segment">
    <div class="condition">
      <div class="label rulelabel">标签规则：</div>
      <div class="ruleset">
        <div class="ruleitem">
          <div class="ruletitle">{{ categoryName }}属性满足</div>
          <div class="ruleentity">
            <rule-entity ref="entity" v-if="properties" :entity="segment.filter.entity" :category="segment.category" source="labelentity"></rule-entity>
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
              source="labelbehavior"
              @onEventsChanged="onEventsChanged"
            ></rule-behavior>
          </div>
        </div>
      </div>
    </div>
    <div class="condition">
      <div class="label rulelabel">排序规则：</div>
      <div class="ruleset">
        <rule-paging
          ref="paging"
          v-if="eventGroups"
          :rule="{ paging: segment.paging, sampling: segment.sampling }"
          :eventGroups="eventGroups"
          :categoryname="categoryName"
          source="labelbehavior"
        ></rule-paging>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import ruleEntity from '@/views/Segment/ruleEntity'
import rulePaging from '@/views/Segment/rulePaging'
import ruleBehavior from '@/views/Segment/ruleBehavior'

export default {
  props: ['parameter', 'metadata'],
  data() {
    return {
      unique: 0,
      properties: null,
      eventGroups: null,
      categoryName: null,
      operatorsReduced: null,

      segment: null,
    }
  },
  components: { ruleEntity, rulePaging, ruleBehavior },
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  methods: {
    onCategoryChanged(category) {
      this.rectifyCategory(category)
      this.resetSegment()
      this.segment.category = category
      this.unique++
    },
    onEventsChanged(events) {
      this.$emit('onEventsChanged', events)
    },
    getSegment() {
      return this.mapToSegment(this.segment)
    },

    mapToSegment(segment) {
      let entity = this.mapToEntity(this.$refs.entity.getFilter())
      let paging = this.mapToPaging(this.$refs.paging.getPaging())
      let sampling = this.$refs.paging.getSampling()
      let behavior = this.mapToBehavior(this.$refs.behavior.getBehavior())
      if (!entity && !behavior && !paging && !sampling) return null
      return {
        category: segment.category,
        sampling: sampling,
        paging: paging,
        filter: {
          entity: entity,
          behavior: behavior,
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
        let newitem = {
          id: x.id,
          mode: x.mode,
          filter: this.mapToFilter(x.filter),
          groups: x.groups,
          measure: x.measure,
          hasDone: x.done == 'done',
          timeRange: x.timeRange,
        }
        if (x.groupProjectIDs && x.groupProjectIDs.length) {
          newitem.projectIDs = x.groupProjectIDs
        }
        return newitem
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
          let newitem = {
            code: x.code,
            mode: x.mode,
            values: x.values,
            tags: x.tags,
            tagCombinations: copyTagcombinations,
            operator: x.operator,
            dataType: x.dataType,
            category: x.category,
            valueType: x.valueType,
            filename: x.filename,
            filepath: x.filepath,
          }
          if (x.projectIDs && x.projectIDs.length) {
            newitem.projectIDs = x.projectIDs
          }
          return newitem
        })
        .filter(x => this.validateCondition(x))
    },
    validateCondition(condition) {
      let matched = this.operatorsReduced.find(x => x.code == condition.operator)
      if (!matched) return false
      if (['Tag', 'Medal', 'TagEx', 'Segment'].includes(condition.dataType)) {
        return condition.tags.length >= matched.quantity || condition.tagCombinations.length >= matched.quantity
      }
      if (condition.valueType == 'file') {
        return condition.filename && condition.filepath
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
          mode: 'top',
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
        },
      }
    },
    rectifySegment(segment) {
      if (!segment.paging) segment.paging = {}
      if (!segment.paging.measure)
        segment.paging.measure = {
          values: [],
        }
      if (!segment.paging.filter)
        segment.paging.filter = {
          operator: 'and',
          conditions: [],
        }
      if (!segment.filter) segment.filter = {}
      if (!segment.filter.entity)
        segment.filter.entity = {
          operator: 'and',
          conditions: [],
        }
      if (!segment.filter.behavior)
        segment.filter.behavior = {
          operator: 'and',
          events: [],
        }
      else
        segment.filter.behavior.events.forEach(event => {
          event.done = event.hasDone ? 'done' : 'none'
        })

      this.segment = segment
    },
    rectifyCategory(category) {
      let matched = this.metadata.categories.filter(x => x.code == category)[0]
      this.categoryName = matched.name
      this.properties = matched.entities
      this.eventGroups = this.metadata.eventGroups
        .map(x => {
          return {
            groupName: x.groupName,
            events: x.events.filter(e => matched.eventIDs.includes(e.id)),
          }
        })
        .filter(x => x.events.length > 0)
    },
  },
  async created() {
    //固定数据 后面优化合到全局数据里面
    this.operatorsReduced = this.operator
      .map(x => x.modes)
      .reduce((x, y) => x.concat(y))
      .map(x => x.operators)
      .reduce((x, y) => x.concat(y))

    this.rectifySegment(JSON.parse(JSON.stringify(this.parameter)))
    this.rectifyCategory(this.segment.category)
    this.unique++
  },
}
</script>

<style lang="scss" scoped>
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 15px;
  padding-right: 10px;

  .eventName {
    width: 180px;
    input {
      cursor: pointer;
    }
  }

  .label {
    width: 130px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
  }
  > .label {
    font-weight: bold;
  }
  > .label.rulelabel {
    line-height: 40px;
  }

  .ruleset {
    flex: 1;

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
  }
}
</style>
