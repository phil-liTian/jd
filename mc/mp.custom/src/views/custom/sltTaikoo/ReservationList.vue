<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div class="view-toggle">
          <el-radio-group v-model="viewMode">
            <el-radio-button label="list">
              <i class="el-icon-s-grid"></i>
              列表
            </el-radio-button>
            <el-radio-button label="calendar">
              <i class="el-icon-date"></i>
              日历
            </el-radio-button>
          </el-radio-group>
        </div>
      </div>
      <!-- 列表视图 -->
      <customTable v-if="viewMode === 'list'" ref="customTab" v-model="searchData" :SearchFun="getReservationList"
        :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="预约手机">
                  <el-input placeholder="预约手机" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="预约方式">
                  <el-select v-model="searchData.reservationType" clearable placeholder="全部" style="width: 100%">
                    <el-option v-for="item in reservationTypes" :key="item.value" :label="item.label"
                      :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="预约类型">
                  <el-select v-model="searchData.appointmentType" clearable placeholder="全部" style="width: 100%">
                    <el-option v-for="item in appointmentTypes" :key="item.value" :label="item.label"
                      :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="预约状态">
                  <el-select v-model="searchData.status" clearable placeholder="全部" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label"
                      :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="是否出餐">
                  <el-select v-model="searchData.isCharged" clearable placeholder="是" style="width: 100%">
                    <el-option v-for="item in chargeTypes" :key="item.value" :label="item.label"
                      :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="预约日期">
                  <el-date-picker v-model="searchData.dateRange" type="daterange" range-separator="至"
                    start-placeholder="开始日期" end-placeholder="结束日期" format="yyyy-MM-dd" value-format="yyyy-MM-dd"
                    style="width: 100%"></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <notification-button title="客户入场通知" :notification-type="1" button-text="客户入场通知" button-type="primary" />
          <notification-button title="客户扫码通知" :notification-type="2" button-text="客户扫码通知" button-type="primary" />
          <el-button v-if="checkPermission('TKLVICReservationRecordExport')" plain size="small" type="success"
            @click="exportReservationList">导出</el-button>
          <el-button v-if="checkPermission('TKLVICCustomerReservation')" plain size="small" type="success"
            @click="showCreateDialog">客服台预约</el-button>
          <el-button v-if="checkPermission('TKLVICFreeCountManage')" plain size="small" type="primary"
            @click="showAdjustFreeCountDialog">调整会员免费次数</el-button>
          <el-button plain size="small" type="warning"
            @click="showDisableDateDialog">预约日期管理</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="userId" width="120" label="用户ID" />
          <el-table-column prop="userName" width="120" label="用户名称" />
          <el-table-column prop="reservationOrderTypeDesc" width="80" label="单据类型" />
          <el-table-column prop="reservationNo" width="200" label="单号" />
          <el-table-column prop="memberCardLevel.name" width="100" label="会员卡级">
            <template slot-scope="scope">{{ scope.row.memberCardLevel.cardTypeName }}</template>
          </el-table-column>
          <el-table-column prop="mobile" width="120" label="预约手机" />
          <el-table-column prop="reservationType" width="120" label="预约方式">
            <template slot-scope="scope">{{ scope.row.reservationType === 1 ? "线上预约" : "客服台预约" }}</template>
          </el-table-column>
          <el-table-column prop="reservationCategory" width="120" label="订单类型">
            <template slot-scope="scope">{{ scope.row.reservationCategory === 1 ? "提前预约" : "临时入场" }}</template>
          </el-table-column>

          <el-table-column prop="personCount" width="100" label="预约人数" />

          <el-table-column prop="reservationDate" width="120" label="预约日期" />
          <el-table-column prop="reservationSession" width="120" label="预约场次" />
          <el-table-column prop="tableName" width="160" label="桌台" />
          <el-table-column prop="teaPackageName" width="120" label="下午茶" />
          <el-table-column prop="packageNum" width="100" label="下午茶份数" />

          <el-table-column width="140" label="抵扣积分">
            <template slot-scope="scope">
              <div>下午茶抵扣： {{ scope.row.teaDecBonus || "--" }}</div>
              <div>预约抵扣： {{ scope.row.reservationDecBonus || "--" }}</div>
              <div>实际抵扣： {{ scope.row.realDecBonus || "--" }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="remark" width="80" label="备注" />
          <el-table-column prop="entryTime" width="160" label="入场时间" />
          <el-table-column prop="leaveTime" width="160" label="离场时间" />
          <el-table-column prop="isServed" width="100" label="是否出餐">
            <template slot-scope="scope">{{ scope.row.isServed === 1 ? "是" : "否" }}</template>
          </el-table-column>
          <el-table-column prop="updater" width="100" label="更新人" />
          <el-table-column prop="reservationTime" min-width="160" label="预约时间" />
          <el-table-column prop="updateTime" min-width="160" label="更新时间" />
          <el-table-column prop="statusDesc" width="80" label="状态" />
          <el-table-column prop="memberCardLevel.name" width="200" label="结单备注" :show-overflow-tooltip="false">
            <template slot-scope="scope"><div style="white-space: pre-wrap; word-break: break-all;">{{ scope.row.orderRemark }}</div></template>
          </el-table-column>
          <el-table-column prop="operation" width="180" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button v-if="row.status === 1 && checkPermission('TKLVICReservationRecordManager')" type="text"
                @click="showAdjustDialog(row)">调整</el-button>
              <el-button v-if="row.status === 1 && checkPermission('TKLVICReservationRecordManager')" type="text"
                @click="showCancelConfirmDialog(row)">取消</el-button>
              <el-button v-if="row.status === 2 && row.afternoonTeaPackage && !row.isServed" type="text"
                @click="handleMarkServed(row)">标记出餐</el-button>
              <el-button v-if="row.status === 2" type="text" @click="handleMarkLeave(row)">标记离场</el-button>
              <el-button v-if="checkPermission('TKLVICMemberProfile')" type="text"
                @click="handleShowMemberProfile(row)">用户画像</el-button>
              <el-button type="text" @click="showOperationLogs(row)">操作日志</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <!-- 日历视图 -->
      <reservation-calendar v-if="viewMode === 'calendar'" />
    </div>

    <!-- 统一预约对话框 - 支持新增和编辑 -->
    <reservation-form-dialog :mode="dialogMode" ref="reservationDialog" :visible.sync="unifiedDialogVisible"
      :title="dialogTitle" :reservation="currentRow || {}" :available-packages="availablePackages" @close="handleReservationCancel"
      @refresh="handleReservationSuccess" />

    <!-- 操作日志弹窗 -->
    <el-dialog title="操作日志" :visible.sync="operationLogsDialogVisible" width="800px" @close="handleCloseOperationLogs">
      <div v-loading="operationLogsLoading">
        <el-table :data="operationLogs" stripe style="width: 100%" empty-text="暂无操作日志">
          <el-table-column prop="operatorName" label="操作人" min-width="120" />
          <el-table-column prop="operationInfo" label="操作信息" min-width="200" />
          <el-table-column prop="createTime" label="操作时间" width="180" />
        </el-table>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="handleCloseOperationLogs">关闭</el-button>
      </div>
    </el-dialog>

    <!-- 会员画像组件 -->
    <member-profile-component v-if="currentMemberRow" :card-no="currentMemberRow.cardNo || ''"
      :mobile="currentMemberRow.mobile || ''" :visible.sync="memberProfileVisible" @profile-loaded="handleProfileLoaded"
      @profile-error="handleProfileError" @close="handleMemberProfileClose" />

    <!-- 调整会员免费次数弹窗 -->
    <adjust-free-count-dialog :visible.sync="adjustFreeCountDialogVisible" :mall-id="mallId"
      @success="handleAdjustFreeCountSuccess" />

    <!-- 预约日期管理组件 -->
    <block-date-component
      :visible.sync="disableDateDialogVisible"
      :mall-id="mallId"
      @saved="handleBlockDateSaved" />
  </div>
</template>

<script>
// 预约列表管理组件
import { mapGetters } from "vuex";
import customTable from "@/components/customTableV2";
import ReservationCalendar from "./ReservationCalendar.vue";
import NotificationButton from "./NotificationButton.vue";
import MemberProfileComponent from "./MemberProfileComponent.vue";
import AdjustFreeCountDialog from "./AdjustFreeCountDialog.vue";

import ReservationFormDialog from "./ReservationFormDialog.vue";
import BlockDateComponent from "./BlockDateComponent.vue";

import {
  getReservationRecordList,
  exportReservationRecordList,
  getReservationOperationLogs,
  getAvailablePackages
} from "@/api/sltTaikoo/vicReservation";
import reservationCancelMixin from "./reservationCancelMixin";
import mixins from "./mixins";

export default {
  name: "ReservationList",
  ...mapGetters(["mallId"]),
  mixins: [reservationCancelMixin, mixins],

  components: {
    customTable,
    ReservationCalendar,
    NotificationButton,
    MemberProfileComponent,
    AdjustFreeCountDialog,
    ReservationFormDialog,
    BlockDateComponent
  },

  data() {
    return {
      viewMode: "list",
      // 搜索条件
      searchData: {
        mobile: "",
        reservationType: "",
        appointmentType: "",
        status: "",
        isCharged: "",
        dateRange: []
      },

      // 会员画像弹窗相关
      memberProfileVisible: false,
      currentMemberRow: null,

      // 下拉选项
      reservationTypes: [
        { value: 1, label: "线上预约" },
        { value: 2, label: "客服台预约" }
      ],

      appointmentTypes: [
        { value: 1, label: "提前预约" },
        { value: 2, label: "临时入场" }
      ],

      statusTypes: [
        { value: 1, label: "待使用" },
        { value: 2, label: "使用中" },
        { value: 3, label: "已使用" },
        { value: 4, label: "已取消" },
        { value: 5, label: "已过期" }
      ],

      chargeTypes: [
        { value: 1, label: "是" },
        { value: 0, label: "否" }
      ],

      availableRestaurants: [],

      // 统一对话框控制
      unifiedDialogVisible: false,
      dialogMode: "create", // 'create' 或 'edit'
      dialogTitle: "新增客服台预约",

      adjustLoading: false,
      currentRow: null,

      // 操作日志弹窗相关
      operationLogsDialogVisible: false,
      operationLogs: [],
      operationLogsLoading: false,
      currentReservationId: null,

      // 调整免费次数弹窗相关
      adjustFreeCountDialogVisible: false,

      // 预约日期管理弹窗相关
      disableDateDialogVisible: false,

      availablePackages:[]
    };
  },

  mounted() {
    // 页面加载时获取可用的下午茶套餐
    this.loadAvailablePackages();
  },

  methods: {
    // 加载可用的下午茶套餐
    async loadAvailablePackages() {
      try {
        const response = await getAvailablePackages({MallId: this.mallId});
        if (response && response.d && response.d.bizCode === 1) {
          this.availablePackages = response.d.data || [];
        } else {
          this.$message.error(response?.d?.msg || '获取下午茶套餐失败');
          this.availablePackages = [];
        }
      } catch (error) {
        console.error('获取下午茶套餐失败:', error);
        this.$message.error('获取下午茶套餐失败');
        this.availablePackages = [];
      }
    },

    handleReservationSuccess() {
      // 关闭对话框
      this.unifiedDialogVisible = false;
      this.currentRow = null;

      // 刷新列表数据
      if (this.$refs.customTab) {
        this.$refs.customTab.getList();
      }
    },

    // 构建统一的搜索参数（搜索和导出共用）
    buildSearchParams(includePageParams = false, pageParams = {}) {
      const params = {};
      // 添加分页参数（仅搜索时需要）
      if (includePageParams) {
        params.pageIndex = pageParams.pageIndex || 1;
        params.pageSize = pageParams.pageSize || 10;
      }

      // 添加搜索条件
      if (this.searchData.mobile) {
        params.mobile = this.searchData.mobile;
      }
      if (this.searchData.status) {
        params.status = this.searchData.status;
      }
      if (this.searchData.reservationType) {
        params.reservationType = this.searchData.reservationType;
      }
      if (this.searchData.appointmentType) {
        // 搜索接口使用 reservationCategory
        if (includePageParams) {
          params.reservationCategory = this.searchData.appointmentType;
        } else {
          // 导出接口使用 appointmentType
          params.appointmentType = this.searchData.appointmentType;
        }
      }
      if (this.searchData.isCharged !== "") {
        // 搜索接口使用 isServed
        if (includePageParams) {
          params.isServed = this.searchData.isCharged;
        } else {
          // 导出接口使用 isCharged
          params.isCharged = this.searchData.isCharged;
        }
      }

      // 处理日期范围
      if (this.searchData.dateRange && this.searchData.dateRange.length === 2) {
        params.reservationStartDate = this.searchData.dateRange[0];
        params.reservationEndDate = this.searchData.dateRange[1];
      }

      return params;
    },

    // 获取预约列表
    async getReservationList(params) {
      try {
        // 使用统一的参数构建方法
        const queryParams = this.buildSearchParams(true, params);

        // 调用API获取预约记录列表
        const response = await getReservationRecordList(queryParams);

        // 处理响应数据
        return response;
      } catch (error) {
        this.$message.error("获取预约列表失败");
        return error;
      }
    },

    // 重置搜索条件
    resetFun() {
      this.searchData = {
        mobile: "",
        reservationType: "",
        appointmentType: "",
        status: "",
        isCharged: "",
        dateRange: []
      };
    },

    // 显示调整对话框
    showAdjustDialog(row) {
      this.currentRow = row;
      this.dialogMode = "edit";
      this.dialogTitle = "调整预约";
      this.unifiedDialogVisible = true;
    },

    // 显示新增对话框
    showCreateDialog() {
      this.currentRow = null;
      this.dialogMode = "create";
      this.dialogTitle = "新增客服台预约";
      this.unifiedDialogVisible = true;
    },

    // 显示调整免费次数对话框
    showAdjustFreeCountDialog() {
      this.adjustFreeCountDialogVisible = true;
    },

    // 处理调整免费次数成功
    handleAdjustFreeCountSuccess() {
      this.adjustFreeCountDialogVisible = false;
      this.$message.success('调整成功');
      // 可以在这里刷新列表或其他操作
    },

    // 处理对话框取消
    handleReservationCancel() {
      this.unifiedDialogVisible = false;
      this.currentRow = null;
    },

    // 导出预约列表
    async exportReservationList(params) {
      try {
        // 使用统一的参数构建方法（导出不需要分页参数）
        const exportParams = this.buildSearchParams(false, params);

        // 调用导出接口
        await exportReservationRecordList(exportParams);

        // 显示导出成功提示并询问是否跳转到下载中心
        this.$confirm("导出成功是否到下载中心下载?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "success"
        })
          .then(() => {
            let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
            window.open(gourl);
          })
          .catch(() => {
            // 用户取消，不做任何操作
          });
      } catch (error) {
        console.error("导出失败:", error);
        this.$message.error("导出失败，请稍后重试");
      }
    },

    // 显示操作日志
    async showOperationLogs(row) {
      this.currentReservationId = row.id;
      this.operationLogsDialogVisible = true;
      await this.loadOperationLogs();
    },

    // 加载操作日志数据
    async loadOperationLogs() {
      if (!this.currentReservationId) {
        return;
      }

      this.operationLogsLoading = true;
      try {
        const response = await getReservationOperationLogs({
          reservationRecordId: this.currentReservationId
        });

        if (response.d.bizCode === 1) {
          this.operationLogs = response.d.data || [];
        } else {
          this.$message.error(response.d.msg || "获取操作日志失败");
          this.operationLogs = [];
        }
      } catch (error) {
        console.error("获取操作日志失败:", error);
        this.$message.error("获取操作日志失败");
        this.operationLogs = [];
      } finally {
        this.operationLogsLoading = false;
      }
    },

    // 关闭操作日志弹窗
    handleCloseOperationLogs() {
      this.operationLogsDialogVisible = false;
      this.currentReservationId = null;
      this.operationLogs = [];
    },

    // 显示会员画像
    handleShowMemberProfile(row) {
      this.currentMemberRow = row;
      this.memberProfileVisible = true;
    },

    // 处理会员画像加载成功
    handleProfileLoaded(profileData) {
      // 可以在这里处理会员画像数据
      console.log('会员画像加载成功:', profileData);
    },

    // 处理会员画像加载失败
    handleProfileError(error) {
      this.$message.error('会员画像加载失败: ' + error);
    },

    // 关闭会员画像弹窗
    handleMemberProfileClose() {
      this.memberProfileVisible = false;
      this.currentMemberRow = null;
    },

    // 显示预约日期管理弹窗
    showDisableDateDialog() {
      this.disableDateDialogVisible = true;
    },

    // 处理预约日期保存成功
    handleBlockDateSaved() {
      this.$message.success('预约日期保存成功');
    }
  }
};
</script>

