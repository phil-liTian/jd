<script lang="ts">
/**
 * 与 MF3/base Layout.vue 同源的 Vue 适配层，在宿主内渲染 <mp-layout>。
 * dev 走 /a/mf 远程基座时，远程 base/Layout chunk 的 ready 更新不可靠，故在宿主侧实现。
 */
import {
  defineComponent,
  getCurrentInstance,
  h,
  onBeforeUnmount,
  onMounted,
  ref,
  computed,
  type PropType
} from 'vue'
import { useRouter, type Router } from 'vue-router'
import { ensureMpLayoutReady } from '@/utils/ensure-mp-layout'
import { toRouterLocation } from './menu-nav'

export default defineComponent({
  name: 'BaseLayout',
  props: {
    title: String,
    appId: { type: [Number, String] as PropType<number | string>, default: 2000 },
    siteId: { type: [Number, String] as PropType<number | string>, default: 57 },
    menuIdentify: String,
    shopId: { type: [Number, String] as PropType<number | string>, default: 0 },
    mallId: { type: [Number, String] as PropType<number | string>, default: 0 },
    subGroupId: { type: [Number, String] as PropType<number | string>, default: 0 }
  },
  setup(props, { slots }) {
    const ready = ref(false)

    function safeUseRouter(): Router | undefined {
      const instance = getCurrentInstance()
      const fromApp = instance?.appContext?.config?.globalProperties?.$router as
        | Router
        | undefined
      if (fromApp) return fromApp
      try {
        return useRouter()
      } catch {
        return undefined
      }
    }

    const router = safeUseRouter()
    const activeMenu = computed(() => {
      const meta = router?.currentRoute?.value?.meta as { activeMenu?: string } | undefined
      return meta?.activeMenu || ''
    })

    function onSubmenuClick(event: Event) {
      const detail = (event as CustomEvent<{ url?: string }>).detail
      const url = detail?.url
      if (!url || !router || !props.menuIdentify) return
      if (props.menuIdentify === '/') {
        console.warn(
          '[BaseLayout] menu-identify="/" 会匹配几乎所有 url，请改用具体路径前缀'
        )
      }

      const location = toRouterLocation(url, props.menuIdentify)
      if (!location) return

      router.push(location).catch((err) => {
        console.error('[BaseLayout] 路由跳转失败:', err)
      })
    }

    onMounted(async () => {
      try {
        await ensureMpLayoutReady()
        ready.value = true
      } catch (err) {
        console.error(err)
      }
      document.addEventListener('submenu-click', onSubmenuClick)
    })

    onBeforeUnmount(() => {
      document.removeEventListener('submenu-click', onSubmenuClick)
    })

    return () => {
      if (!ready.value) {
        return h('div', { class: 'mp-layout-shell__loading' }, '布局加载中…')
      }

      return h(
        'mp-layout',
        {
          title: props.title,
          'app-id': props.appId,
          'site-id': props.siteId,
          'menu-identify': props.menuIdentify,
          'active-menu': activeMenu.value || undefined,
          'shop-id': props.shopId,
          'mall-id': props.mallId,
          'sub-group-id': props.subGroupId
        },
        {
          default: () => slots.default?.(),
          header: () => slots.header?.(),
          sidebar: () => slots.sidebar?.()
        }
      )
    }
  }
})
</script>

<style>
.mp-layout-shell__loading {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 100vh;
  color: #909399;
  font-size: 14px;
  background: #f5f5f5;
}
</style>
