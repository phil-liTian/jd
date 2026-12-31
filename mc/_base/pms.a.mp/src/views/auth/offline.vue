<template>
  <div class="auth-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/no-open.png" alt width="400px" />
        <p>抱歉，该功能已下线</p>
        <el-button type="primary" size="medium" plain @click="link">返回首页</el-button>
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
  methods: {
    link() {
      const env_show = this.$store.getters.env_show;
      location.href = config.mpBase;
    }
  }
};
</script>

<style lang="scss" scoped>
.auth-container {
  min-height: calc(100vh);
  background: #fff;
  font-size: 16px;
  margin: 10px;
  .auth {
    padding: 30px 0;
    text-align: center;
    p {
      margin: 30px 0;
    }
  }
}
</style>
