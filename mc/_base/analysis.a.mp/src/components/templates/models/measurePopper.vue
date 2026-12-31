<template>
  <el-popover popper-class="measurepopover" placement="bottom-start" width="680" trigger="click" v-model="propmeasure.meapopVisible">
    <div class="measurepopper" v-if="propmeasure.meapopVisible">
      <measureDialog :propTabList="tabList" @measureClick="measureClick" />
    </div>
    <el-input class="meaName" placeholder="请选择" suffix-icon="el-icon-caret-bottom" v-model="propmeasure.showname" readonly slot="reference" size="small" />
  </el-popover>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['propevent', 'propmeasure', 'metatype', 'modeltype'],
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
      tempBehaviorMeta: state => state.tempBehaviorMeta,
      scatterMeta: state => state.scatterMeta,
    }),
  },
  watch: {
    'propmeasure.meapopVisible': function() {
      if (this.propmeasure.meapopVisible) {
        this.tabList = []
        this.initSelect()
        this.initList()
      }
    },
  },
  async created() {
    this.conditionData = []
    if (this.metatype === 'scatter') {
      this.conditionData = [...this.scatterMeta]
    } else {
      this.conditionData = [...this.tempBehaviorMeta]
    }
  },
  methods: {
    initSelect() {
      this.copySelected = _.cloneDeep(this.propevent.measures)
    },
    initList() {
      // 事件指标
      this.conditionData.find(x => {
        const curEvent = x.events.find(ev => ev.id === this.propevent.id)
        this.curEvent = _.cloneDeep(curEvent)
        return curEvent
      })
      const fixedMeasures = this.curEvent?.fixedMeasures ?? ''
      if (fixedMeasures && fixedMeasures.length > 0) {
        const fixedMeasuresObj = {
          name: '固定指标',
          children: this.formatMeasures(fixedMeasures),
        }
        this.tabList.push(fixedMeasuresObj)
      }
      const propertyGroups = this.curEvent?.propertyGroups ?? []
      propertyGroups.forEach(x => {
        if (this.modeltype === 'eventdim') {
          if (x.groupCode === 'event') {
            const propertyObj = {
              name: x.groupCode === 'event' ? '事件指标' : x.groupCode === 'entity' ? '属性指标' : '',
              children: this.formatMeasures(x.properties),
            }
            this.tabList.push(propertyObj)
          }
        } else {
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
          .filter(x => x.usages.includes('Measure'))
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
            return x
          })
      } else {
        return measures.filter(x => x.usages.includes('Measure'))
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
