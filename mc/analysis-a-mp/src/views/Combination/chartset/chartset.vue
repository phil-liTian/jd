<template>
  <div class="chartset">
    <div class="titles">
      <h4>图表标题</h4>
      <el-input v-model="nameinfo.nameCN" placeholder="请输入图表中文标题" size="small" @input="setChange"></el-input>
      <el-input v-model="nameinfo.nameEN" placeholder="请输入图表英文标题" size="small" @input="setChange"></el-input>
    </div>
    <div class="chart-remarks">
      <h3>备注说明</h3>
      <el-input :rows="5" size="small" type="textarea" class="textarea" maxlength="300" placeholder="300字以内，非必填" v-model="nameinfo.content"></el-input>
    </div>
    <div class="appearSet" :key="setkey">
      <data-source v-if="selectcard.cardtype !== 'word'"></data-source>

      <el-tabs
        v-if="selectcard"
        :class="{
          norestabs: !selectcard.chartoption.searchRes || selectcard.cardtype === 'word',
        }"
        v-model="activeAppear"
        type="card"
        @tab-click="appearClick"
      >
        <el-tab-pane v-if="selectcard.chartoption.searchRes || selectcard.cardtype === 'word'" label="配置" name="style">
          <styleTemp
            v-if="(selectcard.chartoption && selectcard.chartoption.searchParam && selectcard.chartoption.searchRes) || selectcard.cardtype === 'word'"
            :showAppear="showAppear"
            :styleSet.sync="settings.styleSet"
            :type="settings.type"
            :columns="(selectcard.chartoption.searchRes && selectcard.chartoption.searchRes.columns) || []"
            @setChange="setStyleChange"
          ></styleTemp>
        </el-tab-pane>
        <el-tab-pane
          v-if="
            selectcard.chartoption.searchRes &&
              selectcard.cardtype !== 'word' &&
              selectcard.chartoption.searchRes.columns.length > 0 &&
              settings.analysisVersion !== '3.0'
          "
          label="名称"
          name="protitle"
        >
          <prop-title
            :columns="selectcard.chartoption.searchRes && selectcard.chartoption.searchRes.columns"
            :setting="settings"
            :chartoption="selectcard.chartoption"
            @change-prop="setpropChange"
          ></prop-title>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import chartStyleSetList from './datajson/chartStyleData.js'
import chartStyleSetInitList from './datajson/chartStyleInit.js'

import jsondata from '@/jsondatas/staticdata.js'
import styleTemp from './styletemp'
import dataSource from './datasource'
import propTitle from '@/components/chartBox/chartSet/propTitle.vue'
import _ from 'lodash'

