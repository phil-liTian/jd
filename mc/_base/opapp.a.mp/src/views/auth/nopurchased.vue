<!--
 * @Author: phil
 * @Date: 2026-09-01 13:59:57
-->
<template>
  <div class="auth-container">
    <!-- 容器 -->
    <div class="auth">
      <img src="https://i1.mallcoo.cn/sp_mall/6em1j7ac-bdde-48e6-adff-0d11404b0723.png" alt="" width="272px" />
      <p>您还未开通此服务</p>
      <el-button type="primary" size="medium" @click="link">去应用市场查看</el-button>
    </div>
  </div>
</template>

<script>
import config from '@/utils/config'
export default {
  data() {
    return {}
  },
  created(opts) {},
  methods: {
    link() {
      let env_show = this.$store.getters.env_show
      window.location.href = `//${config.plugin_domain}/a/plugin/AppStore/AppDetail?serialNo=${this.$route.query.pid}`
    },
  },
}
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
