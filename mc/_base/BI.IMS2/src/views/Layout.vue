<template>
  <div class="layout" :class="{ 'side-spread': globalStore.isCollapse }">
    <template v-if="route.meta.hideLayout">
      <RouterView :key="route.fullPath" />
    </template>
    <template v-else-if="hideOtherLayout">
      <div class="page-wrapper">
        <div class="page-container" ref="pageMain">
          <div class="page-main">
            <RouterView :key="route.fullPath" />
          </div>
        </div>
      </div>
    </template>
    <template v-else>
      <LeftNav v-if="!route.meta.hideSiderBar" />
      <div class="page-wrapper">
        <Header :key="route.fullPath" :hide-collapse-btn="route.meta.hideSiderBar" />
        <div class="page-container" ref="pageMain">
          <PageNotice />
          <div class="page-main">
            <el-header v-if="!route.meta.hideGlobalHeader">
              <el-row justify="space-between">
                <div>{{ title }}<span id="teleportRemark"></span></div>
                <div id="teleportHeadRight"></div>
              </el-row>
            </el-header>
            <RouterView :key="route.fullPath" />
          </div>
        </div>
      </div>
    </template>
  </div>
</template>
<script setup lang="ts">
import { onBeforeRouteUpdate } from 'vue-router'
import { storeToRefs } from 'pinia'
import { emitter } from '@/utils/eventBus'
import watermark from '@/utils/watermark'
import useGlobalStore from '@/stores/global'
import PageNotice from '@/components/PageNotice.vue'
import LeftNav from '@/components/LeftNav.vue'
import Header from '@/components/Header.vue'

const route = useRoute()
const globalStore = useGlobalStore()
const { baseInfo } = storeToRefs(globalStore)

const pageMain = ref(null)
const title = ref(route.meta.name)

const init = () => {
  // 获取全局消息
  globalStore.fetchNoticeInfo()
  // 取到用户名，设置页面水印
  if (baseInfo.value?.user?.name) {
    watermark.setWatermark(baseInfo.value.user.name)
  }
}

onBeforeRouteUpdate((to, from) => {
  pageMain.value?.scrollTo({
    top: 0,
    behavior: 'smooth',
  })
})

const hideOtherLayout = computed(() => {
  // 如果从营销插件弹窗打开 则只显示页面主体内容
  return ['1'].includes(route.query.scene)
})

emitter.on('changeMetaName', (e) => {
  title.value = e.name
})

watch(
  () => route,
  (value) => {
    if (value?.meta?.name) {
      title.value = value?.meta?.name
    } else {
      title.value = ''
    }
  },
  { deep: true }
)

onMounted(() => {
  init()
})
</script>

<style lang="scss">
.layout {
  height: 100%;
  background: var(--el-bg-color-page);
}
</style>

<style lang="scss">
.el-header {
  --el-header-padding: 0 10px !important;
  --el-header-height: 30px !important;
  box-sizing: border-box;
  flex-shrink: 0;
  height: auto !important;
  padding: var(--el-header-padding);
  line-height: 30px !important;
  font-size: 16px;
  margin-top: 10px;
}
.layout {
  display: flex;
  overflow: hidden;
  .page-wrapper {
    flex: 1;
    min-width: 0;
    box-sizing: border-box;
    transition: 0.3s linear;
    overflow: auto;
    .page-container {
      width: 100%;
      height: calc(100% - 60px);
      min-width: 500px;
      max-width: 100%;
      overflow: auto;
      &::-webkit-scrollbar {
        width: 6px !important;
      }
      &::-webkit-scrollbar-thumb {
        background: rgba(#909399, 0.5);
        border-radius: 5px;
      }
    }
    .page-main {
      min-height: calc(100% - 60px);
      overflow: initial;
    }
    .el-container {
      padding: 0;
    }
    .el-main {
      margin: 10px;
      padding: 20px;
      background: var(--el-bg-color-overlay);
      overflow: initial;
      min-width: 0;
    }
  }
}
</style>
