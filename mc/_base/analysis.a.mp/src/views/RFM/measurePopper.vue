<template>
  <el-popover popper-class="measurepopover" placement="bottom-start" width="680" v-model="propmeasure.meapopVisible">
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
  props: ['propevent', 'propmeasure'],
  data() {
    return {
      tabList: [],
      curEvent: '',
      copySelected: [],
      dataTypeObj: {
        R: ['Date'],
        F: ['Date', 'Double'],
        M: ['Double'],
      },
    }
  },
  components: {},
  computed: {
    ...mapState({}),
  },
  async created() {
    this.initSelect()
    this.curEvent = _.cloneDeep(this.propevent.eventList[0])
    this.tabList = this.propevent.tabList.map(x => {
      x.children = this.formatMeasures(x.children)
      return x
    })
  },
  methods: {
    initSelect() {
      this.copySelected = _.cloneDeep([this.propevent.measure])
    },
    initList() {
      const fixedMeasures = this.curEvent?.fixedMeasures ?? ''
      if (fixedMeasures && fixedMeasures.length > 0) {
        const fixedMeasuresObj = {
          name: '固定指标',
          children: this.formatMeasures(fixedMeasures),
        }
        if (fixedMeasuresObj.children.length) {
          this.tabList.push(fixedMeasuresObj)
        }
      }

      const propertyGroups = this.curEvent?.propertyGroups ?? []
      const findEvent = propertyGroups.find(x => x.groupCode === 'event')
      if (findEvent.properties && findEvent.properties.length) {
        const propertyObj = {
          name: '事件指标',
          children: this.formatMeasures(findEvent.properties),
        }
        if (propertyObj.children.length) {
          this.tabList.push(propertyObj)
        }
      }
    },
    formatMeasures(measures) {
      const mode = this.propevent.mode
      if (this.copySelected && this.copySelected.length > 0) {
        return measures
          .filter(x => (mode == 'F' ? !this.dataTypeObj[mode].includes(x.dataType) : this.dataTypeObj[mode].includes(x.dataType)))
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
                    } else {
                      agg.selected = false
                    }
                    return agg
                  })
                })
              } else {
                const findmeaidx = this.copySelected.findIndex(c => c.code === filtermea[0].code)
                this.copySelected.splice(findmeaidx, 1)
              }
            } else {
              x.selected = false
            }
            if ((x.dataType == 'Date' && x.aggregations) || (x.aggregations && !x.aggregations.length)) delete x.aggregations

            return x
          })
      } else {
        return measures
          .filter(x => (mode == 'F' ? !this.dataTypeObj[mode].includes(x.dataType) : this.dataTypeObj[mode].includes(x.dataType)))
          .map(x => {
            if (x.dataType == 'Date' && x.aggregations) delete x.aggregations
            return x
          })
      }
    },
    measureClick(item) {
      this.$emit('changeMeasure', item)
      this.propmeasure.meapopVisible = false
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
::v-deep .meaName {
  width: 200px;
  cursor: pointer;
  .el-input__inner {
    cursor: pointer;
  }
  &.is-disabled {
    .el-input__inner {
      cursor: no-drop;
    }
  }
}
</style>
