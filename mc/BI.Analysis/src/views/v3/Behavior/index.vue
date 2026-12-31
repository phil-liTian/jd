<template>
  <div class="home" id="behaviorhome">
    <save-card 
      v-if="bookmarkres" 
      :cardinfo="cardinfo" 
      :bookmarkres="bookmarkres" 
      :chartoption="chartOption"
      :charttypedata="chartTypeOpt"
      :setting="setting"
      @change-ai-set="handleChangeAISet"
    />
    <div class="search-main" v-if="basicInfo && bookmarkres">
      <div class="search-main-l" ref="searchref">
        <newSearch
          ref="search"
          :key="searchkey"
          analysistype="behavior"
          :chartoption="chartOption"
          :propSearchParam="searchParam"
          @changeres="changeRes"
          @changeset="newchangeset"
          @measure-change="item => measurechange('', item)"
          @event-change="eventchange"
        />
      </div>
      <div class="search-main-r" ref="chartbox">
        <chartbox
          v-if="basicInfo && bookmarkres"
          ref="chartboxref"
          class="chartpart_v3"
          :chartoption="chartOption"
          :charttypedata="chartTypeOpt"
          @changeset="changeSet"
          @updateSettingType="handleUpdateSettingType"
          @changetype="changetype"
          @timechangeset="v => changeSet(v, 'timechange')"
          @onLoaded="onChartLoaded"
          @refresh="refreshFn"
          analysisType="behavior"
          :chartkey="chartkey"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getSearch, getBookmark, getMallMap } from '@/api/bi'
import newSearch from './newSearch'
import chartbox from '@/componentsv3/chartBox'
import saveCard from '@/componentsv3/saveCard'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import common from '@/components/chartBox/common.js'
import searchJs from './searchjs'
import BI_config from '@/utils/config'
import { settings } from 'nprogress'

