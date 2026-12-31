const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      bgImg: '',
      showImg: '',
      pageType: '', // 1为邀请落地页面
      actData: {}, // 获取活动配置
      posterData: { type: '1', show: false }, // 邀请海报
      ucode: '', // 作为落地页的时候会带上用户的code接受
      miniQrcode: '', //
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(Option) {
      this.setData({
        pageType: Option?.pt || '',
      })
      if (this.data.pageType === '1') {
        this.setData({
          ucode: Option?.ucode || '',
          showImg: 'https://i1.mallcoo.cn/sp_mall/78g03c95-c173-4542-8dcf-c387abe6003c.png',
        })
        if (common.isLogin()) {
          // 绑定分享官
          this.bindDistributor()
        } else {
          common.goRoutePage(`${this.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${Option?.pageUrl}`)
        }
      } else {
        this.getActCount()
        // this.getuserbasic()
      }
    },
    bindDistributor() {
      let url = `${getApp().globalData.domain}api/shopping/get/staff/share`
      common.invokeAPI(
        url,
        { MallID: getApp().globalData.mallId, StaffCode: this.data.ucode },
        {
          successCallback: res => {
            wx.hideLoading()
          },
          errorCallback: err => {
            wx.hideLoading()
            // common.showToast(err?.e || '请求失败')
          },
        },
      )
    },
    getActCount() {
      let url = `${getApp().globalData.domain}api/shopping/get/staff/act`
      common.invokeAPI(
        url,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d) {
              let result = res.d
              result.btnName = result.CanInvite ? '邀新赠礼' : result.BtnDesc
              this.setData({
                actData: result,
              })
              this.createBill()
            } else {
              common.showToast(res?.e || '获取活动失败')
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '获取活动失败')
          },
        },
      )
    },
    handlePosterClose() {
      this.setData({
        ['posterData.show']: false,
      })
    },
    handleBtmBtn() {
      if (this.data.pageType === '1') {
        // 去了解
        common.goRoutePage(`${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/firstBillReward/steps?ucode=${this.data.ucode}`)
      } else {
        // 分享弹框
        if (this.data.actData.CanInvite) {
          this.setData({
            ['posterData.show']: true,
          })
        }
      }
    },
    createBill() {
      if (this.data.showImg !== '') {
        return
      }
      wx.showLoading({ title: '加载中', mask: true })
      this.getCanvasImg(() => {
        wx.canvasToTempFilePath({
          x: 0,
          y: 0,
          width: 750,
          height: 1624,
          destWidth: 750,
          fileType: 'png',
          destHeight: 1624,
          canvasId: 'myCanvas',
          success: res => {
            this.setData({
              showImg: res.tempFilePath,
            })
          },
          complete(res) {
            wx.hideLoading()
          },
          fail(e) {
            console.log('-------------e', e)
          },
        })
      })
    },
    getCanvasImg(successCallback) {
      const that = this
      // 背景图片
      let bgImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7dg73797-ae12-42a8-9720-73382509d052.png',
          success(res) {
            console.log('背景图片', res)
            that.setData({
              bgImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('背景图片错误', res)
        console.log(err)
      })
      Promise.all([bgImg])
        .then(function(res) {
          that.drawImg(function() {
            successCallback()
          })
        })
        .catch(function(e) {
          console.log('错误！')
        })
    },
    drawImg(successCallback) {
      const that = this
      var ctx = wx.createCanvasContext('myCanvas', this)
      ctx.drawImage(that.data.bgImg, 0, 0, 750, 1624) // 背景图片
      // 送份数
      ctx.setFontSize(40)
      ctx.font = 'bold 40px DINAlternate-Bold'
      ctx.setFillStyle('#151515')
      if (that.data.actData.ShareCount > 9) {
        ctx.fillText(that.data.actData.ShareCount, 495, 765)
      } else {
        ctx.fillText(that.data.actData.ShareCount, 510, 765)
      }
      // 赠送份数
      ctx.setFontSize(40)
      ctx.font = 'bold 40px '
      ctx.setFillStyle('#DDB581')
      if (that.data.actData.ShareCount > 9) {
        ctx.fillText(that.data.actData.ShareCount, 315, 555)
      } else {
        ctx.fillText(that.data.actData.ShareCount, 330, 555)
      }
      ctx.draw(true, e => {
        setTimeout(() => {
          console.log('图片画好了')
          successCallback()
        }, 500)
      })
    },
    getuserbasic() {
      this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const { domain, mallId } = getApp().globalData
              const miniQrcode = `${domain}a/shopping/${mallId}/Order/Confirm?IsTastWine=true&ucode=${res.d.data.code}`
              this.setData({
                miniQrcode,
              })
              this.handleTab(res.d.data)
            }
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage(e) {
    //   if (e?.from === 'button') {
    //     return {
    //       title: '酒鬼私定体验领好酒',
    //       path: this.shareUrl,
    //       imageUrl: '', //后期需要完善
    //     }
    //   }
    // },
  }),
)
