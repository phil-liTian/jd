<template>
  <div class="app-container">
    <customTable
      ref="customTab"
      v-model="searchData"
      :ResetFun="resetFun"
      :showTable="false"
      @query="handleRefresh"
    >
      <template #SearchContent>
        <el-form class="top-form" ref="form" label-width="170px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="预约手机">
                <el-input
                  v-model="searchData.mobile"
                  placeholder="请输入手机号"
                  clearable
                ></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="预约方式">
                <el-select
                  v-model="searchData.reservationType"
                  placeholder="选择预约方式"
                  clearable
                  style="width: 100%"
                >
                  <el-option
                    v-for="type in reservationTypeList"
                    :key="type.value"
                    :label="type.label"
                    :value="type.value"
                  ></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </template>

      <template #ActionBtn>
        <!-- 通知按钮组 -->
        <notification-button
          button-text="客户入场通知"
          button-type="primary"
          button-size="small"
          :notification-type="1"
        />
        <notification-button
          button-text="客户扫码通知"
          button-type="primary"
          button-size="small"
          :notification-type="2"
        />
      </template>
      <!-- 日期选择器和操作区域 -->
      <div class="calendar-header">
        <div class="date-tabs">
          <div
            v-for="(date, index) in dateList"
            :key="index"
            :class="['date-tab', { active: selectedDateIndex === index }]"
            @click="selectDate(index)"
          >
            {{ date.label }}
          </div>
        </div>
        <div class="calendar-actions">
          <span class="info-text"> 日历视图支持按日期切换，且仅支持查询当天及未来 </span>
          <div class="action-buttons">
            <el-button plain size="small" type="success" @click="reservationDialogVisible = true">
              客服台预约
            </el-button>
          </div>
        </div>
      </div>
      <!-- 时间段表格 -->
      <div class="time-table">
        <!-- 表头 - 时间段 -->
        <div class="table-header">
          <div class="table-cell header-cell first-cell">桌台</div>
          <div
            v-for="(session, index) of timeSlots"
            :key="session.sessionTime"
            class="table-cell header-cell time-cell"
          >
            {{ session.sessionTime }}
            <!-- 当前时间标记 -->
            <div
              v-if="isCurrentTimeInSlot(session, index + 1)"
              class="current-time-marker"
              :style="getCurrentTimeLinePosition(session, index + 1)"
            >
              {{ currentTimeDisplay }}
              <div class="current-time-line"></div>
            </div>
            <!-- 当前时间线 -->
          </div>
        </div>

        <div v-for="table in tableList" :key="table.id" class="table-row">
          <!-- 桌台信息列 -->
          <div class="table-cell table-info-cell">
            <div class="table-name">{{ table.tableName }}</div>
            <div class="table-capacity">({{ table.capacity }}人)</div>
          </div>
          <!-- 时间段列 -->
          <div
            v-for="(session) of timeSlots"
            :key="`${table.id}-${session.sessionTime}`"
            class="table-cell time-slot-cell"
          >
            <div
              v-for="reservation in (session.recordList || []).filter(
                r => r.tableId === table.tableId
              )"
              :key="reservation.id"
              :class="['reservation-block', reservation.statusClass]"
              :style="reservation.reservationStyle"
              @click="showReservationDialog(reservation)"
            >
              <div class="reservation-content">
                <!-- 餐饮图标 -->
                <i
                  v-if="reservation.hasAfternoonTea"
                  class="el-icon-hot-water afternoon-tea-icon"
                  title="包含下午茶"
                ></i>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 预约详情弹窗 - 使用独立组件 -->
      <reservation-detail-dialog
        :visible.sync="dialogVisible"
        :reservation-id="selectedReservationId"
        :initial-reservation="selectedReservation"
        @close="handleDialogClose"
        @refresh="handleRefresh"
        @update-reservation="handleUpdateReservation"
      />

      <!-- 新增台预约对话框 - 使用可复用组件 -->
      <reservation-form-dialog
        :mode="dialogMode"
        :visible.sync="reservationDialogVisible"
        :title="dialogTitle"
        :reservation="currentRow || {}"
        @close="handleReservationCancel"
        @refresh="loadReservations"
      />
    </customTable>
  </div>
</template>

<script>
import NotificationButton from "./NotificationButton.vue";
import ReservationActions from "./ReservationActions.vue";
import ReservationFormDialog from "./ReservationFormDialog.vue";
import ReservationDetailDialog from "./ReservationDetailDialog.vue";
import mixins from "./mixins.js";
import moment from "moment";
import customTable from "@/components/customTableV2";
import {
  getReservationRecordListByCalendarDay,
  getAvailableSessions
} from "@/api/sltTaikoo/vicReservation";

