<template>
  <div class="auth-container">
    <div class="mg-box">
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
