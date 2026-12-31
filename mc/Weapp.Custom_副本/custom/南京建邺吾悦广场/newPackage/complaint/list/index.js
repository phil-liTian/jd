const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp(),
  { domain } = app.globalData

  Page(master.build({
    data: {
      title: '反馈记录',
      wrapStyle: '',
      feedbackList: [],
      isCanBind: [],
      configValue: {},
      toastMessage: {
        icon: 'iconsuc',
        message: '感谢您对我们的理解与支持',
        isShow: false,
      },
    },
    onLoad () {
      this.setData({
        wrapStyle: `padding-top:${app.globalData.statusBarHeight + 44}px`,
      })
      this.getFeedbackList()
      this.getCommit()
    },
    // 提交反馈
    getFeedbackList: function () {
      let params = {
        MallID: getApp().globalData.mallId,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(`${domain}api/customv3/WuYue/feedbackList`, params, {
          successCallback: (res) => {
            wx.hideLoading()
            if (res && res.m === 1) {
              let isCanBind = []
              if (res.d.data.length > 0) {
                res.d.data.forEach((item) => {
                  // console.log(item.zpjpf, 'ewrer')
                  isCanBind.push(+item.zpjpf === 0)
                })
              }
              this.setData({
                feedbackList: res.d.data,
                isCanBind,
              })
            }
            wx.hideLoading()
          },
        }
      )
    },
    // 预览图片
    previewImage: function (e) {
      let urls = []
      e.target.dataset.urls.forEach(item => {
        urls.push(item.fileUrl)
      })
      var current = e.target.dataset.index
  
      wx.previewImage({
        current: urls[current],
        urls,
      })
    },
    getstar: function (e) {
      let index = e.currentTarget.dataset.index
      // console.log(index, e, 'star星星')
      let feedbackList = this.data.feedbackList
      feedbackList[index].zpjpf = e.detail.star
      this.setData({
        feedbackList,
      })
    },
    submitMark: function (e) {
      // console.log(e, '客诉单号')
      let index = e.currentTarget.dataset.index
      let arr = this.data.isCanBind
      arr[index] = false
      let zsqno = e.currentTarget.dataset.zsqno
      let zpjpf = e.currentTarget.dataset.zpjpf
      let params = {
        MallID: getApp().globalData.mallId,
        zpjpf,
        zsqno,
      }
      common.invokeAPI(`${domain}api/customv3/WuYue/comment`, params, {
        successCallback: (res) => {
          if (res && res.m === 1) {
            this.setData({
              isCanBind: arr,
            })
            this.setData({
              'toastMessage.isShow': true,
            })
            setTimeout(() => {
              this.setData({
                'toastMessage.isShow': false,
              })
              this.getFeedbackList()
            }, 2000)
          }
        },
      })
    },
  
    getCommit: function () {
      let params = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'CustomerComplaintsHF',
      }
      common.invokeAPI(`${domain}api/custom/MallExtentionConfig/GetMallExtentionConfigByKey`, params, {
        successCallback: (res) => {
          if (res && res.m === 1) {
            this.setData({
              configValue: JSON.parse(res.d.ConfigValue),
            })
            // console.log('res,评论评论', res)
          }
        },
      })
    },
  }))