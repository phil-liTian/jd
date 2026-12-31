<template>
  <div class="single-grid-list" ref="singleElement" v-if="gridData.length > 0">
    <grid-layout
      :layout.sync="gridData"
      :responsive="false"
      :col-num="12"
      :row-height="40"
      :is-draggable="true"
      :is-resizable="true"
      :vertical-compact="true"
      :margin="[15, 15]"
      :use-css-transforms="true"
      @layout-created="layoutCreatedEvent"
      @layout-updated="layoutUpdatedEvent"
      @layout-ready="layoutReadyEvent"
    >
      <grid-item
        v-for="(item, i) in gridData"
        v-loading="chartData[i].loading"
        :element-loading-spinner="'cardloading loading' + basicInfo.project.mainColor"
        element-loading-background="rgba(0, 0, 0, 0)"
        :x="item.x"
        :y="item.y"
        :w="item.w"
        :h="item.h"
        :i="item.i"
        :key="item.key"
        @resize="resizeEvent"
        @resized="resizedEvent"
        @moved="movedEvent"
        drag-allow-from=".gridtitle"
        drag-ignore-from=".charts-box"
        :class="{ full: fullchartidx == item.i }"
      >
        <div class="grid-item-box">
          <cardHead
            :chartItem="chartData[i]"
            :cardIndex="i"
            @selectChange="v => selectChange(v, i)"
            @definitionChange="v => definitionChange(v, i)"
            @delChange="delChange(i)"
          />
          <div
            class="charts-box"
            v-if="chartData[i]"
            :style="{
              height: fullchartidx == item.i ? 'calc(100% - 70px)' : chartData[i].timeRange ? 'calc(100% - 65px)' : 'calc(100% - 40px)',
            }"
          >
            <template v-if="chartData[i].option && chartData[i].option.noData">
              <div
                class="nodata dis_flex_center"
                :style="{
                  height: chartData[i].prefilter ? 'calc(100% - 20px)' : '100%',
                }"
              >
                <div>
                  <img src="~@/assets/images/nodata-bg.png" alt />
                  <span>暂无数据</span>
                </div>
              </div>
            </template>
            <template v-else-if="chartData[i] && chartData[i].option">
              <template v-if="chartData[i].cardinfos && gridready">
                <vue-bi-echarts
                  :ref="'chart' + item.i"
                  :key="chartData[i].cardinfos.cardkey"
                  :cardinfos="initcardinfo(item.i, chartData[i].cardinfos)"
                  :cardposition="item"
                  :rowheight="fullchartidx == item.i ? 0 : chartData[i].timeRange ? item.h * 40 + (item.h - 1) * 15 - 91 : item.h * 40 + (item.h - 1) * 15 - 68"
                  :style="{
                    height:
                      fullchartidx == item.i || !['table', 'table_hotmap', 'table_path'].includes(chartData[i].reqObj.mode)
                        ? chartData[i].prefilter
                          ? 'calc(100% - 20px) !important'
                          : '100%'
                        : chartData[i].option && chartData[i].option.opts && chartData[i].option.opts.enablePivot == 'full'
                        ? 'calc(100% - 100px)'
                        : (chartData[i].timeRange
                            ? chartData[i].prefilter
                              ? item.h * 40 + (item.h - 1) * 15 - 111
                              : item.h * 40 + (item.h - 1) * 15 - 91
                            : chartData[i].prefilter
                            ? item.h * 40 + (item.h - 1) * 15 - 88
                            : item.h * 40 + (item.h - 1) * 15 - 68) + 'px',
                  }"
                  :dontclickable="true"
                  @changesort="td => changesort(td, item.i)"
                ></vue-bi-echarts>
              </template>
            </template>
          </div>
        </div>
      </grid-item>
    </grid-layout>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import VueGridLayout from '@/script/npmjs/vue-grid-layout.common.js'
import staticdata from '@/jsondatas/staticdata.js'
import { selectChartTypes } from './staticData'
import dashbdjs from './dashboard.js'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'
import cardHead from './cardHead.vue'

