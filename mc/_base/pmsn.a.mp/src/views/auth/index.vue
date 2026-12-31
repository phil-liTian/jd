<template>
  <div class="auth-index">
    <div class="mg-box">
      <!-- 容器 -->
    </div>
  </div>
</template>

<script>
import { GetAuthIndex } from "@/api/auth.js";
import config from "@/utils/config";

export default {
  data () {
    return {};
  },
  created () {
    // 在e+环境中且未登录，去获取code联登
    const query = this.$route.query;
    const fromEplusAuth = !Object.keys(query)?.length; // 控制台无查询参数

    // 前往移动端
    if (query?.platformType == 1 && query?.code) {
      window.location.replace(
        `${process.env.VUE_APP_AUTHAPI_MOBI}/m2/home/index?code=${query.code}`
      );
      return;
    }

    // 从e+工作台进入
    if (this.isInEplusEnv() && fromEplusAuth) {
      this.gotoHomePage();
      return;
    }

    // 从大悦城重定向页面进入
    if (Object.keys(query)?.length) {
      this.getAuthIndex();
    }
  },
  methods: {
    gotoHomePage () {
      location.href = config.local
    },
    isInEplusEnv () {
      return (
        /wxworklocal/i.test(navigator.userAgent) &&
        window.location.host.includes("grandjoy")
      );
    },
    getAuthIndex () {
      const query = this.$route.query;
      GetAuthIndex(query).then((res) => {
        if (res.m === 1 && res.d) {
          if (query.callbackUrl) {
            const callbackUrl = decodeURIComponent(query.callbackUrl);
            location.replace(callbackUrl);
          } else if (query.redirectUrl && query.redirectUrl !== "/") {
            this.$router.push({
              path: query.redirectUrl,
            });
          } else {
            this.gotoHomePage();
          }
        } else {
          window.location.href = `${config.local}a/commpage/abnormal?msg=${res.e}&nobtn=1`;
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-box {
  background-color: #fff;
  margin: 10px;
  padding-bottom: 10px;
  min-height: 100vh;
}

.auth-index {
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
