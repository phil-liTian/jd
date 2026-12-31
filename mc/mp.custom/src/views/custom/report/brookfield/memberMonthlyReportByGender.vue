<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div>
          <el-button>
            <router-link :to="{ path: 'brookfieldMemberMonthlyReport', query: { mallId: this.mallId } }">
              会员运营概览
            </router-link>
          </el-button>
          <el-button disabled type="primary">
            <router-link :to="{ path: 'brookfieldMemberMonthlyReportByGender', query: { mallId: this.mallId } }">
              会员画像-性别属性
            </router-link>
          </el-button>
          <el-button>
            <router-link :to="{ path: 'brookfieldMemberMonthlyReportByAge', query: { mallId: this.mallId } }">
              会员画像-年龄属性
            </router-link>
          </el-button>
          <el-button>
            <router-link :to="{ path: 'brookfieldMemberMonthlyReportBonus', query: { mallId: this.mallId } }">
              会员积分情况概览
            </router-link>
          </el-button>
        </div>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" label-width="180px">
            <el-form-item label="报表日期：">
              <el-date-picker value-format="yyyy-MM" v-model="reportMonth" type="month" :picker-options="pickerOptions"
                style="width:110px">
              </el-date-picker>
              <el-button type="primary" @click="loadReport()" round>查 询</el-button>
            </el-form-item>
            <el-form-item> </el-form-item>
          </el-form>
        </div>
        <div class="mg-report-box">
          <div class="report-grid">
            <div class="report-left">
              <div id="chartA" class="chart" style="width:1000px;height:500px;"></div>
            </div>
            <div class="report-right">
              <div class="report-item">
                <div class="title">累积未知性别会员</div>
                <div class="content">
                  <div class="value">{{ totalUnknownCount.toLocaleString() }}</div>
                  <div class="vs">
                    <div class="value">{{ totalUnknownRate }}</div>
                    <div class="title">占会员总数</div>
                  </div>
                </div>
              </div>
              <div class="report-item">
                <div id="chartB" class="chart" style="width:500px;height:400px;"></div>
              </div>
            </div>
          </div>
          <div class="chartBox"></div>
          <el-table :data="reportData" :key="tableKey" v-if="false">
            <el-table-column prop="MallName" width="" label="项目"></el-table-column>
            <el-table-column prop="TotalCount" width="" label="总人数"></el-table-column>
            <el-table-column prop="Gender" width="" label="性别"></el-table-column>
          </el-table>
          <!-- @current-change="changePage(table, $event)"
                        @size-change="changePageSize(table, $event)" -->
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import * as echarts from "echarts";
import { getBrookfieldGroupMemberGender } from "@/api/report-api";

