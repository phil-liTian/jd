<template>
  <div class="sumary-box">
    <div class="sumary-topitem">
      <div class="sumary-item">
        <div class="sumary-item-content">
          <div class="sumary-top">
            <div class="sumary-total mb-10">
              <span class="item-title">总微信粉丝数</span>
              <el-popover
                width="200"
                trigger="hover"
                content="截至昨日，商场的微信粉丝总数，数据基于微信接口获取"
              >
                <span class="iconfont icon-mark item-icontip" slot="reference"></span>
              </el-popover>
            </div>
            <div class="anysic-layout" v-bind:class="{ hide: !loading }">
              <div class="content-loading">
                <div class="el-loading-spinner">
                  <svg viewBox="25 25 50 50" class="circular">
                    <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                  </svg>
                </div>
              </div>
            </div>
            <div>
              <div class="sumary-middle" :class="{ hide: !isHasPermission }">
                <span class="sumary-number">{{ sumList[0].wx | filterA }}</span
                ><span class="sumary-text">个</span>
              </div>
              <div :class="{ hide: isHasPermission }">
                <div class="sumary-middle">
                  <span class="sumary-number">{{ asterisk }}</span>
                </div>
              </div>
              <div class="sumary-chart-layout" :class="{ hide: !noDataWx || !isHasPermission }">
                <div class="sumary-chart" id="wx-chart"></div>
              </div>
              <div
                class="sumary-chart sumary-chart-nodata"
                :class="{ hide: noDataWx && isHasPermission }"
              >
                <span>{{ isHasPermission ? "暂无数据" : "暂无权限查看" }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="sumary-item">
        <div class="sumary-item-content">
          <div class="sumary-top">
            <div class="sumary-total mb-10">
              <span class="item-title">积分使用数</span>
              <el-popover
                width="200"
                trigger="hover"
                content="截止昨日，本年度用户积分使用（积分消耗）的总数"
              >
                <span class="iconfont icon-mark item-icontip" slot="reference"></span>
              </el-popover>
            </div>
            <div class="anysic-layout" v-bind:class="{ hide: !loading }">
              <div class="content-loading">
                <div class="el-loading-spinner">
                  <svg viewBox="25 25 50 50" class="circular">
                    <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                  </svg>
                </div>
              </div>
            </div>
            <div>
              <div class="sumary-middle" :class="{ hide: !isHasPermission }">
                <span class="sumary-number">{{ sumList[1].score | filterA }}</span
                ><span class="sumary-text">积分</span>
              </div>
              <div :class="{ hide: isHasPermission }">
                <div class="sumary-middle">
                  <span class="sumary-number">{{ asterisk }}</span>
                </div>
              </div>
              <div class="sumary-chart-layout" :class="{ hide: !noDataScore || !isHasPermission }">
                <div class="sumary-chart" id="score-chart"></div>
              </div>
              <div
                class="sumary-chart sumary-chart-nodata"
                :class="{ hide: noDataScore && isHasPermission }"
              >
                <span>{{ isHasPermission ? "暂无数据" : "暂无权限查看" }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="sumary-item">
        <div class="sumary-item-content">
          <div class="sumary-top">
            <div class="sumary-total mb-10">
              <span class="item-title">券发放数</span>
              <el-popover width="200" trigger="hover" content="截止昨日，本年度商场发券总张数">
                <span class="iconfont icon-mark item-icontip" slot="reference"></span>
              </el-popover>
            </div>
            <div class="anysic-layout" v-bind:class="{ hide: !loading }">
              <div class="content-loading">
                <div class="el-loading-spinner">
                  <svg viewBox="25 25 50 50" class="circular">
                    <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                  </svg>
                </div>
              </div>
            </div>

            <div>
              <div class="sumary-middle" :class="{ hide: !isHasPermission }">
                <span class="sumary-number">{{ sumList[2].coupon | filterA }}</span
                ><span class="sumary-text">张</span>
              </div>
              <div :class="{ hide: isHasPermission }">
                <div class="sumary-middle">
                  <span class="sumary-number">{{ asterisk }}</span>
                </div>
              </div>
              <div class="sumary-chart-layout" :class="{ hide: !noDataCoupon || !isHasPermission }">
                <div class="sumary-chart" id="coupon-chart"></div>
              </div>
              <div
                class="sumary-chart sumary-chart-nodata"
                :class="{ hide: noDataCoupon && isHasPermission }"
              >
                <span>{{ isHasPermission ? "暂无数据" : "暂无权限查看" }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="sumary-topitem">
      <div class="sumary-item">
        <div class="sumary-item-content">
          <div class="sumary-top">
            <div class="sumary-total mb-10">
              <span class="item-title">会员总卡数</span>
              <el-popover
                width="200"
                trigger="hover"
                content="截止目前，商场”正常“状态的会员总数（不含冻结、删除状态的会员）"
              >
                <span class="iconfont icon-mark item-icontip" slot="reference"></span>
              </el-popover>
            </div>
            <div class="anysic-layout" v-bind:class="{ hide: !loading }">
              <div class="content-loading">
                <div class="el-loading-spinner">
                  <svg viewBox="25 25 50 50" class="circular">
                    <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                  </svg>
                </div>
              </div>
            </div>

            <div>
              <div class="sumary-middle" :class="{ hide: !isHasPermission }">
                <span class="sumary-number">{{ sumList[3].member | filterA }}</span
                ><span class="sumary-text">个</span>
              </div>
              <div :class="{ hide: isHasPermission }">
                <div class="sumary-middle">
                  <span class="sumary-number">{{ asterisk }}</span>
                </div>
              </div>
              <div class="sumary-chart-layout" :class="{ hide: !noDataMember || !isHasPermission }">
                <div class="sumary-chart" id="member-chart"></div>
              </div>
              <div
                class="sumary-chart sumary-chart-nodata"
                :class="{ hide: noDataMember && isHasPermission }"
              >
                <span>{{ isHasPermission ? "暂无数据" : "暂无权限查看" }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="sumary-item">
        <div class="sumary-item-content">
          <div class="sumary-top">
            <div class="sumary-total mb-10">
              <span class="item-title">车场缴费</span>
              <el-popover
                width="200"
                trigger="hover"
                content="截止昨日，本年度商场缴纳停车费的实收金额总和，包括线上缴费、无感停车（不含线下缴费）"
              >
                <span class="iconfont icon-mark item-icontip" slot="reference"></span>
              </el-popover>
            </div>
            <div class="anysic-layout" v-bind:class="{ hide: !loading }">
              <div class="content-loading">
                <div class="el-loading-spinner">
                  <svg viewBox="25 25 50 50" class="circular">
                    <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                  </svg>
                </div>
              </div>
            </div>
            <div>
              <div class="sumary-middle" :class="{ hide: !isHasPermission }">
                <span class="sumary-number">{{ sumList[4].park | filterA }}</span
                ><span class="sumary-text">元</span>
              </div>
              <div :class="{ hide: isHasPermission }">
                <div class="sumary-middle">
                  <span class="sumary-number">{{ asterisk }}</span>
                </div>
              </div>
              <div class="sumary-chart-layout" :class="{ hide: !noDataPark || !isHasPermission }">
                <div class="sumary-chart" id="park-chart"></div>
              </div>
              <div
                class="sumary-chart sumary-chart-nodata"
                :class="{ hide: noDataPark && isHasPermission }"
              >
                <span>{{ isHasPermission ? "暂无数据" : "暂无权限查看" }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div class="sumary-item">
        <div class="sumary-item-content">
          <div class="sumary-top">
            <div class="sumary-total mb-10">
              <span class="item-title">团购订单数</span>
              <el-popover
                width="200"
                trigger="hover"
                content="截止昨日，本年度商场团购支付成功的订单总笔数"
              >
                <span class="iconfont icon-mark item-icontip" slot="reference"></span>
              </el-popover>
            </div>
            <div class="anysic-layout" v-bind:class="{ hide: !loading }">
              <div class="content-loading">
                <div class="el-loading-spinner">
                  <svg viewBox="25 25 50 50" class="circular">
                    <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                  </svg>
                </div>
              </div>
            </div>
            <div>
              <div class="sumary-middle" :class="{ hide: !isHasPermission }">
                <span class="sumary-number">{{ sumList[5].tuan | filterA }}</span
                ><span class="sumary-text">个</span>
              </div>
              <div :class="{ hide: isHasPermission }">
                <div class="sumary-middle">
                  <span class="sumary-number">{{ asterisk }}</span>
                </div>
              </div>
              <div class="sumary-chart-layout" :class="{ hide: !noDataTuan || !isHasPermission }">
                <div class="sumary-chart" id="tuan-chart"></div>
              </div>
              <div
                class="sumary-chart sumary-chart-nodata"
                :class="{ hide: noDataTuan && isHasPermission }"
              >
                <span>{{ isHasPermission ? "暂无数据" : "暂无权限查看" }}</span>
              </div>
            </div>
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
import { TitleComponent, TooltipComponent, GridComponent } from "echarts/components";
// 引入 Canvas 渲染器，注意引入 CanvasRenderer 或者 SVGRenderer 是必须的一步
import { CanvasRenderer } from "echarts/renderers";

// 注册必须的组件
echarts.use([TitleComponent, TooltipComponent, GridComponent, BarChart, LineChart, CanvasRenderer]);
import { getCount, getCountGroup, isHasPermission } from "@/api/home/index";
export default {
  name: "Sumary",
  props: ["mallid"],
  data() {
    return {
      sumList: [
        { wx: "0" },
        { score: "0" },
        { coupon: "0" },
        { member: "0" },
        { park: "0" },
        { tuan: "0" }
      ],
      sumOptions: [],
      options2: {
        tooltip: {
          trigger: "axis",
          axisPointer: {
            type: "cross",
            label: {
              backgroundColor: "#6a7985"
            }
          }
        },
        grid: {
          left: 0,
          right: 0
        },

        xAxis: {
          type: "category",
          //boundaryGap: false, //两边留白
          axisLine: {
            show: false
          }
        },
        yAxis: {
          type: "value",
          splitLine: { show: false },
          axisLabel: {
            show: false
          }
        },
        series: [
          {
            data: [820, 932, 901, 934, 1290, 1330, 1320],
            type: "bar",
            itemStyle: {
              color: "#409EFF"
            }
          }
        ]
      },
      options3: {
        tooltip: {
          trigger: "axis",
          axisPointer: {
            type: "cross",
            label: {
              backgroundColor: "#6a7985"
            }
          }
        },
        grid: {
          left: 0,
          right: 0
        },
        xAxis: {
          type: "category",
          boundaryGap: false, //两边留白
          axisLine: {
            show: false
          }
        },
        yAxis: {
          type: "value",
          splitLine: { show: false },
          axisLabel: {
            show: false
          }
        },
        series: [
          {
            data: [1111, 100, 200, 300, 400, 500, 600],
            emphasis: {
              focus: "series"
            },
            type: "line",
            smooth: true,
            showSymbol: false,
            lineStyle: {
              color: "#409EFF"
            },
            areaStyle: {
              color: "#cceafe",
              borderWidth: 20
            }
          }
        ]
      },
      options1: {
        tooltip: {
          trigger: "axis",
          axisPointer: {
            type: "cross",
            label: {
              backgroundColor: "#6a7985"
            }
          }
        },
        grid: {
          left: "0",
          right: "0"
        },
        xAxis: [
          {
            type: "category",
            boundaryGap: false,
            data: [],
            axisLine: {
              show: false
            }
          }
        ],
        yAxis: {
          type: "value",
          splitLine: { show: false },
          axisLabel: {
            show: false
          }
        },
        series: [
          {
            name: "Line 1",
            type: "line",
            stack: "总量",
            smooth: true,
            lineStyle: {
              color: "#409EFF"
            },
            showSymbol: false,
            areaStyle: {
              color: "#cceafe"
            },
            emphasis: {
              focus: "series"
            },
            data: [1333, 2343, 54545, 14000, 25000, 4520, 10000, 75210, 14521, 12345]
          }
        ]
      },
      s_index: 0,
      c_index: 0,
      isHasPermission: true,
      asterisk: "",
      noDataWx: true,
      noDataScore: true,
      noDataCoupon: true,
      noDataMember: true,
      noDataPark: true,
      noDataTuan: true,
      loading: false
    };
  },
  created() {},
  mounted() {
    this.IsHasPermissionData();
  },
  filters: {
    filterA: function (num) {
      let reg = /\d{1,3}(?=(\d{3})+$)/g;
      return (num + "").replace(reg, "$&,");
    }
  },
  methods: {
    IsHasPermissionData() {
      let MallID = this.mallid;
      isHasPermission({ MallID }).then(res => {
        // let res = {
        //   isHasPermission:false
        // }
        if (res.isHasPermission) {
          this.isHasPermission = res.isHasPermission;
          this.getCountData();
          this.getCountGroupData();
        } else {
          this.isHasPermission = false;
          this.asterisk = "******";
        }
      });
    },
    getCountData() {
      let _this = this;
      let index = this.s_index;
      let MallID = this.mallid;
      let Type = index + 1;
      getCount({ MallID, Type }).then(res => {
        if (res.m == 1) {
          let result = res.d;
          for (var i in _this.sumList[index]) {
            _this.sumList[index][i] = result ? Math.abs(result) : 0;
          }
          index++;
          _this.s_index = index;
          if (index < _this.sumList.length) {
            _this.getCountData();
          }
        }
      });
    },
    getCountGroupData() {
      this.loading = true;
      let _this = this;
      let index = this.c_index;
      let MallID = this.mallid;
      let Type = index + 1;
      getCountGroup({ MallID, Type }).then(res => {
        this.loading = false;
        if (res.m == 1) {
          let result = res.d;
          let rows = result.rows;
          let data = [];
          rows.forEach((item, index) => {
            data.push(Math.abs(item.m0));
          });
          switch (Type) {
            case 1:
              if (data.length > 0) {
                _this.options1.series[0].data = data;
                _this.sumOptions = JSON.parse(JSON.stringify(_this.options1));
                let wxChart = echarts.init(document.getElementById("wx-chart"));
                wxChart.setOption(_this.sumOptions);
              } else {
                this.noDataWx = false;
              }
              break;
            case 2:
              if (data.length > 0) {
                _this.options1.series[0].data = data;
                _this.sumOptions = JSON.parse(JSON.stringify(_this.options1));
                let scoreChart = echarts.init(document.getElementById("score-chart"));
                scoreChart.setOption(_this.sumOptions);
              } else {
                this.noDataScore = false;
              }
              break;
            case 3:
              if (data.length > 0) {
                _this.options2.series[0].data = data;
                _this.sumOptions = JSON.parse(JSON.stringify(_this.options2));
                let couponChart = echarts.init(document.getElementById("coupon-chart"));
                couponChart.setOption(_this.sumOptions);
              } else {
                this.noDataCoupon = false;
              }
              break;
            case 4:
              if (data.length > 0) {
                _this.options3.series[0].data = data;
                _this.sumOptions = JSON.parse(JSON.stringify(_this.options3));
                let memberChart = echarts.init(document.getElementById("member-chart"));
                memberChart.setOption(_this.sumOptions);
              } else {
                this.noDataMember = false;
              }
              break;
            case 5:
              if (data.length > 0) {
                _this.options3.series[0].data = data;
                _this.sumOptions = JSON.parse(JSON.stringify(_this.options3));
                let parkChart = echarts.init(document.getElementById("park-chart"));
                parkChart.setOption(this.sumOptions);
              } else {
                this.noDataPark = false;
              }
              break;
            case 6:
              if (data.length > 0) {
                _this.options3.series[0].data = data;
                _this.sumOptions = JSON.parse(JSON.stringify(_this.options3));
                let tuanChart = echarts.init(document.getElementById("tuan-chart"));
                tuanChart.setOption(this.sumOptions);
              } else {
                this.noDataTuan = false;
              }
              break;
          }
        } else {
          this.loading = false;
          switch (Type) {
            case 1:
              this.noDataWx = false;

              break;
            case 2:
              this.noDataScore = false;

              break;
            case 3:
              this.noDataCoupon = false;

              break;
            case 4:
              this.noDataMember = false;

              break;
            case 5:
              this.noDataPark = false;

              break;
            case 6:
              this.noDataTuan = false;

              break;
          }
        }
        index++;
        _this.c_index = index;
        if (index < _this.sumList.length) {
          _this.getCountGroupData();
        } else {
          this.loading = false;
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.anysic-layout {
  width: 100%;
  height: 130px;

  .content {
    text-align: center;
    margin: 0 auto;
    .text {
      margin-top: 10px;
      color: #999;
    }
  }
  .content-loading {
    position: relative;
    height: 130px;
  }
}
.sumary-box {
  padding-top: 20px;
  .sumary-topitem {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-around;
  }
}
.sumary-item {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  flex: 1;
  padding: 20px 30px;
  border: 1px solid #e4e7ed;
  border-radius: 4px !important;
  margin-left: 30px;
  margin-bottom: 20px;
  min-width: 200px;

  .sumary-item-content {
    height: 141px;
    overflow: hidden;
  }
  .sumary-total {
    display: flex;
    justify-content: space-between;
  }
  .sumary-chart-layout {
    overflow: hidden;
    margin-top: 16px;
  }
  .sumary-chart {
    //width: 402px;
    height: 70px;
  }
  .sumary-chart-nodata {
    text-align: center;
    color: #909399;
    span {
      margin-top: 20px;
      display: inline-block;
      padding-top: 40px;
      background: transparent
        url(https://i1.mallcoo.cn/sp_mall/66x32f60-0cc7-44f0-84a7-abecd5897233.png) no-repeat center
        top;
      background-size: 47px 33px;
      font-size: 10px;
    }
  }
  .item-tip {
    display: inline-block;
    width: 16px;
    height: 16px;
    text-align: center;
    line-height: 14px;
    border: 1px solid #c0c4cc;
    color: #c0c4cc;
    cursor: pointer;
    font-size: 13px;
    border-radius: 50% !important;
  }
  .item-icontip {
    color: #c0c4cc;
    cursor: pointer;
    font-size: 18px;
  }
  .item-title {
    color: #909399;
    font-size: 14px;
  }
  .sumary-number {
    font-size: 28px;
    color: #303133;
    margin-right: 5px;
    font-weight: bold;
  }
  .sumary-percent {
    display: flex;
    justify-content: space-between;
    align-items: center;
    .bottom-line {
      display: flex;
      align-items: center;
      .line-text {
        font-size: 14px;
        color: #909399;
      }
      .line-number {
        font-size: 14px;
        color: #303133;
        margin-left: 2px;
      }
    }
  }
  .sumary-text {
    font-size: 14px;
    color: #303133;
  }
  .line-greenicon {
    display: inline-block;
    width: 0;
    height: 0;
    margin-top: 6px;
    border-width: 5px;
    border-style: solid;
    border-color: #67c23a transparent transparent transparent;
  }

  .line-redicon {
    display: inline-block;
    width: 0;
    height: 0;
    margin-top: 6px;
    border-width: 5px;
    border-style: solid;
    border-color: #f56c6c transparent transparent transparent;
  }
}
.sumary-item:first-child {
  margin-left: 15px;
}

.hidden {
  visibility: hidden;
}
</style>
