<template>
  <div class="custom home" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <save-card v-if="bookmarkres" :cardinfo="cardinfo" :bookmarkres="bookmarkres" :chartoption="chartOption"></save-card>
    <div class="search-main">
      <div class="searchref" ref="searchref" :key="searchkey">
        <Search
          v-if="(bookmarkId && chartOption.searchParam) || (hash && chartOption.searchParam && !bookmarkId) || (!bookmarkId && !hash)"
          ref="search"
          :basicinfors="basicinfors"
          :searchParam="chartOption.searchParam"
          @changeres="changeRes"
          @onNameChanged="onNameChanged"
        />
      </div>
      <div ref="chartbox">
        <chartbox
          v-if="chartOption.searchRes && chartOption.chartSetting"
          :chartoption="chartOption"
          :charttypedata="chartTypeOpt"
          @changeset="changeSet"
          @onLoaded="onChartLoaded"
          @changestatic="onChartChanged"
          @refresh="refreshFn"
          @upTenThousandLines="upTenThousandLines"
          analysisType="advance"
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
import BI_config from '@/utils/config'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
import Search from './Search'
import chartbox from '@/components/chartBox'
import saveCard from '@/components/saveCard'
import { getAdvanceSearch, getAdvanceSearch2, getBookmark, postBookmark, putBookmark } from '@/api/bi'
import common from '@/components/chartBox/common.js'

export default {
  data() {
    return {
      isInit: false,
      bookmarkres: null,
      cardinfo: {
        cardname: '聚合分析',
        category: 'advance',
      },
      loading: false,
      visible: false,
      searchkey: 0,
      chartkey: 0,
      content: '',
      chartHeight: '0',
      canAutoScroll: true,
      basicinfors: {
        nameCN: '',
        nameEN: '',
        content: '',
      },
      chartOption: {
        searchRes: null,
        searchParam: null,
        chartSetting: chartStyleSetInitList['table'],
      },
      chartTypeOpt: {
        //需要展示的图表类型
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [1, 4, 5, 7, 8, 9, 10, 11, 13, 14, 18, 23],
      },

      bookmarkId: this.$route.params.bookmarkId,
      hash: this.$route.hash,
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
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
    }),
  },
  created() {
    this.$trackView({ system: 'BI', module: '分析模型', pageName: this.$route.meta.name, path: this.$route.path })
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
    //初始化 判断是否有卡片id得到当前显示模板 和 判断链接是否有hash
    async init() {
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
        this.basicinfors.nameCN = que.settings.nameCN
        this.basicinfors.nameEN = que.settings.nameEN
        this.basicinfors.content = que.content
        que.settings.content = que.content
        this.chartOption.searchParam = que.parameter
        this.chartOption.chartSetting = que.settings
        this.searchkey++
      } else if (bookmarkId) {
        let bookresData = response.data
        que = JSON.parse(bookresData.definition)
        this.basicinfors.nameCN = bookresData.nameCN
        this.basicinfors.nameEN = bookresData.nameEN
        this.basicinfors.content = bookresData.content
        que.settings.content = bookresData.content

        this.chartOption.searchParam = que.parameter
        this.chartOption.chartSetting = que.settings
      }
    },

    refreshFn() {
      this.getsearch(false, true)
    },
    upTenThousandLines() {
      this.$refs['search'].contrastType = 'Current'
    },

    async getsearch(init, ignoreCache) {
      //自定义分析 先获取请求字段 再用请求字段每隔2s请求一次search接口 若有值停止请求
      //每隔2s再次请求的时候判断上次是否请求完成 若上次超过2s 等拿到结果再继续
      this.loading = true
      let coderes = ''
      try {
        coderes = await getAdvanceSearch({ ignoreCache }, this.chartOption.searchParam)
        await common.waitWeatherAndFestivalsRequest(this.chartOption.chartSetting.styleSet)
      } catch (e) {
        this.loading = false
        this.pushPath(this.chartOption.chartSetting, this.content)
      }
      if (coderes && coderes.code == '201') {
        let searchRes = ''
        try {
          searchRes = await getAdvanceSearch2(coderes.data.requestID)
        } catch (e) {
          this.loading = false
          this.pushPath(this.chartOption.chartSetting, this.content)
        }
        if (searchRes && searchRes.code == '202') {
          let searchtimes = 1
          this.recurrence(init, searchRes, coderes, searchtimes)
        } else if (searchRes.code == '200') {
          this.searchsuccess(init, searchRes)
          this.loading = false
        }
      } else if (coderes && coderes.code == '200') {
        this.searchsuccess(init, coderes)
        this.loading = false
      }
    },
    searchsuccess(init, searchRes) {
      this.chartOption.searchRes = searchRes.data
      if (init) {
        this.$commonJs.initFilter(this, this.chartOption)
      }
      this.pushPath(this.chartOption.chartSetting, this.content)
      this.initSetting(this.chartOption.chartSetting, searchRes.data)
      const cardinfos = {
        index: 1,
        cardkey: '1',
        parameter: this.chartOption.searchParam,
        settings: this.chartOption.chartSetting,
        result: searchRes.data,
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
          searchCode: 'advance',
          category: 'advance',
        },
      }
      this.chartOption.cardinfos = cardinfos

      this.chartHeight = this.$commonJs.initChartHeight(this, 'searchref')
      this.loading = false
      this.chartkey++
      this.isInit = true
    },
    async recurrence(init, searchRes, coderes, searchtimes) {
      if (searchtimes >= 90) {
        this.loading = false
        this.$alert(`查询超时`, '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      try {
        searchRes = await getAdvanceSearch2(coderes.data.requestID)
      } catch (e) {
        this.loading = false
      }
      if (searchRes && searchRes.code == '200') {
        this.searchsuccess(init, searchRes)
      } else if (searchRes && searchRes.code == '202') {
        setTimeout(() => {
          searchtimes++
          return this.recurrence(init, searchRes, coderes, searchtimes)
        }, 2000)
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
    initSetting(set, resdata) {
      this.chartTypeOpt.chartTypes = chartTypeData['allCharts'].filter(x => {
        return this.chartTypeOpt.chartTypeIcon.includes(x.iconindex)
      })
      this.$commonJs.initChartTypes(this, set, resdata, this.chartTypeOpt.chartTypes, this.chartOption, chartStyleSetInitList)
    },
    loopSearch() {},
    onChartChanged(settings) {
      this.basicinfors.nameCN = settings.nameCN
      this.basicinfors.nameEN = settings.nameEN
    },
    changeSet(item) {
      this.chartOption = item
      if (this.chartOption.searchParam.contrastType !== 'Current') {
        this.chartOption.chartSetting.styleSet.enableComparison = true
      }
      // this.$refs.search.searchClick()
      this.chartkey++
    },
    changeRes(exportSearch) {
      this.chartOption.searchParam = exportSearch.param
      this.getsearch(exportSearch.init)
    },
    onNameChanged(basicinfors) {
      this.chartOption.chartSetting.nameCN = basicinfors.nameCN
      this.chartOption.chartSetting.nameEN = basicinfors.nameEN
    },
  },
  mounted() {
    this.init()
    common.getWeatherAndFestivalData()
  },
}
</script>

<style lang="scss" scoped>
.custom {
}
.search-main {
  border-radius: 10px;
  width: 100%;
  padding: 66px 20px 0 20px;
}
</style>
