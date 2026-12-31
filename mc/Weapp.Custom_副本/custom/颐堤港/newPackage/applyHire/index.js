// views/activity/record/result.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
import {getUserTypeById, applyMonthCard, getUserAuditInfo} from '../apis/hire'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      userMobile: '',
      readed: false,
      showPopup: false,
      showAgreement: false,
      Name: '',
      CarNumOne: '',
      CarNumTwo: '',
      UserType: '',
      agreeName: '',
      agreeCont: '',
      cnName: '',
      mobile: '',
      agreeTitle: '',
      defaultProvince: '',
      dfPlateNo: '',
      userTypeManagerList: [], // 协议
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getDetail()
      this.getAudit()
      let reg = /^(\d{3})\d{4}(\d{4})$/
      var userMobile = common.getCookie(siteCommon.Cookie_Mobile).replace(reg, '$1****$2')
      const {UserType} = options
      this.setData({
        agreeName:  UserType === 1? '月租车协议': '月租车协议',
        userMobile,
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
        UserType: +options.userType || 1,
      })
    },
    getAudit () {
      getUserAuditInfo().then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          cnName: res.d.cnName,
        })
      })
    },
    getDetail () {
      getUserTypeById({
        id: this.options.id,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const timeFormat = 'yyyy.MM.dd'
        const detail = res.d.data || {}
        this.setData({
          detail:{
            ...detail,
            effective: common.dateFormat(detail.effective, timeFormat),
            expiration: common.dateFormat(detail.expiration, timeFormat),
            end: common.dateFormat(detail.end || '',timeFormat),
            begin: common.dateFormat(detail.begin || '',timeFormat),
          },
        })
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
    },
    showAgree () {
      this.setData({
        showAgreement: true,
        agreeTitle: this.data.agreeName,
      })
    },
    _readAgree () {
      const readed = this.data.readed
      this.setData({
        readed: !readed,
      })
    },
    hideModal () {
      this.setData({
        showAgreement: false,
      })
    },
    hidePopup () {
      this.setData({
        showPopup: false,
      })
      const {domain, mallId} = getApp().globalData
      const {id,invalidMonthTime,plateList,userType} = this.options
      const url = `${domain}a/custom/${mallId}/ydg/buyCard?userType=${userType}&id=${id}&invalidMonthTime=${invalidMonthTime || ''}&plateList=${plateList || ''}&hasWaitOrEffect=${this.options.hasWaitOrEffect}`
      common.goRoutePage(url, 'redirectTo')
    },
    bindName (e) {
      this.setData({
        Name: e.detail.value,
      })
    },
    _tapEvent1 (e) {
      this.setData({
        CarNumOne: e.detail.plateNo,
      })
    },
    _tapEvent2 (e) {
      this.setData({
        CarNumTwo: e.detail.plateNo,
      })
    },
    bindCarNumOne (e) {
      this.setData({
        CarNumOne: e.detail.value,
      })
    },
    bindCarNumTwo (e) {
      this.setData({
        CarNumTwo: e.detail.value,
      })
    },
    applySub () {
      const {readed ,agreeName} = this.data
      if (!readed) {
        common.showToast(`请勾选${agreeName}`)
        return
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      const {id} = this.options
      applyMonthCard({
        UserType: id,
      }).then(res => {
        if(res.d.bizCode === 1) {
          this.hidePopup()
          // this.setData({
          //   showPopup: true,
          // })
        }
      })
    },
  })
)
