// components/mc-popjifen/mc-popjifen.js
import common from '../../utils/common.js'
const routeConfigs = require("../../utils/route/routeConfig.js")
const { getMiniOpenIdSync } = require("../../utils/app/basicData")

Component({
  data: {
    showModal: false,
    popupPhoto: '',
    keyName: '_pop_jifen_key',
  },
  pageLifetimes: {
    show() {
      if (common.isLogin()) {
        this.filterPage()
      }
    },
  },
  methods: {
    filterPage() {
      let routeConfig = [];
      for (const business in routeConfigs) {
        try {
          for (const item in routeConfigs[business]) {
            routeConfig = routeConfig.concat(routeConfigs[business][item]);
          }
        } catch (e) {
          console.error(e);
        }
      }
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : '';
      if (currentPage.pageUrl) {
        const fiterItem = routeConfig.filter(item => item.meta?.showPopJifen)
        const isMatch = fiterItem.find(item => new RegExp(item.rule, "i").exec(currentPage.pageUrl))
        if (isMatch) {
          this.checkOpen({ pageType: isMatch.meta.showPopJifen })
        }
      }
    },
    checkOpen(options) {
      const data = JSON.parse(common.getCookie(this.data.keyName) || '{}')

      const dayStartTime = new Date(common.dateFormat(new Date(), 'yyyy/MM/dd')).getTime() // 当天开始时间
      const showTime = new Date().getTime() // 当前时间
      const mid = getApp().globalData.mallId // 商场

      const lastDayStartTime = data.lastDayStartTime || 0 // 上一次，当天开始时间
      const lastShowTime = data.lastShowTime || 0 // 上一次，当天最后一次显示时间
      const lastMid = data.lastMid || 0 // 商场
      const intervalTime = 30 * 60 * 1000 // 一天显示2次，显示间隔30分钟

      // 隔天 或 切换商场
      const isNextDay = (dayStartTime !== lastDayStartTime && data.times && dayStartTime - lastShowTime > intervalTime) || mid !== lastMid

      if (!data.times || isNextDay) {
        // 显示第1次
        this.showPopUp({
          times: 1,
          dayStartTime,
          showTime,
          ...options
        })
      } else if (data.times === 1) {
        // 间隔30分钟及以上显示第2次
        if (showTime - lastShowTime >= intervalTime) {
          this.showPopUp({
            times: 2,
            dayStartTime,
            showTime,
            ...options
          })
        }
      }
    },
    async showPopUp(options) {
      const { times, dayStartTime, showTime, ...params } = options
      const { isOpen, imgUrl } = await this.getConfig(params)
      if (isOpen) {
        this.setData({
          showModal: true,
          popupPhoto: imgUrl ? common.formatImgUrl(imgUrl, null, null, 3, 100, "_raw") : 'https://i1.mallcoo.cn/sp_mall/75a6d04c-2a15-4b77-9f65-89f7f4eb8118.png',
        })
        common.setCookie(this.data.keyName, JSON.stringify({
          times,
          lastDayStartTime: dayStartTime,
          lastShowTime: showTime,
          lastMid: getApp().globalData.mallId,
        }))
      }
    },
    getConfig(params) {
      return new Promise(async (resolve) => {
        let miniOpenId = ''
        const { mallId, appId, domain } = getApp().globalData
        const { pageType } = params
        try {
          miniOpenId = await getMiniOpenIdSync()
        } catch (e) { }

        common.invokeAPI(
          domain + 'api/businesscircle/OfflineAccount/QueryUserPointCommitStatus',
          {
            OffLinePayChannel: 5,
            ChannelUserId: miniOpenId,
            MallId: mallId,
            AppId: appId,
            PageType: pageType,
          },
          {
            successCallback: (res) => {
              if (res.m === 1) {
                if (!common.isNullOrEmpty(res.d)) {
                  resolve({ isOpen: res.d.IsHasPendingPoint, imgUrl: res.d.BonusRemindPopupPhoto || '' })
                }
              }
            },
            errorCallback: () => { }
          })
      })
    },
    handleClose() {
      this.setData({
        showModal: false,
      })
    },
    gotoJinfen() {
      this.setData({
        showModal: false,
      })
      // 跳转积分补录页面
      common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/businessCircle`)
    },
    preventTouchMove() {

    }
  }
})
