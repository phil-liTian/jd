<template>
  <el-dialog title="预约详情" :visible.sync="dialogVisible" width="500px" :before-close="handleClose">
    <!-- 预约详情内容 -->
    <div class="reservation-dialog-content">
      <div class="dialog-info">
        <!-- 基本信息 -->
        <div class="info-section">
          <h4 class="section-title">基本信息</h4>
          <div class="info-row">
            <span class="label">预约状态：</span>
            <span class="value">{{ reservation.statusDesc || "--" }}</span>
          </div>
          <div class="info-row">
            <span class="label">预约手机：</span>
            <span class="value">{{ reservation.mobile || "--" }}</span>
          </div>

          <div class="info-row">
            <span class="label">预约方式：</span>
            <span class="value">{{ reservation.reservationTypeDesc || "--" }}</span>
          </div>
          <div class="info-row">
            <span class="label">预约类型：</span>
            <span class="value">{{ reservation.reservationCategoryDesc || "--" }}</span>
          </div>
          <div class="info-row">
            <span class="label">预约人数：</span>
            <span class="value">{{ reservation.personCount || "--" }}人</span>
          </div>
          <div class="info-row">
            <span class="label">预约时段：</span>
            <span
              class="value"
            >{{ reservation.reservationDate }} {{ reservation.reservationSession }}</span>
          </div>
          <div class="info-row">
            <span class="label">桌台信息：</span>
            <span
              class="value"
            >{{ reservation.tableName || "--" }} ({{ reservation.tableId || "--" }})</span>
          </div>
          <!-- 下午茶套餐信息 -->
          <div
            v-if="reservation.afternoonTeaPackage || reservation.teaPackageName"
            class="info-section"
          >
            <h4 class="section-title">下午茶套餐</h4>
            <div class="info-row">
              <span class="label">套餐名称：</span>
              <span class="value">
                {{
                reservation.afternoonTeaPackage && reservation.afternoonTeaPackage.packageName || reservation.teaPackageName || "--"
                }}
              </span>
            </div>
            <div class="info-row">
              <span class="label">抵扣积分：</span>
              <span class="value">{{ reservation.deductPoints || 0 }}</span>
            </div>
          </div>

          <div class="info-row">
            <span class="label">套餐描述：</span>
            <span class="value">
              {{
              reservation.afternoonTeaPackage && reservation.afternoonTeaPackage.packageDescription || "--"
              }}
            </span>
          </div>
          <div class="info-row">
            <span class="label">套餐积分：</span>
            <span class="value">
              {{
              reservation.afternoonTeaPackage && reservation.afternoonTeaPackage.exceedDeductPoints ||
              reservation.teaDeductPoints ||
              0
              }}
            </span>
          </div>
        </div>
        <!-- 备注信息 -->
        <div v-if="reservation.remark" class="info-section">
          <h4 class="section-title">备注信息</h4>
          <div class="info-row">
            <span class="value">{{ reservation.remark }}</span>
          </div>
        </div>
      </div>
    </div>

    <!-- 弹窗底部操作按钮 -->
    <div slot="footer" class="dialog-footer">
      <reservation-actions
        :reservation="reservation"
        @refresh="handleRefresh"
        @update-reservation="handleUpdateReservation"
      />
    </div>
  </el-dialog>
</template>

<script>
import ReservationActions from "./ReservationActions.vue";
import { getReservationRecord } from "@/api/sltTaikoo/vicReservation";

