<!--
 * @Author: phil
 * @Date: 2025-12-02 17:44:46
-->
<script setup lang="ts">
  import { computed, nextTick, ref, watch } from 'vue';
  import { useRoute } from 'vue-router';
  import { useTabsStore } from '@s/modules/tabs';
  import TabsView from '@/components/TabsView.vue';
  import { useUserStore } from '@s/modules/user';

  const route = useRoute();
  const tabsStore = useTabsStore();

  // mp-layout 应用 ID：由各环境 .env 文件注入
  const mpAppId = Number(import.meta.env.VITE_MP_APP_ID) || 256;
  const withLayout = computed(() => route.meta?.layout !== false);
  // 多标签页缓存：keep-alive include 与已打开标签的路由 name 对齐
  const cachedViews = computed(() => tabsStore.cachedViews);
  const routeViewKey = computed(() => {
    const routeName = String(route.name);
    return `${routeName}:${tabsStore.refreshKeys[routeName] ?? 0}`;
  });

  // mp-layout 内容容器默认 margin:10px + 白色卡片背景，导致业务区非沉浸式（四周露 #f0f5fb 底色）。
  // 该样式位于 Shadow DOM 内且未暴露 ::part，只能在元素挂载后向 shadowRoot 注入覆盖样式。
  const mpLayoutRef = ref<HTMLElement | null>(null);
  const IMMERSIVE_STYLE_ID = 'mp-immersive-style';
  const IMMERSIVE_CSS = `
    .mp-layout-main { display: flex !important; flex-direction: column !important; overflow: hidden !important; }
    .mp-layout-content {
      margin: 0 !important;
      background: transparent !important;
      border-radius: 0 !important;
      flex: 1 !important;
      min-height: 0 !important;
      display: flex !important;
      flex-direction: column !important;
      overflow: hidden !important;
    }
  `;

  // 注入沉浸式覆盖样式（已存在则跳过，避免 MutationObserver 触发后重复追加）
  const applyImmersiveStyle = (root: ShadowRoot) => {
    if (root.getElementById(IMMERSIVE_STYLE_ID)) return;
    const style = document.createElement('style');
    style.id = IMMERSIVE_STYLE_ID;
    style.textContent = IMMERSIVE_CSS;
    root.appendChild(style);
  };

  const setupImmersiveLayout = (el: Element) => {
    const root = el.shadowRoot;
    if (!root) return;
    applyImmersiveStyle(root);
    // mp-layout 的 render() 会用 innerHTML 重置 shadowRoot，覆盖样式会被清除，需监听后重新注入
    new MutationObserver(() => el.shadowRoot && applyImmersiveStyle(el.shadowRoot)).observe(root, {
      childList: true,
    });
  };

  watch(mpLayoutRef, el => {
    if (el) nextTick(() => setupImmersiveLayout(el));
  });
</script>

<template>
  <el-config-provider>
    <mp-layout v-if="withLayout" ref="mpLayoutRef" :app-id="mpAppId" menu-identify='/a/modelscope'>
      <TabsView />
      <div class="layout-content">
        <RouterView v-slot="{ Component }">
          <transition name="slide-fade">
            <keep-alive :include="cachedViews">
              <component :is="Component" :key="routeViewKey" />
            </keep-alive>
          </transition>
        </RouterView>
      </div>
    </mp-layout>
    <RouterView v-else />
  </el-config-provider>
</template>

<style scoped lang="scss">
  /* grid 重叠：进入页与离开页落在同一网格单元，避免垂直堆叠导致 sticky 鬼影；
     显式 1fr 让行高=容器高度，height:100% 链贯通，页面自管滚动正常 */
  .layout-content {
    display: grid;
    grid-template-rows: minmax(0, 1fr);
    flex: 1;
    min-height: 0;
    overflow: hidden;
    background: rgb(250, 251, 252);
    & > :deep(*) {
      grid-area: 1 / 1;
      min-width: 0;
    }
  }

  /* slide-fade：进入页从右滑入、离开页向左滑出，仅水平 translateX */
  .slide-fade-enter-active {
    transition: transform 0.25s ease-out, opacity 0.25s ease-out;
  }
  .slide-fade-leave-active {
    transition: transform 0.18s ease-in, opacity 0.18s ease-in;
  }
  .slide-fade-enter-from {
    transform: translateX(24px);
    opacity: 0;
  }
  .slide-fade-leave-to {
    transform: translateX(-18px);
    opacity: 0;
  }

  @media (prefers-reduced-motion: reduce) {
    .slide-fade-enter-active,
    .slide-fade-leave-active {
      transition: none;
    }
    .slide-fade-enter-from,
    .slide-fade-leave-to {
      transform: none;
      opacity: 0;
    }
  }
</style>
