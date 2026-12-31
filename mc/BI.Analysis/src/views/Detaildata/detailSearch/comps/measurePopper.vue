<template>
  <el-popover popper-class="measurepopover" placement="bottom-start" width="680" trigger="click" :disabled="disabled" v-model="propmeasure.meapopVisible">
    <div class="measurepopper" v-if="propmeasure.meapopVisible">
      <measureDialog :propTabList="tabList" @measureClick="measureClick" />
    </div>
    <el-input
      class="meaName"
      :disabled="disabled"
      placeholder="请选择"
      suffix-icon="el-icon-caret-bottom"
      v-model="propmeasure.showname"
      readonly
      slot="reference"
      size="small"
    />
  </el-popover>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['propevent', 'propmeasure', 'metatype', 'detailType', 'disabled', 'hasFixedMea'],
  data() {
    return {
      tabList: [],
      curEvent: '',
      conditionData: '',
      copySelected: [],
    }
  },
  components: {},
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  async created() {
    this.conditionData = []
    this.copySelected = _.cloneDeep(this.propevent.measures)
    if (this.metatype === 'attr') {
      this.conditionData = [...this.attributeMeta]
      this.initAttrList()
    } else {
      this.conditionData = [...this.behaviorMeta]
      this.initList()
    }
  },
  methods: {
    initAttrList() {
      let curEvent = this.conditionData.find(x => x.code === this.propmeasure.category)
      this.curEvent = _.cloneDeep(curEvent)
      const entities = this.curEvent?.entities ?? []
      const propertyObj = {
        name: '属性指标',
        children: this.formatMeasures(entities),
      }
      this.tabList.push(propertyObj)
    },
    initList() {
      this.conditionData.find(x => {
        const curEvent = x.events.find(ev => ev.id === this.propevent.id)
        if (curEvent) {
          this.curEvent = _.cloneDeep(curEvent)
        }
        return curEvent
      })

      if (this.hasFixedMea && this.curEvent.fixedMeasures?.length) {
        this.tabList.push({
          name: '固定指标',
          children: this.curEvent.fixedMeasures.filter(x => x.usages.includes('Measure') || this.metatype === 'behavior'),
        })
      }

      const propertyGroups = this.curEvent?.propertyGroups ?? []
      propertyGroups.forEach(x => {
        if ((this.hasFixedMea || x.groupCode === 'event') && x.properties && x.properties.length > 0) {
          const propertyObj = {
            name: x.groupCode === 'event' ? '事件指标' : x.groupCode === 'entity' ? '属性指标' : '',
            children: this.formatMeasures(x.properties),
          }
          this.tabList.push(propertyObj)
        }
      })
    },
    formatMeasures(measures) {
      if (this.copySelected && this.copySelected.length > 0) {
        return measures
          .filter(x => x.usages.includes('Measure') || this.metatype === 'behavior')
          .map(x => {
            const filtermea = this.copySelected.filter(c => c.code === x.code)
            if (filtermea && filtermea.length) {
              x.selected = true
              if (x.aggregations && x.aggregations.length) {
                filtermea.forEach(m => {
                  x.aggregations = x.aggregations.map(agg => {
                    if (agg.code === m.aggregation && (!m.target || m.target == agg.target)) {
                      agg.selected = true
                      const findmeaidx = this.copySelected.findIndex(c => c.code === m.code && agg.code === m.aggregation)
                      this.copySelected.splice(findmeaidx, 1)
                    }
                    return agg
                  })
                })
              } else {
                const findmeaidx = this.copySelected.findIndex(c => c.code === filtermea[0].code)
                this.copySelected.splice(findmeaidx, 1)
              }
            }

            let obj = {
              code: x.code,
              name: x.name,
              category: x.category,
              usages: x.usages,
              dataType: x.dataType,
              selected: x.selected,
            }
            if (this.detailType === 'EventMeasuresGroupByEntity' || this.hasFixedMea) {
              obj.aggregations = x.aggregations
            }
            return obj
          })
      } else {
        return measures
          .filter(x => x.usages.includes('Measure') || this.metatype === 'behavior')
          .map(x => {
            let obj = {
              code: x.code,
              name: x.name,
              category: x.category,
              usages: x.usages,
              dataType: x.dataType,
            }
            if (this.detailType === 'EventMeasuresGroupByEntity' || this.hasFixedMea) {
              obj.aggregations = x.aggregations
            }
            return obj
          })
      }
    },
    measureClick(item) {
      this.$emit('changeMeasure', item)
      this.propmeasure.meapopVisible = false
    },
  },
  mounted() {},
  destroyed() {
    this.conditionData = []
  },
}
</script>

<style lang="scss" scoped>
::v-deep .meaName {
  width: 200px;
  cursor: pointer;
  .el-input__inner {
    cursor: pointer;
  }
}
</style>
