import {
  getReservationConfig,
  getAvailableTables,
  getAvailableSessions,
  markServed,
  markLeave
} from "@/api/sltTaikoo/vicReservation";

function generateAvailableDates(reservationDays) {
  const dates = [];
  const today = new Date();

  // 总天数为预约天数+1（包含今天）
  const totalDays = reservationDays + 1;

  for (let i = 0; i < totalDays; i++) {
    const date = new Date(today);
    date.setDate(today.getDate() + i);

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    const dateStr = `${year}-${month}-${day}`;
    const labelStr = i === 0 ? `今天 (${month}-${day})` : `${month}月${day}日`;

    dates.push({
      value: dateStr,
      label: labelStr
    });
  }

  return dates;
}

export default {
  data() {
    return {
      // 预约配置数据
      reservationConfig: null,
      // 调整对话框可选日期和时段
      availableDates: generateAvailableDates(3),
      // 可用桌台列表
      availableTables: [],
      // 桌台查询加载状态
      tablesLoading: false,
      // 可用场次列表
      availableSessions: [],
      // 场次查询加载状态
      sessionsLoading: false
    };
  },
  computed: {
    // 获取商场ID
    mallId() {
      return this.$store.getters.mallId || this.$store.state.mall?.id || 1;
    }
  },
  async created() {
    // 获取预约配置
    await this.loadReservationConfig();
    // 初始化可用日期
    this.availableDates = generateAvailableDates(this.reservationConfig?.reservationDays || 3);
  },
  methods: {
    generateAvailableDates() {
      generateAvailableDates(this.reservationConfig?.reservationDays || 3);
    },
    // 加载预约配置
    async loadReservationConfig() {
      try {
        const response = await getReservationConfig({
          mallId: this.mallId
        });
        this.reservationConfig = response.d.data || {};
      } catch (error) {
        this.$message.error("加载预约配置失败");
        // 设置默认配置
        this.reservationConfig = { reservationDays: 3 };
      }
    },

    // 查询可用桌台
    async loadAvailableTables(reservationDate, reservationTime, personCount, isEdit) {
      if (!reservationDate || !reservationTime) {
        this.availableTables = [];
        return;
      }

      this.tablesLoading = true;
      try {
        const res = await getAvailableTables({
          reservationDate,
          reservationSession: reservationTime,
          personCount: personCount || 1
          // allTables: true
        });
        const response = res.d;
        if (response.bizCode === 1) {
          this.availableTables = response.data || [];
        } else {
          this.$message.error(response.msg || "查询可用桌台失败");
          this.availableTables = [];
        }
      } catch (error) {
        console.error("查询可用桌台失败:", error);
        this.$message.error("查询可用桌台失败");
        this.availableTables = [];
      } finally {
        this.tablesLoading = false;
      }
    },

    // 格式化桌台显示信息
    formatTableInfo(table) {
      const { tableName, capacity, location } = table;
      let info = tableName;

      if (capacity) {
        info += ` (${capacity}人)`;
      }

      if (location) {
        info += ` - ${location}`;
      }

      return info;
    },

    // 检查桌台是否可用
    isTableAvailable(table) {
      return table.enabled && table.reservationStatus === 0;
    },

    // 获取桌台状态文本
    getTableStatusText(table) {
      if (!table.enabled) {
        return "不可用";
      }

      switch (table.reservationStatus) {
        case 0:
          return "可预约";
        case 1:
          return "已预约";
        default:
          return "未知状态";
      }
    },

    // 查询可用场次
    async loadAvailableSessions(reservationDate, personCount) {
      if (!reservationDate || !personCount) {
        this.availableSessions = [];
        return;
      }

      this.sessionsLoading = true;
      try {
        const res = await getAvailableSessions({
          personCount: personCount,
          reservationDate: reservationDate
        });
        const response = res.d;
        if (response.bizCode === 1) {
          this.availableSessions = response.data || [];
        } else {
          this.$message.error(response.msg || "查询可用场次失败");
          this.availableSessions = [];
        }
      } catch (error) {
        console.error("查询可用场次失败:", error);
        this.$message.error("查询可用场次失败");
        this.availableSessions = [];
      } finally {
        this.sessionsLoading = false;
      }
    },

    // 格式化场次显示信息
    formatSessionInfo(session) {
      return session.sessionTime;
    },

    // 检查场次是否可用
    isSessionAvailable(session) {
      return session.available;
    },

    // 获取场次状态文本
    getSessionStatusText(session) {
      return session.available ? "可预约" : "不可预约";
    },

    // 标记出餐
    async handleMarkServed(row) {
      try {
        // 确认对话框
        await this.$confirm("确定要标记此预约为已出餐吗？", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        });

        // 调用标记出餐接口
        const response = await markServed({
          reservationId: row.id,

          remark: "手动标记出餐"
        });

        if (response.d.bizCode === 1) {
          this.$message.success("标记出餐成功");
          // 刷新列表
          if (this.$refs.customTab) {
            this.$refs.customTab.refresh();
          }
          this.$emit('refresh')
        } else {
          this.$message.error(response.d.msg || "标记出餐失败");
        }
      } catch (error) {
        if (error !== "cancel") {
          console.error("标记出餐失败:", error);
          this.$message.error("标记出餐失败，请稍后重试");
        }
      }
    },

    // 标记离场
    async handleMarkLeave(row) {
      try {
        // 确认对话框
        await this.$confirm("确定要标记此预约为已离场吗？", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        });

        // 获取当前时间作为离场时间

        // 调用标记离场接口
        const response = await markLeave({
          reservationId: row.id,
          remark: "手动标记离场"
        });

        if (response.d.bizCode === 1) {
          this.$message.success("标记离场成功");
          // 刷新列表
          if (this.$refs.customTab) {
            this.$refs.customTab?.getList();
          }
          this.$emit('refresh')
        } else {
          this.$message.error(response.d.msg || "标记离场失败");
        }
      } catch (error) {
        if (error !== "cancel") {
          console.error("标记离场失败:", error);
          this.$message.error("标记离场失败，请稍后重试");
        }
      }
    }
  }
};
