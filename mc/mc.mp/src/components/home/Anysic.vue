<template>
  <div class="app-box">
    <div class="app-box-title anysic-box-title">
      <span class="anysic-titleleft">趋势分析</span>
      <div class="anysic-titleright">
        <span
          :class="index == anysicactive ? 'title-item active' : 'title-item'"
          v-for="(item, index) in anysictab"
          :key="item.id"
          @click="anysictabHandle(index)"
        >
          {{ item.name }}
        </span>
        <span class="title-item date-item">
          <el-date-picker
            v-model="anysictime"
            type="daterange"
            range-separator="―"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :default-time="['00:00:00', '23:59:59']"
            @change="changeHandle"
          >
          </el-date-picker
        ></span>
      </div>
    </div>
    <div class="app-box-con app-box-con-pt10">
      <div class="anysic-box-con">
        <div class="anysic-tab">
          <span
            :class="index == tabsactive ? 'tab-item active' : 'tab-item'"
            v-for="(item, index) in tabs"
            :key="item.id"
            @click="tabsHandle(index)"
          >
            {{ item.name }}
          </span>
        </div>
        <div class="anysic-tabcon">
          <div class="anysic-layout" v-bind:class="{ hide: !loading }">
            <div class="content-loading">
              <div class="el-loading-spinner">
                <svg viewBox="25 25 50 50" class="circular">
                  <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                </svg>
              </div>
            </div>
          </div>
          <div class="anysic-layout" v-bind:class="{ hide: hasData }">
            <div class="content">
              <img src="https://i1.mallcoo.cn/sp_mall/6aw3p678-6255-4f35-8a49-047c9536f6f0.png" />
              <div class="text">
                {{ msg }}
              </div>
            </div>
          </div>
          <div
            class="anysic-in"
            style="min-wdith: 100%; width: 100%"
            v-bind:class="{ hidden: !hasData }"
          >
            <div
              id="echartscontainer"
              ref="echartscontainer"
              style="width: 100%; height: 355px"
            ></div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
// 引入 echarts 核心模块，核心模块提供了 echarts 使用必须要的接口。
import * as echarts from "echarts/core";
// 引入柱状图图表，图表后缀都为 Chart
import { BarChart, LineChart } from "echarts/charts";
// 引入提示框，标题，直角坐标系组件，组件后缀都为 Component
import {
  TitleComponent,
  TooltipComponent,
  GridComponent,
  LegendComponent
} from "echarts/components";
// 引入 Canvas 渲染器，注意引入 CanvasRenderer 或者 SVGRenderer 是必须的一步
import { CanvasRenderer } from "echarts/renderers";

