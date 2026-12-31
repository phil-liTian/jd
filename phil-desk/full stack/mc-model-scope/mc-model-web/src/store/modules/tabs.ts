import { defineStore } from 'pinia'
import type { RouteLocationNormalizedLoaded } from 'vue-router'

export interface TabItem {
  name: string
  path: string
  title: string
  affix?: boolean
}

const HOME_ROUTE_NAME = 'Home'
const HOME_ROUTE_PATH = '/'
const HOME_ROUTE_TITLE = '工作台'

// 标签图标映射：路由 name → Iconify 图标，按业务语义配置，未命中用默认
// 与 Home.vue 功能卡片共享同一套图标（以 Home 为准），新增页面两处会同步
const TAB_ICON_MAP: Record<string, string> = {
  Home: 'ri:home-4-line',
  // 票据识别
  receiptRecognitionList: 'ri:computer-line',
  offlineRecognize: 'ri:download-cloud-line',
  offlineDetail: 'ri:file-list-2-line',
  // 数据集管理
  datasetReceiptList: 'ri:file-text-line',
  datasetReceiptRecognize: 'ri:scan-line',
  datasetReceiptDetail: 'ri:file-list-3-line',
  datasetReceiptAnalysis: 'ri:bar-chart-box-line',
  datasetReceiptIntervene: 'ri:edit-box-line',
  datasetDetectList: 'ri:crosshair-line',
  datasetDetectRecognize: 'ri:scan-line',
  datasetDetectDetail: 'ri:file-list-3-line',
  datasetDetectIntervene: 'ri:edit-box-line',
  datasetGoodsList: 'ri:shopping-cart-line',
  datasetGoodsRecognize: 'ri:scan-line',
  datasetGoodsDetail: 'ri:file-list-3-line',
  datasetGoodsIntervene: 'ri:edit-box-line',
  datasetGoodsAnalysis: 'ri:bar-chart-box-line',
  // 票据防伪 / 黑名单
  blacklistIpRiskAnalysis: 'ri:shield-user-line',
  blacklistList: 'ri:file-forbid-line',
  blacklistDetail: 'ri:file-list-2-line',
  blacklistIp: 'ri:global-line',
  blacklistKeyword: 'ri:chat-1-line',
  blacklistPerson: 'ri:user-forbid-line',
  blacklistIpSuspect: 'ri:search-eye-line',
  // 白名单
  whitelistPerson: 'ri:user-heart-line',
  whitelistAbnormalAmount: 'ri:money-cny-circle-line',
  // 第三方授权
  contractList: 'ri:key-2-line',
  contractMallList: 'ri:building-line',
  contractShopList: 'ri:store-2-line',
  contractUserList: 'ri:user-shared-line',
  contractApiList: 'ri:terminal-box-line',
  contractApiAdd: 'ri:add-box-line',
  contractApiEdit: 'ri:edit-box-line',
  contractApiDetail: 'ri:file-list-2-line',
  contractTaskList: 'ri:task-line',
  // 模型
  tamperModelList: 'ri:bar-chart-grouped-line',
  tamperModelTracing: 'ri:route-line',
  modelList: 'ri:settings-3-line',
  // 模型引擎
  ModelFieldList: 'ri:input-field',
  ModelCapabilityList: 'ri:layout-grid-line',
  ModelVersionList: 'ri:git-branch-line',
  ModelRouteList: 'ri:route-line',
  ModelPlanList: 'ri:stack-line',
  ModelSubscriptionList: 'ri:rss-line',
  ModelChangeLogList: 'ri:file-list-3-line',
  // 其他
  markorderDiscernList: 'ri:edit-2-line',
  pocConfig: 'ri:flask-line',
  multimodelConfig: 'ri:shield-check-line',
}

const DEFAULT_TAB_ICON = 'ri:window-line'

export const getTabIcon = (name: string): string => TAB_ICON_MAP[name] ?? DEFAULT_TAB_ICON

export const STORAGE_KEY = 'modelscope_tabs'

