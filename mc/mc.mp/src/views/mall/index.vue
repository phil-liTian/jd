<template>
  <div class="app-homecontainer">
    <!-- <el-row :gutter="24">
      <el-col :span="18"> -->
    <div class="app-homeleft" v-show="!showAllAi">
      <div v-if="showCaptchaNotice">
        <el-alert
          class="weakalert"
          title="重要公告：为防止异常用户使用小程序，「手机号快捷登录」和「平台授权登录」已上线新版图形验证码验证，请尽快开启使用。"
          type="warning"
          show-icon
        >
          <a :href="captchaSettingUrl" class="box-more">立即体验</a>
        </el-alert>
      </div>
      <div v-if="hasWeakAccount">
        <el-alert
          class="weakalert"
          title="重要公告：当前项目部分账号密码安全等级较低，存在泄露的风险，请尽快修改密码。"
          type="warning"
          show-icon
        >
          <a
            href="https://docs.mallcoo.cn/support/Doc/Detail/3/1187"
            target="_blank"
            class="box-more"
            >查看详细说明</a
          >
        </el-alert>
      </div>
      <div class="app-box">
        <div class="app-box">
          <div class="app-box-title">
            <span class="box-titleleft">数据总览</span>
            <div>
              <span class="box-titleright">数据更新时间：{{ updateTime }} 00:00:00</span>
              <a :href="url" target="_blank" class="box-more">更多数据</a>
            </div>
          </div>
          <div class="app-box-con app-sumary-con">
            <Sumary :mallid="mallid"></Sumary>
          </div>
        </div>
        <Anysic :mallid="mallid" :key="anysicKey"></Anysic>
      </div>
    </div>
    <!-- </el-col> -->
    <!-- <el-col :span="6"> -->
    <div class="app-homeright" v-show="!showAllAi">
      <ShopService :mallid="mallid"></ShopService>
      <Agent :mallid="mallid"></Agent>
      <Notice :mallid="mallid"></Notice>
    </div>
    <div
      class="app-ai"
      id="app-ai-body"
      v-if="mallid != 11391 && showAiIframe"
      :style="{ width: showAllAi ? '100%' : '380px' }"
    >
      <div id="nav_autoboots_body">
        <iframe :src="aichatUrl" frameborder="0"></iframe>
      </div>
    </div>
    <img
      v-if="mallid != 11391 && !showAiIframe"
      class="app-ai-float-btn"
      src="https://i1.mallcoo.cn/sp_mall/8742u0f4-6c95-4d20-910e-1e4360b6b262.png"
      @click="showAiIframe = true"
      alt="ai"
    />
    <!-- </el-col>
    </el-row> -->
    <guide ref="guide"></guide>
  </div>
</template>

