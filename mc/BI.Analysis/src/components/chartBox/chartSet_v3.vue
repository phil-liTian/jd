<template>
  <div class="chartset">
    <div class="chart-type">
      <h3>图表类型</h3>
      <ul>
        <li
          class="dis_flex_center"
          :class="{
            selected: settings.type == t.type && searchres,
            disabled: !t.disabled,
          }"
          v-for="(t, tidx) in chartTypes"
          :key="tidx"
          @click="changeType(t.type, t.disabled)"
          :title="t.text + '：' + t.tips"
          :style="{
            backgroundImage: `url(${require('@/assets/images/spirits/spirit' + mainColor + '.png')})`,
            backgroundSize: `112px 1498px`,
            backgroundPositionX: t.disabled ? 0 : '-63px',
            backgroundPositionY: -63 * (IconIndex[tidx] - 1) + 'px',
          }"
        ></li>
      </ul>
    </div>
    <div class="appearSet" :key="setkey" v-if="searchres">
      <h3>图表外观编辑</h3>
      <el-tabs
        v-model="activeAppear"
        type="card"
        @tab-click="appearClick"
        :class="{
          onetab:
            ['table', 'table_more', 'table_hotmap', 'table_path'].includes(settings.type) && !(settings.type !== 'table_more' && settings.type !== 'funnel'),
        }"
      >
        <el-tab-pane v-if="!['map3d'].includes(settings.type)" label="样式" name="style">
          <styleTemp
            :showAppear="showAppear"
            :styleSet.sync="settings.styleSet"
            :type="settings.type"
            :columns="searchres.columns"
            @setChange="setStyleChange"
          ></styleTemp>
        </el-tab-pane>
        <el-tab-pane v-if="!['table', 'table_more', 'table_hotmap', 'table_path', 'map3d'].includes(settings.type)" label="主题" name="theme">
          <div class="appeartheme">
            <div class="chartMainColor">
              <h4>主题皮肤</h4>
              <el-radio-group v-model="settings.themeSet['chartMainColor']" @change="changeTheme">
                <el-radio v-for="(r, ridx) in chartThemeSet.radios" :key="ridx" :label="r.label">{{ r.value }}</el-radio>
              </el-radio-group>
            </div>
            <div class="categoryColor">
              <h4>图表配色</h4>
              <div v-for="(t, tidx) in chartThemeSet.color" :key="tidx">
                <el-radio v-model="settings.themeSet['categoryColor']" :label="t.label" @change="setChange('')">{{ t.value }}</el-radio>
                <ul>
                  <li v-for="(col, cidx) in t.list" v-if="cidx < 10" :key="cidx" :style="{ background: col }"></li>
                </ul>
              </div>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import chartStyleSetList from './datajson/chartStyleData.js'
