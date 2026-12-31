const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
var $mid = getApp().globalData.mallId

var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
var $Domain_invite_API = getApp().globalData.domain + 'api/invite/'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight + 44,
      pageIndex: 1,
      pageSize: 10,
      over: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      list: [],
      miniQrcode: '',
      isShow:false,
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44  ),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      $mid = getApp().globalData.mallId
     
      $Domain_invite_API = getApp().globalData.domain + 'api/invite/'
      this.getInvitedHistory()
      this.getInvitingActivity()
      this.setData({
        miniQrcode:
          api.ApiRootUrl_LiteApp +
          'WxMiniAppCode/GetWxaCodeUnlimit2?appid=' +
          getApp().globalData.appId +
          '&path=' +
          encodeURIComponent(
            '/' +
            getApp().globalData.mallId +
            '/ivt/pst?uid=' +
            common.getUid()
          ),
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
    /**
     * 获取数据
     */
    getInvitedHistory: function() {
      let _this = this
      if (_this.data.over) {
        return
      }
      var over = false,
        hasNoDataText = false,
        hasLoadingText = false,
        loadText = ''
      var requestData = {
        MallID: $mid,
        UID: common.getUid(),
        pageIndex: _this.data.pageIndex,
        pageSize: _this.data.pageSize,
      }
      common.invokeAPI($Domain_invite_API + 'Invite/GetInvitedHistory', requestData, {        successCallback: function(res) {
          let data = res.d
          var str = ''
          // 最后一页
          if (data.List != null) {
            var _count = data.InviteCount
            var _normalIndex = 0
            var _rewardCount = 0
            //是否有奖励
            if (data.List.length > data.InviteCount) {
              //处理头部数据
              for (var _i = 0; _i < data.List.length; _i++) {
                if (data.List[_i].RewardStatus != 1) {
                  _normalIndex = _i
                  var isfull = false
                  if (data.RewardCount >= data.LimitCount) {
                    isfull = true
                  }
                  for (var _j = _i; _j >= 0; _j--) {
                    if (isfull) {
                      data.List[_j].InviteIndex = 0
                    } else {
                      data.List[_j].InviteIndex = data.InviteCount - 1 - _j
                    }
                  }
                  break
                }
              }
              for (var _i = _normalIndex; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = _count
                _count--
                if (_count === 0) {
                  _count = data.InviteCount
                }
              }
            } else {
              for (var _i = 0; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = data.List.length - _i
              }
            }
            console.log(data)
            if (data.List.length < _this.data.pageSize) {
              over = true
              if (_this.data.pageIndex == 1 && data.List.length == 0) {
                hasNoDataText = true
              } else {
                hasLoadingText = true
                loadText = '以上为全部'
              }
            } else {
              hasLoadingText = true
              loadText = '正在加载中...'
            }
          } else {
            hasNoDataText = true
            over = true
            return
          }
          console.log(data.list)
          var list = _this.data.list.concat(data.List)
          console.log(list)
          _this.setData({
            list: list,
            hasLoadingText: hasLoadingText,
            hasNoDataText: hasNoDataText,
            loadText: loadText,
            over: over,
            pageIndex: ++_this.data.pageIndex,
          })
        },
        errorCallback: function() {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },
    /**
     * 下拉加载更多
     */
    loadMore: function() {
      this.getInvitedHistory()
    },
    getInvitingActivity: function () {
      let _this = this;
      return new Promise(function (resolve, reject) {
        var postData = { MallID: getApp().globalData.mallId }
        common.invokeAPI(
          getApp().globalData.domain + 'api/invite/Invite/GetInvitingActivity',          postData,
          {
            successCallback: function (res) {
              var data = res.d
              _this.setData({
                inviteData: data,
                isShow:true
              })
              resolve()
            },
            errorCallback: function (res) {
              reject()
            },
          }
        )
      })
    },
    //分享
    sharepop() {
      var _this = this
      if (this.data.inviteData) {
        this.setData({
          isShowpop: true,
        })
      } else {
        Promise.all([_this.getInvitingActivity()]).then((result) => {
          _this.setData({
            isShowpop: true,
          })
        }).catch((error) => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '邀请失败',
          })
        })
      }
    },
    //关闭分享弹框
    closepal() {
      this.setData({
        isShowpop: false,
      })
    },
    /**
      * 用户点击右上角分享
      */
    onShareAppMessage: function (res) {
      let _this = this
      var inviteData = _this.data.inviteData
      console.log(
        common.getShareUrl(
          getApp().globalData.domain + 'a/custom/' +
          getApp().globalData.mallId +
          '/invite/poster?id=' +
          inviteData.ID +
          '&uid=' +
          common.getUid()
        )
      )
      //console.log(common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'))
      if (!_this.data.isShow) {
        return
      }
      if(this.data.isShowpop){
        this.setData({
          isShowpop: false,
        })
      }
      return {
        title: inviteData.UserShareContent.Title,
        path: common.getShareUrl(
          getApp().globalData.domain + 'a/custom/' +
          getApp().globalData.mallId +
          '/invite/poster?id=' +
          inviteData.ID +
          '&uid=' +
          common.getUid()
        ),
        imageUrl: common.formatImgUrl(
          inviteData.UserShareContent.Poster,
          300,
          300,
          3,
          100,
          '_raw'
        ),
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.inviteData.UserShareContent.Title,
      }
    },
    //分享海报
    sendposter: function () {
      //生成小程序码
      this.setData({
        isShowpop: false,
        //isQrShow: true,
      })
      this.createBill()
    }, //生成海报
    createBill() {
      if (this.data.imgUrl) {
        this.setData({
          isQrShow: true,
        })
        return
      }

      var that = this
      var context = wx.createCanvasContext('myCanvas')
      wx.showLoading({
        title: '海报生成中',
      })
      Promise.all([
        //that.getShop(),
        that.getUserInfo(),
        that.getMallLogo(),
      ]).then(function () {
        that.getCanvasImg(function () {
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 750,
            height: 1200,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1800,
            canvasId: 'myCanvas',
            success(res) {
              that.setData({
                imgUrl: res.tempFilePath,
                isQrShow: true,
              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log(err)
            },
          })
        })
      })
    },//获取登录人信息
    getUserInfo: function () {
      let self = this
      var url = api.ApiRootUrl_User + 'user/GetUserAndMallCard'
      var data = {
        MallId: getApp().globalData.mallId,
      }
      return new Promise(function (resolve, reject) {
        if (!common.isLogin()) {
          self.setData({
            userAvatar: getApp().globalData.defaultImgUrl,
            userNickName: '',
          })
          resolve()
          return
        }
        common.invokeAPI(url, data, {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              self.setData({
                userAvatar: res.d.Avatar,
                userNickName: res.d.NickName,
              })
            }
            resolve()
          },
        })
      })
    },//得到商场logo
    getMallLogo: function (callback) {
      let self = this
      var mallLogoUrl = api.ApiRootUrl_Home +'Mall/Get'
      return new Promise(function (resolve, reject) {
        common.invokeAPI(
          mallLogoUrl,
          {
            ID: getApp().globalData.mallId,
          },
          {
            successCallback: function (res) {
              var logo=null
              if (res != null && res.d != null && res.d.Logo) {
                logo = common.formatImgUrl(res.d.Logo, 80, 80,3,100)
              }
              self.setData({
                mallLogo: logo||self.data.mallLogo,
                mallTitle: res.d.Name||'',
              })
              resolve()
            },
          }
        )
      })
    },
    getCanvasImg: function (successCallback) {
      var that = this
      // let tuanDetail = this.data.orderData.Order;
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件
      //二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.miniQrcode,
          success(res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      //海报图片
      let img = new Promise(function (resolve, reject) {
        wx.downloadFile({
          //url: that.data.shopdetail.PhotoList[0].Url,
          url: common.formatImgUrl(
            that.data.inviteData.ShareContent.Poster,750,750,3,100
          ),
          success(res) {
            that.setData({
              goodsImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      //头像
      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.formatImgUrl(that.data.userAvatar, 80, 80,3,100),
          success(res) {
            that.setData({
              logoImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      //底部图片
      let bottomImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url:
            'https://i1.mallcoo.cn/sp_mall//67i7vd73-e3fe-448b-ba29-de30c6fed40e.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              bottomImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      Promise.all([qr, img, logo, bottomImg])
        .then(function (res) {
          that.drawImg(function () {
            successCallback()
          })
        })
        .catch(function (e) {
          console.log('错误！')
        })
    },
    drawImg(successCallback) {
      var that = this
      var _userName = that.data.userNickName
      var _mallTitle = that.data.mallTitle
      var _sharetitle = that.data.inviteData.ShareContent.Title
      var ctx = wx.createCanvasContext('myCanvas')
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 750, 1230)

      ctx.font = `bold`
      ctx.setFontSize(30)
      ctx.setFillStyle('#444')
      ctx.fillText(_userName, 120, 75) //名字传入
      let w5 = ctx.measureText(_userName)
      //向你推荐一个好物
      ctx.setFontSize(24)
      ctx.setFillStyle('#444')
      ctx.fillText('邀您注册会员赢取超多豪礼', 410, 75)
      //画头像
      // that.circleImg(ctx, 32, 24, 72, 72); //logo
      that.circleImg(ctx, that.data.logoImg, 32, 24, 36) //画头像
      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 525, 910, 176, 176) //二维码
      ctx.drawImage(that.data.goodsImg, 0, 120, 750, 750) //商品图片
      ctx.drawImage(that.data.bottomImg, 0, 1100, 750, 104) //底部图片

      //底部文字
      ctx.setFontSize(28)
      ctx.setFillStyle('#444444')
      var { str1, str2 } = that.handleStr(_sharetitle, ctx) //title字符串处理传入
      ctx.fillText(str1, 50, 940) //头部1汇入
      if (str2) {
        ctx.setFillStyle('#444444')
        ctx.fillText(str2, 50, 980)
      }

      // ctx.setFontSize(28)
      // ctx.setFillStyle('#444444')
      // ctx.fillText(_sharetitle, 50, 800)
      ctx.fillText('长按识别右侧小程序码', 50, 1040)

      ctx.setTextAlign('center')
      ctx.setFontSize(28)
      ctx.setFillStyle('#fff')
      ctx.fillText(`· ${_mallTitle} ·`, 375, 1180)

      ctx.setTextBaseline('middle')
      ctx.setTextAlign('left')
      ctx.setFontSize(24)
      ctx.setFillStyle('#fee6b8')
      ctx.lineWidth = 2 //线条的宽度
      ctx.strokeStyle = '#fee6b8' //线条的颜色
      ctx.stroke()
      ctx.draw(true, function (e) {
        setTimeout(function () {
          console.log('图片画好了')
          successCallback()
        }, 500)
      })
    },
    circleImg(ctx, img, x, y, r) {
      var d = 2 * r
      var cx = x + r
      var cy = y + r
      ctx.save()
      ctx.beginPath()
      ctx.arc(cx, cy, r, 0, 2 * Math.PI)
      ctx.clip()
      ctx.drawImage(img, x, y, d, d)
      ctx.restore()
    },
    handleStr(str, ctx) {
      var arr = str.split('')
      var arr2 = []
      var str1 = ''
      var str2 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 400) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 400) {
          str2 += arr2[a]
        } else {
          str2 += '...'
          break
        }
      }
      return {
        str1,
        str2,
      }
    },
    saveFile() {
      var that = this
      // console.log(that.data.imgUrl);
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail(err) {
          console.log(err)
        },
        success(res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function (data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function (err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast("图片保存失败，请开启图片保存权限")

                wx.openSetting({
                  success(settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log(
                        '获取权限成功，给出再次点击图片保存到相册的提示。'
                      )
                    } else {
                      console.log(
                        '获取权限失败，给出不给权限就无法正常使用的提示'
                      )
                    }
                  },
                })
              }
            },
            complete(res) {
              console.log(res)
            },
          })
        },
      })
    },
    canvasIdErrorCallback: function (e) {
      console.error(e.detail.errMsg)
    },
    closeQrSharePop: function () {
      this.setData({
        isQrShow: false,
      })
    },
     canvasT() {
      var that = this
      //判断用户是否授权"保存到相册"
      wx.getSetting({
        success(res) {
          //没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail() {
                //用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast("图片保存失败，请开启图片保存权限")

                wx.openSetting({
                  success() {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success() {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            //用户已授权，保存到相册
            that.saveFile()
          }
        },
      })
      //that.saveFile()
    },
  })
)
