<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box">
      <page-head name="退货退积分记录" />
      <el-form
        ref="form"
        v-model="formData"
        class="memberpool-search-form search-form"
        size="large"
        label-width="100px"
        :rules="rules"
        :model="formData"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="积分池" prop="bonusPoolId">
              <el-select
                v-model="formData.bonusPoolId"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in poolsOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="项目" prop="projectId">
              <el-select
                v-model="formData.projectId"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in projectOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="会员卡号" prop="cardNo">
              <el-input v-model="formData.cardNo" placeholder="请输入" maxlength="20" clearable />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row>
          <el-col :span="8">
            <el-form-item label="手机号" prop="mobile">
              <el-input v-model="formData.mobile" placeholder="请输入" maxlength="30" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="操作渠道" prop="consBonusOrigin">
              <el-select
                v-model="formData.consBonusOrigin"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in channelsOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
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
            <el-form-item label="消费时间" prop="tradeTime">
              <el-date-picker
                v-model="formData.tradeTime"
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
          <el-col :span="8">
            <el-form-item label="退货时间" prop="createTime">
              <el-date-picker
                v-model="formData.createTime"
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
            <el-form-item label prop>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()">
                搜索
              </el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div
        v-if="checkPermission('GroupReturnBonusHistoryListExport') && table.total > 0"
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
            <el-table-column prop="id" label="退货单号" width="120" />
            <el-table-column prop="cardNo" label="会员卡号" width="140" />
            <el-table-column prop="mobile" label="手机号" width="120" />
            <el-table-column prop="cardTypeTitle" label="会员等级" width="120" />
            <el-table-column prop="projectName" label="项目" min-width="160" />
            <el-table-column prop="shopName" label="交易方" width="120" />
            <el-table-column prop="tradeTime" label="消费时间" width="160" />
            <el-table-column prop="consumeAmount" label="积分金额" width="120" />
            <el-table-column prop="createTime" label="退货时间" width="160" />
            <el-table-column prop="returnAmount" label="退货金额" width="120" />
            <el-table-column prop="comsumeBonus" label="应退积分值" width="120" />
            <el-table-column prop="realBonus" label="实退积分值" width="120" />
            <el-table-column prop="bonusAmountDifference" label="积分差价" width="120" />
            <el-table-column prop="bonusPoolName" label="积分池" width="120" />
            <el-table-column prop="updater" label="操作人" width="120" />
            <el-table-column prop="channel" label="操作渠道" width="120">
              <template slot-scope="{ row }">
                <span>{{ consBonusOriginFilter(row.channel) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bonusSyncState" label="处理状态" width="120">
              <template slot-scope="{ row }">
                <span>{{ bonusSyncStateFilter(row.bonusSyncState) }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="160">
              <template slot-scope="{ row }">
                <el-button type="text" @click="showDetail(row)">查看消费详情</el-button>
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
        title="消费积分明细"
        :visible.sync="dialogVisible"
        width="1000px"
        top="50px"
        :before-close="dialoghandleClose"
        :close-on-click-modal="false"
      >
        <public-page
          v-if="message && dialogVisible"
          :message="message"
          :channels="channels"
          :audit-status="auditStatus"
        />
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose">取 消</el-button>
          <el-button type="primary" @click="dialoghandleClose">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { getGrouppoolsList, exportGroupReturnBonusHistorys } from "@/api/logs";
import { getProjectOptions, getReturnBonusLogList, getBonusLogDetail } from "@/api/memberpool";
import { parseTime } from "@/utils/index";
import publicPage from "@/views/bonus/components/publicpage";
// import { validateMobile } from "@/utils/validate";
import { channelsopt, channels, auditStatus } from "@/utils/enum.js";
export default {
  name: "MemberpoolList",
  components: {
    Pagination,
    publicPage
  },
  data() {
    return {
      formData: {
        bonusPoolId: "",
        projectId: "",
        consBonusOrigin: "",
        cardNo: "",
        mobile: "",
        createTime: ["", ""],
        tradeTime: ["", ""],
        syncState: ""
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }]
      },
      poolsOptions: [],
      projectOptions: [],
      channelsopt: channelsopt,
      channels: channels,
      auditStatus,
      syncStates: {
        1: "处理中",
        2: "成功",
        3: "失败"
      },
      table: {
        loading: false,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      dialogVisible: false,
      message: null
    };
  },
  created() {
    this.getOptions();
    this.getList();
  },
  computed: {
    ...mapGetters(["groupId"]),
    channelsOptions() {
      return Object.keys(this.channels).map(m => {
        return {
          id: m,
          name: this.channels[m]
        };
      });
    },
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
    dialoghandleClose() {
      this.dialogVisible = false;
    },
    showDetail(row) {
      getBonusLogDetail({
        id: row.consBonusHistoryId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.message = res.data;
            this.dialogVisible = true;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {
          this.$message.error(err.e);
        });
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    getOptions() {
      getGrouppoolsList({
        groupId: this.$store.getters.groupId
      })
        .then(res => {
          // console.log(res)
          if (res && res.bizCode == 1) {
            this.poolsOptions = res.data.filter(f => f.businessType == 2 || f.businessType == 3);
          }
        })
        .catch(res => {});
      getProjectOptions({
        groupId: this.$store.getters.groupId
      })
        .then(res => {
          // console.log(res)
          if (res && res.bizCode == 1) {
            this.projectOptions = res.data;
          }
        })
        .catch(res => {});
    },
    searchTable() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.table.data = [];
        this.pageIndex = 1;
        this.pageSize = 10;
        this.getList();
      });
    },
    getList() {
      this.table.loading = true;
      const createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeStart =
        this.formData.tradeTime && this.formData.tradeTime[0]
          ? parseTime(this.formData.tradeTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeEnd =
        this.formData.tradeTime && this.formData.tradeTime[1]
          ? parseTime(this.formData.tradeTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      getReturnBonusLogList({
        cardNo: this.formData.cardNo,
        channel: this.formData.consBonusOrigin,
        groupId: this.$store.getters.groupId,
        mobile: this.formData.mobile,
        projectId: this.formData.projectId,
        syncState: this.formData.syncState,
        createTimeEnd: createTimeEnd,
        createTimeStart: createTimeStart,
        bonusPoolId: this.formData.bonusPoolId,
        tradeTimeEnd: tradeTimeEnd,
        tradeTimeStart: tradeTimeStart,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex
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
    consBonusOriginFilter(val) {
      if (!val) return "";
      return this.channelsopt[val];
    },
    bonusSyncStateFilter(val) {
      if (!val) return "";
      return this.syncStates[val];
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.exportReturnBonusHistorys(res.type);
          }
        });
    },
    async exportReturnBonusHistorys(exportCount) {
      const createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeStart =
        this.formData.tradeTime && this.formData.tradeTime[0]
          ? parseTime(this.formData.tradeTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeEnd =
        this.formData.tradeTime && this.formData.tradeTime[1]
          ? parseTime(this.formData.tradeTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const submitdata = {
        cardNo: this.formData.cardNo,
        channel: this.formData.consBonusOrigin,
        groupId: this.$store.getters.groupId,
        mobile: this.formData.mobile,
        projectId: this.formData.projectId,
        syncState: this.formData.syncState,
        createTimeEnd: createTimeEnd,
        createTimeStart: createTimeStart,
        bonusPoolId: this.formData.bonusPoolId,
        tradeTimeEnd: tradeTimeEnd,
        tradeTimeStart: tradeTimeStart,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex
      };
      let res = await exportGroupReturnBonusHistorys(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          const that = this,
            { groupId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              that.$router.push({
                name: "exportList",
                query: { orgId: groupId }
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
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.memberpool-list-main {
  .memberpool-search-form {
    padding-top: 20px;
    padding-right: 20px;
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
}
</style>
