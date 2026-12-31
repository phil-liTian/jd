<template>
  <div class="auth-container">
    <div class="mg-box">
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/no-author.png" alt width="400px" />
        <p>您的系统已被冻结,请立即联系您的客户经理</p>
        <el-button type="primary" size="medium" plain @click="link"
          >返回首页</el-button
        >
      </div>
    </div>
  </div>
</template>

<script>
import config from "@/utils/config";
export default {
  data() {
    return {};
  },
  created() {},
  methods: {
    link() {
      const href = config.mpBase;
      location.href = href;
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-box {
  background-color: #fff;
  margin: 10px;
  padding-bottom: 10px;
  min-height: 100vh;
}
.auth-container {
  min-height: calc(100vh);
  font-size: 16px;
  .auth {
    padding: 30px 0;
    text-align: center;
    p {
      margin: 30px 0;
    }
  }
}
</style>