export default {
  name: "ReservationCalendar",

  mixins: [mixins],

  components: {
    NotificationButton,
    ReservationActions,
    ReservationFormDialog,
    ReservationDetailDialog,
    customTable
  },

  props: {
    reservations: {
      type: Array,
      default: () => []
    }
  },

  data() {
    return {
      reservationDialogVisible: false,
      selectedDateIndex: 0,
      timeSlots: [],
      tableList: [],
      // 预约方式选项列表
      reservationTypeList: [
        { value: 1, label: "线上预约" },
        { value: 2, label: "客服台预约" }
      ],
      // 搜索条件
      searchData: {
        mobile: "",
        reservationType: ""
      },
      // 过滤后的预约数据
      filteredReservations: [],
      // dialog 相关数据
      dialogVisible: false,
      selectedReservation: {},
      selectedReservationId: null,
      dialogLoading: false,

      // 新增预约对话框控制
      dialogMode: "create", // 'create' 或 'edit'
      dialogTitle: "新增客服台预约",
      currentRow: null,

      // window resize 监听器
      resizeListener: null
    };
  },

  computed: {
    // 使用 mixins 中的可预约日期作为日历日期列表
    dateList() {
      return this.availableDates.map(dateItem => ({
        date: new Date(dateItem.value),
        label: dateItem.label,
        value: dateItem.value
      }));
    },

    // 当前选中的日期
    selectedDate() {
      return this.dateList[this.selectedDateIndex];
    },

    // 当前时间显示
    currentTimeDisplay() {
      const now = new Date();
      const hours = now
        .getHours()
        .toString()
        .padStart(2, "0");
      const minutes = now
        .getMinutes()
        .toString()
        .padStart(2, "0");
      return `${hours}:${minutes}`;
    },

    // 计算时间段间隔（毫秒）
    timeSlotIntervalMs() {
      if (this.timeSlots.length < 2) {
        return 60 * 60 * 1000; // 默认1小时
      }

      // 获取前两个时间段来计算间隔
      const firstSession = new Date(`2000-01-01 ${this.timeSlots[0].sessionTime}`);
      const secondSession = new Date(`2000-01-01 ${this.timeSlots[1].sessionTime}`);

      const intervalMs = secondSession.getTime() - firstSession.getTime();
      return intervalMs > 0 ? intervalMs : 60 * 60 * 1000; // 如果计算出错，默认1小时
    }
  },
  methods: {
    // 加载可用预约场次
    async loadAvailableSessions() {
      try {
        const params = {
          allSessions: true,
          personCount: 1, // 默认1人，可以根据实际需求调整
          reservationDate: this.selectedDate?.value
        };

        const response = await getAvailableSessions(params);

        if (response.d && response.d.bizCode === 1) {
          const sessions = response.d.data || [];
          // 初始化timeSlots，为每个时间段添加预约数据存储
          this.timeSlots = sessions.map(session => ({
            ...session,
            // 直接存储预约数据数组，不使用Map
            reservations: []
          }));
        } else {
          console.error("获取可用场次失败:", response.d?.msg || "未知错误");
          this.timeSlots = [];
        }
      } catch (error) {
        console.error("获取可用场次失败:", error);
        this.timeSlots = [];
      }
    },

    // 选择日期
    async selectDate(index) {
      this.selectedDateIndex = index;
      await this.loadAvailableSessions(); // 同时加载可用场次
      this.loadReservations();
    },
    // 加载预约数据 - 重构为先循环日期，再循环桌号
    async loadReservations() {
      try {
        // 调用真实API获取预约数据
        const params = {
          calendarDay: this.selectedDate?.value,
          mobile: this.searchData.mobile || undefined,
          reservationType: this.searchData.reservationType || undefined
        };

        const response = await getReservationRecordListByCalendarDay(params);

        if (response.d && response.d.bizCode === 1) {
          const apiData = response.d.data || [];
          this.preprocessReservationData(apiData);

          this.tableList = apiData.map(n => ({
            capacity: n.capacity,
            tableId: n.tableId,
            tableName: n.tableName
          }));
        } else {
          this.tableList = [];
        }
      } catch (error) {
        console.error("加载预约数据失败:", error);
        this.filteredReservations = [];
      }
    },

    preprocessReservationData(apiData) {
      const processedData = [];
      apiData.forEach(tableData => {
        const { tableId, tableName, recordList = [] } = tableData;
        // 处理该桌台在当前日期的预约记录
        recordList.forEach(record => {
          // 判断预约记录属于哪个timeSlot，找到对应的索引
          const timeSlotIndex = this.timeSlots.findIndex((timeSlot, i) => {
            return this.isReservationInTimeSlot(
              record,
              timeSlot.sessionTime,
              this.timeSlots[i + 1]?.sessionTime
            );
          });

          if (timeSlotIndex !== -1) {
            // 确保timeSlots[index]有recordList属性
            if (!this.timeSlots[timeSlotIndex].recordList) {
              this.$set(this.timeSlots[timeSlotIndex], "recordList", []);
            }

            // 处理非整点时间的预约记录
            const processedReservation = {
              ...record,
              tableId,
              tableName,
              // 添加日期信息
              reservationDate: this.selectedDate,
              // 为item增加recordList属性（指向当前桌台的所有预约记录）
              recordList: recordList,
              // 预计算状态类和样式
              statusClass: this.calculateReservationStatusClass(record),
              reservationStyle: this.calculateReservationStyle(
                this.timeSlots[timeSlotIndex],
                record
              )
            };

            // 把预约记录放到timeSlots[index].recordList中
            this.timeSlots[timeSlotIndex].recordList.push(processedReservation);
            processedData.push(processedReservation);
          }
        });
      });
      return processedData;
    },

    // 判断选择的日期是否是今天
    isCurrentTimeInSlot(session, nextIndex) {
      // 获取今天的日期（年月日）
      const today = moment().format('YYYY-MM-DD')
      // 获取选中的日期（年月日）
      const selectedDate = moment(this.selectedDate.date).format('YYYY-MM-DD')
      // 判断选择的日期是否是今天
      const isToday = today === selectedDate
      
      // 如果是今天，再判断当前时间是否在时间段内
      if (isToday) {
        const now = moment().format("HH:mm")
        const nextSession = this.timeSlots[nextIndex]?.sessionTime
        if (nextSession) {
          return now > session.sessionTime && now < nextSession
        }
      }
      
      return false
    },

    // 判断预约是否在指定时间段内
    isReservationInTimeSlot({ sessionStart, sessionEnd }, sessionStartTime, sessionEndTime) {
      return (
        (sessionStart <= sessionStartTime && sessionEnd > sessionStartTime) ||
        (sessionEndTime && sessionStart >= sessionStartTime && sessionEnd <= sessionEndTime)
      );
    },

    // 获取当前时间线位置
    getCurrentTimeLinePosition(session, nextIndex) {
      const now = new Date();
      const nextSession = this.timeSlots[nextIndex]?.sessionTime;

      // 如果没有下一个session，返回100%（时间段末尾）
      if (!nextSession) {
        return { left: "100%" };
      }

      // 将当前时间、当前session时间、下一个session时间转换为同一天的Date对象进行比较
      const currentTime = new Date(
        `2025-10-30 ${now
          .getHours()
          .toString()
          .padStart(2, "0")}:${now
          .getMinutes()
          .toString()
          .padStart(2, "0")}:00`
      );
      const sessionStartTime = new Date(`2025-10-30 ${session.sessionTime}:00`);
      const sessionEndTime = new Date(`2025-10-30 ${nextSession}:00`);

      // 计算当前时间在当前时间段内的进度百分比
      const totalDuration = sessionEndTime.getTime() - sessionStartTime.getTime();
      const elapsedDuration = currentTime.getTime() - sessionStartTime.getTime();

      // 确保百分比在0-100%之间
      let percentage = (elapsedDuration / totalDuration) * 100;
      percentage = Math.max(0, Math.min(100, percentage));

      // 考虑到 first-cell 的固定宽度 120px，需要计算在时间格子内的相对位置
      return {
        left: `${percentage}%`
      };
    },

    // 计算预约状态样式类 - 用于预处理
    calculateReservationStatusClass(reservation) {
      if (!reservation) return "";

      const baseClass = [];

      // 根据API返回的status字段分配颜色
      // 状态说明：1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败
      switch (reservation.status) {
        case 1: // 待使用
          baseClass.push("status-unused");
          break;
        case 2: // 使用中
          baseClass.push("status-in-use");
          break;
        case 3: // 已使用
          baseClass.push("status-used");
          break;
        case 4: // 已取消
          baseClass.push("status-cancelled");
          break;
        case 5: // 已过期
          baseClass.push("status-expired");
          break;
        case 6: // 预约失败
          baseClass.push("status-failed");
          break;
        default:
          baseClass.push("status-unknown");
      }

      // 入场记录标识
      if (reservation.hasEntered) {
        baseClass.push("has-entered");
      }

      return baseClass.join(" ");
    },
    // 计算预约样式 - 用于预处理
    calculateReservationStyle(session, reservation) {
      if (!reservation) return {};

      // 将 HH:mm 格式转换为完整的日期对象
      const selectedDate = this.selectedDate?.date || new Date();

      // 解析预约开始时间
      const [startHour, startMinute] = reservation.sessionStart.split(":").map(Number);
      const startTime = new Date(selectedDate);
      startTime.setHours(startHour, startMinute, 0, 0);

      // 解析预约结束时间
      const [endHour, endMinute] = reservation.sessionEnd.split(":").map(Number);
      const endTime = new Date(selectedDate);
      endTime.setHours(endHour, endMinute, 0, 0);

      // 获取session的开始时间作为基准
      const [sessionHour, sessionMinutes] = session.sessionTime.split(":").map(Number);
      const sessionDateTime = new Date(selectedDate);
      sessionDateTime.setHours(sessionHour, sessionMinutes, 0, 0);

      // 计算预约相对于当前时间段的偏移
      const sessionStartMs = sessionDateTime.getTime();
      const reservationStartMs = startTime.getTime();
      const reservationEndMs = endTime.getTime();

      // 计算在当前时间段内的相对位置和宽度
      // 使用动态计算的时间段间隔
      const intervalMs = this.timeSlotIntervalMs;

      // 计算宽度（预约在当前时间段内的持续时间）
      const sessionEndMs = sessionStartMs + intervalMs;

      // 计算预约相对于时间段的位置和宽度
      const offsetFromSessionStart = reservationStartMs - sessionStartMs;
      const reservationDurationMs = reservationEndMs - reservationStartMs;

      const leftOffsetPercent = (offsetFromSessionStart / intervalMs) * 100;
      const widthPercent = (reservationDurationMs / intervalMs) * 100;
      return {
        position: "absolute",
        left: `${leftOffsetPercent}%`,
        width: `${widthPercent}%`,
        height: "100%",
        zIndex: 1
      };
    },

    // 显示预约详情弹窗
    async showReservationDialog(reservation) {
      this.dialogVisible = true;
      this.selectedReservationId = reservation.id;
    },

    // 关闭弹窗
    handleDialogClose() {
      this.dialogVisible = false;
      this.selectedReservation = {};
    },

    // 处理预约更新事件（由 ReservationActions 组件触发）
    handleUpdateReservation() {},

    // 处理对话框取消
    handleReservationCancel() {
      this.reservationDialogVisible = false;
      this.currentRow = null;
    },

    // 处理刷新事件（由 ReservationActions 组件触发）
    async handleRefresh() {
      // 先重新加载可用场次，确保 timeSlots 正确初始化
      await this.loadAvailableSessions();

      // 然后重新加载预约数据
      await this.loadReservations();

      // 关闭弹窗
      this.dialogVisible = false;
    },

    // 重置搜索条件
    resetFun() {
      this.searchData = {
        mobile: "",
        reservationType: ""
      };
      // 重新加载数据
      this.loadReservations();
    },

    // 处理窗口尺寸变化
    handleWindowResize() {
      // 重新计算当前时间线位置
      this.getCurrentTimeLinePosition();

      // 重新计算所有预约记录的样式
      this.recalculateAllReservationStyles();
    },

    // 重新计算所有预约记录的样式
    recalculateAllReservationStyles() {
      if (!this.timeSlots || this.timeSlots.length === 0) {
        return;
      }

      this.timeSlots.forEach(timeSlot => {
        if (timeSlot.recordList && timeSlot.recordList.length > 0) {
          timeSlot.recordList.forEach(reservation => {
            // 重新计算预约样式
            reservation.reservationStyle = this.calculateReservationStyle(timeSlot, reservation);
          });
        }
      });

      // 强制更新视图
      this.$forceUpdate();
    }
  },

  async mounted() {
    await this.loadAvailableSessions();
    this.loadReservations();

    // 每分钟更新一次当前时间显示
    this.timeInterval = setInterval(() => {
      this.$forceUpdate();
    }, 60000);

    // 添加窗口尺寸变化监听器
    this.resizeListener = this.handleWindowResize.bind(this);
    window.addEventListener("resize", this.resizeListener);
  },

  beforeDestroy() {
    if (this.timeInterval) {
      clearInterval(this.timeInterval);
    }

    // 移除窗口尺寸变化监听器
    if (this.resizeListener) {
      window.removeEventListener("resize", this.resizeListener);
    }
  }
};
</script>

<style scoped lang="scss" src="./ReservationCalendar.scss"></style>
