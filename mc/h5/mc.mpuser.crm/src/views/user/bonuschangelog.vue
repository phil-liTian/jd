<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box">
      <page-head name="积分变更记录" />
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
              <el-input
                v-model="formData.cardNo"
                maxlength="20"
                placeholder="请输入"
                clearable
                @input="inputHandle"
              />
            </el-form-item>
          </el-col>
        </el-row>

        <el-row>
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
            <el-form-item label="积分类型" prop="bonusAction">
              <el-select
                v-model="formData.bonusAction"
                placeholder="请选择"
                style="width: 100%"
                filterable
                clearable
              >
                <el-option
                  v-for="(item, index) in gradeChangeTypeOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="积分变更时间" prop="bonusTime">
              <el-date-picker
                v-model="formData.bonusTime"
                style="width: 100%"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="['00:00:00', '23:59:59']"
                :picker-options="pickerOptions"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="状态" prop="status">
              <el-select
                v-model="formData.status"
                placeholder="请选择"
                filterable
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in statusOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="12">
            <el-form-item label prop>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()"
                >搜索</el-button
              >
              <QueryControll
                :biz-type="2"
                :get-month="updateMonth"
                style="display: inline; padding-left: 10px"
              />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div
        v-if="checkPermission('GroupBonusHistoryUserListExport') && table.total > 0"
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
            <el-table-column prop="projectName" label="项目">
              <template slot-scope="scope">
                <el-button
                  v-if="
                    (scope.row.bonusAction == 1023) &
                    (scope.row.bonusClearDetailsList != null) &
                    (scope.row.bonusClearDetailsList.length > 0)
                  "
                  type="text"
                  @click="showBonusClearDetail(scope.row.bonusClearDetailsList)"
                  >查看项目</el-button
                >
                <span v-else>{{ scope.row.projectName }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bonusPoolName" label="积分池" />
            <el-table-column prop="cardNo" label="会员卡号" />
            <el-table-column prop="mobile" label="手机号" />
            <el-table-column prop="bonus" label="变动积分值">
              <template slot-scope="{ row }">
                <span :class="row.bonus > 0 ? 'green' : 'red'">{{ row.bonus }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bonusAction" label="积分变更类型">
              <template slot-scope="{ row }">
                <span>{{ bonusActionFilter(row.bonusAction) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="bonusSceneName" label="积分场景" />
            <el-table-column prop="bonusTime" label="积分变更时间" width="160" />
            <el-table-column prop="bhuDesc" label="积分变更备注" />
            <el-table-column prop="updater" label="操作人" />
            <el-table-column label="状态">
              <template slot-scope="{ row }">
                <span
                  :class="
                    row.discardStatus !== null && row.discardStatus == 2
                      ? statusClass[row.discardStatus]
                      : row.auditStatus
                      ? statusClass[row.auditStatus]
                      : ''
                  "
                >
                  {{
                    row.discardStatus !== null && row.discardStatus == 2
                      ? "已作废"
                      : row.auditStatus !== null
                      ? auditStatus[row.auditStatus]
                      : ""
                  }}
                </span>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
      <div class="pg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          :current-page.sync="pageIndex"
          :page-size="pageSize"
          layout="total, prev, pager, next"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>

    <el-dialog
      title="积分清零明细"
      :visible.sync="bonusClearDetailDialogVisible"
      width="30%"
      :before-close="handleClose"
    >
      <div>
        <el-table :data="bonusClearDetailTable">
          <el-table-column label="项目Id" prop="projectId" />
          <el-table-column label="项目名称" prop="projectName" />
          <el-table-column label="清零积分" prop="clearBonus" />
        </el-table>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="bonusClearDetailDialogVisible = false">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { getGrouppoolsList, getBonusChangeList, exportGroupBonusHistoryUsers } from "@/api/logs";
import { getProjectOptions, getBonusType } from "@/api/memberpool";
import { parseTime, validTime } from "@/utils/index";
import { auditStatus, statusClass } from "@/utils/enum";
// import { validateMobile } from "@/utils/validate";
import QueryControll from "@/components/user/querycontroll";

let _this = null;

export default {
  name: "MemberpoolList",
  components: {
    Pagination,
    QueryControll
  },
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.formData.mobile || this.formData.cardNo || this.esSearch) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入积分变更时间"));
        }
      }
    };
    return {
      formData: {
        bonusPoolId: "",
        projectId: "",
        bonusAction: "",
        cardNo: "",
        mobile: "",
        bonusTime: ["", ""]
      },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        bonusTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      poolsOptions: [],
      projectOptions: [],
      gradeChangeTypeOptions: [],
      table: {
        loading: true,
        data: [],
        total: 0
      },
      lastId: null,
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      currentPage: 1,
      auditStatus,
      statusClass,
      // 允许查询最近X个月的数据
      queryMonth: "",
      pickerMinDate: null,
      pickerMaxDate: null,
      day31: 31 * 24 * 3600 * 1000,
      datePickLimit: true,
      pickerOptions: {
        onPick: ({ maxDate, minDate }) => {
          if (minDate && _this.pickerMinDate) {
            _this.pickerMinDate = null;
          } else if (minDate) {
            _this.pickerMinDate = minDate.getTime();
          }
        },
        disabledDate(time) {
          if (_this.pickerMinDate && _this.datePickLimit && !_this.esSearch) {
            return (
              time.getTime() > _this.pickerMinDate + _this.day31 ||
              time.getTime() < _this.pickerMinDate - _this.day31 ||
              validTime(time, _this.queryMonth)
            );
          }
          return validTime(time, _this.queryMonth);
        }
      },
      bonusClearDetailDialogVisible: false,
      bonusClearDetailTable: [],
      // 积分状态
      statusOptions: [
        { id: 1, name: "正常" },
        { id: 2, name: "已作废" },
        { id: 3, name: "异常已通过" },
        { id: 4, name: "异常已关闭" },
        { id: 5, name: "异常待处理" }
      ]
    };
  },
  created() {
    _this = this;
    this.initCreateTimeRange();
    this.getOptions();
    this.getList();
  },
  computed: {
    ...mapGetters(["groupId", "userInfo", "esSearch"])
  },
  methods: {
    inputHandle(val) {
      if (!this.esSearch) {
        if (val && val != "") {
          this.datePickLimit = false;
          this.searchData.createTime = null;
        } else {
          this.initCreateTimeRange();
          this.datePickLimit = true;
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
      } else {
        this.datePickLimit = false;
      }
    },
    handleCurrentChange(currentpage) {
      this.pagePreIndex = this.pageIndex;
      this.pageIndex = currentpage;

      if (this.pageIndex > this.pagePreIndex) {
        this.lastId = this.table.data ? this.table.data[this.table.data.length - 1].id : null;
      }
      if (this.pageIndex < this.pagePreIndex) {
        this.lastId = this.table.data ? this.table.data[0].id : null;
      }
      this.getList();
    },
    updateMonth(month) {
      this.queryMonth = month;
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
      getBonusType()
        .then(res => {
          if (res && res.bizCode == 1) {
            this.gradeChangeTypeOptions = res.data.map(m => {
              return {
                id: m.code,
                name: m.desc
              };
            });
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
        this.pagePreIndex = 1;
        this.lastId = null;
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
      getBonusChangeList({
        bonusAction: this.formData.bonusAction,
        bonusPoolId: this.formData.bonusPoolId,
        bonusTimeEnd: bonusTimeEnd,
        bonusTimeStart: bonusTimeStart,
        cardNo: this.formData.cardNo,
        groupId: this.$store.getters.groupId,
        projectId: this.formData.projectId,
        mobile: this.formData.mobile,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        lastId: this.lastId,
        status: this.formData.status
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
      const obj = this.gradeChangeTypeOptions.find(f => f.id == val);
      if (obj) {
        return obj.name;
      }
      return "";
    },
    exportHandle() {
      this.$showExport
        .show({
          totalNum: -1
        })
        .then(res => {
          if (res.type) {
            this.exportBonusHistoryUsers(res.type);
          }
        });
    },
    async exportBonusHistoryUsers(exportCount) {

      const bonusTimeStart =
        this.formData.bonusTime && this.formData.bonusTime[0]
          ? parseTime(this.formData.bonusTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const bonusTimeEnd =
        this.formData.bonusTime && this.formData.bonusTime[1]
          ? parseTime(this.formData.bonusTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";

      const submitdata = {
        bonusAction: this.formData.bonusAction,
        bonusPoolId: this.formData.bonusPoolId,
        bonusTimeEnd: bonusTimeEnd,
        bonusTimeStart: bonusTimeStart,
        cardNo: this.formData.cardNo,
        groupId: this.$store.getters.groupId,
        projectId: this.formData.projectId,
        mobile: this.formData.mobile,
        pageIndex: this.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.pagePreIndex,
        status: this.formData.status
      };
      let res = await exportGroupBonusHistoryUsers(submitdata),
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
      }else{
        this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
      }
    },
    // 显示积分清零明细
    showBonusClearDetail(bonusClearDetails) {
      this.bonusClearDetailDialogVisible = true;
      if (bonusClearDetails && bonusClearDetails.length > 0) {
        this.bonusClearDetailTable = bonusClearDetails;
      }
    },
    handleClose(done) {
      this.bonusClearDetailTable = [];
      this.bonusClearDetailDialogVisible = false;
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
