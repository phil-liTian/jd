const app = getApp()
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const validateOptions = {
  Year: '年',
  Quarter: '季',
  Month: '月',
  Day: '天'
}
const payOptions = {
  1: '立即开通',
  2: '立即续费',
  3: '立即激活',
  5: '立即续费',
  6: '立即激活',
}

Component({
  properties: {
    data: {
      type: Object,
      value: {},
      observer: function (val) {
        this.setData({
          style: val.CardStyle,
          BottomColor: val.BottomColor,
          BtnBGColor: val.BtnBGColor,
          BtnFontColor: val.BtnFontColor,
          ShareBtnImg: common.formatImgUrl(val.ShareBtnImg, 60, 66, 0, 100, '_raw'),
          ExchangeBtnImg: common.formatImgUrl(val.ExchangeBtnImg, 60, 66, 0, 100, '_raw'),
          LeftBtnBGColor: val.LeftBtnBGColor,
          LeftBtnFontColor: val.LeftBtnFontColor,
          ShareImg: common.formatImgUrl(val.ShareImg, 686, 686, 1, 100),
        })
      }
    }
  },
  data: {
    style: 1,
    BottomColor: '',
    BtnBGColor: '',
    BtnFontColor: '',
    ShareBtnImg: '',
    ShareImg: '',
    ExchangeBtnImg: '',
    LeftBtnBGColor: '',
    LeftBtnFontColor: '',
    price: '',
    validate: '',
    showShare: false,
    showExchange: false,
    memberPlusStatus: '',
    payTxt: '',
    joinMemberurl: '',
    redeemCode: '',
    showPoster: false,
    shareBtn: common.formatImgUrl('sp_mall/74709641-6c47-4db1-8f29-49b0995046b4.png', 90, 90, 2, 100),
    downloadBtn: common.formatImgUrl('sp_mall/737e9b13-7d6e-4926-86f7-7443bdb23213.png', 90, 90, 2, 100),
    canvasImage: '',
    hideComponent: true,
    CardLevelID: '',
    CanBuy: true,
  },
  methods: {
    getFoolter(CardLevelID = '', hideComponent = false) {
      this.setData({
        hideComponent,
      })
      const _this = this
      common.invokeAPI(app.globalData.domain + 'a/vip/api/MemberPlus/GetFoolter', { MallID: app.globalData.mallId, CardLevelID }, {
        successCallback: (res) => {
          if (res.m === 1) {
            _this.setData({
              validate: _this.changeValidate(res.d.ValidDate),
              price: res.d.ShowPrice,
              showShare: res.d.IsShare,
              showExchange: res.d.IsShowRedeem,
              memberPlusStatus: res.d.MemberPlusStatus,
              payTxt: payOptions[res.d.MemberPlusStatus],
              joinMemberurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm?paymemberID=' + res.d.CardLevelID,
              CardLevelID: res.d.CardLevelID,
            })
          }
        }
      })
    },
    changeValidate(val) {
      if (!val) return ''
      const obj = Object.keys(val).find(f => val[f] !== 0)
      if (!obj) return ''
      if (val[obj] == 1) return validateOptions[obj]
      return val[obj] + validateOptions[obj]
    },
    gotoRec(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    gotoPage(e) {
      if (!this.data.CanBuy) {
        wx.showToast({
          title: '当前有退款正在处理，无法切换卡级',
          icon: 'none'
        })
        return
      }
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    getInfo() {
      const _this = this
      return new Promise((resolve, reject) => {
        common.invokeAPI(app.globalData.domain + 'a/vip/api/MemberPlus/Get', { MallID: app.globalData.mallId }, {
          successCallback: (res) => {
            if (res.m === 1) {
              const { NickName, Avatar, CanBuy } = res.d
              _this.setData({
                CanBuy
              })
              resolve({ NickName, Avatar })
            } else {
              reject({ NickName: null, Avatar: null })
            }
          }
        })
      })
    },
    openShare() {
      this.setData({
        showPoster: true
      })
    },
    closeShare() {
      this.setData({
        showPoster: false
      })
    },
    saveShare() {
      wx.showToast({
        title: '长按图片保存',
        icon: 'none'
      })
    },
    openShareBtns() {
      wx.showToast({
        title: '长按图片发送给好友',
        icon: 'none'
      })
    },
    canvasToImage() {
      const self = this
      self.setData({
        canvasImage: self.canvas.toDataURL("image/jpg")
      })
    },
    drawPoster() {
      const self = this
      this.createSelectorQuery()
        .select('#myCanvas')
        .fields({ node: true, size: true })
        .exec(async (res) => {
          self.canvas = res[0].node
          self.ctx = self.canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          self.canvas.width = res[0].width * dpr
          self.canvas.height = res[0].height * dpr
          self.ctx.scale(dpr, dpr)
          self.ctx.fillStyle = '#ffffff'
          self.ctx.fillRect(0, 0, 343, 440)
          self.ctx.restore()
          await Promise.all([self.drawShareImage(), self.drawAvatar(), self.drawQrcode()])
          self.canvasToImage()
        })
    },
    drawShareImage() {
      const self = this;
      return new Promise((resolve, reject) => {
        let image = self.canvas.createImage();
        image.src = self.data.ShareImg;
        image.onload = () => {
          self.ctx.drawImage(image, 0, 0, 343, 343);
          resolve()
        }
      })
    },
    async drawAvatar() {
      const self = this;
      const { NickName, Avatar } = await self.getInfo()
      return new Promise((resolve, reject) => {
        let image = self.canvas.createImage()
        image.src = common.formatImgUrl(Avatar, 90, 90, 2, 100)
        image.onload = () => {
          self.ctx.save()
          self.ctx.fillStyle = '#fff'
          self.ctx.beginPath()
          self.ctx.arc(40.5, 389.5, 22.5, 0, 2 * Math.PI)
          self.ctx.clip()
          self.ctx.drawImage(image, 18, 367, 45, 45)
          self.ctx.closePath()
          self.ctx.restore()
          self.ctx.fillStyle = '#666'
          self.ctx.font = '400 14px Yahei'
          self.ctx.fillText(NickName, 76, 380)
          self.ctx.restore()
          self.drawRoundRectPath(self.ctx, 76, 395, 118, 12, 4)
          self.ctx.font = '400 12px Yahei'
          self.ctx.fillText('快来一起解锁特权吧~', 78, 404)
          self.ctx.restore()
          resolve()
        }
      })
    },
    drawRoundRectPath(ctx, x, y, w, h, r) {
      ctx.save();
      if (w < 2 * r) { r = w / 2; }
      if (h < 2 * r) { r = h / 2; }
      ctx.beginPath();
      ctx.strokeStyle = '#f7f7f7'
      ctx.fillStyle = '#666666'
      ctx.lineWidth = h;
      ctx.moveTo(x + r, y);
      ctx.arcTo(x + w, y, x + w, y + h, r);
      ctx.arcTo(x + w, y + h, x, y + h, r);
      ctx.arcTo(x, y + h, x, y, r);
      ctx.arcTo(x, y, x + w, y, r);
      ctx.stroke();
      ctx.closePath();
    },
    async drawQrcode() {
      const tempFilePath = await this.getQrcodePath()
      const self = this;
      return new Promise((resolve, reject) => {
        let image = self.canvas.createImage();
        image.src = tempFilePath
        image.onload = () => {
          self.ctx.drawImage(image, 258, 358, 65, 65);
          resolve()
        }
      })
    },
    getQrcodePath() {
      const miniurl = `a/vip/${getApp().globalData.mallId}`
      const miniQrcode = api.ApiRootUrl_LiteApp +
        'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
        getApp().globalData.appId +
        '&path=' + encodeURIComponent(miniurl) +
        "&mallId=" + getApp().globalData.mallId

      return new Promise((resolve, reject) => {
        wx.downloadFile({
          url: miniQrcode,
          success(res) {
            resolve(res.tempFilePath)
          },
          error(res) {
            reject(res)
          }
        })
      })
    },
    setMenu() {
      const query = wx.createSelectorQuery().in(this)
      const _this = this
      query.select('.pm-b-content').boundingClientRect(rect => {
          if (rect != null) {
            _this.triggerEvent('setPayvipMenuBottom', rect)
          }
        }).exec()
    }
  },
  lifetimes: {
    ready() {
      this.getFoolter()
      this.setData({
        joinMemberurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm',
        redeemCode: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/RedeemCode'
      })
      this.drawPoster()
      this.setMenu()
    }
  }
})
