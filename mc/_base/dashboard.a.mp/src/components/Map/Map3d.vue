<template>
  <div class="map3d" v-loading="loading">
    <div v-if="maphaspid === 'haspid'" class="map3dbox">
      <div ref="map3dref" class="map3dchart" :id="'map3dchart' + chartData.index" :class="{ moreprop: propslist.length > 1 }" @click="map3dclick"></div>
      <!-- 颜色区块 -->
      <div class="color-area">
        <ul>
          <li v-for="(item, index) in colorArea" :key="index" :style="{ background: item.color }">
            <span v-if="index == 0" class="min">{{ item.min }}</span>
            <span v-if="index == 9" class="max">{{ item.max }}</span>
          </li>
        </ul>
      </div>
      <!-- 楼层列表 -->
      <div v-if="floorData && floorData.length > 0" class="floorChange">
        <div class="prev_icon" @click="scrollfloor('prev')"><i class="el-icon-caret-top"></i></div>
        <ul :ref="'tooltipref' + chartData.index">
          <li
            v-for="(floor, index) in floorData"
            @click="changeFloor(floor.FloorID)"
            :key="index"
            class="floorBtn"
            :class="{ isActive: floor.FloorID === curFloorID }"
          >
            {{ floor.Name }}
          </li>
        </ul>
        <div class="next_icon" @click="scrollfloor('next')"><i class="el-icon-caret-bottom"></i></div>
      </div>
      <!-- 多指标 -->
      <div v-if="propslist.length > 1" class="propset">
        <div class="prev_icon" @click="scrollprop('prev')"><i class="el-icon-caret-left"></i></div>
        <div class="propscroll" :ref="'propref' + chartData.index">
          <el-radio-group v-model="propradio" @change="checkprop">
            <el-radio v-for="(item, index) in propslist" :key="index" :label="item.alias">{{ item.title }}</el-radio>
          </el-radio-group>
        </div>
        <div class="next_icon" @click="scrollprop('next')"><i class="el-icon-caret-right"></i></div>
      </div>
      <!-- 2D/3D 放大缩小 -->
      <div class="mapset">
        <div class="compass" @click="scale('init')"></div>
        <span v-text="viewMode" @click="check3d"></span>
        <span @click="scale('+')">+</span>
        <span @click="scale('-')">-</span>
      </div>
      <!-- 悬浮框 -->
      <div class="tooltip_info" :id="'tooltip_info' + chartData.index">
        <div class="infobox">
          <h3>{{ tooltipInfo.shopName }}</h3>
          <ul>
            <li v-for="(info, index) in tooltipInfo.list" :key="index"><i></i>{{ info.prop }}：{{ info.value }}</li>
          </ul>
        </div>
      </div>
    </div>
    <div v-if="maphaspid === 'nopid'" class="map3dnone">
      <div class="nomapbox">
        <img src="@/assets/images/map3dnone.png" alt />
        <span>未开通3D地图服务或3D地图信息没有配置<br />请联系客户经理</span>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import $ from 'jquery'
import BI_config from '@/utils/config'