export default {
  components: {},
  data() {
    return {
      reportMonth: this.$moment().format("yyyy-MM-01"),
      pickerOptions: {
        disabledDate(date) {
          if (date < new Date() && date >= new Date(2023, 0, 1)) {
            return false;
          }
          return true;
        }
      },
      tableKey: null,
      formData: {
        startTime: null,
        endTime: null
      },
      reportData: [],
      //reportDic: {},
      chartA: {},
      chartB: {},
      totalUnknow: 0,
      genders: ["男", "女", "未知"]
      //totalUnknownCount: 0,
      //totalUnknownRate: 0,
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    reportDic: function () {
      let res = {};
      this.reportData.forEach(o => {
        if (!res[o.Gender]) {
          res[o.Gender] = 0;
        }
        res[o.Gender] += Number(o.TotalCount);
      });
      return res;
    },
    chartAData: function () {
      let res = [];
      let dic = {};
      if (this.reportData) {
        this.reportData.forEach(o => {
          if (this.genders.indexOf(o.Gender) < 0) {
            this.genders.push(o.Gender);
          }
        });
        this.reportData.forEach(o => {
          let item = dic[o.MallName];
          if (!item) {
            item = { mall: o.MallName };
            this.genders.forEach(g => {
              item[g] = 0;
            });
            dic[o.MallName] = item;
          }
          item[o.Gender] = o.TotalCount;
          // if (o.Gender === '未知') {
          //     this.totalUnknow += o.TotalCount;
          // }
        });
        if (dic) {
          Object.keys(dic).forEach(o => {
            let item = dic[o];
            //计算占比
            let total = 0;
            this.genders.forEach(g => {
              if (item[g]) {
                total += item[g];
              }
            });
            item.total = total;
            item["未知_Rate"] = this.getRate(item["未知"] * 100, total, 2);
            res.push(item);
          });
        }
      }
      res.sort((a, b) => {
        return b["未知_Rate"] - a["未知_Rate"];
      });
      return res;
    },
    chartASeries: function () {
      let res = [];
      this.genders.forEach(o => {
        let item = {
          //label: { show: true, position: 'top' },
          name: o,
          type: "bar",
          barWidth: "20%",
          encode: { x: "mall", y: o }
        };
        res.push(item);
      });
      res.push({
        color: ["#0f3557"],
        label: { show: true, position: "top", formatter: "{@未知_Rate}%" },
        name: "未知占比",
        type: "line",
        yAxisIndex: 1,
        encode: { x: "mall", y: "未知_Rate" }
      });
      return res;
    },
    chartBData: function () {
      let res = [];
      if (this.reportDic) {
        this.genders.forEach(g => {
          if (this.reportDic[g]) {
            res.push({
              gender: g,
              count: this.reportDic[g]
            });
          }
        });
      }
      return res;
    },
    totalUnknownCount: function () {
      if (this.reportDic && this.reportDic["未知"]) {
        return this.reportDic["未知"];
      }
      return 0;
    },
    totalUnknownRate: function () {
      if (this.reportDic) {
        let total = 0;
        Object.keys(this.reportDic).forEach(o => {
          total += this.reportDic[o];
        });
        return this.toPercent(this.getRate(this.reportDic["未知"], total));
      }
      return "-";
    }
  },
  watch: {
    reportMonth: function (newval, oldval) {
      this.setDate(newval);
    }
  },
  async mounted() {
    // getMemberCount(this.formData).then(res => {
    //     //console.log(res);
    //     if (res.d != null) {
    //         this.reportData = res.d;
    //     } else {
    //         this.reportData = [];
    //     }
    // });
    this.setDate(this.reportMonth);
    this.loadReport();
  },
  methods: {
    setDate: function (val) {
      let date = this.$moment(val);
      date = this.$moment(date.format("yyyy-MM-01"));
      this.formData.startTime = date.format("yyyy-MM-01");
      this.formData.endTime = date
        .add(1, "month")
        .add(-1, "days")
        .format("yyyy-MM-DD");
    },
    loadReport: async function () {
      await this.getList();
      this.initChartA();
      this.loadChartA();
      this.initChartB();
      this.loadChartB();
    },
    getList: async function () {
      await getBrookfieldGroupMemberGender(this.formData).then(res => {
        if (res.d != null) {
          this.reportData = res.d;
          // this.reportData.forEach(o => {
          //     if (!this.reportDic[o.Gender]) {
          //         this.reportDic[o.Gender] = 0;
          //     }
          //     this.reportDic[o.Gender] += Number(o.TotalCount);
          // })
        }
      });
    },
    loadCharts: function () { },
    tablePageChange: function (val) {
      this.table.pageIndex = val;
    },
    tableSizeChange: function (val) {
      this.table.pageSize = val;
    },
    toPercent: function (val) {
      console.log(val);
      if (val) {
        return Number(val).toLocaleString(undefined, {
          style: "percent",
          maximumFractionDigits: 2
        });
      }
      return val;
    },
    getRate: function (a, b, digits) {
      let r = 0;
      if (b) {
        r = a / b;
      }
      if (digits) {
        r = Number(r.toFixed(digits));
      }
      return r;
    },
    buildRate: function (item, newElement, a, b, digits) {
      if (!digits) {
        digits = 2;
      }
      item[newElement] = this.getRate(item[a], item[b], digits);
    },
    initChartA: function () {
      if (this.chartA._dom) {
        this.chartA.dispose();
      }
      // 基于准备好的dom，初始化echarts实例
      var chartDom = document.getElementById("chartA");
      this.chartA = echarts.init(chartDom);
      // 指定图表的配置项和数据
      var option;

      option = {
        title: {
          text: "会员性别分布情况",
          left: "50"
        },
        toolbox: {
          right: 40,
          feature: {
            saveAsImage: {
              title: '保存为图片'
            }
          }
        },
        color: ["#03ff00", "#ff4c55", "#878e91"],
        tooltip: {
          trigger: "axis"
        },
        legend: {
          data: this.genders
        },
        xAxis: {
          type: "category",
          axisLabel: {
            interval: 0
          }
        },
        yAxis: [
          {
            type: "value",
            name: "人数"
          },
          {
            type: "value",
            name: "比例"
          }
        ],
        series: [
          // {
          //     label: { show: true, position: 'top' },
          //     type: 'line',
          //     encode: { x: 'mall', y: '未知_Rate' }
          // }
        ]
      };
      option && this.chartA.setOption(option);
    },
    loadChartA: function () {
      let that = this;
      this.chartA.setOption({
        dataset: {
          source: that.chartAData
        },
        series: that.chartASeries
      });
    },
    initChartB: function () {
      if (this.chartB._dom) {
        this.chartB.dispose();
      }
      // 基于准备好的dom，初始化echarts实例
      var chartDom = document.getElementById("chartB");
      this.chartB = echarts.init(chartDom);
      // 指定图表的配置项和数据
      var option;

      option = {
        title: {
          text: '会员性别分布情况',
          //left: '50'

        },
        toolbox: {
          feature: {
            saveAsImage: {
              title: '保存为图片'
            }
          }
        },
        color: ["#03ff00", "#ff4c55", "#878e91"],
        tooltip: {
          //trigger: 'axis'
        },
        legend: {
          data: this.genders,
          top: "25"
        },
        xAxis: { show: false },
        yAxis: { show: false },
        series: [
          {
            label: {
              show: true,
              //position: 'top'
              formatter(param) {
                // correct the percentage
                return param.name + "\r\n " + param.value.count + ", " + param.percent + "%";
              }
            },
            type: "pie",
            // width: '50%',
            // height: '50%',
            // top: '25%',
            // left: '25%',
            radius: ["40%", "55%"],
            center: ["50%", "50%"]
            //encode: { x: 'gender', y: 'count' }
          }
        ]
      };
      option && this.chartB.setOption(option);
    },
    loadChartB: function () {
      let that = this;
      this.chartB.setOption({
        dataset: {
          source: that.chartBData
        }
        //series: this.chartASeries
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.chart {
  display: inline-block;
}

.report-grid {
  display: grid;
  grid-template-columns: 1000px auto;
}

.report-item {
  width: 400px;
  padding-bottom: 10px;
}

.report-item .title {
  font-weight: bold;
  font-size: 18px;
  color: #464646;
}

.report-item .value {
  // font-weight: bold;
  color: #03ff00;
  font-size: 64px;
}

.report-item .content {
  display: grid;
  grid-template-columns: 1fr 1fr;
}

.report-item .vs {
  display: grid;
  text-align: right;
}

.report-item .vs .title {
  font-weight: normal;
}

.report-item .vs .value {
  font-size: 32px;
}
</style>
