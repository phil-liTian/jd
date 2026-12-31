const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _oid: '', //订单id
      resultData: {}, //支付结果数据
      recommendData: {},
      commentData: {},
      isShow: false,
      motto: 'Hello World',
      userInfo: {},
      hasUserInfo: false,
      canIUse: wx.canIUse('button.open-type.getUserInfo'),
      imgUrl: '',
      qrImg: '',
      goodsImg: '',
      logoImg: '',
      rightImg: '',
      groupDetail: {}, //拼单详情
      serverTime: '', //系统时间
      setTimeInterval: '',
      beginShare: false,
      shareData: {},
      timeDiff: 0,
      timer: 0,
      isShow: false,
      isHiddenFriends: false,
      waiting: false,
      posterCanShare: false,
      isCanGotoDetail: true,
      posterdata: {},
      getData: true, //遍历获取信息
      qrCodeConfig: {},
    },
    getdata: function() {
      if (!this.data.getData) {
        return
      }
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        OrderId: self.data._oid,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Order/GetPayResult', postData, {
        successCallback: function(res) {
          var data = res.d
          var p_href = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/detail?oid=' + self.data._oid //查看订单链接
          var h_href = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index' //团购列表
          data.p_href = p_href
          data.h_href = h_href
          data.img = res.d.Payed ? self.domain_res + 'mobile/css/1.0.0/images/handlesuc-v3.png' : self.domain_res + 'mobile/css/1.0.0/images/handlefail-v3.png'
          data.title = data.Payed ? '支付成功' : '交易失败'
          self.getShareData(data.TuanId)
          if (data.TuanType == 2 && data.GroupId > 0) {
            self.getGroupDetail(data.GroupId, data.TuanId)
            self.getTuanDetail(data.GroupId, data.TuanId)
          }
          self.getTuanQrCodeConfig(data.TuanId)
          data.scoreDeducting = false
          if (data.IsUsedScore) {
            if (data.ScoreStatus == 70) {
              data.scoreDeducting = true
              self.setData({
                resultData: data,
              })
              self.getdata()
              return
            } else if (data.ScoreStatus == 90) {
              data.Payed = false
              data.img = self.domain_res + 'mobile/css/1.0.0/images/handlefail-v3.png'
              data.title = '交易失败'
            }
          }
          self.setData({
            resultData: data,
          })
        },
      })
    },
    getUid: function() {
      return common.getCookie('_uid') || ''
    },
    getGroupDetail: function(groupId, tuanId) {
      if (!this.data.getData) {
        return
      }
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: tuanId,
        GroupId: groupId,
        UserId: this.getUid(),
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/GetGroupDetail', postData, {
        successCallback: function(res) {
          console.log(JSON.stringify(res))
          if (res != null && res.d != null) {
            let groupDetail = res.d.GroupInfo
            if (groupDetail) {
              let serverTime = res.d.ServerTime * 1000
              let now = Date.now()
              let timeDiff = now - serverTime
              clearInterval(self.data.setTimeInterval)
              let timer = 0
              self.setData({
                timer: timer,
              })
              if (common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
                groupDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else {
                if (groupDetail.LeaderAvatar.indexOf('http') == -1) {
                  groupDetail.LeaderAvatar = common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80)
                }
              }
              if (!common.isNullOrEmpty(groupDetail.ExpireTime)) {
                groupDetail.ExpireTime = groupDetail.ExpireTime * 1000
              }
              let groupMemberInfos = groupDetail.GroupMemberInfos
              if (groupMemberInfos && groupMemberInfos.length > 0) {
                for (var n in groupMemberInfos) {
                  if (common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                    groupMemberInfos[n].Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (groupMemberInfos[n].Avatar.indexOf('http') == -1) {
                      groupMemberInfos[n].Avatar = common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80)
                    }
                  }
                }
              }
              let waiting = self.data.waiting
              let resultData = self.data.resultData
              if (resultData.Payed) {
                if (groupDetail.GroupStatus == 20) {
                  waiting = false
                  if (groupDetail.OfferedNumber == groupDetail.GroupPeopleNumber) {
                    waiting = true
                  }
                  self.setData({
                    canInvite: true,
                    waiting: waiting,
                  })
                } else if (groupDetail.GroupStatus == 40) {
                  resultData.title = '拼单成功'
                  self.setData({
                    resultData: resultData,
                    waiting: false,
                  })
                }
              }
              if (groupDetail.ExpireTime > 0) {
                if (groupDetail.ExpireTime > serverTime) {
                  self.timeInterval()
                }
              } else {
                self.getGroupDetail(groupId, tuanId)
              }
              self.setData({
                serverTime: serverTime,
                timeDiff: timeDiff,
                groupDetail: groupDetail,
              })
            }
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    //获取分享数据
    getShareData: function(tuanId) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        TuanId: tuanId,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/Share', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var data = res.d
            data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 80, 'jpg')
            self.setData({
              shareData: data,
            })
          }
        },
        errorCallback: function() {},
      })
    },

    getTuanDetail: function(groupId, tuanId) {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: tuanId,
        DataSource: 10,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/Detail', postData, {
        successCallback: function(res) {
          //console.log("Tuan/Detail = " + JSON.stringify(res))
          if (res != null && res.d != null) {
            var dataResult = res.d.Tuan
            let postdataBouns = 0
            let postdataPrice = dataResult.GroupPrice
            let postdataImg = dataResult.BigImage //生成海报需要
            dataResult.bigImageShare = common.formatImgUrl(dataResult.BigImage, 680, 380, 1, 80, 'jpg')
            dataResult.BigImage = common.formatImgUrl(dataResult.BigImage, 120, 120, 1, 80, 'jpg')
            dataResult.GroupPrice = dataResult.GroupPrice.toFixed(2)
            let url = '/' + getApp().globalData.mallId + '/tu/de?id=' + +tuanId + '-' + groupId //跳转链接
            dataResult.qrShare =
              api.ApiRootUrl_LiteApp +
              'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
              getApp().globalData.appId +
              '&path=' +
              encodeURIComponent(url) +
              '&mallId=' +
              getApp().globalData.mallId

            console.log('dataResult.qrShare = ' + dataResult.qrShare)
            dataResult.showPriceOnly = true
            if (dataResult.IsCompatFullScore) {
              if (dataResult.IsAllowScoreDeduct) {
                dataResult.showPriceOnly = false
                if (dataResult.Type == 2) {
                  dataResult.payScore = dataResult.GroupPayScore
                  dataResult.payAmount = dataResult.GroupPayAmount
                  postdataBouns = dataResult.GroupPayScore
                  postdataPrice = dataResult.GroupPayAmount
                }
                if (dataResult.payAmount > 0) {
                  dataResult.payment = '￥' + dataResult.payAmount
                  if (dataResult.payScore > 0) {
                    dataResult.payment += ' +' + dataResult.payScore + self.data.jifen
                  }
                } else {
                  if (dataResult.payScore > 0) {
                    dataResult.payment = dataResult.payScore + self.data.jifen
                  }
                }
              }
            }
            dataResult.AllowShare ? wx.showShareMenu() : wx.hideShareMenu()
            self.setData({
              tuanDetail: dataResult,
              posterdata: {
                titType: dataResult.Type, //团购 秒杀 拼团
                Bonus: postdataBouns,
                SkuPrice: postdataPrice,
                MarketPrice: dataResult.Price,
                Name: dataResult.Name, //商品名称
                goodsImg: common.formatImgUrl(postdataImg, 750, 750, 4, 80, 'jpg'), //商品图片
                miniQrcode: dataResult.qrShare, //分享链接地址
                bImg: 'https://i1.mallcoo.cn/sp_mall/66s7wbce-6d18-41da-b0ad-1f311feebbeb.png', //爆款图标
              },
            })
          }
        },
        errorCallback: function(res) {},
      })
    },
    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 100)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countDown: function() {
      let groupDetail = this.data.groupDetail
      if (groupDetail == null) {
        return
      }
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      let expire = groupDetail.ExpireTime
      if (!common.isNullOrEmpty(expire)) {
        let timeDifference = expire - serverTime - timer //时间差的毫秒数
        //console.log("timeDifference = " + timeDifference)
        if (timeDifference > 0) {
          var ms = Math.floor((timeDifference % 1000) / 100)
          var sec = Math.floor((timeDifference / 1000) % 60)
          var min = Math.floor((timeDifference / 1000 / 60) % 60)
          var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
          if (sec < 10) {
            sec = '0' + sec
          }
          if (min < 10) {
            min = '0' + min
          }
          if (hour < 10) {
            hour = '0' + hour
          }
          var day = ''
          if (days > 0) {
            day = days + '天'
          }
          groupDetail.lastTime = day + hour + ':' + min + ':' + sec + '.' + ms + '后结束'
        } else {
          clearInterval(this.data.setTimeInterval)
          let isCanGotoDetail = this.data.isCanGotoDetail
          if (isCanGotoDetail) {
            var url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/detail?oid=' + this.data._oid //查看订单链接
            common.goRoutePage(url, 'reLaunch')
            this.setData({
              isCanGotoDetail: false,
            })
          }
        }
      }
      timer += 100
      this.setData({
        timer: timer,
        groupDetail: groupDetail,
      })
    },

    //暂时不处理
    getRecommend: function() {
      // var imageIds = ['#CurrentRecommendImage', '#FailCurrentRecommendImage'];
      // payresult.hideImage(imageIds);
      // payresult.tapUnDelegateImage(imageIds);
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 3,
        SubModuleID: 32,
        AppId: getApp().globalData.appId,
      }
      common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData, {
        successCallback: function(res) {
          if (res.d != null && res.d.Photo != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 240, 1, 80, 'jpg')
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      })
    },
    canvasT() {
      if (!this.data.posterCanShare) {
        return
      }
      var that = this
      var context = wx.createCanvasContext('myCanvas')
      wx.canvasToTempFilePath({
        x: 0,
        y: 0,
        width: 320,
        height: 360,
        destWidth: 300 * 3,
        fileType: 'jpg',
        destHeight: 337.5 * 3,
        canvasId: 'myCanvas',
        success(res) {
          that.setData({
            imgUrl: res.tempFilePath,
          })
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
                    common.showToast('图片保存失败，请开启图片保存权限')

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
        complete(res) {
          console.log(res)
        },
        fail(err) {
          console.log('')
        },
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
            success: function(data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function(err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast('图片保存失败，请开启图片保存权限')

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
    canvasIdErrorCallback: function(e) {
      console.error(e.detail.errMsg)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        _oid: options.oid,
        jifen: getApp().globalData.jifen,
      })
      this.getdata()
      this.getRecommend()
      if (getApp().globalData.userInfo) {
        this.setData({
          userInfo: getApp().globalData.userInfo,
          hasUserInfo: true,
        })
      } else if (this.data.canIUse) {
        // 由于 getUserInfo 是网络请求，可能会在 Page.onLoad 之后才返回
        // 所以此处加入 callback 以防止这种情况
        getApp().userInfoReadyCallback = res => {
          this.setData({
            userInfo: res.userInfo,
            hasUserInfo: true,
          })
        }
      } else {
        // 在没有 open-type=getUserInfo 版本的兼容处理
        wx.getUserInfo({
          success: res => {
            getApp().globalData.userInfo = res.userInfo
            this.setData({
              userInfo: res.userInfo,
              hasUserInfo: true,
            })
          },
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    getCanvasImg: function() {
      var that = this
      let tuanDetail = this.data.tuanDetail
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件
      let qr = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: tuanDetail.qrShare,
          success(res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      let img = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: tuanDetail.bigImageShare,
          success(res) {
            that.setData({
              goodsImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7awb17e8-67d8-48f0-a914-d814eb01104e.png',
          success(res) {
            that.setData({
              logoImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      })

      let rightImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//61e2h58b-9ce1-499a-9866-79caf45ef2a7.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              rightImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      })
      Promise.all([qr, img, logo]).then(function(res) {
        that.drawImg()
      })
    },
    closepop: function() {
      this.setData({
        isShow: false,
      })
    },
    drawImg() {
      var ctx = wx.createCanvasContext('myCanvas')
      // ctx.setFillStyle('green')
      // ctx.fillRect(200, 0, 100, 20)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 320, 360)
      var that = this
      let tuanDetail = this.data.tuanDetail
      ctx.setFontSize(16)
      ctx.setFillStyle('#000')
      var { str1, str2 } = that.handleStr(tuanDetail.Name) //字符串处理
      ctx.fillText(str1, 10, 245)
      ctx.setFontSize(16)
      ctx.fillText(str2, 10, 270)
      ctx.setFontSize(14)
      ctx.setFillStyle('#aaa')
      ctx.fillText('拼单价格', 10, 305)
      ctx.setFontSize(16)
      ctx.setFillStyle('#ff8512')
      if (tuanDetail.showPriceOnly) {
        ctx.fillText('￥' + tuanDetail.GroupPrice, 67, 304) //价格传入
      } else {
        ctx.fillText(tuanDetail.payment, 67, 304) //价格传入
      }
      ctx.setFontSize(13)
      ctx.setFillStyle('#020202')
      ctx.fillText('长按识别右侧二维码', 10, 330)
      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 210, 255, 80, 80) //二维码
      ctx.drawImage(that.data.goodsImg, 10, 45, 300, 166) //商品图片
      ctx.drawImage(that.data.logoImg, 10, 5, 72, 30) //logo
      ctx.drawImage(that.data.rightImg, 100, 7, 210, 26) //右边图片
      // that.roundRectColor(ctx, 90, 5, 220, 30, 30)
      // ctx.setFontSize(14)
      // ctx.setFillStyle('#fff')
      // ctx.fillText('就等你了，赶快来参加拼单吧！', 105, 25)
      ctx.draw(true, function(e) {
        that.setData({
          posterCanShare: true,
        })
      })
    },
    handleStr(str) {
      let len = str.length
      let str1 = '',
        str2 = ''
      str1 = str.slice(0, 15)
      if (len > 25) {
        str2 = str.slice(16, 24) + '...'
      } else {
        str2 = str.slice(16)
      }
      return {
        str1,
        str2,
      }
    },
    //绘制一个矩形
    roundRectColor(context, x, y, w, h, r) {
      //绘制圆角矩形（纯色填充）
      context.save()
      // context.fillStyle = "#fda24c";
      // context.strokeStyle = '#fda24c';
      // const grd = context.createLinearGradient(0, 0, 200, 0);
      // grd.addColorStop(0, '#fda24c')
      // grd.addColorStop(1, '#ff8512')
      // context.setFillStyle(grd)
      // context.strokeStyle = grd
      context.setFillStyle('#abc')
      context.setStrokeStyle('#abc')
      context.lineJoin = 'round' //交点设置成圆角
      context.lineWidth = r
      context.strokeRect(x + r / 2, y + r / 2, w - r, h - r)
      context.fillRect(x + r, y + r, w - r * 2, h - r * 2)
      context.stroke()
      context.closePath()
    },
    getUserInfo: function(e) {
      console.log(e)
      getApp().globalData.userInfo = e.detail.userInfo
      this.setData({
        userInfo: e.detail.userInfo,
        hasUserInfo: true,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (this.data.groupDetail != null) {
        let timeDiff = this.data.timeDiff
        let serverTime = Date.now() - timeDiff
        this.setData({
          serverTime: serverTime,
        })
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        timer: 0,
        getData: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        timer: 0,
        getData: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + this.data.resultData.TuanId //跳转链接;
      let canInvite = this.data.canInvite
      if (canInvite) {
        url += '&gid=' + this.data.resultData.GroupId
      }
      return {
        title: this.data.shareData.Title,
        path: common.getShareUrl(url),
        imageUrl: this.data.shareData.Picture,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.Title,
        query: 'oid=' + this.data._oid + '&changeMid=' + getApp().globalData.mallId,
      }
    },

    //点击分享操作
    shareThis: function() {
      this.setData({
        beginShare: true,
      })
      this.getCanvasImg()
    },
    sharePoster: function() {
      this.setData({
        beginShare: false,
        isShow: true,
      })
    },
    closepal: function() {
      this.setData({
        beginShare: false,
      })
    },
    payAgain: function(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url, 'reLaunch')
    },
    checkOrder: function(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url, 'reLaunch')
    },
    getTuanQrCodeConfig(tuanId) {
      common.invokeAPI(
        api.ApiRootUrl_Tuan + 'Enterprise/QueryEnterpriseConfig',
        {
          MallId: getApp().globalData.mallId,
          TuanId: tuanId,
          Channel: 1,
          DataSource: 10,
          PageLocation: 2, // 2：支付结果页
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              if (res.d.BusinessConfigId) {
                this.setData({
                  qrCodeConfig: {
                    businessConfigId: res.d.BusinessConfigId,
                    extend: {
                      codeType: 2,
                      codeTitle: res.d.Extend.MainTitle,
                      codeDesc: res.d.Extend.SubTitle,
                    },
                  },
                })
                this.selectComponent('#mcQyCode').init(this.data.qrCodeConfig)
              }
            }
          },
        }
      )
    },
  })
)
