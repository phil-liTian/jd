import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { goRoutePage } from '../../../utils/route/route.js'
import { AUTH_STATUS } from '../auth.config'
import { getStatusList, getConfigList } from '../api'
import { getUserTagList } from '../../../extra/apis/memberTag'

Page(
  build({
    data: {
      navbarHeight: 0,
      // 后端配置的卡片列表
      configList: [],
      // nearbyOffice 类型的认证状态
      nearbyOfficeStatus: AUTH_STATUS.NONE,
      // 是否被驳回
      isRejected: false,
      // 是否认证中
      isReviewing: false,
      // 是否已认证
      isApproved: false,
      loading: true,
    },

    onLoad() {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      this.setData({ navbarHeight })
      this.fetchData()
    },

    onShow() {
      // 从表单页返回时刷新
      if (!this.data.loading) {
        this.fetchData()
      }
    },

    async fetchData() {
      this.setData({ loading: true })
      try {
        // 并行请求配置列表和状态列表
        const [configRes, statusRes] = await Promise.all([
          getConfigList(),
          getStatusList().catch(() => ({ d: { data: [] } })),
        ])

        const configList = (configRes && configRes.d && configRes.d.data && configRes.d.data.list) || []
        const statusList = (statusRes && statusRes.d && statusRes.d.data) || []

        // 构建 authType -> statusItem 映射（现在只有 nearbyOffice）
        const statusMap = {}
        statusList.forEach(item => {
          statusMap[item.authType] = item
        })

        const nearbyOfficeItem = statusMap['nearbyOffice'] || {}
        const nearbyOfficeStatus = nearbyOfficeItem.status != null ? nearbyOfficeItem.status : AUTH_STATUS.NONE

        // GetStatusList 中 status=0 可能是「从未提交」也可能是「已认证通过」,
        // 需结合 auditTime 判断：有 auditTime 且非驳回 = 已认证
        const isApproved =
          nearbyOfficeStatus === AUTH_STATUS.NONE &&
          !!nearbyOfficeItem.auditTime

        this.setData({
          configList,
          nearbyOfficeStatus,
          isRejected: nearbyOfficeStatus === AUTH_STATUS.REJECTED,
          isReviewing: nearbyOfficeStatus === AUTH_STATUS.REVIEWING,
          isApproved,
          loading: false,
        })
      } catch (e) {
        this.setData({
          configList: [],
          nearbyOfficeStatus: AUTH_STATUS.NONE,
          isRejected: false,
          isReviewing: false,
          isApproved: false,
          loading: false,
        })
      }
    },

    async onCardTap(e) {
      const { type, url } = e.currentTarget.dataset
      // action 埋点：点击卡片
      common.saAddEventArg({
        eventarg: '89bbfd',
        refid: type,
        reftit: '',
      })

      if (type === 'nearbyOffice') {
        // INNO办公用户禁止认证周边办公（仅需 BI 标签判断，不拉会员标签）
        try {
          const biRes = await getUserTagList({ group: true })
          const biList = (biRes && biRes.d && biRes.d.bizCode === 1 && biRes.d.data) || []
          const isInnoOffice = biList.some(item => item && item.tag_name === 'INNO办公用户')
          if (isInnoOffice) {
            wx.showToast({ title: '您已是瑞安办公用户，无需认证周边办公', icon: 'none' })
            return
          }
        } catch (err) {
          console.error('[communityAuth] getUserTagList 失败', err)
        }
        // 跳转到认证表单页
        const { mallId, domain } = getApp().globalData
        const formUrl = `${domain}a/custom/${mallId}/communityAuth/form?type=${type}`
        goRoutePage(formUrl)
      } else if (type === 'poster' && url) {
        // 海报卡片：解析 URL 占位符后跳转
        const resolvedUrl = common.matchUrl(url)
        goRoutePage(resolvedUrl)
      }
    },

    onHistoryTap() {
      const { mallId, domain } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/communityAuth/history`
      goRoutePage(url)
    },
  }),
)