<script>
import "@/styles/home.scss";
import Sumary from "@/components/home/Sumary.vue";
import Anysic from "@/components/home/Anysic.vue";
import ShopService from "@/components/home/ShopService.vue";
import Agent from "@/components/home/Agent.vue";
import Notice from "@/components/home/Notice.vue";
import { hasWeakAccount, postMallGetMallIsBuyBI } from "@/api/home/";
import { previewImages } from "hevue-img-preview/v2";
import guide from "../../components/mp.layout/src/laycomponent/components/guide.vue";
export default {
  components: {
    Sumary,
    Anysic,
    ShopService,
    Agent,
    Notice,
    guide
  },
  name: "App",
  data() {
    // 取 cookie 中的 mxgStatus（与 Navbar 中猫小哥气泡状态共用同一 cookie）
    // "block" 表示打开 AI iframe，"none" 表示关闭；未设置则默认打开
    const match = document.cookie.match(/(?:^|; )mxgStatus=([^;]*)/);
    const mxgStatus = match ? decodeURIComponent(match[1]) : null;
    return {
      updateTime: "",
      url: "",
      mallid: "",
      showCaptchaNotice: false,
      hasWeakAccount: false,
      showAllAi: false,
      showAiIframe: mxgStatus === null ? !true : mxgStatus === "block",
      isBuyBI: false,
      aichatUrl: "",
      anysicKey: 0
    };
  },
  watch: {
    showAiIframe(val) {
      // 持久化到 cookie：打开 → "block"，关闭 → "none"，30 天有效，跨子域共享
      this.setCookie("mxgStatus", val ? "block" : "none", 30);
      // showAiIframe 变化会导致左侧区域宽度变化，
      // Anysic 内部 echarts canvas 宽度固定，需要通过更新 key 强制组件重新渲染以重绘 canvas
      this.$nextTick(() => {
        this.anysicKey++;
      });
    }
  },
  async created() {
    this.setUpdateTime();
    this.getUrlParam();
    let hostname = window.location.hostname;
    let protocol = window.location.protocol;
    this.checkCaptchaNotice();
    this.checkHasWeakAccount();
    await this.getMallGetMallIsBuyBI();
    //this.$store.dispatch("app/closeSideBar", { withoutAnimation: false });
    this.url = this.isBuyBI
      ? protocol + "//bi." + hostname + "/biapi/api/mall/redirect/to/dashboard/" + this.mallid
      : protocol + "//bi." + hostname + "/v2/dashboard/me/" + this.mallid;
    this.aichatUrl = `${process.env.VUE_APP_ROOT}a/aichat/index?mallId=${
      this.mallid
    }&v=${Date.now()}&appCode=3&isAll=true`;
  },
  mounted() {
    // 监听 AI_CHAT_TOGGLE 消息
    window.addEventListener("message", event => {
      if (event.data.type === "AI_CHAT_TOGGLE") {
        this.showAllAi = event.data.collapsed;
      } else if (event.data.type === "AI_CHAT_CLOSE") {
        this.showAiIframe = false;
      } else if (event.data.type === "mp-showImage") {
        this.previewImages(event.data.url);
      }
    });

    // 监听窗口尺寸变化（防抖），重新分配宽度后强制 Anysic 重渲染以重绘 canvas
    this._onWindowResize = () => {
      clearTimeout(this._resizeTimer);
      this._resizeTimer = setTimeout(() => {
        this.anysicKey++;
      }, 200);
    };
    window.addEventListener("resize", this._onWindowResize);

    if (this.showAiIframe) {
      this.$refs["guide"].startGuide();
    }
  },
  beforeDestroy() {
    if (this._onWindowResize) {
      window.removeEventListener("resize", this._onWindowResize);
    }
    clearTimeout(this._resizeTimer);
  },
  computed: {
    captchaSettingUrl() {
      return (
        process.env.VUE_APP_ROOT +
        "Mall/BasicSetting?mallID=" +
        this.mallid +
        "&groupID=4&locate=IsRegVerifiCode"
      );
    }
  },
  methods: {
    // 设置 Cookie，跨子域共享（.mallcoo.cn），与 Navbar 中实现保持一致
    setCookie(name, value, days) {
      let expires = "";
      if (days) {
        const date = new Date();
        date.setTime(date.getTime() + days * 24 * 60 * 60 * 1000);
        expires = "; expires=" + date.toUTCString();
      }
      document.cookie =
        name + "=" + encodeURIComponent(value) + expires + "; path=/; domain=.mallcoo.cn";
    },
    async getMallGetMallIsBuyBI() {
      const res = await postMallGetMallIsBuyBI({ mallId: this.mallid });
      this.isBuyBI = (res && res.d && res.d.data) || false;
    },
    setUpdateTime() {
      let d = new Date().toLocaleDateString();
      this.updateTime = d;
    },
    getQueryString(name) {
      var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
      var r = window.location.search.substr(1).match(reg); //search,查询？后面的参数，并匹配正则
      if (r != null) return unescape(r[2]);
      return null;
    },
    getUrlParam() {
      this.mallid = this.getQueryString("mallID");
    },
    checkCaptchaNotice() {
      const now = new Date();
      const endDate = new Date("2026-10-08T23:59:59+08:00");
      this.showCaptchaNotice = now <= endDate;
    },
    async checkHasWeakAccount() {
      let res = await hasWeakAccount({ MallID: this.mallid });
      if (res && res.m == 1) {
        this.hasWeakAccount = res.d;
      }
    },
    previewImages(url) {
      if (!url) return;
      previewImages(url);
    }
  }
};
</script>
<style lang="scss">
body {
  line-height: inherit;
  background-color: #f2f6fc;
  min-width: 1380px;
}
.mcontent {
  min-height: auto;
  overflow: visible;
}
.mcontent .mcontent-in {
  padding: 0px !important;
}
.weakalert {
  width: 100%;
  margin-bottom: 10px;
  .el-alert__content {
    display: flex;
    line-height: 18px;
    span {
      display: inline-block;
    }
    p {
      margin-top: 0;
    }
  }
}
</style>
<style lang="scss" scoped>
.app-ai-float-btn {
  position: fixed;
  right: 24px;
  bottom: 24px;
  width: 64px;
  height: 64px;
  cursor: pointer;
  z-index: 9999;
  border-radius: 50%;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  transition: transform 0.2s ease;
  &:hover {
    transform: scale(1.05);
  }
}
.app-ai {
  width: 380px;
  height: calc(100vh - 74px);
  position: sticky;
  top: 64px;
  margin-left: 10px;
  flex-shrink: 0;
}

#nav_autoboots_body {
  height: 100%;
  overflow: hidden;
  // border: 0.5px solid #e4e7ed;
  // box-shadow: 0 3px 6px -4px rgba(0, 0, 0, 0.06), 0 6px 16px 0 rgba(0, 0, 0, 0.05),
  //   0 9px 28px 8px rgba(0, 0, 0, 0.06);
  // border-radius: 16px;
  border: 0.94px solid #e4e7ed;
  border-radius: 7.5px;
  > iframe {
    width: 100%;
    height: 100%;
    border: none;
  }
}
</style>