<style scoped lang="scss">
.dialog-footer {
  text-align: right;
}

.el-table .el-button--text {
  padding: 0;
  margin-right: 8px;
}

/* 通知弹窗样式 */
.notification-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 40px 20px;
  color: #606266;

  /* 视图切换样式 */
  .mg-tit-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
  }

  .view-toggle {
    display: flex;
    align-items: center;
  }

  .view-toggle .el-radio-group {
    margin: 0;
  }

  .view-toggle .el-radio-button__inner {
    padding: 8px 15px;
    font-size: 14px;
    border-radius: 4px;
  }

  .view-toggle .el-radio-button__inner i {
    margin-right: 4px;
  }
}

.notification-loading i {
  font-size: 24px;
  margin-top: 10px;
  color: #409eff;
}

.empty-notification {
  padding: 20px;
  text-align: center;
}

/* 表格样式优化 */
.el-table {
  border: 1px solid #ebeef5;
  border-radius: 4px;
}

.el-table th {
  background-color: #f5f7fa;
  color: #606266;
  font-weight: 600;
}

.el-table td {
  border-bottom: 1px solid #ebeef5;
}

.el-table--striped .el-table__body tr.el-table__row--striped td {
  background-color: #fafafa;
}

/* 预约日期管理样式 */
.disable-date-container {
  padding: 20px;
}

