<template>
  <div class="auth-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/no-open.png" alt width="400px" />
        <p>抱歉，您尚未开通此服务</p>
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
      let env_show = this.$store.getters.env_show;
      const href = window.MallcooApi.host;
      //location.href = href ? href : `//mp${env_show}.mallcoo.cn/a/crm3/`;
      location.href = href ? href : `//${config.mpHost}/a/crm3/`;
    },
  },
};
</script>

<style lang="scss" scoped>
.pg-box {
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
