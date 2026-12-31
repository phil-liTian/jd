<template>
  <div class="scatter" v-if="ishow">
    <div class="role" :key="scatterkey">
      <label v-text="setting.scatterName ? setting.scatterName + '：' : ''"></label>
      <div class="role-con">
        <div class="roletit" v-if="showTempData[0]">
          <el-popover popper-class="eventpopover" placement="bottom-start" width="660" trigger="click" v-model="showTempData[0].popVisible">
            <PanelIndicator
              v-if="showTempData[0].popVisible"
              :conditiondata="copyscatterMeta"
              :conditionTemp="conditionTemp"
              :rowindex="0"
              @add-eventName="addEventName"
            />
            <el-input
              class="eventName"
              placeholder="请选择"
              suffix-icon="el-icon-caret-bottom"
              v-model="showTempData[0].name"
              readonly
              slot="reference"
              size="small"
            >
            </el-input>
          </el-popover>
        </div>
        <div class="rolemain" v-for="(temp, tempidx) in showTempData" :key="tempidx">
          <div class="colitem" v-for="(col, colidx) in temp.measures" :key="colidx">
            <measurePopper
              :key="col.code + col.aggregation"
              :propevent="temp"
              :propmeasure="col"
              metatype="scatter"
              @changeMeasure="meacode => eventCascadChange(meacode, colidx)"
            />
          </div>
          <div class="area" :key="presetkey">
            <span>指定区间的人数分布</span>
            <el-popover v-model="areavisible" popper-class="timesetPop" placement="right" width="650" trigger="click" @hide="hide">
              <div class="areaPop">
                <h3>分布区间设置</h3>
                <Preset ref="presetref" :propmeasure="JSON.parse(JSON.stringify(temp))"></Preset>
                <div class="dialog-footer" style="text-align: right; margin: 0">
                  <el-button size="small" @click="cancleset">取消</el-button>
                  <el-button type="primary" size="small" @click="savepreset">确定</el-button>
                </div>
              </div>
              <i class="iconfont iconshezhi setbtn" slot="reference"></i>
            </el-popover>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import PanelIndicator from './models/PanelIndicatorTemplate'
