const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      isLogin: false
    },

    onLoad: function () {
      if (!common.isLogin()) {
        const pageUrl = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/index`
        common.goAuthPage(pageUrl)
      } else {
        this.getMallCard()
      }
    },

    // 获取会员卡信息,无会员卡跳转开卡页
    getMallCard: function() {
      const _this = this
      const postData = {
        MallId: app.globalData.mallId
      }
      common.invokeAPI(app.globalData.domain + 'api/user/user/GetMallCard', postData, {
        successCallback: function(res) {
          _this.setData({
            isLogin: true
          })
        },
        errorCallback: function(err) {
          if (err.m == 403) {
            _this.gotoOBC()
          } else {
            common.showToast(common.errMsg(err.e))
          }
        },
      })
    },

    // 跳转开卡页面
    gotoOBC () {
      const _this = this;
      const localurl = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/index`
      const url = app.globalData.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl)
      common.goRoutePage(url, "reLaunch")
    },

    // 去历史记录页面
    goHistoryPage () {
      const url = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/history`
      common.goRoutePage(url)
    },

    // 去内容填写页面
    goRegisterPage (e) {
      const type = e.currentTarget.dataset.type
      let routeUrl = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/registerInfo?type=${type}`
      // 进入租户页面调用接口判断租户是否有效
      if (type == 0) {
        const url = `${app.globalData.domain}api/custom/CDGHTD/CheckTenantExist`
        const postData = {
          UID: common.getUid(),
          MallID: app.globalData.mallId
        }
        common.invokeAPI(url, postData, {
          // isShowLoading: true,
  
          successCallback: (res) => {
            if (!common.isNullOrEmpty(res.d)) {
              routeUrl = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/infoDisplay?type=${type}&params=${res.d}&state=1`
            }
            common.goRoutePage(routeUrl)
          },
  
          errorCallback(err) {
            // 针对接口层面异常状态做特殊处理  2 租户删除  3 租户失效
            if (!common.isNullOrEmpty(err.d) && [2, 3].includes(err.m)) {
              routeUrl = `${app.globalData.domain}a/custom/${getApp().globalData.mallId}/visitor/infoDisplay?type=${type}&params=${err.d}&state=${err.m}`
              common.goRoutePage(routeUrl)
            } else {
              common.showToast(typeof err.e == 'undefined' || typeof err.e == 'null' ? '网络异常,请重试' : err.e)
            }
          }
        })
      } else {
        common.goRoutePage(routeUrl)
      }
    }
  })
)