// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      submitFlag: false,
      superInviteCode: '',
      isShowConfrim: false,
      status: '',
      isShowPay: false,
      auditSwitch: '0',
    },
    handleConfirm() {
      this.setData({
        isShowConfrim: false,
      })
      this.cancelapply()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        status: options?.status,
        superInviteCode: options?.code || '',
        auditSwitch: options.auditSwitch || '0',
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.getstatus()
    },

    getstatus() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/apply/detail`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              if (!common.isNullOrEmpty(result?.payInfo.status)) {
                let paystatus = result.payInfo.status
                if (paystatus === 2) {
                  // 已经支付跳转到申请页面
                  const url = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index?code=${this.data.superInviteCode}`
                  common.goRoutePage(url, 'redirectTo')
                } else if (paystatus === 1) {
                  // 去支付但没支付成功
                  this.setData({
                    isShowConfrim: true,
                  })

                }
              }

            }
          },
        }
      )
    },
    // 取消申请
    cancelapply() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/apply/cancel`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              common.showToast('取消申请成功')
              setTimeout(() => {
                wx.navigateBack({ // 返回
                  delta: 1,
                })
              }, 1000)
              this.getstatus()
            } else {
              common.showToast(res?.d?.msg || '取消申请失败')
            }
          },
          errorCallback: err => {
            common.showToast(err?.d?.msg || '取消申请失败')
          },
        }
      )
    },
    submittap(e) {
      if (this.data.submitFlag) {
        return
      }
      this.disregister(e)

    },


    disregister(e) {
      wx.showLoading({ title: '提交中', mask: true })
      this.setData({
        submitFlag: true,
      })
      let url = this.data.status === '3' || this.data.status === '4' ? `${getApp().globalData.domain}api/distribution/distributor/apply/retry` : `${getApp().globalData.domain}api/distribution/distributor/apply/submit`
      common.invokeAPI(
        url,
        {
          projectId: getApp().globalData.mallId, credentialInfo: e.detail,
          applyWay: 2,// 1够酒换资格2申请支付押金
          inviteCode: this.data.superInviteCode,
          client: 2,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              wx.hideLoading()
              // 无需支付直接申请成功跳转首页
              if (res.d.data.payInfo.amount === 0) {
                // 调用成功直接跳转到首页弹框
                wx.navigateBack({ // 返回
                  delta: 1,
                })
                // if (this.data.auditSwitch === '2') {
                //   common.goback()
                // } else {
                //   const url = `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index?applystatus=success`
                //   common.goRoutePage(url, 'reLaunch')
                // }

              } else {
                // 拉起支付组件
                this.getpayOrNbr(res.d.data.payInfo.orderNbr)
              }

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
    getpayOrNbr(orderNbr) {
      let url = `${getApp().globalData.domain}api/distribution/pay/getPayNbr`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId, orderNbr },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              this.goPay(res.d.data)
            } else {
              common.showToast(res?.d?.msg || '支付失败')
            }
          },
          errorCallback: res => {
            common.showToast(res?.d?.msg || '支付失败')
          },
        }
      )
    },
    // 跳转支付
    goPay: function (res) {
      this.popPay.accquireOrderInfo(res)
      this.setData({
        isShowPay: true,
      })
    },
    closepayToast: function () {
      this.setData({
        isShowPay: false,
      })
      const url = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`
      common.goRoutePage(url, 'reLaunch')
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
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent('#popPay')
    },

  }))