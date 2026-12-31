<template>
  <el-dialog
    title="预约日期管理"
    :visible.sync="localVisible"
    width="800px"
    @close="handleClose">
    <div class="disable-date-container" v-loading="calendarLoading">
      <el-calendar
        ref="disableDateCalendar"
        v-model="calendarValue">
        <!-- 自定义头部插槽 -->
        <template slot="header" slot-scope="{date}">
          <div class="calendar-header-custom">
            <el-button-group>
              <el-button type="primary" size="mini" @click="navigateMonth(-1)" :disabled="calendarLoading">
                <i class="el-icon-arrow-left"></i> 上个月
              </el-button>
              <el-button type="success" size="mini" @click="navigateToToday" :disabled="calendarLoading" class="today-button">
                <i class="el-icon-date"></i> 今天
              </el-button>
              <el-button type="primary" size="mini" @click="navigateMonth(1)" :disabled="calendarLoading">
                下个月 <i class="el-icon-arrow-right"></i>
              </el-button>
            </el-button-group>
            <span class="current-month">{{ formatMonth(date) }}</span>
          </div>
        </template>
        <template slot="dateCell" slot-scope="{date, isToday}">
          <div
            :class="['calendar-cell', {
              'is-disabled': isDateDisabled(date),
              'is-forbidden': !isDateOperable(date) && !isDateDisabled(date),
              'is-today': isToday,
              'is-loading': calendarLoading
            }]"
            @click="!calendarLoading && isDateOperable(date) && handleDateClick(date)">
            <div class="date-number">{{ date.getDate() }}</div>
            <div v-if="isDateDisabled(date)" class="disable-text">不可预约</div>
            <div v-else-if="!isDateOperable(date)" class="disable-text" style="color: #c0c4cc">不可操作</div>
          </div>
        </template>
      </el-calendar>
    </div>
    
    <div slot="footer" class="dialog-footer">
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSaveDisableDates" :loading="saveLoading">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { queryBlockDates, saveBlockDates, getReservationConfig } from "@/api/sltTaikoo/vicReservation";

