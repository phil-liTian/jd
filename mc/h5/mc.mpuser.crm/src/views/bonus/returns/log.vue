<template>
  <div class="app-container">
    <div class="bonus-list-main pg-box">
      <page-head name="退货退积分记录" />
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
              <el-input v-model="formData.cardNo" maxlength="20" placeholder="请输入" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号" prop="mobile">
              <el-input v-model="formData.mobile" maxlength="30" placeholder="请输入" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商户" prop="bonusAction">
              <el-select v-model="formData.consumeStore" filterable style="width: 100%" clearable>
                <el-option
                  v-for="(item, index) in options"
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
            <el-form-item label="操作渠道" prop="channel">
              <el-select v-model="formData.channel" style="width: 100%" clearable>
                <el-option
                  v-for="(item, index) in channelOptions"
                  :key="index"
                  :value="item.id"
                  :label="item.name"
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
          <el-col :span="8">
            <el-form-item class="large-box" label="消费时间" prop="bonusTime" clearable>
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
            <el-form-item label prop>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div
        v-if="checkPermission('ProjectReturnBonusHistoryListExport') && table.total > 0"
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
            <el-table-column prop="shopName" label="商户" width="120" />
            <el-table-column prop="tradeTime" label="消费时间" width="160" />
            <el-table-column prop="consumeAmount" label="积分金额" width="120" />
            <el-table-column prop="createTime" label="退货时间" width="160" />
            <el-table-column prop="returnAmount" label="退货金额" width="120" />
            <el-table-column prop="comsumeBonus" label="应退积分值" width="120" />
            <el-table-column prop="realBonus" label="实退积分值" width="120" />
            <el-table-column prop="bonusAmountDifference" label="积分差价" width="120" />
            <el-table-column prop="remark" label="备注" width="160" show-overflow-tooltip />
            <el-table-column prop="updater" label="操作人" width="120" />
            <el-table-column prop="channel" label="操作渠道" width="120">
              <template slot-scope="{ row }">
                <span>{{ row.channel | consBonusOriginFilter }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="syncState" label="处理状态" width="120">
              <template slot-scope="{ row }">
                <span>{{ row.syncState | syncStateFilter }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" @click="showDetail(row)">查看消费详情</el-button>
                <el-button
                  v-if="row.isBonusNeedDifference == 1 && row.isAmountDifference == 0"
                  type="text"
                  @click="showHandle(row)"
                  >手动处理</el-button
                >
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
        :visible.sync="dialogVisible1"
        width="1000px"
        top="50px"
        :before-close="dialoghandleClose1"
        :close-on-click-modal="false"
      >
        <public-page
          v-if="message"
          :message="message"
          :channels="channels"
          :audit-status="auditStatus"
        />
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose1">取 消</el-button>
          <el-button type="primary" @click="dialoghandleClose1">确 定</el-button>
        </span>
      </el-dialog>
      <el-dialog
        title="手动处理"
        :visible.sync="dialogVisible"
        width="500px"
        top="50px"
        :before-close="dialoghandleClose"
        :close-on-click-modal="false"
      >
        <el-form ref="handle" :model="returnsMessage" label-width="120px">
          <el-form-item label="本次退货金额: ">
            <span>{{ returnsMessage.returnAmount }} 元</span>
          </el-form-item>
          <el-form-item label="应退积分: ">
            <span>{{ returnsMessage.comsumeBonus || 0 }} 积分</span>
          </el-form-item>
          <el-form-item label="已退积分: ">
            <span>{{ returnsMessage.realBonus || 0 }} 积分</span>
          </el-form-item>
          <el-form-item label="积分差值: ">
            <span>{{ returnsMessage.bonusAmountDifference || 0 }} 积分</span>
          </el-form-item>
          <el-form-item
            label="差价金额: "
            prop="diffAmount"
            :rules="[
              { required: true, trigger: 'blur', message: '请输入差价金额' },
              { pattern: /^\d+(\.\d+)?$/, message: '请输入正确的差价金额' }
            ]"
          >
            <el-input v-model="returnsMessage.diffAmount" maxlength="9" style="width: 160px" />元
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialoghandleClose">取 消</el-button>
          <el-button type="primary" :loading="handleLoading" @click="handleClick()"
            >确 定</el-button
          >
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import {
  getReturnBonusLogList,
  getBonusLogDetail,
  getStoresList,
  returnbonusdifference,
  exportProjectReturnBonusHistorys
} from "@/api/memberpool";
import { parseTime } from "@/utils/index";
import handlePage from "../components/handle";
import publicPage from "../components/publicpage";
import { channelsopt, channels, auditStatus } from "@/utils/enum.js";

export default {
  name: "Returnloglist",
  components: {
    Pagination,
    publicPage,
    handlePage
  },
  data() {
    return {
      formData: {
        cardNo: "",
        mobile: "",
        bonusTime: ["", ""],
        consumeStore: "",
        channel: "",
        syncState: ""
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }]
      },
      options: [],
      table: {
        loading: true,
        data: [],
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      dialogVisible: false,
      dialogVisible1: false,
      message: null,
      channelsopt: channelsopt,
      channels: channels,
      auditStatus: auditStatus,
      syncStates: {
        1: "处理中",
        2: "成功",
        3: "失败"
      },
      returnsMessage: {
        orderFinishTime: "",
        channel: "",
        returnAmount: "",
        comsumeBonus: "",
        realBonus: "",
        bonusAmountDifference: "",
        diffAmount: "",
        id: ""
      },
      handleLoading: false
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    channelOptions() {
      const channels = { ...this.channels };
      return Object.getOwnPropertyNames(channels).map(m => {
        return {
          id: m,
          name: channels[m]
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
  created() {
    this.getList();
    this.getOptions();
  },
  methods: {
    handleClick() {
      this.$refs.handle.validate(val => {
        if (val) {
          this.handleLoading = true;
          returnbonusdifference({
            returnAmountDifference: this.returnsMessage.diffAmount,
            id: this.returnsMessage.id
          })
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
        }
      });
    },
    dialoghandleClose() {
      this.dialogVisible = false;
    },
    dialoghandleClose1() {
      this.dialogVisible1 = false;
    },
    showDetail(row) {
      getBonusLogDetail({
        id: row.consBonusHistoryId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.message = res.data;
            this.dialogVisible1 = true;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
    },
    showHandle(row) {
      this.returnsMessage = { ...row };
      this.dialogVisible = true;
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
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.table.loading = true;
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
      this.table.loading = true;

      const bonusTimeStart =
        this.formData.bonusTime && this.formData.bonusTime[0]
          ? parseTime(this.formData.bonusTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const bonusTimeEnd =
        this.formData.bonusTime && this.formData.bonusTime[1]
          ? parseTime(this.formData.bonusTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      getReturnBonusLogList({
        cardNo: this.formData.cardNo,
        mobile: this.formData.mobile,
        channel: this.formData.channel,
        syncState: this.formData.syncState,
        shopId: this.formData.consumeStore,
        tradeTimeStart: bonusTimeStart,
        tradeTimeEnd: bonusTimeEnd,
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
      const bonusTimeStart =
        this.formData.bonusTime && this.formData.bonusTime[0]
          ? parseTime(this.formData.bonusTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const bonusTimeEnd =
        this.formData.bonusTime && this.formData.bonusTime[1]
          ? parseTime(this.formData.bonusTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const submitdata = {
        cardNo: this.formData.cardNo,
        mobile: this.formData.mobile,
        channel: this.formData.channel,
        syncState: this.formData.syncState,
        shopId: this.formData.consumeStore,
        tradeTimeStart: bonusTimeStart,
        tradeTimeEnd: bonusTimeEnd,
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        projectId: this.$store.getters.projectId
      };
      let res = await exportProjectReturnBonusHistorys(submitdata),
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
                name: "exportList",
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
      }
    }
  },
  filters: {
    consBonusOriginFilter(val) {
      return channelsopt[val];
    },
    syncStateFilter(val) {
      return {
        1: "处理中",
        2: "成功",
        3: "失败"
      }[val];
    }
  }
};
</script>

<style lang="scss" scoped>
.bonus-list-main {
  .memberpool-search-form {
    padding: 20px 20px 0;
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
