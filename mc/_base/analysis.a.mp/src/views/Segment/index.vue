<template>
  <div class="home">
    <save-card v-if="bookmarkres" :cardinfo="cardinfo" :bookmarkres="bookmarkres" :chartoption="chartOption"></save-card>
    <div class="search-main">
      <div ref="segsearchref">
        <search
          v-if="metadata && isCompleted"
          :parameter="segment"
          :basicinfors.sync="basicinfors"
          @onSearch="onSearch"
          @onNameChanged="onNameChanged"
        ></search>
      </div>
      <div ref="chartbox" v-if="system == 'bi'">
        <chartbox
          v-if="chartOption.searchRes"
          :key="unique"
          analysisType="segment"
          :style="{ height: chartHeight }"
          :chartoption="chartOption"
          :charttypedata="chartTypeOpt"
          @onLoaded="onChartLoaded"
          @changestatic="onChartChanged"
          @refresh="refreshFn"
          :chartheight="parseInt(chartHeight) - 20"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import search from '@/views/Segment/search'
import chartbox from '@/components/chartBox'
import saveCard from '@/components/saveCard'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'

import { getBookmark, putBookmark, postBookmark, getSegmentSearch, getSegmentMetadata } from '@/api/bi'

export default {
  name: 'segment',
  components: { search, chartbox, saveCard },
  data() {
    return {
      isInit: false,
      metadata: null,
      bookmarkres: null,
      cardinfo: {
        cardname: '分群分析',
        category: 'segment',
      },
      id: null,
      unique: 0,
      segment: null,
      isCompleted: false,

      chartHeight: 0,
      uniqueID: '',
      basicinfors: {
        nameCN: '',
        nameEN: '',
        content: '',
      },
      chartOption: {
        searchRes: null,
        searchParam: {},
        // 默认为指标卡展示
        chartSetting: chartStyleSetInitList['card'],
      },
      chartTypeOpt: {
        // 需要展示的图表类型
        chartTypes: [],
        // 图标在精灵图序号
        chartTypeIcon: [1, 4, 14, 18, 23, 1],
      },
      visible: false,
      canAutoScroll: true,
    }
  },

  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      closeLeft: state => state.closeLeft,
      segmentMeta: state => state.segmentMeta,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
      system: state => state.system,
    }),
  },
  async created() {
    this.$trackView({
      system: 'BI',
      module: '分析模型',
      pageName: this.$route.meta.name,
      path: this.$route.path,
    })
    this.init()
    if (!this.segmentMeta) {
      let metadata = await getSegmentMetadata()
      this.$store.commit('setsegmentMeta', metadata.data)
      this.metadata = metadata.data
    } else {
      this.metadata = this.segmentMeta
    }
  },
  methods: {
    async init() {
      this.id = this.$route.params.bookmarkId
      let hash = this.$route.hash
      this.canAutoScroll = !this.id && !hash

      let response = ''
      if (this.id) {
        response = await getBookmark(this.id)
        this.bookmarkres = response.data
        this.bookmarkres.definition = this.$commonJs.caseToggle(this.bookmarkres.definition)
      } else {
        this.bookmarkres = {}
      }

      if (hash) {
        let bookmark = this.$commonJs.getUrl(hash)
        this.basicinfors.nameCN = bookmark.nameCN
        this.basicinfors.nameEN = bookmark.nameEN
        this.basicinfors.content = bookmark.content
        this.segment = bookmark.definition.parameter

        this.chartOption.chartSetting = bookmark.definition.settings
        this.chartOption.chartSetting.content = bookmark.content
        this.onSearch(this.segment)
        this.isCompleted = true
      } else if (this.id) {
        if (response.data && response.data.category != 'segment') {
          this.$message.error('分群分析不存在')
          return
        }
        let bookmark = response.data
        this.basicinfors.nameCN = bookmark.nameCN
        this.basicinfors.nameEN = bookmark.nameEN
        this.basicinfors.content = bookmark.content

        let definition = JSON.parse(response.data.definition)
        this.segment = definition.parameter
        this.chartOption.chartSetting = definition.settings
        this.chartOption.chartSetting.content = bookmark.content
        this.onSearch(this.segment)
        this.isCompleted = true
      } else {
        this.isCompleted = true
      }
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
    onNameChanged(basicinfors) {
      this.chartOption.chartSetting.nameCN = basicinfors.nameCN
      this.chartOption.chartSetting.nameEN = basicinfors.nameEN
    },

    refreshFn() {
      this.onSearch(this.segment, true)
    },
    refreshFn(realtime) {
      if (realtime) {
        this.onSearch(this.segment)
      } else {
        this.onSearch(this.segment, true)
      }
    },

    async onSearch(segment, ignoreCache) {
      this.chartOption.searchParam = segment
      // 新增 分群明细 查询
      this.chartOption.searchParam.enableDetailList = this.chartOption.chartSetting.type === 'table_segment'
      if (this.chartOption.searchParam.enableDetailList && this.chartOption.searchParam.category != 'user') {
        this.$message.error('只有分群对象为用户时才能查询分群用户明细')
        return
      }
      let res = await getSegmentSearch({ ignoreCache }, segment)
      let x = res.data
      this.uniqueID = x.uniqueID
      this.chartOption.searchRes = x
      this.segment = segment
      this.$commonJs.initFilter(this, this.chartOption)

      let cardinfos = {
        index: 1,
        cardkey: '1',
        parameter: segment,
        settings: this.chartOption.chartSetting,
        result: res.data,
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
          searchCode: 'segment',
          category: 'segment',
          uniqueID: this.uniqueID,
          segmentName: this.basicinfors.nameCN || this.basicinfors.nameEN,
        },
      }
      this.chartOption.cardinfos = cardinfos

      this.rectifyQue()
      this.rectifyChart()
      this.chartHeight = this.$commonJs.initChartHeight(this, 'segsearchref')
      setTimeout(() => {
        this.isInit = true
      }, 1000)
      this.unique++
    },
    goBack() {
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/bookmark/${this.$route.params.projectID}/segment`,
      })
      location.href = routes.href
    },

    makeBookmark() {
      let definition = {
        parameter: this.segment,
        settings: this.chartOption.chartSetting,
      }
      let bookmark = {
        actor: this.segment.category,
        nameCN: this.basicinfors.nameCN,
        nameEN: this.basicinfors.nameEN,
        content: this.basicinfors.content,
        category: 'segment',
        definition: definition,
      }
      return bookmark
    },
    rectifyQue() {
      let bookmark = this.makeBookmark()
      bookmark.uniqueID = this.uniqueID
      bookmark.segmentName = bookmark.nameCN || bookmark.nameEN
      let que = this.$commonJs.setUrl(bookmark)
      let path = this.$route.path
      if (this.$route.hash !== '#' + que) {
        this.$router.replace({
          path: path + '#' + que,
          query: this.$route.query,
        })
      }
    },
    rectifyChart() {
      this.chartTypeOpt.chartTypes = chartTypeData.allCharts.filter(x => {
        return this.chartTypeOpt.chartTypeIcon.includes(x.iconindex)
      })
      // 分群新增 分群明细 类型
      const table_segment = {
        type: 'table_segment',
        iconindex: 1,
        text: '分群明细',
        tips: '仅适用于分群分析模型，方便查询分群用户明细',
        rule: {
          prop: { len: 0, limit: false },
        },
      }
      this.chartTypeOpt.chartTypes.push(table_segment)

      //set: 设置, chartTypes:图表类型数据, chartOption:图表展示相关数据, chartStyleSetInitList：图表设置数据
      this.$commonJs.initChartTypes(
        this,
        this.chartOption.chartSetting,
        this.chartOption.searchRes,
        this.chartTypeOpt.chartTypes,
        this.chartOption,
        chartStyleSetInitList
      )
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.home {
  width: 100%;
  .search-main {
    border-radius: 10px;
    width: 100%;
    padding: 66px 20px 0 20px;
  }
  h2 {
    flex: 1;
  }
  .btns {
    span {
      cursor: pointer;
      color: #7b829e;
    }
    .el-button {
      margin-left: 15px;
      border-radius: 20px;
    }
  }
}
</style>
