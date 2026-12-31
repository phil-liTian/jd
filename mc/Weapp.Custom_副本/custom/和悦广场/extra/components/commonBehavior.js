import common from '../../utils/common'
import { requestSubscribeMessage } from '../../utils/page/msgTemplate.js'
import { dealWidthImage } from '../extraUtils/extraUtils'
import { getForOpenCard } from '../apis/user'
function setUrl () {
  const { domain, mallId } = getApp().globalData
  return {
    obcUrl: `${domain}a/user/${mallId}/obc?successBackUrl=`,
    selectInterest: `${domain}a/custom/${mallId}/sns/selectInterest?successBackUrl=`,
  }
}
export default Behavior({
  ...common,
  data: {
    jifen: getApp().globalData.jifen,
    ...(function setBarHeight () {
      const statusBarHeight = getApp().globalData.statusBarHeight
      return {
        navigationBarHeight: statusBarHeight + 44,
        statusBarHeight,
        /* 分享朋友圈头部高度 */
        shareFriendTopHeight: Math.max(statusBarHeight, 60),
      }
    })(),
    IsRegisterOpenCard: false,
    ...setUrl(),
  },
  methods: {
    setShare (item) {
      this.data.shareObjItem = item
    },
    dealWidthImage,
    loop () {},
    getUid () {
      return common.getCookie('_uid') || ''
    },
    async getForOpenCard () {
      if (this.data.IsRegisterOpenCard) {
        return true
      }
      const res = await getForOpenCard({})
      const IsOpenCard = !!res?.d?.CardNo
      this.data.IsRegisterOpenCard = IsOpenCard
      return IsOpenCard
    },
    getCurrentUrl () {
      const list = getCurrentPages()
      const currentPageItem = list[list?.length - 1]
      return decodeURIComponent(decodeURIComponent(currentPageItem?.options.pageUrl || currentPageItem?.pageUrl))
    },
    // 跳转链接
    async gotoPage (e) {
      const { url, check, routetype } = e.currentTarget.dataset
      const currentUrl = this.getCurrentUrl()
      if (currentUrl?.replace(/[^\d]+\d{5}/, '') === url?.replace(/[^\d]+\d{5}/, '')) {
        return
      }
      // if (check === 'oc') {
      //   if (common.isLogin()) {
      //     const IsRegisterOpenCard = await this.getForOpenCard()
      //     if (!IsRegisterOpenCard) {
      //       // common.goRoutePage(`${this.data.obcUrl}${encodeURIComponent(this.data.selectInterest) + encodeURIComponent(url)}`)
      //       common.goRoutePage(`${this.data.obcUrl}${encodeURIComponent(url)}`, routetype)
      //       return
      //     }
      //   } else {
      //     // common.goAuthPage(`${this.data.selectInterest}${encodeURIComponent(url)}`)
      //     common.goAuthPage(url)
      //     return
      //   }
      // }
      if (url) {
        common.goRoutePage(url, e.currentTarget.dataset.type || routetype || 'navigateTo')
      }
    },
    goBack () {
      if (getCurrentPages().length === 1) {
        // 说明当前是第一页
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    async tapProxy (e) {
      const { check, url } = e.currentTarget.dataset
      if (check === 'oc') {
        if (common.isLogin()) {
          const IsRegisterOpenCard = await this.getForOpenCard()
          if (!IsRegisterOpenCard) {
            // common.goRoutePage(`${this.data.obcUrl}${encodeURIComponent(this.data.selectInterest) + encodeURIComponent(url)}`)
            common.goRoutePage(`${this.data.obcUrl}${encodeURIComponent(url)}`)
            return
          }
        } else {
          // common.goAuthPage(`${this.data.selectInterest}${encodeURIComponent(url)}`)
          common.goAuthPage(url)
          return
        }
      }
      if (e.currentTarget.dataset) {
        // 动作埋点
        if (e.currentTarget.dataset.eventarg) {
          try {
            common.saAddEventArg(e.currentTarget.dataset)
          } catch (ex) {
            console.log(ex)
          }
        }
        // 消息订阅
        if (e.currentTarget.dataset.msgkey) {
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) {
            console.log(ex)
          }
        } else {
          var tap = e.currentTarget.dataset.tap || 'gotoPage'
          this[tap].call(this, e)
        }
      }
    },
  },
})
