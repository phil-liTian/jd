const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { getUserAndMallCard, getModulesByName } from '../../../extra/apis/common'
import { getHomeInfo, doExchangeBonus } from '../../../extra/apis/user/pointTransfer'
function initData () {
  const { domain, mallId, statusBarHeight,jifen } = getApp().globalData
  return {
    navigationBarHeight: statusBarHeight + 44,
    recordUrl: `${domain}a/custom/${mallId}/pointsTransfer/record`,
    jifen,
  }
}
Page(
  master.build({
    data: {
      isShowChangeMall: false,
      isFirst: true,
      inputValue: '',
      /* 比例 */
      exchangeProportion: 10,
      remainingQuota: 0,
      ...initData(),
    },
    autologinCallback (isShowChangeMall = true) {
      if (common.isLogin()) {
        if (this.options.isSelected !== '1') {
          this.setData({
            isShowChangeMall: isShowChangeMall && true,
          })
        }
        
        this.getHomeInfo()
        this.getUserAndMallCard()

      } else {
        const { domain, mallId } = getApp().globalData
        common.goAuthPage(`${domain}a/custom/${mallId}/pointsTransfer/index`)
      }
    },
    onShow () {
      if (this.data.isFirst) {
        this.data.isFirst = false
        return
      }
      this.autologinCallback(false)
    },
    onLoad () {
      this.getModulesByName()
    },
    getModulesByName () {
      getModulesByName({
        templateName: '招商积分兑换',
      }).then(res => {
        if (!res?.d?.data) {
          return
        }
        const adImage = res?.d?.data?.[0]?.elementList?.[0]?.property?.image?.value
        const adImageUrl = res?.d?.data?.[0]?.elementList?.[0]?.linkConfig?.url
        this.setData({ adImage, adImageUrl })
      })
    },
    inputChange (e) {
      const { value } = e.detail
      const { remainingQuota } = this.data
      this.setData({
        inputValue: value === '' ? '' : Math.max(Math.min(value, remainingQuota), 0),
      })
    },
    getUserAndMallCard () {
      getUserAndMallCard().then(res => {
        if (res.d) {
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
    getHomeInfo () {
      getHomeInfo()
        .then(res => {
          if (!res.d) {
            return
          }
          const { bonusPrice, pointBalance, pointPrice,mallList, exchangeCount} = res.d
          this.setData({
            exchangeCount,
            remainingQuota: pointBalance,
            bonusPrice,
            pointPrice,
            mallList,
          })
        })
        .catch(() => {
          this.setData({
            showModal: this.options.isSelected === '1',
            modalTitle: '您的会籍城市暂未开通此功能，点击进入招商荟小程序确认。',
          })
        })
    },
    cancelHandler () {
      wx.navigateBack({
        delta: 1,
      })
    },
    confirm () {
      this.setData({
        showModal: false,
      })
      wx.navigateToMiniProgram({
        appId: 'wxde49dccaca3d346d',
      })
    },
    submit () {
      // wx.showLoading({ mask: true })
      if (this.data.loading) {
        return
      }
      this.data.loading = true
      const { inputValue, userInfo, jifen } = this.data
      doExchangeBonus({
        TrdPoint: inputValue,
      })
        .then((res) => {
          const { bonus: Bonus, trdPoint: TrdPoint} = res.d

          this.setData({
            'userInfo.Bonus': userInfo.Bonus + Bonus,
          })
          setTimeout(() => {
            common.showToast(`兑换成功，本次消耗荟豆数量${TrdPoint}，获得${Bonus}${jifen}`)
          }, 50)
          this.getHomeInfo()
          setTimeout(() => { 
            this.data.loading = false
          }, 500)
        })
        .catch((error) => {
          setTimeout(() => {
            wx.hideLoading()
            common.showToast(error.e || '您的荟豆数量不足，请确认后输入兑换')
            this.data.loading = false
          }, 500)
        })
    },
  })
)
