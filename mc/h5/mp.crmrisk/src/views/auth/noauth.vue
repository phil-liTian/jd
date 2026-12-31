<template>
  <div class="auth-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/no-author.png" alt width="400px" />
        <p>抱歉，您无权访问该页面</p>
        <el-button type="primary" size="medium" plain @click="link"
          >返回首页</el-button
        >
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {};
  },
  created() {},
  methods: {
    link() {
      let env_show = this.$store.getters.env_show;
      const { host, domain, version } = window.MallcooApi;
      if (version != 1) {
        host = domain;
      }
      //location.href = host ? host : `//mp${env_show}.mallcoo.cn/a/crm3/`;
      const baseUrl = window.__POWERED_BY_QIANKUN__ ? '/a/basic/crm3/' : '/a/crm3/'
      location.href = host ? host : `//${process.env.VUE_APP_COOKIE_DOMAIN}${baseUrl}`;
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