export default {
  name: 'home',
  components: {
    newSearch,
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
        chartSetting: { nameCN: '' },
      },
      chartTypeOpt: {
        //需要展示的图表类型
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [1, 4, 5, 6, 7, 8, 9, 10, 11, 13, 14, 15, 18, 19, 20, 22, 23, 24],
      },
      chartHeight: '0',

      mapData: '',
      canAutoScroll: true,

      //来源dashboardID
      // ai
      searchkey: 1,
      eventlist: [],
      setting: {}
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
    changeRes({ param, propGroupSet, isAI }) {
      this.searchParam = param
      this.chartOption.searchRes = ''
      const setting = this.chartOption.chartSetting
      if (this.chartOption.cardinfos && this.chartOption.cardinfos.result) {
        this.chartOption.cardinfos.result = ''
      }
      if (setting && !setting.nameCN) {
        this.bookmarkname = this.$refs.search.getBookmarkName()
        this.chartOption.chartSetting.nameCN = this.bookmarkname ? this.bookmarkname : setting.nameCN
      }
      const dategroup = param.groups.find(x => {
        return x.dataType === 'Date' && x.code === 'time'
      })
      this.searchParam.enableHistory = !this.searchParam.paging && dategroup && setting.styleSet && setting.styleSet.allDimValues

      //如果分组不符合 行列转置
      if (setting && param.groups.length < 2 && setting.type === 'table') {
        if (setting.styleSet && setting.styleSet.enablePivot == 'part') {
          this.chartOption.chartSetting.styleSet.enablePivot = 'closed'
        }
      }
      this.updataquery(param)
      if (!(setting && setting.styleSet)) {
        const pushpropGroupSet = propGroupSet || this.chartOption.chartSetting.propGroupSet || ''
        this.pushque(param, pushpropGroupSet)
      } else if (setting && !setting.nameCN) {
        this.bookmarkname = this.$refs.search.getBookmarkName()
        this.chartOption.chartSetting.nameCN = this.bookmarkname
        if (propGroupSet) {
          this.chartOption.chartSetting.propGroupSet = propGroupSet
        }
      }
      if (propGroupSet) {
        this.chartOption.chartSetting.propGroupSet = propGroupSet
      }
      this.getSearch('init', null, isAI)
    },
    updataquery(param) {
      let chartParam = this.chartOption.searchParam
      if (chartParam) {
        param.contrastType = chartParam.contrastType
        param.timeRanges = chartParam.timeRanges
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

    async getSearch(init, ignoreCache, isAI) {
      this.chartOption.chartSetting.analysisVersion = '3.0'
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
      const reportTime = this.$refs['chartboxref'].reportTime()
      const reportContrastType = this.$refs['chartboxref'].reportContrastType()
      if (isAI) {
        this.chartOption.searchParam.timeRanges = searchParam.timeRanges
        if (this.chartOption.searchParam && this.chartOption.searchParam.contrastType !== 'Current') {
          this.chartOption.chartSetting.styleSet.enableComparison = true
        }
      } else if (reportTime) {
        searchParam.timeRanges = reportTime
        this.chartOption.searchParam.timeRanges = reportTime
      }
      if (reportContrastType) {
        this.chartOption.searchParam.contrastType = reportContrastType
        if (reportContrastType == 'Current' && reportTime.length == 2) {
          searchParam.timeRanges = [reportTime[0]]
          this.chartOption.searchParam.timeRanges = [reportTime[0]]
        }
      }
      try {
        let res = await getSearch({ ignoreCache }, searchParam)
        await common.waitWeatherAndFestivalsRequest(this.chartOption.chartSetting.styleSet)
        let v = res.data
        this.chartOption.searchRes = v
        // this.$commonJs.initFilter(this, this.chartOption)
        searchJs.searchEndSetting(this, this.chartOption)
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
        this.initSetting(this.chartOption.chartSetting, v)
        this.chartHeight = this.$commonJs.initChartHeightv3(this, 'searchref')
        this.Event.$emit('support-chart')

        setTimeout(() => {
          this.isInit = true
        }, 1000)

        let urlquery = {}
        urlquery.search = searchParam
        urlquery.setting = this.chartOption.chartSetting
        urlquery.content = this.content
        this.$commonJs.setQue(this, urlquery)
        this.bookmarkname = ''
        this.chartkey++
      } catch (err) {
        console.error(err)
        this.chartOption.searchRes = { columns: [], rows: [] }
        // this.$commonJs.initFilter(this, this.chartOption)
        this.pushPath(searchParam, this.chartOption.chartSetting, this.content)
        this.chartHeight = '400px'
      }
    },
    async hotMap(type) {
      let mapData = ''
      let event = this.searchParam.events
      let group = this.searchParam.groups
      let filter = this.searchParam.filter
      let filters = this.searchParam.filter?.filters ?? []
      let conditions = filter?.conditions ?? []
      if (this.chartOption.chartSetting.analysisVersion == '3.0') {
        conditions = []
        filters.forEach(x => {
          conditions = conditions.concat(x.conditions)
        })
      }
      if (this.chartOption.chartSetting && this.chartOption.chartSetting.type == 'map' && group && group.length == 2 && filter && conditions.length == 2) {
        let mall = conditions.find(x => {
          return x.code == '_mall_id' && x.operator == '=' && x.values.length == 1
        })
        let floor = conditions.find(x => {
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
        this.chartkey++
      }
    },
    newchangeset() {
      // this.chartkey++
      this.$refs['chartboxref'] && this.$refs['chartboxref'].setchange()
    },
    eventchange({ item, isinit }) {
      this.eventlist = item
      if (!item.length && !isinit) {
        this.measurechange('clear')
      }
    },
    measurechange(isclear, measurelist) {
      if (measurelist && !measurelist.length) {
        this.measurechange('clear')
      }
      // 如果已经有标题且还未查询到结果 则不更新标题
      if (this.chartOption.chartSetting.nameCN && this.chartOption.searchParam && !this.chartOption.searchRes) {
        return
      }
      this.bookmarkname = this.$refs.search.getInitCardName()
      this.chartOption.chartSetting.nameCN = this.bookmarkname
      const findExpression = measurelist && measurelist.find(x => x.code == 'Expression')
      if (!(this.eventlist.length || findExpression) && (isclear || !this.bookmarkname)) {
        this.chartOption.cardinfos = null
        this.chartOption.searchParam = null
        this.chartOption.searchRes = null
        this.searchParam = null
        this.chartOption.chartSetting = { nameCN: '' }
        this.chartkey++
        this.searchkey++
        this.$refs.chartboxref.chartchangekey()
        this.chartTypeOpt.chartTypes = this.chartTypeOpt.chartTypes.map(x => {
          x.disabled = false
          return x
        })
      }
      if (measurelist && !measurelist.length && (isclear || !this.bookmarkname)) {
        this.chartOption.cardinfos = null
        this.chartOption.searchRes = null
        this.chartOption.chartSetting = { nameCN: '' }
        this.chartkey++
        this.$refs.chartboxref.chartchangekey()
        this.chartTypeOpt.chartTypes = this.chartTypeOpt.chartTypes.map(x => {
          x.disabled = false
          return x
        })
      }
      this.$refs.chartboxref.cardnamechange()
    },
    //时间和对比类型改变  调用点击查询方法
    changeSet(item, timechange) {
      this.chartOption = item
      if (this.chartOption.searchParam && this.chartOption.searchParam.contrastType !== 'Current') {
        this.chartOption.chartSetting.styleSet.enableComparison = true
      }
      if (timechange) {
        this.$refs.search.searchClick('', '', item)
      }
      this.chartkey++
    },
    // 设置ai设置
    handleUpdateSettingType(type) {
      this.setting = Object.assign(this.setting || {}, { type })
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
    pushque(param, propGroupSet) {
      // 如果没有设置时
      let search = {
        enableHistory: false,
        ...param,
      }
      this.searchParam = search
      this.chartOption.searchParam = search
      let setting = JSON.parse(JSON.stringify(chartStyleSetInitList['table']))
      if (propGroupSet) {
        setting.propGroupSet = propGroupSet
      }
      this.bookmarkname = this.$refs.search.getBookmarkName()
      setting.nameCN = this.bookmarkname
      setting.analysisVersion = '3.0'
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
        //如果是商场项目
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
        if (que.setting.analysisVersion !== '3.0') {
          que.setting = searchJs.oldSetToNewSet(que)
          que.parameter = searchJs.oldParamToNewParam(que)
        }
        this.content = que.content
        que.setting.content = this.content
        this.searchParam = que.search
        this.$set(this.chartOption, 'searchParam', que.search)
        this.$set(this.chartOption, 'chartSetting', que.setting)
        this.searchkey++
        this.getSearch()
      } else if (bookmarkId) {
        if (response.data && response.data.category != 'behavior') {
          this.$message.error('事件分析不存在')
          return
        }
        que = JSON.parse(response.data.definition)
        if (que.settings.analysisVersion !== '3.0') {
          que.settings = searchJs.oldSetToNewSet(que)
          que.parameter = searchJs.oldParamToNewParam(que)
        }
        this.content = response.data.content
        que.settings.content = this.content
        this.searchParam = que.parameter
        this.$set(this.chartOption, 'searchParam', que.parameter)
        this.$set(this.chartOption, 'chartSetting', que.settings)
        this.searchkey++
        this.getSearch()
      } else {
        // this.pushque()
        // this.getSearch('init')
      }
    },
    // ai
    aiparamChange(item) {
      // 获取ai 返回定义，重新渲染查询组件
      this.searchParam = item
      this.$set(this.chartOption, 'searchParam', item)
      this.$set(this.chartOption, 'searchRes', null)

      let setting = JSON.parse(JSON.stringify(chartStyleSetInitList['table']))
      setting.nameCN = 'AI卡片名称正在生成中...'
      this.$set(this.chartOption, 'chartSetting', setting)
      this.$refs['chartboxref'].changeTitle()
      this.searchkey++
      setTimeout(() => {
        this.$refs.search.searchClick(item, 'ai')
      }, 20)
    },

    handleChangeAISet(type) {
      this.$refs['chartboxref']?.changeAIset(type)
      setTimeout(() => {
        this.setting = this.$refs.chartboxref.setting
      }, 600);
    }
  },
  async created() {
    // 如果是新版地址 是2.0 版本 跳转2.0搭建
    if (this.basicInfo.project.analysisVersion === '2.0' && this.$route.fullPath.includes('/analysis/v3/behavior')) {
      let path = `${BI_config.analysisProxy}/behavior/` + this.$route.params.projectID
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
  mounted() {
    // 注册接收 AI 获取定义方法，执行后页面渲染AI返回的数据
    this.Event.$on('change-AIparam', item => {
      this.aiparamChange(item)
    })
    setTimeout(() => {
      this.setting = this.$refs.chartboxref.setting
    }, 1000);
  },
  destroyed() {
    this.Event.$off('change-AIparam')
  },
}
</script>
<style lang="scss" scoped>
.home {
  height: 100%;
  min-height: 750px;
  .search-main {
    width: 100%;
    display: flex;
    height: calc(100% - 60px);
    .search-main-l {
      height: calc(100% - 10px);
      min-height: 500px;
      margin-top: 60px;
      flex-shrink: 0;
      width: 520px;
      background: #fff;
    }
    .search-main-r {
      width: calc(100% - 520px);
      height: calc(100% - 10px);
      margin-top: 60px;
      flex: 1;
      border-left: 1px solid #ebeef5;
    }
  }
  .searchref {
    min-width: 950px;
  }
}
</style>
