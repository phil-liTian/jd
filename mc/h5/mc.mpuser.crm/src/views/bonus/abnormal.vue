<template>
  <div class="app-container">
    <div class="bonus-list-main pg-box">
      <page-head name="异常积分审核" />
      <el-form
        ref="form"
        v-model="formData"
        class="memberpool-search-form search-form"
        size="large"
        label-width="170px"
        :rules="rules"
        :model="formData"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="会员卡号" prop="cardNo">
              <el-input
                v-model="formData.cardNo"
                maxlength="20"
                placeholder="请输入"
                clearable
                @input="inputHandle"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号" prop="mobile">
              <el-input
                v-model="formData.mobile"
                maxlength="30"
                placeholder="请输入"
                clearable
                @input="inputHandle"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="处理状态" prop="syncState">
              <el-select v-model="formData.syncState" style="width: 100%" clearable>
                <el-option
                  v-for="(item, index) in syncStatesOptions"
                  :key="index"
                  :value="item.id"
                  :label="item.name"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="积分类型" prop="bonusAction">
              <el-select v-model="formData.bonusAction" style="width: 100%" clearable>
                <el-option
                  v-for="(item, index) in bonusTypes"
                  :key="index"
                  :value="item.code"
                  :label="item.desc"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="16">
            <el-form-item class="large-box" label="积分时间" prop="bonusTime">
              <el-date-picker
                v-model="formData.bonusTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="['00:00:00', '23:59:59']"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div
        v-if="checkPermission('BonusHistoryUserLimitListExport') && table.total > 0"
        class="pg-operation-box"
      >
        <el-button icon="el-icon-download" plain size="small" type="primary" @click="exportHandle"
          >导出</el-button
        >
      </div>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            ref="multipleTable"
            :data="table.data"
            stripe
          >
            <el-table-column prop="cardNo" label="会员卡号" min-width="140" />
            <el-table-column prop="mobile" label="手机号" min-width="120" />
            <el-table-column prop="bonusTime" label="积分时间" min-width="160" />
            <el-table-column prop="bonusAction" label="积分类型" min-width="120">
              <template slot-scope="{ row }">
                <span>{{ bonusActionFilter(row.bonusAction) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="shopName" label="商户" min-width="120" />
            <el-table-column prop="commericalTypeName" label="业态" min-width="120" />            
            <el-table-column prop="tradeTime" label="消费时间" min-width="160">
              <template slot-scope="{ row }">
                <span>{{ row.bonusAction==1 ?  row.tradeTime : "--" }}</span>
              </template>
            </el-table-column>         
            <el-table-column prop="amount" label="积分金额" min-width="120">
              <template slot-scope="{ row }">
                <span>{{ row.bonusAction==1 ?  row.amount : "--" }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="tradeSerialNo" label="交易流水号" min-width="180" />
            <el-table-column prop="bonus" label="实际获得积分" min-width="120">
              <template slot-scope="{ row }">
                <span>{{ row.auditStatus == 3 ? "--" : row.bonus }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="desiredBonus" label="应得积分" min-width="120" />
            <el-table-column prop="exceedLimitReason" label="异常原因" width="164">
              <template slot-scope="{ row }">
                <span :title="row.exceedLimitReason">{{
                  row.exceedLimitReason | exceedLimitReasonFilter
                }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="auditStatus" label="处理状态" min-width="120">
              <template slot-scope="{ row }">
                <span>{{ row.auditStatus | auditStatusFilter }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="auditor" label="处理人" min-width="120" />
            <el-table-column prop="auditTime" label="处理时间" min-width="160" />
            <el-table-column prop="auditRemark" label="处理备注" min-width="240">
              <template slot-scope="{ row }">
                <span :title="row.auditRemark">{{ row.auditRemark | auditRemarkFilter }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" min-width="120" fixed="right">
              <template slot-scope="{ row }">
                <span v-if="checkPermission('BonusHistoryUserLimitAudit')">
                  <el-button v-if="row.auditStatus == 3" type="text" @click="showDetail(row)"
                    >处理</el-button
                  >
                </span>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="pageIndex"
          :limit.sync="pageSize"
          @pagination="pagination"
        />
      </div>
      <el-dialog
        title="异常积分审核"
        :visible.sync="dialogVisible"
        top="50px"
        width="600px"
        :before-close="dialoghandleClose"
        :close-on-click-modal="false"
      >
        <check-page
          v-if="message"
          ref="check"
          :message="message"
          :member="member"
          :bonus-types="bonusTypes"
        />
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose">取 消</el-button>
          <el-button type="primary" :loading="handleLoading" @click="checkHandle">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { auditStatus } from "@/utils/enum";
import {
  getAbnormalList,
  getStoresList,
  getBonusType,
  getMemberMsg,
  getMemberMsgByUserId,
  checkAbnormal,
  getMaxAuditBonus,
  exportBonusHistoryAudits
} from "@/api/memberpool";
import { parseTime } from "@/utils/index";
import checkPage from "./components/checkpage";
import { validateMobile } from "@/utils/validate";

export default {
  name: "Changeloglist",
  components: {
    Pagination,
    checkPage
  },
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.formData.mobile || this.formData.cardNo || this.esSearch) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入积分时间"));
        }
      }
    };
    return {
      formData: {
        cardNo: "",
        mobile: "",
        bonusTime: ["", ""],
        bonusAction: "",
        syncState: ""
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        bonusTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      options: [],
      bonusTypes: [],
      table: {
        loading: true,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      dialogVisible: false,
      // message: null,
      message: {
        bonusAction: "",
        exceedLimitReason: "",
        bonus: "",
        id: "",
        maxBonus: ""
      },
      member: {
        cardNo: "",
        cardTitle: "",
        userName: "",
        mobile: "",
        memberId: "",
        projectId: ""
      },
      syncStates: auditStatus,
      handleLoading: false
    };
  },
  created() {
    this.formData.cardNo = this.$route.query.cardno;
    this.formData.mobile = this.$route.query.mobile;
    
    this.initCreateTimeRange();
    this.getList();
    this.getOptions();
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "esSearch"]),
    syncStatesOptions() {
      const syncStates = { ...this.syncStates };
      return Object.getOwnPropertyNames(syncStates).map(m => {
        return {
          id: m,
          name: syncStates[m]
        };
      });
    }
  },
  methods: {
    inputHandle(val) {
      if (!this.esSearch) {
        if (val && val != "") {
          this.formData.bonusTime = null;
        } else {
          this.initCreateTimeRange();
        }
      }
    },
    // 初始化开卡时间范围为31天
    initCreateTimeRange() {
      if (!this.esSearch) {
        const dayEnd = new Date(
          new Date(new Date().toLocaleDateString()).getTime() + 24 * 60 * 60 * 1000 - 1
        );
        const dayStart = new Date(
          new Date(new Date().toLocaleDateString()).setDate(dayEnd.getDate() - 31)
        );
        this.formData.bonusTime = [dayStart, dayEnd];
      }
    },
    checkHandle() {
      this.$refs.check
        .getFormData()
        .then(res => {
          this.handleLoading = true;
          checkAbnormal(res)
            .then(_res => {
              this.handleLoading = false;
              if (_res && _res.bizCode == 1) {
                this.dialoghandleClose();
                this.getList();
              } else {
                this.$message.error(_res.msg);
              }
            })
            .catch(err => {
              this.handleLoading = false;
            });
        })
        .catch(() => {});
    },
    dialoghandleClose() {
      this.message = null;
      this.dialogVisible = false;
    },
    showDetail(row) {
      this.message = {
        bonusAction: "",
        exceedLimitReason: "",
        bonus: "",
        id: "",
        maxBonus: ""
      };
      Object.assign(this.message, row);
      this.dialogVisible = true;
      getMemberMsgByUserId({
        userId: row.userId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            Object.assign(this.member, res.data);
            this.member.projectId = row.projectId;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
      getMaxAuditBonus({
        bonusHistoryUserId: row.id
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.message.maxBonus = res.data;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
    },
    getOptions() {
      getStoresList({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.options = res.data;
          }
        })
        .catch(err => {});
      getBonusType()
        .then(res => {
          if (res && res.bizCode == 1) {
            this.bonusTypes = [...res.data];
          }
        })
        .catch(err => {});
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    searchTable() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.pageIndex = 1;
        this.pageSize = 10;
        this.table.data = [];
        this.table.loading = true;
        this.getList();
      });
    },
    getList() {
      const bonusTimeStart =
        this.formData.bonusTime && this.formData.bonusTime[0]
          ? parseTime(this.formData.bonusTime[0])
          : "";
      const bonusTimeEnd =
        this.formData.bonusTime && this.formData.bonusTime[1]
          ? parseTime(this.formData.bonusTime[1])
          : "";
      getAbnormalList({
        auditStatus: this.formData.syncState,
        bonusAction: this.formData.bonusAction,
        cardNo: this.formData.cardNo,
        mobile: this.formData.mobile,
        bonusTimeStart: bonusTimeStart,
        bonusTimeEnd: bonusTimeEnd,
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          // console.log(res)
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },
    bonusActionFilter(val) {
      if (!val) return "";
      const obj = this.bonusTypes.find(f => f.code == val);
      return obj ? obj.desc : "";
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.exportBonusHistoryAudits(res.type);
          }
        });
    },
    async exportBonusHistoryAudits(exportCount) {
      const bonusTimeStart =
        this.formData.bonusTime && this.formData.bonusTime[0]
          ? parseTime(this.formData.bonusTime[0])
          : "";
      const bonusTimeEnd =
        this.formData.bonusTime && this.formData.bonusTime[1]
          ? parseTime(this.formData.bonusTime[1])
          : "";
      const submitdata = {
        auditStatus: this.formData.syncState,
        bonusAction: this.formData.bonusAction,
        cardNo: this.formData.cardNo,
        mobile: this.formData.mobile,
        bonusTimeStart: bonusTimeStart,
        bonusTimeEnd: bonusTimeEnd,
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId
      };
      let res = await exportBonusHistoryAudits(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          let that = this,
            { groupId, projectId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              that.$router.push({
                name: "exportProjectList",
                query: { orgId: groupId, projectId, appId: 5 }
              });
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }else{
        this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
      }
    }
  },
  filters: {
    auditStatusFilter(val) {
      if (!val) return "";
      return auditStatus[val];
    },
    exceedLimitReasonFilter(val) {
      if (!val) return "";
      if (val.length > 9) {
        return val.slice(0, 9) + "...";
      }
      return val;
    },
    auditRemarkFilter(val) {
      if (!val) return "";
      if (val.length > 9) {
        return val.slice(0, 56) + "...";
      }
      return val;
    }
  }
};
</script>

<style lang="scss" scoped>
.bonus-list-main {
  .memberpool-search-form {
    padding: 20px;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
  .green {
    color: #67c23a;
  }
  .red {
    color: #f56c6c;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #e4e7ed !important;
  }
}
</style>
