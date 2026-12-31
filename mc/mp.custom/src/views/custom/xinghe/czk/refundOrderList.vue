<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="getStoredCardOrderList"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单编号">
                  <el-input
                    placeholder="订单编号"
                    v-model="searchData.orderNo"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户手机号">
                  <el-input
                    placeholder="用户手机号"
                    v-model="searchData.mobile"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="退款时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrderExport')" @click="Export()" type="primary">退款单导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="80" label="ID"></el-table-column>
          <el-table-column prop="orderNo" width="180" label="订单编号"></el-table-column>
          <el-table-column prop="storeCardNo" width="150" label="提货卡号"></el-table-column>
          <el-table-column prop="refundOrderNo" width="180" label="退款单号"></el-table-column>
          <el-table-column prop="mobile" label="会员手机号"></el-table-column>
          <el-table-column prop="displayAmount" label="购卡/充值金额"></el-table-column>
          <el-table-column prop="refundAmount" label="退款金额"></el-table-column>
          <el-table-column prop="refundTime" width="160" label="退款时间"></el-table-column>
          <el-table-column prop="refundStatus" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.refundStatus)">{{
                row.refundStatusStr
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="refundSuccessTime" width="160" label="退款到账时间"></el-table-column>
          <el-table-column prop="operation" label="操作" fixed="right" width="160">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
              <el-button
                type="text"
                size="small"
                v-if="checkPermission('XH_StoreCardOrderRefund') && row.refundStatus == 4"
                @click="storeFall(row.id, row.orderNo)"
                >管理员退款
              </el-button>
              <!-- <el-button
                type="text"
                size="small"
                v-if="row.refundStatus == 2 && row.refundAuditStatus==0"
                @click="refundAudit(row.id, row.orderNo)"
                >退款审核
              </el-button> -->
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>

    <!-- <el-dialog title="退款审核" :visible.sync="refundDialogVisible">
      <el-form>
        <el-form-item label="审核类型" label-width="140px">
          <el-radio-group v-model="refundStatus">
            <el-radio :label="1">通过</el-radio>
            <el-radio :label="-1">驳回</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="审核备注" label-width="140px">
          <el-input type="textarea" style="width:400px;" :rows="2" placeholder="请输入审核备注" v-model="refundRemark"> </el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="refundDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="auditConfirm">确 定</el-button>
      </div>
    </el-dialog> -->
  </div>
</template>
    <script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import moment from "moment";

import {
  GetStoredCardRefundOrderList,
  GetStoredCardRefundOrderLogs,
  RefundByAdmin
  // RefundAuditByAdmin
} from "@/api/xingheCZK-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      dialogLogVisible: false,
      logsData: [],
      searchData: {
        orderNo: "",
        mobile: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      },
      refundDialogVisible: false,
      refundStatus:1,
      refundRemark:"",
      refundId:0
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {},
  watch: {
    // 监听开始时间和结束时间的变化，校验时间跨度
    'searchData.timeStart': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    },
    'searchData.timeEnd': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    }
  },
  methods: {
    // 校验日期范围是否超过1年
    validateDateRange() {
      if (this.searchData.timeStart && this.searchData.timeEnd) {
        const startDate = moment(this.searchData.timeStart)
        const endDate = moment(this.searchData.timeEnd)
        
        // 计算时间差，单位为年
        const yearsDiff = endDate.diff(startDate, 'years', true)
        
        if (yearsDiff > 1) {
          this.$message.warning('查询时间范围不能超过1年，请重新选择日期范围')
          return false
        }
      }
      return true
    },
    getStoredCardOrderList: GetStoredCardRefundOrderList,
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/XingHe/ExportStoredCardRefundOrderList?${parm}`;
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 2) return "warning";
      else if (status == 4) return "danger";
      else return "info";
    },
    showLogs(oid) {
      GetStoredCardRefundOrderLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialogLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    refundAudit(id, ono) {
      this.refundDialogVisible = true
      this.refundId = id
      this.refundRemark=""
      this.refundStatus=1
    },
    auditConfirm()
    {
      // RefundAuditByAdmin({ id: this.refundId, type: 1, auditStatus:this.refundStatus, remark:this.refundRemark }).then(response => {
      //       if (response.m == 1) {
      //         if (response.d.bizCode == 1 && response.d.data) {
      //           this.$message({
      //             message: "退款审核成功",
      //             type: "success",
      //             onClose: () => {
      //               window.location.reload();
      //             }
      //           });
      //           this.refundDialogVisible = false
      //         } else {
      //           this.$message.error(response.d.msg);
      //         }
      //       } else {
      //         this.$message.error(response.e);
      //       }
            
      //     });
    },
    storeFall(roid, oNo) {
      var self = this;
      self
        .$confirm("此操作将会对该订单进行重新发起退款, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          RefundByAdmin({ id: roid, type: 2, orderNo: oNo }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "退款发起成功",
                  type: "success",
                  onClose: () => {
                    // window.location.reload();
                    self.getStoredCardOrderList();

                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => {});
    },
    resetFun() {
      this.searchData = {
        orderNo: "",
        mobile: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      };
    }
  }
};
</script>
    <style lang="scss">
.cbcreject {
  color: red;
}

.cbcrepass {
  color: white;
}
</style>