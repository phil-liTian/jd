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
                <el-form-item label="车牌号">
                  <el-input style="width:90% !important" placeholder="请输入车牌号" v-model="searchData.PlateNo" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="查询关键字">
                  <el-input
                    style="width:90% !important"
                    placeholder="请输入会员手机号或卡号"
                    v-model="searchData.MobileOrCardNo"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="订单状态">
                  <el-select v-model="searchData.ReserveStatus" clearable placeholder="全部">
                    <el-option
                      v-for="item in reserveStatus"
                      :key="item.Value"
                      :value="item.Value"
                      :label="item.Name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="预约时间">
                  <el-date-picker
                    style="width:90% !important"
                    v-model="searchData.ReserveTime"
                    type="datetimerange"
                    range-separator="至"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :default-time="['00:00:00', '23:59:59']"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="预约入场时间">
                  <el-date-picker
                    style="width:90% !important"
                    v-model="searchData.ReserveInTime"
                    type="datetimerange"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :default-time="['00:00:00', '23:59:59']"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                  >
                  </el-date-picker>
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
          <el-button plain size="small" @click="exportdata" type="primary">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="UserName" label="用户名" width="110"></el-table-column>
            <el-table-column prop="Mobile" label="手机号" width="110"></el-table-column>
            <el-table-column prop="CardNo" label="卡号" min-width="180"></el-table-column>
            <el-table-column prop="PlateNo" label="车牌号" width="110"></el-table-column>
            <el-table-column prop="OrderNo" label="预约单号" width="140"></el-table-column>
            <el-table-column prop="ReserveTime" label="预约时间" min-width="160"></el-table-column>
            <el-table-column
              prop="ReserveInTimeStr"
              label="预约入场时间"
              min-width="200"
            ></el-table-column>
            <el-table-column prop="ReserveStatusStr" label="预约状态" width="120">
              <template slot-scope="{ row }">
                <span :style="{ color: getColor(row.ReserveStatus) }">{{
                  row.ReserveStatusStr
                }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="RealInTime" label="实际入场时间" min-width="160"></el-table-column>
            <el-table-column prop="RealOutTime" label="实际出场时间" min-width="160"></el-table-column>
            <el-table-column fixed="right" align="center" prop="updator" label="操作" width="160">
              <template slot-scope="{ row }">
                <el-button type="text"  size="small" v-if="row.ReserveStatus==0" @click="cancelReverse(row)">预订取消</el-button>
                <el-button type="text" size="small" @click="logList(row)">查看日志</el-button>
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
    <el-dialog :title="'操作日志'" :visible.sync="dialogLogVisible" width="800px">
      <el-table :data="orderLogs" stripe class="wd-850">
        <el-table-column prop="UID" label="UID" width="120"></el-table-column>
        <el-table-column prop="Message" label="操作"></el-table-column>
        <el-table-column prop="CreateTime" label="操作时间"  width="180"></el-table-column>
      </el-table>
    </el-dialog>
    <el-dialog title="取消预约" :visible.sync="cancelDialogVisible" :close-on-click-modal="false" width="30%">
      <el-form label-position="right"  label-width="140px" :model="cancelOrderForm">
        <el-form-item label="取消原因" prop="CancelReasonDesc">
          <el-input
            type="textarea"
            :rows="2"
            placeholder="请输入取消原因"
            v-model="cancelOrderForm.CancelReasonDesc">
          </el-input>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="cancelDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doCancelReserve">保 存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { ReserveOrderList, ReserveOrderLog, ReserveOrderListExport,CancelReserveOrder } from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        },
        ReserveType:1
      },
      reserveStatus: [
        { Name: "待入位", Value: 0 },
        { Name: "已完成", Value: 1 },
        { Name: "已取消", Value: -1 },
        { Name: "超时未入位", Value: -2 },
        { Name: "预定失败", Value: -3 }
      ],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      dialogLogVisible: false,
      orderLogs: [],
      cancelDialogVisible: false,
      cancelOrderForm: { CancelReasonDesc: "" },
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getColor(status) {
      switch (status) {
        case 1: //已完成
          return "#67C23A";
        case -1: //已取消
          return "#909399";
        case -2: //超时未入位
          return "#F56C6C";
        case -3: //预定失败
          return "#F56C6C";
        default:
          return "#606266"; // 待入位
      }
    },
    async logList(row) {
      ReserveOrderLog({ ID: row.ID }).then(response => {
        this.orderLogs = response.d;
        this.dialogLogVisible = true;
      });
    },

    // 取消预约
    cancelReverse(row){
      this.cancelDialogVisible = true
      this.cancelOrderForm = {ID:row.ID,CancelReasonDesc: ""}
    },

    async doCancelReserve(){
        this.$confirm(
          "此操作将会取消该车牌的预约信息, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
          .then(() => {
            CancelReserveOrder({
              id: this.cancelOrderForm.ID,
              CancelReasonDesc: this.cancelOrderForm.CancelReasonDesc
            }).then(response => {
              if (response.m == 1) {
                this.$message({
                  type: "success",
                  message: "取消成功!"
                });
                this.cancelDialogVisible = false
                this.getList();
              } else {
                this.$message({
                  type: "fail",
                  message: response.e
                });
              }
            });
          })
          .catch(() => { });
    },
    reset() {
      this.searchData = {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    exportdata() {
      this.searchData.ReserveTime_Start = null;
      this.searchData.ReserveTime_End = null;
      this.searchData.ReserveInTime_Start = null;
      this.searchData.ReserveInTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0];
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1];
      }
      if (this.searchData.ReserveInTime) {
        this.searchData.ReserveInTime_Start = this.searchData.ReserveInTime[0];
        this.searchData.ReserveInTime_End = this.searchData.ReserveInTime[1];
      }
      this.searchData.IgnoreExpFields = ["ThirdOrderNo","Bouns"];
      ReserveOrderListExport(this.searchData).then(res => {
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
      this.searchData.ReserveInTime_Start = null;
      this.searchData.ReserveInTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0];
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1];
      }
      if (this.searchData.ReserveInTime) {
        this.searchData.ReserveInTime_Start = this.searchData.ReserveInTime[0];
        this.searchData.ReserveInTime_End = this.searchData.ReserveInTime[1];
      }

      ReserveOrderList(this.searchData).then(response => {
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
