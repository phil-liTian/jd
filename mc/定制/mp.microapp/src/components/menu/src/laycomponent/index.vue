<template>
  <div :class="classObj" class="c-app-wrapper">
    <sidebar
      v-if="routeName !== 'workbenchlist' && !isMpIframe && !sidebar.hideLayoutByChild"
      class="micro-app-menu c-sidebar-container"
      :menuidentify="menuidentify"
      :isGo="isGo"
      :homeUrl="homeUrl"
      :logoText="logoText"
      :key="key"
    />
    <div class="micro-app-menu" :class="{ 'c-fixed-header': fixedHeader }" v-if="sidebar.header">
      <div
        v-if="routeName == 'workbenchlist'"
        class="menu-logo"
        style="
          width: 180px;
          background: #151b33;
          display: flex;
          align-items: center;
          justify-content: center;
          cursor: pointer;
        "
      >
        <img
          src="@/components/menu/src/assets/logo.png"
          class="nameicon"
          style="width: 140px"
          @click="toWorkbench"
        />
      </div>
      <div class="left-con" v-if="routeName !== 'workbenchlist'">
        <Malls />
      </div>
      <navbar :mallName="mallName" :isShowHelp="isShowHelp" />
    </div>
    <div class="c-main-container" :class="{ mpiframe: isMpIframe }">
      <slot />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, computed, ref, toRefs, onMounted } from 'vue'
import { useStore } from 'vuex'
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { Navbar, Sidebar } from './components'
import request_auth from '@/utils/request_auth'
import { _getCookieVal, _setCookie, timeFn, clearCookie } from '../utils/common'
import { formatImgUrl } from '../utils/index'
import Malls from './components/malls.vue'
import config from '@/utils/config'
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
  },
  components: {
    Navbar,
    Sidebar,
    Malls,
  },
  setup(props) {
    const store = useStore()
    const route = useRoute()
    const { isAuthConfig, isNet } = toRefs(props)
    const isMpIframe = route.query.mpiframe == 'true'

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
      const url = isNet.value
        ? '/api/auth/Frame/Basic/GetAuthConfig'
        : '/api/pmsn/frame/authConfig/current'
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

    onMounted(() => {
      if (isAuthConfig.value) {
        getAuthConfig()
      }
    })

    const key = computed(() => route.path)
    const classObj = computed(() => ({
      hideSidebar:
        !store.getters.sidebar.opened ||
        store.getters.sidebar.hideLayoutByChild ||
        ['workbench', 'workbenchlist', 'transferpage'].includes(route.name),
      openSidebar: store.getters.sidebar.opened,
      noOneMenu: store.getters.sysInfo.sysMenuType != '2',
      noHeader: !store.getters.sidebar.header,
      isHomePage: ['workbench', 'workbenchlist', 'transferpage'].includes(route.name),
    }))
    const sidebar = computed(() => store.getters.sidebar)
    const mallInfo = computed(() => store.getters.mallInfo)
    const sysInfo = computed(() => store.getters.sysInfo)
    const href_home = config.local

    const toWorkbench = () => {
      location.href = `${config.local}a/console/org/workbench`
    }

    return {
      formatImgUrl,
      key,
      classObj,
      sidebar,
      mallInfo,
      sysInfo,
      href_home,
      routeName: route.name,
      toWorkbench,
      isMpIframe,
    }
  },
})
</script>

<style lang="scss">
@import '../styles/index.scss';
[data-theme='dark'][data-pagetype='dashboard'] .menu-svg {
  i {
    color: rgb(221, 221, 221);
  }
}

.menu-svg {
  font-size: 18px;
  position: relative;
  z-index: 2;
  height: 50px;
  line-height: 50px;
  cursor: pointer;
  &.flex_icons {
    display: flex;
    flex-direction: column;
    justify-content: center;
  }
  .ec-icon {
    color: #151b33;
  }
}
.c-app-wrapper {
  @include clearfix;
  position: relative;
  height: 100%;
  width: 100%;
  padding-top: 50px;
  box-sizing: border-box;
  &.mobile.openSidebar {
    position: fixed;
    top: 0;
  }
  &.noHeader {
    padding-top: 0px !important;
  }
  .c-main-container.mpiframe {
    margin-left: 0 !important;
  }
}
</style>
