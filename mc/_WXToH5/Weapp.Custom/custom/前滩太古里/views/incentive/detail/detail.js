const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const IncentiveDesc = require('../utils/IncentiveDesc')
const CouponType = require('../utils/CouponType')
import getDataByTemplate2 from '../../../extra/extraUtils/getDataByTemplate2'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // 表格对象
    dataTableObj: {
      pageNum: 1,
      pageSize: 10,
      total: 0,
      list: [],
    },
    // 列表滚动loading
    listLoading: false,
    // 列表是否加载完
    listFinished: false,

    // 是否登录
    isLogin: false,

    // 满赠ID
    id: '',
    // 满赠基础信息
    baseInfo: {},
    // 参与商场 - 是否显示展开按钮
    joinMallIsShowExpand: false,
    // 参与商场 - 是否展开
    joinMallIsExpand: false,
    // 参与商户 - 是否显示展开按钮
    joinShopIsShowExpand: false,
    // 参与商户 - 是否展开
    joinShopIsExpand: false,
    // 满足条件的消费信息
    meetConditionConsumeInfo: null,

    domain: getApp().globalData.domain,
    mid: getApp().globalData.mallId,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  async onLoad (options) {
    /* 参与商户配置 */
    this.getCustomShopConfig()
    const isLogin = common.isLogin()
    const id = options.ibrID
    this.setData({
      isLogin,
      id,
    })
    this.getBaseInfo()
    if (isLogin) {
      await this.getMeetCondition()
      this.searchList()
    } else {
      this.searchList()
    }
  },
  getCustomShopConfig () {
    getDataByTemplate2('incentiveShopConfig', this.options.ibrID, ['shopConfig']).then(res => {
      this.setData({
        isCustomDetail: res.hasOwnProperty('show'),
      })
      if(!res.show) {
        return
      }
      const config = res.list[0] || {}
      this.setData({
        customShopConfig: config,
      })
    })
  },
  // 上拉加载
  onReachBottom () {
    if (!this.data.listFinished) {
      this.setData({
        listLoading: true,
      })
      this.searchList()
    }
  },

  // 查询基础信息
  getBaseInfo () {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/IncentiveInfo/GetIncentiveBaseInfoByID?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          res.d.beginTime = common.dateFormat(res.d.EnableBeginTime, 'yyyy.MM.dd HH:mm:ss')
          res.d.endTime = common.dateFormat(res.d.EnableEndTime, 'yyyy.MM.dd HH:mm:ss')
          that.setData({
            baseInfo: res.d,
          })
          // 关联埋点
          const _sa = that.data._sa
          that.setData({
            '_sa': {
              ..._sa,
              tit: res.d.Name,
              id: res.d.ID,
            },
          })
          wx.nextTick(async () => {
            // 计算得出 参与商场 - 是否显示展开按钮
            const mallBodyHeight = (await common.queryElementInfoSync('#mallBody', that))?.height
            // 计算得出 参与商户 - 是否显示展开按钮
            const shopBodyHeight = (await common.queryElementInfoSync('#shopBody', that))?.height

            that.setData({
              joinMallIsShowExpand: mallBodyHeight >= 100,
              joinShopIsShowExpand: shopBodyHeight >= 100,
            })
          })
        }
      },
    })
  },

  // 查询满足条件的消费信息
  getMeetCondition () {
    return new Promise((resolve) => {
      const that = this
      const para = {
        MallID: getApp().globalData.mallId,
        IBRID: this.data.id,
      }
      common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/IncentiveInfo/GetMeetConditionByIBRID?_type=3`, para, {
        successCallback: function (res) {
          if (res.d) {
            if (!res.d.HasCurrentDayLimitAdvenceRule) {
              // 计算规则
              if (res.d.IsActivityHeapConsume) {
                res.d.AHCDesc = ''
              }
              if (res.d.IsEverydayHeapConsume) {
                res.d.AHCDesc = '单日最高'
              }
              if (res.d.IsSingleConsume) {
                res.d.AHCDesc = '单笔最高'
              }
              // 计算方式
              // 按消费额度
              if (res.d.IsConsumeQuota) {
                // 按消费金额
                if (res.d.IsConsumeMoney) {
                  res.d.ConsumeQuotaValue = res.d.ConsumeMoney // 消费额度值
                  res.d.ConsumeQuotaDesc = '元' // 消费额度单位
                  res.d.unitDesc = '消费' // 单位延展描述
                }
                // 按消费积分
                if (res.d.IsConsumeScore) {
                  res.d.ConsumeQuotaValue = res.d.ConsumeScore // 消费额度值
                  res.d.ConsumeQuotaDesc = '积分' // 消费额度单位
                  res.d.unitDesc = '积分' // 单位延展描述
                }
              }
            }
            that.setData({
              meetConditionConsumeInfo: res.d,
            })
          }
          resolve()
        },
        errorCallback: function (res) {
          console.log(res)
          resolve()
        },
      })
    })
  },

  // 查询活动规则
  searchList () {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.id,
      ConsumeMoney: this.data.meetConditionConsumeInfo?.ConsumeMoney || 0,
      ConsumeScore: this.data.meetConditionConsumeInfo?.ConsumeScore || 0,
      ConsumeNumber: this.data.meetConditionConsumeInfo?.ConsumeNumber || 0,
      PageIndex: this.data.dataTableObj.pageNum++,
      PageSize: this.data.dataTableObj.pageSize,
    }
    this.setData({
      ['dataTableObj.pageNum']: this.data.dataTableObj.pageNum,
    })
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/IncentiveInfo/GetIARListByIBRID?_type=3`, para, {
      successCallback: function (res) {
        that.setData({
          listLoading: false,
        })
        if (res.d && res.d.length) {
          // 已加载列表长度作为编号偏移，翻页后继续累加而非从 1 重新开始
          const offset = that.data.dataTableObj.list.length
          const totalCount = offset + res.d.length
          res.d = res.d.map((item, index) => {
            item.isExpand = totalCount === 1
            item.ruleName = `活动规则${totalCount > 1 ? offset + index + 1 : ''}：${item.Name}`
            item.joinCondition = IncentiveDesc.JoinConditionDesc(item)
            item.joinTimes = IncentiveDesc.JoinCountLimitDesc(item.JoinCountLimit, item.JoinLimitCount)
            if (item.IsSendCoupon) {
              item.JoinCouponList = item.JoinCouponList ? item.JoinCouponList.map((ktem) => {
                ktem.couponTypeShortName = CouponType.getDesc(ktem.Type)
                ktem.couponTypeClassName = CouponType.getClass(ktem.Type)
                return ktem
              }) : []
            }
            item.btnDisabled = false
            item.btnName = '立即参与'
            return item
          })
          let list = []
          if (that.data.dataTableObj.pageNum === 2) {
            list = res.d
          } else {
            list = that.data.dataTableObj.list.concat(res.d)
          }
          that.setData({
            ['dataTableObj.list']: list,
          })
        } else {
          // 数据全部加载完成
          that.setData({
            listFinished: true,
          })
        }
      },
      errorCallback: function (res) {
        console.log(res)
        that.setData({
          listLoading: false,
        })
      },
    })
  },

  // 参与商场收起/展开
  handleJoinMallToggle () {
    this.setData({
      joinMallIsExpand: !this.data.joinMallIsExpand,
    })
  },

  // 参与商户收起/展开
  handleJoinShopToggle () {
    this.setData({
      joinShopIsExpand: !this.data.joinShopIsExpand,
    })
  },

  // 活动规则面板toggle
  handleRuleToggle (e) {
    const { index } = e.currentTarget.dataset
    this.setData({
      [`dataTableObj.list[${index}].isExpand`]: !this.data.dataTableObj.list[index].isExpand,
    })
  },

  // 打开额外参与机会弹窗
  handleExtraModal () {
    wx.showModal({
      title: '额外参与机会说明',
      content: this.data.baseInfo.ExtraChanceExplain,
      showCancel: false,
      confirmText: '好的',
    })
  },

  // 立即参与
  handleJoin (e) {
    const that = this
    const { item, index } = e.currentTarget.dataset
    if (item.btnDisabled) {
      return
    }
    // 未登录时，先去登录
    if (!this.data.isLogin) {
      wx.showModal({
        title: '提示',
        content: '请先登录',
        success: (res) => {
          if (res.confirm) {
            common.goAuthPage(that.pageUrl)
          }
        },
      })
      return
    }
    // 立即参与验证
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.id,
      IARID: item.ID,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/order/ConfirmCheck?_type=3`, para, {
      successCallback: function (res) {
        const url = `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}/order/confirm?ibrID=${that.data.id}&iarID=${item.ID}&ruleName=${encodeURIComponent(item.ruleName)}&userBonus=${res.d.UserBonus}`
        common.goRoutePage(url)
      },
      errorCallback: function (res) {
        console.log(res)
        switch (res.m) {
          case 6009: // 不满足会员等级要求
            wx.showModal({
              title: '参与失败',
              content: `本次活动${item.JoinCardTypeDesc}参与哦`,
              showCancel: false,
            })
            break
          case 6006: // 积分不足
            wx.showModal({
              title: '参与失败',
              content: '当前会员卡可用积分不足',
              showCancel: false,
            })
            break
          case 6018: // 剩余名额为0
          console.log('000000')
            wx.showModal({
              title: '参与失败',
              content: '活动太火爆，已经被领光光啦，下次再来吧！',
              showCancel: false,
            })
            that.data.dataTableObj.list[index].btnName = '已抢光'
            break
          case 6030: // 没有参与机会
            wx.showModal({
              title: '参与失败',
              content: '你没有参与机会了',
              showCancel: false,
            })
            that.data.dataTableObj.list[index].btnName = '没有参与机会了'
            break
          case 6020: // 未开始
            wx.showModal({
              title: '参与失败',
              content: '抱歉，当前满赠还未正式开始，请等正式开始后再来参与吧！',
              showCancel: false,
            })
            that.data.dataTableObj.list[index].btnName = '未开始'
            break
          case 6021: // 已抢光
            wx.showModal({
              title: '参与失败',
              content: '抱歉，当前满赠已结束，下次请赶早！',
              showCancel: false,
            })
            that.data.dataTableObj.list[index].btnName = '已抢光'
            break
          default:
            if (!common.isNullOrEmpty(res.e)) {
              wx.showModal({
                title: '参与失败',
                content: res.e,
                showCancel: false,
              })
            }
            break
        }
        that.data.dataTableObj.list[index].btnDisabled = true
        that.setData({
          ['dataTableObj.list']: that.data.dataTableObj.list,
        })
      },
    })
  },
}))