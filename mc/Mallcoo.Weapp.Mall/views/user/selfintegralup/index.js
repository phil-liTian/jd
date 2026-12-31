const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({

  data: {
    count: 1,
    minCount: 0,
    searchkey: '',
    searchdata: [],
    shopsData: [],
    bonusDataList: [],
    bonusdata: {},
    inputsumtext: '',
    bonusImgList: [],
    issubmit: false,
    hiddenSearch: true,
    selectShopdata: {
      shopId: "",
      shopName: "",
    },
    inputfocus: false, //input是否自动获取焦点
    time: '',
    initImgs: [],
    isDealRequired: false, //交易单号是否必填（全局）
    isDealShow: false, //交易单号是否显示（全局）
    sourceType: ["album"],
    userInputFields: [],
    showShop: false,
    showTime: false,
    showMoney: false,
  },

  //搜索商户
  suggestJS: function () {
    const self = this;
    common.invokeAPI(getApp().globalData.domain + 'api/photobonus/config/simpleShops', { mallId: getApp().globalData.mallId }, {
      successCallback: function (res) {
        console.log(res)
        if (res.m == 1 && res.d != null && res.d && res.d.data) {
          self.setData({
            shopsData: res.d.data
          })
        }
      }
    })
  },
  sendData: common.throttle(function () {
    let self = this;

    if (!self.data.bonusImgList.length) {
      common.showToast("请上传小票图片");
      return false;
    }

    if (self.data.bonusImgList.length < self.data.minCount) {
      common.showToast("至少上传" + self.data.minCount + "张图片");
      return false;
    }

    if (self.data.showShop && (self.data.selectShopdata.shopName == '' || self.data.selectShopdata.shopId == "" || self.data.selectShopdata.shopId == null)) {
      common.showToast("消费商户不能为空");
      return false;
    }

    if (self.data.showMoney){
      if (self.data.inputsumtext == "") {
        common.showToast("消费金额不能为空");
        return false;
      } else {
        var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/;
        if (fix_amountTest.test(self.data.inputsumtext) == false) {
          common.showToast("请输入有效的消费金额");
          return false;
        }
        else if (self.data.inputsumtext <= 0) {
          common.showToast("消费金额必须大于0");
          return false;
        }
      }
    }
    

    if (self.data.showTime && self.data.time == "") {
      common.showToast("消费时间不能为空");
      return false;
    }

    self.sendpostData();
  }, 1500),
  sendpostData() {
    const postData = {
      receiptImgUrlList: this.data.bonusImgList.map(m => common.formatImgUrl(common.img_folder + '/' + m, 0, 0, 0, 100, '_raw')),
      simpleOtherInfo: {
        amount: this.data.inputsumtext,
        shopId: this.data.selectShopdata.shopId,
        shopName: this.data.selectShopdata.shopName,
        tradeTime: this.data.time,
      } 
    }
    common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralidentify?openEric=2&postData=${encodeURIComponent(JSON.stringify(postData))}`, 'redirectTo')
  },
  showShopWrap: function () {
    this.setData({
      hiddenSearch: true,
    })
  },
  pickerClick: function () {
    wx.hideKeyboard()
  },
  //需要输入的内容
  inputtext: function (e) {
    const inputcontent = e.detail.value;
    this.setData({
      inputsumtext: inputcontent
    })
  },
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
    this.suggestJS();
    if(options.resFiles) {
      let resFiles = JSON.parse(decodeURIComponent(options.resFiles))
      if(resFiles.length) {
        let initImgs = resFiles.map(m => {
          return {
            path: common.formatImgUrl(common.img_folder + '/' + m, 400, 400, 3, 100, '_raw'),
            filePath: m,
          }
        })
        this.setData({
          initImgs,
          bonusImgList: resFiles
        })
      }
    }
    if(options.userInputFields) {
      const userInputFields = JSON.parse(decodeURIComponent(options.userInputFields))
      this.setData({
        userInputFields,
        showShop: userInputFields.includes(1),
        showTime: userInputFields.includes(2),
        showMoney: userInputFields.includes(3)
      })
    }
    console.log(this.data.userInputFields)
    if(options.count) {
      this.setData({
        count: +options.count
      })
    }
    if(options.minCount) {
      this.setData({
        minCount: +options.minCount
      })
    }
  },
  inputSearch: function (e) {
    let self = this;
    const msg = e.detail.value;
    const lowerMsg = msg.toLowerCase();
    self.setData({
      searchkey: msg,
      searchdata: msg ? self.data.shopsData.filter(item => item.shopName.toLowerCase().indexOf(lowerMsg) > -1) : []
    });
  },
  uploadStatus: function (e) {
    if (e.detail.hasOwnProperty('baseFilePaths')) {
      this.setData({
        bonusImgList: e.detail.baseFilePaths,
      }, () => {
        let initImgs = this.data.bonusImgList.map(m => {
          return {
            path: common.formatImgUrl(common.img_folder + '/' + m, 400, 400, 3, 100, '_raw'),
            filePath: m,
          }
        })
        this.setData({initImgs})
      })
    }
  },


  //显示商户搜索
  showShopSearch: function () {
    this.setData({
      hiddenSearch: false,
      inputfocus: true
    })


  },
  //选择商户名称
  selectShopName: function (e) {
    const shopdata = e.currentTarget.dataset.shopdata;
    this.setData({
      selectShopdata: shopdata,
      hiddenSearch: true,
      inputfocus: false,
    })
  },
  setDataTime: function (e) {
    this.setData({
      time: e.detail.time
    })
  }
}))