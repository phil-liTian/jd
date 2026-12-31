const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _isShow: false,
      showRights: false,
      medalId: '',
      detailInfo: {},
      customMedalConfig: {},
      missionList: [],
      imgUrl: '',
      isQrShow: false,
      qrImg: '',
      medalImage: '',
      NickName: '',
      hasread: false,
      medalPhoto: '',
      staticMedalPhoto: '',
      showPage: true,
      medalenName: [],
      rewardList: [],
      persent: 1,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function(options) {
      wx.getSystemInfo({
        success: res => {
          this.setData({
            persent: res.windowWidth / 375,
          })
        },
      })
      const hasread = options.hasread

      this.setData({
        hasread,
      })
      if (options.medalId) {
        this.setData({
          medalId: options.medalId,
        })
        this._getUserInfo()
        await this._getMedalDetail(options.medalId)
        await this._getCustomConfig(options.medalId)
      }
    },
    _getimsInfo(id) {
      // 6891、6892
      wx.request({
        url: 'http://imssend.service-t.mallcoo.cn/api/imsquery/GetPlanByID', //仅为示例，并非真实的接口地址
        data: {
          MallID: getApp().globalData.mallId,
          PlanID: id,
        },
        method: 'POST',
        header: {
          'content-type': 'application/json', // 默认值
        },
        success: res => {
          console.log('勋章ims', res)
          const Data = res.data.Data
          this.setData({
            BonusResource: Data?.BonusResource,
            CouponResource: Data?.CouponResource,
            GameResource: Data?.GameResource,
            GroupByResource: Data?.GroupByResource,
            LotteryResource: Data?.LotteryResource,
            ReachedResource: Data?.ReachedResource,
          })
        },
      })
    },
    _getUserInfo() {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, params, {
        successCallback: res => {
          this.setData({
            NickName: res.d.NickName,
          })
        },
      })
    },
    _shareMedal() {
      this.createBill()
    },
    async _getCustomConfig(medalId) {
      const param = {
        MallID: getApp().globalData.mallId,
      }
      const customMedal = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/Sanlitun/medaConfig`, param)
      const customMedalList = customMedal.d.data
      const customMedalInfo = customMedalList.filter(ele => ele.medalId == medalId)
      const detailInfo = this.data.detailInfo
      const hasread = this.data.hasread

      this.setData({
        showPage: false,
      })
      if (customMedalInfo.length > 0) {
        const customMedalConfig = customMedalInfo[0]
        const rewardList = customMedalConfig.rewardList
        const medalenName = customMedalConfig.name_en.split('+&')
        customMedalConfig.icon = common.formatImgUrl(customMedalConfig.icon)
        if (customMedalConfig.gifUrl) {
          //点亮动态图
          customMedalConfig.gifUrl = common.formatImgUrl(customMedalConfig.gifUrl)
        }
        if (customMedalConfig.dynamicBadge) {
          //点亮之后的 动态图
          customMedalConfig.dynamicBadge = common.formatImgUrl(customMedalConfig.dynamicBadge)
        }
        if (customMedalConfig.greyMedalImg) {
          //未解锁
          customMedalConfig.greyMedalImg = common.formatImgUrl(customMedalConfig.greyMedalImg)
        }
        if (!detailInfo.hasObtained) {
          this.setData({
            medalPhoto: customMedalConfig.greyMedalImg,
          })
        }
        if (detailInfo.hasObtained && hasread == 'false') {
          //已解锁 未阅读
          this.setData({
            medalPhoto: customMedalConfig.gifUrl,
          })
          setTimeout(() => {
            this.setData({
              medalPhoto: customMedalConfig.dynamicBadge,
            })
          }, 3000)
        } else if (detailInfo.hasObtained && hasread == 'true') {
          this.setData({
            medalPhoto: customMedalConfig.dynamicBadge,
          })
        }
        this.setData({
          customMedalConfig,
          medalenName,
          rewardList,
        })
      }
    },
    async _getMedalDetail(medalId) {
      const params = {
        medalId,
        mallId: getApp().globalData.mallId,
      }
      const detail = await common.invokeAPI(`${getApp().globalData.domain}api/medal/custom/medal/getMedalDetail`, params)
      const detailInfo = detail.d
      const medalPhoto = common.formatImgUrl(detailInfo.photo, 750, 750, 1, 100, '_raw')

      if (detailInfo.acquireTime) {
        detailInfo.acquireTime = common.dateFormat(detailInfo.acquireTime, 'M.d')
      }
      if (detailInfo.medalDescImg) {
        detailInfo.medalDescImg = common.formatImgUrl(detailInfo.medalDescImg)
      }
      if (detailInfo.showStartTime) {
        detailInfo.showStartTime = common.dateFormat(detailInfo.showStartTime, 'M.d')
      }
      if (detailInfo.showEndTime) {
        detailInfo.showEndTime = common.dateFormat(detailInfo.showEndTime, 'M.d')
      }

      const missionList = detailInfo.missionList
      for (const item of missionList) {
        if (item.showProgress) {
          //进度型
          item.progress = parseInt((item.progressCount / item.targetCount) * 100) >= 100 ? '100' : parseInt((item.progressCount / item.targetCount) * 100)
          if (item.progress > 0 && item.progress < 100) {
            item.statusName = '去打卡'
          }
          if (item.progress == 0) {
            item.statusName = '去查看'
          }
        } else {
          //非进度型
          if (item.missionStatus == 1 || item.missionStatus == 2 || item.missionStatus == 3 || item.missionStatus == 7) {
            item.statusName = '去查看'
          }
        }

        if (item.missionStatus === 4 || item.missionStatus === 5 || item.missionStatus === 8) {
          item.statusName = '已完成'
        } else if (item.missionStatus === 6 || detailInfo.hasEnded) {
          item.statusName = '已结束'
        }
      }
      this.setData({
        staticMedalPhoto: medalPhoto,
        detailInfo,
        missionList,
      })
    },
    goPrize(e) {
      const { prize } = e.currentTarget.dataset
      console.log('prize', prize)
      this._goPrizeDetail(prize)
    },
    _getGameUrl(prize) {
      const lotteryType = prize.lotteryType
      const prizeId = prize.prizeId
      let url = ''
      switch (lotteryType) {
        case 1:
          url = `${getApp().globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${prizeId}&_needLogin=1`
          break
        case 2:
          url = `${getApp().globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${prizeId}&_needLogin=1`
          break
        case 3:
          url = `${getApp().globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${prizeId}&_needLogin=1`
          break
        case 4:
          url = `${getApp().globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${prizeId}&_needLogin=1`
          break
        case 5:
          url = `${getApp().globalData.domain}a/game?mallId=${getApp().globalData.mallId}&id=${prizeId}&gameName=wheel`
          break
        case 6:
          url = `${getApp().globalData.domain}a/game?mallId=${getApp().globalData.mallId}&id=${prizeId}&gameName=blindboxdetial`
          break
        case 7:
          url = `${getApp().globalData.domain}a/lipstickmachine/${getApp().globalData.mallId}/webview/index?id=${prizeId}&gameName=dan`
          break
        case 8:
          url = `${getApp().globalData.domain}a/lipstickmachine/${getApp().globalData.mallId}/webview/index?id=${prizeId}&gameName=eggTwisting`
          break
        case 9:
          url = `${getApp().globalData.domain}a/game?mallId=${getApp().globalData.mallId}&id=${prizeId}&gameName=shake`
          break
        case 10:
          url = `${getApp().globalData.domain}a/game?mallId=${getApp().globalData.mallId}&id=${prizeId}&gameName=scratch`
          break
        case 11:
          url = `${getApp().globalData.domain}a/game?mallId=${getApp().globalData.mallId}&id=${prizeId}&gameName=slotmachine`
          break
        case 12:
          url = `${getApp().globalData.domain}a/game/play.html?mallId=${getApp().globalData.mallId}&id=${prizeId}`
          break
      }
      return url
    },
    _goPrizeDetail(prize) {
      const prizeType = prize.Code
      const couponUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`
      const pointUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
      let gameUrl = ``
      let fullGiveUrl = ''
      let tuanUrl = ''
      if (prizeType === 3) {
        gameUrl = this._getGameUrl(prize)
      }
      if (prizeType === 4) {
        //满赠
        fullGiveUrl = `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}/IncentiveInfo/detail?ibrID=${prize.prizeId}`
      }
      if (prizeType === 5) {
        //团购
        tuanUrl = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${prize.prizeId}`
      }
      switch (prizeType) {
        case 'coupon': //券
          common.goRoutePage(couponUrl)
          break
        case 'integral': //积分
          common.goRoutePage(pointUrl)
          break
        case 3: //抽奖
          common.goRoutePage(gameUrl)
          break
        case 4: //满赠
          common.goRoutePage(fullGiveUrl)
          break
        case 5: //团购
          common.goRoutePage(tuanUrl)
          break
      }
    },
    bolckCondition() {
      this.setData({
        _isShow: true,
      })
    },
    hideMask() {
      this.setData({
        isQrShow: false,
      })
    },
    bindshowRights() {
      this.setData({
        showRights: true,
      })
    },
    closePopup() {
      this.setData({
        _isShow: false,
        showRights: false,
      })
    },
    goMession(e) {
      const { url, missionstatus, name } = e.currentTarget.dataset
      console.log('name', name)
      if (missionstatus === 6 || missionstatus === 4 || missionstatus === 5 || missionstatus === 8 || name == '已结束') {
        return
      }
      common.goRoutePage(url)
    },
    createBill() {
      var that = this
      wx.showLoading({
        title: '海报生成中',
        duration: 3000,
      })
      that.getCanvasImg(function() {
        wx.canvasToTempFilePath(
          {
            x: 0,
            y: 0,
            width: 750,
            height: 1204,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1806,
            canvasId: 'myCanvas',
            success(res) {
              console.log('res = ', res.tempFilePath)
              that.setData({
                imgUrl: res.tempFilePath,
                isQrShow: true,
              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log('err', err)
            },
          },
          that,
        )
      })
    },
    getCanvasImg: function(successCallback) {
      var that = this
      //二维码
      let qr = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/744etf29-bc01-4a1d-92ce-43ae68a129f5.png',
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

      //勋章图片
      let img = new Promise(function(resolve, reject) {
        let url = that.data.staticMedalPhoto
        // let url = 'https://i1.mallcoo.cn/sp_mall/7644of62-bf46-47dc-856e-322fc698b5bf.png'
        wx.downloadFile({
          url: url,
          success(res) {
            that.setData({
              medalImage: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('画勋章错误', err)
      })

      Promise.all([qr, img])
        .then(function(res) {
          that.drawImg(function() {
            successCallback()
          })
        })
        .catch(function(e) {
          console.log('错误！')
        })
    },
    drawImg(successCallback) {
      let that = this
      let persent = this.data.persent
      var ctx = wx.createCanvasContext('myCanvas', this)
      ctx.setFillStyle('#000')
      ctx.fillRect(0, 0, 750, 1130)
      ctx.setFillStyle('#fff')
      ctx.fillRect(5, 5, 740, 1118)
      const str1 = `${that.data.NickName}收获了一枚徽章`
      ctx.setFillStyle('#000')
      ctx.setFontSize(30)
      const str1_w = ctx.measureText(str1).width
      ctx.fillText(str1, 20, 48)
      ctx.fillText(str1, 20, 48)
      ctx.setLineWidth(3)
      ctx.beginPath()
      ctx.moveTo(0, 65)
      ctx.lineTo(str1_w + 20, 65)
      ctx.stroke()

      const str2 = that.data.detailInfo.name

      ctx.setFillStyle('#000')
      ctx.setFontSize(40)
      ctx.fillText(str2, 20, 128)
      ctx.fillText(str2, 20, 128)

      const str2_w = ctx.measureText(str2).width
      if (that.data.detailInfo.classifyName) {
        const str3 = `${that.data.detailInfo.classifyName}`
        const str3_w = ctx.measureText(str3).width

        ctx.setFillStyle('#000')
        ctx.setFontSize(34)
        ctx.fillText(str3, str2_w + 67, 120)

        that.roundRect(ctx, str2_w + 48, 85, str3_w + 10, 50, 25, {
          type: 'stroke',
          fillColor: '#fff',
          strokeColor: '#000',
        })

        ctx.setLineWidth(3)
        ctx.beginPath()
        ctx.moveTo(0, 150)
        ctx.lineTo(str2_w + str3_w + 70, 150)
        ctx.stroke()
      } else {
        ctx.setLineWidth(3)
        ctx.beginPath()
        ctx.moveTo(0, 162)
        ctx.lineTo(str2_w + 43, 162)
        ctx.stroke()
      }

      const x = (750 - 580) / 2
      ctx.drawImage(that.data.medalImage, x, 162, 580, 580) //勋章

      if (that.data.customMedalConfig.color) {
        const grd = ctx.createLinearGradient(5, 684, 5, 1120)
        grd.addColorStop(0, '#FFF')
        grd.addColorStop(1, that.data.customMedalConfig.color)
        ctx.setFillStyle(grd)
      } else {
        const grd = ctx.createLinearGradient(5, 684, 5, 1120)
        grd.addColorStop(0, '#FFF')
        grd.addColorStop(1, '#FF9CF0')
        ctx.setFillStyle(grd)
      }

      ctx.fillRect(5, 684, 740, 440)

      const str4 = 'LET’S'
      ctx.setFillStyle('#000')
      ctx.setFontSize(62)
      ctx.fillText(str4, 20, 855)
      ctx.fillText(str4, 20, 855)
      const str5 = 'PLAY'
      ctx.setFillStyle('#000')
      ctx.setFontSize(62)
      ctx.fillText(str5, 20, 912)
      ctx.fillText(str5, 20, 912)

      const str6 = 'FASHION'
      ctx.setFillStyle('#000')
      ctx.setFontSize(62)
      ctx.fillText(str6, 20, 970)
      ctx.fillText(str6, 20, 970)

      const str7 = '一起来三里屯太古里收集吧！'
      ctx.setFillStyle('#000')
      ctx.setFontSize(24)
      ctx.fillText(str7, 20, 1100)
      ctx.fillText(str7, 20, 1100)

      const str8 = '这是我的徽章!'
      ctx.setFillStyle('#000')
      ctx.setFontSize(24)
      ctx.fillText(str8, 20, 1072)
      ctx.fillText(str8, 20, 1072)

      const str9 = `${that.data.detailInfo.acquireTime}`
      ctx.setFillStyle('#000')
      ctx.setFontSize(64)
      ctx.fillText(str9, 20, 1040)
      ctx.fillText(str9, 20, 1040)

      const str10 = 'Get'
      const str9_w = ctx.measureText(str9).width

      ctx.setFillStyle('#000')
      ctx.setFontSize(34)
      ctx.fillText(str10, str9_w + 36, 1016)
      ctx.fillText(str10, str9_w + 36, 1016)

      const qr_x = 750 - 240
      const qr_y = 1130 - 240
      const qr_width = 210
      const qr_height = 210
      ctx.drawImage(that.data.qrImg, qr_x, qr_y, qr_width, qr_height)
      ctx.draw(true, function() {
        setTimeout(function() {
          console.log('图片画好了')
          successCallback()
          wx.hideLoading()
          that.saveImg()
        }, 500)
      })
    },
    saveImg() {
      let _this = this
      wx.getSetting({
        success(res) {
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //这里是用户同意授权后的回调
                _this.commitImg()
              },
              fail() {
                //这里是用户拒绝授权后的回调
                wx.showModal({
                  title: '保存图片需要授权',
                  confirmColor: '#036EB8',
                  success(res) {
                    if (res.confirm) {
                      wx.openSetting({
                        success(res) {},
                      })
                    } else if (res.cancel) {
                      wx.openSetting({
                        success(res) {},
                      })
                    }
                  },
                })
              },
            })
          } else {
            //用户已经授权过了
            _this.commitImg()
          }
        },
      })
    },
    //保存文件
    commitImg() {
      // 调用 wx.canvasToTempFilePath方法
      wx.canvasToTempFilePath({
        //通过id 指定是哪个canvas
        canvasId: 'myCanvas',
        fileType: 'jpg',
        success(res) {
          //成功之后保存到本地
          console.log('res', res)
          wx.saveImageToPhotosAlbum({
            filePath: res.tempFilePath,
            success: function(res) {
              // wx.showModal({
              //   title: '图片已保存至系统相册',
              //   content: '快去分享给小伙伴吧',
              //   showCancel: false,
              //   confirmText: '我知道了',
              //   confirmColor: '#036EB8',
              //   success(res) {},
              // })
            },
            fail: function(res) {},
          })
        },
      })
    },
    //绘制圆角
    /** @description canvas 绘制自定义圆角的矩形(默认填充色)-hyf
   *  x-位置x坐标, y-位置y坐标, w-元素宽度, h-元素高度, r-圆角
   *  if config = color // 默认填充色
   * else config = {
   * type: fill / stroke / both,填充/描边/填充和描边
   * fillColor: color, //填充色
   * strokeColor: color, //描边色
   * round:{ // 配置哪个方向的角是圆角，默认不传全是圆角
   *   leftTop: boole, // 是否圆角
   *   leftBottom: boole, // 是否圆角
   *   rightTop: boole, // 是否圆角
   *   rightBottom: boole, // 是否圆角
   * }
    }**/
    // that.roundRect(ctx, str2_w + 60, 93, str3_w + 20, 50, 25, {
    // type:'stroke'
    // fillColor：'#fff',
    // strokeColor:'#000'
    // })
    roundRect(ctx, x, y, w, h, r, config) {
      let color = 'transparent'
      color = config
      ctx.save()
      // 开始绘制
      ctx.beginPath()
      // 因为边缘描边存在锯齿，最好指定使用 transparent 填充
      ctx.setFillStyle(color)
      if (!config.round || config.round.leftTop) {
        // 绘制左上角圆弧
        ctx.arc(x + r, y + r, r, Math.PI, Math.PI * 1.5)
        // 绘制border-top
        ctx.moveTo(x + r, y)
      } else {
        // 绘制border-top
        ctx.moveTo(x, y + r)
        ctx.lineTo(x, y)
        ctx.lineTo(x + r, y)
      }
      ctx.lineTo(x + w - r, y)
      if (!config.round || config.round.rightTop) {
        // 绘制右上角圆弧
        ctx.arc(x + w - r, y + r, r, Math.PI * 1.5, Math.PI * 2)
      } else {
        ctx.lineTo(x + w - r, y)
        ctx.lineTo(x + w, y)
        ctx.lineTo(x + w, y + r)
      }
      // 绘制border-right
      ctx.lineTo(x + w, y + h - r)
      if (!config.round || config.round.rightBottom) {
        // 绘制右下角圆弧
        ctx.arc(x + w - r, y + h - r, r, 0, Math.PI * 0.5)
      } else {
        ctx.lineTo(x + w, y + h - r)
        ctx.lineTo(x + w, y + h)
        ctx.lineTo(x + w - r, y + h)
      }
      // 绘制border-bottom
      ctx.lineTo(x + r, y + h)
      if (!config.round || config.round.leftBottom) {
        // 绘制左下角圆弧
        ctx.arc(x + r, y + h - r, r, Math.PI * 0.5, Math.PI)
      } else {
        ctx.lineTo(x + r, y + h)
        ctx.lineTo(x, y + h)
        ctx.lineTo(x, y + h - r)
      }
      // 绘制border-left
      ctx.lineTo(x, y + r)

      if (config.type) {
        if (config.type === 'fill') {
          ctx.fill()
        } else if (config.type === 'stroke') {
          ctx.stroke()
        } else if (config.type === 'both') {
          ctx.stroke()
          ctx.fill()
        }
      } else {
        ctx.fill()
      }

      ctx.closePath()
      // 剪切
      ctx.clip()
      ctx.restore()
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
    onShareAppMessage: function() {},
  }),
)
