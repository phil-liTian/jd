<script lang="ts">
export default {
  name: 'RouterViewKeepAliveWrapper',
}
</script>
<script setup lang="ts">
import { ref, VNode, Component as VueComp, shallowRef, toRefs } from 'vue'
import { RouteLocationNormalizedLoaded } from 'vue-router'
import { useKeepAliveCacheRemove } from './RemoveKeepAliveCache'
import { buildDynNameCompByVNode } from './UtilRouterViewKeepAliveWrapper'
import { useCustomOnBeforeRouteUpdate } from './AddKeepAliveCache'
import { useRouteTransition } from './RouteTransition'
import { useRefresh } from './RefreshKeepAlive'
import {
  buildCompNameFromLocationQuery,
  isEnableCompMutilTabMode,
  getTabUkFromQuery,
} from '../comm/Utils'
import { RouteTransitionName, CompNameAndRouteName } from '../typing'

const props = withDefaults(
  defineProps<{
    /**
     * 要被管理的路由
     */
    routeNameArr: string[]
    max?: number
    /**
     * 是否启用路由切换动效. 默认: true
     */
    enableRouteTransition?: boolean
    /**
     * 是否启用keepAlive. 默认: true
     */
    enableKeepAlive?: boolean
    /**
     * 路由切换动画
     */
    routeTransitionName?: RouteTransitionName
  }>(),
  {
    max: 10,
    enableRouteTransition: true,
    enableKeepAlive: true,
    routeTransitionName: 'scale',
  }
)
const { routeNameArr, routeTransitionName } = toRefs(props)
const showRouterView = ref<boolean>(true)
const include = ref<string[]>([])
/**
 * key为路由名。
 */
const routeNameCompNameCacheMap = shallowRef<Map<string, CompNameAndRouteName>>(
  new Map<string, CompNameAndRouteName>()
)
/**
 * key为动态名组件的组件名
 */
const dynCompNameCacheMap = shallowRef<Map<string, VueComp>>(
  new Map<string, VueComp>()
)

function buildDynNameCompByVNodeWrapper(
  route: RouteLocationNormalizedLoaded,
  vnode: VNode
) {
  let DynNameComp: VueComp | undefined | VNode = vnode
  if (vnode) {
    const dynComName = buildCompNameFromLocationQuery(route.query)
    // 需要先从缓存中取，取不到再创建新的动态名组件实例，否则一直创建新的组件实例，即使 dynComName 相同，keep-alive也没法使用缓存
    DynNameComp = dynCompNameCacheMap.value.get(dynComName)
    if (!DynNameComp) {
      DynNameComp = buildDynNameCompByVNode(dynComName, vnode)
      DynNameComp && dynCompNameCacheMap.value.set(dynComName, DynNameComp)
    }
  }
  return DynNameComp
}

useCustomOnBeforeRouteUpdate(include, routeNameCompNameCacheMap, routeNameArr)

useKeepAliveCacheRemove(include, routeNameCompNameCacheMap, dynCompNameCacheMap)

const { transitionName, mode } = useRouteTransition(routeTransitionName)

const { routeRefresh } = useRefresh(
  showRouterView,
  routeNameCompNameCacheMap,
  include,
  transitionName
)

/**
 * 生成非newTab模式下的组件key
 */
function buildNotNewTabModeCompKey(
  route: RouteLocationNormalizedLoaded,
  comp?: VNode
) {
  if (comp && comp.key) {
    // 组件本身有key，则采用组件的key
    return comp.key
  } else if (route && route.name) {
    return route.name
  }
  return undefined
}

// 避免在动效切换时出现滚动条
const overflowHideCls = ref<string>('')

function removeOverflowHidden() {
  overflowHideCls.value = ''
}
function addOverflowHidden() {
  overflowHideCls.value = 'comm-overflowHidden'
}
function buildComp(route: RouteLocationNormalizedLoaded, vnode: VNode) {
  if (isEnableCompMutilTabMode(route.query)) {
    return buildDynNameCompByVNodeWrapper(route, vnode)
  } else {
    return vnode
  }
}
function buildKey(route: RouteLocationNormalizedLoaded, vnode: VNode) {
  if (isEnableCompMutilTabMode(route.query)) {
    return getTabUkFromQuery(route.query)
  } else {
    return buildNotNewTabModeCompKey(route, vnode)
  }
}
defineExpose({
  routeRefresh,
})
</script>