export default {
  props: ['nameinfo', 'analysisType'],
  components: { styleTemp, propTitle, dataSource },
  data() {
    return {
      setkey: 0,
      activeAppear: 'style',
      showAppear: [],
      settings: {},
      allColor: jsondata.allColor,
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      selectcard: state => state.selectcard,
    }),
  },
  watch: {
    'selectcard.chartoption.searchParam': function() {
      this.initStyleSet()
    },
  },
  created() {
    // 初始化
    this.init()
    if (this.selectcard.chartoption) {
      this.activeAppear = this.selectcard.chartoption.searchRes || this.selectcard.cardtype === 'word' ? 'style' : 'datas'
      this.settings = this.selectcard.chartoption.chartSetting
      this.initChartSet()
      this.initStyleSet()
    }
  },
  methods: {
    init() {
      //如果新建根据拖拽的图表类型 获取初始配置
    },
    initChartSet() {
      // 初始化获取当前类型的展示数据 和设置相关数据 集合成页面展示数据
      let { cardtype } = this.selectcard
      // this.curChartSet = type + 'Temp'
      this.showAppear = _.cloneDeep(chartStyleSetList[cardtype]) || []
      // let groupFrist = _.head(this.searchparams.groups || [])
      // 根据指标和分析维度 来设置选项是否禁用
      // this.$commonJs.initSetTypes(this.selectcard.carddatares.columns, 'Current', this.showAppear, [])
      const columns = (this.selectcard.chartoption.searchRes && this.selectcard.chartoption.searchRes.columns) || []
      const paging = this.selectcard && this.selectcard.chartoption && this.selectcard.chartoption.searchParam && this.selectcard.chartoption.searchParam.paging
      const contrastType = this.selectcard.chartoption.searchParam?.contrastType ?? 'Current'
      this.$commonJs.initSetTypes(columns, paging, contrastType, this.showAppear, this.analysisType, cardtype)
    },
    initStyleSet() {
      // const settings = JSON.parse(this.selectcard.bookmark.definition).settings
      const { columns } = this.selectcard.cardtype === 'word' ? { columns: [] } : this.selectcard.chartoption.searchRes || { columns: [] }
      const settings = JSON.parse(JSON.stringify(this.settings))
      let { styleSet = {}, type } = settings
      let measureColumns = columns.filter(x => x.usage == 'Measure').map(x => ({ value: x.alias, label: x.title }))
      const groupColumns = columns.filter(x => x.usage == 'Group').map(x => ({ value: x.alias, label: x.title }))
      //留存去掉第一个指标
      if (this.analysisType === 'Retention') {
        measureColumns = measureColumns.filter(x => x.value !== 'total')
      }
      if (styleSet.subline == 'measureField') {
        let sublineField = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'sublineField')
        sublineField.select = measureColumns
        sublineField.defaultValue = measureColumns[0] && measureColumns[0].value
        if (!styleSet['sublineField']) styleSet['sublineField'] = sublineField.defaultValue
      }
      // 如果卡片标题打开 且无值 则使用卡片原标题
      if (styleSet.showCardTitle) {
        if (!styleSet['cardTitle']) {
          let cardTitle = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'cardTitle')
          cardTitle.defaultValue = this.selectcard.bookmark.name
        }
      }

      //表格
      if (type == 'table' || type == 'table_path') {
        let partprops = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'partprops')
        partprops.selectMultiple = groupColumns
        partprops.defaultValue = [groupColumns && groupColumns[0] && groupColumns[0].value]
        if (!styleSet['partprops']) styleSet['partprops'] = partprops.defaultValue
      }

      //柱图+线图
      if (type == 'bar_line') {
        let lineprops = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'lineprops')
        lineprops.selectMultiple = measureColumns
        lineprops.defaultValue = measureColumns[1] && [measureColumns[1].value]
        if (!styleSet['lineprops']) styleSet['lineprops'] = lineprops.defaultValue
      }

      //双轴图
      if (type == 'biaxial_graph') {
        let lineprops = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'lineprops')
        lineprops.selectMultiple = measureColumns
        if (styleSet['lineprops'].length == 0 && styleSet['nextLineprops'].length == 0) {
          lineprops.defaultValue = measureColumns[0] && [measureColumns[0].value]
          styleSet['lineprops'] = lineprops.defaultValue
        } else if (styleSet['lineprops'].length == 0 && styleSet['nextLineprops'].length !== measureColumns.length) {
          const Values = measureColumns.map(x => x.value).filter(x => !styleSet['nextLineprops'].includes(x))
          styleSet['lineprops'] = Values
        } else if (styleSet['nextLineprops'].length === measureColumns.length) {
          lineprops.defaultValue = []
        }
        //次Y轴
        let nextLineprops = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'nextLineprops')
        nextLineprops.selectMultiple = measureColumns
        const nextValues = measureColumns.map(x => x.value).filter(x => !styleSet['lineprops'].includes(x))
        nextLineprops.defaultValue = nextValues
        styleSet['nextLineprops'] = nextValues
      }

      let codes = []
      let props = Object.keys(styleSet)
      this.showAppear.forEach(item => {
        if (item.enabled && (!item.dependency || item.dependency(styleSet, type))) {
          item.list.forEach(x => {
            if (!x.dependency || x.dependency(styleSet, type)) {
              if (!props.includes(x.code)) styleSet[x.code] = x.defaultValue

              if (x.select || x.radios) {
                if (!(x.select || x.radios).map(y => y.value).some(y => y == styleSet[x.code])) {
                  styleSet[x.code] = x.defaultValue
                }
              }
              if (x.selectMultiple) {
                if (!x.selectMultiple.map(y => y.value).some(y => styleSet[x.code].includes(y))) {
                  styleSet[x.code] = x.defaultValue
                }
              }
              //默认标题
              if (['line', 'bar', 'bar_line'].includes(settings.type)) {
                if (x.code == 'yAxisTitle' && !x.label) {
                  styleSet[x.code] = styleSet[x.code] ? styleSet[x.code] : measureColumns[0] && measureColumns[0].label
                }
                if (x.code == 'xAxisTitle' && !x.label) {
                  styleSet[x.code] =
                    (groupColumns.length > 0 && groupColumns[0].label) || styleSet[x.code] ? (styleSet[x.code] ? styleSet[x.code] : groupColumns[0].label) : ''
                }
              }
              if (['biaxial_graph'].includes(this.settings.type)) {
              }
              if (['scatter', 'bubble'].includes(settings.type)) {
                if (x.code == 'yAxisTitle' && !x.label) {
                  styleSet[x.code] = styleSet[x.code] ? styleSet[x.code] : measureColumns[1] && measureColumns[1].label
                }
                if (x.code == 'xAxisTitle' && !x.label) {
                  styleSet[x.code] = styleSet[x.code] ? styleSet[x.code] : measureColumns[0] && measureColumns[0].label
                }
              }
              codes.push(x.code)
            } else {
              delete styleSet[x.code]
            }
          })
        } else {
          item.list.forEach(x => delete styleSet[x.code])
        }
      })
      //删除无效的字段
      props.forEach(x => {
        if (!codes.includes(x)) delete styleSet[x]
      })
      if (this.analysisType && this.analysisType.category === 'template' && this.analysisType.usage === 'Path') {
        settings.styleSet.enableOccupation = true
      }

      this.showAppear = _.cloneDeep(this.showAppear)
      this.settings = _.cloneDeep(settings)
    },
    setChange() {},
    setpropChange(item) {
      let filterset = item.filterSet
      const propset = item.propSet
      filterset.columns.forEach(x => {
        const prop = propset.props.find(p => p.fullAlias == x.fullAlias)
        if (prop) x.name = prop.title
      })
      this.settings = item
      this.$emit('set-change', item)
    },
    appearClick() {},
    setStyleChange(style) {
      if (style && style.code) {
        this.initStyleSet()
        if (style.code == 'allDimValues') {
          this.settings.preventReload = true
        }
      }
      this.$emit('set-change', this.settings)
    },
  },
}
</script>

