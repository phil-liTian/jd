import RouterTabs from './router-tabs/RouterTabs.vue'
// @ts-ignore
import RouterViewKeepAliveWrapper from './router-view-keep-alive-wrapper/RouterViewKeepAliveWrapper.vue'

export { removeKeepAliveCache } from './router-view-keep-alive-wrapper/RemoveKeepAliveCache'
export { clearLocalStorageRouteTabData } from './router-tabs/UtilRouterTabs'
export { useOpenTabAndPush } from './router-tabs/AddTab'
export { closeTab, closeOtherTab, closeCurTab, closePage } from './router-tabs/RemoveTab'
export { refreshRoute } from './router-view-keep-alive-wrapper/RefreshKeepAlive'
export { RouterTabs, RouterViewKeepAliveWrapper }
