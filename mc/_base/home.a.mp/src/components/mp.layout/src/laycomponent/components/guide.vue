<template>
  <div>
    <!-- 触发按钮 -->
  </div>
</template>

<script>
import { driver } from "driver.js";
import "driver.js/dist/driver.css";

export default {
  name: "Guide",
  data() {
    return {
      driver: null
    };
  },
  mounted() {
    this.initDriver();
  },
  methods: {
    initDriver() {
      this.driver = driver({
        popoverClass: "el-guide",
        // className: "el-guide", // 自定义类名，用于样式覆盖
        allowClose: true, // 允许点击关闭
        overlayClickNext: false, // 点击遮罩不跳转下一步
        closeBtnText: "关闭", // 关闭按钮文字
        nextBtnText: "下一步", // 下一步按钮文字
        prevBtnText: "上一步", // 上一步按钮文字
        doneBtnText: "关闭", // 完成按钮文字
        onReset: () => {
          // 引导结束时可以执行一些操作
          console.log("新手引导结束");
        },
        steps: this.defineSteps()
      });
    },

    defineSteps() {
      return [
        {
          element: "#app-ai-body",
          popover: {
            title: "猫小哥",
            description: "欢迎使用猫小哥，可询问他各种产品使用问题哦~",
            position: "bottom"
          }
        }
      ];
    },

    startGuide() {
      // 确保所有目标元素都存在
      // console.log(this.$store.state.user.userInfo.ID);
      let guideStatus = 0;
      if (this.$store.state.user.userInfo?.ID) {
        guideStatus = localStorage.getItem(`guide${this.$store.state.user.userInfo?.ID}`);
      }
      if (guideStatus != 1) {
        this.$nextTick(() => {
          const steps = this.defineSteps();
          // 过滤掉不存在的元素，避免引导中断
          const validSteps = steps.filter(step => {
            const element = document.querySelector(step.element);
            return !!element;
          });

          if (validSteps.length === 0) {
            this.$message.warning("未找到引导目标元素，请检查页面结构");
            return;
          }
          // this.driver.defineSteps(validSteps);
          localStorage.setItem(`guide${this.$store.state.user.userInfo?.ID}`, 1);
          this.driver.drive();
        });
      }
    }
  }
};
</script>

<style scoped>
.guide-trigger-btn {
  margin: 10px 0;
}
</style>

<style>
/* 覆盖 Driver.js 默认样式，使其符合 Element UI 风格 */
.el-guide .driver-popover {
  border-radius: 4px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  border: 1px solid #ebeef5;
  font-family: "Helvetica Neue", Helvetica, "PingFang SC", "Hiragino Sans GB", Arial, sans-serif;
  /* background: #2695f1; */
}

.el-guide .driver-popover-title {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 8px;
}
.driver-active .driver-active-element {
  pointer-events: none !important;
}
.el-guide .driver-popover-description {
  font-size: 14px;
  color: #606266;
  line-height: 1.5;
}

.el-guide .driver-popover-footer {
  text-align: right;
  margin-top: 16px;
}

.el-guide .driver-btn {
  border-radius: 4px;
  border: 1px solid #dcdfe6;
  padding: 8px 15px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.3s;
  margin-left: 10px;
}

.el-guide .driver-btn.driver-prev-btn {
  color: #606266;
  background-color: #fff;
  border-color: #dcdfe6;
}

.el-guide .driver-btn.driver-prev-btn:hover {
  color: #409eff;
  border-color: #c6e2ff;
  background-color: #ecf5ff;
}
.el-guide .driver-popover-prev-btn {
  display: none !important;
}
.el-guide .driver-btn.driver-next-btn,
.el-guide .driver-btn.driver-done-btn {
  color: #fff;
  background-color: #409eff;
  border-color: #409eff;
}

.el-guide .driver-btn.driver-next-btn:hover,
.el-guide .driver-btn.driver-done-btn:hover {
  background-color: #66b1ff;
  border-color: #66b1ff;
}

.el-guide .driver-btn.driver-close-btn {
  color: #909399;
  background: transparent;
  border: none;
  font-size: 16px;
}

.el-guide .driver-btn.driver-close-btn:hover {
  color: #409eff;
}

.el-guide .driver-popover-arrow {
  border-color: transparent;
  display: none;
}

.el-guide .driver-popover-arrow-side-left {
  border-right-color: #ebeef5;
}

.el-guide .driver-popover-arrow-side-right {
  border-left-color: #ebeef5;
}

.el-guide .driver-popover-arrow-side-top {
  border-bottom-color: #ebeef5;
}

.el-guide .driver-popover-arrow-side-bottom {
  border-top-color: #ebeef5;
}

/* 高亮样式 */
.el-guide .driver-highlighted-element {
  border: 2px solid #409eff;
  border-radius: 4px;
  box-shadow: 0 0 0 4px rgba(64, 158, 255, 0.2);
}
</style>
