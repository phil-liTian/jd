<template>
  <div class="auth-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/no-open.png" alt width="400px" />
        <p>您还未开通此服务</p>
        <el-button type="primary" size="medium" @click="link">去应用市场查看</el-button>
      </div>
    </div>
  </div>
</template>

<script>
import config from "@/utils/config";
export default {
  data () {
    return {};
  },
  methods: {
    link () {
      let env_show = this.$store.getters.env_show;
      window.location.href = `//${config.mpHost}/a/plugin/AppStore/AppDetail?serialNo=${this.$route.query.pid}`;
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
