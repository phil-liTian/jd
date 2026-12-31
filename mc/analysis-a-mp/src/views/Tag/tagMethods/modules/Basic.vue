<template>
  <div class="custom-tag">
    <div class="condition-item">
      <div class="item-label">编辑规则</div>
      <div class="ruleset">
        <basicBehavior ref="basicBehaviorRef" v-if="eventGroups" :definition="tagDefinition" :eventGroups="eventGroups" />
      </div>
    </div>
    <div class="condition-item" style="margin-top: 10px;">
      <div class="item-label">标签分层</div>
      <div class="ruleset">
        <labelLayering ref="labelLayeringRef" :definition="tagDefinition" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import basicBehavior from './components/basicBehavior'
import labelLayering from './components/labelLayering'

export default {
  props: ['parameter', 'metadata', 'tagid'],
  data() {
    return {
      tagDefinition: null,
      eventGroups: null,
      categoryName: null,
    }
  },
  components: { basicBehavior, labelLayering },
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  async created() {
    this.init()
    this.getEventGroups()
    this.resetTagDefinition()
  },
  methods: {
    init() {},
    resetTagDefinition() {
      if (this.tagid) {
        this.tagDefinition = _.cloneDeep(this.parameter)
        this.tagDefinition.events[0].filter = this.tagDefinition.filter.filters[0]
        this.tagDefinition.events[0].measure = this.tagDefinition.events[0].measures[0]
      } else {
        this.tagDefinition = {
          category: 'user',
          hasMoment: true,
          events: [],
          filter: {
            operator: 'and',
            filters: [
              {
                operator: 'or',
                conditions: [],
              },
            ],
          },
          groups: [],
          paging: null,
          timeRanges: [
            {
              mode: 'Relative',
              relative: {
                unit: 'All',
                defines: [{}],
              },
            },
          ],
        }
      }
    },
    getEventGroups() {
      let matched = this.metadata.categories.filter(x => x.code == this.parameter.category)[0]
      this.eventGroups = this.metadata.eventGroups
        .map(x => {
          return {
            groupName: x.groupName,
            events: x.events.filter(e => matched.eventIDs.includes(e.id)),
          }
        })
        .filter(x => x.events.length > 0)
    },

    exportParam() {
      const behavior = this.$refs['basicBehaviorRef'].exportParamBehavior()
      const groups = this.$refs['labelLayeringRef'].getparamgroups()
      let isEmpty = false
      groups.forEach(x => {
        x.ranges.forEach(r => {
          if (r.alias === '' || r.alias === ' ' || r.start === '' || r.end === '' || r.end === ' ') {
            isEmpty = true
          }
        })
      })
      if (isEmpty) {
        return
      }
      const filter = {
        operator: 'and',
        filters: behavior.events[0].filter ? [behavior.events[0].filter] : null,
      }
      const events = behavior.events.map(x => {
        return {
          id: x.id,
          projectIDs: x.groupProjectIDs,
          measures: [
            {
              code: x.measure.code,
              aggregation: x.measure.aggregation,
              category: x.measure.category,
              dataType: x.measure.dataType,
              sequence: x.measure.sequence || 0,
            },
          ],
        }
      })
      const param = {
        category: behavior.category,
        hasMoment: behavior.hasMoment,
        events,
        filter: filter.filters ? filter : null,
        groups,
        paging: behavior.paging,
        timeRanges: behavior.timeRanges,
      }

      return param
    },
  },
}
</script>

<style lang="scss" scoped>
.custom-tag {
  .condition-item {
    display: flex;
    .item-label {
      width: 73px;
      margin-right: 10px;
      text-align: right;
    }
    .ruleset {
      flex: 1;
    }
  }
}
</style>
<style lang="scss"></style>
