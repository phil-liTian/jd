<template>
  <el-popover popper-class="measurepopover" placement="bottom-start" width="680" trigger="click" v-model="propmeasure.meapopVisible">
    <div class="measurepopper" v-if="propmeasure.meapopVisible">
      <measureDialog :propTabList="tabList" :selectedMeasures="selectedMeasures" @measureClick="measureClick" />
    </div>
    <el-input class="meaName" placeholder="请选择" suffix-icon="el-icon-caret-bottom" v-model="propmeasure.showname" readonly slot="reference" size="small" />
  </el-popover>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['propmeasure'],
  data() {
    return {
      tabList: [],
      curEvent: '',
      conditionData: '',
      selectedMeasures: [],
      copySelected: [],
    }
  },
  components: {},
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
    }),
  },
  watch: {
    'propmeasure.meapopVisible': function() {
      this.conditionData = [...this.attributeMeta]
      this.tabList = []
      this.initSelect()
      this.initList()
    },
  },
  async created() {},
  methods: {
    initSelect() {
      this.selectedMeasures = this.propmeasure
      this.copySelected = _.cloneDeep([this.selectedMeasures])
    },
    initList() {
      const findEvent = this.conditionData.find(x => x.code === this.propmeasure.category)
      this.curEvent = _.cloneDeep(findEvent)
      const fixedMeasures = this.curEvent?.fixedMeasures ?? ''
      if (fixedMeasures && fixedMeasures.length > 0) {
        const fixedMeasuresObj = {
          name: '固定指标',
          children: this.formatMeasures(fixedMeasures),
        }
        this.tabList.push(fixedMeasuresObj)
      }

      const entities = this.curEvent?.entities ?? []
      const propertyObj = {
        name: '属性指标',
        children: this.formatMeasures(entities),
      }
      this.tabList.push(propertyObj)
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