export default {
  props: ['selectionDetail', 'enableTGI'],
  data() {
    return {
      cardsRenderComplete: false,
      gridready: false,
      gridData: [],
      copygridData: [],
      chartData: [],
      copyChartData: [],

      fullchartidx: -1,
      singleWidth: 0,
    }
  },
  components: {
    GridLayout: VueGridLayout.GridLayout,
    GridItem: VueGridLayout.GridItem,
    cardHead,
  },
  watch: {
    enableTGI: function() {
      this.updateChart()
    },
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      projectMalls: state => state.projectMalls,
    }),
  },
  async created() {
    this.init()
  },
  methods: {
    init() {},
    clearCard() {
      this.chartData = []
      this.copyChartData = []
      this.gridData = []
      this.copygridData = []
    },

    addCard({ item, type }) {
      // 添加左或右
      const filterLeft = this.gridData.filter(x => x.x == 0)
      const filterRight = this.gridData.filter(x => x.x != 0)
      let definition = item.definition
      // const randomkey = Date.now() + Math.floor(Math.random() * 10000)
      const idx = this.gridData.length
      const findMaxY = this.gridData.reduce((maxItem, x) => {
        return !maxItem || x.y > maxItem.y ? x : maxItem
      }, null)
      let pos = item.position
        ? {
            x: item.position.x,
            y: item.position.y,
            w: item.position.row || 6,
            h: item.position.col || 6,
            i: idx,
          }
        : {
            x: filterLeft.length > filterRight.length ? 6 : 0,
            y: findMaxY ? findMaxY.y + findMaxY.h : 4,
            w: 6,
            h: 6,
            i: idx,
          }
      this.gridData.push(pos)
      dashbdjs.addChartData({
        _this: this,
        el: item,
        idx,
        enableTGI: this.enableTGI,
      })
      setTimeout(() => {
        this.copyChartData.push(pos)
      }, 10)
    },

    layoutCreatedEvent() {},
    layoutReadyEvent() {
      this.gridready = true

      // 订阅 截图功能 需要知道页面渲染完成, 目前方案是所有卡片加载完成后 页面新增一个标签 让服务端渲染是判断是否渲染完成
      // 判断卡片加载完成是 卡片的 loading 字段修改的时候
      const _this = this
      let time = 1
      let loop = setInterval(loopfunc, 1000)
      function loopfunc() {
        const findLoading = _this.chartData.find(x => x.loading)
        if (!findLoading || time == 180) {
          clearInterval(loop)
          _this.cardsRenderComplete = true
        } else {
          time++
        }
      }
    },
    layoutUpdatedEvent(newLayout) {
      const _this = this
      let newgrid = newLayout.map((x, idx) => {
        return {
          dashboardID: this.$route.hash.replace('#/', '').split('?')[0],
          bookmarkID: x.id,
          row: x.y,
          col: x.x,
          x: x.w,
          y: x.h,
        }
      })
      try {
        updateBookmarkPosition(newgrid).then(
          v => {
            this.gridData.map((x, i) => {
              this.$set(this.gridData, i, x)
            })
            this.copygridData = JSON.parse(JSON.stringify(this.gridData))
          },
          e => {
            _.cloneDeep(_this.copygridData).forEach((x, i) => {
              _this.$set(_this.gridData, i, x)
              setTimeout(() => {
                if (_this.chartData[i].version !== '2.0') {
                  _this.debouncefuc(i)
                }
              }, 10)
            })
          }
        )
      } catch (error) {
        _.cloneDeep(_this.copygridData).forEach((x, i) => {
          _this.$set(_this.gridData, i, x)
          setTimeout(() => {
            if (_this.chartData[i].version !== '2.0') {
              _this.debouncefuc(i)
            }
          }, 10)
        })
      }
    },
    resizeEvent() {},
    resizedEvent() {},
    movedEvent() {},
    initcardinfo(idx, cardinfo) {
      const bookmark = this.chartData[idx] && this.chartData[idx].bookmark
      if (bookmark) {
        cardinfo.name = bookmark.name || bookmark.nameCN
        // cardinfo.bookmarkID = bookmark.id
        cardinfo.category = bookmark.category
      }

      return cardinfo
    },
    resetChartOption(idx, optdata) {
      optdata.color = this.initChartColor(this.chartData[idx])
      this.$set(this.chartData[idx], 'option', optdata)
    },
    initChartColor(cur) {
      let mainColoridx = 0
      let mainColor = null
      let chartColoridx = 0
      mainColoridx = cur.rdMainColor != null && cur.rdMainColor != '0' ? cur.rdMainColor : this.basicInfo.project.mainColor
      mainColor = cur.rdMainColor > 0 ? staticdata.allColor['color' + (mainColoridx - 1)] : staticdata.allColor['color' + mainColoridx]
      chartColoridx = cur.rdChartColor != null ? cur.rdChartColor : 0

      return mainColor[chartColoridx]
    },
    changesort() {},

    // TGL
    updateChart() {
      this.chartData.forEach((x, idx) => {
        const cardItem = {
          category: (x.cardinfos && x.cardinfos.category) || x.bookmark.category,
          definition: x.bookmark.definition,
          id: x.bookmark.id,
          name: x.settings.nameCN,
          position: x.bookmark.position,
        }
        dashbdjs.updateSingleChartData({
          _this: this,
          el: cardItem,
          idx,
          enableTGI: this.enableTGI,
        })
      })
    },

    // cardHead
    selectChange(type, idx) {
      this.chartData[idx].cardinfos.settings.type = _.cloneDeep(selectChartTypes)[type].type
      this.chartData[idx].cardinfos.settings.styleSet = _.cloneDeep(selectChartTypes)[type]
      if (type == 'pie_ring') {
        this.chartData[idx].cardinfos.settings.styleSet.type = 'ring'
        this.chartData[idx].cardinfos.settings.styleSet.voidRatio = 30
      }
      this.$set(this.chartData[idx].cardinfos, 'cardkey', Date.now() + String(idx))
      this.Event.$emit('change-card-settings', {
        item: this.chartData[idx].cardinfos.settings,
        idx,
      })
      this.$forceUpdate()
    },
    definitionChange(item, idx) {
      if (item.cardIndex != idx) return

      const findItem = this.chartData[idx]
      const cardItem = {
        category: item.cardParam.category,
        definition: item.cardParam.definition,
        id: findItem.bookmark.id,
        name: item.cardParam.nameCN,
        position: findItem.bookmark.position,
      }
      this.chartData[idx] = {
        uniqueID: this.chartData[idx].uniqueID,
        targetData: this.chartData[idx].targetData,
      }
      this.Event.$emit('change-card-bookmark', {
        item: _.cloneDeep(cardItem),
        idx,
      })
      dashbdjs.updateSingleChartData({
        _this: this,
        el: _.cloneDeep(cardItem),
        idx,
        enableTGI: this.enableTGI,
      })
    },
    delChange(idx) {
      this.gridData.splice(idx, 1)
      this.chartData.splice(idx, 1)
      this.copyChartData.splice(idx, 1)
      this.$emit('delCard', idx)
    },
  },
  mounted() {
    this.singleWidth = this.$refs.singleElement && this.$refs.singleElement.offsetWidth
    const _this = this
    //浏览器变化 重新绘制图表
    window.addEventListener('resize', function() {
      // 变化后需要做的事
      clearTimeout(_this.resizetimer)
      _this.resizetimer = setTimeout(() => {
        _this.singleWidth = _this.$refs.singleElement && _this.$refs.singleElement.offsetWidth
      }, 300)
    })
    _this.Event.$on('target-single-change', () => {
      _this.updateChart()
    })
  },
  destroyed() {
    this.Event.$off('target-single-change')
  },
}
</script>

