<template>
  <div class="custom-tag">
    <div class="condition-item">
      <div class="item-label">编辑规则</div>
      <span style="color: #7B829D;">
        (在全部用户中，将满足以下条件的用户分为2个分层，系统会按照以下自定义分层的顺序进行用户匹配，同一用户会被优先匹配在顺序靠前的分层中)
      </span>
    </div>
    <div class="condition-group">
      <div class="condition-item">
        <layerGroups
          ref="layerGroupsRef"
          :propdata="layerpropdata"
          :layerRulesList="layerRulesList"
          @add-layer="addLayer"
          @copy-layer="copyLayer"
          @del-layer="delLayer"
          @change-layer="changeLayer"
        />
      </div>
    </div>
    <div class="condition-group" :key="unique">
      <template v-if="segment">
        <div class="condition-item">
          <div class="item-label"><i class="red-icon" style="color: red;margin-right: 5px;">*</i>分层名称</div>
          <el-input v-model="currentRule.name" size="small" maxlength="30" show-word-limit @input="inputChange"></el-input>
        </div>
        <div class="condition-item">
          <div class="item-label">分层描述</div>
          <el-input v-model="currentRule.desc" size="small" maxlength="100" show-word-limit></el-input>
        </div>
        <div class="condition">
          <!-- <div class="label rulelabel">标签规则：</div> -->
          <div class="ruleset">
            <div class="ruleitem">
              <div class="ruletitle">{{ categoryName }}属性满足</div>
              <div class="ruleentity">
                <rule-entity
                  ref="entity"
                  v-if="properties"
                  :entity="segment.filter.entity"
                  :category="segment.category"
                  source="labelentity"
                  :ignoreFields="['_usersegment_name']"
                ></rule-entity>
              </div>
            </div>

            <div class="ruleitem">
              <div class="ruletitle">{{ categoryName }}行为满足</div>
              <div class="rulebehavior">
                <rule-behavior
                  ref="behavior"
                  v-if="eventGroups && segment"
                  :behavior="segment.filter.behavior"
                  :eventGroups="eventGroups"
                  :categoryname="categoryName"
                  source="labelbehavior"
                  :ignoreFields="['_usersegment_name']"
                  @onEventsChanged="onEventsChanged"
                ></rule-behavior>
              </div>
            </div>

            <div class="ruleitem">
              <div class="ruletitle">{{ categoryName }}行为序列满足</div>
              <div class="rulebehavior">
                <rule-behavior-seque
                  ref="sequence"
                  v-if="eventGroups && segment"
                  :behavior="segment.filter.sequence"
                  :eventGroups="eventGroups"
                  :categoryname="categoryName"
                  source="labelbehavior"
                  :ignoreFields="['_usersegment_name']"
                ></rule-behavior-seque>
              </div>
            </div>
          </div>
        </div>
        <div class="condition">
          <div class="label">取数限制：</div>
          <div class="ruleset">
            <rule-paging
              ref="paging"
              v-if="eventGroups && segment"
              :rule="{ paging: segment.paging, sampling: segment.sampling }"
              :eventGroups="eventGroups"
              :categoryname="categoryName"
              source="labelbehavior"
            ></rule-paging>
          </div>
        </div>
      </template>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import ruleEntity from '@/views/Segment/ruleEntity'
