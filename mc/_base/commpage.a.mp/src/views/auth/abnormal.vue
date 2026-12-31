<template>
  <div class="auth-container">
    <div class="auth">
      <img src="@/assets/no-author.png" alt width="400px" />
      <p>{{ msg }}</p>
      <el-button type="primary" v-if="nobtn != 1" size="medium" plain @click="link">返回首页</el-button>
    </div>
  </div>
</template>

<script>
import config from "@/utils/config";
export default {
  data () {
    return {
      msg: "",
      nobtn: 2,
      // mo: {
      //   21000: "抱歉，您尚未开通此功能",
      //   21001: "抱歉，当前功能尚未生效",
      //   21002: "抱歉，该功能已过期",
      //   21003: "抱歉，该功能已停用"
      // }
    };
  },
  mounted () {
    let { msg, nobtn } = this.$route.query;
    this.msg = msg;
    this.nobtn = nobtn;
  },
  methods: {
    link () {
      location.href = config.local;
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
