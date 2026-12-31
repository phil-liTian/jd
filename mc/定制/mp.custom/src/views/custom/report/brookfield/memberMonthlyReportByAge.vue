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
          <el-button>
            <router-link :to="{ path: 'brookfieldMemberMonthlyReportByGender', query: { mallId: this.mallId } }">
              会员画像-性别属性
            </router-link>
          </el-button>
          <el-button disabled type="primary">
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
                <div class="title">累积未知年龄会员</div>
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
          <div class="chartBox">
            <!-- <div id="chartA" class="chart" style="width:1000px;height:500px;"></div>
                        <div id="chartB" class="chart" style="width:500px;height:500px;"></div> -->
          </div>
          <el-table :data="reportData" :key="tableKey" v-if="false">
            <el-table-column prop="MallName" width="" label="项目"></el-table-column>
            <el-table-column prop="TotalCount" width="" label="总人数"></el-table-column>
            <el-table-column prop="Age" width="" label="性别"></el-table-column>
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
import { getBrookfieldGroupMemberAge, getBrookfieldGroupMallMemberAge } from "@/api/report-api";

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
      //reportMonth: new Date(),
      tableKey: null,
      formData: {
        startTime: null,
        endTime: null
      },
      reportData: [],
      reportDic: {},
      chartA: {},
      chartB: {},
      totalUnknow: 0,
      //ages: ['18以下(不含18)', '18 ~ 26(不含26)', '26 ~ 31(不含31)', '31 ~ 36(不含36)', '36 ~ 41(不含41)', '41 ~ 46(不含46)', '46 ~ 51(不含51)', '51 ~ 56(不含56)', '56以上(含56)', '-'],
      targetAges: ["26 ~ 31(不含31)", "31 ~ 36(不含36)", "36 ~ 41(不含41)"],
      targetAges2: ["41 ~ 46(不含46)", "46 ~ 51(不含51)", "51 ~ 56(不含56)"]
      //ages2: ['18以下(不含18)', '18 ~ 26(不含26)', '26 ~ 41(不含41)', '41 ~ 56(不含56)', '56以上(含56)', '-'],
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    ages: function () {
      let res = [];
      if (this.reportData) {
        this.reportData.forEach(o => {
          if (res.indexOf(o.Age) < 0) {
            res.push(o.Age);
          }
        });
        this.sortAges(res);
      }
      return res;
    },
    ages2: function () {
      let res = [
        "18以下(不含18)",
        "18 ~ 26(不含26)",
        "26 ~ 41(不含41)",
        "41 ~ 56(不含56)",
        "56以上(含56)",
        "-"
      ];
      // if (this.reportData2) {
      //     this.reportData2.forEach(o => {
      //         res.push(o.Age);
      //     })
      //     this.sortAges(res);
      // }
      return res;
    },
    // reportDic: function () {
    //     let res = {};
    //     this.reportData.forEach(o => {
    //         if (!res[o.Age]) {
    //             res[o.Age] = 0;
    //         }
    //         res[o.Age] += Number(o.TotalCount);
    //     })
    //     return res;
    // },
    chartAData: function () {
      let res = [];
      let dic = {};
      if (this.reportData) {
        this.reportData.forEach(o => {
          if (this.ages.indexOf(o.Age) < 0) {
            this.ages.push(o.Age);
          }
        });
        this.reportData.forEach(o => {
          let item = dic[o.MallName];
          if (!item) {
            item = { mall: o.MallName };
            this.ages.forEach(g => {
              item[g] = 0;
            });
            dic[o.MallName] = item;
          }
          item[o.Age] = o.TotalCount;
          // if (o.Age === '未知') {
          //     this.totalUnknow += o.TotalCount;
          // }
        });
        if (dic) {
          Object.keys(dic).forEach(o => {
            let item = dic[o];
            //计算占比
            let total = 0;
            let target = 0;
            this.ages.forEach(g => {
              if (item[g]) {
                total += item[g];
                if (this.targetAges.indexOf(g) > -1) {
                  target += item[g];
                }
              }
            });
            item.target = target;
            item.total = total;
            item["target_Rate"] = this.getRate(target * 100, total, 2);
            res.push(item);
          });
        }
      }
      res.sort((a, b) => {
        return b["target_Rate"] - a["target_Rate"];
      });
      return res;
    },
    chartASeries: function () {
      let res = [];
      this.ages.forEach(o => {
        let item = {
          //label: { show: true, position: 'top' },
          name: o,
          type: "bar",
          //barWidth: '20%',
          encode: { x: "mall", y: o }
        };
        res.push(item);
      });
      res.push({
        color: ["#0f3557"],
        label: { show: true, position: "top", formatter: "{@target_Rate}%" },
        name: "26 ~ 41占比",
        type: "line",
        yAxisIndex: 1,
        encode: { x: "mall", y: "target_Rate" }
      });
      return res;
    },
    chartBData: function () {
      let res = [];
      // if (this.reportData2 && this.reportData2.length > 0) {
      //     console.log('reportData2')
      //     this.reportData2.forEach(o => {
      //         res.push({
      //             age: o.Age,
      //             count: o.TotalCount,
      //             rank: this.ages2.indexOf(o.Age),
      //         });
      //     })
      //     res.sort((a, b) => {
      //         return a.rank - b.rank;
      //     })
      // } else
      if (this.reportDic) {
        console.log("reportDic");
        let targetAge1Name = "26 ~ 41(不含41)";
        let targetAge2Name = "41 ~ 56(不含56)";
        let targetAge1Item = {
          age: targetAge1Name,
          count: 0,
          rank: this.ages2.indexOf(targetAge1Name)
        };
        let targetAge2Item = {
          age: targetAge2Name,
          count: 0,
          rank: this.ages2.indexOf(targetAge2Name)
        };
        res.push(targetAge1Item);
        res.push(targetAge2Item);
        Object.keys(this.reportDic).forEach(key => {
          let o = this.reportDic[key];

          if (this.targetAges.includes(key)) {
            targetAge1Item.count += o;
            return;
          }
          if (this.targetAges2.includes(key)) {
            targetAge2Item.count += o;
            return;
          }
          res.push({
            age: key,
            count: o,
            rank: this.ages2.indexOf(key)
          });

          res.sort((a, b) => {
            return a.rank - b.rank;
          });
        });
      }
      console.log(res);
      return res;
    },
    totalUnknownCount: function () {
      if (this.reportDic && this.reportDic["-"]) {
        return this.reportDic["-"];
      }
      return 0;
    },
    totalUnknownRate: function () {
      if (this.reportDic) {
        let total = 0;
        Object.keys(this.reportDic).forEach(o => {
          total += this.reportDic[o];
        });
        return this.toPercent(this.getRate(this.reportDic["-"], total));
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
    await this.loadReport();
  },
  methods: {

    disabledDate: function (date) {
      console.log(date);
      if (date <= new Date() && date >= new Date(2023, 1, 1)) {
        return true;
      }
      return false;
    },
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
      await getBrookfieldGroupMallMemberAge(this.formData).then(res => {
        if (res.d != null) {
          this.reportData = res.d;
          // this.reportData.forEach(o => {
          //     if (!this.reportDic[o.Age]) {
          //         this.reportDic[o.Age] = 0;
          //     }
          //     this.reportDic[o.Age] += Number(o.TotalCount);
          // })
        }
      });
      // await getBrookfieldGroupMemberAge(this.formData).then(res => {
      //     if (res.d) {
      //         this.reportData2 = res.d;
      //     }
      // })
      this.reportDic = {};
      this.reportData.forEach(o => {
        if (!this.reportDic[o.Age]) {
          this.reportDic[o.Age] = 0;
        }
        this.reportDic[o.Age] += Number(o.TotalCount);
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
    sortAges: function (ages) {
      if (ages) {
        ages.sort();
        let _0 = ages[0];
        let _2 = ages[2];
        ages.splice(2, 1);
        ages.splice(0, 1);
        ages.unshift(_2);
        ages.push(_0);
      }
    },
    initChartA: function () {
      // 基于准备好的dom，初始化echarts实例
      if (this.chartA._dom) {
        this.chartA.dispose();
      }
      var chartDom = document.getElementById("chartA");
      this.chartA = echarts.init(chartDom);
      // 指定图表的配置项和数据
      var option;

      option = {
        title: {
          text: "会员全年龄分层",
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
        grid: {
          top: "20%"
        },
        color: [
          "#5470c6",
          "#91cc75",
          "#fac858",
          "#ee6666",
          "#73c0de",
          "#3ba272",
          "#fc8452",
          "#9a60b4",
          "#ea7ccc",
          "#3c4347"
        ],
        tooltip: {
          trigger: "axis"
        },
        legend: {
          data: this.ages,
          top: "25"
        },
        xAxis: {
          type: "category",
          axisLabel: {
            interval: 0
          }
        },
        yAxis: [
          {
            gridIndex: 0,
            type: "value",
            name: "人数"
          },
          {
            gridIndex: 0,
            type: "value",
            name: "比例",
            splitLine: {
              show: false
            }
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
          text: '会员年龄分布情况',
          //left: '50'
        },
        toolbox: {
          feature: {
            saveAsImage: {
              title: '保存为图片'
            }
          }
        },
        color: [
          "#5470c6",
          "#91cc75",
          "#fac858",
          "#ee6666",
          "#73c0de",
          "#3ba272",
          "#fc8452",
          "#9a60b4",
          "#ea7ccc"
        ],
        tooltip: {
          //trigger: 'axis'
        },
        legend: {
          data: this.ages2,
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
            radius: ["30%", "40%"],
            center: ["50%", "50%"]
            //encode: { x: 'age', y: 'count' }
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
