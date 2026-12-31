<template>
  <div class="notification-button-wrapper">
    <!-- 通知按钮 -->
    <el-badge :value="unreadCount" :hidden="unreadCount === 0" class="notification-badge">
      <el-button :type="buttonType" :size="buttonSize" plain @click="handleClick">
        {{ buttonText }}
      </el-button>
    </el-badge>

    <!-- 通知对话框 -->
    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="800px"
      @close="handleDialogClose"
      @opened="handleDialogOpened"
    >
      <!-- 加载状态 -->
      <div v-if="loading" class="notification-loading" v-loading="loading">
        <div class="loading-text">
          <i class="el-icon-loading"></i>
          <span>正在加载通知数据...</span>
        </div>
      </div>

      <!-- 通知内容 -->
      <div v-else>
        <div v-if="notifications.length === 0" class="empty-notification">
          <el-empty :description="`暂无${buttonText}`"></el-empty>
        </div>
        <el-table v-else :data="notifications" max-height="400" stripe>
          <el-table-column property="time" label="通知时间" width="180">
            <template slot-scope="scope">
              <div class="time-column-content">
                <span v-if="scope.row.readStatus === 0" class="unread-dot"></span>
                <span v-else class="read-dot"></span>
                {{ scope.row.notificationTime }}
              </div>
            </template>
          </el-table-column>
          <el-table-column property="mobile" label="预约客户" width="150"></el-table-column>
          <el-table-column property="message" label="通知"></el-table-column>
        </el-table>
      </div>

      <div slot="footer" class="dialog-footer">
        <el-button @click="handleRefresh" :loading="loading" type="primary" plain>
          刷新数据
        </el-button>
        <el-button @click="dialogVisible = false"> 关闭 </el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getNotificationList, getUnReadNotificationCount } from "@/api/sltTaikoo/vicReservation";

