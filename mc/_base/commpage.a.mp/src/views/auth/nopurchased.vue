<template>
  <div class="auth-container">
    <div class="auth">
      <img src="@/assets/no-open.png" alt width="400px" />
      <p>您还未开通此服务</p>
      <el-button type="primary" size="medium" @click="link">去应用市场查看</el-button>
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
      location.href = config.plugin;
    }
  }
};
</script>

<style lang="scss" scoped>
.auth-container {
  background: #fff;
  font-size: 16px;

  .auth {
    padding-top: 60px;
    text-align: center;

    p {
      margin: 30px 0;
    }
  }
}
</style>
