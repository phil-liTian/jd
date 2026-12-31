<template>
  <div
    class="unnavlayout"
    :class="{ closeLeft: closeLeft }"
    v-cloak
    v-loading.fullscreen.lock="fullLoading"
    element-loading-spinner="el-icon-loading"
    element-loading-background="rgba(0, 0, 0, 0.8)"
  >
    <!-- <headerComponent v-if="headInfo" class="layout-head" :headInfo="headInfo" /> -->
    <div class="page-main">
      <RouterView />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
const router = useRouter()
import headerComponent from '@/components/Header/headerComponent.vue'
import BI_config from '@/utils/config'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const projectID = computed(() => globalStore.projectID)
const basicInfo = computed(() => globalStore.basicInfo)
const menus = computed(() => globalStore.menus)

// 初始信息
const fullLoading = ref(false)
const closeLeft = ref(false)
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
}

onMounted(() => {
  init()
})
</script>

<style lang="scss">
.unnavlayout {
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
  .page-main {
    width: calc(100% - 0px);
    padding: 0;
    padding-top: 0;
    height: 100%;
    &.hasnews {
      padding-top: 0;
    }
    .content {
      height: 100%;
      bottom: 0px;
      width: 100%;
      overflow-y: auto;
      &::-webkit-scrollbar-track,
      &::-webkit-scrollbar-track-piece {
        border-radius: 10px;
        background: transparent;
      }
    }
  }
  .news {
    width: calc(100% - 32px);
  }
}
</style>
