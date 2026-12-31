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
function setUserlySDK() {
  (function (e, t, n) { var l = "userly-client-init"; if (null === t.getElementById(l)) { var a = t.getElementsByTagName(n)[0], i = t.createElement(n); i.async = 1, i.defer = 1, i.src = "//app.userly.cn/assets/InitializationSDK.bundle.js?t=".concat((new Date).getTime()), i.id = l, i.onload = function () { if (null != e && e.userlyAPI) { e.userlyAPILoaded = !0; var n = null; t.createEvent ? (n = t.createEvent("Event")).initEvent("Userly.UserClient.onLoad", !0, !0) : t.createEventObject && ((n = t.createEventObject()).eventType = eventName), t.dispatchEvent && n ? t.dispatchEvent(n) : t.fireEvent && n && t.fireEvent("Userly.UserClient.onLoad", n) } else { var l, a; null == e || null === (l = e.console) || void 0 === l || null === (a = l.log) || void 0 === a || a.call(l, "Userly SDK Fail to load") } }, a.parentNode.insertBefore(i, a) } })(window, document, "script");
}
function setUserlyHandle(prop) {
  (function (i) {
    if (i !== null && i !== void 0 && i.userlyAPIInited) { return } if (i !== null && i !== void 0 && i.userlyAPILoaded) { n() } else if (i !== null && i !== void 0 && i.addEventListener) { i.addEventListener("Userly.UserClient.onLoad", n) } function n() {
      var n; if (i !== null && i !== void 0 && (n = i.userlyAPI) !== null && n !== void 0 && n.init) {
        i.
          userlyAPI.init(prop); i.userlyAPIInited = true;
      }
    }
  })(window);
}
function InitUserly({ mallId, visitorId, userName, userType, mallName, refresh }) {
  let init = (endTime) => {
    const usertypeobj = {
      1: "内部用户",
      2: "单商场用户",
      3: "单商户用户",
      4: "多商场用户",
      5: "连锁商户用户",
      6: "运营用户",
      7: "供应商",
      8: "集团用户"
    }
    userType = userType ? usertypeobj[userType] : ''
    let wbEndTime = endTime || ''
    let wbStatus = ''
    if (endTime) {
      var diff = ((new Date(endTime).getTime() - Date.now()) / 1000) / (24 * 3600)
      if (diff < 0) {
        wbStatus = '已到期'
      } else if (diff > 15) {
        wbStatus = '未到期'
      } else {
        wbStatus = '即将到期'
      }
    }
    let prop = {
      accountId: '1579454873914953730',
      token: '+Hm/miDbwNl+vwxuYJwPVA==',
      visitorId, // 用户id
      userType, // 用户类型
      mallName, // 商场名称
      mallId, // 商场id
      userName, // 用户名
      wbEndTime, // 维保到期时间
      wbStatus, // 维保到期状态
    }
    if(refresh) {
      userlyAPI.refresh(prop)
      return
    }
    setUserlyHandle(prop)
  }
  let post = (option) => {
    let param = option.data
    let xhr = new XMLHttpRequest()
    xhr.open('post', option.url, option.async)
    xhr.withCredentials = true
    xhr.setRequestHeader("content-type", "application/json;charset=utf-8")
    xhr.onreadystatechange = function () {
      if (xhr.readyState == 4 && xhr.status == 200) {
        let res = JSON.parse(xhr.responseText)
        option.success(res)
      } else {
        option.error()
      }
    }
    xhr.send(param)
  }
  if (mallId) {
    let data = { mallId: mallId };
    const _origin = location.origin
    const hostapi = _origin.includes('mp-t') ? 'https://mp-t.mallcoo.cn/' : (_origin.includes('mp-p') ? 'https://mp-p.mallcoo.cn/' : 'https://mp.mallcoo.cn/')
    post({
      url: hostapi + 'api/pms/maint/getMallMaintInfo',
      crossDomain: true,
      data: JSON.stringify(data),
      success: function (res) {
        if (res.m == 1 && res.d) {
          let wbEndTime = res.d?.data?.endTime || ''
          init(wbEndTime)
        } else {
          init()
        }
      },
      error: function () {
        init()
      }
    });
  } else {
    init()
  }
}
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
  // watch: {
  //   $route: {
  //     handler(val) {
  //       InitUserly({
  //         mallId: this.mallInfo.id || this.mallInfo.MallID,
  //         visitorId: this.userInfo.ID,
  //         userName: this.userInfo.Name,
  //         userType: this.userInfo.IdentityType,
  //         mallName: this.mallInfo.name || this.mallInfo.MallName,
  //         refresh: true
  //       })
  //     },
  //     deep: true
  //   },
  // },
  mounted() {
    // setUserlySDK()
    // this.$nextTick(() => {
    //   InitUserly({
    //     mallId: this.mallInfo.id || this.mallInfo.MallID,
    //     visitorId: this.userInfo.ID,
    //     userName: this.userInfo.Name,
    //     userType: this.userInfo.IdentityType,
    //     mallName: this.mallInfo.name || this.mallInfo.MallName,
    //   })
    // })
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
  z-index: 9;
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
