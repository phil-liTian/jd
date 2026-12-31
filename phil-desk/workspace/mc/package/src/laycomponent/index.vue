<template>
  <div :class="classObj" class="app-wrapper">
    <sidebar class="sidebar-container" :themeColor="themeColor" :menuidentify="menuidentify" :isGo="isGo"
      :homeUrl="homeUrl" :logoText="logoText" :propOptions="propOptions" />
    <div class="main-container">
      <div :class="{ 'fixed-header': fixedHeader }">
        <div class="left-con">
          <a :href="href_home" class="sidebar-logo-link mg-l-20" v-if="!sidebar.isShowToggle">
            <img :src="formatimg(sysInfo.nameIcon)" v-if="sysInfo.nameIcon" class="nameicon" />
            <span v-else>{{ sysInfo.sysName || logoText }}</span>
          </a>
          <span @click="menuHandle" class="menu-svg mg-l-15">
            <template v-if="sidebar.isShowToggle">
              <svg-icon icon-class="toggleleft" v-if="sidebar.opened"></svg-icon>
              <svg-icon icon-class="toggleright" v-else></svg-icon>
            </template>
          </span>
          <span class="mallname mg-l-15">{{
            mallName || mallInfo.MallName || mallInfo.name
          }}</span>
        </div>
        <navbar :mallName="mallName" :isShowThins="isShowThins" :isShowHelp="isShowHelp" :homeUrl="homeUrl"
          :propOptions="propOptions" />
      </div>
      <slot />
    </div>
  </div>
</template>

