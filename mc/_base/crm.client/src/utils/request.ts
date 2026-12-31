import axios from 'axios'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import type { LoadingInstance } from 'element-plus/es/components/loading/src/loading'
import { removeToken } from '@/utils/auth'
import { getCurrentGroupId } from '@/utils/group'

// 全局 Loading 管理器：通过计数器统一管理多个并发请求的 loading 显示
class GlobalLoadingManager {
  private loadingInstance: LoadingInstance | null = null
  private requestCount = 0
  private timer: ReturnType<typeof setTimeout> | null = null
  // 延迟显示，避免短请求闪烁
  private delay = 200

  open(text = '') {
    this.requestCount++
    if (this.requestCount === 1 && !this.loadingInstance) {
      // 延迟开启，防止接口响应过快导致 loading 闪烁
      this.timer = setTimeout(() => {
        if (this.requestCount > 0 && !this.loadingInstance) {
          this.loadingInstance = ElLoading.service({
            lock: true,
            text,
            background: 'rgba(0, 0, 0, 0)'
          })
        }
      }, this.delay)
    }
  }

  close() {
    if (this.requestCount > 0) {
      this.requestCount--
    }
    if (this.requestCount === 0) {
      if (this.timer) {
        clearTimeout(this.timer)
        this.timer = null
      }
      if (this.loadingInstance) {
        this.loadingInstance.close()
        this.loadingInstance = null
      }
    }
  }

  // 强制关闭所有 loading（用于异常兜底）
  forceClose() {
    this.requestCount = 0
    if (this.timer) {
      clearTimeout(this.timer)
      this.timer = null
    }
    if (this.loadingInstance) {
      this.loadingInstance.close()
      this.loadingInstance = null
    }
  }
}

const loadingManager = new GlobalLoadingManager()

// 不显示全局 Loading 的接口白名单（支持部分匹配）
const LOADING_EXCLUDE_URLS = []

// 判断当前请求是否需要显示 loading
const shouldShowLoading = (config: any): boolean => {
  if (!config) return false
  if (config.showLoading === false) return false
  const url: string = config.url || ''
  return !LOADING_EXCLUDE_URLS.some((item) => url.includes(item))
}

// 请求取消管理器
class RequestCancelManager {
  private pendingRequests = new Map<string, AbortController>()

  // 生成请求的唯一标识
  private generateRequestKey(config: any): string {
    const { url, method, params, data } = config
    return `${method}-${url}-${JSON.stringify(params || {})}-${JSON.stringify(data || {})}`
  }

  // 添加请求到待处理列表
  addRequest(config: any): void {
    const requestKey = this.generateRequestKey(config)

    // 如果配置了取消上一次请求
    if (config.cancelPrevious) {
      this.cancelRequest(requestKey)
    }

    // 创建新的 AbortController
    const controller = new AbortController()
    config.signal = controller.signal

    // 保存到待处理请求中
    this.pendingRequests.set(requestKey, controller)
  }

  // 取消指定请求
  cancelRequest(requestKey: string): void {
    const controller = this.pendingRequests.get(requestKey)
    if (controller) {
      controller.abort()
      this.pendingRequests.delete(requestKey)
    }
  }

  // 请求完成后移除
  removeRequest(config: any): void {
    const requestKey = this.generateRequestKey(config)
    this.pendingRequests.delete(requestKey)
  }

  // 取消所有待处理请求
  cancelAllRequests(): void {
    this.pendingRequests.forEach((controller) => {
      controller.abort()
    })
    this.pendingRequests.clear()
  }

  // 获取待处理请求数量
  getPendingCount(): number {
    return this.pendingRequests.size
  }
}

// 创建请求取消管理器实例
const cancelManager = new RequestCancelManager()

// 集团参数（groupId）统一注入：配置层/运营层的业务请求都要带上当前集团，后端按它过滤
const GROUP_BUSINESS_PREFIXES = ['/api/clyconfig', '/api/clyops']

// 集团参数豁免清单（部分匹配）：非业务查询不受「无集团就不发」限制
// - envConfig/info：环境/部署形态配置，与集团无关，URL 无 groupId 时也必须能发
// - 适用范围主数据下拉（集团/项目组/业务池/业务项目）：配置入口要建配置必须先能选主数据，
//   主数据全量返回、按类型可配范围即产品口径；真正拦集团的是业务数据查询（计划/体系/账户等列表）。
//   注意：有集团时这些接口仍会带上 groupId（供后端按需过滤），只豁免「无集团就拦截」的门禁。
const GROUP_EXEMPT_URLS = [
  '/api/clyconfig/envConfig/info',
  '/api/clyconfig/group/list',
  '/api/clyconfig/projectGroup/list',
  '/api/clyconfig/project/list',
  '/api/clyconfig/businessPool/list'
]

/** 该请求是否属于需要带集团参数的业务请求 */
const isGroupBusinessRequest = (config: any): boolean => {
  const url: string = config?.url || ''
  if (!GROUP_BUSINESS_PREFIXES.some((prefix) => url.startsWith(prefix))) {
    return false
  }
  return !GROUP_EXEMPT_URLS.some((item) => url.includes(item))
}

/**
 * 「无集团就不给数据」硬门禁开关
 * 外层框架（paascrm 基座）的集团寻址尚未上线（URL 不注入 groupId），
 * 期间硬门禁会拦死全部业务请求阻断联调——2026-09-17 用户裁定先放开：
 * 有集团带参过滤（后端按集团隔离），无集团照常放行（旧行为）。
 * 框架接好集团寻址后置回 true 恢复门禁。
 */
