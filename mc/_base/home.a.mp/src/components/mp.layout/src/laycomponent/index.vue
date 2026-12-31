<template>
  <div :class="classObj" class="app-wrapper">
    <sidebar
      class="sidebar-container"
      :menuidentify="menuidentify"
      :isGo="isGo"
      :homeUrl="homeUrl"
      :logoText="logoText"
    />
    <div class="main-container">
      <div :class="{ 'fixed-header': fixedHeader }">
        <div class="left-con">
          <a
            :href="href_home"
            class="sidebar-logo-link mg-l-20"
            v-if="!sidebar.isShowToggle"
            >{{ logoText }}</a
          >
          <span @click="menuHandle" class="menu-svg mg-l-15">
            <template v-if="sidebar.isShowToggle">
              <svg-icon
                icon-class="toggleleft"
                v-if="sidebar.opened"
              ></svg-icon>
              <svg-icon icon-class="toggleright" v-else></svg-icon>
            </template>
          </span>
          <span class="mallname mg-l-15">{{
            mallName || mallInfo.MallName || mallInfo.name
          }}</span>
        </div>
        <navbar :mallName="mallName" :isShowHelp="isShowHelp" />
      </div>
      <slot />
    </div>
  </div>
</template>

<script>
import { Navbar, Sidebar } from "./components";
import { mapGetters } from "vuex";
import request from "../utils/request.js";
import {
  _getCookieVal,
  _setCookie,
  timeFn,
  clearCookie,
} from "../utils/common.js";
export default {
  name: "Layout",
  props: {
    fixedHeader: {
      type: Boolean,
      default: true,
    },
    menuidentify: {
      type: String,
      default: "",
    },
    isGo: {
      type: Array,
      default: () => ["首页"],
    },
    logoText: {
      type: String,
      default: "运营平台",
    },
    mallName: {
      type: String,
      default: "",
    },
    isNet: {
      type: Boolean,
      default: true,
    },
    isAuthConfig: {
      type: Boolean,
      default: true,
    },
    homeUrl: {
      type: String,
      default: "/a/home/mall/index",
    },
    isShowHelp: {
      type: Boolean,
      default: true,
    },
    isShowAvatar: {
      type: Boolean,
      default: true,
    },
  },
  components: {
    Navbar,
    Sidebar,
  },
  data() {
    return { 
      autoLogoutMinute: 0,
    };
  },
  computed: {
    ...mapGetters(["sidebar", "appId", "mallInfo", "userInfo"]),
    href_home() {
      let env = this.$store.getters.env;
      return env == "test" ? "//mp-t.mallcoo.cn" : "//mp.mallcoo.cn";
    },
    classObj() {
      return {
        hideSidebar: !this.sidebar.opened,
        openSidebar: this.sidebar.opened,
        noOneMenu: this.appId != 5,
      };
    },
  },
  mounted() {
    if (this.isAuthConfig) {
      this.getAuthConfig();
    }
  },
  methods: {
    menuHandle() {
      this.$store.dispatch("app/toggleSideBar");
    },
    getAuthConfig() {
      let { isNet } = this,
        url = isNet
          ? "/api/auth/Frame/Basic/GetAuthConfig"
          : "/api/pmsn/frame/authConfig/current";

      request({
        url,
        method: "GET",
      }).then((res) => {
        const { autoLogout, autoLogoutMinute } = res.d || {};
        if (autoLogout) {
          this.autoLogoutMinute = autoLogoutMinute;
          this._settimeFF(autoLogoutMinute);
          _setCookie("_Leisure", new Date().toUTCString());
        }
      });
    },
    _settimeFF() {
      let { autoLogoutMinute } = this;
      document.onmousemove = function () {
        if (timeFn(_getCookieVal("_Leisure")) > 5) {
          _setCookie("_Leisure", new Date().toUTCString());
        }
      };
      var interCount = setInterval(() => {
        if (
          timeFn(_getCookieVal("_Leisure")) >=
          parseInt(autoLogoutMinute) * 60
        ) {
          clearInterval(interCount);
          clearCookie(() => {
            this.$msgbox({
              title: "提示",
              message: `你已超过${autoLogoutMinute}分钟未做任何操作，请重新登录`,
              callback: () => {
                location.reload();
              },
            });
          });
        }
      }, 1000);
    },
  },
};
</script>

<style lang="scss" scoped>
@import "../styles/mixin.scss";
@import "../styles/variables.scss";
.lockbody {
  overflow: hidden;
}
.menu-svg {
  font-size: 20px;
  color: #606266;
  position: relative;
  z-index: 2;
  height: 60px;
  line-height: 60px;
  cursor: pointer;
}
.app-wrapper {
  @include clearfix;
  position: relative;
  height: 100%;
  width: 100%;
  &.mobile.openSidebar {
    position: fixed;
    top: 0;
  }
}
.drawer-bg {
  background: #000;
  opacity: 0.3;
  width: 100%;
  top: 0;
  height: 100%;
  position: absolute;
  z-index: 999;
}

.fixed-header {
  display: flex;
  justify-content: space-between;
  position: fixed;
  top: 0;
  right: 0;
  z-index: 1000;
  width: calc(100% - 240px);
  transition: width 0.28s;
  background: #fff;
  box-shadow: 4px 1px 4px rgba(0, 21, 41, 0.1);
  .left-con {
    display: flex;
    align-items: center;
    height: 100%;
    min-width: 500px;
    max-width: 500px;
    .mallname {
      font-size: 16px;
      color: #444;
    }
  }
  & .sidebar-logo-link {
    font-family: PangMenZhengDao;
    height: 100%;
    color: #409eff;
    font-size: 28px;
  }
}

.hideSidebar .fixed-header {
  width: calc(100% - 90px);
}

.mobile .fixed-header {
  width: 100%;
}
</style>
