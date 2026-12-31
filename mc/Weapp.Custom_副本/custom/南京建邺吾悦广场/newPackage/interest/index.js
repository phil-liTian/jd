const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showPoster:false,
      imgUrl:'',
      gather:{},
      qrImg:'',
      gatherContent:[]
    },

    onLoad: function () {
      this.getTags();
    },
    onReady: function () {

    },
    hidePostWrap () {
      this.setData({
        showPoster:false
      })
    },
    
    getTags: function () {
      let postData = {
        MallId: getApp().globalData.mallId,
        UID: common.getUid()
      };
      common.invokeAPI(app.globalData.domain + 'api/customv2/WuYue/GetTags', postData, {
        successCallback: (res) => {
          if (res && res.d) {
            let tags = res.d.tags, banners = res.d.banners
            tags.forEach(item => {
              item.imgPath = common.formatImgUrl(item.imgPath, 82, 108, 1, 100, '_raw')
            })
            banners.forEach(item => {
              item.path = common.formatImgUrl(item.path, 702, 170, 1, 100, '_raw')
            })
            res.d.gather.qrCode = common.formatImgUrl(res.d.gather.qrCode,480,480,1,100,'_raw')
            let gather = res.d.gather;
            this.setData({
              gatherContent:gather.content.split("\n"),
              tagList: tags,
              bannner: banners,
              gather
            })
          }
        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            title: res.e,
          })
        }
      })
    },

    selectInterest (e) {
      const index = e.currentTarget.dataset.index
      this.setData({
        [`tagList[${index}].checked`]: !this.data.tagList[index].checked
      })
    },

    changeInterest () {
      let interestIds = []
      this.data.tagList.forEach(item => {
        if (item.checked) {
          interestIds.push(item.id)
        }
      })

      const postData = {
        MallId: getApp().globalData.mallId,
        UID: common.getUid(),
        InterestIds: interestIds
      }
      common.invokeAPI(app.globalData.domain + 'api/customv2/WuYue/ChangeUserInterest', postData, {
        successCallback: (res) => {
          this.setData({
            showPoster:true
          })
          this.createBill()
        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            title: res.e,
          })
        }
      })
    },
    createBill () {
      const that = this;
      that.getCanvasImg(function(){
        wx.canvasToTempFilePath({
          x: 0,
          y: 0,
          width: 750,
          height: 940,
          destWidth: 1125,
          fileType: 'jpg',
          destHeight: 1410,
          canvasId: 'myCanvas',
          success(res) {
            console.log('res = ', res.tempFilePath)
            that.setData({
              imgUrl: res.tempFilePath,
              // isQrShow: true,
            })
          },
          complete(res) {
            wx.hideLoading()
          },
          fail(err) {
            console.log('err',err)
          },
        },that)
      })
    },
    getCanvasImg:function(successCallback) {
      var that = this;
      //二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.gather.qrCode,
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
  
    Promise.all([qr]).then(function (res) {
      that.drawImg(function () {
        successCallback()
      })
    })
      .catch(function (e) {
        console.log('错误！')
      })
  
    },
    drawImg (successCallback) {
      const gatherContent = this.data.gatherContent;
      let that = this;
      var ctx = wx.createCanvasContext('myCanvas',this)
      ctx.setFillStyle('#fff')
      ctx.fillRect(0, 0, 750, 1130)
        let strHeight = 60;
        for (let i = 0; i < gatherContent.length;i++ ) {
          ctx.setFillStyle('#000')
          ctx.setFontSize(40)
          const str2 = `${gatherContent[i]}`
          const str2_w =  ctx.measureText(str2).width;
          const str2_x =  (750 - str2_w) / 2
        
            ctx.fillText(str2, str2_x,strHeight);
           strHeight+=60
        }
  
      const qr_x = (750 - 480) / 2
      ctx.drawImage(that.data.qrImg, qr_x, strHeight, 480, 480) //二维码
  
      ctx.draw(true, function (e) {
        console.log('e = ', e)
        setTimeout(function () {
          console.log('图片画好了')
          successCallback()
        }, 500)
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
    }
  })
)
