const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight,
      hasQrcode: true, // 是否有有效二维码
      tenantStatus: {
        1: '已注册',
        2: '已删除',
        3: '已过期'
      }
    },

    onLoad: function (options) {
      if (options.code) { // 访客注册后跳转二维码
        this.setData({
          hasQrcode: true,
          qrcode: options.code,
          _type: options.type
        })
      } else if (options.params) { // 租户注册后跳转门卡展示
        let userInfo = JSON.parse(options.params)
        userInfo.Avatar = common.formatImgUrl(userInfo.Avatar)
        userInfo.State = options.state
        this.setData({
          userInfo: userInfo,
          _type: options.type
        })
      } else if (options.id) { // 历史列表进入
        this.setData({
          _type: options.type
        }, () => {
          this.getDetailById(options.id)
        })
        
      } else {
        wx.navigateBack({
          delta: -1
        })
      }
    },

    // 根据id获取对应数据
    getDetailById (id) {
      const postData = {
        MallID: app.globalData.mallId,
        ID: id
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/GetRecordDetail`

      common.invokeAPI(url, postData, {
        // isShowLoading: true,

        successCallback: (res) => {
          if (this.data._type == 0) {
            let userInfo = JSON.parse(res.d)
            userInfo.Avatar = common.formatImgUrl(userInfo.Avatar)
            userInfo.State = 1
            this.setData({
              userInfo: userInfo
            })
          }
        },

        errorCallback: (err) => {
          // 针对接口层面异常状态做特殊处理  2 租户删除  3 租户失效
          if (this.data._type == 1) {
            this.setData({
              qrcode: err.d
            })
          } else {
            if (!common.isNullOrEmpty(err.d) && [2, 3].includes(err.m)) {
              let userInfo = JSON.parse(err.d)
              userInfo.Avatar = common.formatImgUrl(userInfo.Avatar)
              userInfo.State = err.m
              this.setData({
                userInfo: userInfo
              })
            } else {
              common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
              // wx.navigateBack({
              //   delta: -1
              // })
            }
          }
        }
      })
    },

    // 去历史记录页面
    goHistoryPage () {
      const curPages =  getCurrentPages()
      if (curPages.length > 1 && curPages[1].route === 'custom/visitor/history/index') {
        wx.navigateBack({
          delta: 1
        })
      } else {
        const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/history`
        common.goRoutePage(url, "redirectTo")
      }
    },

    // 重新登记信息
    goRegisterPage (e) {
      const type = e.currentTarget.dataset.type
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/registerInfo?type=${type}`
      common.goRoutePage(url, "redirectTo")
    }
  })
)