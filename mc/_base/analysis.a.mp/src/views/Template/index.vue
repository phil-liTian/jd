<template>
  <div class="home" :key="queryCode">
    <save-card v-if="bookmarkres" :cardinfo="cardinfo" :bookmarkres="bookmarkres" :chartoption="chartOption"></save-card>
    <div class="search-main">
      <div class="searchref" ref="tempsearchref" v-if="tempOpts.tempList.length > 0 && tempOpts.curTemp && isScatterdata" :key="searchkey">
        <Search
          ref="search"
          :basicinfors="basicinfors"
          :tempopts="tempOpts"
          :propParam="chartOption.searchParam"
          @changeres="changeres"
          @changetempid="changetempid"
          @onNameChanged="onNameChanged"
        />
      </div>
      <div ref="chartbox" v-if="system == 'bi'">
        <chartbox
          v-if="chartOption.searchRes && chartOption.chartSetting"
          :chartoption="chartOption"
          :charttypedata="chartTypeOpt"
          @changeset="changeSet"
          @onLoaded="onChartLoaded"
          @changestatic="onChartChanged"
          @refresh="refreshFn"
          @showMeasureNumber="onShowMeasureNumber"
          :analysisType="{ category: cardinfo.category, usage: tempOpts.curTemp.usage }"
          :key="chartkey"
          :style="{ height: chartHeight }"
          :chartheight="parseInt(chartHeight) - 20"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { postBookmark, putBookmark, getMallMap, getBookmark } from '@/api/bi'
