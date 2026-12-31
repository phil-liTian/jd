const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      isDoublemember:false,
      HJRightUrl:"",
      UnionRightUrl:''
    },
            // 获取配置的内容管理分类pid
            getMallExtentionConfig () {
              const postData = {
                MallID: app.globalData.mallId,
                ConfigKey: 'YJHJDoubleAgreement',
              }
              common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
                successCallback: (res) => {
                  if (res.d && res.d.ConfigValue) {
                    const ConfigValue = JSON.parse(res.d.ConfigValue)
                    console.log('ConfigValue',ConfigValue)
                    const HJRightUrl = ConfigValue.HJRightUrl
                    const UnionRightUrl = ConfigValue.UnionRightUrl
                    this.setData({
                      HJRightUrl,
                      UnionRightUrl
                    })

                  } else {
                    wx.showToast({
                      title: '访问异常,请重试',
                      icon: 'none',
                      duration: 2000,
                    })
                  }
                },
                errorCallback: (err) => {
                  wx.showToast({
                    title: typeof err.e == 'undefined' ? '访问异常,请重试' : err.e,
                    icon: 'none',
                    duration: 2000,
                  })
                }
              })
            },
    gohjrights (e) {
      const url = this.data.HJRightUrl
     common.goRoutePage(url)
    },
    goYjRights (e) {
      const postData = {
        Mallid:getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/IsDoubleMember`,postData,{
        successCallback:(res) => {
          const ismember = res.d;
          if (ismember) {
            this.setData({
              isDoublemember:true
            })
            const url = this.data.UnionRightUrl
            common.goRoutePage(url)

          } else {
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/member`
            common.goRoutePage(url)
          }
        }
      })
    },

    _isMember () {
      const postData = {
        Mallid:getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/IsDoubleMember`,postData,{
        successCallback:(res) => {
          const ismember = res.d;
          if (ismember) {
            this.setData({
              isDoublemember:true
            })
          }
        }
      })
    },
    onLoad: function () {
      // this._isMember()
      this.getMallExtentionConfig()
    },

    onReachBottom: function () {
    },

  })
)
