<template>
  <div :class="classObj" class="app-wrapper">
    <sidebar class="sidebar-container" :menuidentify="menuidentify" :isGo="isGo" :logoText="logoText" :key="key" />
    <div class="main-container">
      <div :class="{ 'fixed-header': fixedHeader }">
        <span @click="menuHandle" class="sidebar-menu-svg">
          <svg-icon icon-class="toggleleft" v-if="sidebar.opened"></svg-icon>
          <svg-icon icon-class="toggleright" v-else></svg-icon>
        </span>
        <navbar :mallName="mallName" :isShowHelp="isShowHelp" />
      </div>
      <slot />
    </div>
  </div>
</template>

<script>
import { defineComponent, computed, ref, toRefs, onMounted, nextTick, watch } from 'vue'
import { useStore } from 'vuex'
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { Navbar, Sidebar } from './components'

import request from '../utils/request'
import { _getCookieVal, _setCookie, timeFn, clearCookie } from '../utils/common'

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

export default defineComponent({
  name: 'Layout',
  props: {
    fixedHeader: {
      type: Boolean,
      default: true,
    },
    menuidentify: {
      type: String,
      default: '/a/fun/',
    },
    isGo: {
      type: Array,
      default: () => ['首页'],
    },
    logoText: {
      type: String,
      default: '运营平台',
    },
    mallName: {
      type: String,
      default: '',
    },
    isNet: {
      type: Boolean,
      default: false,
    },
    isAuthConfig: {
      type: Boolean,
      default: true,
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
  setup(props) {
    const store = useStore()
    const route = useRoute()
    const { fixedHeader, menuidentify, isGo, logoText, mallName, isAuthConfig, isNet, isShowHelp } = toRefs(props)

    let logoutMinute = ref(0)

    const _settimeFF = () => {
      document.onmousemove = function () {
        let mvalue = timeFn(_getCookieVal())
        if (mvalue > 5) {
          _setCookie('_Leisure', new Date().toUTCString())
        }
      }
      let interCount = setInterval(() => {
        let lvalue = timeFn(_getCookieVal())
        let lmvalue = parseInt(String(logoutMinute.value))
        if (lvalue >= lmvalue * 60) {
          clearInterval(interCount)
          clearCookie(() => {
            ElMessageBox({
              title: '提示',
              message: `你已超过${logoutMinute.value}分钟未做任何操作，请重新登录`,
              callback: () => {
                location.reload()
              },
            })
          })
        }
      }, 1000)
    }
    const getAuthConfig = () => {
      const url = isNet.value ? '/api/auth/Frame/Basic/GetAuthConfig' : '/api/pmsn/frame/authConfig/current'
      request({
        url,
        method: 'GET',
      }).then((res) => {
        const { autoLogout, autoLogoutMinute } = res.d || {}
        if (autoLogout) {
          logoutMinute.value = autoLogoutMinute
          _settimeFF()
          _setCookie('_Leisure', new Date().toUTCString())
        }
      })
    }

    const menuHandle = () => {
      store.dispatch('app/toggleSideBar')
    }

    const mallInfo = store.getters.mallInfo
    const userInfo = store.getters.userInfo

    onMounted(() => {
      setUserlySDK()
      nextTick(() => {
        InitUserly({
          mallId: mallInfo.id,
          visitorId: userInfo.ID,
          userName: userInfo.Name,
          userType: userInfo.IdentityType,
          mallName: mallInfo.name
        })
      })
      if (isAuthConfig.value) {
        getAuthConfig()
      }
    })

    watch(
      () => route.path,
      (val) => {
        InitUserly({
          mallId: mallInfo.id,
          visitorId: userInfo.ID,
          userName: userInfo.Name,
          userType: userInfo.IdentityType,
          mallName: mallInfo.name,
          refresh: true
        })
      }
    )

    const key = computed(() => route.path)
    const classObj = computed(() => ({
      hideSidebar: !store.getters.sidebar.opened,
      openSidebar: store.getters.sidebar.opened,
      noOneMenu: store.getters.appId != 5,
    }))
    const sidebar = computed(() => store.getters.sidebar)
    return { fixedHeader, menuidentify, isGo, logoText, mallName, isShowHelp, menuHandle, key, classObj, sidebar }
  },
})
</script>

<style lang="scss">
@import '../styles/index.scss';
.lockbody {
  overflow: hidden;
}
.sidebar-menu-svg {
  font-size: 20px;
  color: #606266;
  float: left;
  position: relative;
  z-index: 2;
  left: 20px;
  height: 60px;
  line-height: 60px;
}
</style>
