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
          <el-button>
            <router-link :to="{ path: 'brookfieldMemberMonthlyReportByAge', query: { mallId: this.mallId } }">
              会员画像-年龄属性
            </router-link>
          </el-button>
          <el-button disabled type="primary">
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
              <el-button type="primary" @click="loadReport()" round>保 存</el-button>
            </el-form-item>
            <el-form-item> </el-form-item>
          </el-form>
        </div>
        <div class="mg-report-box">
          <div class="report-item">
            <div class="title">会员积分总额</div>
            <div class="content">
              <div class="value">{{ bonus.toLocaleString() }}</div>
              <div class="vs">
                <div class="value">{{ bonusUpRate }}</div>
                <div class="title">vs {{ vsShowDate }}</div>
              </div>
            </div>
          </div>
          <div class="report-item">
            <div class="title">有积分的会员数</div>
            <div class="content">
              <div class="value">{{ count.toLocaleString() }}</div>
              <div class="vs">
                <div class="value">{{ countUpRate }}</div>
                <div class="title">vs {{ vsShowDate }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  getBrookfieldMemberBonusTotal,
  getBrookfieldBonusMemberTotalCount
} from "@/api/report-api";

export default {
  components: {},
  data() {
    return {
      reportMonth: this.$moment().format("yyyy-MM"),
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
      reportData: { bonus: 0, count: 0 },
      vsReportData: { bonus: 0, count: 0 },
      vsShowDate: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    bonus: function () {
      if (this.reportData) {
        return this.reportData.bonus;
      }
      return 0;
    },
    count: function () {
      if (this.reportData) {
        return this.reportData.count;
      }
      return 0;
    },
    bonusUpRate: function () {
      if (this.reportData.bonus && this.vsReportData.bonus) {
        return this.toPercent(
          this.getRate(this.reportData.bonus - this.vsReportData.bonus, this.vsReportData.bonus, 2)
        );
      }
      return "-";
    },
    countUpRate: function () {
      if (this.reportData.count && this.vsReportData.count) {
        return this.toPercent(
          this.getRate(this.reportData.count - this.vsReportData.count, this.vsReportData.count, 2)
        );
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
      date = this.$moment(this.formData.startTime);
      date = date.add(-1, "day");
      this.vsFormData.endTime = date.format("yyyy-MM-DD");
      this.vsFormData.startTime = date.format("yyyy-MM-01");
      //this.vsShowDate = date.format("yyyy.MM");
    },
    loadReport: async function () {
      await this.getList();
      this.vsShowDate = this.$moment(this.vsFormData.endTime).format("yyyy.MM");
    },
    getList: async function () {
      await getBrookfieldMemberBonusTotal(this.formData).then(res => {
        if (res.d != null) {
          this.reportData.bonus = res.d;
        }
      });
      await getBrookfieldBonusMemberTotalCount(this.formData).then(res => {
        if (res.d != null) {
          this.reportData.count = res.d;
        }
      });

      await getBrookfieldMemberBonusTotal(this.vsFormData).then(res => {
        if (res.d != null) {
          this.vsReportData.bonus = res.d;
        }
      });
      await getBrookfieldBonusMemberTotalCount(this.vsFormData).then(res => {
        if (res.d != null) {
          this.vsReportData.count = res.d;
        }
      });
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
    }
  }
};
</script>
<style lang="scss" scoped>
.report-item {
  width: 700px;
  padding: 10px;
  margin: 0 auto;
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
