const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import {getModulesByName} from '../../../extra/apis/common'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    configList: [{},{},{}],
    windowHeight: getApp().globalData.windowHeight,
    isMall10238: getApp().globalData.mallId == 10238, // 仅 10238 展示无感积分授权提示样式
    jifen: '',
    maxnum: 1,
    selectDate: '',
    selectEvidence: { name: '必填', value: 0 },
    selectPayment: { name: '必填', value: 0 },
    hiddenPicker: true,
    evidenceChoiceList: [{ title: '发票', id: 1 }, { title: '电子或其他消费凭证', id: 2 }],
    paymentList: [{ title: '支付宝', id: '2' }, { title: '微信', id: '3' }, { title: '银行卡', id: '4' }, { title: '银联云支付', id: '9' }],
    pickerType: 1,
    checkTypeItem: '',
    paymentCheckTypeItem: '',
    currentTypeItem: '',
    isScroll: false,
    isAutoReceiptDiscern: false,// 是否ai拍照积分
    mpdata: {},
    hiddenSearch: true,
    inputfocus: false, // input是否自动获取焦点
    inputsumtext: '',
    inputordertext: '',
    // initData: {
    //   d: {
    //     'CRMSNSTypeList': null,
    //     'AliPaySNSTypeList': null,
    //     'IsUserInfo': true,
    //     'PosTicketBonusDataList': [{
    //       'Name': '消费金额',
    //       'ShowName': '消费金额',
    //       'IsRequired': this.mallId !== 10238 ? true : false,
    //       'IsShow': true,
    //     }, {
    //       'Name': '消费时间',
    //       'ShowName': '消费时间',
    //       'IsRequired': true,
    //       'IsShow': true,
    //     }, {
    //       'Name': '交易流水号',
    //       'ShowName': '交易流水号',
    //       'IsRequired': true,
    //       'IsShow': true,
    //     },{
    //       'Name': '消费商户',
    //       'ShowName': '消费商户',
    //       'IsRequired': true,
    //       'IsShow': true,
    //     }, {
    //       'Name': '消费凭证',
    //       'ShowName': '消费凭证',
    //       'IsRequired': true,
    //       'IsShow': true,
    //     }, {
    //       'Name': '支付方式',
    //       'ShowName': '支付方式',
    //       'IsRequired': true,
    //       'IsShow': true,
    //     }],
    //     'IsManyPhoto': false,
    //     'PhotoNumber': 2,
    //     'PosTicketBonusBottomDesc': '填写的资料越全，积分审批速度越快',
    //     'OauthLogin': null,
    //   },
    // },
    bonusdata: {},
    issubmit: false,
    payPriceData: {
      isshow: false,
    },
    payTimeData: {
      isshow: false,
    },
    payOrderData: {
      isshow: false,
    },
    payShopData: {
      isshow: false,
    },
    payProofData: {
      isshow: false,
    },
    payModeData: {
      isshow: false,
    },
    payVoucherData: {
      isshow: false,
    },
    searchkey: '',// 商户搜索输入内容
    searchdata: [],// 商户搜索到的数据
    bounusImage: {
      type1: '',
      type2: '',
      type3: '',
      type4: '',
    },
    chooseimage: {
      type1: '',
      type2: '',
      type3: '',
      type4: '',
    },
    bonusImgList: [],
    time: '',
    selectShopdata: {},
    payProofValue: '',
    payModeValue: '',
    value1: [],
    value2: '',
    isshownote:false, // 默认不展示注释弹框
    regeneratorRuntime: require('../../../lib/runtime'),
  },
  /**
   * 初始化表单信息
   */

  // ifc加交易流水号，消费时间（只能选择年月日，不用选择分秒）
  initBonusData: function () {
    let self = this
    self.setData({
      mallId: getApp().globalData.mallId,
    })
    let res = self.data.initData
    var alldata = res.d
    if (res.d.IsManyPhoto) {
      self.setData({
        maxnum: res.d.PhotoNumber,
      })
    }
    if (!common.isNullOrEmpty(res.d.PosTicketBonusBottomDesc)) {
      alldata.PosTicketBonusBottomDesc = res.d.PosTicketBonusBottomDesc
    } else {
      alldata.PosTicketBonusBottomDesc = ''
    }
    if (res.d.PosTicketBonusDataList != null && res.d.PosTicketBonusDataList.length > 0) {
      var bonusDatalist = res.d.PosTicketBonusDataList
      self.setData({
        bonusDataList: bonusDatalist,
      })
      for (var i = 0; i < res.d.PosTicketBonusDataList.length; i++) {
        var data = res.d.PosTicketBonusDataList[i]
        if (!data.IsShow) {
          continue
        }
        switch (data.Name) {
        case '消费金额':
          self.setData({
            payPriceData: { isshow: true, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
          })
          break
        case '消费时间':
          self.setData({
            payTimeData: { isshow: false, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
          })
          break
        case '交易流水号':
          self.setData({
            payOrderData: { isshow: false, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
          })
          break
        case '消费商户':
          self.setData({
            payShopData: { isshow: true, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
          })
          break
          // case "消费凭证":
          //   self.setData({
          //     payProofData: { isshow: true, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? "必填" : "选填" }
          //   })
          //   break;
        case '支付方式':
          self.setData({
            payModeData: { isshow: true, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
          })
          break
        }
      }
    }
    self.setData({
      bonusdata: alldata,
    })



  },
  /**
   * 打开picker组件
   * @param {} e
   */
  openPicker: function (e) {
    self = this
    let type = e.currentTarget.dataset.type
    if (type == 1) {
      if(self.data.selectShopdata.id){
        this.shopVallidate(self.data.selectShopdata.id,function (result){
          if(!result){
            self.setData({
              pickerType: 1,
              hiddenPicker: false,
            })
          }
        })
      }else{
        self.setData({
          pickerType: 1,
          hiddenPicker: false,
        })
      }
    } else if (type == 2) {
      self.setData({
        pickerType: 2,
        hiddenPicker: false,
      })
    }
  },
  /**
   * 取消picker
   */
  cancelPicker: function () {
    this.setData({
      hiddenPicker: !this.data.hiddenPicker,
    })
  },
  /**
   * 提交picker
   */
  submitPicker () {
    if (this.data.isScroll) {
      return
    }
    if (this.data.pickerType == 1) {
      this.setData({
        hiddenPicker: !this.data.hiddenPicker,
        payProofValue: this.data.checkTypeItem ? this.data.checkTypeItem : this.data.evidenceChoiceList[0],
      })
    } else if (this.data.pickerType == 2) {
      this.setData({
        hiddenPicker: !this.data.hiddenPicker,
        payModeValue: this.data.paymentCheckTypeItem ? this.data.paymentCheckTypeItem : this.data.paymentList[0],
      })
    }
  },
  /**
   * picker切换
   * @param {} e
   */
  bindPickerChange (e) {
    const val = e.detail.value
    if (this.data.pickerType == 1) {
      this.setData({
        checkTypeItem: this.data.evidenceChoiceList[val[0]],
        value1: val,
      })
    } else if (this.data.pickerType == 2) {
      this.setData({
        paymentCheckTypeItem: this.data.paymentList[val[0]],
        value2: val,
      })
    }
  },
  /**
   *picker start
   */
  start (e) {
    this.setData({
      isScroll: true,
    })
  },
  /**
   * picker end
   * @param {} e
   */
  end (e) {
    this.setData({
      isScroll: false,
    })
  },
  /**
   * 拍照积分
   * @param {*} e
   */
  cameraBtnclick: function (e) {
    let self = this
    var type = e.currentTarget.dataset.type
    wx.chooseImage({
      count: 1,
      sizeType: ['compressed'],
      sourceType: ['album', 'camera'],
      success: async function (res) {
        let wxFilePath = res.tempFiles[0].path
        self.setData({
          [`chooseimage.type${type}`]: wxFilePath,
        })
        try{
          let resFile = await common.getUploadImageData(wxFilePath)
          if(!common.isNullOrEmpty(resFile.filePath)){
            self.setData({
              [`bounusImage.type${type}`]: resFile.filePath,
            })
            var bImgList = []
            for (var key in self.data.bounusImage) {
              if( !common.isNullOrEmpty(self.data.bounusImage[key]) ){
                bImgList.push(self.data.bounusImage[key])
              }
            }
            self.setData({
              bonusImgList:bImgList,
            })
          }
        }catch(e){}
      },
    })

  },

  gotoOBC: function (message) {
    let self = this
    let localurl = `${self.domain}a/user/${getApp().globalData.mallId}/selfintegral`
    var url = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
    common.goRoutePage(url, 'reLaunch')
  },



  /**
   * 显示拍照积分指南
   */
  showPointsGuideModel: function () {
    this.GetPointsGuide()
    this.setData({
      isShowPointsGuide: true,
    })
  },
  /**
   * 隐藏拍照积分指南
   */
  hidePointsGuideModel: function () {
    this.setData({
      isShowPointsGuide: false,
    })
  },
  /**
  *获取积分指南
  */
  GetPointsGuide: function () {
    return new Promise((resolve, reject) => {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'XHJ_PhotoPointsConfig',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          var ConfigValue = res.d.ConfigValue
          var configObj = JSON.parse(ConfigValue)
          var postData = {
            MallID: getApp().globalData.mallId,
            ID: configObj.PointsGuideArticleId,
          }
          _this.setData({
            payVoucherData: { isshow: configObj.ShowVoucher ?? false},
            payProofData: { isshow: configObj.ShowVoucher ?? false, name: '消费凭证', title: '消费凭证', placeTitle: configObj.ShowVoucher ?? false ? '必填' : '选填' },
          })
          common.invokeAPI(`${getApp().globalData.domain}api/content/Article/GetDetail`, postData, {
            successCallback: function (res) {
              var article = res.d
              _this.setData({
                pointsGuideTxt: article.c,
                isShowPointsGuide: true,
              })
              resolve()
            },
            errorCallback: function (err) {
              reject()
            },
          })
        },
        errorCallback: function (res) {
          _this.setData({
            payVoucherData: { isshow: true},
            payProofData: { isshow: true, name: '消费凭证', title:'消费凭证', placeTitle: '必填'  },
          })
          reject()
        },
      })
    })


  },
  pickerClick: function () {
    wx.hideKeyboard()
  },

  // 显示商户搜索
  showShopSearch: function () {
    this.setData({
      hiddenSearch: false,
      inputfocus: true,
    })
  },
  /**
   * 商户输入框搜索
   * @param {} e
   */
  inputSearch: function (e) {
    let self = this
    var msg = e.detail.value
    self.setData({
      searchkey: msg,
    })
    self.suggestJS(msg)
  },
  /**
   * 选择商户名称
   */
  selectShopName: function (e) {
    let self = this
    var shopdata = e.currentTarget.dataset.shopdata
    if (shopdata.IsBonusShop) {
      this.setData({
        selectShopdata: shopdata,
        hiddenSearch: true,
        inputfocus: false,
      })
      this.shopVallidate(shopdata.ID,function (result){
        if(result){
          self.setData({
            hiddenPicker: false,
            pickerType:1,
            value1:[0],
          })
          self.submitPicker()
        }
      })
    }
  },
  shopVallidate: function (shopId, callback) {
    let self = this
    common.invokeAPI(`${getApp().globalData.domain}api/custom` + '/ITC/GetShopConsumeVoucher',
      { MallID: getApp().globalData.mallId, ShopID: shopId },
      {
        successCallback: function (res) {
          if (res.d) {
            common.showToast('该商户仅支持发票作为消费凭证')
          }
          if (callback) {
            callback(res.d)
          }
        },
      })
  },
  /*
  *搜索商户
  */
  suggestJS: function (suggestStr) {
    var self = this
    var v = ''
    if (typeof (suggestStr) !== 'undefined' && !common.isNullOrEmpty(suggestStr)) {
      v = decodeURI(suggestStr.trim())
    }

    if (v != '') {
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetShopList`, { MallID: getApp().globalData.mallId, ShopName: v }, {
        successCallback: function (res) {
          var str = ''
          if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
            var shopdata = res.d
            for (var i = 0; i < res.d.length; i++) {
              var data = shopdata[i]
              var address = `${(!common.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!common.isNullOrEmpty(res.d[i].FloorName) ? `${res.d[i].FloorName} ` : '')} ${!common.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : ''}`
              var id = res.d[i].ID
              var name = res.d[i].Name
              var subCategory = res.d[i].SubCommercialTypeName
              data.address = address
              data.id = id
              data.name = name
              data.subCategory = subCategory
              shopdata[i] = data
            }
            self.setData({
              searchdata: shopdata,
            })
          }
        },
      })
    } else {
      self.setData({
        searchdata: [],
      })
    }
  },

  /**
   * 设置选取的时间
   */
  setDataTime: function (e) {
    this.setData({
      time: e.detail.value,
    })
  },
  /**
   * 显示消费商户搜索
   */
  showShopWrap: function () {
    this.setData({
      hiddenSearch: true,
    })
  },
  /**
   * 上传图片接口
   */
  sendpostData: function () {
    let self = this
    self.data.issubmit = true
    let payProofValue = self.data.payProofValue
    let payModeValue = self.data.payModeValue
    if (payProofValue.id == 1) {
      payModeValue = { id: '7', title: '其他' }
    }
    var infoData = {
      MallID: getApp().globalData.mallId,
      // PosTicketPhoto: self.info.img,
      ShopID: self.data.selectShopdata.id,// 消费商户id
      ShopName: self.data.selectShopdata.name,// 消费商户名称
      Amount: self.data.inputsumtext,// 消费金额
      SerialNo: self.data.inputordertext,// 交易流水号
      TradeTimeStr: self.data.time,// 消费时间
      // DeviceID: self.data.inputposIdtext,
      // SerialNo: self.data.inputdealtext,
      PosTicketPhotoList: self.data.bonusImgList,// 上传图片
      // Additional1: self.data.inputadd1text,
      // Additional2: self.data.inputadd2text,
      PayType: payModeValue.id,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicket`, infoData, {
      successCallback: function (res) {
        if (res.m == 1) {
          common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`)

        } else {
          common.showToast(res.e)
        }
        setTimeout(function () {
          self.data.issubmit = false
        }, 10000)
      },
      errorCallback: function (res) {
        if (res.m == -1) {
          common.showToast(res.e)
        }
        // 如果没有会员卡的话，就跳转到开卡页面
        else if (res.m == 403) {
          self.gotoOBC(res.e)
        }
        else {
          ui_ctrl.showError(errMsg(res.e))
        }
        setTimeout(function () {
          self.data.issubmit = false
        }, 10000)
      },
      // showLoadingFun: function () { }
    })

  },
  // 需要输入的内容
  inputtext: function (e) {
    let self = this
    var inputcontent = e.detail.value
    self.setData({
      inputsumtext: inputcontent,
    })
  },
  // 交易流水号
  inputotext (e) {
    let self = this
    var inputcontent = e.detail.value
    self.setData({
      inputordertext: inputcontent,
    })
  },
  /**
   * 提交信息
   */
  sendData: common.throttle(function () {
    let self = this
    const {configList} = this.data
    self.shopVallidate(self.data.selectShopdata.id, function (result) {
      if(result && self.data.payProofValue.id != 1){
        return
      }

      if (!configList[0].hidden && self.data.bonusImgList == null || self.data.bonusImgList == '' || self.data.bonusImgList.length == 0) {
        common.showToast('请上传小票图片')
        return false
      }

      if (!configList[1].hidden && self.data.payVoucherData.isshow && self.data.bonusImgList.length > 0 && self.data.bonusImgList.length < 2) {
        common.showToast('请上传凭证图片')
        return false
      }
      if (self.data.bonusdata.IsUserInfo && self.data.bonusDataList != null && self.data.bonusDataList.length > 0) {
        for (var i = 0; i < self.data.bonusDataList.length; i++) {
          var data = self.data.bonusDataList[i]
          if (!data.IsRequired || !data.IsShow) {
            continue
          }
          var showName = ''
          switch (data.Name) {
          case '消费金额':
            if (self.data.inputsumtext == '') {
              common.showToast(`${data.ShowName}不能为空`)
              return false
            } else {
              var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/
              if (fix_amountTest.test(self.data.inputsumtext) == false) {
                common.showToast(`请输入有效的${data.ShowName}`)
                return false
              }
              else if (self.data.inputsumtext <= 0) {
                common.showToast(`${data.ShowName}必须大于0`)
                return false
              }
            }
            break
          case '消费商户':
            showName = data.ShowName
            if (self.data.selectShopdata.name == '' || self.data.selectShopdata.id == '' || self.data.selectShopdata.id == null) {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case '消费凭证':
            showName = data.ShowName
            if (self.data.payProofData.isshow && self.data.payProofValue == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case '支付方式':
            showName = data.ShowName
            if (self.data.payModeValue == '' && self.data.payProofValue.id == 2) {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          }

        }
      }
      if (self.data.issubmit) {
        return
      }

      if (self.data.bonusImgList.length < self.data.maxnum) {
        common.showToast(`至少上传${self.data.maxnum}张图片`)
        return false
      } else {

        self.sendpostData()

      }
    })
  }, 1500),

  // 注释弹框
  tapnote (){
    this.setData({
      isshownote:true,
    })
  },
  hidepopnote (){
    this.setData({
      isshownote:false,
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: async function (options) {
    const {jifen, mallId} = getApp().globalData
    this.setData({ jifen: jifen, isMall10238: mallId == 10238 })
    // if(mallId !== 10238 && mallId !== 10239 && mallId !== 10237) {
    //   this.GetPointsGuide()
    // }
    await this.GetPointsGuide()
    this.getTemplateConfig()
  },
  getTemplateConfig () {
    getModulesByName({
      templateName: '自助积分配置',
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const configList = res.d.data?.find(n => n.name === '提交信息')?.elementList || []

      configList.forEach(n => {
        const {property: {noShowTip,show: {value: show}, index: {value: index}, subText,primaryText}} = n || {property: {show: {value:  false}, index: {value: ''}}}
        if(+index === 2) {
          this.setData({
            ['payProofData.isshow']: false,
          })
        }

        if(+show === 0) {
          this.setData({
            [`configList[${index - 1}]`]: {
              hidden: true,
            },
          })
        }else {
          this.setData({
            [`configList[${index - 1}]`]: {
              subText: subText.value,
              title: n.name,
              noShowTip: noShowTip?.value,
              primaryText: primaryText.value,
            },
          })
        }
      })


    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.setData({
      initData: {
        d: {
          'CRMSNSTypeList': null,
          'AliPaySNSTypeList': null,
          'IsUserInfo': true,
          'PosTicketBonusDataList': [{
            'Name': '消费金额',
            'ShowName': '消费金额',
            'IsRequired': this.mallId == 10238 ? false : true,
            'IsShow': true,
          }, {
            'Name': '消费时间',
            'ShowName': '消费时间',
            'IsRequired': true,
            'IsShow': true,
          }, {
            'Name': '交易流水号',
            'ShowName': '交易流水号',
            'IsRequired': true,
            'IsShow': true,
          },{
            'Name': '消费商户',
            'ShowName': '消费商户',
            'IsRequired': true,
            'IsShow': true,
          }, {
            'Name': '消费凭证',
            'ShowName': '消费凭证',
            'IsRequired': true,
            'IsShow': true,
          }, {
            'Name': '支付方式',
            'ShowName': '支付方式',
            'IsRequired': true,
            'IsShow': true,
          }],
          'IsManyPhoto': false,
          'PhotoNumber': 2,
          'PosTicketBonusBottomDesc': '填写的资料越全，积分审批速度越快',
          'OauthLogin': null,
        },
      },
    })
    this.initBonusData()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
}))
