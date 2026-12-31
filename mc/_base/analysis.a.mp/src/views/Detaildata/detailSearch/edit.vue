<template>
  <div class="page-content editDetail">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 0px)' : 'calc(100% - 0px)' }">
      <h2 v-text="!bookmarkId ? '新建明细数据' : '编辑明细数据'"></h2>
      <div class="btns dis_flex">
        <el-button type="primary" size="small" slot="reference" @click="save">保存</el-button>
      </div>
    </div>
    <div class="page-container">
      <SearchComp v-if="initMetadata" ref="searchref" :propparams="searchParam" @changeres="changeres" />
    </div>
    <div ref="chartbox">
      <chartbox
        :key="chartkey"
        ref="chartboxref"
        v-if="chartOption.searchRes"
        :chartoption="chartOption"
        :rowheight="chartHeight"
        @changeset="changeSet"
        @onLoaded="onChartLoaded"
        :style="{ height: chartHeight + 'px' }"
      />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import SearchComp from './SearchComp'
import chartbox from './chartbox.vue'
import { inquireList, detailjs } from './detaildata'
import BI_config from '@/utils/config'
import { getMetadata, getSegmentMetadata, getDetaildataSearch, postBookmark, putBookmark, getBookmark } from '@/api/bi'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'detailedit',
  data() {
    return {
      isInit: false,
      bookmarkId: null,
      canAutoScroll: true,
      initMetadata: false,
      chartkey: 0,
      chartOption: {
        searchRes: null,
        searchParam: null,
        chartSetting: null,
        chartResponse: null,
      },
      chartHeight: 0,
      searchParam: '',
      conditionTemp: [],

      // 是否明细备份
      backupID: '',

      visible: false,
      save: _.debounce(
        () => {
          this.savefun()
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },
  components: { SearchComp, chartbox },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      behaviorMeta: state => state.behaviorMeta,
      attributeMeta: state => state.attributeMeta,
    }),
  },
  async created() {
    this.backupID = this.$route.query.backupID || ''
    this.init()
  },
  methods: {
    async init() {
      if (!this.behaviorMeta) {
        let metadata = await getMetadata()
        this.$store.commit('setbehaviorMeta', metadata.data)
      }

      let hash = this.$route.hash
      this.bookmarkId = this.$route.params.bookmarkId
      let que = ''
      let response = ''
      // 是否编辑
      if (this.$route.params.projectID && this.bookmarkId) {
        const res = await getBookmark(this.bookmarkId)
        response = res.data
      }
      if (hash) {
        que = this.$commonJs.getUrl(hash)
        this.searchParam = que.search
        this.$set(this.chartOption, 'searchParam', que.search)
        this.$set(this.chartOption, 'chartSetting', que.settings)
        this.$set(this.chartOption, 'chartResponse', response)
        this.getSearch(this.searchParam)
      } else if (this.bookmarkId) {
        if (response && !['detaildata', 'databackup'].includes(response.category)) {
          this.$message.error('明细数据不存在')
          return
        }
        que = JSON.parse(response.definition)
        this.searchParam = que.parameter
        this.$set(this.chartOption, 'searchParam', que.parameter)
        this.$set(this.chartOption, 'chartSetting', que.settings)
        this.$set(this.chartOption, 'chartResponse', response)
        this.getSearch(this.searchParam)
      } else {
        const param = {
          code: 'user',
        }
        this.searchParam = await detailjs.initParam(this.attributeMeta, param)
        this.$set(this.chartOption, 'searchParam', this.searchParam)
        // this.getSearch(this.searchParam)
      }

      if (this.searchParam) {
        if (this.searchParam.events) {
          await Promise.all(
            this.searchParam.events.map(async x => {
              return await metadataJs.ensureHasDetail({ id: x.id }, { source: 'behavior' })
            })
          )
        }
        await Promise.all(
          this.attributeMeta.map(async x => {
            return await metadataJs.ensureHasDetail({ code: x.code }, { source: 'attribute' })
          })
        )
      }
      this.initMetadata = true
      this.$trackView({
        system: 'BI',
        module: '分析模型',
        pageName: this.bookmarkId ? '明细数据编辑' : '明细数据新建',
        path: this.$route.path,
      })
    },
    changeres(param) {
      this.searchParam = param
      this.chartOption.searchParam = param
      this.chartOption.searchRes = ''
      if (this.$refs['chartboxref']) {
        const settings = this.$refs['chartboxref'].exportParam()
        this.chartOption.chartSetting = settings
      }
      this.getSearch(this.searchParam)
    },
    changeSet(setting) {
      this.chartOption.chartSetting = setting
      this.chartkey++
    },
    async getSearch(searchParam) {
      try {
        let res = await getDetaildataSearch(_.cloneDeep(searchParam))
        let v = res.data
        this.chartOption.searchRes = v

        this.chartHeight = this.initChartHeight()
        setTimeout(() => {
          this.isInit = true
        }, 500)
        this.pushPath(searchParam, this.chartOption.chartSetting)
        this.bookmarkname = ''
        this.chartkey++
      } catch (err) {
        console.error(err)
        this.chartOption.searchRes = { columns: [], rows: [] }
        this.pushPath(searchParam, this.chartOption.chartSetting)
        this.chartHeight = 400
      }
    },
    pushPath(search, settings) {
      let urlquery = {}
      urlquery.search = search
      urlquery.settings = settings
      this.$commonJs.setQue(this, urlquery)
    },
    initChartHeight() {
      let chartHeight = 0
      let windowHeight = document.documentElement.clientHeight
      let h = windowHeight - 180
      if (h < 400) {
        h = 400
      }
      chartHeight = h
      return chartHeight
    },

    savebtn() {
      this.visible = true
    },
    cancel() {
      this.visible = false
    },
    savefun() {
      if (!this.chartOption.searchRes) {
        this.$alert(`未查询结果, 无法保存卡片`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      const settings = this.$refs['chartboxref'].exportParam()
      const searchParam = this.$refs['searchref'].exportParam()

      const definition = {
        parameter: searchParam,
        settings,
      }
      let param = {
        nameCN: settings.name,
        content: settings.content,
        category: 'detaildata',
        actor: searchParam.target,
        definition: definition,
      }
      if (!param.nameCN || param.nameCN == ' ') {
        this.$message.warning('请输入报表名称')
        return
      }

      let path = BI_config.analysisProxy + '/detaildata/' + this.$route.params.projectID
      if (this.backupID) {
        param.category = 'databackup'
        param.referenceID = Number(this.backupID)
        path = `${BI_config.analysisProxy}/backupList/${this.$route.params.projectID}/${this.backupID}`
      }
      if (this.bookmarkId) {
        param.id = this.bookmarkId
        putBookmark(param).then(v => {
          this.$router.push({
            path: path,
          })
        })
      } else {
        postBookmark(param).then(v => {
          this.$router.push({
            path: path,
          })
        })
      }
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
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.editDetail {
  position: relative;
}
.page-content {
  background: #fff;
  height: fit-content;
  width: calc(100% - 40px) !important;
  margin: 0 20px;
  position: relative;
  border-radius: 10px;
}
.home-top {
  position: absolute !important;
  border-radius: 10px 10px 0 0;
}
.page-container {
  padding: 20px;
  border-radius: 0 0 10px 10px;
}
</style>
