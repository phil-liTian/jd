<template>
  <div class="auth-container">
    <div class="auth">
      <img src="@/assets/no-author.png" alt width="400px" />
      <p>即将打开第三方页面，请注意保护个人信息，确认后继续前往</p>
      <el-button size="medium" @click="backHandle">返回</el-button>
      <el-button type="primary" size="medium" @click="confirmHandle">确认</el-button>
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
    confirmHandle() {
      let backurl = this.$route.query.callbackurl;
      if (backurl) {
        location.href = backurl;
      }
    },
    backHandle() {
      this.$router.go(-1);
    }
  }
};
</script>

<style lang="scss" scoped>
.mg-box {
  background-color: #fff;
}
.auth-container {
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