import { getTemplate, getTemplateV3, getDisabledTemplate, templateSearch } from '@/api/templateApi'
import saveCard from '@/components/saveCard'
import { getScatterMetadata } from '@/api/attributeApi' //切换模板如果是分布 看vuex是否有分布元数据 若无则请求
import Search from './Search'
import common from '@/components/chartBox/common.js'
import chartbox from '@/components/chartBox'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
export default {
  data() {
    return {
      isInit: false,
      bookmarkres: null,
      cardinfo: {
        cardname: '模板分析',
        category: 'template',
      },
      visible: false,
      basicinfors: {
        nameCN: '',
        nameEN: '',
        content: '',
      },
      oldtempList: [],
      tempOpts: {
        tempList: [], //模板列表
        curTemp: null, //当前模板
      },
      chartOption: {
        searchRes: null,
        searchParam: null,
        canOfflineExport: false,
        chartSetting: chartStyleSetInitList['table'],
      },
      chartTypeOpt: {
        //需要展示的图表类型
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [],
      },

      chartHeight: '0',

      chartkey: 0,
      searchkey: 0,
      isScatterdata: true,

      canAutoScroll: true,

      queryCode: '',
      v3codes: ['funnel', 'retained', 'distribution', 'relation', 'path'],
    }
  },
  components: {
    Search,
    chartbox,
    saveCard,
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      closeLeft: state => state.closeLeft,
      scatterMeta: state => state.scatterMeta,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
      system: state => state.system,
    }),
  },
  watch: {
    '$route.query.code': function(newval, oldval) {
      // if (newval && !oldval) return
      setTimeout(() => {
        this.tempOpts.curTemp = null
        this.init()
      }, 50)
    },
  },
  async created() {
    this.init()
  },
  methods: {
    //初始化 判断是否有卡片id得到当前显示模板 和 判断链接是否有hash
    async init() {
      this.queryCode = this.$route.query.code
      this.$trackView({
        system: 'BI',
        module: '分析模型',
        pageName: this.$route.meta.name,
        path: this.$route.path,
      })
      await getTemplate().then(v => {
        this.oldtempList = v.data
        this.tempOpts.tempList = JSON.parse(JSON.stringify(this.oldtempList))
      })
      let bookmarkId = this.$route.params.bookmarkId
      let hash = this.$route.hash
      let que = ''
      let response = ''
      if (bookmarkId) {
        response = await getBookmark(bookmarkId)
        this.bookmarkres = response.data
        this.bookmarkres.definition = this.$commonJs.caseToggle(this.bookmarkres.definition)
      } else {
        this.bookmarkres = {}
      }
      if (hash) {
        que = this.$commonJs.getUrl(hash)
        this.chartOption.searchParam = que.parameter
        this.chartOption.chartSetting = que.settings
        this.chartOption.chartSetting.content = que.content
        this.basicinfors.nameCN = que.settings.nameCN
        this.basicinfors.nameEN = que.settings.nameEN
        this.basicinfors.content = que.content
        this.tempOpts.curTemp = this.tempOpts.tempList.find(x => {
          return this.chartOption.searchParam.code == x.code
        })
        if (!this.tempOpts.curTemp) {
          this.$alert('当前模板已删除或者不存在!', '提示', {
            confirmButtonText: '确定',
          })
          return
        }
        this.chartOption.canOfflineExport = this.tempOpts.curTemp.canOfflineExport
        this.getChartIcon()
        this.isHasMetadata('search')
      } else if (bookmarkId) {
        let bookresData = response.data
        this.basicinfors.nameCN = bookresData.nameCN
        this.basicinfors.nameEN = bookresData.nameEN
        this.basicinfors.content = bookresData.content

        que = JSON.parse(bookresData.definition)
        this.chartOption.searchParam = que.parameter
        this.chartOption.chartSetting = que.settings
        this.chartOption.chartSetting.content = bookresData.content

        this.tempOpts.curTemp = this.tempOpts.tempList.find(x => {
          return this.chartOption.searchParam.code == x.code
        })
        if (!this.tempOpts.curTemp) {
          this.$alert('当前模板已删除或者不存在!', '提示', {
            confirmButtonText: '确定',
          })
          return
        }
        this.chartOption.canOfflineExport = this.tempOpts.curTemp.canOfflineExport
        this.getChartIcon()
        this.isHasMetadata('search')
      } else {
        this.tempOpts.curTemp = this.queryCode ? this.tempOpts.tempList.find(x => x.code == this.queryCode) : this.tempOpts.tempList[0]
        if (this.tempOpts.curTemp.usage == 'Funnel') {
          this.chartOption.chartSetting = chartStyleSetInitList['table_more']
        }
        if (['Retention', 'Scatter'].includes(this.tempOpts.curTemp.usage)) {
          this.chartOption.chartSetting = chartStyleSetInitList['table_hotmap']
        }
        if (this.tempOpts.curTemp.usage == 'Path') {
          this.chartOption.chartSetting = chartStyleSetInitList['table_path']
        }
        this.chartOption.canOfflineExport = this.tempOpts.curTemp.canOfflineExport
        this.getChartIcon()
        this.isHasMetadata()
      }

      this.cardinfo.curTemp = this.tempOpts.curTemp
      if (this.tempOpts.curTemp && !this.queryCode && this.v3codes.includes(this.tempOpts.curTemp.code)) {
        this.$router.replace({
          path: this.$route.path + this.$route.hash,
          query: { ...this.$route.query, code: this.tempOpts.curTemp.code },
        })
      }
    },
    changetempid(id) {
      this.tempOpts.curTemp = this.tempOpts.tempList.find(x => {
        return x.id == id
      })

      this.cardinfo.curTemp = this.tempOpts.curTemp
      this.isHasMetadata()

      this.chartOption = {
        searchRes: null,
        searchParam: null,
        chartSetting: chartStyleSetInitList['table'],
      }
      this.basicinfors = {
        nameCN: '',
        nameEN: '',
        content: '',
      }
      if (this.tempOpts.curTemp.usage == 'Funnel') {
        this.chartOption.chartSetting = chartStyleSetInitList['table_more']
      }
      if (['Retention', 'Scatter'].includes(this.tempOpts.curTemp.usage)) {
        this.chartOption.chartSetting = chartStyleSetInitList['table_hotmap']
      }
      if (this.tempOpts.curTemp.usage == 'Path') {
        this.chartOption.chartSetting = chartStyleSetInitList['table_path']
      }
      this.getChartIcon()
      this.searchkey++
    },
    changeres(exportSearch) {
      this.chartOption.searchParam = exportSearch.params
      //如果分组不符合 行列转置
      const groupcomp = exportSearch.params.components.find(x => {
        return x.type === 'Group'
      })
      if (groupcomp && groupcomp.groups.length < 2 && this.chartOption.chartSetting.type === 'table') {
        if (this.chartOption.chartSetting.styleSet.enablePivot == 'part') {
          this.chartOption.chartSetting.styleSet.enablePivot = 'closed'
        }
      }
      this.getSearch(exportSearch.init)
    },
    onNameChanged(basicinfors) {
      this.chartOption.chartSetting.nameCN = basicinfors.nameCN
      this.chartOption.chartSetting.nameEN = basicinfors.nameEN
    },
    refreshFn(realtime) {
      if (realtime) {
        this.getSearch(false)
      } else {
        this.getSearch(false, true)
      }
    },
    onShowMeasureNumber(isshow) {
      this.chartOption.searchParam.isShowMeasureNumber = isshow
      this.getSearch(false)
    },
    getSearch(init, ignoreCache) {
      this.chartOption.chartSetting.nameCN = this.basicinfors.nameCN
      this.chartOption.chartSetting.nameEN = this.basicinfors.nameEN
      try {
        templateSearch({ ignoreCache }, this.chartOption.searchParam).then(async v => {
          await common.waitWeatherAndFestivalsRequest(this.chartOption.chartSetting.styleSet)
          this.$set(this.chartOption, 'searchRes', v.data)
          this.$commonJs.initFilter(this, this.chartOption)
          const cardinfos = {
            index: 1,
            cardkey: '1',
            parameter: this.chartOption.searchParam,
            settings: this.chartOption.chartSetting,
            result: v.data,
            hotmapdata: '',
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
              searchCode: 'template',
              category: 'template',
            },
          }
          this.chartOption.cardinfos = cardinfos

          if (init) {
            // this.$commonJs.initFilter(this, this.chartOption)
          }
          this.pushPath(this.chartOption.chartSetting, this.basicinfors.content)
          this.chartkey++
          this.initSetting(this.chartOption.chartSetting, v.data)
          this.chartHeight = this.$commonJs.initChartHeight(this, 'tempsearchref')
          setTimeout(() => {
            this.isInit = true
          }, 1000)
        })
      } catch (err) {
        this.pushPath(this.chartOption.chartSetting, this.basicinfors.content)
      }
    },
    pushPath(setting, content) {
      // let search = templatejs.getSearchParam(this.tempOpts.curTemp)
      let search = this.chartOption.searchParam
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
    getChartIcon() {
      let charts = this.tempOpts.curTemp.definition.charts
      this.chartTypeOpt.chartTypeIcon = charts.map(x => {
        let chart = chartTypeData['allCharts'].filter(y => {
          return y.type == x
        })
        return chart[0].iconindex
      })
      this.chartTypeOpt.chartTypes = chartTypeData['allCharts'].filter(x => {
        return charts.includes(x.type)
      })
    },
    initSetting(set, resdata) {
      if (!this.tempOpts.curTemp) return
      // this.chartTypeOpt.chartTypes = chartTypeData['behavior']
      //set: 设置, chartTypes:图表类型数据, chartOption:图表展示相关数据, chartStyleSetInitList：图表设置数据
      if (this.tempOpts.curTemp.usage === 'Path' && set.type === 'table') {
        set.type = 'table_path'
      }
      this.$commonJs.initChartTypes(
        this,
        set,
        resdata,
        this.chartTypeOpt.chartTypes,
        this.chartOption,
        chartStyleSetInitList,
        this.cardinfo.category,
        this.tempOpts.curTemp.usage
      )
    },
    changeSet(item) {
      this.chartOption = item
      this.chartkey++
    },
    onChartChanged(settings) {
      this.basicinfors.nameCN = settings.nameCN
      this.basicinfors.nameEN = settings.nameEN
    },
    onChartLoaded() {
      if (this.isInit) {
        if (!this.canAutoScroll) {
          this.canAutoScroll = true
          return
        }
        this.$refs.chartbox.scrollIntoView({ block: 'start', behavior: 'smooth' })
      }
    },
    async isHasMetadata(search) {
      //如果是分布 看是否有分布元数据
      if (this.tempOpts.curTemp.usage == 'Scatter') {
        this.isScatterdata = false
        if (!this.scatterMeta) {
          let scattermetares = await getScatterMetadata()
          this.isScatterdata = true
          this.$store.commit('setscatterMeta', scattermetares.data)
        } else {
          this.isScatterdata = true
        }
      }
      setTimeout(() => {
        if (search && this.isScatterdata) {
          // this.$refs.search.searchRequest('')
          this.$refs.search.setIsSearch()
        }
      }, 10)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.home {
  .search-main {
    border-radius: 10px;
    width: 100%;
    padding: 66px 20px 0 20px;
  }
  .searchref {
    min-width: 950px;
  }
}
</style>
