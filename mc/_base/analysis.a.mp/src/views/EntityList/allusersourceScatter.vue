<template>
  <div class="page-main-scroll" :class="{ hasnes: news && news.isShow && news.detailUrl }">
    <div class="main">
      <div class="home-top dis_flex" :style="{ width: 'calc(100% - 40px)' }">
        <h2>全量用户来源分布</h2>
      </div>
      <div class="body">
        <div class="block">
          <span>选择时间</span>
          <el-date-picker
            v-model="times"
            format="yyyy-MM"
            value-format="yyyy-MM"
            type="monthrange"
            size="small"
            :picker-options="pickerOption"
            :clearable="false"
            range-separator="至"
            start-placeholder="开始月份"
            end-placeholder="结束月份"
            @change="timechange"
          >
          </el-date-picker>
        </div>
        <div v-if="BMap" :style="{ height: this.isshowTimeline ? 'calc(100% - 110px)' : 'calc(100% - 70px)' }" class="my-charts heatmap" ref="myChart"></div>
        <div v-if="!BMap" class="bmap-error">禁用百度地图无法访问</div>
        <div class="mybar" ref="mybar" v-if="this.isshowTimeline"></div>
      </div>
    </div>
  </div>
</template>

<script>
if (window.BMap) {
  require('echarts/extension/bmap/bmap')
  require('./../../baidu-map/DrawingManager.min.js')
  require('./../../baidu-map/DrawingManager_min.css')
}
import { getUserSourceScatter } from '@/api/bi'
import { mapState } from 'vuex'
import jsondata from '@/jsondatas/staticdata.js'
export default {
  name: 'allusersourceScatter',
  data() {
    let vm = this
    return {
      times: [
        this.moment()
          .add(-12, 'months')
          .format('YYYY-MM'),
        this.moment()
          .add(-1, 'months')
          .format('YYYY-MM'),
      ],
      map: null,
      timer: null,
      timelineIndex: 0,
      zoom: 8,
      heatmapData: [],
      BMap: window.BMap,
      timelines: [],
      timelineChart: null,
      myChart: null,
      scatterdata: {},
      pickerOption: {
        disabledDate(time) {
          return time > vm.moment().add(-1, 'months')
        },
      },
    }
  },

  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      news: state => state.news,
    }),
    isshowTimeline: function() {
      return this.moment(this.times[0]).format('YYYY-MM') != this.moment(this.times[1]).format('YYYY-MM')
    },
  },
  watch: {
    'basicInfo.project.mainColor': function() {
      this.drawTimeline()
    },
  },
  destroyed() {
    if (this.timelineChart) {
      this.timelineChart.off('timelinechanged')
    }
  },
  methods: {
    drawBmap() {
      if (this.timer) {
        clearTimeout(this.timer)
      }
      let isfirst = !this.myChart
      this.myChart = this.myChart || this.$echarts.init(this.$refs.myChart)
      let option = {
        animation: false,
        bmap: {
          roam: true,
        },
        visualMap: {
          show: false,
          top: 'top',
          min: 0,
          max: 5,
          seriesIndex: 0,
          calculable: true,
          inRange: {
            color: ['blue', 'blue', 'green', 'yellow', 'red'],
          },
        },
        series: [
          {
            type: 'heatmap',
            coordinateSystem: 'bmap',
            data: [...this.heatmapData],
            pointSize: 8,
            blurSize: 15,
          },
        ],
      }
      this.myChart.setOption(option)

      if (isfirst) {
        let bmap = this.myChart
          .getModel()
          .getComponent('bmap')
          .getBMap()
        this.setCenterAndZoom(bmap)
        this.addControl(bmap)
        this.map = bmap
      }
    },

    setCenterAndZoom(bmap) {
      let geolocations = this.basicInfo.geolocations
      if (geolocations && geolocations.length > 0) {
        let index = geolocations.length - 1
        let point = new BMap.Point(geolocations[index].longitude, geolocations[index].latitude)
        bmap.centerAndZoom(point, this.zoom)
      }
      geolocations.forEach(item => {
        let marker = new BMap.Marker(new BMap.Point(item.longitude, item.latitude), { enableMassClear: false })
        bmap.addOverlay(marker)
        marker.setTitle(item.name)
      })
    },

    addControl(bmap) {
      bmap.enableScrollWheelZoom() // 允许滚轮缩放
      bmap.addControl(new BMap.ScaleControl())
      bmap.addControl(new BMap.GeolocationControl({ anchor: BMAP_ANCHOR_BOTTOM_RIGHT, offset: new BMap.Size(34, 220) })) //定位
      bmap.addControl(new BMap.NavigationControl({ anchor: BMAP_ANCHOR_BOTTOM_RIGHT })) //添加鱼骨尺
    },

    async processOptionData() {
      let { leftTop, rightBottom, zoom } = this.getBoundPoint()
      let date = this.timelines[this.timelineIndex]
      let key = `${date}-${leftTop[0]}-${leftTop[1]}-${rightBottom[0]}-${rightBottom[1]}`
      if (this.scatterdata[key]) {
        this.heatmapData = this.scatterdata[key]
        return
      }
      let res = await getUserSourceScatter({ date: `${date}-01`, leftTop, rightBottom })
      let list = res.data
      let countMax = 1
      let points = []
      list.forEach(v => {
        let count = Math.log(v.count)
        points.push([v.yAxis, v.xAxis, count])
        if (countMax < count) countMax = count
      })
      let totalCount = 0
      let _i = 0
      let countMin = Math.pow(Math.E, countMax * 0.8)
      list.forEach(v => {
        if (v.count >= countMin) {
          totalCount += v.count
          _i++
        }
      })
      let _count = totalCount / _i
      points.forEach(v => {
        v[2] = (v[2] / countMax) * _count * 1
      })
      this.scatterdata[key] = points
      let keys = Object.keys(this.scatterdata).reverse()
      if (keys.length > this.timelines.length) {
        let delkeys = keys.splice(this.timelines.length)
        delkeys.forEach(key => delete this.scatterdata[key])
      }
      this.heatmapData = points
    },

    drawTimeline() {
      let start = this.moment(this.times[0])
      let end = this.moment(this.times[1])
      let date = start
      this.timelines = []
      while (date <= end) {
        this.timelines.push(date.format('YYYY-MM'))
        date = this.moment(date).add(1, 'months')
      }
      if (this.timelineChart) {
        this.timelineChart.off('timelinechanged')
      }
      let isshowTimeline = this.timelines.length > 1
      if (isshowTimeline || !this.timelineChart) {
        let mainColor = this.basicInfo.project.mainColor
        let allColor = jsondata.allColor
        let color = allColor['color' + mainColor][0][0]
        let timelineChart = this.$echarts.init(this.$refs.mybar)
        let option = {
          baseOption: {
            timeline: {
              data: [...this.timelines],
              playInterval: 3500,
              autoPlay: true,
              left: 20,
              right: 20,
              bottom: 20,
              axisType: 'category',
              symbolSize: 10,
              lineStyle: {
                color: '#E9ECEF',
                width: 5,
              },
              itemStyle: {
                borderColor: '#C0C4CC',
                borderWidth: 1,
              },
              controlStyle: {
                show: true,
                showNextBtn: false,
                showPrevBtn: false,
                color: color,
                borderColor: color,
                shadowColor: color,
                itemSize: 23,
                normal: {
                  color: color,
                  borderColor: color,
                },
                emphasis: {
                  color: color,
                  borderColor: color,
                },
              },
              checkpointStyle: { color: color, borderColor: color, symbolSize: 10 },
              emphasis: {
                itemStyle: {
                  borderColor: color,
                  color: color,
                  borderWidth: 2,
                },
                checkpointStyle: {
                  borderColor: color,
                  color: color,
                },
              },
              progress: {
                lineStyle: {
                  color: color,
                },
                itemStyle: {
                  color: color,
                },
              },
            },
            animation: false,
          },
          options: [],
        }
        timelineChart.setOption(option)
        let _this = this
        timelineChart.on('timelinechanged', async function(params) {
          if (params) {
            let { currentIndex } = params
            _this.timelineIndex = currentIndex
            await _this.processOptionData()
            _this.drawBmap()
          }
        })
        this.timelineChart = timelineChart
      }
    },

    async timechange() {
      if (this.timer) {
        clearTimeout(this.timer)
      }
      this.timelineIndex = 0
      this.drawTimeline()
      await this.processOptionData()
      this.drawBmap()
    },

    getBoundPoint() {
      let map = this.map
      let bounds = map.getBounds() //获取地图可视区域
      let sw = bounds.getSouthWest() //获取西南角的经纬度(左下角
      let ne = bounds.getNorthEast() //获取东北角的经纬度(右上角)
      let wn = new BMap.Point(sw.lng, ne.lat) //左上(y,x)
      let es = new BMap.Point(ne.lng, sw.lat) //右下
      let zoom = map.getZoom()
      let leftTop = [ne.lat, sw.lng]
      let rightBottom = [sw.lat, ne.lng]
      console.log({ leftTop, rightBottom, zoom })
      return { leftTop, rightBottom, zoom }
    },

    updateHeatMap() {
      let _this = this
      if (_this.timer) {
        clearTimeout(_this.timer)
      }
      _this.timer = setTimeout(async () => {
        await _this.processOptionData()
        _this.drawBmap()
      }, 1000)
    },
  },
  async mounted() {
    let _this = this
    _this.drawTimeline()
    _this.drawBmap()
    this.processOptionData()
    //图添拖拽事件
    _this.map.addEventListener('dragend', e => {
      _this.updateHeatMap()
    })

    //地图缩放事件
    _this.map.addEventListener('zoomend', e => {
      _this.updateHeatMap()
    })
    //地图点击事件
    _this.map.addEventListener('click', function(e) {
      console.log('click')
      setTimeout(() => {
        _this.updateHeatMap()
      }, 200)
    })
    // window.onresize = () => {
    //   _this.myChart = null
    //   _this.timelineChart = null
    //   _this.drawTimeline()
    //   _this.drawBmap()
    //   setTimeout(async () => {
    //     await _this.processOptionData()
    //   }, 500)
    // }
  },
  created() {},
}
</script>

<style lang="scss" scoped>
.heatmap {
  width: 100%;
  position: relative;
}
.mybar {
  width: 100%;
  height: 80px;
  margin-top: 10px;
}
.block {
  display: flex;
  align-items: center;
  margin-bottom: 10px;
  .el-date-editor {
    margin-left: 10px;
    width: 250px;
  }
}
.bmap-error {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #adb5bd;
}
.page-main-scroll {
  position: absolute;
  width: calc(100% - 38px);
  height: calc(100% - 38px);
  overflow: auto;
  &.hasnes {
    height: calc(100% - 120px);
  }
}
.main {
  height: calc(100% - 40px);
  .home-top {
    position: absolute;
    background: #fff;
    height: 50px;
    padding: 0 15px 0 20px;
    z-index: 222;
    box-shadow: 0 0 11px 0 rgba(0, 0, 0, 0.12);
    transition: 0.3s ease-in-out;
  }

  .body {
    padding-top: 60px;
    height: 100%;
  }
}
</style>
<style>
.anchorBL {
  width: 0 !important;
  height: 0 !important;
}
.anchorBL img {
  width: 0 !important;
}
</style>
