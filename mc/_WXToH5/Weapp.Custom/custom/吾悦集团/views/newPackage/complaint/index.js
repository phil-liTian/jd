const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp(),
  { domain } = app.globalData

Page(master.build({
  data: {
    inputBottom: 0,
    inputTop: 0,
    wrapStyle: '',
    addressName: '',
    toastMessage: {
      icon: 'iconsuc',
      message: '感谢您的反馈',
      subMessage: '我们会第一时间处理',
      isShow: false,
    },
    textareaVal: '',
    disabled: false,
    isTelIpt: true,
    contact: '',
    currentTime: +new Date(),
    photoList: [],
    isClear: false,
    isSubmit: false,
    isLogin: true, // 表示是否登录
    currentIndex: '10',  // 10问题投诉, 20优化建议
    radioList: [
      {
        value: '10',
        label: '问题投诉',
      },
      {
        value: '20',
        label: '咨询建议',
      },
    ],
  },
  onLoad () {
    this.getMallName()
    this.setData({
      wrapStyle: `padding-top:${app.globalData.statusBarHeight + 44}px`,
      contact: common.getCookie('_mobile'),
    })
  },
  // 投诉类型--切换
  checkRadio (e) {
    this.setData({
      isClear: false,
    })
    const { value } = e.currentTarget.dataset
    this.setData({
      currentIndex: value,
      textareaVal: '',
      photoList: [],
      isClear: true,
    })
  },
  // 反馈记录
  getComplaintList: function () {
    var obcUrl = `${this.domain}a/custom/${app.globalData.mallId}/complaint/list`
    common.goRoutePage(obcUrl)
  },
  // 意见反馈内容input
  bindTextAreaInput: function (e) {
    this.setData({
      textareaVal: !e.detail.value.trim() ? '' : e.detail.value.replace(/[\r\n]/g, ''),
    })
  },
  bindTelInput: function (e) {
    this.setData({
      contact: e.detail.value,
    })
  },
  bindTelTab: function () {
    this.setData({
      isTelIpt: false,
    })
  },
  bindTelFocus: function (e) {
    this.setData({
      inputBottom: e.detail.height,
      inputTop: 'auto',
    })
  },
  bindTelBlur: function () {
    this.setData({
      inputBottom: 0,
      inputTop: 0,
    })
  },
  // 上传图片和删除图片时判断提交按钮状态，以及留言状态
  uploadStatus: function (e) {
    let fileList = []
    if (e.detail.hasOwnProperty('baseFilePaths')) {
      if (e.detail.baseFilePaths.length > 0) {
        e.detail.baseFilePaths.forEach(item => {
          let value = `${getApp().globalData.domain_dynamicImagePath}sp_mall/${item.replace(/\//g, '')}`
          fileList.push(value)
        })
      }
    }
    this.setData({
      photoList: fileList,
    })
  },
  // 提交反馈
  submitCompl: function () {
    let params = {
      MallID: getApp().globalData.mallId,
      // MallID: 10296,
      contact: this.data.contact,
      content: this.data.textareaVal,
      photos: this.data.photoList,
      backType: this.data.currentIndex,
    }
    if (this.data.textareaVal.length < 10) {
      return wx.showToast({
        icon: 'none',
        duration: 2000,
        title: '为更好的为您服务，请填写10字以上问题描述~',
      })
    }
    this.setData(
      {
        disabled: true,
        isClear: false,
      })
    common.invokeAPI(`${domain}api/customv3/WuYue/addFeedback`, params, {
      successCallback: (res) => {
        wx.hideLoading()
        if (res && res.m === 1) {
          if (res.d.bizCode === 1) {
            this.setData(
              {
                toastMessage: {
                  ...this.data.toastMessage,
                  isShow: true,
                },
              })
            setTimeout(() => {
              this.setData({
                toastMessage: {
                  ...this.data.toastMessage,
                  isShow: false,
                },
                textareaVal: '',
                photoList: [],
                isClear: true,
                disabled: false,
              })
              this.getComplaintList()
            }, 3000)
          } else {
            common.showToast(res.d.msg)
            setTimeout(() => {
              this.setData({
                disabled: false,
              })
            }, 3000)
          }
        }
      },
    }
    )
  },
  getMallName: function () {
    let postData = {
      ID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/home/Mall/Get`, postData, {
      successCallback: res => {
        if (res.d) {
          this.setData({ addressName: res.d.Name })
        }
      },
    })
  },
}))