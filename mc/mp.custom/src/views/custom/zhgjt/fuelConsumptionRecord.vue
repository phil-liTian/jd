<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="加油站站点">
                  <el-input
                    placeholder="请输入加油站站点"
                    v-model="searchData.GasStation"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="油品">
                  <el-input placeholder="请输入油品" v-model="searchData.OilType" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="请输入手机号" v-model="searchData.UserMobile" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="消费日期">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="TimeStart"
                    endKey="TimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
            <el-button plain size="small" @click="exportData" type="primary">导出</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="RefuelOrderNo" label="加油订单号"></el-table-column>
            <el-table-column prop="OilType" label="油品" width="100"></el-table-column>
            <el-table-column prop="OilUnitPrice" label="油品单价" width="100"></el-table-column>
            <el-table-column prop="GunNo" label="枪号" width="80"></el-table-column>
            <el-table-column prop="Liter" label="升数" width="100"></el-table-column>
            <el-table-column prop="RefuelOrderTime" label="加油订单时间"></el-table-column>
            <el-table-column prop="RefuelAmount" label="加油金额" width="100"></el-table-column>
            <el-table-column prop="ActualPayment" label="实付款" width="100"></el-table-column>
            <el-table-column prop="GasStation" label="加油站站点"></el-table-column>
            <el-table-column prop="UserMobile" label="用户手机号" width="120"></el-table-column>
            <el-table-column prop="UserName" label="用户名称" width="100"></el-table-column>
            <el-table-column prop="UserId" label="用户ID"></el-table-column>
            <el-table-column prop="CardNo" label="会员卡号"></el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getFuelConsumptionRecordPageList, exportFuelConsumptionRecord } from "@/api/zhgjt-api";
import { mapGetters } from "vuex";
import customDateTime from "@/components/customDateTimeV2";
import moment from "moment";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        TimeStart: moment(new Date()).subtract(3, "month").format("YYYY-MM-DD 00:00:00"),
        TimeEnd: moment(new Date()).add(1, "day").format("YYYY-MM-DD 00:00:00"),
        GasStation: "",
        OilType: "",
        UserMobile: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: []
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getFuelConsumptionRecordPageList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            // 直接使用接口返回的数据，字段名已匹配
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    exportData() {
      const exportData = {
        ...this.searchData,
        pageIndex: 1,
        pageSize: 999999
      };
      exportFuelConsumptionRecord(exportData).then(res => {
        if (res.d && res.d.bizCode == 1) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          this.$message.error(res.e || res.d.msg || "操作失败，请稍后重试");
        }
      });
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}

.max {
  width: 100%;
}
</style>