<script>
import { Navbar, Sidebar } from './components'
import { mapGetters } from 'vuex'
import $store from '../store/index'
import request from '../utils/request.js'
import { formatImgUrl } from '../utils/index.js'
import { _getCookieVal, _setCookie, timeFn, clearCookie } from '../utils/common.js'
function setUserlySDK () {
  ; (function (e, t, n) {
    var l = 'userly-client-init'
    if (null === t.getElementById(l)) {
      var a = t.getElementsByTagName(n)[0],
        i = t.createElement(n)
        ; (i.async = 1),
          (i.defer = 1),
          (i.src = '//app.userly.cn/assets/InitializationSDK.bundle.js?t='.concat(
            new Date().getTime()
          )),
          (i.id = l),
          (i.onload = function () {
            if (null != e && e.userlyAPI) {
              e.userlyAPILoaded = !0
              var n = null
              t.createEvent
                ? (n = t.createEvent('Event')).initEvent('Userly.UserClient.onLoad', !0, !0)
                : t.createEventObject &&
                ((n = t.createEventObject()).eventType = eventName),
                t.dispatchEvent && n
                  ? t.dispatchEvent(n)
                  : t.fireEvent && n && t.fireEvent('Userly.UserClient.onLoad', n)
            } else {
              var l, a
              null == e ||
                null === (l = e.console) ||
                void 0 === l ||
                null === (a = l.log) ||
                void 0 === a ||
                a.call(l, 'Userly SDK Fail to load')
            }
          }),
          a.parentNode.insertBefore(i, a)
    }
  })(window, document, 'script')
}
function setUserlyHandle (prop) {
  ; (function (i) {
    if (i !== null && i !== void 0 && i.userlyAPIInited) {
      return
    }
    if (i !== null && i !== void 0 && i.userlyAPILoaded) {
      n()
    } else if (i !== null && i !== void 0 && i.addEventListener) {
      i.addEventListener('Userly.UserClient.onLoad', n)
    }
    function n () {
      var n
      if (
        i !== null &&
        i !== void 0 &&
        (n = i.userlyAPI) !== null &&
        n !== void 0 &&
        n.init
      ) {
        i.userlyAPI.init(prop)
        i.userlyAPIInited = true
      }
    }
  })(window)
}
function InitUserly ({
  mallId,
  visitorId,
  userName,
  userType,
  mallName,
  refresh,
  baseUrl,
}) {
  let init = (endTime) => {
    const usertypeobj = {
      1: '内部用户',
      2: '单商场用户',
      3: '单商户用户',
      4: '多商场用户',
      5: '连锁商户用户',
      6: '运营用户',
      7: '供应商',
      8: '集团用户',
    }
    userType = userType ? usertypeobj[userType] : ''
    let wbEndTime = endTime || ''
    let wbStatus = ''
    if (endTime) {
      var diff = (new Date(endTime).getTime() - Date.now()) / 1000 / (24 * 3600)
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
    if (refresh) {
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
    xhr.setRequestHeader('content-type', 'application/json;charset=utf-8')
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
    let data = { mallId: mallId }
    post({
      url: baseUrl + '/api/pms/maint/getMallMaintInfo',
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
      },
    })
  } else {
    init()
  }
}
/*
 * propOptions 参数:
 *
 *  baseUrl : 项目域名 必填 String eg: '//mp-t.mallcoo.cn'
 *  menuApi : 接口域名 必填 String eg: '//mp-t.mallcoo.cn/api'
 *  signoutUrl : 退出登录地址 必填 String eg: '//passport.mp-t.mallcoo.cn/LoginOut'
 *  passwordUrl : 修改密码地址 必填 String eg: '//pmsn.mp-t.mallcoo.cn'
 *  handleUrl : 帮助中心链接 选填 String eg: '//mp-t.mallcoo.cn/a/publicpage/service'
 *  imgPath : 图片地址 选填 String eg: '//i1.mallcoo.cn'
 *
 *
 */

export default {
  name: 'Layout',
  props: {
    fixedHeader: {
      type: Boolean,
      default: true,
    },
    menuidentify: {
      type: String,
      default: '',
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
      default: true,
    },
    isAuthConfig: {
      type: Boolean,
      default: true,
    },
    homeUrl: {
      type: String,
      default: '/a/home/mall/index',
    },
    isShowHelp: {
      type: Boolean,
      default: true,
    },
    isShowAvatar: {
      type: Boolean,
      default: true,
    },
    isShowThins: {
      type: Boolean,
      default: true,
    },
    themeColor: {
      type: String,
      default () {
        if (window.location.href.includes('grandjoy.com')) {
          return 'rgb(229,116,97)'
        } else {
          return '#409eff'
        }
      }
    }
  },
  components: {
    Navbar,
    Sidebar,
  },
  data () {
    return {
      autoLogoutMinute: 0,
    }
  },
  computed: {
    propOptions () {
      return $store.state.app.propOptions
    },
    sidebar () {
      return $store.getters.sidebar
    },
    appId () {
      return $store.getters.appId
    },
    mallInfo () {
      return $store.getters.mallInfo
    },
    sysInfo () {
      return $store.getters.sysInfo
    },
    userInfo () {
      return $store.getters.userInfo
    },

    // ...mapGetters(['sidebar', 'appId', 'mallInfo', 'sysInfo', 'userInfo']),
    href_home () {
      // let env = this.$store.getters.env
      // return env == 'test' ? '//mp-t.mallcoo.cn' : '//mp.mallcoo.cn'
      let env = this.propOptions.baseUrl
      return env
    },
    classObj () {
      return {
        hideSidebar: !this.sidebar.opened,
        openSidebar: this.sidebar.opened,
        noOneMenu: this.sysInfo.sysMenuType != '2',
      }
    },
  },
  // watch: {
  //   $route: {
  //     handler(val) {
  //       InitUserly({
  //         mallId: this.mallInfo.id,
  //         visitorId: this.userInfo.ID,
  //         userName: this.userInfo.Name,
  //         userType: this.userInfo.IdentityType,
  //         mallName: this.mallInfo.name,
  //         refresh: true,
  //         baseUrl: this.propOptions.baseUrl,
  //       })
  //     },
  //     deep: true,
  //   },
  // },
  mounted () {
    // setUserlySDK()
    // this.$nextTick(() => {
    //   InitUserly({
    //     mallId: this.mallInfo.id,
    //     visitorId: this.userInfo.ID,
    //     userName: this.userInfo.Name,
    //     userType: this.userInfo.IdentityType,
    //     mallName: this.mallInfo.name,
    //     baseUrl: this.propOptions.baseUrl,
    //   })
    // })
    console.log($store.state, this.propOptions)
    if (this.isAuthConfig) {
      this.getAuthConfig()
    }
  },
  methods: {
    getMallMaintInfo () {
      let url = '/api/pms/maint/getMallMaintInfo'
      request({
        url,
        method: 'POST',
        data: {
          mallId: this.mallInfo.id,
        },
      }).then((res) => {
        if (res.d && res.d.data) {
          this.userly.wbEndTime = res.d.data.endTime
        }
      })
    },
    formatimg (value) {
      const imgPath = this.propOptions.imgPath
      return formatImgUrl(imgPath, value)
    },
    menuHandle () {
      $store.dispatch('app/toggleSideBar')
    },
    getAuthConfig () {
      let { isNet } = this,
        url = isNet
          ? 'api/auth/Frame/Basic/GetAuthConfig'
          : 'api/pmsn/frame/authConfig/current'

      request({
        url: this.propOptions.baseUrl + url,
        method: 'GET',
      }).then((res) => {
        const { autoLogout, autoLogoutMinute } = res.d || {}
        if (autoLogout) {
          this.autoLogoutMinute = autoLogoutMinute
          this._settimeFF(autoLogoutMinute)
          _setCookie('_Leisure', new Date().toUTCString())
        }
      })
    },
    _settimeFF () {
      let { autoLogoutMinute } = this
      document.onmousemove = function () {
        if (timeFn(_getCookieVal('_Leisure')) > 5) {
          _setCookie('_Leisure', new Date().toUTCString())
        }
      }
      let interCount = setInterval(() => {
        if (timeFn(_getCookieVal('_Leisure')) >= parseInt(autoLogoutMinute) * 60) {
          clearInterval(interCount)
          clearCookie(() => {
            this.$msgbox({
              title: '提示',
              message: `你已超过${autoLogoutMinute}分钟未做任何操作，请重新登录`,
              callback: () => {
                location.reload()
              },
            })
          })
        }
      }, 1000)
    },
  },
}
</script>

<style lang="scss" scoped>
@import '../styles/mixin.scss';
@import '../styles/variables.scss';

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
