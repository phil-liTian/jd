const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteUid: '', //邀请人的UID
      inviteFrom: '', //邀请来源
      inViteAid: '', //邀请的活动ID
      inviteUserData: {}, //邀请人的信息
      isSHHLShow: false,
      //表单数据
      form: {
        date: '',
        shopId: '',
        shopName: '',
        amount: '',
        receiptNo: '', //小票
        invoiceNo: '', //发票
        usage: 0,
      },
      //消费商户的显隐
      showShop: 1,
      imgArray: [], //选择图片的数组
      date: '2019-01-01 13:37',
      disabled: false, //设置是否能点击 false可以 true不能点击
      startDate: '2019-01-01 12:37',
      endDate: '2019-03-12 12:38',
      placeholder: '请选择时间',
      photosList: [], //选择图片的数组 { src: '', imgUrl: '' }
      MallTenantList: [], //商户列表
      SearchTenantList: [], //商户列表
      loading: false,
      repeatSubmit: false,
      showPopup: false,
      style: 'width:590rpx;',
      jumpScan: false,
      shopname: '',
      isUploadConsumption: false, //是否上传消费证明
      consumePhotosList: [], //选择消费图片的数组 { src: '', imgUrl: '' }
      totalPhotosList: [], //选择消费图片的数组 { src: '', imgUrl: '' }
      photoBonusConfig: '', //拍照积分规则
      sec_tit_1:'请上传小票图片',
      sec_tit_2:'请上传消费证明',
      sec_msg_tip:'*需要消费日起计7天内上传小票和消费证明，否则不获审批'
    },
    hidePopup() {
      this.setData({
        showPopup: false,
      })
    },
    //时间选择
    bindInputDateChange(e) {
      this.setData({
        // [e.currentTarget.dataset.name]: e.detail.value,
        [e.currentTarget.dataset.name]: e.detail.dateString,
      })
    },
    bindInputChange(e) {
      this.setData({
        [e.currentTarget.dataset.name]: e.detail.value,
      })
    },
    showShopList(e) {
      this.setData({
        showShop: e.currentTarget.dataset.status,
      })
    },
    //上传图片
    uploadImg() {
      var that = this
      let count = that.data.photosList.length
      if (count >= 4) {
        return false
      }
      var photosList = that.data.photosList
      wx.chooseImage({
        count: 1,
        sizeType: ['original', 'compressed'],
        sourceType: ['album', 'camera'],
        success(res) {
          const tempFilePath = res.tempFilePaths[0]
          wx.getFileSystemManager().readFile({
            filePath: tempFilePath, //选择图片返回的相对路径
            encoding: 'base64', //编码格式
            success: function(res) {
              var base64 = res.data
              common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
                successCallback: function(res) {
                  if (res != null && !common.isNullOrEmpty(res.filePath)) {
                    let imgUrl = 'sp_mall/' + res.filePath
                    var imgModel = {
                      src: tempFilePath,
                      imgUrl: imgUrl,
                    }
                    photosList.push(imgModel)
                    that.setData({
                      photosList: photosList,
                    })
                  } else {
                    console.log('uploadBase64 图片数据提交异常,请重试.')
                  }
                },
                errorCallback: function(res) {
                  console.log(res)
                },
              })
            },
          })
        },
      })

      // let array = self.data.imgArray
      // wx.chooseImage({
      //   count: 4 - count, //上传数量
      //   sizeType: ['original', 'compressed'],
      //   sourceType: ['album', 'camera'],
      //   success(res) {
      //     let imgList = array.concat(res.tempFilePaths)
      //     self.setData({
      //       imgArray: imgList,
      //     })
      //   },
      // })
    },
    //上传消费明细图片
    uploadConsumeImg() {
      var that = this
      let count = that.data.consumePhotosList.length
      if (count >= 4) {
        return false
      }
      var photosList = that.data.consumePhotosList
      wx.chooseImage({
        count: 1,
        sizeType: ['original', 'compressed'],
        sourceType: ['album', 'camera'],
        success(res) {
          const tempFilePath = res.tempFilePaths[0]
          wx.getFileSystemManager().readFile({
            filePath: tempFilePath, //选择图片返回的相对路径
            encoding: 'base64', //编码格式
            success: function(res) {
              var base64 = res.data
              common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
                successCallback: function(res) {
                  if (res != null && !common.isNullOrEmpty(res.filePath)) {
                    let imgUrl = 'sp_mall/' + res.filePath
                    var imgModel = {
                      src: tempFilePath,
                      imgUrl: imgUrl,
                    }
                    photosList.push(imgModel)
                    that.setData({
                      consumePhotosList: photosList,
                    })
                  } else {
                    console.log('uploadBase64 图片数据提交异常,请重试.')
                  }
                },
                errorCallback: function(res) {
                  console.log(res)
                },
              })
            },
          })
        },
      })
    },
    //删除图片
    delImg(e) {
      this.data.photosList.splice(e.currentTarget.dataset.index, 1)
      this.setData({
        photosList: this.data.photosList,
      })
    },
    //删除消费图片
    delConsumeImg(e) {
      this.data.consumePhotosList.splice(e.currentTarget.dataset.index, 1)
      this.setData({
        consumePhotosList: this.data.consumePhotosList,
      })
    },
    selectShop: function(e) {
      if (common.isNullOrEmpty(e.currentTarget.dataset.id)) {
        common.showToast('该商户商户ID为空')
        return false
      }
      this.setData({
        shopname: e.currentTarget.dataset.shopname,
        ['form.shopId']: e.currentTarget.dataset.id,
        ['form.shopName']: e.currentTarget.dataset.shopname,
        showShop: 1,
      })

      if (e.currentTarget.dataset.smartpostenant) {
        this.setData({
          showPopup: true,
        })
      }
    },
    inputSearchKey: function(e) {
      var self = this
      var key = e.detail.value
      console.log(key)
      if (self.data.MallTenantList.length > 0) {
        self.searchShop(key, self.clone(self.data.MallTenantList), 50)
      } else {
        self.getShopList(key)
      }
    },

    scanCode: function() {
      common.scanQRCode(function(res) {
        console.log(res.result)
        common.checkIntegral(res.result, common)
      })
      this.setData({
        showPopup: false,
      })
    },

    getShopList: function(key) {
      var self = this
      if (self.data.loading) {
        return false
      }
      // 加载中
      self.setData({
        loading: true,
      })
      var postData = {
        mid: getApp().globalData.mallId,
        OrderField: {
          TenantName: key,
        }, //	排序字段
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetTenants', postData, {
        successCallback: function(res) {
          var Data = res.d

          if (Data != null && Data.TenantList != null && Data.TenantList.length > 0) {
            if (common.isNullOrEmpty(key)) {
              self.setData({
                MallTenantList: Data.TenantList,
              })
            } else {
              self.searchShop(key, self.clone(Data.TenantList), 50) //res.d.TenantList;
            }
          }
          self.setData({
            loading: false,
          })
        },
        errorCallback: function(err) {
          // 加载结束
          self.setData({
            loading: false,
          })
        },
      })
    },
    searchShop: function(query, source, limit) {
      var self = this
      var response = []
      query = query.toUpperCase()

      if (source.length) {
        for (var i = 0; i < 2; i++) {
          for (var item in source) {
            var tenant = source[item]
            if (!common.isNullOrEmpty(tenant.TenantName)) {
              if (response.length < 99999) {
                //limit
                switch (i) {
                  case 0:
                    if (source[item].TenantName.toUpperCase().search(query) === 0) {
                      response.push(source[item])
                      delete source[item]
                    }
                    break

                  case 1:
                    if (source[item].TenantName.toUpperCase().search(query) !== -1) {
                      response.push(source[item])
                      delete source[item]
                    }
                    break
                }
              }
            }
          }
        }
      }

      self.setData({
        SearchTenantList: response,
      })
    },
    //自定义时间控件改变
    onPickerChange() {},
    clone: function(obj) {
      if (null === obj || 'object' !== typeof obj) {
        return obj
      }
      var copy = obj.constructor()
      for (var attr in obj) {
        if (obj.hasOwnProperty(attr)) {
          copy[attr] = obj[attr]
        }
      }
      return copy
    },

    submitInfo: function() {
      var self = this
      // this.setData({
      //   showPopup:true
      // })

      if (self.data.photosList.length <= 0) {
        // if (self.data.isSHHLShow) {
        //   common.showToast('发票图片不能为空')
        // } else {
        common.showToast('小票图片不能为空')
        // }
        return false
      }
      self.setData({
        totalPhotosList: self.data.photosList,
      })
      if (self.data.isUploadConsumption) {
        if (self.data.consumePhotosList.length <= 0) {
          common.showToast('付款凭证图片不能为空')
          return false
        }
        self.setData({
          totalPhotosList: self.data.totalPhotosList.concat(self.data.consumePhotosList),
        })
      }
      var datePicker = self.data.form.date
      if (common.isNullOrEmpty(datePicker)) {
        common.showToast('消费日期不能为空')
        return false
      }
      var shopid = self.data.form.shopId
      if (common.isNullOrEmpty(shopid)) {
        common.showToast('消费商户不能为空')
        return false
      }
      var transactionAmount = self.data.form.amount
      if (common.isNullOrEmpty(transactionAmount)) {
        common.showToast('消费金额不能为空')
        return false
      }
      if(getApp().globalData.mallId == 10131){
        if (parseFloat(transactionAmount) >= 100000.0) {
          common.showToast('消费满人民币100,000元或以上, 请亲临指定礼宾服务台，由专人为你登记') //需要到服务台办理登记');
          return false
        }
      }else{
        if (parseFloat(transactionAmount) >= 20000.0) {
          common.showToast('消费满人民币20,000元或以上, 请亲临指定礼宾服务台，由专人为你登记') //需要到服务台办理登记');
          return false
        }
      }

      var dateTime = new Date().getTime()
      var receiptNo = getApp().globalData.mallId + '_' + shopid + '_' + dateTime
      // var receiptNo = self.data.form.receiptNo
      // if (common.isNullOrEmpty(receiptNo)) {
      //   common.showToast('小票号码不能为空')
      //   return false
      // }
      // var invoiceNo = self.data.form.invokeAPI
      // if (self.data.isSHHLShow && common.isNullOrEmpty(invoiceNo)) {
      //   common.showToast('发票号码不能为空')
      //   return false
      // }
      var mobilestr = common.getCookie(siteCommon.Cookie_Mobile)
      var tUsage = self.data.form.usage
      var postData = {
        mid: getApp().globalData.mallId,
        MobileNumber: mobilestr,
        TransactionDate: datePicker,
        TransactionAmount: transactionAmount,
        TenantCode: shopid,
        ReceiptNo: receiptNo,
        TransactionUsage: tUsage,
      }
      if (self.data.form.isSHHLShow) {
        postData = {
          mid: getApp().globalData.mallId,
          MobileNumber: mobilestr,
          TransactionDate: datePicker,
          TransactionAmount: transactionAmount,
          TenantCode: shopid,
          ReceiptNo: receiptNo,
          InvoiceNo: invoiceNo,
          TransactionUsage: tUsage,
        }
      }
      self.selfCreateTransaction(postData)
    },
    selfCreateTransaction: function(postData) {
      var self = this

      // if(self.data.repeatSubmit){
      //   common.showToast("请勿重复提交")
      //   return
      // }
      // self.setData({
      //   repeatSubmit:true
      // })
      wx.showLoading({
        title: '上传中...',
        mask: true,
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/SelfCreateTransaction', postData, {
        successCallback: function(res) {
          if (res.d != null) {
            if (res.d.ReturnCode == 0) {
              var code = res.d.TransactionCode
              if (!common.isNullOrEmpty(code)) {
                postData.TransactionCode = code //T18053100004

                var imgFiles = []
                for (const key in self.data.totalPhotosList) {
                  var file = self.data.totalPhotosList[key]
                  var fileurl = common.formatImgUrl(file.imgUrl)
                  if (fileurl.indexOf('//') == 0) {
                    fileurl = 'https:' + fileurl
                  }
                  var imgd = {
                    ImageData: '',
                    ImageName: '1.jpg',
                    ImageUrl: fileurl,
                  }
                  imgFiles.push(imgd)
                }

                postData.ImageFile = imgFiles

                self.uploadTransactionImage(postData)
              } else {
                wx.hideLoading()
              }
            } else {
              wx.hideLoading()
              common.showToast(res.d.ReturnMessage)
              // self.setData({
              //   repeatSubmit:false
              // })
            }
          } else {
            wx.hideLoading()
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          common.showToast(err.e)
          // self.setData({
          //   repeatSubmit:false
          // })
        },
      })
    },
    uploadTransactionImage: function(postData) {
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/UploadTransactionImage', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res.d != null) {
            if (res.d.ReturnCode == 0) {
              var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/Success'
              common.goRoutePage(url)
            } else {
              common.showToast(res.d.ReturnMessage)
              // self.setData({
              //   repeatSubmit:false
              // })
            }
          } else {
            // self.setData({
            //   repeatSubmit:false
            // })
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          common.showToast(err.e)
          // self.setData({
          //   repeatSubmit:false
          // })
        },
      })
    },

    getBonusConfig: function() {
      var self = this

      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/HL/GetBonusConfig', postData, {
        successCallback: function(res) {
          if (res.m == 1) {
            if (res.d.bizCode == 1 && res.d.data != null) {
              self.setData({
                isUploadConsumption: res.d.data.isUploadConsumption,
                photoBonusConfig: res.d.data.photoBonusConfig,
              })
            }
          }
        },
        errorCallback: function(err) {},
      })
    },

    showConfig: function() {
      this.setData({
        isShowPointsGuide: true,
      })
    },
    //隐藏积分指南
    hidePointsGuideModel: function() {
      this.setData({
        isShowPointsGuide: false,
      })
    },
    //
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      console.log(options.usage || '')
      if (parseInt(options.usage) == 1) {
        this.setData({
          ['form.usage']: 100000000,
        })
      } else {
        this.setData({
          ['form.usage']: 100000001,
        })
      }
      if (getApp().globalData.mallId == 10131 || getApp().globalData.mallId == 10132 || getApp().globalData.mallId == 10296) {
        this.setData({
          isSHHLShow: true,
          sec_tit_1:'请上传小票图片',
          sec_tit_2:'请上传付款凭证图片',
          sec_msg_tip: "*需要消费日起计7天内上传小票和付款凭证，否则不获审批"
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popup = this.selectComponent('#popup')
      this.getShopList()
      this.getBonusConfig()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      // this.setData({
      //   repeatSubmit:false
      // })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  }),
)