<template>
  <div class="comm-fitAllSize router-view-wrapper">
    <router-view v-slot="{ Component, route }">
      <!-- 启用动画,启用keepAlive -->
      <transition
        v-if="enableRouteTransition && enableKeepAlive"
        :name="transitionName"
        :mode="mode"
        @before-enter="addOverflowHidden"
        @before-leave="addOverflowHidden"
        @after-enter="removeOverflowHidden"
        @enter-cancelled="removeOverflowHidden"
        @after-leave="removeOverflowHidden"
        @leave-cancelled="removeOverflowHidden"
      >
        <keep-alive :include="include" :max="max">
          <component
            :is="buildComp(route, Component)"
            v-if="showRouterView"
            :key="buildKey(route, Component)"
          ></component>
        </keep-alive>
      </transition>
      <!-- 不启用动画，但使用keep-alive -->
      <keep-alive
        v-else-if="!enableRouteTransition && enableKeepAlive"
        :include="include"
        :max="max"
      >
        <component
          :is="buildComp(route, Component)"
          v-if="showRouterView"
          :key="buildKey(route, Component)"
        ></component>
      </keep-alive>
      <!-- 启用动画，不启用keep-alive -->
      <transition
        v-else-if="enableRouteTransition && !enableKeepAlive"
        :name="transitionName"
        :mode="mode"
        @before-enter="addOverflowHidden"
        @before-leave="addOverflowHidden"
        @after-enter="removeOverflowHidden"
        @enter-cancelled="removeOverflowHidden"
        @after-leave="removeOverflowHidden"
        @leave-cancelled="removeOverflowHidden"
      >
        <component
          :is="buildComp(route, Component)"
          v-if="showRouterView"
          :key="buildKey(route, Component)"
        ></component>
      </transition>
      <!-- 不启用动画，不启用keep-alive -->
      <component
        :is="buildComp(route, Component)"
        v-if="showRouterView && !enableRouteTransition && !enableKeepAlive"
        :key="buildKey(route, Component)"
      ></component>
    </router-view>
  </div>
</template>

<style lang="scss" scoped>
$transitionTime: 0.3s;
.comm-overflowHidden {
  overflow: hidden;
}
.comm-fitAllSize {
  width: 100%;
  margin: 0;
  padding: 0;
}
.router-view-wrapper {
  position: relative;
}

.fade-enter-from,
.fade-leave-to {
  position: absolute;
  opacity: 0;
}
.fade-enter-active,
.fade-leave-active {
  transition: opacity $transitionTime;
}
.fade-leave-from,
.fade-enter-to {
  position: absolute;
  opacity: 1;
}

.slide-enter-from {
  position: absolute;
  transform: translateX(-100%);
}
.slide-leave-to {
  position: absolute;
  transform: translateX(100%);
}
.slide-enter-active,
.slide-leave-active {
  transition: transform $transitionTime;
}
.slide-leave-from .fade-enter-to {
  position: absolute;
  transform: translateX(0);
}

.slideLeft-enter-from {
  position: absolute;
  transform: translateY(-100%);
  opacity: 1;
}
.slideLeft-leave-to {
  position: absolute;
  transform: translateY(100%);
  opacity: 0;
}
.slideLeft-enter-active,
.slideLeft-leave-active {
  transition: transform $transitionTime;
}
.slideLeft-leave-from .fade-enter-to {
  position: absolute;
  transform: translateY(0);
}

.scale-enter-from,
.scale-leave-to {
  opacity: 0;
  transform: scale(0.95);
}
.scale-enter-active,
.scale-leave-active {
  transition: all $transitionTime;
}
.scale-enter-to,
.scale-leave-from {
  opacity: 1;
  transform: scale(1);
}
</style>
