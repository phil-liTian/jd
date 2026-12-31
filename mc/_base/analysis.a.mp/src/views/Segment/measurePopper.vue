<template>
  <el-popover popper-class="measurepopover" placement="bottom-start" width="680" trigger="click" v-model="meapopVisible">
    <div class="measurepopper" v-if="meapopVisible">
      <measureDialog :propTabList="tabList" @measureClick="measureClick" />
    </div>
    <el-input
      class="meaName"
      placeholder="请选择"
      suffix-icon="el-icon-caret-bottom"
      v-model="propmeasure.showname"
      readonly
      slot="reference"
      size="small"
      :title="propmeasure.showname && propmeasure.showname.length > 11 ? propmeasure.showname : false"
    />
  </el-popover>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['proptype', 'propevent', 'propmeasure'],
  data() {
    return {
      tabList: [],
      curEvent: '',
      copySelected: [],
      groupProjectIDs: [],
      meapopVisible: false,
    }
  },
  components: {},
  computed: {
    ...mapState({}),
  },
  async created() {
    this.groupProjectIDs = (this.propevent && this.propevent.groupProjectIDs && this.propevent.groupProjectIDs) || []
    this.initSelect()
    if (this.proptype == 'behavior') {
      this.curEvent = _.cloneDeep((this.propevent.eventList && this.propevent.eventList[0]) || this.propevent)
      this.initList()
      // 集团标签
      if (this.groupProjectIDs && this.groupProjectIDs.length) {
        this.initNewTabList()
      }
    } else {
      this.initPagingList()
    }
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
        this.tabList.push(fixedMeasuresObj)
      }

      const targetMeasures = this.curEvent?.targetMeasures ?? []
      if (targetMeasures && targetMeasures.length > 0) {
        const targetObj = {
          name: '经营目标值',
          code: 'targetmeasure',
          children: this.formatMeasures(targetMeasures),
        }
        this.tabList.push(targetObj)
      }

      const propertyGroups = this.curEvent?.propertyGroups ?? []
      propertyGroups.forEach(x => {
        if (x.properties && x.properties.length > 0) {
          const propertyObj = {
            name: x.groupCode === 'event' ? '事件指标' : x.groupCode === 'entity' ? '属性指标' : '',
            children: this.formatMeasures(x.properties),
          }
          this.tabList.push(propertyObj)
        }
      })
    },
    initPagingList() {
      const fixedMeasures = this.propevent.measureOptions?.fixedMeasures ?? ''
      if (fixedMeasures && fixedMeasures.length > 0) {
        const fixedMeasuresObj = {
          name: '固定指标',
          children: this.formatMeasures(fixedMeasures),
        }
        this.tabList.push(fixedMeasuresObj)
      }
      const propertyGroup = this.propevent.measureOptions?.propertyGroups[0] ?? []
      if (propertyGroup.properties && propertyGroup.properties.length > 0) {
        const propertyObj = {
          name: propertyGroup.groupCode === 'event' ? '事件指标' : propertyGroup.groupCode === 'entity' ? '属性指标' : '',
          children: this.formatMeasures(propertyGroup.properties),
        }
        this.tabList.push(propertyObj)
      }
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
      this.meapopVisible = false
    },

    initNewTabList() {
      this.tabList = this.tabList.filter(x => {
        x.children = x.children.filter(p => {
          return !p.projectIDs || p.projectIDs.length == 0 || this.groupProjectIDs.every(y => p.projectIDs.includes(y))
        })
        return x && x.children.length
      })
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
}
</style>
