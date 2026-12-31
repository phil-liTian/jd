/**
 * 全局风控弹窗单例（仅 H5）
 *
 * 背景：wxH5LoginPost 等「启动即登录」逻辑在路由守卫 next() 之前触发，
 * 此时目标页面尚未渲染，inset 注入的页面级 <mc-risk-pop ref='GlobalMcRiskPop'>
 * 还没挂载，导致命中风控时拿不到弹窗实例而降级。
 *
 * 方案：用 new Vue() 动态创建一个 mc-risk-pop 实例并挂到 document.body，
 * 脱离 getCurrentPages / 页面 $refs 的依赖，App 启动阶段即可用。
 *
 * 用法：
 *   import { setupGlobalRiskPop, getGlobalRiskPop } from '@/libs/utils/util/global_risk_pop'
 *   setupGlobalRiskPop(Vue, store)  // App 启动时调用一次
 *   const pop = getGlobalRiskPop()  // 返回实例（含 init 方法）或 null
 */
import McRiskPop from '@/components/mc-risk-pop/mc-risk-pop.vue'

let instance = null

/**
 * 初始化全局风控弹窗单例（幂等，重复调用只创建一次）。
 * @param {import('vue').VueConstructor} Vue Vue 构造器
 * @param {Object} store vuex store（组件内部 mapGetters 需要）
 * @returns {Object|null} 组件实例
 */
function setupGlobalRiskPop(Vue, store) {
  // #ifdef H5
  if (instance) {
    return instance
  }
  try {
    const mountNode = document.createElement('div')
    mountNode.id = 'global-risk-pop'
    document.body.appendChild(mountNode)

    const RiskPopCtor = Vue.extend(McRiskPop)
    instance = new RiskPopCtor({ store })
    instance.$mount(mountNode)
    console.log('[global_risk_pop] 全局风控弹窗已挂载', instance)
  } catch (e) {
    console.warn('[global_risk_pop] 全局风控弹窗初始化失败', e)
    instance = null
  }
  return instance
  // #endif

  // #ifndef H5
  return null
  // #endif
}

/**
 * 获取全局风控弹窗单例。
 * @returns {Object|null}
 */
function getGlobalRiskPop() {
  return instance
}

export default { setupGlobalRiskPop, getGlobalRiskPop }
export { setupGlobalRiskPop, getGlobalRiskPop }