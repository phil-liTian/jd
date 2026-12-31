// views/point/list/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
import { getUserExpiredBounsAsync } from '../../../../extra/apis/customV3'
import {
  getUserProjectTypeExpiryAllBonus,
  getUserTotalClearBonus
} from '../../../../extra/apis/user'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      expiredBounsTips: '',
      totalBonus: '0',
      phoneNumber: '',
      bonusHistoryList: [],
      pageIndex: 1,
      pageSize: 10,
      over: false,
      loading: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      activeTab: 'all', // 当前激活的tab: all-全部明细, expiry-即将过期
      expiryBonusList: [], // 即将过期积分列表
      expiryBonusTotal: 0, // 即将过期积分总计
      expiryBonusTotalStr: '0', // 即将过期积分总计字符串
      commercialClearBonus: 0, // 商业清零积分
      residentialClearBonus: 0, // 住宅清零积分
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.checkOBC()
      this.setData({ jifen: getApp().globalData.jifen })
      this.getUserTotalClearBonus() // 获取即将过期积分总数
      this.getUserProjectTypeExpiryBonus() // 获取即将过期积分明细
    },

    checkOBC: function () {
      const requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetMallCard_Encrypt`,
        requestData,
        {
          successCallback: () => {
            this.getBonusTips()
            this.getBonusHistoryList()
          },
          errorCallback: () => {
            var redirect = `${this.domain}a/user/${
              getApp().globalData.mallId
            }/Point/List`
            var obcUrl = `${this.domain}a/user/${
              getApp().globalData.mallId
            }/obc?redirectUrl=${encodeURIComponent(redirect)}`
            common.goRoutePage(obcUrl, 'redirectTo')
          },
        }
      )
    },

    getBonusTips () {
      getUserExpiredBounsAsync().then(res => {
        try {
          // 获取过期积分数据
          const expiredBonusDetails =
            (res.d.bizCode === 1 && res.d.data?.expiredBonusDetails) || []

          // 计算积分总数和过期日期
          let totalBonus = 0
          let expireDate = new Date(
            new Date().getFullYear(),
            11,
            31,
            23,
            59,
            59
          )

          if (expiredBonusDetails.length > 0) {
            // 按过期时间排序，并将00:00:00处理成23:59:59（减1秒）
            const sortedDetails = expiredBonusDetails
              .map(item => {
                const clearTime = new Date(item.clearTime?.replace(/-/g, '/'))
                clearTime.setSeconds(clearTime.getSeconds() - 1) // 减1秒
                return { ...item, clearTime }
              })
              .sort((a, b) => a.clearTime - b.clearTime)

            // 最近过期的日期
            const recentExpireTime = sortedDetails[0].clearTime
            const currentYear = new Date().getFullYear()

            // 如果本年度没有待清零的积分，显示0积分将于当前年份12月31日到期
            if (recentExpireTime.getFullYear() > currentYear) {
              totalBonus = 0
            } else {
              // 本年度有待清零的积分，使用最近过期的日期，累加相同日期的积分
              expireDate = recentExpireTime
              totalBonus = sortedDetails
                .filter(
                  item =>
                    item.clearTime.getTime() === recentExpireTime.getTime()
                )
                .reduce((sum, item) => sum + item.bonus, 0)
            }
          }

          // 设置提示信息
          const expireDateStr = common.dateFormat(
            expireDate,
            'yyyy年MM月dd日 HH:mm:ss'
          )
          const expiredBounsTips = `${common.numSeparateFormat(
            totalBonus
          )}积分将在${expireDateStr}前到期，请尽快使用`

          this.setData({ expiredBounsTips })
        } catch (err) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', err)
        }
      })
    },

    // Tab切换功能
    switchTab: function (e) {
      const tab = e.currentTarget.dataset.tab
      this.setData({
        activeTab: tab,
      })
      this.data.pageIndex = 1
      this.data.over = false
      this.data.hasLoadingText = ''
      this.data.hasNoDataText = ''
      this.data.bonusHistoryList = []

      this.data.over = false
      if (tab === 'all') {
        this.getBonusHistoryList()
      } else {
        this.getUserProjectTypeExpiryBonus()
      }
    },

    // 获取即将过期积分总数
    getUserTotalClearBonus () {
      // 计算下一年的1月1日 00:00:00
      const currentYear = new Date().getFullYear()
      const nextYear = currentYear + 1
      const expiredTime = `${nextYear}-01-01 00:00:00`

      getUserTotalClearBonus({ ExpiredTime: expiredTime })
        .then(res => {
          const totalBonus = res.d?.TotalBonus || 0
          this.setData({
            expiryBonusTotal: totalBonus,
            expiryBonusTotalStr: common.numSeparateFormat(totalBonus),
          })
        })
        .catch(err => {
          console.error('获取即将过期积分总数失败:', err)
          this.setData({
            expiryBonusTotal: 0,
            expiryBonusTotalStr: '0',
          })
        })
    },

    // 获取用户项目类型过期奖励
    getUserProjectTypeExpiryBonus () {
      // 计算下一年的1月1日 00:00:00
      const currentYear = new Date().getFullYear()
      const nextYear = currentYear + 1
      const expiredTime = `${nextYear}-01-01 00:00:00`
      getUserProjectTypeExpiryAllBonus({ ExpiredTime: expiredTime })
        .then(res => {
          if (res.d) {
            const expiryData = res.d

            // 计算商业和住宅的清零积分总和
            const commercialClearBonus = expiryData.reduce((sum, item) => {
              // ProjectType === 1 表示商业
              if (item.ProjectType === 1) {
                return sum + (item.ClearBonus || 0)
              }
              return sum
            }, 0)
          

            const residentialClearBonus = expiryData.reduce((sum, item) => {
              // ProjectType === 2 表示住宅
              if (item.ProjectType === 2) {
                return sum + (item.ClearBonus || 0)
              }
              return sum
            }, 0)

            this.setData({
              commercialClearBonus,
              residentialClearBonus,
              expiryBonusList:
                expiryData?.map(n => {
                  // 处理ExpireTime，减1秒
                  const expireTime = new Date(n.ExpireTime?.replace(/T/g, '')?.replace(/-/g, '/'))
                  expireTime.setSeconds(expireTime.getSeconds() - 1) // 减1秒
                  return {
                    ...n,
                    commercialClearBonus: common.numSeparateFormat(
                      commercialClearBonus
                    ),
                    residentialClearBonus: common.numSeparateFormat(
                      residentialClearBonus
                    ),
                    ExpireTime: common.dateFormat(
                      expireTime,
                      'yyyy-MM-dd HH:mm:ss'
                    ),
                  }
                }) || [],
            })
          }
        })
        .catch(err => {
          console.error('获取即将过期积分失败:', err)
          this.setData({
            expiryBonusList: [],
            commercialClearBonus: 0,
            residentialClearBonus: 0,
          })
        })
    },

    getBonusHistoryList: function () {
      let over = this.data.over
      if (over) {
        return
      }
      this.setData({ loading: true })
      let pageIndex = this.data.pageIndex
      let pageSize = this.data.pageSize
      let bonusHistoryList = this.data.bonusHistoryList
      let loadText = this.data.loadText
      let hasLoadingText = this.data.hasLoadingText
      let hasNoDataText = this.data.hasNoDataText
      const requestData = {
        MallID: getApp().globalData.mallId,
        PageIndex: pageIndex,
        PageSize: pageSize,
      }
      common.invokeAPI(
        `${api.ApiRootUrl_User}Bonus/GetBonusHistoryList`,
        requestData,
        {
          successCallback: res => {
            const result = res.d
            this.setData({
              phoneNumber: result.TelPhone,
              totalBonus: result.TotalBonusStr,
            })
            if (result.GetBonusHistoryList.length < pageSize) {
              over = true
              loadText = '以上为全部'
              hasLoadingText = true
              this.setData({
                over: over,
                loadText: loadText,
                hasLoadingText: hasLoadingText,
                hasNoDataText: false,
              })
              if (result.GetBonusHistoryList.length === 0) {
                if (pageIndex === 1) {
                  hasLoadingText = false
                  hasNoDataText = true
                  this.setData({
                    hasNoDataText: hasNoDataText,
                    hasLoadingText: hasLoadingText,
                  })
                }
                return
              }
            }
            pageIndex += 1
            for (let i in result.GetBonusHistoryList) {
              let desc = result.GetBonusHistoryList[i].Desc
                ? result.GetBonusHistoryList[i].Desc
                : result.GetBonusHistoryList[i].BonusType
              let TotalAmount = common.isNullOrEmpty(
                result.GetBonusHistoryList[i].TotalAmount
              )
                ? ''
                : encodeURIComponent(result.GetBonusHistoryList[i].TotalAmount)
              let PromotionAmount = common.isNullOrEmpty(
                result.GetBonusHistoryList[i].PromotionAmount
              )
                ? ''
                : encodeURIComponent(
                  result.GetBonusHistoryList[i].PromotionAmount
                )
              let ConsumeSkuList = common.isNullOrEmpty(
                result.GetBonusHistoryList[i].ConsumeSkuList
              )
                ? ''
                : JSON.stringify(result.GetBonusHistoryList[i].ConsumeSkuList)
              let data = `BonusType=${encodeURIComponent(
                result.GetBonusHistoryList[i].BonusType
              )}&BonusTime=${encodeURIComponent(
                result.GetBonusHistoryList[i].BonusTime
              )}&Bonus=${encodeURIComponent(
                result.GetBonusHistoryList[i].Bonus
              )}&Desc=${encodeURIComponent(desc)}&Remark1=${encodeURIComponent(
                result.GetBonusHistoryList[i].Remark1
              )}&Remark2=${encodeURIComponent(
                result.GetBonusHistoryList[i].Remark2
              )}&Remark3=${encodeURIComponent(
                result.GetBonusHistoryList[i].Remark3
              )}&Remark4=${encodeURIComponent(
                result.GetBonusHistoryList[i].Remark4
              )}&MallName=${encodeURIComponent(
                result.GetBonusHistoryList[i].MallName
              )}&TotalAmount=${TotalAmount}&PromotionAmount=${PromotionAmount}&ConsumeSkuList=${ConsumeSkuList}`
              result.GetBonusHistoryList[i].url = `${this.domain}a/user/${
                getApp().globalData.mallId
              }/point/listDetails?${data}`
              bonusHistoryList.push(result.GetBonusHistoryList[i])
            }
            this.setData({
              bonusHistoryList: bonusHistoryList,
              loading: false,
              pageIndex: pageIndex,
            })
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },

    call: function () {
      if (!this.data.phoneNumber) return
      wx.makePhoneCall({
        phoneNumber: this.data.phoneNumber,
      })
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      let loading = this.data.loading
      if (loading) {
        return
      }
      this.getBonusHistoryList()
    },
  })
)