export default {
  name: "NotificationButton",

  props: {
    // 按钮文本
    buttonText: {
      type: String,
      required: true
    },
    // 按钮类型
    buttonType: {
      type: String,
      default: "primary"
    },
    // 按钮大小
    buttonSize: {
      type: String,
      default: "small"
    },
    // 通知类型
    notificationType: {
      type: Number,
      required: true
    }
  },

  data() {
    return {
      dialogVisible: false,
      loading: false,
      notifications: [],
      unreadCount: 0,
      autoRefreshTimer: null, // 弹窗内容自动刷新定时器
      unreadCountRefreshTimer: null // 未读数量自动刷新定时器
    };
  },

  computed: {
    // 对话框标题
    dialogTitle() {
      return this.buttonText;
    }
  },

  mounted() {
    // 组件挂载时获取未读数量
    this.loadUnreadCount();
    // 启动未读数量定时刷新
    this.startUnreadCountAutoRefresh();
  },

  beforeDestroy() {
    // 组件销毁前清理所有定时器
    this.clearAutoRefreshTimer();
    this.clearUnreadCountAutoRefresh();
    // 清理未读数量节流定时器
    if (this.loadUnreadCountTimer) {
      clearTimeout(this.loadUnreadCountTimer);
    }
  },

  methods: {
    // 处理按钮点击
    async handleClick() {
      this.dialogVisible = true;
      await this.loadNotificationData();
      // 打开对话框后重新获取未读数量
      await this.loadUnreadCount();
    },

    // 加载通知数据
    async loadNotificationData() {
      try {
        this.loading = true;

        // 调用API获取通知列表
        const response = await getNotificationList({
          notificationType: this.notificationType
        });

        if (response.d && response.d.bizCode === 1 && response.d.data) {
          this.notifications = response.d.data.map(item => ({
            mobile: item.mobile || "未知手机号",
            message: this.getNotificationMessage(item),
            ...item
          }));
        } else {
          this.notifications = [];
        }
      } catch (error) {
        this.notifications = [];
      } finally {
        this.loading = false;
      }
    },

    // 根据通知数据生成显示消息
    getNotificationMessage(notification) {
      if (this.buttonText === "客户入场通知") {
        return `进场`;
      } else if (this.buttonText === "客户扫码通知") {
        return `扫码`;
      }
      return "系统通知";
    },

    // 获取消息列标签
    getMessageLabel() {
      if (this.buttonText === "客户入场通知") {
        return "入场信息";
      } else if (this.buttonText === "客户扫码通知") {
        return "扫码信息";
      }
      return "通知信息";
    },

    // 刷新通知数据
    async handleRefresh() {
      await this.loadNotificationData();
    },

    // 处理对话框打开
    handleDialogOpened() {
      // 启动自动刷新定时器，每1分钟刷新一次
      this.startAutoRefresh();
    },

    // 处理对话框关闭
    handleDialogClose() {
      // 清理自动刷新定时器
      this.clearAutoRefreshTimer();
      this.$emit("dialog-close");
    },

    // 启动弹窗内容自动刷新定时器
    startAutoRefresh() {
      // 清理之前的定时器
      this.clearAutoRefreshTimer();

      // 设置新的定时器，每60秒（1分钟）执行一次
      this.autoRefreshTimer = setInterval(async () => {
        // 只有在弹窗打开且不在加载状态时才自动刷新
        if (this.dialogVisible && !this.loading) {
          console.log("自动刷新弹窗通知数据...");
          await this.loarefreshdNotificationData();
        }
      }, 60000); // 60000毫秒 = 1分钟
    },

    // 清理弹窗内容自动刷新定时器
    clearAutoRefreshTimer() {
      if (this.autoRefreshTimer) {
        clearInterval(this.autoRefreshTimer);
        this.autoRefreshTimer = null;
      }
    },

    // 启动未读数量自动刷新定时器
    startUnreadCountAutoRefresh() {
      // 清理之前的定时器
      this.clearUnreadCountAutoRefresh();

      // 设置新的定时器，每60秒（1分钟）执行一次
      this.unreadCountRefreshTimer = setInterval(async () => {
        console.log("自动刷新未读数量...");
        await this.loadUnreadCount();
      }, 60000); // 60000毫秒 = 1分钟
    },

    // 清理未读数量自动刷新定时器
    clearUnreadCountAutoRefresh() {
      if (this.unreadCountRefreshTimer) {
        clearInterval(this.unreadCountRefreshTimer);
        this.unreadCountRefreshTimer = null;
      }
    },

    // 获取未读通知数量（带节流）
    loadUnreadCount() {
      // 清除之前的定时器
      if (this.loadUnreadCountTimer) {
        clearTimeout(this.loadUnreadCountTimer);
      }

      // 设置节流，500ms内只执行一次
      this.loadUnreadCountTimer = setTimeout(() => {
        this.fetchUnreadCount();
      }, 500);
    },

    // 实际获取未读通知数量的方法
    async fetchUnreadCount() {
      try {
        const response = await getUnReadNotificationCount({});

        if (response.d && response.d.bizCode === 1 && response.d.data) {
          const data = response.d.data;
          // 根据通知类型选择对应的未读数量
          // notificationType 1: 入口通知, 2: 扫描通知
          if (this.notificationType === 1) {
            this.unreadCount = data.entranceUnReadCount || 0;
          } else if (this.notificationType === 2) {
            this.unreadCount = data.scanUnReadCount || 0;
          } else {
            // 如果类型不匹配，显示总未读数量
            this.unreadCount = (data.entranceUnReadCount || 0) + (data.scanUnReadCount || 0);
          }
        } else {
          this.unreadCount = 0;
        }
      } catch (error) {
        console.error("获取未读通知数量失败:", error);
        this.unreadCount = 0;
      }
    }
  }
};
</script>

<style scoped>
.notification-button-wrapper {
  display: inline-block;
  margin-right: 12px;
}

.notification-badge {
  display: inline-block;
}

.time-column-content {
  display: flex;
  align-items: center;
  gap: 8px;
}

.unread-dot {
  display: inline-block;
  width: 8px;
  height: 8px;
  background-color: #409eff;
  border-radius: 50%;
  flex-shrink: 0;
}
.read-dot{
  display: inline-block;
  width: 8px;
  height: 8px;
  border-radius: 50%;
  flex-shrink: 0;
  border: 1px solid #ccc;
}

.notification-loading {
  text-align: center;
  padding: 40px 0;
  color: #999;
  min-height: 120px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.loading-text {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
}

.loading-text i {
  font-size: 24px;
  animation: rotate 2s linear infinite;
}

.loading-text span {
  font-size: 14px;
}

@keyframes rotate {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}

.notification-loading i {
  font-size: 24px;
  margin-left: 10px;
}

.empty-notification {
  padding: 20px 0;
}

.dialog-footer {
  text-align: right;
}
</style>
