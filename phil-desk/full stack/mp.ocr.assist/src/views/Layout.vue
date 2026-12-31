<template>
  <div class="layout" :class="{ 'side-spread': globalStore.isCollapse, isiframe: isiframe }" v-if="BaseMode === 'develop'">
    <LeftNav class="page-l" />
    <div class="page-r">
      <Header v-if="!isiframe" />
      <RouterView />
    </div>
  </div>
  <RouterView v-else />
</template>
<script setup lang="ts">
import { ref, reactive, onMounted, getCurrentInstance } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
import { getToken } from '@/utils/auth'
import LeftNav from '@/components/LeftNav.vue'
import Header from '@/components/Header.vue'

const BaseMode = import.meta.env.VITE_BASE_MODE

const route = useRoute()
const router = useRouter()
const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const isiframe = route.query.isiframe

const init = async () => {
  // 如果没有登录 跳转登录页面
  if (getToken()) {
    // if (!globalStore.baseInfo) {
    //   await globalStore.fetchBaseInfo()
    // }
  } else {
    // router.push({ path: '/login' })
  }
}

onMounted(() => {
  init()
})
</script>

<style lang="scss">
.layout {
  height: 100%;
  background: var(--el-bg-color-page);
  &.side-spread {
    .page-l {
      // width: 60px;
      width: 0;
      .el-menu {
        h4 {
          // opacity: 0;
          // transition: 0.3s linear;
        }
      }
    }
  }
}
</style>
<style lang="scss" scoped>
.layout {
  .page-l {
    position: fixed;
    left: 0;
    top: 0;
    bottom: 0;
    overflow-x: hidden;
    width: 240px;
    height: 100%;
    transition: 0.3s linear;
  }
  .page-r {
    position: fixed;
    top: 0;
    left: 240px;
    width: calc(100% - 240px);
    height: 100%;
    box-sizing: border-box;
    transition: 0.3s linear;
    
  }
  &.side-spread {
    .page-l {
      // width: 60px;
      width: 0;
    }
    .page-r {
      // left: 60px;
      left: 0;
      // width: calc(100% - 60px);
      width: 100%;
    }
  }
}
</style>
<style lang="scss">
.layout.isiframe {
  .page-title {
    display: none;
  }
  .page-r {
    left: 0;
    width: 100%;
    .page-main {
      height: 100%;
    }
    .page-content {
      margin: 0;
      padding: 0;
      height: 100%;
    }
  }
  .pageManage {
    padding-top: 10px;
  }
}
</style>
