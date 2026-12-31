<template>
  <div class="dingtalk-auth">
    <div v-if="loading" class="status">
      <i class="el-icon-loading"></i>
      <p v-if="statusText">{{ statusText }}</p>
    </div>
    <div v-else-if="browserOpened" class="status success">
      <i class="el-icon-success"></i>
      <p>已打开浏览器</p>
    </div>
    <div v-else-if="error" class="status error">
      <i class="el-icon-warning"></i>
      <p>{{ error }}</p>
      <el-button type="primary" size="small" @click="retry">重试</el-button>
    </div>
    <div v-else class="status success">
      <i class="el-icon-success"></i>
      <p>登录成功</p>
    </div>
  </div>
</template>

<script>
import * as dd from "dingtalk-jsapi";

const CLIENT_ID = "dingfju0pcpjcuxyof6y";
// const CLIENT_ID = "dingmgp5avtahxwiplxf";

export default {
  name: "SimpleDingTalkAuth",
  data() {
    return {
      loading: true,
      error: null,
      statusText: "",
      browserOpened: false,
    };
  },
  mounted() {
    // 延迟执行，确保页面完全加载
    this.$nextTick(() => {
      this.login();
    });
  },
  methods: {
    // 是否在钉钉客户端内（钉钉 webview 的 UA 一定包含 DingTalk）
    isDingTalkEnv() {
      return /DingTalk/i.test(navigator.userAgent);
    },

    async login() {
      if (this.isDingTalkEnv()) {
        await this.loginInDingTalk();
      } else {
        await this.loginInExternalBrowser();
      }
    },

    // 阶段一：钉钉 webview 内，拿 code 后用 openLink 打开外部浏览器
    async loginInDingTalk() {
      try {
        const corpId = new URLSearchParams(window.location.search).get(
          "corpid",
        );
        if (!corpId) {
          this.fail("缺少企业ID(corpId)");
          return;
        }

        // 等待钉钉 jsapi 就绪 - 添加 try-catch 避免初始化报错
        await new Promise((resolve, reject) => {
          try {
            dd.ready(() => resolve());
            dd.error((err) => {
              console.error("钉钉初始化失败:", err);
              reject(new Error("钉钉初始化失败，请确保在钉钉环境中打开"));
            });
          } catch (e) {
            console.error("钉钉API异常:", e);
            reject(new Error("钉钉API初始化异常，请确保在钉钉环境中打开"));
          }
        });

        // 获取授权码
        const code = await new Promise((resolve, reject) => {
          dd.requestAuthCode({
            corpId: corpId,
            clientId: CLIENT_ID,
            onSuccess: (res) => resolve(res.code),
            onFail: () => reject(new Error("获取授权码失败")),
          });
        });

        // 用当前页 URL + code 打开外部浏览器（corpId 已在 URL 中，自动保留）
        const openUrl = this.appendCodeToUrl(window.location.href, code);
        dd.openLink({
          url: openUrl,
          success: () => {
            // 打开外部浏览器成功后，关闭当前钉钉 webview 页面
            try {
              dd.biz.navigation.close();
            } catch (e) {
              // 关闭失败时，退回显示"已打开浏览器"状态
              this.loading = false;
              this.browserOpened = true;
            }
          },
          fail: () => {
            this.fail("打开外部浏览器失败");
          },
          complete: () => {},
        });
      } catch (error) {
        this.fail(error.message);
      }
    },

    // 阶段二：外部浏览器，从 URL 取 code+corpId 跳后端登录接口
    loginInExternalBrowser() {
      const urlParams = new URLSearchParams(window.location.search);
      const code = urlParams.get("code");
      const corpId = urlParams.get("corpid");
      // 透传过来的跳转地址，URLSearchParams 会自动解码
      const redirectUrl = urlParams.get("redirectUrl");

      if (!code) {
        this.fail("缺少授权码(code)");
        return;
      }
      if (!corpId) {
        this.fail("缺少企业ID(corpId)");
        return;
      }

      // code/corpId 必填；redirectUrl 可选，有则编码后带上，没有就不传
      let apiUrl = `/api/passport/app/authcheck/senghuodingding?code=${encodeURIComponent(
        code,
      )}&corpId=${encodeURIComponent(corpId)}`;
      if (redirectUrl) {
        apiUrl += `&redirectUrl=${encodeURIComponent(redirectUrl)}`;
      }
      console.log("调用后端接口:", apiUrl);
      window.location.href = apiUrl;
    },

    // 在当前 URL 上追加 code 参数（保留原有 query，重复则覆盖）
    appendCodeToUrl(href, code) {
      const url = new URL(href);
      url.searchParams.set("code", code);
      return url.toString();
    },

    fail(message) {
      this.error = message;
      this.loading = false;
    },

    retry() {
      this.loading = true;
      this.error = null;
      // 延迟重试，避免重复快速点击
      setTimeout(() => {
        this.login();
      }, 500);
    },
  },
};
</script>

<style scoped>
.dingtalk-auth {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: #f5f5f5;
}
.status {
  text-align: center;
  padding: 40px;
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
}
.status i {
  font-size: 48px;
  margin-bottom: 16px;
}
.status p {
  margin: 16px 0;
  color: #333;
}
.error i {
  color: #f56c6c;
}
.success i {
  color: #67c23a;
}
</style>
