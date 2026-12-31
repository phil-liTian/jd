<template>
  <div class="compare-grid-list" ref="compareElement">
    <template v-if="chartData.length > 0">
      <div class="target-item" v-for="(targetitem, targetidx) in cardList" :key="targetitem.id + '_' + targetidx">
        <div
          class="bookmark-item"
          v-for="(chartitem, idx) in chartData"
          v-if="
            (targetitem.id && chartitem.bookmark.id == targetitem.id) ||
              (!targetitem.id && targetitem.shortId && chartitem.bookmark.shortId == targetitem.shortId)
          "
          v-loading="chartitem.loading"
          :element-loading-spinner="'cardloading loading' + basicInfo.project.mainColor"
          element-loading-background="rgba(0, 0, 0, 0)"
          :style="{ width: compareWidth / selectionDetail.targets.length - 25 + 'px !important' }"
        >
          <cardHead
            class="card-head"
            :chartItem="chartitem"
            :cardIndex="targetidx"
            @selectChange="v => selectChange(v, chartitem)"
            @definitionChange="v => definitionChange(v, chartitem, targetidx)"
            @delChange="delChange(targetidx)"
          />

          <div class="grid-item-box" v-if="chartitem.cardinfos || chartitem.option">
            <div class="charts-box" v-if="chartitem" :style="{ height: chartitem.timeRange ? 'calc(100% - 65px)' : 'calc(100% - 40px)' }">
              <template v-if="chartitem.option && chartitem.option.noData">
                <div class="nodata dis_flex_center" :style="{ height: chartitem.prefilter ? 'calc(100% - 20px)' : '100%' }">
                  <div>
                    <img src="~@/assets/images/nodata-bg.png" alt />
                    <span>暂无数据</span>
                  </div>
                </div>
              </template>
              <template v-else-if="chartitem && chartitem.option">
                <template>
                  <vue-bi-echarts
                    v-if="chartitem.cardinfos"
                    :ref="'chart' + idx"
                    :key="'bicardkey' + chartitem.cardinfos.cardkey"
                    :cardinfos="initcardinfo(idx, chartitem.cardinfos)"
                    :cardposition="{}"
                    :rowheight="300"
                    :style="{
                      'min-height': '300px',
                    }"
                    :dontclickable="true"
                    @changesort="td => changesort(td, idx)"
                  ></vue-bi-echarts>
                </template>
              </template>
            </div>
          </div>
        </div>
      </div>
    </template>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import staticdata from '@/jsondatas/staticdata.js'
import { selectChartTypes } from './staticData'
import dashbdjs from './dashboard.js'
import cardHead from './cardHead.vue'

// 多个target bookmarks根据target注入不同的prefilter
// 初始化得到chartData时，每一项增加一个target数组存储卡片查询到的数据