import chartStyleSetInitList from './datajson/chartStyleInit.js'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import jsondata from '@/jsondatas/staticdata.js'
import propTitle from '@/components/chartBox/chartSet/propTitle.vue'
import { styleTemp } from '@/components/chartBox/chartStyles'
import filterset from './filterset'
import _ from 'lodash'
export default {
  props: ['searchres', 'setdata', 'charttypedata', 'analysisType', 'chartoption'],
  data() {
    return {
      mainColor: '',
      chartMainColor: '',
      categoryColor: '',
      chartTypes: [],
      IconIndex: [],

      settings: null,
      searchparams: null,
      // curChartSet: '',
      showAppear: null,
      chartThemeSet: null,
      chartFilterSet: null,

      nameCN: '',
      activeAppear: 'style',
      allColor: jsondata.allColor,

      setkey: 0,
      propchange: 0,
      debounce: _.debounce(
        isname => {
          this.debouncesetchange(isname)
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
    }),
  },
  watch: {
    'basicInfo.project.mainColor': function() {
      this.mainColor = this.basicInfo.project.mainColor
      this.initTheme()
    },
  },
  components: {
    filterset,
    propTitle,
    styleTemp,
  },
  methods: {
    changeType(type, isdisabled) {
      if (isdisabled && type !== this.settings.type) {
        this.activeAppear = type === 'map3d' ? 'protitle' : 'style'
        let copyStyle = _.cloneDeep(chartStyleSetInitList[type])
        copyStyle.nameCN = this.settings.nameCN
        copyStyle.nameEN = this.settings.nameEN
        copyStyle.content = this.settings.content
        copyStyle.propGroupSet = this.settings.propGroupSet

        this.settings = _.cloneDeep(copyStyle)
        this.initChartSet()
        //深拷贝后 数据改变不能同步
        this.setkey++
      }
    },

    setStyleChange(style) {
      if (style && style.code) {
        this.initStyleSet()
        if (style.code == 'allDimValues') {
          this.settings.preventReload = true
        }
      }
      return this.debounce()
    },
    setChange(isname) {
      this.debounce(isname)
    },
    changeTheme() {
      this.initTheme()
    },
    appearClick() {},
    initTheme() {
      let mainColor = this.basicInfo.project.mainColor
      let chartMainColor = parseInt(this.settings.themeSet.chartMainColor)
      let curColor = ''
      if (chartMainColor == 0) {
        curColor = this.allColor['color' + mainColor]
      } else {
        curColor = this.allColor['color' + (chartMainColor - 1)]
      }

      this.chartThemeSet = {
        radios: [
          { label: '0', value: '跟随系统' },
          { label: '1', value: '沉稳蓝' },
          { label: '2', value: '活力橙' },
          { label: '3', value: '明亮青' },
          { label: '4', value: '浪漫红' },
          { label: '5', value: '梦幻紫' },
          { label: '6', value: '穹宇蓝' },
        ],
        color: [
          {
            label: '0',
            value: '使用分类色板',
            list: curColor[0],
          },
          {
            label: '1',
            value: '使用连续色板',
            list: curColor[1],
          },
        ],
      }
      this.debounce()
    },
    initStyleSet() {
      const settings = JSON.parse(JSON.stringify(this.settings))
      var { styleSet, type } = settings
      let measureColumns = this.searchres.columns.filter(x => x.usage == 'Measure' && !x.isHidden).map(x => ({ value: x.alias, label: x.title }))
      const groupColumns = this.searchres.columns.filter(x => x.usage == 'Group' && !x.isHidden).map(x => ({ value: x.alias, label: x.title }))
      if (this.analysisType && this.analysisType.usage === 'Retention') {
        measureColumns = measureColumns.filter(x => x.value !== 'total')
      }
      if (styleSet.subline == 'measureField') {
        let sublineField = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'sublineField')
        sublineField.select = measureColumns
        sublineField.defaultValue = measureColumns[0] && measureColumns[0].value
        if (!styleSet['sublineField']) styleSet['sublineField'] = sublineField.defaultValue
      }

      //表格
      if (type == 'table' || type == 'table_path') {
        let partprops = this.showAppear.flatMap(x => [...x.list]).find(x => x.code == 'partprops')
        partprops.selectMultiple = groupColumns
        partprops.defaultValue = [groupColumns && groupColumns[0] && groupColumns[0].value]
        if (!styleSet['partprops']) {
          styleSet['partprops'] = partprops.defaultValue
        } else {
          styleSet['partprops'] = styleSet['partprops'].filter(x => {
            return groupColumns.find(g => g.value === x)
          })
        }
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
      var codes = []
      var props = Object.keys(styleSet)
      this.showAppear.forEach(item => {
        if (item.enabled && (!item.dependency || item.dependency(styleSet, type))) {
          item.list.forEach((x, idx) => {
            if ((!x.dependency || x.dependency(styleSet, type)) && x.enabled) {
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
              if (['line', 'bar', 'bar_line'].includes(this.settings.type)) {
                if (x.code == 'yAxisTitle' && !x.label) {
                  styleSet[x.code] = styleSet[x.code] ? styleSet[x.code] : measureColumns[0] && measureColumns[0].label
                }
                if (x.code == 'xAxisTitle' && !x.label) {
                  styleSet[x.code] = groupColumns.length > 0 && groupColumns[0].label ? (styleSet[x.code] ? styleSet[x.code] : groupColumns[0].label) : ''
                }
              }
              if (['biaxial_graph'].includes(this.settings.type)) {
              }
              if (['scatter', 'bubble'].includes(this.settings.type)) {
                if (x.code == 'yAxisTitle' && !x.label) {
                  styleSet[x.code] = styleSet[x.code] ? styleSet[x.code] : measureColumns[1] && measureColumns[1].label
                }
                if (x.code == 'xAxisTitle' && !x.label) {
                  styleSet[x.code] = styleSet[x.code] ? styleSet[x.code] : measureColumns[0] && measureColumns[0].label
                }
              }
              if (x.code === 'numberunit' || x.code === 'unitName') {
                // const finditemidx = item.list.findIndex(it => it.code == x.code)
                // item.list.splice(finditemidx, 1)
                x.isv3filter = true
              } else {
                codes.push(x.code)
              }
            } else {
              delete styleSet[x.code]
            }
          })
        } else {
          item.list.forEach(x => delete styleSet[x.code])
        }
      })
      this.showAppear = this.showAppear.map(x => {
        x.list = x.list.filter(l => !l.isv3filter)
        return x
      })
      //删除无效的字段
      props.forEach(x => {
        if (!codes.includes(x)) delete styleSet[x]
      })
      if (this.analysisType && this.analysisType.category === 'template' && this.analysisType.usage === 'Path') {
        settings.styleSet.enableOccupation = true
      }

      this.showAppear = _.cloneDeep(this.showAppear)

      settings.analysisVersion = '3.0'
      this.settings = _.cloneDeep(settings)
    },
    initChartSet() {
      // 初始化获取当前类型的展示数据 和设置相关数据 集合成页面展示数据
      var { type } = this.settings
      // this.curChartSet = type + 'Temp'
      this.showAppear = _.cloneDeep(chartStyleSetList[type]) || []
      // 根据指标和分析维度 来设置选项是否禁用
      this.$commonJs.initSetTypes(this.searchres.columns, this.searchparams.paging, this.searchparams.contrastType, this.showAppear, this.analysisType, type)
      this.initStyleSet()
      this.initTheme()
    },
    debouncesetchange(isname) {
      const item = {
        setting: this.settings,
        isname: isname,
      }
      this.$emit('set-change', item)
    },
  },
  created() {
    this.mainColor = this.basicInfo.project.mainColor
    this.IconIndex = this.charttypedata.chartTypeIcon
    if (!this.searchres) {
      this.settings = _.cloneDeep(chartStyleSetInitList['table'])
      this.chartTypes = chartTypeData.allCharts.filter(x => {
        return this.charttypedata.chartTypeIcon.includes(x.iconindex)
      })
      return
    }
    this.chartTypes = this.charttypedata.chartTypes
    this.searchparams = this.setdata.searchParam
    this.settings = this.setdata.chartSetting
    this.activeAppear = this.settings.type === 'map3d' ? 'protitle' : 'style'
    this.initChartSet()
  },
  mounted() {},
}
</script>

<style lang="scss">
@import '@/assets/style/component/chartset.scss';
.appearSet {
  h3 {
    margin: 5px 0;
  }
}
</style>