const GROUP_ID_REQUIRED = false

/**
 * 统一注入集团参数：
 * - GROUP_ID_REQUIRED=true 且 URL 无 groupId 时业务请求直接不发起（reject 静默失败，页面呈现空态，不弹全局报错）
 * - 当前门禁关闭期：无 groupId 照常放行不带参（后端不过滤，视同旧行为）
 * - 有 groupId 时：GET 类拼 query、POST 类合并进请求体（同名参数字段以集团为准）
 * 返回 false 表示请求被拦截，不应继续发出
 */
const applyGroupIdToConfig = (config: any): boolean => {
  if (!isGroupBusinessRequest(config)) {
    return true
  }
  const groupId = getCurrentGroupId()
  if (groupId === null) {
    if (!GROUP_ID_REQUIRED) {
      // 框架未接集团寻址期间：无集团照常放行，不拦业务联调
      return true
    }
    // 未在地址栏定位到集团：不发起业务请求，交由页面呈现空态；不弹全局提示避免多接口并发刷屏
    console.warn(`[集团拦截] 地址栏无 groupId，业务请求不发起: ${config.url}`)
    return false
  }
  const method = (config.method || 'get').toLowerCase()
  if (method === 'get' || method === 'delete' || method === 'head' || method === 'options') {
    config.params = { ...(config.params || {}), groupId }
  } else {
    // POST/PUT/PATCH：业务接口均为 JSON 对象体，合并注入集团参数
    config.data = { ...(config.data || {}), groupId }
  }
  return true
}

// 创建axios实例
const service = axios.create({
  // baseURL: import.meta.env.VITE_API_BASE_URL || '',
  timeout: 15000,
  headers: {
    'Content-Type': 'application/json;charset=utf-8'
  }
})

// 请求拦截器
service.interceptors.request.use(
  (config: any) => {
    // 集团参数统一注入：URL 无集团时业务请求直接拦下不发（页面空态），豁免清单内的非业务请求放行
    if (!applyGroupIdToConfig(config)) {
      return Promise.reject({ handled: true, noGroup: true, msg: '未在地址栏定位到集团信息' })
    }

    // 处理请求取消逻辑
    cancelManager.addRequest(config)

    // 全局 Loading：默认开启，可通过 config.showLoading = false 关闭（如轮询、静默请求）
    // 同时排除 LOADING_EXCLUDE_URLS 中配置的接口
    if (shouldShowLoading(config)) {
      loadingManager.open(config.loadingText)
    }

    // 初始化重试次数
    if (config.retry) {
      config._retryCount = 0
    }

    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// 响应拦截器
service.interceptors.response.use(
  (response) => {
    // 请求成功完成，从待处理列表中移除
    cancelManager.removeRequest(response.config)

    // 关闭全局 Loading
    if (shouldShowLoading(response.config)) {
      loadingManager.close()
    }

    const res = response.data

    // 接口异常提示
    if ([1001, 1002, 1003].includes(response.data?.m)) {
      // 清除token，跳转登录页面（本地开发环境跳过）
      if (!import.meta.env.DEV) {
        removeToken()
        location.href = `${import.meta.env.VITE_LOGIN_URL}?callbackUrl=${encodeURIComponent(location.href)}`
      }
    } else {
      if ((response.config as any)?.returnOrg) {
        if(res?.m==1009){
             ElMessage.error(res?.e || '请求错误')
        }
        return response.data
      }
      if (res.d?.bizCode === 1) {
        return res.d
      } else {
        let msg = res.d?.msg || res.e || '请求错误'
        ElMessage.error(msg)
        return Promise.reject({ handled: true, msg: res.d?.msg })
      }
    }
    return Promise.reject(new Error(response.data?.d?.msg || response.data?.d?.Msg || response.data?.msg || response.data?.Msg || response.message || '请求错误'))
  },
  async (error) => {
    const config = error.config

    // 如果是请求被取消，直接返回
    if (error.name === 'AbortError' || error.code === 'ERR_CANCELED') {
      console.log('Request was cancelled:', config?.url)
      // 取消请求也需关闭 loading
      if (shouldShowLoading(config)) {
        loadingManager.close()
      }
      return Promise.reject(error)
    }

    // 请求失败，从待处理列表中移除
    if (config) {
      cancelManager.removeRequest(config)
    }

    // 如果配置了重试，并且是网络错误或超时错误
    if (config && config.retry && (error.code === 'ECONNABORTED' || error.message.includes('Network Error') || error.response?.status >= 500)) {
      // 设置重试计数器
      config._retryCount = config._retryCount || 0

      // 检查是否已经达到最大重试次数
      if (config._retryCount < config.retry) {
        // 增加重试计数
        config._retryCount += 1

        // 创建新的Promise来处理重试延迟
        const delayRetry = new Promise((resolve) => {
          setTimeout(() => {
            console.log(`Retrying request (${config._retryCount}/${config.retry}): ${config.url}`)
            resolve(null)
          }, config.retryDelay || 1000)
        })

        // 等待延迟后重试请求（重试前先关闭当前计数，重试时会重新开启）
        if (shouldShowLoading(config)) {
          loadingManager.close()
        }
        await delayRetry
        return service(config)
      }
    }

    // 关闭全局 Loading
    if (shouldShowLoading(config)) {
      loadingManager.close()
    }

    // 如果重试次数已用完或未配置重试，则返回错误
    return Promise.reject(error)
  }
)

// 导出请求取消管理器，供外部使用
export { cancelManager, loadingManager }

export default service
