<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select v-model="searchData.status" placeholder="领取状态" clearable>
                    <el-option label="通过" value="1"></el-option>
                    <el-option label="待审核" value="0"></el-option>
                    <el-option label="驳回" value="-1"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发送积分状态">
                  <el-select
                    v-model="searchData.rewardBonusStatus"
                    placeholder="发送积分状态"
                    clearable
                  >
                    <el-option label="成功" value="1"></el-option>
                    <el-option label="失败" value="-1"></el-option>
                    <el-option label="超时" value="-2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发券状态">
                  <el-select
                    v-model="searchData.rewardCouponStatus"
                    placeholder="发券状态"
                    clearable
                  >
                    <el-option label="成功" value="1"></el-option>
                    <el-option label="失败" value="-1"></el-option>
                    <el-option label="超时" value="-2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input v-model="searchData.activityName" clearable></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="10">
                <el-form-item label="签到时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="startTime"
                    endKey="endTime"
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
          <el-button size="small" type="primary" plain @click="batchAudit()">批量通过</el-button>
          <el-button size="small" type="primary" plain @click="exportRecord()">导出</el-button>
        </div>
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @selection-change="selectionChange"
          >
            <el-table-column type="selection" width="55" :selectable="selectAble"></el-table-column>
            <el-table-column prop="activityId" label="活动ID"></el-table-column>
            <el-table-column prop="activityName" label="活动名称" width="200"> </el-table-column>
            <el-table-column prop="userName" label="用户名" width="200"> </el-table-column>
            <el-table-column prop="cardNo" label="会员卡号" width="200"> </el-table-column>
            <el-table-column prop="mobile" label="手机号" width="200"> </el-table-column>
            <el-table-column prop="createTime" label="签到时间" width="200"> </el-table-column>
            <el-table-column prop="status" label="签到状态" width="200">
              <template slot-scope="{ row }">
                {{ auditStatus[row.status] }}
              </template>
            </el-table-column>
            <el-table-column prop="rewardBonusStatus" label="奖励积分状态" width="200">
              <template slot-scope="{ row }">
                {{ row.rewardBonusStatus ? rewardStatus[row.rewardBonusStatus] : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="rewardCouponStatus" label="奖励券状态" width="200">
              <template slot-scope="{ row }">
                {{ row.rewardCouponStatus ? rewardStatus[row.rewardCouponStatus] : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="auditInfo" label="修改人/修改时间" width="300">
              <template slot-scope="{ row }" v-if="row.status != 0">
                {{
                  `${row.auditInfo.operatorName}/${$moment(row.auditInfo.operatorTime).format(
                    "YYYY-MM-DD HH:mm:ss"
                  )}`
                }}
              </template>
              <template v-else> -- </template>
            </el-table-column>
            <el-table-column prop="auditInfo" label="备注" width="300">
              <template slot-scope="{ row }" v-if="row.status != 0">
                {{ row.auditInfo.remarks || "--" }}
              </template>
              <template v-else> -- </template>
            </el-table-column>
            <el-table-column prop="operation" width="200" label="操作" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="auditRecord(row.id)"
                  v-if="row.status == 0"
                  >审核
                </el-button>
                <el-button type="text" size="small" @click="auditRecord(row.id)" v-else
                  >查看
                </el-button>
                <el-button type="text" size="small" @click="showLogs(row.id)">日志 </el-button>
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
    <el-dialog title="审核" :visible.sync="isShowAuditDialog" width="60%" v-if="isShowAuditDialog">
      <el-form :model="dialogFormData" label-width="180px">
        <el-form-item label="打卡宣言：" class="wd-700">
          {{ dialogFormData.declaration || "无" }}
        </el-form-item>
        <el-form-item label="打卡图片：" class="wd-700">
          <img :src="formatImgUrl(dialogFormData.picture)" v-if="dialogFormData.picture" width="90%"/>
          <span v-else>无</span>
        </el-form-item>
        <el-form-item label="审核：" class="wd-700" v-if="dialogFormData.recordStatus == 0">
          <el-select v-model="dialogFormData.status" placeholder="审核状态" clearable>
            <el-option label="通过" value="1"></el-option>
            <el-option label="驳回" value="-1"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="审核结果" v-else>
          {{ auditStatus[dialogFormData.recordStatus] }}
        </el-form-item>
        <el-form-item
          label="驳回原因："
          prop="remarks"
          class="wd-700"
          v-if="dialogFormData.status == -1"
          :rules="[{ required: true, message: '请输入驳回原因', trigger: 'blur' }]"
        >
          <el-input
            v-model="dialogFormData.remarks"
            placeholder="请输入驳回原因"
            type="textarea"
            :rows="5"
          ></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowAuditDialog = false" v-if="dialogFormData.recordStatus != 0"
          >关闭</el-button
        >
        <el-button @click="doAuditRecord()" v-if="dialogFormData.recordStatus == 0" type="primary"
          >审核</el-button
        >
        <el-button @click="isShowAuditDialog = false" v-if="dialogFormData.recordStatus == 0"
          >取消</el-button
        >
      </div>
    </el-dialog>
    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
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
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import {
  GetPunchInRecordList,
  GetPunchInRecord,
  AuditPunchIn,
  BatchAuditPunchIn,
  GetPunchInRecordLogs,
  ExportPunchInRecordList
} from "@/api/wy-api";
import { mapGetters } from "vuex";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { exportExcel } from "@/utils/excel";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        status: "",
        rewardBonusStatus: "",
        rewardCouponStatus: "",
        activityName: "",
        startTime: "",
        endTime: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      auditStatus: {
        "-1": "已驳回",
        0: "待审核",
        1: "审核通过"
      },
      auditStatusEnum: {
        "-1": "驳回",
        1: "通过"
      },
      rewardStatus: {
        1: "成功",
        "-1": "失败",
        "-2": "超时"
      },
      isShowAuditDialog: false,
      dialogFormData: {
        title: "审核",
        status: "",
        remarks: "",
        declaration: "",
        picture: ""
      },
      selectTable: [],
      dialoglogVisible: false,
      logsData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.query.activityId && this.$route.query.activityId > 0) {
      this.searchData.activityId = this.$route.query.activityId;
    }
    this.getList();
  },
  methods: {
    // exportRecord() {
    //   let mallid = this.mallId;
    //   ExportPunchInRecordList(this.searchData).then(res => {
    //     exportExcel(res, "打卡记录"+this.$moment().format('YYYYMMDDHHmmssSSS'));
    //   });
    // },
    exportRecord() {
      let data = { ...this.searchData };
      data.mallId = this.mallId;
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
      //window.open(`http://localhost:8081/YuBei/noauth/ExportPunchInRecordList?${parm}`);
      window.open(`${process.env.VUE_APP_LOCAL}api/customv3/YuBei/ExportPunchInRecordList?${parm}`);
    },
    showLogs(id) {
      GetPunchInRecordLogs({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialoglogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    selectionChange(value) {
      this.selectTable = _.cloneDeep(value);
    },
    batchAudit() {
      if (this.selectTable == null || this.selectTable.length == 0) {
        this.$message.error("请选择需要审核通过的打卡记录");
        return;
      }
      this.$confirm("确定审核通过选中的打卡记录?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          BatchAuditPunchIn({
            ids: this.selectTable.map(item => item.id),
            MallID: this.mallId,
            status: 1
          }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        })
        .catch(() => {});
    },
    formatImgUrl(path, width, height) {
      var lowerPath = path.toLowerCase();
      var httpsIndex = lowerPath.indexOf("https");
      var httpIndex = lowerPath.indexOf("http");
      if (httpIndex >= 0 || httpsIndex >= 0) {
        return path;
      } else {
        return formatImgUrl(path, width, height);
      }
    },
    doAuditRecord() {
      AuditPunchIn(this.dialogFormData)
        .then(res => {
          if (res.m == 1) {
            this.isShowAuditDialog = false;
            if (res.d.bizCode == 1) {
              this.$message({
                message: res.d.msg || "处理中请稍后",
                type: "success",
                onClose: res => {
                  this.getList();
                }
              });
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.e);
          }
        })
        .catch({});
    },
    selectAble(item) {
      if (item.status == 0) {
        return true;
      } else {
        return false;
      }
    },
    auditRecord(id) {
      GetPunchInRecord({ id })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              var dialogFormData = {
                id,
                title: "审核",
                status: "",
                remarks: "",
                declaration: response.d.data.declaration,
                picture: response.d.data.picture,
                recordStatus: response.d.data.status
              };
              this.dialogFormData = dialogFormData;
              this.isShowAuditDialog = true;
            } else {
              self.$message.error(response.d.msg);
            }
          } else {
            self.$message.error(response.e);
          }
        })
        .catch(() => {});
    },
    dateChangeHandle(val) {
      if (val) {
        this.searchData.createTimeStart = val[0];
        this.searchData.createTimeEnd = val[1];
      } else {
        this.searchData.createTimeStart = "";
        this.searchData.createTimeEnd = "";
      }
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      GetPunchInRecordList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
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
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