import measurePopper from './models/measurePopper'
import Preset from './models/preset'
export default {
  components: {
    PanelIndicator,
    measurePopper,
    Preset,
  },
  props: ['tempitem'],
  data() {
    return {
      setting: null,
      tempparam: null,
      importfilter: [],
      paramfilter: {},
      conditionTemp: [],
      showTempData: [],
      copyscatterMeta: [],
      allEvents: [],
      scatterkey: 100,
      ishow: false,
      showRemarkFlag: null,
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      areavisible: false,
      presetkey: 10,
    }
  },
  computed: {
    ...mapState({
      scatterMeta: state => state.scatterMeta,
    }),
  },
  watch: {},
  created() {
    this.setting = this.tempitem.settings
    this.tempparam = this.tempitem.tempparam
    this.init()
  },
  methods: {
    init() {
      this.ishow = true
      // 初始化
      this.copyscatterMeta = [...this.scatterMeta]
      this.copyscatterMeta.forEach(x => {
        this.allEvents = this.allEvents.concat(x.events)
      })
      if (!this.tempparam.events) {
        let list = this.allEvents[0]
        this.conditionTemp.push(_.cloneDeep(list))
        this.initMeasure()
      } else {
        this.initshowTemp()
      }
    },
    initshowTemp() {
      let curevent = this.tempparam.events[0]
      let event = this.allEvents.find(x => {
        return x.id == curevent.id
      })
      event = _.cloneDeep(event)
      this.$set(this.conditionTemp, 0, event)
      let fms = this.getAllAttr(event)
      let curmea = fms.find(x => {
        return curevent.measures[0] && x.code == curevent.measures[0].code
      })
      curmea = curmea ? curmea : {}
      let aggre = curmea.aggregations

      let ranges = curevent.measures[0] && curevent.measures[0].ranges
      let aggregation = curevent.measures[0] && curevent.measures[0].aggregation
      let target = curevent.measures[0] && curevent.measures[0].target

      let showname = curmea.name
      if (curmea && curmea.code && aggregation) {
        const findAgg = aggre.find(agg => agg.code == aggregation)
        showname = showname + '的' + findAgg.name
      }
      let list = {
        id: curevent.id,
        name: event.name,
        unit: curmea.unit,
        measures: [
          {
            code: curmea.code,
            showname,
            dataType: curmea.dataType,
            preset: curevent.measures[0] && curevent.measures[0].preset,
            category: curmea.category,
            aggregation: aggre && aggregation,
            measurePresets: curmea.measurePresets,
            target: aggre && target,
            ranges: ranges,
            swatchdom: 0,
          },
        ],
        options: fms,
        popVisible: false,
      }

      this.$set(this.showTempData, 0, list)
      this.presetkey++
      this.scatterkey++
    },
    initMeasure() {
      let event = this.conditionTemp[0]
      let fms = this.getAllAttr(event)
      let curmea = fms[0]
      let aggre = curmea.aggregations

      let showname = curmea.name
      if (aggre && aggre[0]) {
        showname = showname + '的' + aggre[0].name
      }
      let list = {
        id: event.id,
        name: event.name,
        unit: curmea.unit,
        measures: [
          {
            code: curmea.code,
            showname,
            dataType: curmea.dataType,
            category: curmea.category,
            aggregation: aggre && aggre[0] && aggre[0].code,
            measurePresets: curmea.measurePresets,
            target: aggre && aggre[0] && aggre[0].target,
            swatchdom: 0,
          },
        ],
        options: fms,
        popVisible: false,
      }

      this.$set(this.showTempData, 0, list)
      this.presetkey++
      this.scatterkey++
    },
    getAllAttr(item) {
      const findevent = this.allEvents.find(x => x.id == item.id)
      const event = _.cloneDeep(findevent)
      let fms = event.fixedMeasures
      let pgs = event.propertyGroups
      let eventAttr = pgs.find(p => {
        return p.groupCode == 'event'
      })
      let entityAttr = pgs.find(p => {
        return p.groupCode == 'entity'
      })
      fms = fms.length > 0 ? (eventAttr ? fms.concat(eventAttr.properties) : fms) : eventAttr.properties
      fms = fms.length > 0 ? (entityAttr ? fms.concat(entityAttr.properties) : fms) : entityAttr.properties
      return fms
    },
    addEventName(item) {
      let event = {
        ...item.event,
      }
      this.$set(this.conditionTemp, item.index, event)
      this.initMeasure()
      setTimeout(() => {
        this.$emit('temp-change', this.exportParam())
      }, 10)
      this.scatterkey++
    },
    eventCascadChange(item, meaidx) {
      this.$set(this.showTempData[0], 'unit', item.unit)
      this.$set(this.showTempData[0].measures[meaidx], 'code', item.code)
      this.$set(this.showTempData[0].measures[meaidx], 'showname', item.showname)
      this.$set(this.showTempData[0].measures[meaidx], 'dataType', item.dataType)
      this.$set(this.showTempData[0].measures[meaidx], 'category', item.category)
      this.$set(this.showTempData[0].measures[meaidx], 'aggregation', item.aggregation)
      this.$set(this.showTempData[0].measures[meaidx], 'target', item.target)
      this.$set(this.showTempData[0].measures[meaidx], 'measurePresets', item.measurePresets)
      this.$set(this.showTempData[0].measures[meaidx], 'ranges', [])
      this.$set(this.showTempData[0].measures[meaidx], 'preset', '')
      this.presetkey++
    },
    hide() {
      this.presetkey++
      this.areavisible = false
    },
    cancleset() {
      this.presetkey++
      this.areavisible = false
    },
    savepreset() {
      let preset = this.$refs['presetref'][0].exportpreset()
      if (preset.preset === 'number_range') {
        const ranges = preset.ranges

        const findvaluenull = ranges.some(x => {
          const start = x.start ? x.start.toString().trim() : ''
          const end = x.end ? x.end.toString().trim() : ''
          return !start && !end
        })
        if (findvaluenull) {
          this.$message.error(`请输入有效的区间值！`)
          return
        }
        const findaliasnull = ranges.some(x => !x.alias || x.alias.toString().trim().length == 0)
        if (findaliasnull) {
          this.$message.error(`请输入有效的区间名称！`)
          return
        }
        const findranges = ranges.filter(x => x.start || x.end)
        if (!findranges || findranges.length == 0) {
          this.$message.error(`自定义分组区间不能为空！`)
          return
        }
      }
      this.$set(this.showTempData[0].measures[0], 'ranges', preset.ranges)
      this.$set(this.showTempData[0].measures[0], 'preset', preset.preset)
      this.presetkey++
      this.areavisible = false
    },

    exportParam() {
      let _this = this
      let param = {
        events: [],
      }
      let list = {}
      list.id = this.showTempData[0] && this.showTempData[0].id
      list.measures = this.showTempData[0].measures.map(m => {
        let s = {}
        s.code = m.code
        s.text = this.showTempData[0] && this.showTempData[0].name
        s.dataType = m.dataType
        s.category = m.category
        s.aggregation = m.aggregation
        let preset = _this.$refs['presetref'][0].exportpreset()
        s.preset = preset.preset
        s.ranges = preset.ranges
        return s
      })
      if (!list.measures[0].code) {
        this.$message.error(`事件指标不能为空！`)
        return
      }
      param.events.push(list)
      return param
    },
  },
  mounted() {},
  destroyed() {
    this.copyscatterMeta = []
  },
}
</script>

<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.scatter {
  .role-con {
    display: flex;
    flex-wrap: wrap;
    line-height: 32px;
    .roletit {
      margin-right: 10px;
      .eventName {
        width: 200px;
      }
    }
    .rolemain {
      display: flex;
      flex-wrap: wrap;
      .areaPop {
        h3 {
          margin-bottom: 10px;
          font-size: 14px;
          border-bottom: 1px solid #e9ecef;
          padding-bottom: 8px;
        }
        .dialog-footer {
        }
      }
      .area {
        display: flex;
        .setbtn {
          @include high_color1($highcolor-cheng);
        }
        > span {
          margin-left: 5px;
        }
      }
    }
    .el-cascader {
      margin-right: 10px;
    }
  }
}
</style>
