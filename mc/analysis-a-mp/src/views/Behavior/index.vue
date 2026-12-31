<template>
  <div class="home" id="behaviorhome">
    <save-card v-if="bookmarkres" :cardinfo="cardinfo" :bookmarkres="bookmarkres" :chartoption="chartOption"></save-card>
    <div class="searchref" ref="searchref">
      <Search
        ref="search"
        v-if="indicator.length > 0 && searchParam"
        :searchOption="searchParam"
        @changeres="changeRes"
        @changeporp="changePorp"
        @namechangeporp="nameChangeporp"
      />
    </div>
    <div ref="chartbox" v-if="system == 'bi'">
      <chartbox
        v-if="
          chartOption.searchRes &&
            chartOption.chartSetting &&
            (chartOption.chartSetting.type != 'map' || (chartOption.chartSetting.type == 'map' && chartOption.cardinfos.hotmapdata))
        "
        :chartoption="chartOption"
        :charttypedata="chartTypeOpt"
        @changeset="changeSet"
        @changetype="changetype"
        @timechangeset="v => changeSet(v, 'timechange')"
        @onLoaded="onChartLoaded"
        @refresh="refreshFn"
        analysisType="behavior"
        :key="chartkey"
        :style="{ height: chartHeight }"
        :chartheight="parseInt(chartHeight) - 20"
      />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getSearch, getBookmark, getMallMap } from '@/api/bi'
import Search from './Search'
import chartbox from '@/components/chartBox'
import saveCard from '@/components/saveCard'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import common from '@/components/chartBox/common.js'
import searchJs from '@/views/v3/Behavior/searchjs'
import BI_config from '@/utils/config'

