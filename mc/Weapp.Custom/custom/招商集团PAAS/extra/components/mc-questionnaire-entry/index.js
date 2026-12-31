import { getAvailableQuestionnaires, buildQuestionnairePluginUrl, QUESTIONNAIRE_PLUGIN, getQuestionnaireProjectId } from '../../apis/questionnaire'

const common = require('../../../utils/common.js')

/* 联调诊断开关：true 时组件在挂载 / 拿到接口数据时各打一条日志（只打 type、ProjectId、是否已登录、问卷条数，
   不含任何 token / 插件页 URL），用来定位「卡片不出现、Network 里也没有请求」到底是哪一步断的：
   连 attached 那行都没有 = 组件根本没挂载（页面 wxml / 全局注册 / 没编译到）；
   有 attached 但没有后面的接口返回 = 请求没发出去或被拦了，紧接着的失败日志会写原因。
   ⚠️ 上线前置 false */
const QUESTIONNAIRE_DEBUG = false

/**
 * 结果页问卷入口（入口 A）
 * 用法：<mc-questionnaire-entry type="card_opening_result" />
 *   拍照/扫码积分结果页额外传 shopId
 * 接口返回空问卷列表或调用异常时，组件静默不渲染，不阻塞结果页主流程
 */
Component({
  /**
   * 外部样式类：结果的每个页面上下留白都不一样，所以组件自身不写纵向 margin，
   * 由调用方传一个类名（如 q-entry-ext="q-entry-slot"），在页面 wxss 里定义 margin；
   * 这个类挂在下面 wxml 的根节点上，根节点带 wx:if="{{show}}"，所以没问卷时留白跟着一起消失
   */
  externalClasses: ['q-entry-ext'],
  properties: {
    // 成功弹窗比独立结果页窄，卡片使用容器宽度
    compact: { type: Boolean, value: false },
    // 弹窗与问卷卡片的间距，仅紧凑布局使用
    gap: { type: String, value: '30rpx' },
    // 触点类型，取值见 extra/apis/questionnaire.js 的 QUESTIONNAIRE_TYPE
    type: { type: String, value: '' },
    // 项目 ID，缺省用当前商场的 mallId（问卷平台的项目 ID 与 mallId 一致）
    projectId: { type: String, value: '' },
    // 商铺 ID，仅拍照/扫码积分结果页需要
    shopId: { type: String, value: '' },
  },
  data: {
    show: false,
    current: 0,
    questionnaires: [],
    defaultTitle: '填写问卷，赢奖品',
    defaultDesc: '你的反馈对我们很重要！',
  },
  lifetimes: {
    attached () {
      // 挂载先打一条：这条日志本身就是「组件有没有被页面挂上」的判据
      this.debugLog('attached')
      this.fetchQuestionnaires()
    },
    detached () {
      // 组件已销毁时不再重试
      this._destroyed = true
    },
  },
  methods: {
    // 拉取当前会员在该触点下的可用问卷
    // 结果页冷启动时登录态（auth 链的静默登录）常晚于组件 attached，所以不拿登录态当门槛：
    // 先请求，遇到登录态未就绪再隔一会儿重试，最多 3 次（≈1.2s + 2.4s）；
    // 接口层在本地没有登录态时是直接抛错、不发请求的（发了会被公共请求层清 cookie 并跳授权页）
    async fetchQuestionnaires (attempt = 0) {
      const type = this.data.type
      if (!type) return
      try {
        this.applyEntry(await getAvailableQuestionnaires(this.buildParams()))
      } catch (e) {
        const message = (e && e.message) || ''
        // 第一次失败就立刻打一条：「卡片没出现」时如果控制台什么都没有，联调根本无从下手
        if (attempt === 0) console.warn('[mc-questionnaire-entry] 取问卷入口失败：' + message)
        // 登录态未就绪不算业务错误，稍后重试一次多半就好了
        if (attempt < 2 && !this._destroyed && /token|登录|过期/i.test(message)) {
          setTimeout(() => this.fetchQuestionnaires(attempt + 1), 1200 * (attempt + 1))
          return
        }
        // 静默降级：不展示组件，不阻塞结果页主流程
        if (attempt > 0) console.warn('[mc-questionnaire-entry] 放弃展示问卷入口：' + message)
      }
    },
    // 桥接接口入参：MallID 由 instance 注入，ProjectId 缺省用当前商场的 mallId
    buildParams () {
      const params = {
        Type: this.data.type,
        ProjectId: String(this.data.projectId || getQuestionnaireProjectId()),
      }
      if (this.data.shopId) params.ShopId = this.data.shopId
      return params
    },
    // 联调诊断：只打入口参数与登录态，不打任何密钥
    debugLog (stage) {
      if (!QUESTIONNAIRE_DEBUG) return
      const params = this.buildParams()
      console.log(
        '[mc-questionnaire-entry] ' + stage +
        ' type=' + params.Type +
        ' ProjectId=' + params.ProjectId +
        ' 已登录=' + (common.isLogin ? !!common.isLogin() : 'unknown')
      )
    },
    // 渲染入口卡片：空列表属正常业务态（当前会员无可用问卷），静默不展示
    applyEntry (entry) {
      const questionnaires = (entry && entry.questionnaires) || []
      this.debugLog('接口返回 ' + questionnaires.length + ' 份问卷')
      if (!questionnaires.length) return
      this.entry = {
        baseUrl: entry.baseUrl,
        temporaryToken: entry.temporaryToken,
        memberId: entry.memberId,
      }
      this.setData({ questionnaires, show: true })
    },
    onSwiperChange (e) {
      this.setData({ current: e.detail.current })
    },
    // 去填写：跳第三方插件填写页，4 个必填参数由 buildQuestionnairePluginUrl 逐个 encodeURIComponent
    onFill (e) {
      const index = Number(e.currentTarget.dataset.index) || 0
      const item = this.data.questionnaires[index]
      if (!item || !this.entry) return
      // 使用加载卡片时取得的同一个 Token 和选中的问卷完成插件流转。
      const url = buildQuestionnairePluginUrl(QUESTIONNAIRE_PLUGIN.FILL_PAGE, {
        baseUrl: this.entry.baseUrl,
        temporaryToken: this.entry.temporaryToken,
        memberId: this.entry.memberId,
        // 问卷 id 的参数名以插件实际校验的为准：ruleId
        //（接入文档里的 questionnaireId 已废弃，报错文案为「缺少或格式错误的页面参数：baseUrl、temporaryToken、ruleId」）
        ruleId: item.id,
      })
      wx.navigateTo({
        url,
        fail (err) {
          console.warn('[mc-questionnaire-entry] 打开插件页失败', (err && err.errMsg) || '')
          common.showToast('问卷打开失败，请稍后重试')
        },
      })
    },
  },
})
