import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { goRoutePage } from '../../../utils/route/route.js'
import { AUTH_STATUS, historyStatusText, historyStatusColor, popupStatusText, historySubtitle } from '../auth.config'
import { getHistory } from '../api'

// 认证类型中文标题映射
const authTypeTitleMap = {
  ruianOwner: '瑞安业主认证',
  ruianOffice: '瑞安办公认证',
  nearbyOffice: '周边办公认证',
}

Page(
  build({
    data: {
      navbarHeight: 0,
      records: [],
      loading: true,
      // 状态弹窗
      popupVisible: false,
      popupData: null,
    },

    onLoad() {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      this.setData({ navbarHeight })
      this.fetchHistory()
    },

    async fetchHistory() {
      this.setData({ loading: true })
      try {
        const res = await getHistory()
        const list = (res && res.d && res.d.data) || []
        const records = list.map((item) => ({
          typeName: authTypeTitleMap[item.authType] || item.authType || '未知认证',
          authType: item.authType,
          date: item.applyTime || '',
          status: item.status,
          statusText: historyStatusText[item.status] || '',
          statusColor: historyStatusColor[item.status] || '#979797',
          isRejected: item.status === AUTH_STATUS.REJECTED,
          // 弹窗专用字段
          popupStatusText: popupStatusText[item.status] || '',
          popupStatusColor: historyStatusColor[item.status] || '#979797',
          subtitle: historySubtitle[item.status] || '',
          // 提交信息（兼容 camelCase / PascalCase）
          officeBuilding: item.officeBuilding || item.OfficeBuilding || '',
          companyName: item.companyName || item.CompanyName || '',
          // 驳回理由
          rejectReason: item.rejectReason || item.RejectReason || '',
          // 上传的名片图片（格式化 URL）
          cardImage: (() => {
            const img = item.cardImage || item.CardImage || ''
            if (!img) return ''
            return img.startsWith('http') ? img : common.formatImgUrl(img)
          })(),
        }))
        this.setData({ records, loading: false })
      } catch (e) {
        this.setData({ records: [], loading: false })
      }
    },

    // 点击历史记录，弹出状态详情弹窗
    onRecordTap(e) {
      const { index } = e.currentTarget.dataset
      const record = this.data.records[index]
      if (!record) return
      this.setData({ popupVisible: true, popupData: record })
    },

    // 关闭弹窗
    onPopupClose() {
      this.setData({ popupVisible: false })
    },

    // 阻止弹窗内容区域点击冒泡到遮罩
    onStopPropagation() {},

    // 弹窗内重新申请
    onPopupReapply() {
      const record = this.data.popupData
      if (!record) return
      // action 埋点：重新申请
      common.saAddEventArg({
        eventarg: '89bbfd',
        refid: '',
        reftit: record.typeName,
      })
      // 跳转到认证表单页
      const { mallId, domain } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/communityAuth/form?type=${record.authType}`
      this.setData({ popupVisible: false })
      goRoutePage(url)
    },
  }),
)
