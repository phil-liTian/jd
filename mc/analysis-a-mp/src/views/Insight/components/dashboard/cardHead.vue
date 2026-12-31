<template>
  <div class="cardHead">
    <h2 class="gridtitle">
      {{ chartItem.reqObj.title || chartItem.reqObj[0].displayTitle }}
    </h2>
    <div class="head-r">
      <el-select size="mini" v-model="chartType" @change="changeSelect">
        <el-option
          v-for="(item, index) in chartTypeOptions"
          :value="item.value"
          :label="item.label"
          :key="index"
          :disabled="item.value == 'else_chart'"
        ></el-option>
      </el-select>
      <el-button class="addbtn" type="text" size="small" @click="edit">编辑</el-button>
      <el-button class="addbtn" type="text" size="small" @click="del">删除</el-button>
    </div>

    <!-- 编辑 -->
    <el-drawer custom-class="drawer-insight" title="编辑" :visible.sync="drawer" :append-to-body="true" :with-header="false" size="90%" @close="loading = true">
      <div style="width: 100%;height: 100%;" v-loading="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
        <iframe v-if="drawer" id="iframeid" ref="iframeref" scrolling="no" :src="iframeUrl" @load="onIframeLoad"></iframe>
        <div class="footbtns">
          <el-button class="cancel" size="small" @click="drawer = false">取 消</el-button>
          <el-button type="primary" size="small" @click="submit">保 存</el-button>
        </div>
      </div>
    </el-drawer>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { selectChartTypes } from './staticData'

export default {
  name: 'cardHead',
  props: ['chartItem', 'cardIndex'],
  data() {
    return {
      chartTypeOptions: [],
      chartType: 'bar_horizontal',

      drawer: false,
      loading: true,
      iframeUrl: '',
      iframeWindow: null,
    }
  },
  components: {},
  watch: {},
  computed: {
    ...mapState({}),
  },
  async created() {
    this.init()
  },
  methods: {
    init() {
      this.chartTypeOptions = [
        {
          label: '表格',
          value: 'table',
          type: 'table',
          styleSet: selectChartTypes['table'],
        },
        {
          label: '柱图（横向）',
          value: 'bar_horizontal',
          type: 'bar',
          styleSet: selectChartTypes['bar_horizontal'],
        },
        {
          label: '柱图（竖向）',
          value: 'bar_vertical',
          type: 'bar',
          styleSet: selectChartTypes['bar_vertical'],
        },
        {
          label: '饼图',
          value: 'pie',
          type: 'pie',
          styleSet: selectChartTypes['pie'],
        },
        {
          label: '环图',
          value: 'pie_ring',
          type: 'pie',
          styleSet: selectChartTypes['pie_ring'],
        },
        {
          label: '其它',
          value: 'else_chart',
          type: 'else_chart',
        },
      ]

      const settings = (this.chartItem.cardinfos && this.chartItem.cardinfos.settings) || this.chartItem.settings || this.chartItem.reqObj.settings
      this.initChartType(settings)
    },
    initChartType(settings) {
      if (!settings) return
      if (settings.type == 'table') {
        this.chartType = 'table'
      } else if (settings.type == 'bar') {
        if (settings.styleSet.direction == 'vertical') {
          this.chartType = 'bar_vertical'
        }
        if (settings.styleSet.direction == 'horizontal') {
          this.chartType = 'bar_horizontal'
        }
      } else if (settings.type == 'pie') {
        this.chartType = 'pie'
        if (settings.styleSet.type == 'ring') {
          this.chartType = 'pie_ring'
        }
      } else {
        this.chartType = 'else_chart'
      }
    },
    changeSelect() {
      if (this.chartType == 'else_chart') return
      this.$emit('selectChange', this.chartType)
    },
    edit() {
      let urlquery = {}
      urlquery.content = this.chartItem.bookmark.content

      if (this.chartItem.searchCode == 'template') {
        urlquery.parameter = this.chartItem.bookmark.definition.parameter
        urlquery.settings = (this.chartItem.cardinfos && this.chartItem.cardinfos.settings) || this.chartItem.settings
        const que = this.$commonJs.setUrl(urlquery)

        const tempCode = this.chartItem.bookmark.definition.parameter.code
        this.iframeUrl = `${BI_config.analysisUrl}${BI_config.analysisProxy}/template/${this.$route.params.projectID}?code=${tempCode}&isiframe=true&cardIndex=${this.cardIndex}#${que}`
        // this.iframeUrl = `http://dev.mp-cdp-t.mallcoo.cn:80/a/console/analysis/template/${this.$route.params.projectID}?code=${tempCode}&isiframe=true&cardIndex=${this.cardIndex}#${que}`
      } else if (this.chartItem.searchCode == 'attribute') {
        urlquery.search = this.chartItem.bookmark.definition.parameter
        urlquery.setting = (this.chartItem.cardinfos && this.chartItem.cardinfos.settings) || this.chartItem.settings
        const que = this.$commonJs.setUrl(urlquery)

        const category = this.chartItem.bookmark.definition.parameter.category
        this.iframeUrl = `${BI_config.analysisUrl}${BI_config.analysisProxy}/v3/attribute/${this.$route.params.projectID}?actor=${category}&isiframe=true&cardIndex=${this.cardIndex}#${que}`
        // this.iframeUrl = `http://dev.mp-cdp-t.mallcoo.cn:80/a/console/analysis/v3/attribute/${this.$route.params.projectID}?actor=${category}&isiframe=true&cardIndex=${this.cardIndex}#${que}`
      }

      this.drawer = true
    },
    onIframeLoad(event) {
      // 当 iframe 加载完成后，保存它的 window 对象
      this.iframeWindow = document.getElementById('iframeid').contentWindow
      window.addEventListener('message', this.receiveMessage)
      this.loading = false
    },
    submit() {
      this.iframeWindow.getAnalysisIframeParam('iframe-parent')
    },
    // iframe 子页面保存后
    receiveMessage(event) {
      if (event && event.data && event.data.data && event.data.data.type == 'iframe-dispatch-analysis') {
        const { cardParam, cardIndex } = event.data.data.data
        if (cardParam) {
          this.drawer = false
          this.$emit('definitionChange', { cardIndex, cardParam })
          this.initChartType(cardParam.definition.settings)
        }
      }
    },
    del() {
      this.$emit('delChange')
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.cardHead {
  height: 32px;
  position: relative;
  .gridtitle {
    max-width: calc(100% - 200px);
    line-height: 32px;
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
  }
  .head-r {
    position: absolute;
    right: 0px;
    top: 1px;
    z-index: 99;
    .el-select {
      width: 115px;
    }
    .el-button {
      margin-left: 10px;
    }
  }
}
.drawer-insight {
  iframe {
    width: 100%;
    height: calc(100% - 60px);
  }
}
</style>
