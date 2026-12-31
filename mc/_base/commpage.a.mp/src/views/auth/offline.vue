<template>
  <div class="auth-container">
    <div class="auth">
      <img src="@/assets/no-open.png" alt width="400px" />
      <p>抱歉，该功能已下线</p>
      <el-button type="primary" size="medium" plain @click="link">返回首页</el-button>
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
      location.href = config.local;
    }
  }
};
</script>

<style lang="scss" scoped>
.auth-container {
  background: #fff;
  font-size: 16px;

  .auth {
    padding: 60px 0;
    text-align: center;

    p {
      margin: 30px 0;
    }
  }
}
</style>