// 注册必须的组件
echarts.use([
  TitleComponent,
  TooltipComponent,
  GridComponent,
  BarChart,
  LineChart,
  CanvasRenderer,
  LegendComponent
]);
import { getCountGroupByDate, isHasPermission } from "@/api/home/index";
import DateUtil from "@/utils/dateUtil";
export default {
  name: "Anysic",
  props: ["mallid"],
  data() {
    return {
      props: {
        mallID: {
          type: Number,
          default: ""
        }
      },
      loading: false,
      anysictab: [
        { id: 0, name: "昨日" },
        { id: 1, name: "本周" },
        { id: 2, name: "本月" },
        { id: 3, name: "全年" }
      ],
      anysicactive: "-1",
      anysictime: "",
      tabsactive: 0,
      tabs: [
        { id: 0, name: "用户" },
        { id: 1, name: "会员" },
        { id: 2, name: "卡券" },
        { id: 3, name: "停车场" },
        { id: 4, name: "团购" },
        { id: 5, name: "活动" },
        { id: 6, name: "优惠" }
      ],
      options: {
        color: ["#409EFF", "#91cc75"],
        tooltip: {
          trigger: "axis",
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: "line" // 默认为直线，可选为：'line' | 'shadow'
          },
          label: {
            backgroundColor: "#6a7985"
          }
        },
        legend: {
          top: 30,
          data: []
        },
        grid: {
          top: 80,
          bottom: 50
        },
        xAxis: {
          type: "category",
          data: [],
          boundaryGap: false, //两边留白
          axisLine: {
            show: false
          }
        },
        yAxis: {
          type: "value",
          boundaryGap: false, //两边留白
          axisLine: {
            show: false
          }
        },
        series: [
          {
            name: "",
            data: [],
            type: "line",
            smooth: true,
            areaStyle: {
              color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
                {
                  offset: 0,
                  color: "#cceafe"
                },
                {
                  offset: 1,
                  color: "#fff"
                }
              ])
            }
          }
        ]
      },
      cloneOptions: {},
      c_index: 0,
      t_index: 0,
      StartTime: "",
      EndTime: "",
      hasData: false,
      isHasPermission: false,
      msg: ""
    };
  },
  created() {
    this.IsHasPermissionData();
    this.tabsHandle(0);
  },
  mounted() {
    const start = new Date();
    start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
    const end = new Date();
    this.anysictime = [start, end];
    this.StartTime = start.toLocaleDateString();
    this.EndTime = end.toLocaleDateString();
  },
  methods: {
    IsHasPermissionData() {
      let MallID = this.mallid;
      isHasPermission({ MallID }).then(res => {
        if (res.isHasPermission) {
          this.isHasPermission = res.isHasPermission;
          this.msg = "暂无数据";
        } else {
          this.isHasPermission = false;
          this.msg = "暂无权限查看，请联系商场管理员";
        }
      });
    },
    getCountGroupByDateData(index = 0) {
      this.loading = true;
      let _this = this;
      let MallID = this.mallid;
      let Type = index + 1;
      let StartTime = this.StartTime;
      let EndTime = this.EndTime;
      getCountGroupByDate({ MallID, Type, StartTime, EndTime }).then(res => {
        if (res.m == 1) {
          let result = res.d;
          if (result.rows.length > 0) {
            _this.hasData = true;
            let rows = result.rows;
            let columns = result.columns;
            let data = [];
            let xdata = [];
            let legendData = columns[1].title;
            rows.forEach((item, index) => {
              xdata.push(item.g0);
              data.push(item.m0);
            });
            if (Type == 3) {
              var cloneOption = JSON.parse(JSON.stringify(_this.options));
              cloneOption.xAxis.data = xdata;
              cloneOption.legend.data = [];
              cloneOption.legend.data.push(legendData);
              cloneOption.series[0].name = legendData;
              cloneOption.series[0].data = data;
              _this.cloneOptions = cloneOption;
            } else if (Type == 4) {
              var cloneOption = JSON.parse(JSON.stringify(_this.cloneOptions));
              cloneOption.legend.data.push(legendData);
              let xAxisData = cloneOption.xAxis.data;
              let newXAxisData = [];
              xAxisData.forEach(item => {
                let newItem = parseInt(item.replace("-", "").replace("-", ""));
                newXAxisData.push(newItem);
              });
              xdata.forEach(item => {
                let newItem = parseInt(item.replace("-", "").replace("-", ""));
                newXAxisData.push(newItem);
              });

              let newArr = [...new Set(newXAxisData)];
              let newArrSort = newArr.sort();
              let newSeries = [];
              let seriesData = cloneOption.series[0].data;
              newArrSort.forEach((item, index) => {
                let t = false;
                let i = 0;
                xAxisData.forEach((item2, index2) => {
                  let newItem = parseInt(item2.replace("-", "").replace("-", ""));
                  if (item == newItem) {
                    t = true;
                    i = index2;
                  }
                });
                if (t) {
                  newSeries.push(seriesData[i]);
                } else {
                  newSeries.push(0);
                }
              });

              let newSeriesXdata = [];
              newArrSort.forEach((item, index) => {
                let t = false;
                let i = 0;
                xdata.forEach((item2, index2) => {
                  let newItem = parseInt(item2.replace("-", "").replace("-", ""));
                  if (item == newItem) {
                    t = true;
                    i = index2;
                  }
                });
                if (t) {
                  newSeriesXdata.push(data[i]);
                } else {
                  newSeriesXdata.push(0);
                }
              });
              console.log(newSeriesXdata);
              let newArrSortFomart = [];
              newArrSort.forEach(item => {
                let newItem = item.toString();
                let newStr =
                  newItem.substr(0, 4) + "-" + newItem.substr(4, 2) + "-" + newItem.substr(6, 2);
                newArrSortFomart.push(newStr);
              });
              cloneOption.xAxis.data = newArrSortFomart;
              cloneOption.series[0].data = newSeries;
              let o = JSON.parse(JSON.stringify(cloneOption.series[0]));
              o.name = legendData;
              o.data = newSeriesXdata;
              cloneOption.series.push(o);
              _this.cloneOptions = cloneOption;
              setTimeout(() => {
                var myChart = echarts.init(document.getElementById("echartscontainer"));
                var options = JSON.parse(JSON.stringify(_this.cloneOptions));
                console.log(options);
                myChart.clear();
                myChart.setOption(options);
                this.loading = false;
              }, 100);
            } else {
              var cloneOption = JSON.parse(JSON.stringify(_this.options));
              cloneOption.xAxis.data = xdata;
              cloneOption.legend.data = [];
              cloneOption.legend.data.push(legendData);
              cloneOption.series[0].name = legendData;
              cloneOption.series[0].data = data;
              _this.cloneOptions = cloneOption;
              setTimeout(() => {
                var myChart = echarts.init(document.getElementById("echartscontainer"));
                var options = JSON.parse(JSON.stringify(_this.cloneOptions));
                console.log(options);
                myChart.clear();
                myChart.setOption(options);
                this.loading = false;
              }, 100);
            }
          } else {
            this.loading = false;
            _this.hasData = false;
          }
        } else {
          this.loading = false;
          _this.hasData = false;
        }

        if (Type == 3) {
          _this.getCountGroupByDateData(3);
        }
      });
    },

    anysictabHandle(index) {
      this.anysicactive = index;
      if (this.isHasPermission) {
        this.anysictime = [];
        if (index == 0) {
          let start = DateUtil.DateUtil.getStartDayOfYesToday();
          let end = DateUtil.DateUtil.getStartDayOfYesToday();

          this.StartTime = start;
          this.EndTime = end;
        } else if (index == 1) {
          let start = DateUtil.DateUtil.getStartDayOfWeek();
          let end = DateUtil.DateUtil.getNowDay();

          this.StartTime = start;
          this.EndTime = end;
        } else if (index == 2) {
          let start = DateUtil.DateUtil.getStartDayOfMonth();
          let end = DateUtil.DateUtil.getNowDay();

          this.StartTime = start;
          this.EndTime = end;
        } else if (index == 3) {
          let start = DateUtil.DateUtil.getStartDayOfYear();
          let end = DateUtil.DateUtil.getNowDay();
          console.log(start, end);
          this.StartTime = start;
          this.EndTime = end;
        }
        this.anysictime = [this.StartTime, this.EndTime];
        this.getCountGroupByDateData(this.t_index);
      } else {
      }
    },
    tabsHandle(index) {
      let MallID = this.mallid;
      isHasPermission({ MallID }).then(res => {
        if (res.isHasPermission) {
          if (index < 3) {
            this.t_index = index;
            this.getCountGroupByDateData(index);
          } else if (index >= 3) {
            this.t_index = index + 1;
            this.getCountGroupByDateData(index + 1);
          }
        }
      });
      this.tabsactive = index;
    },
    changeHandle() {
      if (this.isHasPermission) {
        let a = this.anysictime;
        this.StartTime = a[0].toLocaleDateString();
        this.EndTime = a[1].toLocaleDateString();
        console.log(this.anysictime);
        this.getCountGroupByDateData(this.t_index);
        // this.anysicactive = 10;
      }
    }
  }
};
</script>
<style scoped lang="scss">
.anysic-titleleft {
  font-size: 16px;
}
.anysic-box-title {
  line-height: 40px;
  border-bottom: 0 none;
  padding: 0px 15px;
  .title-item {
    color: #303133;
    font-size: 14px;
    margin: 0px 10px;
    cursor: pointer;
  }
  .date-item {
    margin-right: 0px;
  }
  .active {
    color: #409eff;
  }
}
.anysic-box-con {
  display: flex;
  border: 1px solid #e4e7ed;
  border-radius: 4px !important;

  .anysic-tab {
    width: 90px;
    .tab-item {
      display: block;
      width: 70px;
      height: 30px;
      line-height: 30px;
      text-align: center;
      font-size: 16px;
      color: #303133;
      margin: 14px 10px;
      cursor: pointer;

      &.active {
        color: #fff;
        background: #409eff;
        border-radius: 18px !important;
      }
    }
  }
  .anysic-tabcon {
    border-left: 1px solid #e4ede7;
    flex-grow: 1;
    height: 355px;
    overflow: hidden;
  }
}
.anysic-layout {
  width: 100%;
  height: 355px;

  .content {
    text-align: center;
    margin: 0 auto;
    padding-top: 120px;
    .text {
      margin-top: 10px;
      color: #999;
    }
  }
  .content-loading {
    position: relative;
    height: 335px;
  }
}
.anysic-in div {
  width: 100% !important;
}
.hidden {
  visibility: hidden;
}
::v-deep .el-range-separator {
  width: 8% !important;
}
.app-box-con-pt10 {
  padding-top: 10px !important;
}
</style>