export default {
  props: ['chartData'],
  name: 'map3d',
  data() {
    return {
      map3d: '',
      mappid: '',
      maphaspid: '', //创互地图id
      floorData: [], //楼层
      cardResult: [], // 卡片数据
      colorArea: [], // 颜色数据
      curFloorID: '', // 当前楼层ID
      curFloorDate: [], // 当前楼层数据
      propslist: '', //指标列表
      curprop: '', //当前指标
      propradio: 'm0',
      tooltipInfo: {
        shopName: '',
        list: [],
      },
      viewMode: '2D',

      loading: false,
      debounce: _.debounce(() => {
        this.updatemap()
      }, 500),
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
      projectMalls: state => state.projectMalls,
    }),
  },
  watch: {
    'basicInfo.project.theme': function() {
      const cor = this.basicInfo.project.theme == 1 ? 0x333333 : 0xffffff
      this.map3d.setBackgroundColor(cor)
      this.map3d.forceUpdate()
    },
  },
  created() {
    this.loading = true
    const filter = this.chartData?.searchParam?.filter ?? ''
    let mallID = this.projectMalls[0]?.id ?? ''
    if (filter && filter.conditions.length > 0) {
      const mallfilter = filter.conditions.find(x => x.code === '_mall_id')
      if (mallfilter) mallID = mallfilter.values[0]
    }
    this.$axios.get('https://openapi.onemap.top/ids/third/getDataIdByThirdId', { params: { thirdProjectId: String(mallID) } }).then(v => {
      // this.$axios.get('https://openapi.onemap.top/ids/third/getDataIdByThirdId', { params: { thirdProjectId: '10540' } }).then(v => {
      if (v.data.v && v.data.v.pid) {
        this.maphaspid = 'haspid'
        this.mappid = v.data.v.pid
        this.$nextTick(() => {
          // 初始化地图
          this.initMap(this.mappid)
        })
      } else {
        this.maphaspid = 'nopid'
        this.loading = false
      }
    })
    this.propslist = this.chartData.orginResult && this.chartData.orginResult.columns.filter(x => !['Group', 'Rate'].includes(x.usage))
    this.curprop = this.propslist[0]
  },
  methods: {
    initMap(pid) {
      const container = document.getElementById('map3dchart' + this.chartData.index)
      const params = {
        debug: false, //debug为true默认拉取最新数据
        initCompleted: this.initCompelte, //初始化完成事件
        onSelected: this.onSelected, //点击事件
        onClick: this.onfloorClick,
        container: container, //地图容器
        focusSelect: true, //点击店铺 地图是否移动
        preCreation: false, //是否预加载
        themeID: BI_config.dashboardProxy + '/static/map3d/theme/1003', //主题文件夹
        enabledControl: true, //是否支持手势
        backgroundColor: this.basicInfo.project.theme == 1 ? 0x333333 : 0xffffff, //地图背景色
        textFillStyle: this.basicInfo.project.theme == 1 ? '#fff' : '#333',
        showLabelType: 'shopName', //默认显示
        labelScale: 0.9, //文字缩放比
        embedTextStroke: true,
        groundLayer: false, //是否显示地图底
        oneStepLoad: true,
        projectID: pid, //项目 ID 必填
        buildingID: '', //建筑 ID
        cloudID: '142D0800-9622-4A0B-BCA6-80673095FF5B',
        opacity: 0.8, //区块透明的
        bgisSvg: false, //地图底是否为svg
        server: 'https://openapi.onemap.top/ids/map/',
        pathfinderWorkerURL: BI_config.dashboardProxy + '/static/map3d/pathfinderWorker.js',
        isJavaServer: true, //是否使用java接口
        isVue: true,
        fps: 30,
        facilityPanel: true, // 公共设施是否显示形状
        embedTextIcon: true, //是否显示文字前面的icon
        logoFiled: 'Logo', // 公共设施图片接口字段
      }
      MapConfigX.overrideTextStyle = true
      this.map3d = new GIM.Map3D(params)
      this.map3d.zoomLevel(30) //缩放层级
      this.map3d.maxCameraRadius = 40000
      // this.map3d.selectedColor = 0xff8500
      this.map3d.selectedColor = 0xb2b3b5

      this.map3d.facilityClickEmbed = false
      this.map3d.facilityScale = 0.2
      this.map3d.defaultCenterPoint = {
        //设置地图居中位置坐标
        x: 4000,
        y: -4000,
      }
      this.map3d.setPolarAngle(30) //仰角
      this.map3d.setAzimuthalAngle(0) //旋转角度
      this.map3d.showCompass(false) //是否使用指南针
    },
    // 初始化地图完成回调函数
    initCompelte(areaData) {
      this.floorData = areaData.reverse()
      // const f1floor = areaData.find(x => x.Name === '1F')
      this.curFloorID = GIM.INIT_FLOORID
      this.initArea(GIM.INIT_FLOORID)
      this.loading = false
    },
    // 地图点击事件
    onSelected(clickData) {
      if (!clickData) return
      // 店铺名称
      this.tooltipInfo.shopName = clickData.shopName
      this.tooltipInfo.list = []
      // 值
      const resd = this.chartData.orginResult
      const thirdPartyIDs = clickData.thirdPartyIDs
      if (thirdPartyIDs) {
        const curshop = resd.rows.find(x => x.g0 === thirdPartyIDs)
        if (curshop) {
          let { propSet } = this.chartData.settings
          const propSetprops = propSet?.props ?? []
          const prp = propSetprops && propSetprops[0]
          const propfmt = prp?.format ?? null
          const displayType = this.curprop.displayType
          this.propslist.forEach(x => {
            const shopvalue = this.$commonJs.propnumformat(this.pageunit, curshop[x.alias], '', displayType, propfmt)
            const list = {
              prop: x.title,
              value: shopvalue,
            }
            this.tooltipInfo.list.push(list)
          })
        }
      }
      $('#tooltip_info' + this.chartData.index).fadeIn(200)
    },
    //处理数据
    initArea(floor) {
      // 根据值的大小给店铺不同背景色
      const f1area = this.floorData.find(x => x.FloorID === floor)

      //获取最大值
      let minNum = 0
      let maxNum = 0
      const curShops = f1area.Area.filter(x => x.ThirdPartyIDs).map(x => x.ThirdPartyIDs)
      if (curShops.length > 0) {
        this.curFloorDate = this.chartData.orginResult.rows.filter(x => curShops.includes(x.g0))
        const values = this.curFloorDate.map(x => x[this.curprop.alias])
        minNum = _.min(values)
        maxNum = _.max(values)
      }
      let maxval = 10
      // let colors = JSON.parse(JSON.stringify(this.chartData.option.color.slice(0, maxval))).reverse()
      let colors = ['#26A3F9', '#4EB7C7', '#68C4A8', '#8CD679', '#AFD973', '#D7DC6D', '#FFE068', '#FFBC63', '#FF955C', '#FF6555']
      const nums = Array.from(new Array(maxval), (item, k) => [
        // k == 0 ? minNum : parseFloat(((maxNum * k) / maxval).toFixed(0)),
        k == 0 ? minNum : parseFloat(((maxNum * k) / maxval).toFixed(0)),
        k == maxval - 1 ? maxNum : parseFloat(((maxNum * (k + 1)) / maxval).toFixed(0)),
      ])
      this.colorArea = nums.map((x, i) => {
        let piecelist = {}
        if (i == 0) {
          piecelist = {
            min: x[0],
            max: x[1],
            color: colors[i],
          }
        } else if (i == maxval - 1) {
          piecelist = {
            min: x[0],
            max: x[1],
            color: colors[i],
          }
        } else {
          piecelist = {
            min: x[0],
            max: x[1],
            color: colors[i],
          }
        }
        return piecelist
      })
      const shopArea = f1area.Area.filter(x => x.Code === 'shop')
      shopArea.forEach(el => {
        let model = this.map3d.getModelByID(el.PointID)
        if (!model) return
        if (el.ThirdPartyIDs) {
          const curd = this.curFloorDate.find(x => x.g0 == el.ThirdPartyIDs)
          const curc = this.colorArea.find((x, ci) => {
            if (curd && curd[this.curprop.alias] >= x.min && curd[this.curprop.alias] <= x.max) {
              return x
            }
          })
          if (curd) {
            model.setColor(curc.color)
          } else {
            model.interactive = false
            model.setColor(0xf5f5ff)
          }
        } else {
          model.interactive = false
          model.setText('')
          model.setColor(0xf3f4f4)
        }
      })

      const lifts = f1area.Area.filter(x => x.Color === '0xF7DFE4')
      lifts.map(x => {
        let model = this.map3d.getModelByID(x.PointID)
        model.setColor(0xf5f5ff)
      })
    },
    onfloorClick() {},

    changeFloor(floorID) {
      $('#tooltip_info' + this.chartData.index).hide(10)
      this.curFloorID = floorID
      if (this.map3d) {
        this.map3d.showFloors([floorID], true)
        setTimeout(() => {
          this.initArea(floorID)
          this.map3d.forceUpdate()
        }, 300)
      }
    },
    scrollfloor(item) {
      const tooltipref = this.$refs['tooltipref' + this.chartData.index]
      if (item === 'prev') {
        tooltipref.scrollTop = tooltipref.scrollTop - 20
      }
      if (item === 'next') {
        tooltipref.scrollTop = tooltipref.scrollTop + 20
      }
    },
    scrollprop(item) {
      const propref = this.$refs['propref' + this.chartData.index]
      if (item === 'prev') {
        propref.scrollLeft = propref.scrollLeft - 100
      }
      if (item === 'next') {
        propref.scrollLeft = propref.scrollLeft + 100
      }
    },
    check3d() {
      if (this.viewMode === '2D') {
        this.viewMode = '3D'
        this.map3d ? this.map3d.setViewMode('2D') : ''
      } else {
        this.viewMode = '2D'
        this.map3d ? this.map3d.setViewMode('3D') : ''
      }
    },
    scale(item) {
      if (item === '+') {
        if (this.map3d) {
          this.map3d.cameraRadius -= 2000
        }
      } else if (item === '-') {
        if (this.map3d) {
          this.map3d.cameraRadius += 2000
        }
      } else if (item === 'init') {
        if (this.map3d) {
          this.map3d.cameraRadius = 12000
        }
      }
    },
    map3dclick() {},
    //十六进制颜色转为rgba
    getRgba(color, opcity) {
      //处理六位的颜色值
      var colorNew = []
      for (var i = 1; i < 7; i += 2) {
        colorNew.push(parseInt('0x' + color.slice(i, i + 2)))
      }
      return 'rgba(' + colorNew.join(',') + ',' + opcity + ')'
    },
    checkprop(item) {
      this.propradio = item
      $('#tooltip_info' + this.chartData.index).hide(10)
      this.curprop = this.propslist.find(x => x.alias === item)

      this.initArea(this.curFloorID)
    },
    //重新绘制
    updatemap() {
      if (this.$refs['map3dref']) {
        this.map3d.setSize(this.$refs['map3dref'].offsetWidth, this.$refs['map3dref'].offsetHeight)
      }
    },
  },
  mounted() {
    let isMove = false
    // 鼠标拖拉隐藏
    window.addEventListener('mousedown', () => {
      isMove = true
    })
    window.addEventListener('mousemove', () => {
      if (isMove) {
        $('#tooltip_info' + this.chartData.index).fadeOut(300)
      }
    })
    window.addEventListener('mouseup', () => {
      isMove = false
    })

    let _this = this
    //浏览器变化 重新绘制图表
    window.addEventListener('resize', function() {
      // 变化后需要做的事
      _this.debounce()
    })
  },
}
</script>
<style lang="scss" scoped>
.map3d {
  position: relative;
  .map3dbox {
    width: 100%;
    height: 100%;
  }
  .map3dnone {
    width: 100%;
    height: 100%;
    display: flex;
    align-items: center;
    justify-content: center;
    .nomapbox {
      text-align: center;
      img {
        display: block;
        width: 60px;
        margin: 0 auto;
        margin-bottom: 10px;
      }
      span {
        font-size: 14px;
        color: #adb5bd;
      }
    }
  }
  .map3dchart {
    width: 100%;
    height: 100%;
    &.moreprop {
      height: calc(100% - 30px);
    }
  }
  .tooltip_info {
    display: none;
    position: absolute;
    left: 50%;
    top: 37%;
    transform: translate(-50%, -50%);
    min-width: 200px;
    max-width: 400px;
    background: rgba(0, 0, 0, 0.6);
    border-radius: 5px;
    padding: 5px 0;
    h3 {
      color: #fff;
      font-size: 14px;
      padding: 0 10px;
      line-height: 20px;
    }
    ul {
      li {
        color: #fff;
        font-size: 12px;
        line-height: 16px;
        margin: 5px 0;
        padding: 0 10px;
        display: flex;
        align-items: center;
        i {
          display: inline-block;
          width: 6px;
          height: 6px;
          @include high_bg1($highcolor-cheng);
          border-radius: 6px;
          margin-right: 5px;
        }
      }
    }
  }
  .mapset {
    position: absolute;
    right: 5px;
    bottom: 15px;
    text-align: center;
    .compass {
      width: 40px;
      height: 40px;
      margin-bottom: 8px;
      background: url('~@/assets/images/compass.svg') no-repeat 50%;
      background-size: 100%;
      cursor: pointer;
    }
    span {
      display: block;
      width: 26px;
      height: 26px;
      margin-left: 7px;
      @include high_color1($highcolor-cheng);
      font-size: 14px;
      margin-bottom: 8px;
      border-radius: 4px;
      text-align: center;
      line-height: 26px;
      box-shadow: 0px 0px 20px 0px rgba(0, 0, 0, 0.13);
      cursor: pointer;
    }
  }
}
.color-area {
  position: absolute;
  right: 15px;
  top: 15px;
  ul {
    display: flex;
    li {
      width: 12px;
      height: 12px;
      margin-left: 4px;
      position: relative;
      .min,
      .max {
        position: absolute;
        top: 14px;
        right: 0;
      }
      .min {
        left: 0;
      }
    }
  }
}
.propset {
  width: calc(100% - 30px);
  position: absolute;
  left: 15px;
  right: 15px;
  bottom: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  .propscroll {
    overflow-y: scroll;
    &::-webkit-scrollbar {
      height: 0px;
    }
  }
  .el-radio-group {
    display: flex;
    ::v-deep .el-radio__label {
      padding-left: 5px;
      @include theme_color2($theme-light);
    }
  }
  .prev_icon,
  .next_icon {
    line-height: 32px;
    cursor: pointer;
    i {
      color: #d8d8d8;
      &:hover {
        @include theme_color1($highcolor-cheng);
      }
    }
  }
  ul {
    display: flex;
    li {
      margin: 0 5px;
    }
  }
}
.floorChange {
  position: absolute;
  left: 5px;
  bottom: 35px;
  width: 45px;
  text-align: center;
  box-shadow: 0px 0px 8px 0px rgba(0, 0, 0, 0.08);
  border-radius: 8px;
  .infobox {
    display: flex;
    flex-direction: column;
    align-items: center;
  }
  .prev_icon,
  .next_icon {
    line-height: 32px;
    cursor: pointer;
    i {
      color: #d8d8d8;
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
  ul {
    max-height: 200px;
    overflow-y: scroll;
    &::-webkit-scrollbar {
      width: 0px;
    }
    li {
      font-size: 14px;
      color: #909399;
      cursor: pointer;
      text-align: center;
      &:hover {
        @include high_color1($highcolor-cheng);
      }
      & + .floorBtn {
        margin-top: 16px;
      }
      &.isActive {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}

[data-theme='dark'] {
  .mapset {
    span {
      box-shadow: 0px 0px 20px 0px rgba(255, 255, 255, 0.13);
    }
  }
  .floorChange {
    box-shadow: 0px 0px 8px 0px rgba(255, 255, 255, 0.08);
  }
}
</style>
