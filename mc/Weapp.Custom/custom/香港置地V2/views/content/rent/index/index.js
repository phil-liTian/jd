const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      leaseOrderListUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList`,
      isChecked: false,
      showAgreementModal: false,
      agreementContent: '',
      agreementLoading: false,
      leaseUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseItemsList`,
      agreementUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/Agreement`,
	  redirectUrl: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options){
    },
    changeCheck () {
      const isChecked = this.data.isChecked
      this.setData({
        isChecked: !isChecked,
      })
    },
    openAgreementModal () {
      this.setData({ showAgreementModal: true })
      if (this.data.agreementContent || this.data.agreementLoading) {
        return
      }
      this.setData({ agreementLoading: true })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseConfig`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: (res) => {
          let agreementContent = res.m === 1 && res.d ? res.d.Info || '' : ''
          this.setData({ agreementContent, agreementLoading: false })
        },
        errorCallback: () => {
          this.setData({ agreementLoading: false })
        },
      })
    },
    closeAgreementModal () {
      this.setData({ showAgreementModal: false })
    },
    preventAgreementTouchMove () {},
    _isCheck () {
      const { isChecked } = this.data
      if (!isChecked) {
        common.showToast('请先勾选物品租借协议')
        return false
      }
      return true
    },

    //获取用户会员信息判断是否开卡的
    _gotoOBCsync: function () {
      return new Promise(function (resolve,reject) {
        common.invokeAPI(api.UserGetMallCardForMember,//MallCardSetting/GetMallCardForMember
          { MallID: getApp().globalData.mallId }, {
            successCallback: function (res) {
              if (!!res.d) {
                resolve(res.d)
              }else{
                reject()
              }
            },
          })
      })
    },

    async goRent () {
      if (!this._isCheck()) {
        return
      }
      let obcset = await this._gotoOBCsync()
      let SyncState = obcset.SyncState
      // 异步开卡状态（0、不存在；1、处理中；2、成功；3、失败）
      if(SyncState == 2){
        //已开卡，则继续走下面流程
        const { leaseUrl } = this.data
        common.goRoutePage(leaseUrl)
      }else{
        //没开卡则跳去开卡
        let localurl = `${this.domain}a/custom/${getApp().globalData.mallId}/Lease/Index`
        var url = `${this.domain}a/user/${getApp().globalData.mallId}/OBC?redirectUrl=${encodeURIComponent(localurl)}`
        common.goRoutePage(url)
      }
    },

    goReturn () {
      if (!this._isCheck()) {
        return
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
