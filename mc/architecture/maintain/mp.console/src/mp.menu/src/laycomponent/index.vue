<template>
  <div :class="classObj" class="c-app-wrapper">
    <sidebar
      class="c-sidebar-container"
      :menuidentify="menuidentify"
      :isGo="isGo"
      :homeUrl="homeUrl"
      :logoText="logoText"
      :key="key"
    />
    <div :class="{ 'c-fixed-header': fixedHeader }">
      <div class="left-con">
        <a
          :href="href_home"
          class="sidebar-logo-link mg-l-20"
          v-if="!sidebar.isShowToggle"
        >
          <img
            :src="formatImgUrl(sysInfo.nameIcon)"
            v-if="sysInfo.nameIcon"
            class="nameicon"
          />
          <span v-else>{{ sysInfo.sysName || logoText }}</span>
        </a>
        <span @click="menuHandle" class="menu-svg mg-l-15">
          <template v-if="sidebar.isShowToggle">
            <svg-icon icon-class="toggleleft" v-if="sidebar.opened"></svg-icon>
            <svg-icon icon-class="toggleright" v-else></svg-icon>
          </template>
        </span>
        <span class="mallname mg-l-15">{{
          mallName || mallInfo.MallName || mallInfo.mallName || mallInfo.name
        }}</span>
      </div>
      <navbar :mallName="mallName" :isShowHelp="isShowHelp" />
    </div>
    <div class="c-main-container">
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
import request from '../utils/request'
import { _getCookieVal, _setCookie, timeFn, clearCookie } from '../utils/common'
import { formatImgUrl } from '../../../utils/index'
export default defineComponent({
  name: 'Layout',
  props: {
    fixedHeader: {
      type: Boolean,
      default: true,
    },
    menuidentify: {
      type: String,
      default: '/a/console/pedestal/',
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
  },
  setup(props) {
    const store = useStore()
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
      const url = isNet.value
        ? '/api/auth/Frame/Basic/GetAuthConfig'
        : '/api/pmsn/frame/authConfig/current'
      request({
        url,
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
      store.dispatch('app/toggleSideBar')
    }

    onMounted(() => {
      if (isAuthConfig.value) {
        getAuthConfig()
      }
    })

    const key = computed(() => route.path)
    const classObj = computed(() => ({
      hideSidebar: !store.getters.sidebar.opened,
      openSidebar: store.getters.sidebar.opened,
      noOneMenu: store.getters.sysInfo.sysMenuType != '2',
    }))
    const sidebar = computed(() => store.getters.sidebar)
    const mallInfo = computed(() => store.getters.mallInfo)
    const sysInfo = computed(() => store.getters.sysInfo)
    const href_home = process.env.VUE_APP_LOCAL
    return {
      menuHandle,
      formatImgUrl,
      key,
      classObj,
      sidebar,
      mallInfo,
      sysInfo,
      href_home,
    }
  },
})
</script>

<style lang="scss">
@import '../styles/index.scss';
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
</style>
