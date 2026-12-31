<template>
  <div class="page-content editDetail">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 30px)' : 'calc(100% - 30px)' }">
      <h2 v-text="chartOption.searchParam ? '编辑异步数据' : '新建异步数据'"></h2>
      <div class="btns dis_flex">
        <el-popover popper-class="save-popper" width="400" trigger="manual" placement="bottom-end" v-model="visible">
          <div class="popover-content">
            <el-input
              :rows="5"
              size="small"
              type="textarea"
              class="textarea"
              maxlength="300"
              placeholder="可输入备注信息，300字以内"
              v-model="content"
            ></el-input>
            <div class="popover-btns">
              <el-button size="mini" round @click="cancel">取消</el-button>
              <el-button size="mini" round @click="save" type="primary">确定</el-button>
            </div>
          </div>
          <el-button type="primary" size="small" slot="reference" @click="savebtn">保存</el-button>
        </el-popover>
      </div>
    </div>
    <div class="searchref">
      <SearchComp
        v-if="this.tempOpts.curTemp"
        :key="this.tempOpts.curTemp.id"
        ref="search"
        :basicinfors="basicinfors"
        :tempopts="tempOpts"
        :propParam="chartOption.searchParam"
        @changeres="changeres"
        @changetempid="changetempid"
        @onNameChanged="onNameChanged"
      />
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import SearchComp from './SearchComp'
import { inquireList, detailjs } from './detaildata'
import BI_config from '@/utils/config'
import { getSegmentMetadata, getDetaildataSearch, postBookmark, putBookmark, getBookmark } from '@/api/bi'
import { getOfflineTemplate } from '@/api/templateApi'

export default {
  name: 'asyncreport',
  data() {
    return {
      isInit: false,
      canAutoScroll: true,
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

      visible: false,
      basicinfors: {
        nameCN: '',
        content: '',
      },
      content: '',

      oldtempList: [],
      tempOpts: {
        tempList: [], //模板列表
        curTemp: null, //当前模板
      },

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
  components: { SearchComp },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      attributeMeta: state => state.attributeMeta,
      segmentMeta: state => state.segmentMeta,
    }),
  },
  async created() {
    await getOfflineTemplate().then(v => {
      this.oldtempList = v.data
      this.tempOpts.tempList = JSON.parse(JSON.stringify(this.oldtempList))
    })
    this.init()
  },
  methods: {
    async init() {
      let bookmarkId = this.$route.params.bookmarkId
      let hash = this.$route.hash
      let que = ''
      let response = ''
      // 是否编辑
      if (this.$route.params.projectID && bookmarkId) {
        const res = await getBookmark(bookmarkId)
        response = res.data
      }
      if (hash) {
        que = this.$commonJs.getUrl(hash)
        this.content = que.content
        this.searchParam = que.search
        this.basicinfors.nameCN = que.settings.nameCN
        this.$set(this.chartOption, 'searchParam', que.search)
        this.$set(this.chartOption, 'chartSetting', que.settings)
      } else if (bookmarkId) {
        if (response && response.category != 'asyncreport') {
          this.$message.error('异步数据不存在')
          return
        }
        que = JSON.parse(response.definition)
        this.content = response.content
        this.searchParam = que.parameter
        this.basicinfors.nameCN = que.settings.nameCN
        this.$set(this.chartOption, 'searchParam', que.parameter)
        this.$set(this.chartOption, 'chartSetting', que.settings)
        this.$set(this.chartOption, 'chartResponse', response)
        this.tempOpts.curTemp = this.tempOpts.tempList.find(x => x.code === que.parameter.code)
      } else {
        this.tempOpts.curTemp = this.tempOpts.tempList[0]
        this.$set(this.chartOption, 'chartSetting', {})
      }
      this.$trackView({
        system: 'BI',
        module: '分析模型',
        pageName: bookmarkId ? '异步数据编辑' : '异步数据新建',
        path: this.$route.path,
      })
    },
    changeres(param) {
      this.searchParam = param
      this.chartOption.searchParam = param
      this.chartOption.searchRes = ''
      this.chartOption.chartSetting = {}
    },
    changeSet(setting) {
      this.chartOption.chartSetting = setting
      this.chartkey++
    },
    pushPath(search, settings, content) {
      let urlquery = {}
      urlquery.search = search
      urlquery.settings = settings
      urlquery.content = content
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

    onNameChanged(basicinfors) {
      this.chartOption.chartSetting.nameCN = basicinfors.nameCN
    },
    changetempid(item) {
      this.tempOpts.curTemp = this.tempOpts.tempList.find(x => x.id === item)
    },
    savebtn() {
      this.visible = true
    },
    cancel() {
      this.visible = false
    },
    savefun() {
      let bookmarkId = this.$route.params.bookmarkId
      const settings = this.chartOption.chartSetting
      const searchParam = this.$refs['search'].getparams()

      const definition = {
        parameter: searchParam,
        settings,
      }
      let param = {
        nameCN: settings.nameCN,
        content: this.content,
        category: 'asyncreport',
        definition: definition,
        referenceID: this.tempOpts.curTemp.id,
      }
      if (!param.nameCN || param.nameCN == ' ') {
        this.$message.warning('请输入报表名称')
        return
      }
      if (bookmarkId) {
        param.id = bookmarkId
        putBookmark(param).then(v => {
          this.$router.push({
            path: BI_config.analysisProxy + '/offlinedata/' + this.$route.params.projectID,
          })
        })
      } else {
        postBookmark(param).then(v => {
          this.$router.push({
            path: BI_config.analysisProxy + '/offlinedata/' + this.$route.params.projectID,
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
}
</style>
