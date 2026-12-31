// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      idtypes: [
        { ID: 1, Name: '身份证' },
        // { ID: 2, Name: '军官证' },
        // { ID: 3, Name: '护照' },
        // { ID: 4, Name: '港澳居民通行证' },
        // { ID: 5, Name: '台湾居民通行证' },
        // { ID: 6, Name: '其他' },
      ],
      agreetxt: {
        title: '',
        content: '',
      },
      DialogContent: {
        tit: '',
        cancleBtn: '',
        confirmBtn: '知道了',
        isShowBottomBtn: true,
      },
      agreebox: false,
      isdisabled: false,
      credentialInfo: {
        idtype: '身份证',
        type: 1,
      },
      submitFlag: false,
      confirmComDataShow: false,
      superInviteCode: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        status: options?.status,
        superInviteCode: options?.code || '',
      })
      this.getprotocal()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.getCookieData()
      this.getuserdata()

    },
    handleConfirm() {
      this.cancelapply()
      this.setData({
        confirmComDataShow: false,
      })
    },
    getCookieData() {
      // 从cookie中拿之前输入的信息
      if (common.getCookie('_InfoName')) {
        this.data.credentialInfo.name = common.getCookie('_InfoName')
      }
      if (common.getCookie('_InfoType')) {
        this.data.credentialInfo.idtype = common.getCookie('_InfoType')
      }

      if (common.getCookie('_InfoNbr')) {
        this.data.credentialInfo.idNbr = common.getCookie('_InfoNbr')
        const idnum = this.data.idtypes.findIndex((item) => {
          return item.Name === common.getCookie('_InfoType')
        })
        this.data.credentialInfo.type = this.data.idtypes[idnum].ID
      }
      this.setData({
        credentialInfo: this.data.credentialInfo,
      })
      this.checkBtn()
    },
    // 勾选同意协议
    checkagree() {
      this.setData({
        agreebox: !this.data.agreebox,
      })
      this.checkBtn()

    },
    checkBtn() {
      let isdisabled = false
      // 如果用户已实名认证则自动读取信息，勾选协议后按钮高亮
      if (((this.data.credentialInfo.name && this.data.credentialInfo.idtype && this.data.credentialInfo.idNbr) || this.data.isAuth) && this.data.agreebox) {
        isdisabled = false
      } else {
        isdisabled = true
      }
      this.setData({
        isdisabled,
      })
    },
    getprotocal() {
      let url = `${getApp().globalData.domain}api/distribution/userAgreement/detail`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId, type: 8 },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              this.setData({
                ['DialogContent.tit']: res.d.data.title,
                ['agreetxt.content']: res.d.data.content,
              })
            }
          },
        }
      )
    },
    getuserdata() {
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data.credentialInfo
              if (!common.isNullOrEmpty(result)) {
                this.setData({
                  isAuth: true,
                  credentialInfo: { ...result, idtype: '身份证' },
                })
                this.checkBtn()
              }
            }
          },
        }
      )
    },
    submittap() {
      if (this.data.submitFlag || this.data.isdisabled) {
        return
      }
      if (!this.data.agreebox) {
        common.showToast('请先阅读《酉无忌品牌私定官服务协议》')
      } else {
        this.veriAuth()
      }
    },
    veriAuth() {
      const val1 = this.data.credentialInfo.name || ''
      if (!val1) {
        common.showToast('请输入真实姓名')
        return false
      } else if (common.isSpecialChars(val1)) {
        common.showToast('不能输入含有特殊字符的姓名')
        return false
      }
      if (common.isNullOrEmpty(this.data.credentialInfo.idtype || '')) {
        common.showToast('请选择您的证件类型')
        return false
      }
      const val3 = this.data.credentialInfo.idNbr || ''
      if (!common.isNullOrEmpty(val3)) {
        if (!common.isCardNo(val3)) {
          // 是内陆身份证
          common.showToast('您的身份证格式不正确')
          return false
        }
      } else {
        common.showToast('请输入身份证号')
        return false
      }
      this.setData({
        isdisabled: false,
      })
      // 将输入信息存入cookie
      common.setCookie('_InfoName', val1)
      common.setCookie('_InfoType', this.data.credentialInfo.idtype || '')
      common.setCookie('_InfoNbr', val3)
      this.disregister()
    },
    handleInputBlur(e) {
      let type = e.currentTarget.dataset.type
      this.data.credentialInfo[type] = e.detail.value
      this.setData({
        credentialInfo: this.data.credentialInfo,
      })
      this.checkBtn()
    },
    disregister() {
      wx.showLoading({ title: '提交中', mask: true })
      this.setData({
        submitFlag: true,
      })
      let url = `${getApp().globalData.domain}api/distribution/privator/apply/submit`
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId, credentialInfo: {
            name: this.data.credentialInfo.name,
            idNbr: this.data.credentialInfo.idNbr,
            type: this.data.isAuth ? '1' : this.data.credentialInfo.type,
          },
          applyWay: 2,
          inviteCode: this.data.superInviteCode,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              // 调用成功直接跳转到首页弹框
              const url = `${getApp().globalData.domain}a/privator/${getApp().globalData.mallId}/index/index?applystatus=success`
              common.goRoutePage(url, 'reLaunch')
            } else {
              wx.hideLoading()
              this.setData({
                submitFlag: false,
              })
              common.showToast(res?.d?.msg || '操作失败')
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            this.setData({
              submitFlag: false,
            })
            common.showToast(err?.d?.msg || '操作失败')
          },
        }
      )
    },
    // 跳转支付
    goPay: function (res) {
      // var goPayUrl = self.domain + 'a/pay/' + getApp().globalData.mallId + "/pay/payorder?id=" + res.d.PayOrderID;
      // 仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
      // if (res.d.PayType == 0 && res.d.OrderPayStatus == 2) {
      //   var _urlPayResult = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/Order/PayResult?shoppingTradeNo=' + res.d.OrderTradeNo
      //   common.goRoutePage(_urlPayResult, 'redirectTo')
      // } else {
      // this.popPay.accquireOrderInfo(res.data.payInfo.orderId)
      // this.setData({
      //   isShow: true,
      //   ishowinput: false,
      //   orderTradeID: res.data.payInfo.orderNbr,
      // })
      // }
    },
    closepayToast: function () {
      // this.setData({
      //   isShow: false,
      //   ishowinput: true,
      // })
      // let orderList = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/Order/Detail?ordertradeno=' + this.data.orderTradeID
      // common.goRoutePage(orderList, 'redirectTo')
    },
    hidecardpop() {
      this.setData({
        isInfopop: false,
      })
    },
    openprotal() {
      this.setData({
        isInfopop: true,
      })
    },

  }))