const defaultTabs = (): TabItem[] => [
  {
    name: HOME_ROUTE_NAME,
    path: HOME_ROUTE_PATH,
    title: HOME_ROUTE_TITLE,
    affix: true,
  },
]

const loadTabs = (): TabItem[] => {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY)
    if (!raw) return defaultTabs()
    const parsed = JSON.parse(raw)
    if (!Array.isArray(parsed) || !parsed.length) return defaultTabs()
    // 保证固定的工作台始终存在且在首位
    if (!parsed.some((t) => t.name === HOME_ROUTE_NAME)) {
      parsed.unshift(defaultTabs()[0])
    }
    return parsed as TabItem[]
  } catch {
    return defaultTabs()
  }
}

export const useTabsStore = defineStore('tabs', {
  state: () => ({
    tabs: loadTabs(),
    refreshKeys: {} as Record<string, number>,
  }),

  getters: {
    cachedViews: (state) => {
      return state.tabs.map((t) => t.name)
    },
  },

  actions: {
    addTab(route: RouteLocationNormalizedLoaded) {
      if (!route.name) return
      if (String(route.name) === '404') return
      const name = String(route.name)
      const queryTitle = route.query?.title ? String(route.query.title) : ''
      const metaTitle = route.meta?.title ? String(route.meta.title) : name
      const title = queryTitle || metaTitle
      const exists = this.tabs.find((t) => t.name === name)
      if (exists) {
        exists.path = route.fullPath
        exists.title = title
        return
      }
      this.tabs.push({ name, path: route.fullPath, title })
    },

    refreshTab(name: string) {
      this.refreshKeys[name] = (this.refreshKeys[name] || 0) + 1
    },

    closeTab(name: string, router: any) {
      const index = this.tabs.findIndex((t) => t.name === name)
      if (index === -1) return
      const tab = this.tabs[index]
      if (!tab || tab.affix) return
      this.tabs.splice(index, 1)
      if (router.currentRoute.value.name === name) {
        const nextTab = this.tabs[index] || this.tabs[index - 1]
        if (nextTab) {
          router.push(nextTab.path)
        } else {
          router.push(HOME_ROUTE_PATH)
        }
      }
    },

    closeOthers(name: string) {
      this.tabs = this.tabs.filter((t) => t.affix || t.name === name)
    },

    closeLeft(name: string) {
      const index = this.tabs.findIndex((t) => t.name === name)
      if (index === -1) return
      this.tabs = this.tabs.filter((t, i) => t.affix || i >= index)
    },

    closeRight(name: string) {
      const index = this.tabs.findIndex((t) => t.name === name)
      if (index === -1) return
      this.tabs = this.tabs.filter((t, i) => t.affix || i <= index)
    },

    closeMultiple(names: string[]) {
      const nameSet = new Set(names)
      this.tabs = this.tabs.filter((t) => t.affix || !nameSet.has(t.name))
    },

    closeAll(router: any) {
      this.tabs = this.tabs.filter((t) => t.affix)
      router.push(HOME_ROUTE_PATH)
    },

    toggleAffix(name: string) {
      const tab = this.tabs.find((t) => t.name === name)
      if (!tab) return
      tab.affix = !tab.affix
      if (tab.affix) {
        const idx = this.tabs.indexOf(tab)
        if (idx > 0) {
          this.tabs.splice(idx, 1)
          const affixCount = this.tabs.filter((t) => t.affix).length
          this.tabs.splice(affixCount, 0, tab)
        }
      }
    },

    moveTab(oldIndex: number, newIndex: number) {
      if (oldIndex === newIndex) return
      const [moved] = this.tabs.splice(oldIndex, 1)
      if (!moved) return
      this.tabs.splice(newIndex, 0, moved)
      const affixIndex = this.tabs.findIndex((t) => t.affix)
      if (affixIndex > 0) {
        const af = this.tabs.splice(affixIndex, 1)[0]
        if (af) this.tabs.unshift(af)
      }
    },
  },
})

export default useTabsStore
