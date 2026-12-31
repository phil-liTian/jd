const master = require('../../utils/app/master.js')
const router = require('../../utils/route/route.js')
const common = require('../../utils/common.js')
const { frontBaseUrl } = require('../../extra/apis/apiConfig.js')
const { domain, scene } = getApp().globalData

Page(
  master.build({
    data: {
      url: `${domain}${frontBaseUrl}/routerPlanner`,
      showWeb: false,
      showJumpPage: false
    },

    onLoad (query) {
      this._options = query
      if( query?.H ) {
        query.path = decodeURIComponent(query.path)
      }
      const { mallId } = getApp().globalData
      // 需要ticket跳转至对方的小程序
      if (query?.NT) {
        // this.needTicketJump(query)
        this.setData({
          showJumpPage: true
        })
        return
      }
      
      this.initFlag = true
      let url = this.data.url
      if ( query?.path ) {
        url = query.path
      }      
      let _currenPage = 'c3c1ce'
      if ( url.includes('serviceList') ) {
        // 服务区列表
        _currenPage = '0bb87f'
      } 
      
      // else if ( url.includes('serviceDetail') ) {
      //   // 景区列表
      //   _currenPage = '9fd1e6'
      // }

      // %3F ===> ?
      const scAnonymousId = decodeURIComponent(wx.getStorageSync('sc_anonymous_id') || '')
      if ( url.includes('serviceList') || url.endsWith('routerPlanner') ) {
        common.saSetPageData({
          curentpage: _currenPage
        })
      }
      
      // 需要带ticket跳转至对方的h5页面
      if ( query?.H ) {
        if ( !query?.path ) {
          return wx.showToast({
            title: '参数错误',
            icon: 'none',
          })
        }
        this.setData({ url: query.path })
        this.needTicketJumpH5()
        return
      }
      
      this.setData({
        url: `${decodeURIComponent(`${url}${url.includes('%3F') ? '&' : '?'}mallId=${mallId}`)}&uid=${common.getUid()}&anonymousId=${scAnonymousId}`,
      }, () => {
        
        if ( this.data.url.includes('routerPlanner/serviceList') ) {
          wx.setNavigationBarColor({
            backgroundColor: '#c6d7eb',
            frontColor: '#000000',
            success: res => {
              console.log('res', res);
            },
            fail: err => {
              console.log('err', err);
            }
          })
        }
      })
      
      
      this.getLocation(false)
    },

    getLocation (force = true) {
      const { url } = this.data
      const hasQuery = url.indexOf('?') !== -1
      return new Promise((resolve, reject) => {
        wx.getLocation({
          type: force ? 'gcj02': 'wgs84',
          success: (res) => {
            this.initFlag = false
            this.setData({
              url: `${url}${hasQuery ? '&' : '?'}lat=${res.latitude}&${force ? 'lon' : 'lng'}=${res.longitude}`,
              showWeb: true,
            })
            resolve() 
          },
          fail: () => {
            wx.showModal({
              title: '提示',
              content: '请您打开地理位置授权',
              success: (res) => {
                if (res.confirm) {
                  wx.openSetting({
                    success: (res) => {
                      if (res?.authSetting['scope.userLocation']) {
                        wx.getLocation({
                          type: force ? 'gcj02': 'wgs84',
                          success: (res) => {
                            this.setData({
                              // url: `${this.data.url}&lat=${res.latitude}&lng=${res.longitude}`,
                              url: `${url}${hasQuery ? '&' : '?'}lat=${res.latitude}&${force ? 'lon' : 'lng'}=${res.longitude}`,
                              showWeb: true,
                            })
                            resolve() 
                          },
                        })
                      } else {
                        this.navBack(force)
                      }
                    },
                  })
                } else {
                  this.navBack(force)
                }
              },
              fail: () => {
                this.navBack(force)
              },
            })
          },
        })
      })
    },

    navBack (force) {
      if ( force ) {
        wx.showToast({
          title: '定位失败',
          icon: 'none',
        })
        setTimeout(() => {
          wx.navigateBack()
        }, 500)
      } else {
        this.setData({
          showWeb: true,
        })
      }
      
    },

    // 需要ticket跳转至对方的小程序
    needTicketJump ({ appId, path }) {
      if ( !appId || !path ) {
        return wx.showToast({
          title: '参数错误',
          icon: 'none',
        })
      }
      // wx.showModal({
      //   title: '温馨提示',
      //   content: '即将离开当前小程序',
      //   success: (res) => {
      //     console.log('res', res);
      //     if ( res.confirm ) {
      //       router.goRoutePage(`https://m.mallcoo.cn/a/liteapp/10296/navigateToMiniProgram?appId=${appId}&path=${path}?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease`, '', false, true)
      //       setTimeout(() => {
      //         this.withoutPageJump = true
      //       }, 500);
      //     } else if ( res.cancel ) {
      //       wx.navigateBack()
      //     }
      //   }
      // })
      // router.goRoutePage(`https://m.mallcoo.cn/a/liteapp/10296/navigateToMiniProgram?appId=${appId}&path=${path}?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease`, '', false, true)
      //     setTimeout(() => {
      //       this.withoutPageJump = true
      //     }, 500);
    },

    jump() {
      const { appId, path } = this._options
      router.goRoutePage(`https://m.mallcoo.cn/a/liteapp/${getApp().globalData.mallId}/navigateToMiniProgram?appId=${appId}&path=${path}?_needLogin%3D1%26_needTicket%3D1%26env%3Drelease`, '', false, true)
    },

    goback() {
      wx.navigateBack()
    },

    async needTicketJumpH5 () {
      await this.getLocation(true)
      const ticket = await router.getTicket()
      
      this.setData({
        url: `${this.data.url}&ticket=${ticket}`,
        showWeb: true,
      })
    },

    onShow () {
      // wx.showLoading({
      //   title: '加载中',
      // })
      // if ( this.initFlag ) return
      // wx.getLocation({
      //   type: 'wgs84',
      //   success:  (res) => {
      //     this.setData({
      //       url: `${this.data.url}&lat=${res.latitude}&lng=${res.longitude}`,
      //     })
      //   },
      // })
    },
    onloadWeb(){
      // wx.hideLoading()
    }
  })
)