import rulePaging from '@/views/Segment/rulePaging'
import ruleBehavior from '@/views/Segment/ruleBehavior'
import ruleBehaviorSeque from '@/views/Segment/ruleBehaviorSeque'
import layerGroups from './components/layerGroups.vue'
import metadataJs from '@/script/metadataModules/index.js'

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
      currentRule: null,
      currentUniqueID: 0,
      layerRulesList: [],
      layerpropdata: [],
    }
  },
  components: { ruleEntity, rulePaging, ruleBehavior, ruleBehaviorSeque, layerGroups },
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  methods: {
    async onCategoryChanged(category) {
      await this.rectifyCategory(category)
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
      let sequence = this.$refs.sequence.getSequence()
      if (!entity && !behavior && !paging && !sequence) return null
      return {
        category: segment.category,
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
      if (paging.projectIDs) {
        result.projectIDs = paging.projectIDs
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
          sequence: null,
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
      return segment
    },
    async rectifyCategory(category) {
      let matched = this.metadata.categories.filter(x => x.code == category)[0]
      matched = await metadataJs.ensureHasDetail(matched, { source: 'labelentity' })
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

    initSpec() {
      const newsegment = this.rectifySegment({})
      return {
        category: 'user',
        sampling: null,
        ...newsegment,
      }
    },
    addLayer(item) {
      const spec = this.initSpec()
      const newItem = {
        name: item.name,
        desc: '',
        uniqueID: item.uniqueID,
        spec,
      }
      this.layerRulesList.push(newItem)
    },
    copyLayer(item) {
      const copySpec = _.cloneDeep(this.currentRule.spec)
      const newItem = {
        name: item.name,
        desc: item.desc,
        uniqueID: item.uniqueID,
        spec: copySpec,
      }
      this.layerRulesList.push(newItem)
    },
    delLayer(item) {
      const findIdx = this.layerRulesList.findIndex(x => x.uniqueID == item.uniqueID)
      this.layerRulesList.splice(findIdx, 1)
    },
    async changeLayer(item) {
      // 切换tab 将当前的保存一下
      if (this.segment) {
        const findIdx = this.layerRulesList.findIndex(x => x.uniqueID == this.currentRule.uniqueID)
        if (findIdx > -1) {
          const curSegment = this.getSegment()
          this.layerRulesList[findIdx].spec = curSegment
          this.layerRulesList[findIdx].name = this.currentRule.name
          this.layerRulesList[findIdx].desc = this.currentRule.desc
        }
      }
      const findItem = this.layerRulesList.find(x => x.uniqueID == item.uniqueID)
      this.segment = _.cloneDeep((findItem && findItem.spec) || this.initSpec())
      if (this.segment.filter && this.segment.filter.behavior && this.segment.filter.behavior.events) {
        this.segment.filter.behavior.events.forEach(event => {
          event.done = event.hasDone ? 'done' : 'none'
        })
      }
      if (this.segment.filter && !this.segment.filter.entity) {
        this.segment.filter.entity = {
          operator: 'and',
          conditions: [],
        }
      }
      if (this.segment.filter && !this.segment.filter.behavior) {
        this.segment.filter.behavior = {
          operator: 'and',
          events: [],
        }
      }

      this.currentRule = _.cloneDeep(findItem || item)

      await this.rectifyCategory(this.segment.category || 'user')
      this.unique++
    },
    inputChange() {
      this.$refs['layerGroupsRef'].updateLayerList(this.currentRule)
    },

    rectifySpec(spec) {
      const newSpec = _.cloneDeep(spec)
      if (spec.filter) {
        const behaviorEvents = spec?.filter?.behavior?.events ?? []
        if (!behaviorEvents.length) {
          newSpec.filter.behavior = null
        }
        const entityConditions = spec?.filter?.entity?.conditions ?? []
        if (!entityConditions.length) {
          newSpec.filter.entity = null
        }
      }
      if (spec.paging) {
        const conditions = spec.paging?.filter?.conditions ?? []
        const measureValues = spec.paging?.measure?.values ?? []
        if (!conditions.length && !measureValues.length) {
          newSpec.paging = null
        }
      }
      return newSpec
    },
    exportParam() {
      if (this.segment) {
        const curSegment = this.getSegment()
        const findIdx = this.layerRulesList.findIndex(x => x.uniqueID == this.currentRule.uniqueID)
        this.layerRulesList[findIdx].spec = curSegment
        this.layerRulesList[findIdx].name = this.currentRule.name
        this.layerRulesList[findIdx].desc = this.currentRule.desc
      }
      const findspec = this.layerRulesList.find(x => !x.spec)
      if (findspec) return
      const definition = this.layerRulesList.map(x => {
        const spec = this.rectifySpec(x.spec)
        return {
          name: x.name,
          desc: x.desc,
          spec,
        }
      })
      return definition
    },
  },
  async created() {
    //固定数据 后面优化合到全局数据里面
    this.operatorsReduced = this.operator
      .map(x => x.modes)
      .reduce((x, y) => x.concat(y))
      .map(x => x.operators)
      .reduce((x, y) => x.concat(y))

    if (this.parameter && Array.isArray(this.parameter)) {
      this.layerRulesList = this.parameter.map(x => {
        return {
          ...x,
          spec: this.rectifySegment(x.spec),
          uniqueID: Date.now() + Math.random() * 1000,
        }
      })
      this.layerpropdata = this.layerRulesList.map(x => {
        return {
          name: x.name,
          desc: x.desc,
          uniqueID: x.uniqueID,
          selected: false,
        }
      })
    }
    // this.rectifySegment(JSON.parse(JSON.stringify(this.parameter)))
  },
}
</script>

<style lang="scss" scoped>
.custom-tag {
  flex: 1;
  .condition-group {
    padding-left: 83px;
  }
  .condition-item {
    width: 100%;
    display: flex;
    margin-top: 5px;
    margin-bottom: 15px;
    .item-label {
      width: 73px;
      margin-right: 10px;
      text-align: right;
    }
    .el-select,
    .el-input {
      width: 500px;
    }
  }
}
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
<style lang="scss">
.custom-tag {
  .paging {
    .ruleitem {
      margin-left: -80px;
    }
  }
}
</style>
