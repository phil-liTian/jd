<template>
  <div class="attribute">
    <save-card v-if="bookmarkres" :cardinfo="cardinfo" :bookmarkres="bookmarkres" :chartoption="chartOption"></save-card>
    <div ref="attrsearchref">
      <search
        v-if="metadata.length > 0 && chartOption.searchParam"
        :searchOption="chartOption.searchParam"
        @changeporp="changeporp"
        @event-change="eventChange"
        @searchFn="searchCallbackfn"
      />
    </div>
    <div ref="chartbox" v-if="system == 'bi'">
      <chartbox
        v-if="chartOption.searchRes && chartOption.chartSetting"
        :chartoption="chartOption"
        :charttypedata="chartTypeOpt"
        @onLoaded="onChartLoaded"
        @changeset="changeSet"
        @refresh="refreshFn"
        analysisType="attribute"
        :key="chartkey"
        :style="{ height: chartHeight }"
        :chartheight="parseInt(chartHeight) - 20"
      />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import { getAttributeSearch } from '@/api/attributeApi'
import search from './Search'
import chartbox from '@/components/chartBox'
import saveCard from '@/components/saveCard'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import { getBookmark, postBookmark, putBookmark } from '@/api/bi'
import searchJs from '@/views/v3/Attribute/searchjs'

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
      bookmarkname: '', //书签名称
      conditionTemp: [],
      chartOption: {
        searchRes: null,
        searchParam: null,
        chartSetting: null,
      },
      chartTypeOpt: {
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [1, 4, 5, 6, 8, 9, 10, 11, 13, 14, 18, 19, 20, 23],
      },
      visible: false,
      canAutoScroll: true,
    }
  },
  components: {
    search,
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
    searchCallbackfn(param) {
      this.chartOption.searchParam = JSON.parse(JSON.stringify(param))
      this.chartOption.chartSetting.nameCN = this.bookmarkname ? this.bookmarkname : this.chartOption.chartSetting.nameCN
      //如果分组不符合 行列转置
      if (param.groups.length < 2 && this.chartOption.chartSetting.type === 'table') {
        if (this.chartOption.chartSetting.styleSet.enablePivot == 'part') {
          this.chartOption.chartSetting.styleSet.enablePivot = 'closed'
        }
      }
      this.postSearch()
    },
    refreshFn() {
      this.postSearch(false, true)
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
        this.$commonJs.initFilter(this, this.chartOption)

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
        this.$commonJs.initFilter(this, this.chartOption)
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
    initSetting(set, resdata) {
      this.chartTypeOpt.chartTypes = chartTypeData.allCharts.filter(x => {
        return this.chartTypeOpt.chartTypeIcon.includes(x.iconindex)
      })
      //set: 设置, chartTypes:图表类型数据, chartOption:图表展示相关数据, chartStyleSetInitList：图表设置数据
      this.$commonJs.initChartTypes(this, set, resdata, this.chartTypeOpt.chartTypes, this.chartOption, chartStyleSetInitList)
    },
    initSearchParam() {
      let metadata = this.copy(this.metadata)
      let first = ''
      if (this.$route.query.actor && !this.$route.hash) {
        first = metadata.find(x => x.code == this.$route.query.actor)
      }
      if (!first) {
        first = metadata[0]
      }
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
        if (que.setting.analysisVersion === '3.0') {
          que.setting = searchJs.newSetToOldSet(que)
          que.parameter = searchJs.newParamToOldParam(que)
        }
        this.content = que.content
        que.setting.content = this.content
        this.$set(this.chartOption, 'searchParam', que.search)
        this.$set(this.chartOption, 'chartSetting', que.setting)
        this.postSearch()
      } else if (this.bookmarkId) {
        if (response.data && response.data.category != 'attribute') {
          this.$message.error('卡片不存在！')
          return
        }
        que = JSON.parse(response.data.definition)
        if (que.settings.analysisVersion === '3.0') {
          que.settings = searchJs.newSetToOldSet(que)
          que.parameter = searchJs.newParamToOldParam(que)
        }
        this.content = response.data.content
        que.settings.content = this.content
        this.$set(this.chartOption, 'searchParam', que.parameter)
        this.$set(this.chartOption, 'chartSetting', que.settings)
        this.postSearch()
      } else {
        this.initSearchParam()
        this.postSearch('init')
      }
    },
    changeporp(item) {
      this.conditionTemp = item
      setTimeout(() => {
        this.getBookmarkName()
      }, 2)
    },
    eventChange(item) {
      this.conditionTemp = item
      this.bookmarkname = ''
      setTimeout(() => {
        this.getBookmarkName()
      }, 50)
    },

    pushPath(search, setting, content) {
      let urlquery = {}
      urlquery.parameter = search
      urlquery.settings = setting
      urlquery.content = content
      urlquery['randomcode'] = Math.random()
      let que = this.$commonJs.setUrl(urlquery)
      let path = this.$route.path

      this.$router.replace({
        path: path + '#' + que,
        query: this.$route.query,
      })
    },
  },
  created() {
    // 如果是事件分析v2地址，且搭建是v3新版 跳转到新版
    if (this.basicInfo.project.analysisVersion === '3.0' && this.$route.fullPath.includes('/v2/analysis/attribute')) {
      const analysisProxy = BI_config.analysisProxy
      let path = `${analysisProxy}/v3/attribute/` + this.$route.params.projectID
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
      let path = `${analysisProxy}/v3/attribute/` + this.$route.params.projectID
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
    this.$trackView({ system: 'BI', module: '分析模型', pageName: this.$route.meta.name, path: this.$route.path })
    this.init()
  },
  mounted() {},
}
</script>
<style lang="scss" scoped>
.attribute {
  width: 100%;
}
</style>
