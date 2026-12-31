<template>
  <div :class="classObj" class="c-app-wrapper">
    <sidebar
      class="micro-app-menu c-sidebar-container"
      :menuidentify="menuidentify"
      :propOptions="propOptions"
      :isGo="isGo"
      :homeUrl="homeUrl"
      :logoText="logoText"
      :key="key"
    />
    <div class="micro-app-menu" :class="{ 'c-fixed-header': fixedHeader }" v-if="sidebar.header">
      <div class="left-con">
        <span @click="menuHandle" class="menu-svg flex_icons">
          <i v-if="sidebar.opened" class="iconfont icontoggle-left"></i>
          <i v-else class="iconfont icontoggle-right"></i>
        </span>
        <Malls />
      </div>
      <!-- <navbar :mallName="mallName" :isShowHelp="isShowHelp" /> -->
      <headRight />
    </div>
    <div class="c-main-container">
      <slot />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, computed, ref, toRefs, onMounted } from 'vue'
import storeApp from '@/stores/app'
const appStore = storeApp()
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { Navbar, Sidebar } from './components'
import request_auth from '@/utils/request_auth'
import { _getCookieVal, _setCookie, timeFn, clearCookie } from '../utils/common'
import { formatImgUrl } from '../utils/index'
import Malls from './components/malls.vue'
import headRight from '@/components/Header/headRight.vue'
export default defineComponent({
  name: 'Layout',
  props: {
    fixedHeader: {
      type: Boolean,
      default: true,
    },
    menuidentify: {
      type: String,
      default: '/a/console/',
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
    propOptions: {
      type: Object,
      default: {},
    },
  },
  components: {
    Navbar,
    Sidebar,
    Malls,
    headRight,
  },
  setup(props) {
    const route = useRoute()
    const { isAuthConfig, isNet } = toRefs(props)

    let logoutMinute = ref(0)

    const _settimeFF = () => {
      document.onmousemove = function () {
        let mvalue: any = timeFn(_getCookieVal())
        if (mvalue > 5) {
          _setCookie('_Leisure', new Date().toUTCString())
        }
      }
      let interCount = setInterval(() => {
        let lvalue: any = timeFn(_getCookieVal())
        let lmvalue: number = parseInt(String(logoutMinute.value))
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
      request_auth({
        url: url,
        method: 'GET',
      }).then((res: any) => {
        const { autoLogout, autoLogoutMinute } = res.d || {}
        if (autoLogout) {
          logoutMinute.value = autoLogoutMinute
          _settimeFF()
          _setCookie('_Leisure', new Date().toUTCString())
        }
      })
    }

    const menuHandle = () => {
      appStore.toggleSideBar()
    }
    onMounted(() => {
      if (isAuthConfig.value) {
        getAuthConfig()
      }
    })

    const key = computed(() => route.path)
    const classObj = computed(() => ({
      hideSidebar: !appStore.sidebar.opened,
      openSidebar: appStore.sidebar.opened,
      noOneMenu: appStore.sysInfo.sysMenuType != '2',
      noHeader: !appStore.sidebar.header,
    }))
    const sidebar = computed(() => appStore.sidebar)
    const mallInfo = computed(() => appStore.mallInfo)
    const sysInfo = computed(() => appStore.sysInfo)
    const href_home = import.meta.env.VITE_APP_LOCAL
    return {
      formatImgUrl,
      key,
      classObj,
      sidebar,
      mallInfo,
      sysInfo,
      href_home,
      menuHandle,
    }
  },
})
</script>

<style lang="scss">
@import '../styles/index.scss';

.menu-svg {
  font-size: 16px;
  position: relative;
  z-index: 2;
  height: 50px;
  line-height: 50px;
  cursor: pointer;
  margin-left: 10px;
  &.flex_icons {
    display: flex;
    flex-direction: column;
    justify-content: center;
  }
  .el-icon {
    color: #9aa0ba;
  }
}
.c-app-wrapper {
  @include clearfix;
  position: relative;
  height: 100%;
  width: 100%;
  padding-top: 70px;
  box-sizing: border-box;
  &.mobile.openSidebar {
    position: fixed;
    top: 0;
  }
  &.noHeader {
    padding-top: 0px !important;
  }
}
</style>
