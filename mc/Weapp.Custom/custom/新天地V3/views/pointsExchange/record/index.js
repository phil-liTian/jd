const master = require('../../../utils/app/master.js')
import { getExchangeRecordList, getExchangeRule } from '../../../extra/apis/pointsExchange'
import { getUserExpiredBonus } from '../../../extra/apis/user/index'
import { getMall } from '../../../extra/apis/common'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'

Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      list: [],
      pageSize: 10,
      pageIndex: 1,
      originPoints: 0, // 可用瑞安荟积分（转出积分余额）
      expireTip: '', // 积分到期提醒文案
      phoneNumber: '', // 客服电话
    },

    onLoad () {
      this.getListInit()
      this.loadRule()
      this.loadExpiredTip()
      this.loadMallPhone()
    },

    // 获取积分转换规则 → 取 remainPoint 作为可用瑞安荟积分
    loadRule () {
      const { mallId } = getApp().globalData
      getExchangeRule({ MallID: mallId })
        .then(res => {
          if (res.d && res.d.bizCode === 1 && res.d.data) {
            const rule = res.d.data
            this.setData({
              originPoints: rule.remainPoint != null ? rule.remainPoint : 0,
            })
          }
        })
        .catch(() => {})
    },

    // 过期积分提醒 → ExpiredBounsTips（去掉时分秒，仅展示到日）
    loadExpiredTip () {
      getUserExpiredBonus()
        .catch(err => {
          console.error('[record] getUserExpiredBonus 失败', err)
          return null
        })
        .then(res => {
          let tip = res && res.d && res.d.ExpiredBounsTips
          if (tip) {
            tip = tip.replace(/\s+\d{1,2}:\d{2}(:\d{2})?/g, '')
            this.setData({ expireTip: tip })
          }
        })
    },

    async getListApi (params) {
      const { mallId } = getApp().globalData
      const { pageSize, pageIndex } = params
      const res = await getExchangeRecordList({
        MallID: mallId,
        pageSize,
        pageIndex,
      })
      if (res.d && res.d.bizCode === 1 && res.d.data) {
        return res.d.data.data || []
      }
      return []
    },

    // 获取商场信息 → 取客服电话
    loadMallPhone () {
      getMall()
        .then(res => {
          const tel = res && res.d && res.d.Telphone
          if (tel) this.setData({ phoneNumber: tel })
        })
        .catch(() => {})
    },

    // 联系客服（拨打客服电话）
    onServiceTap () {
      if (!this.data.phoneNumber) return
      wx.makePhoneCall({ phoneNumber: this.data.phoneNumber })
    },
  })
)
