import { canvas2ImageSrc, checkSaveImage, drawCircleImage, loadImages, saveImage, drawText } from '../../../../extra/extraUtils/poster'

const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
import { getModulesByName, getUserAndMallCard } from '../../../../extra/apis/common'
import { getHomeInfo, checkUserAndSendVCode, doTransfer } from '../../../../extra/apis/user/pointTransfer'
import { dealWidthImage } from '../../../../extra/extraUtils/extraUtils'

function setUrl() {
  const { domain, mallId } = getApp().globalData
  return {
    recordUrl: `${domain}a/custom/${mallId}/pointTransfer/record`,
  }
}

Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      showSharePopup: false,
      isShowRulePanel: false,
      isShowModal: false,
      ...setUrl(),
      form: {
        point: 0,
        phoneNumber: '',
      },
      successData: { point: 0 },
      countDown: 0,
      countDownTimer: null,
      btnDisabled: true,
      jifen: getApp().globalData.jifen,
      ruleText: '',
      remainingQuota: '',
      minValue: 0,
      modalData: { text: '积分共享成功！', type: 1, confirmBtnText: '通知好友', cancelBtnText2: '我知道了' },
    },
    onLoad() {
      this.getUserInfo()
      this.getHomeInfo()
      this.getModulesByName()
    },
    shareFriendCircle() {
      this.setData({
        showFriendCircleTip: true,
        showSharePopup: false,
      })
    },
    
    getHomeInfo() {
      getHomeInfo().then(res => {
        if (!res.d) {
          return
        }
        const maxValue = res.d.remainingQuota
        this.setData({
          remainingQuota: maxValue,
          maxValue,
        })
      })
    },
    getModulesByName() {
      getModulesByName({
        templateName: '吉宝季景天地-积分共享',
      }).then(res => {
        if (!res.d.data) {
          return
        }
        let ruleText = ''
        res.d.data?.forEach(n => {
          if (n.moduleId === 'module1') {
            ruleText = n.elementList?.[0]?.property?.rule?.value
          }
        })
        this.setData({
          ruleText,
        })
      })
    },
    async getUserInfo() {
      if (this.data.getUserInfoPromise) {
        return
      }
      this.data.getUserInfoPromise = getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        const { Bonus } = res.d
        this.setData({
          userInfo: res.d,
          minValue: 0,
        })
        if (this.data.form.point > Bonus) {
          this.changeValue({
            detail: {
              value: Bonus,
            },
          })
        }
      })
    },
    checkForm(verifyCodeCheck, noShowError) {
      const {
        form: { point, phoneNumber, verifyCode },
        pointError,
        phoneError,
        jifen,
      } = this.data
      if (point <= 0) {
        !noShowError && common.showToast(`请输入共享${jifen}数量`)
        return false
      }
      if (pointError) {
        !noShowError && common.showToast(`共享${jifen}数量需为100的倍数，请重新输入。`)
        return false
      }
      if (phoneError || !phoneNumber) {
        !noShowError && common.showToast(`您当前输入的手机号格式错误，请重新输入。`)
        return false
      }
      if (verifyCodeCheck && !verifyCode) {
        !noShowError && common.showToast(`请输入验证码`)
        return
      }
      return true
    },
    setCountDown() {
      this.setData({
        countDown: 60,
      })
      clearTimeout(this.data.countDownTimer)
      this.data.countDownTimer = setInterval(() => {
        const { countDown } = this.data
        this.setData({
          countDown: countDown - 1,
        })
      }, 1000)
    },
    getVerificationCode() {
      if (!this.checkForm()) {
        return
      }
      this.setData({
        countDown: 60,
      })
      this.setCountDown()
      const {
        form: { point, phoneNumber },
      } = this.data
      checkUserAndSendVCode({
        Bonus: point,
        Mobile: phoneNumber,
      })
        .then(res => {})
        .catch(res => {
          this.dealWithError(res)
        })
    },
    dealWithError(res) {
      if (res.m === 2000) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '积分共享失败，对方手机号尚未完成注册会员，赶快通知您的朋友开通会员吧。',
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        return
      }
      if (res.m === 2001) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '积分共享失败，您共享的账户状态异常，鉴于账户安全保护机制，该账户已被冻结，可联系商场客服台咨询。',
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        return
      }
      if (res.m === 2002) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: `积分共享失败，您当前共享的用户账户注册时间未满30天，您可${res.d?.acceptorLackDay}天后再发起共享。`,
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        return
      }
      if (res.m === 2003) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '积分共享失败，您共享的用户本日历年可接收的共享积分已达上限，您可选择其他人再次发起共享。',
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        return
      }
      if (res.m === 2004) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '积分共享失败，您本日历年可共享的积分已达上限。',
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        return
      }
      if (res.m === 2005) {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '积分共享失败，您当前账户积分余额已不足。',
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        this.getUserInfo()
        return
      }
      if (res.e === '不能转赠给自己！') {
        this.setData({
          isShowModal: true,
          modalData: {
            text: '积分共享失败，您输入的手机号为您本人手机号，请输入正确共享对象手机号码。',
            type: 2,
            confirmBtnText: '我知道了',
          },
        })
        return
      }
      common.showToast(res.e)
    },
    confirmHandler() {
      const {
        modalData: { type },
      } = this.data

      /* 关闭弹窗 */
      if (type === 2) {
        this.closePanel()
      }
      /* 通知好友 */
      if (type === 1) {
        this.closePanel()
        this.setData({
          showSharePopup: true,
        })
        this.createPoster()
      }
    },

    changeValue(e) {
      const { value } = e.detail
      const { type } = e.currentTarget.dataset
      const { point } = this.data.form
      // const { remainingQuota } = this.data
      if (value) {
        const resValue = Math.max(0, value)
        this.setData({
          ['form.point']: resValue,
          pointError: resValue % 100 !== 0,
        })
        this.setBtnDisabled()
        return
      }
      this.setData({
        ['form.point']: value === '' ? '' : point + (type === 'plus' ? 1 : -1) * 100,
      })
      this.setBtnDisabled()
    },
    verifyCodeChange(e) {
      this.setData({
        'form.verifyCode': e.detail.value,
      })
      this.setBtnDisabled()
    },
    phoneNumberInput(e) {
      const { value } = e.detail
      const phoneReg = /^1\d{10}$/
      this.setData({
        'form.phoneNumber': value,
        phoneNumberError: !phoneReg.test(value),
      })
      this.setBtnDisabled()
    },
    setBtnDisabled() {
      this.setData({
        btnDisabled: !this.checkForm(true, true),
      })
    },
    closePanel() {
      this.setData({
        isShowRulePanel: false,
        isShowModal: false,
      })
    },
    showRulePanelHandler() {
      this.setData({
        isShowRulePanel: true,
      })
    },
    showSharePopupHandler() {
      this.setData({
        showSharePopup: true,
      })
      wx.showLoading()
      this.createPoster()
    },
    /* 转赠 */
    doTransfer() {
      if (!this.checkForm(true)) {
        return
      }
      const {
        form: { point, phoneNumber, verifyCode },
      } = this.data
      doTransfer({
        Bonus: point,
        Mobile: phoneNumber,
        VCode: verifyCode,
      })
        .then(() => {
          this.setData({
            successData: {
              point,
              phoneNumber,
            },
            isShowModal: true,
            modalData: {
              text: '积分共享成功！',
              type: 1,
              confirmBtnText: '通知好友',
              cancelBtnText2: '我知道了',
            },
          })
          this.getHomeInfo()
        })
        .catch(this.dealWithError)
    },
    closeShareFriendCircle() {
      this.setData({
        showFriendCircleTip: false,
      })
    },
    onShareAppMessage() {
      return {
        ...this.data.shareData,
        title: '会员积分可共享啦，快来玩转积分吧！',
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/70baxcd8-2f37-4a42-94a9-0b6a5cbb990f.jpg',
      }
    },
    onShareTimeline() {
      return {
        title: '会员积分可共享啦，快来玩转积分吧！',
        ...this.data.shareData,
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/70baxcd8-2f37-4a42-94a9-0b6a5cbb990f.jpg',
      }
    },

    getQrCode() {
      const { domain, mallId, appId } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/pointTransfer/index`
      return `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(url)}&mallId=${mallId}`
    },
    async savaPoster() {
      await checkSaveImage()
      await saveImage(this.data.posterImgUrl)
      this.closePoster()
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: '保存成功',
      })
    },
    closePoster() {
      this.setData({
        showSharePopup: false,
      })
    },
    createPoster() {
      if (this.data.posterImgUrl) {
        wx.hideLoading()
        return
      }
      wx.createSelectorQuery()
        .select('#myCanvas')
        .fields({ node: true, size: true }, res => {
          const { width, height, node: canvas } = res
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          this.render(canvas, ctx, dpr)
        })
        .exec()
    },
    async render(canvas, ctx) {
      const image = 'https://i1.mallcoo.cn/sp_mall/73bcvca3-9c46-40e7-aaae-a7f303243358.png'
      this.data.isRendered = true
      try {
        if (!this.data.getUserInfoPromise) {
          this.getUserInfo()
        }
        await this.data.getUserInfoPromise
        const { Avatar, NickName } = this.data.userInfo
        const [bgImage, qrCode, avatar] = await loadImages([image, this.getQrCode(), dealWidthImage(Avatar)], canvas)
        const { width, height } = canvas
        // eslint-disable-next-line no-inner-declarations
        function calc(number) {
          return (width / 640) * number
        }
        ctx.drawImage(bgImage, 0, 0, width, height)
        ctx.save()
        /* 二维码 */
        drawCircleImage(ctx, qrCode, calc(136), calc(458), calc(734))

        ctx.save()
        /* 昵称 */
        this.drawNickName(ctx, NickName, calc)
        this.drawText(ctx, calc)

        /* 头像 */
        drawCircleImage(ctx, avatar, calc(72), calc(284), calc(304))
        const posterImgUrl = await canvas2ImageSrc(canvas, { destWidth: canvas.width, destHeight: canvas.height, fileType: 'png' })
        const res = await common.getUploadImageData(posterImgUrl)
        this.setData({
          posterImgUrl,
          shareData: {
            imageUrl: res.fullPath,
          },
        })
        wx.hideLoading()
      } catch (e) {
        console.error(e)
        common.showToast('图片加载失败')
        wx.hideLoading()
      }
    },
    drawNickName(ctx, title = 'title', calc) {
      ctx.font = `${calc(30)}px PingFangSC-Regular,sans-serif`
      ctx.textAlign = 'center'
      ctx.fillStyle = '#fff'
      ctx.fillText(title, calc(320), calc(410))
    },
    drawText(ctx, calc) {
      ctx.font = `${calc(32)}px PingFangSC-Regular,sans-serif`
      ctx.textAlign = 'center'
      ctx.fillStyle = '#04533E'
      drawText(ctx, `我已共享${this.data.successData?.point}季景天地会员积分`, calc(320), calc(464), calc(480), calc(40), 10)
    },
  }),
)