export default {
  props: ['selectionDetail', 'cardList', 'enableTGI'],
  data() {
    return {
      chartData: [],
      copyChartData: [],
      compareWidth: 0,
    }
  },
  components: {
    cardHead,
  },
  watch: {
    enableTGI: function() {
      this.updateChart()
    },
    // 'selectionDetail.targets.length': function(newLen, oldLen) {
    //   if (newLen > oldLen) {
    //     this.selectionDetail.bookmarks.forEach(x => {
    //       dashbdjs.addNewCompareChartData({ _this: this, el: x, enableTGI: this.enableTGI })
    //     })
    //   } else {
    //     const uniqueIDs = this.selectionDetail.targets.map(x => x.result.uniqueID)
    //     this.chartData = this.chartData.filter((x, i) => {
    //       return uniqueIDs.includes(x.uniqueID)
    //     })
    //   }
    // },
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
    },

    addCard({ item, type }) {
      dashbdjs.addCompareChartData({ _this: this, el: item, enableTGI: this.enableTGI })
    },
    resetChartOption(idx, optdata) {
      optdata.color = this.initChartColor(this.chartData[idx])
      this.$set(this.chartData[idx], 'option', optdata)

      if (!this.compareWidth) {
        this.compareWidth = this.$refs.compareElement && this.$refs.compareElement.offsetWidth
      }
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
    initcardinfo(idx, cardinfo) {
      const bookmark = this.chartData[idx] && this.chartData[idx].bookmark
      if (bookmark) {
        cardinfo.name = bookmark.name || bookmark.nameCN
        // cardinfo.bookmarkID = bookmark.id
        cardinfo.category = bookmark.category
      }

      return cardinfo
    },
    changesort() {},

    // TGL
    updateChart(targetidx) {
      const targetBookmarkListIdx = this.selectionDetail.bookmarks.map((x, i) => i * this.selectionDetail.targets.length + targetidx)
      const filterChartList = this.chartData.filter((x, i) => targetBookmarkListIdx.includes(i))
      filterChartList.forEach((x, idx) => {
        const cardItem = {
          category: x.cardinfos.category,
          definition: x.bookmark.definition,
          id: x.bookmark.id,
          name: x.settings.nameCN,
          position: x.bookmark.position,
        }
        dashbdjs.updateChartData({
          _this: this,
          el: cardItem,
          idx: idx * this.selectionDetail.targets.length + targetidx,
          enableTGI: this.enableTGI,
          newTarget: this.selectionDetail.targets[targetidx],
        })
      })
    },

    // cardHead
    selectChange(type, chartitem) {
      const list = this.chartData.filter(x => x.bookmark.id == chartitem.bookmark.id)
      list.forEach(x => {
        const idx = this.chartData.findIndex(c => c.bookmark.id == x.bookmark.id && c.uniqueID == x.uniqueID)
        if (x.cardinfos) {
          x.cardinfos.settings.type = _.cloneDeep(selectChartTypes)[type].type
          x.cardinfos.settings.styleSet = _.cloneDeep(selectChartTypes)[type]
          if (type == 'pie_ring') {
            x.cardinfos.settings.styleSet.type = 'ring'
            x.cardinfos.settings.styleSet.voidRatio = 30
          }
          x.cardinfos.cardkey = Date.now() + Math.floor(Math.random() * 101)

          this.Event.$emit('change-card-settings', { item: x.cardinfos.settings, idx })
        }
      })
    },
    definitionChange(item, chartitem, targetidx) {
      if (item.cardIndex != targetidx) return
      const changeItem = this.cardList[targetidx]
      const cardItem = {
        category: item.cardParam.category,
        definition: item.cardParam.definition,
        id: changeItem.id,
        name: item.cardParam.nameCN,
        position: changeItem.position,
        shortId: changeItem.shortId,
      }
      this.Event.$emit('change-card-bookmark', { item: cardItem, idx: targetidx })

      const list = this.chartData.filter(
        x => (x.bookmark.id && x.bookmark.id == chartitem.bookmark.id) || (chartitem.bookmark.shortId && x.bookmark.shortId == chartitem.bookmark.shortId)
      )
      list.forEach(x => {
        const idx = this.chartData.findIndex(c => c.bookmark.id == x.bookmark.id && c.bookmark.shortId == x.bookmark.shortId && c.uniqueID == x.uniqueID)
        const chartItem = {
          category: item.cardParam.category,
          definition: item.cardParam.definition,
          id: x.bookmark.id,
          name: item.cardParam.nameCN,
          position: x.bookmark.position,
          shortId: x.bookmark.shortId,
        }
        this.$set(this.chartData, idx, {
          uniqueID: this.chartData[idx].uniqueID,
          targetData: this.chartData[idx].targetData,
        })
        dashbdjs.updateChartData({ _this: this, el: chartItem, idx })
      })
    },
    delChange(idx) {
      const delitem = this.cardList[idx]
      this.chartData = this.chartData.filter((x, i) => {
        return !(delitem.id && x.bookmark.id == delitem.id) || (!delitem.id && delitem.shortId && x.bookmark.shortId == delitem.shortId)
      })
      this.$emit('delCard', idx)
    },
  },
  mounted() {
    this.compareWidth = this.$refs.compareElement && this.$refs.compareElement.offsetWidth
    const _this = this
    //浏览器变化 重新绘制图表
    window.addEventListener('resize', function() {
      // 变化后需要做的事
      clearTimeout(_this.resizetimer)
      _this.resizetimer = setTimeout(() => {
        _this.compareWidth = _this.$refs.compareElement && _this.$refs.compareElement.offsetWidth
      }, 300)
    })

    _this.Event.$on('target-compare-change', idx => {
      if (idx != null) {
        _this.updateChart(idx)
      }
    })
  },
  destroyed() {
    this.Event.$off('target-compare-change')
  },
}
</script>

<style lang="scss">
.compare-grid-list {
  margin: 0 15px;
  .target-item {
    display: flex;
    margin: 15px 0;
    border: 1px solid rgba(212, 220, 237, 1);
    border-radius: 10px;
    position: relative;
    padding-top: 35px;
    .bookmark-item {
      margin-left: 15px;
      background: #fafafa;
      border-radius: 10px;
      &:first-child {
        background: #fff;
        .card-head {
          display: block;
        }
      }
    }
    .card-head {
      display: none;
      width: calc(100% - 40px);
      position: absolute;
      right: 24px;
      top: 0;
    }
  }
  .grid-item-box {
    width: 100%;
    height: 100%;
    margin: 15px 0;
    // padding: 0 5px 15px 10px;
    @include theme_bg1($theme-light);
  }
  .charts-box {
    // width: calc(100% - 10px);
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
}
</style>
