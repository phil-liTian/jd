<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div>
          <el-button disabled type="primary">
            <router-link :to="{ path: 'brookfieldMemberMonthlyReport', query: { mallId: this.mallId } }">
              会员运营概览
            </router-link>
          </el-button>
          <el-button>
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
                style="width: 110px">
              </el-date-picker>
              <el-button type="primary" @click="loadReport()" round>查 询</el-button>
            </el-form-item>
            <el-form-item> </el-form-item>
          </el-form>
        </div>
        <div class="mg-report-box">
          <div class="report-item">
            <div class="title">本月各项目平均得分</div>
            <div class="content">
              <div class="value">{{ avgScore }}</div>
              <div class="vs">
                <div class="value">{{ avgScoreUpRate }}</div>
                <div class="title">vs {{ vsShowDate }}</div>
              </div>
            </div>
          </div>
          <div id="chartA" class="chart" style="width:1200px;height:500px;"></div>
          <el-table :data="reportData" :key="tableKey" v-if="false">
            <el-table-column prop="MallName" width="" label="项目"></el-table-column>
            <el-table-column prop="TotalCount" width="" label="总人数"></el-table-column>
            <el-table-column prop="distinct_totalcount_25013" width="" label="新增人数"></el-table-column>
            <el-table-column prop="distinct_totalcount_25001" width="" label="活跃/消费人数"></el-table-column>
            <el-table-column prop="totalcount_25001" width="" label="消费次数"></el-table-column>
            <el-table-column prop="atv_25001" width="" label="客单价"></el-table-column>
            <el-table-column prop="" label="活跃比例">
              <template slot-scope="scope">
                <span v-html="toPercent(scope.row.activeRate)"></span>
              </template>
            </el-table-column>
            <el-table-column prop="LostTotalCount" width="" label="流失人数"></el-table-column>
            <el-table-column prop="" label="流失比例">
              <template slot-scope="scope">
                <span v-html="toPercent(scope.row.lostRate)"></span>
              </template>
            </el-table-column>
            <el-table-column prop="score" label="分数"></el-table-column>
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
import {
  getBrookfieldMallHistoryScore,
  getBrookfieldGroupMemberCount,
  getBrookfieldGroupMemberLost,
  getBIReport
} from "@/api/report-api";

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
      vsFormData: {
        startTime: null,
        endTime: null
      },
      reportData: [],
      reportDic: {},
      vsReportData: [],
      vsReportDic: {},
      chartA: {},
      avgScore: 0,
      vsAvgScore: 0,
      vsShowDate: "",
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    avgScoreUpRate: function () {
      //debugger;
      if (this.avgScore && this.vsAvgScore) {
        let res = this.getRate(this.avgScore - this.vsAvgScore, this.vsAvgScore);
        if (res > 0) {
          return this.toPercent(res) + "↑";
        }
        if (res < 0) {
          return this.toPercent(res) + "↓";
        }
        return this.toPercent(res);
      }
      return "-";
    },
    chartAData: function () {
      //let res = [];
      // if (this.reportData) {
      //   this.reportData.forEach(o => {
      //     res.push(o);
      //     //会员存量
      //     if (o.TotalCount > 200000) {
      //       o.score = 10;
      //     } else if (o.TotalCount > 150000) {
      //       o.score = 8;
      //     } else if (o.TotalCount > 100000) {
      //       o.score = 6;
      //     } else if (o.TotalCount > 50000) {
      //       o.score = 4;
      //     } else {
      //       o.score = 2;
      //     }
      //     //会员新增
      //     if (o.distinct_totalcount_25013 > 4000) {
      //       o.score += 10;
      //     } else if (o.distinct_totalcount_25013 > 3000) {
      //       o.score += 8;
      //     } else if (o.distinct_totalcount_25013 > 2000) {
      //       o.score += 6;
      //     } else if (o.distinct_totalcount_25013 > 1000) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //     //活跃会员
      //     if (o.distinct_totalcount_25001 > 5000) {
      //       o.score += 10;
      //     } else if (o.distinct_totalcount_25001 > 4000) {
      //       o.score += 8;
      //     } else if (o.distinct_totalcount_25001 > 3000) {
      //       o.score += 6;
      //     } else if (o.distinct_totalcount_25001 > 2000) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //     //活跃会员占比
      //     if (o.activeRate > 0.1) {
      //       o.score += 10;
      //     } else if (o.activeRate > 0.05) {
      //       o.score += 8;
      //     } else if (o.activeRate > 0.03) {
      //       o.score += 6;
      //     } else if (o.activeRate > 0.01) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //     //流失会员
      //     if (o.LostTotalCount > 8000) {
      //       o.score += 2;
      //     } else if (o.LostTotalCount > 7000) {
      //       o.score += 4;
      //     } else if (o.LostTotalCount > 6000) {
      //       o.score += 6;
      //     } else if (o.LostTotalCount > 5000) {
      //       o.score += 8;
      //     } else {
      //       o.score += 10;
      //     }
      //     //流失会员占比
      //     if (o.lostRate > 0.2) {
      //       o.score += 2;
      //     } else if (o.lostRate > 0.15) {
      //       o.score += 4;
      //     } else if (o.lostRate > 0.1) {
      //       o.score += 6;
      //     } else if (o.lostRate > 0.05) {
      //       o.score += 8;
      //     } else {
      //       o.score += 10;
      //     }
      //     //会员消费人数
      //     if (o.distinct_totalcount_25013 > 4000) {
      //       o.score += 10;
      //     } else if (o.distinct_totalcount_25013 > 3000) {
      //       o.score += 8;
      //     } else if (o.distinct_totalcount_25013 > 2000) {
      //       o.score += 6;
      //     } else if (o.distinct_totalcount_25013 > 1000) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //     //会员消费次数
      //     if (o.totalcount_25001 > 20000) {
      //       o.score += 10;
      //     } else if (o.totalcount_25001 > 15000) {
      //       o.score += 8;
      //     } else if (o.totalcount_25001 > 10000) {
      //       o.score += 6;
      //     } else if (o.totalcount_25001 > 5000) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //     //会员客单价
      //     if (o.atv_25001 > 1000) {
      //       o.score += 10;
      //     } else if (o.atv_25001 > 800) {
      //       o.score += 8;
      //     } else if (o.atv_25001 > 600) {
      //       o.score += 6;
      //     } else if (o.atv_25001 > 400) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //     //会员销售占比
      //     if (o.memberConsumeRate > 4000) {
      //       o.score += 10;
      //     } else if (o.memberConsumeRate > 3000) {
      //       o.score += 8;
      //     } else if (o.memberConsumeRate > 2000) {
      //       o.score += 6;
      //     } else if (o.memberConsumeRate > 1000) {
      //       o.score += 4;
      //     } else {
      //       o.score += 2;
      //     }
      //   });
      // }
      //let param = this.reportDic;
      let res = this.buildScore(this.reportData);
      res.sort((a, b) => {
        return b.score - a.score;
      });
      return res;
    },
    chartASeries: function () {
      let res = [];
      res.push({
        //label: { show: true, position: 'top' },
        name: "会员成长",
        type: "bar",
        //barWidth: '20%',
        //encode: { x: "MallName", y: "distinct_totalcount_25013" }
        encode: { x: "MallName", y: "membershipGrowthScore" }
      });
      res.push({
        //label: { show: true, position: 'top' },
        name: "会员消费",
        type: "bar",
        //barWidth: '20%',
        //encode: { x: "MallName", y: "distinct_totalcount_25001" }
        encode: { x: "MallName", y: "membershipSpendingScore" }
      });
      res.push({
        label: { show: true, position: "top" },
        name: "会员运营总评",
        type: "line",
        barWidth: "20%",
        yAxisIndex: 1,
        encode: { x: "MallName", y: "score" }
      });
      return res;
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
    //console.log(this.$moment().toDate());
    this.setDate(this.reportMonth);
    // await this.getList();
    // this.initChartA();
    // this.loadChartA();
    // this.buildScore(this.vsReportData);
    // this.buildAvgScore();
    // this.buildVSAvgScore();
    await this.loadReport();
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
      date = this.$moment(this.formData.startTime);
      date = date.add(-1, "day");
      this.vsFormData.endTime = date.format("yyyy-MM-DD");
      this.vsFormData.startTime = date.format("yyyy-MM-01");
      //this.vsShowDate = date.format("yyyy.MM");
    },
    loadReport: async function () {
      await this.getList();
      this.vsShowDate = this.$moment(this.vsFormData.endTime).format("yyyy.MM");
      this.initChartA();
      this.loadChartA();
      this.buildScore(this.vsReportData);
      this.buildAvgScore();
      this.buildVSAvgScore();
    },
    getList: async function () {
      this.reportData = [];
      this.reportDic = {};
      this.vsReportData = [];
      this.vsReportDic = {};
      await getBrookfieldMallHistoryScore(this.formData).then(res => {
        if (res.d) {
          this.reportData = res.d;
          this.reportData.forEach(o => {
            // this.reportDic[o.MallName] = {
            //   MallName: o.MallName,
            //   TotalCount: 0,
            //   score: o.Score,
            //   membershipGrowthScore: o.MembershipGrowthScore,
            //   membershipSpendingScore: o.MembershipSpendingScore,
            // };
            this.reportDic[o.MallName] = o;
          });
        }
      });
      await getBrookfieldGroupMemberCount(this.formData).then(res => {
        if (res.d && res.d.length > 0) {
          res.d.forEach(o => {
            let item = this.reportDic[o.MallName];
            if (!item) {
              item = o;
              this.reportDic[o.MallName] = item;
              this.reportData.push(item);
            } else {
              item["TotalCount"] = o.TotalCount;
            }
          });
        }
      });
      await getBrookfieldGroupMemberLost(this.formData).then(res => {
        //console.log(res.d);
        if (res.d) {
          res.d.forEach(o => {
            let item = this.reportDic[o.MallName];
            if (!item) {
              item = o;
              this.reportDic[o.MallName] = item;
            } else {
              item["LostTotalCount"] = o.TotalCount;
            }
            this.buildRate(item, "lostRate", "LostTotalCount", "TotalCount");
          });
          this.tableKey = Math.random();
        }
      });
      await getBIReport(Object.assign({ apiKey: "GroupMemberActive" }, this.formData)).then(res => {
        // console.log(res.d);
        if (res.d) {
          res.d.forEach(o => {
            let item = this.reportDic[o.mallname_dim];
            if (!item) {
              item = o;
              this.reportDic[o.mallname_dim] = item;
            } else {
              item = Object.assign(item, o);
            }
            this.buildRate(item, "activeRate", "distinct_totalcount_25001", "TotalCount");
          });
          this.tableKey = Math.random();
          // setTimeout(() => {
          // }, 500)
        }
      });

      //vs
      if (this.$moment(this.vsFormData.endTime).toDate().getFullYear() > 2022) {
        await getBrookfieldMallHistoryScore(this.vsFormData).then(res => {
          if (res.d) {
            this.vsReportData = res.d;
            this.vsReportData.forEach(o => {
              // this.vsReportDic[o.MallName] = {
              //   MallName: o.MallName,
              //   TotalCount: 0,
              //   score: o.Score,
              //   membershipGrowthScore: o.MembershipGrowthScore,
              //   membershipSpendingScore: o.MembershipSpendingScore,
              // };
              this.vsReportDic[o.MallName] = o;
            });
          }
        });
        await getBrookfieldGroupMemberCount(this.vsFormData).then(res => {
          if (res.d && res.d.length > 0) {
            this.vsReportData = res.d;
            this.vsReportData.forEach(o => {
              this.vsReportDic[o.MallName] = o;
            });
          }
        });
        await getBrookfieldGroupMemberLost(this.vsFormData).then(res => {
          //console.log(res.d);
          if (res.d) {
            res.d.forEach(o => {
              let item = this.vsReportDic[o.MallName];
              if (!item) {
                item = o;
                this.vsReportDic[o.MallName] = item;
                this.vsReportData.push(item);
              } else {
                item["LostTotalCount"] = o.TotalCount;
              }
              this.buildRate(item, "lostRate", "LostTotalCount", "TotalCount");
            });
            this.tableKey = Math.random();
          }
        });
        await getBIReport(Object.assign({ apiKey: "GroupMemberActive" }, this.vsFormData)).then(res => {
          // console.log(res.d);
          if (res.d) {
            res.d.forEach(o => {
              let item = this.vsReportDic[o.mallname_dim];
              if (!item) {
                item = o;
                this.vsReportDic[o.mallname_dim] = item;
                this.vsReportData.push(item);
              } else {
                item = Object.assign(item, o);
              }
              this.buildRate(item, "activeRate", "distinct_totalcount_25001", "TotalCount");
            });
            this.tableKey = Math.random();
            // setTimeout(() => {
            // }, 500)
          }
        });
      } else {
        this.vsReportData = [];
      }
    },
    buildScore: function (list) {
      let res = [];
      //debugger;
      if (list) {
        list.forEach(o => {
          //Object.keys(dic).forEach(key => {
          //let o = dic[key];
          if (!o.distinct_totalcount_25013) {
            o.distinct_totalcount_25013 = 0;
          }
          if (!o.distinct_totalcount_25001) {
            o.distinct_totalcount_25001 = 0;
          }
          res.push(o);
          if (o.Score || o.Score == 0) {
            o.score = o.Score;
            o.membershipGrowthScore = o.MembershipGrowthScore;
            o.membershipSpendingScore = o.MembershipSpendingScore;
            return;
          }
          //会员存量
          if (o.TotalCount > 200000) {
            o.score = 10;
          } else if (o.TotalCount > 150000) {
            o.score = 8;
          } else if (o.TotalCount > 100000) {
            o.score = 6;
          } else if (o.TotalCount > 50000) {
            o.score = 4;
          } else {
            o.score = 2;
          }
          //会员新增
          if (o.distinct_totalcount_25013 > 4000) {
            o.score += 10;
          } else if (o.distinct_totalcount_25013 > 3000) {
            o.score += 8;
          } else if (o.distinct_totalcount_25013 > 2000) {
            o.score += 6;
          } else if (o.distinct_totalcount_25013 > 1000) {
            o.score += 4;
          } else {
            o.score += 2;
          }
          //活跃会员
          if (o.distinct_totalcount_25001 > 5000) {
            o.score += 10;
          } else if (o.distinct_totalcount_25001 > 4000) {
            o.score += 8;
          } else if (o.distinct_totalcount_25001 > 3000) {
            o.score += 6;
          } else if (o.distinct_totalcount_25001 > 2000) {
            o.score += 4;
          } else {
            o.score += 2;
          }
          //活跃会员占比
          if (o.activeRate > 0.1) {
            o.score += 10;
          } else if (o.activeRate > 0.05) {
            o.score += 8;
          } else if (o.activeRate > 0.03) {
            o.score += 6;
          } else if (o.activeRate > 0.01) {
            o.score += 4;
          } else {
            o.score += 2;
          }
          //流失会员
          if (o.LostTotalCount > 8000) {
            o.score += 2;
          } else if (o.LostTotalCount > 7000) {
            o.score += 4;
          } else if (o.LostTotalCount > 6000) {
            o.score += 6;
          } else if (o.LostTotalCount > 5000) {
            o.score += 8;
          } else {
            o.score += 10;
          }
          //流失会员占比
          if (o.lostRate > 0.2) {
            o.score += 2;
          } else if (o.lostRate > 0.15) {
            o.score += 4;
          } else if (o.lostRate > 0.1) {
            o.score += 6;
          } else if (o.lostRate > 0.05) {
            o.score += 8;
          } else {
            o.score += 10;
          }
          o.membershipGrowthScore = o.score;
          //会员消费人数 //distinct_totalcount_25001
          if (o.distinct_totalcount_25001 > 5000) {
            o.score += 10;
          } else if (o.distinct_totalcount_25001 > 4000) {
            o.score += 8;
          } else if (o.distinct_totalcount_25001 > 3000) {
            o.score += 6;
          } else if (o.distinct_totalcount_25001 > 2000) {
            o.score += 4;
          } else {
            o.score += 2;
          }
          //会员消费次数
          if (o.totalcount_25001 > 20000) {
            o.score += 10;
          } else if (o.totalcount_25001 > 15000) {
            o.score += 8;
          } else if (o.totalcount_25001 > 10000) {
            o.score += 6;
          } else if (o.totalcount_25001 > 5000) {
            o.score += 4;
          } else {
            o.score += 2;
          }
          //会员客单价
          if (o.atv_25001 > 1000) {
            o.score += 10;
          } else if (o.atv_25001 > 800) {
            o.score += 8;
          } else if (o.atv_25001 > 600) {
            o.score += 6;
          } else if (o.atv_25001 > 400) {
            o.score += 4;
          } else {
            o.score += 2;
          }
          //会员销售占比
          // if (o.memberConsumeRate > 4000) {
          //   o.score += 10;
          // } else if (o.memberConsumeRate > 3000) {
          //   o.score += 8;
          // } else if (o.memberConsumeRate > 2000) {
          //   o.score += 6;
          // } else if (o.memberConsumeRate > 1000) {
          //   o.score += 4;
          // } else {
          //   o.score += 2;
          // }
          o.membershipSpendingScore = o.score - o.membershipGrowthScore;
        });
      }
      return res;
    },
    buildAvgScore: function () {
      let total = 0;
      let count = 0;
      if (this.reportData && this.reportData.length > 0) {
        this.reportData.forEach(o => {
          count++;
          total += o.score;
        })
        this.avgScore = (total / count).toFixed(2);
        return;
      }
      this.avgScore = 0;
    },
    buildVSAvgScore: function () {
      let total = 0;
      let count = 0;
      if (this.vsReportData && this.vsReportData.length > 0) {
        this.vsReportData.forEach(o => {
          count++;
          total += o.score ?? 0;
        })
        this.vsAvgScore = (total / count).toFixed(2);
        return;
      }
      if (this.$moment(this.vsFormData.endTime).toDate().getFullYear() == 2022 && this.$moment(this.vsFormData.endTime).toDate().getMonth() == 1) {
        this.vsAvgScore = 52;
        return;
      }
      this.vsAvgScore = 0;
    },
    tablePageChange: function (val) {
      this.table.pageIndex = val;
    },
    tableSizeChange: function (val) {
      this.table.pageSize = val;
    },
    toPercent: function (val) {
      if (val) {
        return Number(val).toLocaleString(undefined, {
          style: "percent",
          maximumFractionDigits: 2
        });
      }
      return val;
    },
    getRate: function (a, b) {
      let r = 0;
      if (b) {
        r = a / b;
      }
      return r;
    },
    buildRate: function (item, newElement, a, b) {
      item[newElement] = this.getRate(item[a], item[b]);
    },
    initChartA: function () {
      // 基于准备好的dom，初始化echarts实例
      var chartDom = document.getElementById("chartA");
      this.chartA = echarts.init(chartDom);
      // 指定图表的配置项和数据
      var option;

      option = {
        title: {
          text: "各项目运营评分",
          left: "50"
        },
        toolbox: {
          feature: {
            saveAsImage: {
              title: '保存为图片'
            }
          }
        },
        color: ["#03ff00", "#0f3557", "#878e91"],
        tooltip: {
          trigger: "axis"
        },
        legend: {
          //data: this.genders
        },
        xAxis: {
          type: "category",
          axisLabel: {
            interval: 0,
          },
        },
        yAxis: [
          {
            type: "value",
            name: "分数"
          },
          {
            type: "value",
            name: "分数",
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
  }
};
</script>
<style lang="scss" scoped>
#chartA,
.report-item {
  margin: 0 auto;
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
}</style>
