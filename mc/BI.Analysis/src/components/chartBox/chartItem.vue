<template>
  <div class="item">
    <div v-if="chartoption.chartSetting.type === 'funnel'">
      <div v-if="funnelname != '总体'" class="checkfunnel">
        <el-popover v-model="funnelvisible" popper-class="funnel-popover thmemBottomMenu" placement="bottom-start" title="" width="200" trigger="click">
          <input type="text" v-model="funnelFilter" placeholder="搜索" @keyup="filterWord" />
          <el-radio-group v-model="funnelradio" @change="funnelChange">
            <el-radio v-for="(item, idx) in showtotal" :label="idx" :key="idx">{{ item.title }}</el-radio>
          </el-radio-group>
          <el-button class="checkname" type="text" slot="reference">共{{ showtotal.length }}组 <i class="el-icon-arrow-down"></i></el-button>
        </el-popover>
      </div>
      <div class="funnelTop">
        <div class="tit">
          转化率
        </div>
        <div class="funnelname" v-if="funnelname != '总体'">( {{ funnelname }}:{{ funneldimension }} )</div>
        <b v-text="funnelrate"></b>
      </div>
    </div>
    <div
      :ref="'echartitem' + resdata.index"
      style="width: 100%; height: 100%;"
      :style="{ height: chartoption.chartSetting.type === 'funnel' ? (funnelname != '总体' ? 'calc(100% - 75px)' : 'calc(100% - 55px)') : '100%' }"
    ></div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
let myChart = ''
export default {
  props: ['resdata', 'chartoption'],
  data() {
    return {
      funnelradio: 0,
      funnelFilter: '',
      funnelvisible: false,
      funnelname: '',
      funneldimension: '',
      funnelrate: '',

      filterWord: '',
    }
  },
  created() {
    this.init()
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  watch: {
    // 监控左侧菜单开关 重绘图表
    closeLeft: function() {
      let _this = this
      if (_this.$refs['echartitem' + _this.resdata.index]) {
        setTimeout(() => {
          _this.$echarts.init(_this.$refs['echartitem' + _this.resdata.index]).resize()
        }, 300)
      }
    },
  },
  methods: {
    drawChart() {
      // 基于准备好的dom，初始化echarts实例
      if (!this.$refs['echartitem' + this.resdata.index]) {
        return false
      }
      myChart = this.$echarts.init(this.$refs['echartitem' + this.resdata.index], null, { renderer: 'svg' })
      // 绘制图表
      // this.resdata.option.color = this.resdata.chartColorV2
      this.setAxis()
      myChart.setOption(this.resdata.option)
      //如果是关系图
      if (this.resdata.option.series && this.resdata.option.series.type == 'graph') {
        myChart.on('mouseover', function(data) {
          // 取消节点连接线触发效果
          if (data.dataType == 'edge') {
            myChart.dispatchAction({
              type: 'unfocusNodeAdjacency',
              seriesIndex: 0,
            })
          }
        })
      }
    },
    setAxis() {},
    init() {
      if (this.chartoption.chartSetting.type === 'funnel') {
        this.funnelname = this.resdata.option.funnelTips.name
        this.funnelrate = this.resdata.option.total[0].value
        this.showtotal = JSON.parse(JSON.stringify(this.resdata.option.total))
        this.funneldimension = this.resdata.option.total[0].title
      }
    },

    funnelChange(item) {
      let seriesdata = []
      let ser = {
        type: 'funnel',
        data: [],
        top: 26,
        bottom: 20,
      }
      this.resdata.option.columns.forEach(x => {
        if (x.usage == 'Measure') {
          let list = {
            name: x.title,
            value: this.resdata.option.total[item][x.alias],
          }
          ser.data.push(list)
        }
      })
      this.funneldimension = this.resdata.option.total[item].title

      seriesdata.push(ser)

      this.resdata.option.series = seriesdata
      myChart.setOption(this.resdata.option, true)

      this.funnelname = this.resdata.option.funnelTips.name
      this.funnelrate = this.resdata.option.total[item].value

      this.funnelvisible = false
    },
  },
  mounted() {
    let _this = this
    window.onresize = () => {
      if (_this.$refs['echartitem' + _this.resdata.index]) {
        _this.$echarts.init(_this.$refs['echartitem' + _this.resdata.index]).resize()
      }
    }
    _this.$nextTick(() => {
      _this.drawChart()
    })
  },
  // beforeDestroy() {
  //   const myChart2 = this.$echarts.init(this.$refs['echartitem' + this.resdata.index])
  //   myChart2.clear()
  // },
  destroyed() {
    window.onresize = null
  },
}
</script>

<style lang="scss" scoped>
.item {
  width: 100%;
  height: 100%;

  .checkfunnel {
    position: relative;
    .checkname {
      position: absolute;
      top: -10px;
    }
    .el-button--text {
      color: #adb5bd;
    }
  }

  .funnelTop {
    text-align: center;
    .tit {
      display: inline-block;
      position: relative;
      font-size: 14px;
    }
    .funnelname {
      display: block;
      white-space: nowrap;
      font-size: 14px;
      color: #adb5bd;
      transform: scale(0.9);
    }
    b {
      display: block;
      font-size: 32px;
      font-family: newfont1;
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
<style lang="scss">
.funnel-popover {
  > input {
    line-height: 24px;
    margin-bottom: 10px;
    padding-left: 10px;
    outline: none;
    // @include theme_color2($theme-dark);
    // @include theme_border_color($theme-border-light);
    // @include theme_bg1($theme-light);
  }
  .el-radio-group {
    width: 100%;
    max-height: 250px;
    overflow: auto;
    .el-radio {
      display: block;
      margin: 5px 0;
      // @include theme_color2($theme-dark);
    }
  }
}
</style>