<style lang="scss">
.single-grid-list {
  > .vue-grid-layout {
    > .vue-grid-item {
      border: 1px solid rgba(212, 220, 237, 1);
    }
  }

  .vue-grid-layout {
    .vue-grid-item {
      // box-shadow: 0 0 15px 0 rgba(136, 152, 170, 0.15);
      border-radius: 10px;
      @include theme_bg1($theme-light);
      .grid-item-box {
        width: 100%;
        height: 100%;
        padding: 0 15px 10px;
      }
      .charts-box {
        width: 100%;
        margin-top: 5px;
        .drilltabs {
          display: flex;
          align-items: center;
          .drilltab-item {
            overflow: hidden;
            white-space: nowrap;
            text-overflow: ellipsis;
            b {
              @include theme_color2($theme-light);
              margin: 0 5px;
            }
            span {
              @include theme_color2($theme-light);
            }
            .canclick {
              @include high_color1($highcolor-cheng);
              cursor: pointer;
            }
          }
        }
      }
      .carddashboard {
        width: 100%;
        height: 100%;
      }
      .nodata {
        width: 100%;
        height: 100%;
        text-align: center;
        img {
          display: block;
          margin: 0 auto;
          width: 80px;
        }
        span {
          display: inline-block;
          padding-left: 15px;
          font-size: 14px;
          margin-top: 5px;
          color: #adb5bd;
        }
      }
      &:hover {
        z-index: 98;
        .setChart {
          display: flex;
          .setitemhover {
            display: block;
          }
          .setitemdrill {
            margin-right: 8px;
          }
        }
      }
      &.full {
        position: fixed !important;
        top: 0 !important;
        left: 0 !important;
        z-index: 99999999;
        width: 100% !important;
        height: 100% !important;
        transform: none !important;
        .signFull {
          display: block;
        }
        .gridBar {
          height: 64px;
        }
      }
    }
  }
}
</style>
