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
              <el-col :span="6">
                <el-form-item label="车牌号">
                  <el-input placeholder="请输入车牌号" v-model="searchData.PlateNo" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="订单状态">
                  <el-select v-model="searchData.ReserveStatus" clearable placeholder="全部">
                    <el-option v-for="item in reserveStatus" :key="item.Value" :value="item.Value"
                      :label="item.Name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="预约入场时间">
                  <el-date-picker v-model="searchData.ReserveInTime" type="datetimerange"
                    value-format="yyyy-MM-dd HH:mm:ss" range-separator="至" start-placeholder="开始日期"
                    end-placeholder="结束日期">
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="addReserve" type="primary"><i class="el-icon-plus"></i>新增预约</el-button>
          <el-button plain size="small" @click="exportdata" type="primary"><i class="el-icon-download"></i>导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="OrderNo" label="预约单号" width="120"></el-table-column>
            <el-table-column prop="ThirdOrderNo" label="线下订单号" width="100"></el-table-column>
            <el-table-column prop="PlateNo" label="车牌号" width="100"></el-table-column>
            <el-table-column prop="ReserveInTime" label="预约开始时间" width="160"></el-table-column>
            <el-table-column prop="ReserveOutTime" label="预约结束时间" width="160"></el-table-column>
            <el-table-column prop="RealInTime" label="实际入场时间" width="160"></el-table-column>
            <el-table-column prop="RealOutTime" label="实际出场时间" width="160"></el-table-column>
            <el-table-column prop="ReserveStatusStr" label="预约状态" width="120">
              <template slot-scope="{ row }">
                <span :style="{ color: getColor(row.ReserveStatus) }">{{
                  row.ReserveStatusStr.replace("入位", "入场")
                }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="CancelReasonDesc" label="取消原因" width="160">
              <template slot-scope="{ row }">
                <span v-if="row.ReserveStatus == -1">{{
                  row.CancelReasonDesc
                }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="Remark" label="备注"></el-table-column>
            <el-table-column prop="CreateTime" width="160" label="创建时间/创建人">
              <template slot-scope="{ row }">
                <span>{{ row.CreateTime }}<br />{{ row.Creator }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" width="160" label="修改时间/修改人">
              <template slot-scope="{ row }">
                <span>{{ row.UpdateTime }}<br />{{ row.Updator }}</span>
              </template>
            </el-table-column>
            <el-table-column align="center" label="操作">
              <template slot-scope="{ row }">
                <el-button v-if="row.ReserveStatus == 0" type="text" size="small"
                  @click="cancelReserve(row)">取消预约</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <el-dialog :title="'操作日志'" :visible.sync="dialogLogVisible" width="800px">
      <el-table :data="orderLogs" stripe class="wd-850">
        <el-table-column prop="UID" label="UID"></el-table-column>
        <el-table-column prop="Message" label="操作"></el-table-column>
        <el-table-column prop="CreateTime" label="操作时间"></el-table-column>
      </el-table>
    </el-dialog>

    <el-dialog title="白名单预约申请" :visible.sync="whiteDialogVisible" :close-on-click-modal="false" width="30%">
      <el-form label-position="right" ref="whiteForm" label-width="140px" :model="whiteOrderForm">
        <el-form-item label="车牌号" prop="PlateNo" :rules="{ required: true, message: '请输入车牌号', trigger: 'blur' }">
          <el-input style="width:220px;" v-model="whiteOrderForm.PlateNo"> </el-input>
        </el-form-item>
        <el-form-item label="预约开始时间" prop="ReserveInTime"
          :rules="{ validator: validateReserveTime, required: true,  trigger: 'blur' }">
          <el-date-picker value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss"
            v-model="whiteOrderForm.ReserveInTime" :picker-options="timeOptions" type="datetime" placeholder="选择预约开始时间">
          </el-date-picker>
        </el-form-item>
        <el-form-item label="预约结束时间" prop="ReserveOutTime"
          :rules="{ validator: validateReserveTime, required: true,  trigger: 'blur' }">
          <el-date-picker value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss"
            v-model="whiteOrderForm.ReserveOutTime" :picker-options="timeOptions" type="datetime" placeholder="选择预约结束时间">
          </el-date-picker>
        </el-form-item>
        <el-form-item label="备注说明" prop="Remark">
          <el-input type="textarea" :rows="4" v-model="whiteOrderForm.Remark" placeholder="请输入备注说明"></el-input>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="whiteDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveWhiteOrder">保 存</el-button>
      </span>
    </el-dialog>

    <el-dialog title="取消预约" :visible.sync="cancelDialogVisible" :close-on-click-modal="false" width="30%">
      <el-form label-position="right" ref="cancelOrderForm" label-width="140px" :model="cancelOrderForm">
        <el-form-item label="取消原因" prop="CancelReason" :rules="{ required: true, message: '请选择取消原因', trigger: 'blur' }">
          <el-select placeholder="选择取消原因" v-model="cancelOrderForm.CancelReason">
            <el-option v-for="(item, index) in cancelReasons" :key="index" :label="item.Name"
              :value="item.Value"></el-option>
          </el-select>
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
import {
  WhiteReserveOrderList, WhiteReserveOrderLog,
  WhiteReserveOrderListExport, EditWhiteOrder, CancelReserve,
  CancelReasons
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
      whiteDialogVisible: false,
      whiteOrderForm: {},
      cancelDialogVisible: false,
      cancelReasons: [],
      cancelOrderForm: { CancelReason: 1 },
      timeOptions: {
        disabledDate(date) {
          return date.getTime() < new Date(new Date().setHours(0, 0, 0, 0)).getTime();
        }
      }
    };
  },
  mounted() {
    this.getList();
    CancelReasons({}).then(response => {
      this.cancelReasons = response.d;
    });
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    validateReserveTime(rule, value, callback) {
      if (rule.field == "ReserveInTime") {
        if(!value)
          return callback(new Error('请输入预约开始时间'));
        // 跟当前时间比较
        if(this.$moment(value).isBefore(this.$moment(new Date()))){
          return callback(new Error('预约开始时间不能晚于当前时间'));
        }
        console.log("ReserveInTime111")
      }
      else if (rule.field == "ReserveOutTime") {
        
        if(!this.whiteOrderForm.ReserveOutTime)
          return callback(new Error('请输入预约结束时间'));
        // 跟当前时间比较
        if(this.$moment(value).isBefore(this.$moment(new Date()))){
          return callback(new Error('预约结束时间不能晚于当前时间'));
        }
        if(this.$moment(value).isBefore(this.$moment(this.whiteOrderForm.ReserveInTime))){
          return callback(new Error('预约结束时间不能晚于预约开始时间'));
        }
      } 
      callback();
    },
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
      WhiteReserveOrderLog({ ID: 0, RefID: row.OrderNo }).then(response => {
        this.orderLogs = response.d;
        this.dialogLogVisible = true;
      });
    },
    addReserve() {
      this.whiteDialogVisible = true
      this.whiteOrderForm = {}
    },
    cancelReserve(row) {
      this.cancelDialogVisible = true
      // row.CancelReason = 1;
      this.cancelOrderForm = row
    },
    doCancelReserve() {
      this.$refs["cancelOrderForm"].validate(valid => {
        if (!valid)
          return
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
            CancelReserve({
              id: this.cancelOrderForm.ID,
              CancelReason: this.cancelOrderForm.CancelReason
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
      })

    },
    saveWhiteOrder() {
      this.$refs["whiteForm"].validate(valid => {
        if (valid) {
          // 保存
          EditWhiteOrder(this.whiteOrderForm).then(response => {
            if (response.m == 1 && response.d) {
              this.$message({
                message: "保存成功",
                type: "success",
                duration: 1500
              });
              this.getList()
              this.whiteDialogVisible = false;
            }
            else {
              // this.$message({ message: response.e, type: "warning" });
            }
          });
        }
      });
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
      WhiteReserveOrderListExport(this.searchData).then(res => {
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
            .catch(() => { });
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

      WhiteReserveOrderList(this.searchData).then(response => {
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
