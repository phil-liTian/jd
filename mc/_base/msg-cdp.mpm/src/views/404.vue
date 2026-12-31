<template>
  <div class="auth-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <!-- 容器 -->
      <div class="auth">
        <img src="@/assets/developing.png" alt width="400px" />
        <p>抱歉，您访问的页面不存在</p>
        <el-button type="primary" size="medium" plain @click="link">返回首页</el-button>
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
  created () { },
  methods: {
    link () {
      let env_show = this.$store.getters.env_show;
      location.href = `//${config.mpHost}`;
    }
  }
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