<style lang="scss">
.chartset {
  .titles {
    margin: 5px 0 10px;
    h4 {
      font-size: 14px;
      line-height: 30px;
      margin-bottom: 5px;
      border-bottom: 1px solid #e8ecf6;
    }
    .el-input {
      margin: 5px 0;
    }
  }
  .chart-remarks {
    margin-bottom: 10px;
    h3 {
      margin-bottom: 5px;
    }
  }

  .appearSet {
    h4 {
      margin-bottom: 10px;
    }
    .el-tabs {
      &.norestabs {
        .el-tabs__header .el-tabs__nav .el-tabs__item {
          border-radius: 6px;
        }
      }
      .el-tabs__header {
      }
    }

    .appearstyle {
      margin-bottom: 10px;
      h4 {
        font-size: 14px;
        line-height: 30px;
        margin-bottom: 5px;
        border-bottom: 1px solid #e8ecf6;
      }
      ul {
        li {
          display: flex;
          line-height: 32px;
          > label {
            width: 78px;
            text-align: left;
            margin-right: 5px;
            font-size: 14px;
          }
          .label-r {
            flex: 1;
            &.label-r-input {
              display: flex;
              span {
                margin-right: 5px;
                margin-left: 4px;
              }
            }
            .el-slider {
              padding-right: 10px;
            }
            .el-radio-group {
              .el-radio {
                line-height: 32px;
                display: block;
                &:nth-child(even) {
                  margin-right: 0;
                }
              }
            }
            .el-select {
              width: 100%;
            }
            .fitLine {
              margin: 0 5px;
            }
            .el-textarea {
              padding-top: 4px;
            }
          }
        }
      }
    }
  }
}
</style>
