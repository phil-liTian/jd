import { customV3BaseUrl, customV3Options } from './apiConfig'
import instance from './instance'

// 主包订单组件与排队分包共用，避免主包依赖分包模块。
export const getQueueInfo = data => instance(`${customV3BaseUrl}/HJActivity/GetQueueInfo`, data, false, customV3Options)
export const cancelQueueInfo = data => instance(`${customV3BaseUrl}/HJActivity/CancelQueueInfo`, data, false, customV3Options)
