const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import commonBehavior from '../../../extra/components/commonBehavior'
import { getUserAndMallCard } from '../../../extra/apis/user/index'
import { getDrawLotsDetail, confirmTheDraw } from '../../../extra/apis/drawing'
const btnTextList = ['去抽签', '已参与', '未开始', '当前等级不支持', '积分不足', '已结束', '未中签', '去查看']
function dateDiff(date) {
  const now = Date.now()
  const lastDate = typeof date === 'string' ? new Date(date === null || date === void 0 ? void 0 : date.replace(/-/g, '/')) : date
  const lastDateTime = lastDate.getTime()
  const diff = lastDateTime - now
  let residue = diff
  const secondTime = 1000
  const minutesTime = 60 * secondTime
  const hoursTime = 60 * minutesTime
  const dayTime = 24 * hoursTime
  const yearTime = 365 * dayTime
  const year = Math.floor(diff / yearTime)
  residue = residue - yearTime * year
  const day = Math.floor(residue / dayTime)
  residue = residue - dayTime * day
  const hours = Math.ceil(residue / hoursTime)
  // residue = residue - hours * hoursTime
  // const minutes = Math.floor(residue / minutesTime)
  // residue = residue - minutes * minutesTime
  // const seconds = Math.floor(residue / secondTime)
  return `${year > 0 ? `${year}年` : ''}${day > 0 ? `${day}天` : ''}${hours > 0 ? `${hours}小时` : ''}`
}

Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      showSureSpec: false,
      isLoaded: true,
      wrapStyle: 'padding-top:' + (getApp().globalData.statusBarHeight + 44) + 'px',
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/drawing/detail',
        _signid: 0,
        _tit: '物品详情',
      },
      bottomHeight: '180rpx',
      userInfo: {},
      showResultPopup: false,
      showApplyPopup: false,
      detail: {
        goodsSpecModelList: [],
      },
      selectedSpecs: [],
      specsList2: [],
      specsList1: [],
    },
    onLoad() {
      this.getDrawLotsDetail()
      const { domain, mallId } = getApp().globalData
      this.setData({
        detailUrl: `${domain}a/custom/${mallId}/drawing/record-detail?id=`,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {
      setTimeout(() => {
        let query = wx.createSelectorQuery()
        query
          .select('.bottom-btn')
          .boundingClientRect(rect => {
            this.setData({
              bottomHeight: `${rect?.height}px`,
            })
          })
          .exec()
      }, 0)
    },
    async getDrawLotsDetail() {
      return await getDrawLotsDetail({
        id: +this.options.id,
      }).then(res => {
        if (!res.d) {
          return
        }
        const {
          data: { goodsSpecModelList, statusCode, ...detail },
        } = res.d
        this.data.isLoaded = false
        this.setData({
          drawTimeStr: dateDiff(detail.drawTime),
          statusCode,
          detail: detail || {},
          specsList1: goodsSpecModelList,
          btnText: btnTextList[statusCode],
        })
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      !this.data.isLoaded && this.getDrawLotsDetail()
    },
    getUserAndMallCard() {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    async onPullDownRefresh() {
      await this.getDrawLotsDetail()
      wx.stopPullDownRefresh()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      const { shareImage, shareTitle: title } = this.data.detail
      return { title, imageUrl: common.formatImgUrl(shareImage) }
    },
    /**
     * @describe: 去抽奖
     * @user: holmes
     * @date: 2022/6/10
     * @params:
     * @return:
     */
    goToDraw() {
      /* 判断登录状态 */
      if (common.isLogin) {
        if (!this.data.showApplyPopup) {
          /* 展示弹窗 */
          this.setData({
            showApplyPopup: true,
          })
        } else {
          /* 提交请求 */
          this.validateSpec()
        }
      } else {
        common.gotoLogin(decodeURIComponent(this.options.pageUrl))
      }
    },
    /* 提交订单 */
    submit() {
      let { selectedSpecs, detail } = this.data
      const { id } = this.options
      const selectedSpecsFilter = selectedSpecs?.filter(n => n)
      const specName = selectedSpecsFilter?.reduce((result, n) => result + (result ? '/' : '') + n.specName, '')
      confirmTheDraw({
        id,
        specId: selectedSpecsFilter.slice(-1)[0]?.specId,
        specName,
      }).then(res => {
        if (!res.d?.data) {
          common.showToast(res.d.msg)
          return
        }
        const { id: orderId, ...rest } = res.d.data
        this.setData({
          detail: {
            ...detail,
            ...rest,
            orderId,
          },
          specName,
          statusCode: 1,
          btnText: btnTextList[1],
          showResultPopup: true,
          showSureSpec: false,
        })
        this.getDrawLotsDetail()
      })
    },
    toRecord() {
      const { domain, mallId } = getApp().globalData
      const { orderId, recordID } = this.data.detail
      common.goRoutePage(`${domain}a/custom/${mallId}/drawing/record-detail?id=${orderId || recordID}`)
      this.setData({
        showResultPopup: false,
      })
    },
    /* 确认规格 */
    sureSpec() {
      this.setData({
        showApplyPopup: false,
        showSureSpec: true,
      })
    },
    /* 校验规格选择 */
    validateSpec() {
      let { selectedSpecs } = this.data
      /* 是否所有规格都选择 */
      selectedSpecs = selectedSpecs?.filter(n => n)
      const isSelectedAll = selectedSpecs?.every(n => n.specId)
      if (!isSelectedAll && selectedSpecs.length) {
        common.showToast('请选择规格')
        return
      }
      this.sureSpec()
    },
    closePopup() {
      this.setData({
        showApplyPopup: false,
        showResultPopup: false,
        showSureSpec: false,
      })
    },
    specs1Tap(e) {
      const { index } = e.currentTarget.dataset
      const { specsList1 } = this.data
      const specsList2 = specsList1[index]?.secondSpec || []
      this.setData({
        specsList2,
        selectedSpecs: [specsList1[index], specsList2?.length ? {} : null],
      })
    },
    specs2Tap(e) {
      const { index } = e.currentTarget.dataset
      const { specsList2 } = this.data
      this.setData({
        ['selectedSpecs[1]']: specsList2[index],
      })
    },
    /**
     * @describe: 倒计时接受
     * @user: holmes
     * @date: 2022/6/20
     * @params:
     * @return:
     */
    countDownEnd() {
      this.getDrawLotsDetail()
    },
  }),
)