export default {
  name: "BlockDateComponent",
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    mallId: {
      type: Number,
      default: null
    }
  },
  data() {
    return {
      calendarValue: new Date(),
      disabledDates: [], // 已禁用的日期数组（格式：YYYY-MM-DD）
      originalDisabledDates: [], // 原始预约日期数据，用于比较变动
      calendarLoading: false,
      saveLoading: false,
      reservationDays: 0,
      limitDateStr: "", // 最小可操作日期
      isDirty: false, // 标记当前月份数据是否被修改
      isInternalChange: false // 标志位：区分是用户操作还是程序内部回退
    };
  },
  computed: {
    localVisible: {
      get() {
        return this.visible;
      },
      set(val) {
        this.$emit("update:visible", val);
      }
    }
  },
  watch: {
    visible(val) {
      if (val) {
        // 每次打开对话框时重置为今天
        this.calendarValue = new Date();
        this.fetchReservationConfig();
        this.loadDisabledDates();
      } else {
        this.resetData();
      }
    },
    async calendarValue(val, oldVal) {
      // 如果是程序内部触发的变更（如回退），则直接返回，避免死循环
      if (this.isInternalChange) {
        this.isInternalChange = false; // 重置标志位
        return;
      }

      if (
        !oldVal ||
        val.getFullYear() !== oldVal.getFullYear() ||
        val.getMonth() !== oldVal.getMonth()
      ) {
        if (this.isDirty) {
          try {
            await this.$confirm('当前月份的数据已修改，是否保存？', '提示', {
              confirmButtonText: '保存',
              cancelButtonText: '取消',
              type: 'warning'
            });
            // 用户点击了"保存"，保存旧月份的数据（不修改calendarValue避免死循环）
            await this.handleSaveDisableDates(oldVal);
            this.isDirty = false; // 重置修改状态
            // 保存成功后，加载新月份数据
            this.loadDisabledDates();
          } catch (action) {
            // 用户点击了“取消”或保存失败，都回退到旧月份，且不加载新数据
            this.isInternalChange = true; // 标记此次为内部回退
            this.$nextTick(() => {
              this.calendarValue = new Date(oldVal);
              // 重要：不清除 isDirty 状态，保持当前页面的修改
            });
            // 确保Promise链正常结束，以关闭ElementUI的确认框
            return;
          }
        } else {
          // 未修改，直接加载新月份数据
          this.loadDisabledDates();
        }
      }
    }
  },
  methods: {
    // 获取预约配置
    async fetchReservationConfig() {
      this.reservationDays = 0;
      this.calculateLimitDate();
      return;
      if (!this.mallId) return;
      try {
        const res = await getReservationConfig({ MallID: this.mallId });
        if (res.d.bizCode === 1 && res.d.data) {
          this.reservationDays = res.d.data.reservationDays || 0;
          this.calculateLimitDate();
        }
      } catch (error) {
        console.error("获取预约配置失败:", error);
      }
    },
    // 计算最小可操作日期
    calculateLimitDate() {
      const today = new Date();
      const limit = new Date(today);
      limit.setDate(today.getDate() + this.reservationDays);
      this.limitDateStr = this.formatDate(limit);
    },
    // 判断日期是否可操作
    isDateOperable(date) {
      if (!this.limitDateStr) return true;
      const dateStr = this.formatDate(date);
      return dateStr >= this.limitDateStr;
    },
    // 加载已禁用的日期
    async loadDisabledDates() {
      if (!this.mallId) return;
      this.calendarLoading = true;
      // 获取当前日历显示的年月
      const year = this.calendarValue.getFullYear();
      const month = this.calendarValue.getMonth() + 1;
      const yearMonth = parseInt(`${year}${String(month).padStart(2, "0")}`);

      try {
        const res = await queryBlockDates({
          MallID: this.mallId,
          yearMonth: yearMonth
        });

        if (res.d.bizCode === 1) {
          // 获取当前月份的前缀
          const currentMonthPrefix = `${year}-${String(month).padStart(2, "0")}`;
          // 保留非当前月份的已有数据
          const otherMonthDates = this.disabledDates.filter(date => !date.startsWith(currentMonthPrefix));
          // 获取接口返回的新数据
          const newDates = res.d.data.blockDates || [];
          // 合并数据
          this.disabledDates = [...otherMonthDates, ...newDates];
          
          // 保存原始数据状态，用于变动检测
          this.saveOriginalData();
          // 重置变动状态
          this.isDirty = false;
        } else {
          this.$message.error(res.d.msg || "加载预约日期失败");
        }
      } catch (error) {
        console.error("加载预约日期失败:", error);
        this.$message.error("加载预约日期失败");
      } finally {
        this.calendarLoading = false;
      }
    },
    // 检查日期是否被禁用
    isDateDisabled(date) {
      const dateStr = this.formatDate(date);
      return this.disabledDates.includes(dateStr);
    },
    // 保存原始数据状态
    saveOriginalData() {
      const currentMonthPrefix = this.getCurrentMonthPrefix();
      this.originalDisabledDates = this.disabledDates.filter(date => date.startsWith(currentMonthPrefix));
    },
    
    // 获取当前月份前缀
    getCurrentMonthPrefix() {
      // 确保 calendarValue 是有效的 Date 对象
      let date = this.calendarValue;
      if (!date || !(date instanceof Date) || isNaN(date.getTime())) {
        date = new Date();
      }
      const year = date.getFullYear();
      const month = date.getMonth() + 1;
      return `${year}-${String(month).padStart(2, "0")}`;
    },
    
    // 检查当前数据是否与原始数据相同
    checkIfDataChanged() {
      const currentMonthPrefix = this.getCurrentMonthPrefix();
      const currentMonthDates = this.disabledDates.filter(date => date.startsWith(currentMonthPrefix));
      
      // 比较两个数组是否相同
      if (currentMonthDates.length !== this.originalDisabledDates.length) {
        return true;
      }
      
      // 检查每个日期是否都存在
      for (const date of this.originalDisabledDates) {
        if (!currentMonthDates.includes(date)) {
          return true;
        }
      }
      
      return false;
    },
    
    // 处理日期点击
    handleDateClick(date) {
      const dateStr = this.formatDate(date);
      
      // 不可操作的日期直接返回，不允许任何操作
      if (!this.isDateOperable(date)) {
        return;
      }
      
      if (this.isDateDisabled(date)) {
        // 如果日期已禁用，取消禁用（恢复为可预约）
        const index = this.disabledDates.indexOf(dateStr);
        if (index > -1) {
          this.disabledDates.splice(index, 1);
        }
      } else {
        // 如果日期未禁用，添加到禁用列表（设置为不可预约）
        this.disabledDates.push(dateStr);
      }
      
      // 检查数据是否真的发生变化
      this.isDirty = this.checkIfDataChanged();
    },
    // 格式化日期为YYYY-MM-DD格式
    formatDate(date) {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0');
      const day = String(date.getDate()).padStart(2, '0');
      return `${year}-${month}-${day}`;
    },
    // 日历导航方法 - 上个月/下个月
    navigateMonth(direction) {
      const currentDate = new Date(this.calendarValue);
      // 防止月末（如31号）直接setMonth导致跳过下个月（如2月只有28天）的问题
      currentDate.setDate(1);
      const newDate = new Date(currentDate);
      newDate.setMonth(currentDate.getMonth() + direction);
      this.calendarValue = newDate;
    },
    // 日历导航方法 - 今天
    navigateToToday() {
      this.calendarValue = new Date();
    },
    // 格式化月份显示
    formatMonth(date) {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0');
      return `${year}年${month}月`;
    },
    // 保存预约日期
    async handleSaveDisableDates(targetDate = null) {
      if (!this.mallId) return;
      this.saveLoading = true;
      
      // 如果没有指定保存的日期，使用当前日历显示的日期
      let year, month, yearMonth;
      if (targetDate) {
        // 确保 targetDate 是有效的 Date 对象
        let saveDate;
        if (targetDate instanceof Date) {
          saveDate = targetDate;
        } else if (targetDate && typeof targetDate.getTime === 'function') {
          // 检查是否有 getTime 方法，可能是 Date-like 对象
          saveDate = new Date(targetDate.getTime());
        } else {
          console.warn('无效的 targetDate 参数，使用当前日历日期', targetDate);
          saveDate = this.calendarValue;
        }
        
        year = saveDate.getFullYear();
        month = saveDate.getMonth() + 1;
        yearMonth = parseInt(`${year}${String(month).padStart(2, "0")}`);
      } else {
        // 使用当前日历显示的年月
        year = this.calendarValue.getFullYear();
        month = this.calendarValue.getMonth() + 1;
        yearMonth = parseInt(`${year}${String(month).padStart(2, "0")}`);
      }

      // 筛选出对应月份的预约日期
      const currentMonthPrefix = `${year}-${String(month).padStart(2, "0")}`;
      const currentMonthDisabledDates = this.disabledDates.filter(date => date.startsWith(currentMonthPrefix));

      try {
        const res = await saveBlockDates({
          MallID: this.mallId,
          yearMonth: yearMonth,
          blockDates: currentMonthDisabledDates
        });

        if (res.d.bizCode === 1) {
          this.$message.success("不可预约日期保存成功");
          this.$emit("saved");
          // 保存成功不关闭对话框，只提示
          this.isDirty = false; // 重置修改状态
        } else {
          this.$message.error(res.d.msg || "保存失败");
        }
      } catch (error) {
        console.error("保存预约日期失败:", error);
        this.$message.error("不可预约保存日期失败");
      } finally {
        this.saveLoading = false;
      }
    },
    // 关闭弹窗
    handleClose() {
      this.localVisible = false;
    },
    // 重置数据
    resetData() {
      this.disabledDates = [];
      this.reservationDays = 0;
      this.limitDateStr = "";
      this.isDirty = false;
    }
  }
};
</script>

<style scoped lang="scss">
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

.calendar-cell.is-forbidden .disable-text {
  color: #909399;
}

.calendar-cell.is-today {
  background-color: #e6f7ff;
  border: 2px solid #1890ff;
  box-shadow: 0 2px 8px rgba(24, 144, 255, 0.15);
}

.calendar-cell.is-today .date-number {
  color: #1890ff;
  font-weight: 700;
  font-size: 16px;
}

.calendar-cell.is-today:hover {
  background-color: #bae7ff;
  box-shadow: 0 4px 12px rgba(24, 144, 255, 0.25);
}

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

/* 今天按钮特殊样式 */
.today-button {
  background-color: #67c23a;
  border-color: #67c23a;
}

.today-button:hover {
  background-color: #5daf34;
  border-color: #5daf34;
}

.today-button:active {
  background-color: #4e8e2a;
  border-color: #4e8e2a;
}

.today-button.is-disabled {
  background-color: #b3e19d;
  border-color: #b3e19d;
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