export default {
  name: "ReservationDetailDialog",

  components: {
    ReservationActions
  },

  props: {
    visible: {
      type: Boolean,
      default: false
    },
    reservationId: {
      type: [String, Number],
      default: null
    },
    initialReservation: {
      type: Object,
      default: () => ({})
    }
  },

  data() {
    return {
      loading: false,
      reservation: {}
    };
  },

  computed: {
    dialogVisible: {
      get() {
        return this.visible;
      },
      set(value) {
        this.$emit("update:visible", value);
      }
    }
  },

  watch: {
    visible: {
      handler(newVal) {
        if (newVal && this.reservationId) {
          this.loadReservationDetail();
        } else if (newVal && this.initialReservation) {
          this.reservation = { ...this.initialReservation };
        }
      },
      immediate: true
    },

    reservationId: {
      handler(newVal) {
        if (newVal && this.visible) {
          this.loadReservationDetail();
        }
      }
    }
  },

  methods: {
    // 加载预约详情
    async loadReservationDetail() {
      if (!this.reservationId) {
        console.warn("预约ID不存在");
        return;
      }

      this.loading = true;
      this.reservation = {};

      try {
        // 获取商场ID
        const mallId = this.$store.getters.mallId || 1;

        // 调用详情接口获取完整数据
        const params = {
          id: this.reservationId,
          validategt0: false
        };

        const response = await getReservationRecord(params);

        if (response.d && response.d.bizCode === 1) {
          // 使用详情接口返回的完整数据
          this.reservation = response.d.data;
        } else {
          console.error("获取预约详情失败:", response.d?.msg || "未知错误");
          this.$message.error("获取预约详情失败");
          // 如果接口失败，使用初始数据作为备选
          this.reservation = { ...this.initialReservation };
        }
      } catch (error) {
        console.error("获取预约详情失败:", error);
        this.$message.error("获取预约详情失败");
        // 如果接口失败，使用初始数据作为备选
        this.reservation = { ...this.initialReservation };
      } finally {
        this.loading = false;
      }
    },

    // 格式化时间段显示
    formatTimeSlot(startTime, endTime) {
      if (!startTime || !endTime) return "--";

      try {
        const start = new Date(startTime);
        const end = new Date(endTime);

        const formatTime = date => {
          const hours = date
            .getHours()
            .toString()
            .padStart(2, "0");
          const minutes = date
            .getMinutes()
            .toString()
            .padStart(2, "0");
          return `${hours}:${minutes}`;
        };

        return `${formatTime(start)} - ${formatTime(end)}`;
      } catch (error) {
        console.error("时间格式化失败:", error);
        return "--";
      }
    },

    // 关闭弹窗
    handleClose() {
      this.dialogVisible = false;
      this.reservation = {};
      this.$emit("close");
    },

    // 处理预约更新事件（由 ReservationActions 组件触发）
    handleUpdateReservation() {
      this.$emit("update-reservation");
    },

    // 处理刷新事件（由 ReservationActions 组件触发）
    handleRefresh() {
      // 重新加载预约详情
      if (this.reservationId) {
        this.loadReservationDetail();
      }
      // 通知父组件刷新
      this.$emit("refresh");
      // 关闭弹窗
      this.dialogVisible = false;
    }
  }
};
</script>

<style scoped lang="scss">
.dialog-loading {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 200px;
}

.reservation-dialog-content {
  max-height: 500px;
  overflow-y: auto;
}

.dialog-info {
  padding: 0 5px;
}

.info-section {
  margin-bottom: 20px;
  border-bottom: 1px solid #f0f0f0;
  padding-bottom: 15px;

  &:last-child {
    border-bottom: none;
    margin-bottom: 0;
  }
}

.section-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  margin: 0 0 12px 0;
  padding-left: 8px;
  border-left: 3px solid #409eff;
}

.info-row {
  display: flex;
  align-items: flex-start;
  margin-bottom: 8px;
  font-size: 13px;
  line-height: 1.5;

  &:last-child {
    margin-bottom: 0;
  }
}

.label {
  color: #606266;
  min-width: 80px;
  flex-shrink: 0;
  font-weight: 500;
}

.value {
  color: #303133;
  flex: 1;
  word-break: break-all;
}

.dialog-empty {
  text-align: center;
  padding: 40px 0;
  color: #909399;
  font-size: 14px;
}

.dialog-footer {
  text-align: right;
  padding-top: 15px;
  border-top: 1px solid #f0f0f0;
}

// 滚动条样式
.reservation-dialog-content::-webkit-scrollbar {
  width: 6px;
}

.reservation-dialog-content::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 3px;
}

.reservation-dialog-content::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 3px;

  &:hover {
    background: #a8a8a8;
  }
}
</style>