.calendar-cell {
  position: relative;
  width: 100%;
  height: 100%;
  padding: 8px;
  cursor: pointer;
  border-radius: 4px;
  transition: all 0.3s ease;
}

.calendar-cell:hover {
  background-color: #f5f7fa;
}

.calendar-cell.is-loading {
  cursor: not-allowed;
  opacity: 0.7;
}

.calendar-cell.is-disabled {
  background-color: #f56c6c;
  color: white;
}

.calendar-cell.is-forbidden {
  background-color: #f2f6fc;
  cursor: not-allowed;
  color: #c0c4cc;
}

.date-number {
  font-size: 14px;
  font-weight: 500;
  text-align: center;
}

.disable-text {
  font-size: 12px;
  color: #f56c6c;
  text-align: center;
  margin-top: 4px;
  font-weight: 600;
}

.calendar-cell.is-disabled .disable-text {
  color: white;
}

.selected-info {
  display: inline-block;
  margin-right: 20px;
  color: #606266;
  font-size: 14px;
}

/* 自定义日历头部样式 */
.calendar-header-custom {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 10px 15px;
  border-bottom: 1px solid #ebeef5;
  background-color: #f5f7fa;
}

.calendar-header-custom .el-button-group {
  display: flex;
  gap: 0;
}

.calendar-header-custom .el-button {
  margin: 0;
  border-radius: 0;
}

.calendar-header-custom .el-button:first-child {
  border-top-left-radius: 4px;
  border-bottom-left-radius: 4px;
}

.calendar-header-custom .el-button:last-child {
  border-top-right-radius: 4px;
  border-bottom-right-radius: 4px;
}

.current-month {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

/* 日历样式优化 */
.el-calendar-table .el-calendar-day {
  padding: 0;
  height: 60px;
}

.el-calendar-table td {
  border: 1px solid #ebeef5;
}

.el-calendar-table__row td:first-child {
  border-left: 1px solid #ebeef5;
}

.el-calendar-table__row:first-child td {
  border-top: 1px solid #ebeef5;
}
</style>