export default {
  name: 'home',
  components: {
    Search,
    chartbox,
    saveCard,
  },
  data() {
    return {
      isInit: false,
      bookmarkres: null,
      cardinfo: {
        cardname: '事件分析',
        category: 'behavior',
      },
      content: '',
      indicator: [],
      chartkey: 0,
      visible: false,
      searchParam: null,
      bookmarkname: '', //书签名称
      searchname: '',
      conditionTemp: [],

      chartOption: {
        searchRes: null,
        searchParam: null,
        chartSetting: null,
      },
      chartTypeOpt: {
        //需要展示的图表类型
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [1, 4, 5, 6, 7, 8, 9, 10, 11, 13, 14, 18, 19, 20, 23, 24],
      },
      chartHeight: '0',

      mapData: '',
      canAutoScroll: true,

      //来源dashboardID
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      closeLeft: state => state.closeLeft,
      behaviorMeta: state => state.behaviorMeta,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
      system: state => state.system,
    }),
  },
  methods: {
    onChartLoaded() {
      if (this.isInit) {
        if (!this.canAutoScroll) {
          this.canAutoScroll = true
          return
        }
        this.$refs.chartbox.scrollIntoView({ block: 'start', behavior: 'smooth' })
      }
    },
    //查询时 1，重新设置路由参数que,2，获取最新数据,3，根据最新条件得到图表类型展示
    changeRes(param) {
      this.searchParam = param
      this.chartOption.searchRes = ''
      this.chartOption.chartSetting.nameCN = this.bookmarkname ? this.bookmarkname : this.chartOption.chartSetting.nameCN
      const dategroup = param.groups.find(x => {
        return x.dataType === 'Date' && x.code === 'time'
      })
      this.searchParam.enableHistory = !this.searchParam.paging && dategroup && this.chartOption.chartSetting.styleSet.allDimValues

      //如果分组不符合 行列转置
      if (param.groups.length < 2 && this.chartOption.chartSetting.type === 'table') {
        if (this.chartOption.chartSetting.styleSet.enablePivot == 'part') {
          this.chartOption.chartSetting.styleSet.enablePivot = 'closed'
        }
      }

      this.updataquery(param)
      this.getSearch('init')
    },
    updataquery(param) {
      let chartParam = this.chartOption.searchParam
      param.contrastType = chartParam.contrastType
      param.timeRanges = chartParam.timeRanges
      // 同步设置指标/分组
      let chartSetting = this.chartOption.chartSetting
      if (chartSetting.propSet && chartSetting.propSet.groups) {
        chartSetting.propSet.groups = chartSetting.propSet.groups.filter((x, i) => {
          const findgroup = param.groups.find(g => {
            const oldgroup = chartParam.groups[i]
            return oldgroup && oldgroup.category == g.category && oldgroup.code == g.code && oldgroup.eventID == g.eventID
          })
          return findgroup
        })
      }

      this.chartOption.searchParam = param
      this.chartkey++
    },
    refreshFn(realtime) {
      if (realtime) {
        this.getSearch(false)
      } else {
        this.getSearch(false, true)
      }
    },

    async getSearch(init, ignoreCache) {
      let searchParam = JSON.parse(JSON.stringify(this.searchParam))
      // 判断是否符合热力图规则,
      const hotmapdata = await this.hotMap()
      searchParam.events.forEach(x => {
        x &&
          x.type !== 'Expression' &&
          x.measures.forEach(m => {
            if (m.target) {
              let aggs = m.aggregation.split('_target_')
              m.aggregation = aggs[0]
            }
          })
      })
      searchParam.events = searchParam.events.filter(x => x)
      try {
        let res = await getSearch({ ignoreCache }, searchParam)
        await common.waitWeatherAndFestivalsRequest(this.chartOption.chartSetting.styleSet)
        let v = res.data
        this.chartOption.searchRes = v
        this.$commonJs.initFilter(this, this.chartOption)

        const cardinfos = {
          index: 1,
          cardkey: '1',
          parameter: searchParam,
          settings: this.chartOption.chartSetting,
          result: v,
          hotmapdata,
          projectopts: {
            basicInfo: this.basicInfo,
            theme: 0,
            mainColor: this.basicInfo.project.mainColor,
            pageunit: this.basicInfo.project.axisUnit,
            contrastTrendColor: this.basicInfo.project.contrastTrendColor,
            projectMalls: this.projectMalls,
            weathers: this.weathers,
            festivals: this.festivals,
          },
          cardopts: {
            searchCode: 'behavior',
            category: 'behavior',
          },
        }
        this.chartOption.cardinfos = cardinfos

        if (init) {
          this.pushPath(searchParam, this.chartOption.chartSetting, this.content)
        }
        this.chartkey++
        this.initSetting(this.chartOption.chartSetting, v)
        this.chartHeight = this.$commonJs.initChartHeight(this, 'searchref')

        setTimeout(() => {
          this.isInit = true
        }, 1000)

        let urlquery = {}
        urlquery.search = searchParam
        urlquery.setting = this.chartOption.chartSetting
        urlquery.content = this.content
        this.$commonJs.setQue(this, urlquery)
        this.bookmarkname = ''
      } catch (err) {
        this.chartOption.searchRes = { columns: [], rows: [] }
        this.$commonJs.initFilter(this, this.chartOption)
        this.pushPath(searchParam, this.chartOption.chartSetting, this.content)
        this.chartHeight = '400px'
      }
    },
    async hotMap(type) {
      let mapData = ''
      let event = this.searchParam.events
      let group = this.searchParam.groups
      let filter = this.searchParam.filter
      if (this.chartOption.chartSetting.type == 'map' && group && group.length == 2 && filter && filter.conditions.length == 2) {
        let conditions = filter.conditions
        let mall = filter.conditions.find(x => {
          return x.code == '_mall_id' && x.operator == '=' && x.values.length == 1
        })
        let floor = filter.conditions.find(x => {
          return x.code == '_floor_id' && x.operator == '=' && x.values.length == 1
        })
        if (
          event.length == 1 &&
          group.length == 2 &&
          ['_shop_name', '_shop_id'].includes(group[0].code) &&
          ['_shop_name', '_shop_id'].includes(group[1].code) &&
          conditions.length == 2 &&
          filter.operator == 'and' &&
          mall &&
          floor
        ) {
          let p = {
            mallID: mall.values[0],
            floorID: floor.values[0],
          }
          await getMallMap(p).then(v => {
            mapData = v.data
          })
        } else {
          mapData = ''
        }
      } else {
        mapData = ''
      }
      return mapData
    },
    async changetype(item) {
      if (this.chartOption.chartSetting.type == 'map' && !this.chartOption.cardinfos.hotmapdata) {
        const hotmapdata = await this.hotMap('type')
        this.chartOption.cardinfos.hotmapdata = hotmapdata
      }
    },
    //时间和对比类型改变  调用点击查询方法
    changeSet(item, timechange) {
      this.chartOption = item
      if (this.chartOption.searchParam.contrastType !== 'Current') {
        this.chartOption.chartSetting.styleSet.enableComparison = true
      }
      if (timechange) {
        this.$refs.search.searchClick()
      }
      this.chartkey++
    },
    //事件指标改变时 得到最新的名称
    changePorp(item) {
      this.conditionTemp = item
      this.bookmarkname = ''
      setTimeout(() => {
        this.getBookmarkName()
      }, 2)

      this.Event.$emit('realtimeEvent', this.conditionTemp)
    },
    nameChangeporp(item) {
      this.conditionTemp = item
      this.bookmarkname = ''
      setTimeout(() => {
        this.getBookmarkName()
      }, 2)
    },
    getBookmarkName() {
      let meaname = ''
      this.conditionTemp.forEach(x => {
        if (x.type === 'Expression') return
        let name = x.name + '的'
        x.measures.map(m => {
          let measure = x.options.find(op => {
            if (m.code.includes('targetmeasure')) {
              return op.code == 'targetmeasure'
            } else {
              return op.code == m.code
            }
          })
          if (measure && measure.aggregations && measure.code.includes('targetmeasure')) {
            measure = measure.aggregations.find(agg => agg.code === m.aggregation)
          }

          let agg = null
          if (m.aggregation && measure) {
            agg = measure.aggregations.find(ag => ag.code === m.aggregation)
          }
          name += agg && measure ? measure.name + '的' + agg.name + ',' : measure ? measure.name + ',' : ''
        })
        meaname += name
      })
      meaname = meaname.substr(0, meaname.length - 1)
      this.bookmarkname = this.bookmarkname ? this.bookmarkname : meaname
    },
    pushque() {
      let conditionData = JSON.parse(JSON.stringify(this.indicator))
      let first = conditionData[0].events[0]
      let firstOptions = first.fixedMeasures
      let firstproperties = first.propertyGroups[0].properties
      firstOptions = first.fixedMeasures.length > 0 ? firstOptions.concat(firstproperties) : firstproperties
      let measur = firstOptions[0]
      let list = {
        id: first.id,
        name: first.name,
        measures: [
          {
            code: measur.code,
            showname: measur.aggregations && measur.aggregations.length > 0 ? measur.name + '的' + measur.aggregations[0].name : measur.name,
            dataType: measur.dataType,
            category: measur.category,
            aggregation: measur.aggregation,
          },
        ],
        options: firstOptions,
        propertyGroups: first.propertyGroups,
        popVisible: false,
      }
      this.conditionTemp.push(list)
      let measures = list.measures.map(m => {
        return {
          code: m.code,
          dataType: m.dataType,
          category: m.category,
          aggregation: m.aggregation,
        }
      })
      let events = [
        {
          id: list.id,
          measures: measures,
        },
      ]
      let search = {
        enableHistory: false,
        filter: null,
        contrastType: 'Current',
        events: events,
        groups: [],
        paging: null,
        timeRanges: [
          {
            mode: 'Relative',
            relative: {
              unit: 'Day',
              defines: [
                {
                  unitValue: '-14',
                },
              ],
            },
          },
        ],
      }
      this.searchParam = search
      this.chartOption.searchParam = search
      let setting = JSON.parse(JSON.stringify(chartStyleSetInitList['table']))
      this.getBookmarkName()
      setting.nameCN = this.bookmarkname
      this.$set(this.chartOption, 'chartSetting', setting)
      this.pushPath(search, setting, this.content)
      this.bookmarkname = ''
    },

    pushPath(search, setting, content) {
      let urlquery = {}
      urlquery.search = search
      urlquery.setting = setting
      urlquery.content = content
      urlquery['randomcode'] = Math.random()
      let que = this.$commonJs.setUrl(urlquery)
      let path = this.$route.path
      this.$router.replace({
        path: path + '#' + que,
        query: this.$route.query,
      })
    },
    initSetting(set, resdata) {
      this.chartTypeOpt.chartTypes = chartTypeData.allCharts.filter(x => {
        //如果是项目项目
        if (this.projectMalls && this.projectMalls.length > 1 && x.type === 'map3d') {
          const filter = { len: 1, limit: false, id: ['_mall_id'] }
          x.rule.filter = filter
        }
        return this.chartTypeOpt.chartTypeIcon.includes(x.iconindex)
      })

      //set: 设置, chartTypes:图表类型数据, chartOption:图表展示相关数据, chartStyleSetInitList：图表设置数据
      this.$commonJs.initChartTypes(this, set, resdata, this.chartTypeOpt.chartTypes, this.chartOption, chartStyleSetInitList)
      this.getBookmarkName()
    },
    async init() {
      let bookmarkId = this.$route.params.bookmarkId
      let hash = this.$route.hash
      let que = ''
      let response = ''
      if (bookmarkId) {
        response = await getBookmark(bookmarkId)
        this.bookmarkres = response.data
        this.bookmarkres.definition = this.$commonJs.caseToggle(this.bookmarkres.definition)
        this.$store.commit('setEnableRealtimeRefresh', this.bookmarkres.enableRealtimeRefresh)
      } else {
        this.bookmarkres = {}
      }
      if (hash) {
        que = this.$commonJs.getUrl(hash)
        if (que.setting.analysisVersion === '3.0') {
          que.setting = searchJs.newSetToOldSet(que)
          que.parameter = searchJs.newParamToOldParam(que)
        }
        this.content = que.content
        que.setting.content = this.content
        this.searchParam = que.search
        this.$set(this.chartOption, 'searchParam', que.search)
        this.$set(this.chartOption, 'chartSetting', que.setting)
        this.getSearch()
      } else if (bookmarkId) {
        if (response.data && response.data.category != 'behavior') {
          this.$message.error('事件分析不存在')
          return
        }
        que = JSON.parse(response.data.definition)
        if (que.settings.analysisVersion === '3.0') {
          que.settings = searchJs.newSetToOldSet(que)
          que.parameter = searchJs.newParamToOldParam(que)
        }
        this.content = response.data.content
        que.settings.content = this.content
        this.searchParam = que.parameter
        this.$set(this.chartOption, 'searchParam', que.parameter)
        this.$set(this.chartOption, 'chartSetting', que.settings)
        this.getSearch()
      } else {
        this.pushque()
        this.getSearch('init')
      }
    },
  },
  async created() {
    // 如果是事件分析v2地址，且搭建是v3新版 跳转到新版
    if (this.basicInfo.project.analysisVersion === '3.0' && this.$route.fullPath.includes('/v2/analysis/behavior')) {
      const analysisProxy = BI_config.analysisProxy
      let path = `${analysisProxy}/v3/behavior/` + this.$route.params.projectID
      if (this.$route.params.bookmarkId) {
        path += '/' + this.$route.params.bookmarkId
      }
      if (this.$route.hash) {
        path += this.$route.hash
      }
      this.$router.replace({
        path: path,
        query: this.$route.query,
      })
      return
    }
    if (this.basicInfo.project.analysisVersion === '3.0' && !this.$route.fullPath.includes('/v3')) {
      const analysisProxy = BI_config.analysisProxy
      let path = `${analysisProxy}/v3/behavior/` + this.$route.params.projectID
      if (this.$route.params.bookmarkId) {
        path += '/' + this.$route.params.bookmarkId
      }
      if (this.$route.hash) {
        path += this.$route.hash
      }
      this.$router.replace({
        path: path,
        query: this.$route.query,
      })
      return
    }
    this.$trackView({
      system: 'BI',
      module: '分析模型',
      pageName: this.$route.meta.name,
      path: this.$route.path,
    })
    this.indicator = this.behaviorMeta
    this.init()
    common.getWeatherAndFestivalData()
  },
  mounted() {},
}
</script>
<style lang="scss" scoped>
.home {
  .searchref {
    min-width: 950px;
  }
}
</style>
