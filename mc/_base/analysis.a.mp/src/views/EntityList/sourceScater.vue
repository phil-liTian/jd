<template>
  <div class="item">
    <div v-if="BMap" class="selectarea">
      <div class="ruledesc">
        <el-popover placement="bottom-start" width="400" trigger="click">
          <ul>
            <li>1）用户位置信息目前是基于微信获取，即用户授权允许微信公众号或小程序获取位置后，用户后续打开微信公众号或小程序，系统即可采集到用户位置信息；</li>
            <li>2）BI 每月1号自动更新上个月活跃用户的位置信息，若同一个用户上个月存在多个位置信息，则热力图显示次数最多的位置信息。</li>
          </ul>
          <el-button slot="reference" type="text">热力图生成规则说明</el-button>
        </el-popover>
      </div>
      <div class="right_box">
        <div class="checkarea" v-if="selectedArea && areaCount.all >= 0">
          <span>选中区域人数及占比：{{ areaCount.current }}人（{{ areaCount.percentage }}%）</span>
          <el-button type="text" @click="savetag">保存为标签</el-button>
        </div>
        <div v-if="$EnvIsMallcoo">
          <el-button type="text" @click="lookallheatmap">查看全量用户来源分布</el-button>
        </div>
      </div>
    </div>
    <div v-if="BMap" class="my-charts heatmap" ref="myChart"></div>
    <div v-if="!BMap" class="bmap-error">禁用百度地图无法访问</div>
  </div>
</template>

<script>
if (window.BMap) {
  require('echarts/extension/bmap/bmap')
  require('./../../baidu-map/DrawingManager.min.js')
  require('./../../baidu-map/DrawingManager_min.css')
}
import { getEntitySources, getEntitySourceCount } from '@/api/bi'
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
export default {
  props: {
    uniqueID: {
      type: String,
    },
  },
  data() {
    let vm = this
    return {
      overlay: null,
      selectLoc: '',
      center: { lng: 0, lat: 0 },
      zoom: 12,
      heatmap: null,
      map: null,
      areaCount: {
        all: -1,
        current: 0,
        get percentage() {
          if (vm.areaCount.all <= 0) return 0
          return ((vm.areaCount.current / vm.areaCount.all) * 100).toFixed(2)
        },
      },
      selectedArea: null,
      BMap: window.BMap,
    }
  },

  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      projectMalls: state => state.projectMalls,
    }),
  },
  methods: {
    drawLine() {
      let myChart = this.$echarts.init(this.$refs.myChart)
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
            data: this.heatmap.data,
            pointSize: 8,
            blurSize: 20,
          },
        ],
      }
      myChart.setOption(option)
      var bmap = myChart
        .getModel()
        .getComponent('bmap')
        .getBMap()
      this.setCenterAndZoom(bmap)
      this.addControl(bmap)
    },

    setCenterAndZoom(bmap) {
      let geolocations = this.basicInfo.geolocations
      if (geolocations && geolocations.length > 0) {
        var point = new BMap.Point(geolocations[0].longitude, geolocations[0].latitude)
        bmap.centerAndZoom(point, 12)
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
      bmap.addControl(new BMap.NavigationControl({ anchor: BMAP_ANCHOR_BOTTOM_RIGHT })) //添加鱼骨尺
      let styleOptions = {
        strokeColor: 'black', //边线颜色。
        fillColor: '', //填充颜色。当参数为空时，圆形将没有填充效果。
        strokeWeight: 2, //边线的宽度，以像素为单位。
        strokeOpacity: 0.8, //边线透明度，取值范围0 - 1。
        fillOpacity: 0.6, //填充的透明度，取值范围0 - 1。
        strokeStyle: 'dashed', //边线的样式，solid或dashed。
      }
      //实例化鼠标绘制工具
      let drawingManager = new BMapLib.DrawingManager(bmap, {
        isOpen: false, //是否开启绘制模式
        enableDrawingTool: true, //是否显示工具栏
        enableCalculate: false,
        drawingToolOptions: {
          anchor: BMAP_ANCHOR_TOP_RIGHT, //位置
          offset: new BMap.Size(0, 0), //偏离值
          drawingModes: ['rectangle'],
        },
        circleOptions: styleOptions, //圆的样式
        rectangleOptions: styleOptions, //矩形的样式
      })
      let self = this
      let overlaycomplete = function(e) {
        if (self.overlay != null) {
          bmap.removeOverlay(self.overlay)
        }
        let sw = e.overlay.getBounds().getSouthWest()
        let ne = e.overlay.getBounds().getNorthEast()
        if (sw.lat == ne.lat && sw.lng == ne.lng) {
          self.selectedArea = null
          if (self.areaCount.all < 0) {
            self.laodSourceCount()
          }
        } else {
          self.selectedArea = {}
          self.selectedArea.Ll = [sw.lat, ne.lng]
          self.selectedArea.ul = [ne.lat, sw.lng]
          self.overlay = e.overlay
          self.laodSourceCount()
        }
      }
      //添加鼠标绘制工具监听事件，用于获取绘制结果
      drawingManager.addEventListener('overlaycomplete', overlaycomplete)
    },

    async loadSource() {
      let params = {
        category: 'user',
        uniqueID: this.uniqueID,
        location: this.selectLoc,
      }
      let res = await getEntitySources(params)
      let countMax = 1
      let points = []
      let list = res.data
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
      this.heatmap = {
        data: points,
      }
    },

    async laodSourceCount() {
      let params = {
        leftTop: this.selectedArea?.Ll,
        rightBottom: this.selectedArea?.ul,
        category: 'user',
        uniqueID: this.uniqueID,
        location: this.selectLoc,
      }
      let res = await getEntitySourceCount(params)
      if (this.selectedArea == null) {
        this.areaCount.all = res.data
      } else {
        this.areaCount.current = res.data
      }
    },

    async onChangeLoc() {
      await this.loadSource()
      await this.laodSourceCount()
    },
    savetag() {
      const mapSelectArea = {
        leftTop: this.selectedArea?.Ll ?? [],
        rightBottom: this.selectedArea?.ul ?? [],
      }
      this.$emit('saveAreaTag', mapSelectArea)
    },
    lookallheatmap() {
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/user/sourceScater/${this.$route.params.projectID}`,
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
  },
  mounted() {},
  async created() {
    await this.onChangeLoc()
    this.drawLine()
  },
}
</script>

<style lang="scss" scoped>
.item {
  width: 100%;
  height: 100%;
}
.selectarea {
  display: flex;
  justify-content: space-between;
  margin-bottom: 6px;
  .el-select {
    width: 100px;
  }
  .right_box {
    display: inline-flex;
    > div {
      margin-left: 10px;
    }
  }
}
.heatmap {
  //margin-top: 6px;
  width: 100%;
  height: 90%;
  position: relative;
}
.bmap-error {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #adb5bd;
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
