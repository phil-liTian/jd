<template>
  <div class="home">
    <save-card v-if="bookmarkres" :cardinfo="cardinfo" :bookmarkres="bookmarkres" :chartoption="chartOption"></save-card>
    <div class="search-main" v-if="basicInfo && bookmarkres && loadOK">
      <div class="search-main-l" ref="attrsearchref">
        <newSearch
          ref="search"
          :key="searchkey"
          analysistype="attribute"
          :chartoption="chartOption"
          :propSearchParam="searchParam"
          @event-change="eventchange"
          @changeres="changeRes"
          @changeset="newchangeset"
          @measure-change="item => measurechange('', item)"
        />
      </div>
      <div class="search-main-r" ref="chartbox">
        <chartbox
          class="chartpart_v3"
          v-if="basicInfo && bookmarkres"
          ref="chartboxref"
          :chartoption="chartOption"
          :charttypedata="chartTypeOpt"
          @onLoaded="onChartLoaded"
          @changeset="changeSet"
          @refresh="refreshFn"
          analysisType="attribute"
          :chartkey="chartkey"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getAttributeSearch } from '@/api/attributeApi'
import newSearch from '../Behavior/newSearch'
import chartbox from '@/componentsv3/chartBox'
import saveCard from '@/componentsv3/saveCard'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import { getBookmark, postBookmark, putBookmark } from '@/api/bi'
import searchJs from './searchjs'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'attribute',
  data() {
    var vm = this
    return {
      isInit: false,
      bookmarkres: null,
      cardinfo: {
        cardname: '主体分析',
        category: 'attribute',
      },
      content: '',
      metadata: [],
      chartkey: 0,
      bookmarkId: '',
      chartHeight: 0,
      searchParam: null,
      bookmarkname: '', //书签名称
      conditionTemp: [],
      chartOption: {
        searchRes: null,
        searchParam: null,
        chartSetting: { nameCN: '' },
      },
      chartTypeOpt: {
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [1, 4, 5, 6, 8, 9, 10, 11, 13, 14, 18, 19, 20, 23],
      },
      visible: false,
      canAutoScroll: true,

      //来源dashboardID
      // ai
      searchkey: 1,
      eventlist: [],

      loadOK: false,
    }
  },
  components: {
    newSearch,
    chartbox,
    saveCard,
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      closeLeft: state => state.closeLeft,
      attributeMeta: state => state.attributeMeta,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
      system: state => state.system,
    }),
  },
  watch: {},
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
      this.postSearch('init', null, isAI)
    },
    updataquery(param) {
      let chartParam = this.chartOption.searchParam
      if (chartParam) {
        // param.contrastType = chartParam.contrastType
        // param.timeRanges = chartParam.timeRanges
      }

      this.chartOption.searchParam = param
      this.chartkey++
    },
    refreshFn() {
      this.postSearch(false, true)
    },
    measurechange(isclear, measurelist) {
      if (measurelist && !measurelist.length) {
        isclear = 'clear'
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
    changeSet(item) {
      this.chartOption = item
      this.chartkey++
    },
    getBookmarkName() {
      let measur = this.conditionTemp[0]
      let item = this.metadata.find(x => x.code == measur.category)
      let name = item.name + '的'
      item.fixedMeasures = item.fixedMeasures || []
      let measure = item.fixedMeasures.concat(item.entities).find(x => x.code == measur.code)
      name += measure.name
      if (measur.aggregation) {
        name += '的' + measure.aggregations.find(x => x.code == measur.aggregation).name
      }
      this.bookmarkname = this.bookmarkname ? this.bookmarkname : name
    },

    async postSearch(init, ignoreCache) {
      let searchParam = JSON.parse(JSON.stringify(this.chartOption.searchParam))
      try {
        let res = await getAttributeSearch({ ignoreCache }, searchParam)
        this.initSetting(this.chartOption.chartSetting, res.data)
        this.$set(this.chartOption, 'searchRes', res.data)
        // this.$commonJs.initFilter(this, this.chartOption)
        searchJs.searchEndSetting(this, this.chartOption)

        const cardinfos = {
          index: 1,
          cardkey: '1',
          parameter: searchParam,
          settings: this.chartOption.chartSetting,
          result: res.data,
          hotmapdata: '',
          projectopts: {
            basicInfo: this.basicInfo,
            theme: this.basicInfo.project.theme,
            mainColor: this.basicInfo.project.mainColor,
            pageunit: this.basicInfo.project.axisUnit,
            contrastTrendColor: this.basicInfo.project.contrastTrendColor,
            projectMalls: this.projectMalls,
            weathers: this.weathers,
            festivals: this.festivals,
          },
          cardopts: {
            searchCode: 'attribute',
            category: 'attribute',
          },
        }
        this.chartOption.cardinfos = cardinfos

        if (init) {
          this.pushPath(searchParam, this.chartOption.chartSetting, this.content)
        }
        this.chartkey++
        this.chartHeight = this.$commonJs.initChartHeight(this, 'attrsearchref')

        this.setQue()
        setTimeout(() => {
          this.isInit = true
        }, 1000)
      } catch (err) {
        this.chartOption.searchRes = { columns: [], rows: [] }
        // this.$commonJs.initFilter(this, this.chartOption)
        this.pushPath(searchParam, this.chartOption.chartSetting, this.content)
        this.chartHeight = '400px'
      }
    },
    setQue() {
      let urlquery = {}
      urlquery.search = this.chartOption.searchParam
      urlquery.setting = this.chartOption.chartSetting
      urlquery.content = this.content
      this.$commonJs.setQue(this, urlquery)
      this.bookmarkname = ''
    },

    pushque(param, propGroupSet) {
      // 如果没有设置时
      let search = {
        ...param,
      }
      this.searchParam = search
      this.chartOption.searchParam = search
      let setting = JSON.parse(JSON.stringify(chartStyleSetInitList['table']))
      // this.getBookmarkName()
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
        return this.chartTypeOpt.chartTypeIcon.includes(x.iconindex)
      })
      //set: 设置, chartTypes:图表类型数据, chartOption:图表展示相关数据, chartStyleSetInitList：图表设置数据
      this.$commonJs.initChartTypes(this, set, resdata, this.chartTypeOpt.chartTypes, this.chartOption, chartStyleSetInitList)
    },
    initSearchParam() {
      let metadata = this.copy(this.metadata)
      let first = metadata[0]
      first.fixedMeasures = first.fixedMeasures || []
      let firstOptions = first.fixedMeasures.concat(first.entities)
      let measur = firstOptions[0]
      let showname = measur.name
      if (measur.aggregations && measur.aggregations.length > 0) {
        const findAgg = measur.aggregations[0]
        showname = measur.name + '的' + findAgg.name
      }
      let list = [
        {
          code: measur.code,
          showname,
          dataType: measur.dataType,
          category: measur.category,
          aggregation: measur.aggregations && measur.aggregations.length > 0 && measur.aggregations[0].code,
        },
      ]
      this.conditionTemp = list
      let measures = list.map(m => {
        return {
          code: m.code,
          dataType: m.dataType,
          category: m.category,
          aggregation: m.aggregation,
        }
      })
      // let measures = [
      //   {
      //     category: first.code,
      //     text: first.name,
      //     code: measur.aggregations && measur.aggregations.length > 0 ? [measur.code, measur.aggregations[0].code] : [measur.code],
      //     dataType: measur.dataType,
      //     aggregation: measur.aggregations,
      //   },
      // ]
      let parameter = {
        filter: null,
        category: first.code,
        measures: measures,
        groups: [],
        paging: null,
      }
      this.chartOption.searchParam = parameter
      let settings = chartStyleSetInitList['table']
      this.getBookmarkName()
      settings.nameCN = this.bookmarkname
      this.$set(this.chartOption, 'chartSetting', settings)
      this.pushPath(parameter, settings, this.content)
      this.bookmarkname = ''
    },
    async init() {
      this.metadata = this.attributeMeta
      this.bookmarkId = this.$route.params.bookmarkId
      let hash = this.$route.hash
      let que = ''
      let response = ''
      if (this.bookmarkId) {
        response = await getBookmark(this.bookmarkId)
        this.bookmarkres = response.data
        this.bookmarkres.definition = this.$commonJs.caseToggle(this.bookmarkres.definition)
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
        this.postSearch()
      } else if (this.bookmarkId) {
        if (response.data && response.data.category != 'attribute') {
          this.$message.error('卡片不存在！')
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
        this.postSearch()
      } else {
        // this.initSearchParam()
        // this.postSearch('init')
      }

      if (this.searchParam) {
        await metadataJs.ensureHasDetail({ code: this.searchParam.category }, { source: 'attribute' })
      }
      this.loadOK = true
    },
    newchangeset() {
      this.$refs['chartboxref'] && this.$refs['chartboxref'].setchange()
    },
    eventchange({ item, isinit }) {
      this.eventlist = item
      if (!item.length && !isinit) {
        this.measurechange('clear')
      }
    },
  },

  created() {
    // 如果是新版地址 是2.0 版本 跳转2.0搭建
    if (this.basicInfo.project.analysisVersion === '2.0' && this.$route.fullPath.includes('/analysis/v3/attribute')) {
      let path = `${BI_config.analysisProxy}/attribute/` + this.$route.params.projectID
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
    this.init()
  },
  mounted() {},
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
    padding: 0 20px 0 20px;
    .search-main-l {
      height: calc(100% - 10px);
      min-height: 500px;
      margin-top: 60px;
      flex-shrink: 0;
      width: 520px;
      border-radius: 10px 0 0 10px;
      background: #fff;
    }
    .search-main-r {
      border-radius: 0 10px 10px 0;
      width: calc(100% - 520px);
      height: calc(100% - 10px);
      margin-top: 60px;
      flex: 1;
      border-left: 1px solid #e8ecf6;
    }
  }
  .searchref {
    min-width: 950px;
  }
}
</style>
