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
                <el-form-item label="广播名称">
                  <el-select v-model="searchData.CategoryId" placeholder="物品种类" clearable>
                    <el-option
                      v-for="item in categories"
                      :key="item.ID"
                      :label="item.Name"
                      :value="item.ID"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="联系人手机号">
                  <el-input
                    placeholder="联系人手机号"
                    v-model="searchData.Mobile"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="下单状态" prop="Time">
                  <el-select v-model="searchData.OrderStatus" placeholder="下单状态" clearable>
                    <el-option
                      v-for="item in orderStatusEnum"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="审核状态" prop="Time">
                  <el-select v-model="searchData.AuditStatus" placeholder="审核状态" clearable>
                    <el-option
                      v-for="item in auditStatusEnum"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="广播状态" prop="Time">
                  <el-select v-model="searchData.BroadcastStatus" placeholder="广播状态" clearable>
                    <el-option
                      v-for="item in broadcastStatusEnum"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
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
             <el-button plain size="small" @click="exportRecord" type="primary" v-if="checkPermission('HJServiceBroadcastExport')">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="OrderNo" label="订单编号" width="180"> </el-table-column>
            <el-table-column prop="CategoryName" label="广播名称"> </el-table-column>
            <el-table-column label="联系人姓名" prop="UserName" width="180"></el-table-column>
            <el-table-column label="联系人手机号" prop="Mobile" width="180"></el-table-column>
            <el-table-column prop="OrderStatus" label="下单状态">
              <template slot-scope="{ row }">
                {{ orderStatus[row.OrderStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="下单时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="AuditStatus" label="审核状态" width="180">
              <template slot-scope="{ row }">
                {{ row.OrderStatus != -1 ? auditStatus[row.AuditStatus] : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="AuditTime" label="审核时间" width="180">
              <template slot-scope="{ row }">
                {{
                  row.AuditTime && row.OrderStatus != -1
                    ? $moment(row.AuditTime).format("YYYY-MM-DD HH:mm:ss")
                    : "--"
                }}
              </template>
            </el-table-column>
            <el-table-column prop="BroadcastStatus" label="广播状态">
              <template slot-scope="{ row }">
                {{ row.OrderStatus != -1 ? broadcastStatus[row.BroadcastStatus] : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="BroadcastTime" label="广播时间" width="180">
              <template slot-scope="{ row }">
                {{
                  row.BroadcastStatus == 2 && row.OrderStatus != -1
                    ? $moment(row.BroadcastTime).format("YYYY-MM-DD HH:mm:ss")
                    : "--"
                }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="showDetail(row.ID)">查看详情</el-button>
                <el-button type="text" size="small" @click="showLogs(row.ID)">操作记录</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="updateAuditStatus(row.ID)"
                  v-if="row.AuditStatus == 1"
                  >审核
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="updateBroadcastStatus(row.ID)"
                  v-if="row.BroadcastStatus == 1"
                  >广播
                </el-button>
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
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowUpdateStatusDialog"
      width="60%"
      v-if="isShowUpdateStatusDialog"
    >
      <el-form :model="updateStatusFormData" label-width="180px" ref="updateStatusFormData">
        <el-form-item
          label="审核状态更新成："
          prop="Status"
          class="wd-700"
          :rules="[{ required: true, message: '请选择状态', trigger: 'change' }]"
        >
          <el-select v-model="updateStatusFormData.Status" placeholder="状态">
            <el-option
              v-for="item in updateStatusEnum"
              :key="item.key"
              :label="item.value"
              :value="item.key"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="预置驳回原因："
          prop="Remark"
          class="wd-700"
          v-if="updateStatusFormData.Status == 2"
        >
           <el-select v-model="updateStatusFormData.Remark1" @change="remark1Change">
                <el-option v-for="(item,index) in rejectReasons" :key="index" :value="item" :label="item"></el-option>
           </el-select>
        </el-form-item>
        <el-form-item
          label="驳回原因："
          prop="Remark"
          class="wd-700"
          v-if="updateStatusFormData.Status == 2"
          :rules="[{ required: true, message: '请填写驳回原因', trigger: 'blur' }]"
        >
          <el-input type="textarea" :rows="4" v-model="updateStatusFormData.Remark"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowUpdateStatusDialog = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateStatus">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="变更状态"
      :visible.sync="isShowUpdateBroadcastStatusDialog"
      width="30%"
      v-if="isShowUpdateBroadcastStatusDialog"
    >
      <span>广播状态更新成：</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="doUpdateBroadcastStatus(4)">取消广播</el-button>
        <el-button type="primary" @click="doUpdateBroadcastStatus(3)">已广播</el-button>
      </span>
    </el-dialog>
    <el-dialog
      title="订单详情"
      :visible.sync="isShowDetailDialog"
      width="60%"
      v-if="isShowDetailDialog"
    >
      <el-form :model="dialogFormData" label-width="180px">
        <el-divider content-position="center">服务信息</el-divider>
        <el-form-item label="项目类型：" class="wd-700">
          {{ dialogFormData.CategoryName }}
        </el-form-item>
        <el-form-item label="下单时间：" class="wd-700">
          {{ $moment(dialogFormData.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
        </el-form-item>
        <el-form-item label="下单状态：" class="wd-700">
          {{ orderStatus[dialogFormData.OrderStatus] }}
        </el-form-item>
        <el-form-item label="审核状态：" class="wd-700">
          {{ auditStatus[dialogFormData.AuditStatus] }}
        </el-form-item>
        <el-form-item label="审核时间：" class="wd-700" v-if="dialogFormData.AuditTime">
          {{
            dialogFormData.AuditTime
              ? $moment(dialogFormData.AuditTime).format("YYYY-MM-DD HH:mm:ss")
              : "--"
          }}</el-form-item
        >
        <!-- <el-form-item label="预置驳回原因：" class="wd-700" v-if="dialogFormData.AuditStatus == -1">
          {{ dialogFormData.PresetRejectReason }}
        </el-form-item> -->
        <el-form-item label="驳回原因：" class="wd-700" v-if="dialogFormData.AuditStatus == -1">
          {{ dialogFormData.RejectReason }}</el-form-item
        >
        <el-form-item label="广播状态：" class="wd-700">
          {{ broadcastStatus[dialogFormData.BroadcastStatus] }}</el-form-item
        >
        <el-form-item
          label="广播时间："
          class="wd-700"
          v-if="dialogFormData.BroadcastStatus == 2"
          >{{
            dialogFormData.BroadcastStatus == 2
              ? $moment(dialogFormData.BroadcastTime).format("YYYY-MM-DD HH:mm:ss")
              : "--"
          }}</el-form-item
        >
        <el-divider content-position="center">广播内容</el-divider>
        <el-form-item label="广播内容：" class="wd-700">
          {{ dialogFormData.BroadcastContent }}
        </el-form-item>
        <el-form-item label="广播备注：" class="wd-700">
          {{ dialogFormData.BroadcastsRemarks }}
        </el-form-item>
        <el-form-item label="广播次数：" class="wd-700">
          {{ dialogFormData.BroadcastsNumber }}
        </el-form-item>
        <el-divider content-position="center">联系人信息</el-divider>
        <el-form-item label="联系人手机号：" class="wd-700">
          {{ dialogFormData.Mobile }}
        </el-form-item>
        <el-form-item label="联系人姓名：" class="wd-700">
          {{ dialogFormData.UserName }}
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowDetailDialog = false">关闭</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  getBroadcastRegistrationRecordPageList,
  GetBroadcastRegistrationRecordLogs,
  updateBroadcastRegistrationRecordStatus,
  getBroadcastRegistrationRecord,
  getServiceRegisterConfig
} from "@/api/hj-api";
import { mapGetters } from "vuex";
import { uploadFile } from "@/utils";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        OrderStatus: "",
        Mobile: "",
        CategoryId: "",
        AuditStatus: "",
        BroadcastStatus: "",

        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      logsData: [],
      tableData: [],
      dialoglogVisible: false,
      auditStatus: {
        "-1": "审核驳回",
        0: "--",
        1: "待审核",
        2: "审核通过"
      },
      orderStatus: {
        "-1": "已取消",
        0: "",
        1: "已下单",
        2: "已关闭"
      },
      broadcastStatus: {
        "-1": "取消广播",
        0: "--",
        1: "待广播",
        2: "已广播"
      },
      updateStatusEnum: [
        {
          key: 1,
          value: "审核通过"
        },
        {
          key: 2,
          value: "审核驳回"
        }
      ],
      orderStatusEnum: [
        {
          key: -1,
          value: "已取消"
        },
        {
          key: 1,
          value: "已下单"
        }
      ],
      auditStatusEnum: [
        {
          key: -1,
          value: "审核驳回"
        },
        {
          key: 1,
          value: "待审核"
        },
        {
          key: 2,
          value: "审核通过"
        }
      ],
      broadcastStatusEnum: [
        { key: -1, value: "取消广播" },
        { key: 1, value: "待广播" },
        { key: 2, value: "已广播" }
      ],
      isShowUpdateStatusDialog: false,
      updateStatusFormData: null,
      isShowUpdateBroadcastStatusDialog: false,
      isShowDetailDialog: false,
      dialogFormData: null,
      categories: [],
      rejectReasons: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getConfig();
  },
  methods: {
    remark1Change(e){
      debugger
       this.updateStatusFormData.Remark=e
    },
    getConfig() {
      this.loading = true;
      getServiceRegisterConfig({ Type: 3, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.categories = _.cloneDeep(res.d.data.Categories);
              this.rejectReasons = _.cloneDeep(res.d.data.RejectReasons || []);
            }
            this.loading = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    validateRemark(rule, value, callback) {
      if (this.updateStatusFormData.Status == 2 && !this.updateStatusFormData.Remark) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    updateBroadcastStatus(id) {
      this.updateStatusFormData = _.cloneDeep({
        id: id,
        Status: "",
        Remark: ""
      });
      this.isShowUpdateBroadcastStatusDialog = true;
    },
    doUpdateBroadcastStatus(status) {
      updateBroadcastRegistrationRecordStatus({
        id: this.updateStatusFormData.id,
        Status: status
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.isShowUpdateBroadcastStatusDialog = false;
            this.getList();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    //审核
    updateAuditStatus(id) {
      this.updateStatusFormData = _.cloneDeep({
        id: id,
        Status: "",
        Remark: ""
      });
      this.dialogTitle="审核"
      this.isShowUpdateStatusDialog = true;
    },
    doUpdateStatus() {
      this.$refs.updateStatusFormData.validate(valid => {
        if (valid) {
          updateBroadcastRegistrationRecordStatus(this.updateStatusFormData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.isShowUpdateStatusDialog = false;
                this.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    showDetail(id) {
      getBroadcastRegistrationRecord({ id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            data.isEdit = true;
            this.dialogFormData = _.cloneDeep(data);
            this.isShowDetailDialog = true;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    showLogs(id) {
      GetBroadcastRegistrationRecordLogs({ id }).then(response => {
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
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      getBroadcastRegistrationRecordPageList(this.searchData).then(response => {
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
      // this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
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
      window.open(
        `${process.env.VUE_APP_LOCAL}api/customv3/HJ/Export/BroadcastRegistrationRecord?${parm}`
      );
    },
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
