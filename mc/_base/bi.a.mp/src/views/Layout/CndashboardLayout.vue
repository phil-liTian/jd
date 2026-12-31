<template>
  <div
    class="cndashboardlayout"
    id="layoutid"
    :class="{ closeLeft: closeLeft }"
    v-cloak
    v-loading.fullscreen.lock="fullLoading"
    element-loading-spinner="el-icon-loading"
    element-loading-background="rgba(0, 0, 0, 0.8)"
  >
    <!-- <headerComponent v-if="headInfo" class="layout-head" :headInfo="headInfo" @getInfo="getLeftStatus" /> -->
    <div class="page-main">
      <leftNav class="page-l" :dashboard="leftInfo" @getChangeDash="getChange" />
      <div class="page-r">
        <RouterView />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import bus from '@/plugin/bus'
import headerComponent from '@/components/Header/headerComponent.vue'
import newsPrompt from '@/components/newsPrompt.vue'
import leftNav from '@/components/LeftNav/index.vue'
import BI_config from '@/utils/config'
import { getMenuV3Load } from '@/api/baseapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const route = useRoute()
const projectID = computed(() => globalStore.projectID)
const basicInfo = computed(() => globalStore.basicInfo)
const news = computed(() => globalStore.news)
const menus = computed(() => globalStore.menus)

// 初始信息
const fullLoading = ref(false)
const closeLeft = ref(false)
const leftInfo = ref(null)
const headInfo = ref(null)
const isAddDashboard = ref(false)

const init = () => {
  if (projectID.value) {
    getLoad()
  } else {
    // router.push({ path: `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/list` })
    window.location.href = `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/list`
  }
}
const getLoad = () => {
  // 获取菜单
  leftInfo.value = menus.value.dashboards
  let defaultMenus = menus.value.defaultMenus

  //数据面板跳转链接
  let custom = menus.value.customMenus[0]
  //分析模型跳转链接
  let analysis = defaultMenus.find((x) => {
    return x.code == 'analysis'
  })
  if (analysis && analysis.children.length > 0) {
  }
  //系统管理跳转链接
  let system = defaultMenus.find((x) => {
    return x.code == 'system'
  })
  if (system && system.children.length > 0) {
  }
  let info = {
    custom: null,
    menus: null,
  }

  info.custom = custom
  info.menus = defaultMenus
  headInfo.value = info

  globalStore.setDashboards(menus.value.dashboards)
}

const getChange = (e) => {
  isAddDashboard.value = e
}
const getLeftStatus = (e) => {
  closeLeft.value = e.closeLeft
  headInfo.value = e
}
const updateMenu = async () => {
  let meta = await getMenuV3Load()
  let defaultMenus = meta.data
  // 数据面板 获取销控 + 权限都满足的菜单
  defaultMenus.defaultMenus = defaultMenus.defaultMenus.filter((x) => x.permissionValidate && x.maintValidate.m == 1)
  globalStore.setDefaultMenus(defaultMenus)
  globalStore.setDashboards(defaultMenus.dashboards)
  leftInfo.value = defaultMenus.dashboards
}

onMounted(() => {
  init()
  bus.on('update-menu', () => {
    updateMenu()
  })
})
onBeforeUnmount(() => {
  bus.off('update-menu')
})
</script>

<style lang="scss">
.cndashboardlayout {
  width: 100%;
  min-width: 1200px;
  height: 100%;
  min-height: 100%;
  .layout-head {
    width: 100%;
    min-width: 1000px;
    height: 60px;
    @include theme_bg1($theme-light);
    position: fixed;
    z-index: 99;
    transition: 0.3s ease-in-out;
  }
  .page-l {
    width: 250px;
    position: absolute;
    left: 20px;
    top: 0;
    bottom: 0;
    z-index: 999;
    @include theme_bg1($theme-light);
    transition: 0.3s ease-in-out;
  }
  .page-main {
    width: calc(100% - 280px);
    margin-left: 270px;
    height: 100%;
    transition: 0.3s ease-in-out;
    border-radius: 0 10px 0 0;
    overflow: hidden;
    .page-r {
      width: 100%;
      padding: 0;
      transition: 0.3s ease-in-out;
      height: 100%;
      &.hasnews {
        padding-top: 130px;
      }

      .content {
        transition: 0.3s ease-in-out;
        height: 100%;
        bottom: 0px;
        width: calc(100% - 20px);
        overflow-y: auto;
        &::-webkit-scrollbar-track,
        &::-webkit-scrollbar-track-piece {
          border-radius: 10px;
          background: transparent;
        }
      }
    }
  }
  &.closeLeft {
    .headerBox {
      .logo {
        margin-left: -250px;
        transition: 0.3s ease-in-out;
      }
      .logo-r {
        width: 100%;
        transition: 0.3s ease-in-out;
      }
    }
    .page-l {
      left: -250px;
      transition: 0.3s ease-in-out;
      .tree-box {
        .addbtn {
          left: -250px;
          transition: 0.3s ease-in-out;
        }
      }
    }
    .page-main {
      width: 100%;
      margin-left: 0;
      transition: 0.3s ease-in-out;
    }
    .page-r {
      width: 100%;
      transition: 0.3s ease-in-out;
      .news {
        width: calc(100% - 32px);
        transition: 0.3s ease-in-out;
      }
    }
  }
}
</style>
