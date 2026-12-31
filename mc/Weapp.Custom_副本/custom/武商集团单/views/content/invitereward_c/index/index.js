// custom/activity/invite.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js');
var $mid = getApp().globalData.mallId
var $Domain_custom_API = api.ApiRootUrl_Custom
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
var $Domain_invite_API = getApp().globalData.domain + 'api/invite/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteData: {},
      isShow: false,
      isShowpop: false, //分享弹框
      isQrShow: false,
      tuanName: '',
      cancelOrderShow: false,
      miniQrcode: '',
      billUrl: '',
      mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
      userAvatar: '',
      userNickName: '',
      mallTitle: '',
      showtab: false,
      shopName: '',
      shopLogo: 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png',
      shopFloor: '',
      shopTelphone: '',
      delivertypeName: '',
      isMember: false,
      isBindIDNum: false,
      currentSwiper: 0,
      isRewardShow: false,
      isShare:false
    },
    //分享
    sharepop() {
      if (!this.data.isMember) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      if (!this.data.isBindIDNum) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/cardinfo?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      this.setData({
        isShowpop: true,
      })
    },
    //关闭分享弹框
    closepal() {
      this.setData({
        isShowpop: false,
      })
    },
    //分享海报
    sendposter: function () {
      //生成小程序码
      this.setData({
        isShowpop: false,
        //isQrShow: true,
      })
      this.createBill()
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
    //生成海报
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
    },
    //得到商场logo
    getMallLogo: function (callback) {
      let self = this
      var mallLogoUrl = api.ApiRootUrl_Home + 'Mall/Get'
      return new Promise(function (resolve, reject) {
        common.invokeAPI(
          mallLogoUrl,
          {
            ID: getApp().globalData.mallId,
          },
          {
            successCallback: function (res) {
              var logo = null
              if (res != null && res.d != null && res.d.Logo) {
                logo = common.formatImgUrl(res.d.Logo, 80, 80, 3, 100)
              }
              self.setData({
                mallLogo: logo || self.data.mallLogo,
                mallTitle: res.d.Name || '',
              })
              resolve()
            },
          }
        )
      })
    },
    //保存文件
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
                      console.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                    } else {
                      console.log('获取权限失败，给出不给权限就无法正常使用的提示')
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
      //商品图片
      let img = new Promise(function (resolve, reject) {
        wx.downloadFile({
          //url: that.data.shopdetail.PhotoList[0].Url,
          url: common.formatImgUrl(that.data.inviteData.ShareContent.Poster, 750, 750, 3, 100),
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
          url: common.formatImgUrl(that.data.userAvatar, 80, 80, 3, 100),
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
          url: 'https://i1.mallcoo.cn/sp_mall//67i7vd73-e3fe-448b-ba29-de30c6fed40e.png',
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

    //获取登录人信息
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
    },

    //获取商场自定义商城名称
    getMallCustomName: function () {
      let self = this
      return new Promise(function (resolve, reject) {
        common.invokeAPI(
          api.ApiRootUrl_Shopping + 'Config/GetMallCustomName?_mid=' +
          getApp().globalData.mallId,
          {},
          {
            successCallback: function (res) {
              if (res != null && res.d != null) {
                let title = res.d
                if (common.isNullOrEmpty(title)) {
                  self.setData({
                    mallTitle: '到家电商',
                  })
                } else {
                  self.setData({
                    mallTitle: title,
                  })
                }
              } else {
                self.setData({
                  mallTitle: '到家电商',
                })
              }
              resolve()
            },
            errorCallback: function (res) {
              self.setData({
                mallTitle: '到家电商',
              })
              resolve()
            },
          }
        )
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
    
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (option) {
      console.log(this.data.navigationBarHeight)
      this.getInvitingActivity()
      this.getUserAndMallCard()
      var _this=this;
      Promise.all([_this.getUserAndMallCard(),_this.checkBindInNum()]).then(()=>{
        _this.setData({
          isShare:_this.data.isMember&&_this.data.isBindIDNum
        })
        if (!_this.data.isShare) {
          wx.hideShareMenu()
        }
      }).catch()
      $mid = getApp().globalData.mallId
      $Domain_invite_API = getApp().globalData.domain + 'api/invite/'
      this.setData({
        miniQrcode: api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaCodeUnlimit2?appid=' + getApp().globalData.appId + '&path=' +
          encodeURIComponent('/' + getApp().globalData.mallId + '/ivt/pst?uid=' + common.getUid()),
        id: option.id,
        jifen: getApp().globalData.jifen,
      })
     },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (res) {
      if (!this.data.isMember) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      if (!this.data.isBindIDNum) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/cardinfo?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      let _this = this
      var inviteData = _this.data.inviteData
      console.log(
        common.getShareUrl($Domain_custom_WebSite + $mid + '/invite/poster?id=' + inviteData.ID + '&uid=' + common.getUid() + '&from=singlemessage')
      )
      //console.log(common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'))
      if (!_this.data.isShow) {
        return
      }
      if (this.data.isShowpop) {
        this.setData({
          isShowpop: false,
        })
      }
      return {
        title: inviteData.UserShareContent.Title,
        path: common.getShareUrl($Domain_custom_WebSite + $mid + '/invite/poster?id=' + inviteData.ID + '&uid=' + common.getUid() + '&from=singlemessage'),
        imageUrl: common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'),
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.inviteData.UserShareContent.Title,
      }
    },
    getInvitingActivity: function () {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI($Domain_invite_API + 'Invite/GetInvitingActivity', postData,
        {
          successCallback: function (res) {
            var data = res.d
            if (data.Photo) {
              data.Photo = common.formatImgUrl(data.Photo, 750, 548, 3, 100)
            } else {
              data.Photo = "https://i1.mallcoo.cn/sp_mall/65jecf0b-c1bc-438d-89e2-a6c36c2ad9f2.png"
            }
            data.TimeShow = common.dateFormat(data.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(data.EndTime, 'yyyy.MM.dd')
            let ruleList = data.InviteRewardRuleList;
            data.partsCouponEmpty = false;
            for (var i in ruleList) {
              let num = i % 5;
              switch (num) {
                case 0:
                  ruleList[i].colorStyle = 'swiper-red'
                  break;
                case 1:
                  ruleList[i].colorStyle = 'swiper-brown'
                  break;
                case 2:
                  ruleList[i].colorStyle = 'swiper-yellow'
                  break;
                case 3:
                  ruleList[i].colorStyle = 'swiper-blue'
                  break;
                case 4:
                  ruleList[i].colorStyle = 'swiper-pink'
                  break;
              }
              ruleList[i].couponCount = 0;
              ruleList[i].showType = 0;
              for (var n in ruleList[i].CouponRuleList) {
                ruleList[i].couponCount += ruleList[i].CouponRuleList[n].RewardCount;
                if (ruleList[i].CouponRuleList[n].RemainCount == 0) {
                  data.partsCouponEmpty = true;
                  ruleList[i].partsCouponEmpty = true;
                }
              }
              ruleList[i].gameCount = 0;
              for (var m in ruleList[i].RewardGameList) {
                ruleList[i].gameCount += ruleList[i].RewardGameList[m].RewardCount;
                ruleList[i].RewardGameList[m].showTime = common.dateFormat(ruleList[i].RewardGameList[m].EStartTime, 'MM.dd HH:mm') + ' - ' + common.dateFormat(ruleList[i].RewardGameList[m].EEndTime, 'MM.dd HH:mm')
              }
            }
            let nodata = {}
            nodata.showType = 1;
            ruleList.push(nodata);
            _this.setData({
              inviteData: data,
              isShow: true,
            })
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },
    getUserAndMallCard: function () {
      let _this = this
      var postData = { MallID: $mid }
      let res = new Promise(function (resolve, reject) {
        common.invokeAPI(api.ApiRootUrl_Custom + 'common/GetUserAndMallCard',
          postData,
          {
            successCallback: function (res) {
              var data = res.d
              _this.setData({
                TotalBonus: data.TotalBonus,
                isMember: !common.isNullOrEmpty(data.CardNo)
              })
              resolve()
            },
            errorCallback: function (res) {
              console.log('GetUserAndMallCard----获取用户信息失败')
              resolve()
            },
          }
        )
      })
    },
    gotoRecordPage: function () {
      if (!this.data.isMember) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      if (!this.data.isBindIDNum) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/cardinfo?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      common.goRoutePage($Domain_custom_WebSite + $mid + '/invite/record')
    },
    gotoRewardPage: function () {
      if (!this.data.isMember) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      if (!this.data.isBindIDNum) {
        common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/cardinfo?_ops_id=23&redirectUrl=" + encodeURIComponent(this.pageUrl), "reLaunch");
        return false
      }
      common.goRoutePage($Domain_custom_WebSite + $mid + '/invite/reward')
    },
    onSwiperChange: function (e) {
      this.setData({
        currentSwiper: e.detail.current
      });
    },
    getRewardDetail: function (e) {
      let index = e.currentTarget.dataset.index;
      let rewardDetail = this.data.inviteData.InviteRewardRuleList[index];
      this.setData({
        rewardDetail: rewardDetail,
        isRewardShow: true
      })
    },
    //验证是否绑定身份证
    checkBindInNum: function () {
      let _this = this
      var postData = { MallID: $mid }
      let res = new Promise(function (resolve, reject) {
        common.invokeAPI(api.ApiRootUrl_Custom + 'WS/WSSelfServiceGetMemInfo',
          postData,
          {
            successCallback: function (res) {
              var data = res.d
              _this.setData({
                isBindIDNum: data.IsBind,
              })
              resolve()
            },
            errorCallback: function (res) {
              console.log('WSSelfServiceGetMemInfo----获取用户是否绑定出错')
              resolve()
            },
          }
        )
      })
    },
    closeRewardPop: function () {
      this.setData({
        isRewardShow: false
      })
    }
  })
)
