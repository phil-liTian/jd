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
                <el-form-item label="关键字">
                  <el-input
                    placeholder="请输入会员手机号或卡号"
                    v-model="searchData.MobileOrCardNo"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="创建日期">
                  <el-date-picker
                    v-model="searchData.ReserveTime"
                    type="daterange"
                    range-separator="至"
                    value-format="yyyy-MM-dd"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="状态">
                  <el-select v-model="searchData.IsEnabled" clearable placeholder="全部">
                    <el-option :value="1" label="生效中"></el-option>
                    <el-option :value="0" label="已失效"></el-option>
                  </el-select>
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
          <el-button
            plain
            size="small"
            v-if="checkPermission('ReserveBlackList')"
            @click="exportdata"
            type="primary"
            >导出</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="Mobile" label="手机号" width="120"></el-table-column>
            <el-table-column prop="CardNo" label="卡号" min-width="160"></el-table-column>
            <el-table-column
              prop="BreakAppointCount"
              label="违约次数"
              width="100"
            ></el-table-column>
            <el-table-column prop="StartTime" label="违约开始时间" min-width="160"></el-table-column>
            <el-table-column prop="EndTime" label="违约结束时间" min-width="160"></el-table-column>
            <el-table-column
              prop="BlackStartTime"
              label="进入黑名单日期"
              min-width="160"
            ></el-table-column>
            <el-table-column
              prop="BlackEndTime"
              label="解除黑名单日期"
              min-width="160"
            ></el-table-column>
            <el-table-column prop="EnabledStr" label="状态" width="120"></el-table-column>
            <el-table-column fixed="right" align="center" label="操作" width="160">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  v-if="row.IsEnabled && checkPermission('ReserveBlackList')"
                  @click="releaseBlack(row)"
                  >解除黑名单</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="checkPermission('ReserveBlackList')"
                  @click="blackDetail(row)"
                  >违约明细</el-button
                >
              </template>
            </el-table-column>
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
    <el-dialog title="'违约明细'" :visible.sync="dialogOrderVisible" width="900px">
      <div slot="title" class="header-title">
        <span class="title-name" style="padding-right: 20px">违约明细</span>
        <el-button plain size="small" @click="exportblackdata" type="primary">导出</el-button>
      </div>
      <el-table :data="blackOrders" stripe class="wd-850">
        <el-table-column prop="Mobile" label="手机号" width="110"></el-table-column>
        <el-table-column prop="PlateNo" label="车牌号" width="110"></el-table-column>
        <el-table-column prop="ParkingNum" label="车位号"></el-table-column>
        <el-table-column prop="ReserveTime" label="预约时间" width="180"></el-table-column>
        <el-table-column prop="ReserveInTime" label="预约入场时间" width="180"></el-table-column>
        <el-table-column prop="Bouns" label="支付积分" width="80"></el-table-column>
        <el-table-column prop="ReserveStatusStr" label="预约状态" width="120"></el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  ReserveBlackList,
  ReleaseBlack,
  BreakList,
  ReserveBlackListExport,
  BreakListExport
} from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      dialogOrderVisible: false,
      blackOrders: [],
      currentBlackID: 0
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    reset() {
      this.searchData = {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    releaseBlack(row) {
      this.$confirm("确定要解除黑名单吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ReleaseBlack({ ID: row.ID }).then(response => {
            if (response.m == 1) {
              this.$message({
                type: "success",
                message: "解除成功!"
              });
              this.getList(1);
            }
          });
        })
        .catch(() => {});
    },
    blackDetail(row) {
      this.currentBlackID = row.ID;
      BreakList({ ID: row.ID }).then(response => {
        if (response.m == 1) {
          this.blackOrders = response.d;
          this.dialogOrderVisible = true;
        }
      });
    },
    exportblackdata() {
      BreakListExport({ ID: this.currentBlackID }).then(res => {
        if (res.d) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              console.log(gourl);
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          //this.$message.error(response.e);
        }
      });
    },
    exportdata() {
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
      }
      ReserveBlackListExport(this.searchData).then(res => {
        if (res.d) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              console.log(gourl);
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          //this.$message.error(response.e);
        }
      });
    },
    async getList(c) {
      if (c) {
        this.searchData.pageInfo = {
          PageIndex: 1,
          PageSize: 10
        };
      }
      this.searchData.ReserveTime_Start = null;
      this.searchData.ReserveTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
      }

      ReserveBlackList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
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
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
</style>
