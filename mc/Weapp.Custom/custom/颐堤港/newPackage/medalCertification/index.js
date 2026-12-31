const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
import {getUserAuditInfo} from '../apis/hire'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // 页面状态 0:编辑 1:已通过 2:审核失败
      status: '',

      // 登录用户手机号
      mobile: '',

      // 隐私条款页面地址
      protocolPageUrl: '',

      // 员工勋章页面地址
      medalPageUrl: '',

      // 公司下拉是否显示
      companySelectIsShow: false,
      // 公司数据源
      companyArr: [],
      // 选择的公司
      selectedCompany: {
        id: null,
        name: '',
      },

      // 是否勾选已阅读复选框
      isCheck: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    resetStatus () {
      this.setData({
        status: '',
      })
    },
    onLoad ({status}) {
      this.checkOBC()
      this.setData({
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
      })
      this.getProtocolPageUrl()
      this.getMedalPageUrl()
      if(status) {
        this.setData({
          status: +status === 3 ? '' : +status,
        })
      }else {
        this.getStatus()
      }
    },
    getStatus () {
      getUserAuditInfo().then(res => {
        if (!res.d) {
          return
        }
        const { auditStatus,reason} = res.d
        this.setData({
          reason,
          status: auditStatus,
        })
      })

    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {},

    checkOBC: function () {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      common.invokeAPI(`${this.domain}api/user/user/GetMallCard`, requestData, {
        successCallback: function (res) {
        }, errorCallback: function (res) {
          var redirect = `${that.domain}a/custom/${getApp().globalData.mallId}/ytg/medalCertification`
          var url = `${that.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
          common.goRoutePage(url, 'redirectTo')
        },
      })
    },

    // 获取隐私条款页面地址
    getProtocolPageUrl () {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'YDG_PROTOCOL_KEY',
      }
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            const data = res.d
            that.setData({
              protocolPageUrl: data?.ConfigValue,
            })
          }
        },
      })
    },

    // 获取员工勋章页面地址
    getMedalPageUrl () {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'YDG_MEDAL_KEY',
      }
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            const data = res.d
            that.setData({
              medalPageUrl: data?.ConfigValue,
            })
          }
        },
      })
    },

    // 监听公司名称输入框聚焦
    handleCompanyNameFocus (e) {
      const value = e.detail.value
      this.handleCompanyNameInput({
        detail: {
          value,
        },
      })
      this.setData({
        companySelectIsShow: true,
      })
    },

    // 监听公司名称输入框输入
    handleCompanyNameInput (e) {
      const that = this
      const value = e.detail.value.replace(/(^\s*)|(\s*$)/g, '')
      if (value) {
        const requestData = { MallID: getApp().globalData.mallId, CnName: value }
        common.invokeAPI(`${this.domain}api/customv2/YiDiGang/GetCompanies`, requestData, {
          successCallback (res) {
            if (res.m === 1) {
              const data = res.d
                ? res.d.map(item => {
                    return {
                      id: item.id,
                      name: item.cnName,
                    }
                  })
                : []
              that.setData({
                companyArr: data,
              })
            }
          },
        })
      } else {
        that.setData({
          companyArr: [],
        })
      }
    },

    // 选择公司名称下拉
    handleCompanyNameSelect (e) {
      this.setData({
        companySelectIsShow: false,
        companyArr: [],
        selectedCompany: e.currentTarget.dataset.item,
      })
    },

    // 点击最外层DOM
    handleWrapClick () {
      this.setData({
        companySelectIsShow: false,
        companyArr: [],
        selectedCompany: this.data.selectedCompany,
      })
    },

    // 监听已阅读复选框勾选
    handleChangeCheck () {
      this.setData({
        isCheck: !this.data.isCheck,
      })
    },

    // 提交认证
    handleSubmit (e) {
      console.log('form发生了submit事件，携带数据为：', e.detail.value)
      if (!this.data.selectedCompany.id) {
        wx.showToast({
          title: '请填写公司名称！',
          icon: 'none',
        })
        return false
      }
      if (!e.detail.value.companyEmail) {
        wx.showToast({
          title: '请填写公司邮箱！',
          icon: 'none',
        })
        return false
      }
      if (e.detail.value.companyEmail.indexOf('@') === -1) {
        wx.showToast({
          title: '邮箱格式不正确！',
          icon: 'none',
        })
        return false
      }
      wx.showLoading()
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        Mobile: this.data.mobile,
        CompanyId: this.data.selectedCompany.id,
        Email: e.detail.value.companyEmail,
      }
      common.invokeAPI(`${this.domain}api/customv2/YiDiGang/PostAudit`, requestData, {
        successCallback (res) {
          wx.hideLoading()
          if (res.m === 1) {
            const data = res.d
            that.setData({
              status: data.auditStatus,
            })
          } else {
            wx.showToast({
              title: res.e,
              icon: 'none',
            })
          }
        },
        errorCallback: err => {
          wx.hideLoading()
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    // 跳转页面
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  })
)
