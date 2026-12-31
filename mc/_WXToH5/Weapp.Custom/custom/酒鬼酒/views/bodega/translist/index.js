const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //转赠记录
      transRecord: [],
      //取消转赠弹框
      iscancelTrans: false,
      //取消转赠id
      cancelTransId: '',
      //是否显示转赠弹框
      isShowTrans: false,
      //转赠传参数据
      transdata: { index: -1 },
      popHgt: 200,
      buyCount: 1,
      transfcount: 1,
      maxLimit: 50,
      islimite: true,
      areanum1: 11,
      areanum2: 111,
      isShowText2: true,
      textareafouce2: false,
      isShowText1: true,
      textareafouce1: false,
      ishowinput: false,
      inputval1: '赠酒鬼私定，享馥郁真情', //转赠标题输入
      inputval2: '特别的情意，给特别的你。酒鬼私定是限量藏品级产品，源于神秘湘西，为您专属定制。', //转赠副标题输入
      isShowPop: false, //是否显示生成海报弹框
      zzid: '', //转赠记录id
      isShowfriend: false, //是否显示二次转赠弹框
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      let id = options.id
      let miniurl = getApp().globalData.homePageUrl
      this.pullDownComponent = this.selectComponent('#pulldown')
      let posterdata = {
        bowknot: 'https://i1.mallcoo.cn/sp_mall/7d44j2b7-13b9-471c-a462-1848c2d7a029.png', //蝴蝶结
        malllogo: 'https://i1.mallcoo.cn/sp_mall/7146j2e2-307c-496d-b169-07b599769443.png', //商场logo
        wtit: this.data.inputval1, //转赠标题
        wstit: this.data.inputval2, //祝福语
        miniQrcode:
          api.ApiRootUrl_LiteApp +
          'WxMiniAppCode/GetWxaShortCode?appId=' +
          getApp().globalData.appId +
          '&path=' +
          encodeURIComponent(miniurl) +
          '&mallId=' +
          getApp().globalData.mallId, //分享链接地址
      }
      this.setData({
        posterdata,
      })

      //转赠记录
      this.gettransRecord(id)
    },

    //获取转赠记录数据
    gettransRecord(id) {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        ID: id,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomGift/GetGiftRecords?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          let result = res.d
          if (!common.isNullOrEmpty(result)) {
            result.map(item => {
              if (item.GiftStatus == 2) {
                item.GiftUserAvatar = common.formatImgUrl(item.GiftUserAvatar, 40, 40, 0, 100, 'jpg')
              }
            })
          }
          self.setData({
            transRecord: result,
          })
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    //取消转赠
    canceltrans(e) {
      var id = e.currentTarget.dataset.id
      this.setData({
        iscancelTrans: true,
        cancelTransId: id,
      })
    },

    //确认取消转赠
    cancelModel() {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        MallID: mid,
        ID: self.data.cancelTransId,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomGift/Cancel`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res.m == 1) {
            self.gettransRecord(self.options.id)
            setTimeout(() => {
              common.showToast('取消成功')
            }, 300)
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    judgeTransfer(item) {
      let posterdata = this.data.posterdata
      let transdata = this.data.transdata
      var postData = {
        MallID: getApp().globalData.mallId,
        CellarID: transdata.WineCellarID,
        BtnType: 0,
        GiftCode: transdata.GiftCode,
      }
      wx.showLoading({
        title: '请求中',
        mask: true,
      })
      var url = `${api.ApiRootUrl_Shopping}CustomGift/GetDetail?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res?.m == 1 && res?.d && res?.d?.ID != 0) {
            let result = res.d
            transdata.Quantity = result.Quantity
            transdata.GiftCode = result.GiftCode
            transdata.minLimit = result.Quantity
            posterdata.wineImg = common.formatImgUrl(result.Photo, 600, 600, 0, 100, 'png')
            posterdata.wineImg1 = common.formatImgUrl(result.Photo, 422, 337, 1, 100, 'png')
            posterdata.wtit = result.Title
            posterdata.wstit = result.SubTitle
            this.setData({
              inputval1: result.Title,
              inputval2: result.SubTitle,
              buyCount: result.Quantity,
              transfcount: result.Quantity,
              transdata,
              isShowTrans: true,
              posterdata,
            })
            this.getheight()
          } else {
            transdata.GiftCode = ''
            this.setData({
              isShowTrans: true,
              transdata,
            })
            this.getheight()
          }
        },
        errorCallback: res => {
          wx.hideLoading()
          if (common.isNullOrEmpty(item)) {
            this.setData({
              isShowTrans: true,
            })
            this.getheight()
          } else {
            common.goRoutePage(item.type == 'delivery' ? item.sendUrl : item.transWareUrl)
          }
        },
      })
    },

    handleTransferdata() {
      let self = this
      let transdata = this.data.transdata
      let miniurl = `${getApp().globalData.domain}a/view/shopping/transfer?mallId=${getApp().globalData.mallId}&WineCellarID=${
        transdata.WineCellarID
      }&GiftCode=${transdata.GiftCode}`
      self.data.posterdata.miniQrcode =
        api.ApiRootUrl_LiteApp +
        'WxMiniAppCode/GetWxaShortCode?appId=' +
        getApp().globalData.appId +
        '&path=' +
        encodeURIComponent(miniurl) +
        '&mallId=' +
        getApp().globalData.mallId
      self.setData({
        transdata,
        posterdata: self.data.posterdata,
      })
      self.setData({
        isShowTrans: false,
        isShowPop: true,
      })
      //生成海报
      self.selectComponent('#cposter').createBill()

      //更新转赠记录
      self.uptransinfo()
    },

    //显示转赠弹框
    transferTap(e) {
      let idx = e.currentTarget.dataset.id
      let cellarid = e.currentTarget.dataset.cellarid
      let giftcode = e.currentTarget.dataset.giftcode
      let transdata = this.data.transdata
      //转赠跳转数据
      transdata.WineCellarID = cellarid
      transdata.GiftCode = giftcode
      transdata.minLimit = 1
      this.setData({
        zzid: idx,
        transdata,
      })
      //判断是否已经转赠过
      this.judgeTransfer()
    },
    getheight() {
      //获取转赠弹框内容高度
      wx.createSelectorQuery()
        .in(this)
        .select('.inner')
        .boundingClientRect(rect => {
          this.setData({
            h1: rect.height,
          })
        })
        .exec()

      wx.createSelectorQuery()
        .in(this)
        .select('.ft')
        .boundingClientRect(rect => {
          this.setData({
            h2: rect.height,
          })
        })
        .exec()

      wx.createSelectorQuery()
        .in(this)
        .select('.hd')
        .boundingClientRect(rect => {
          this.setData({
            h3: rect.height,
          })
        })
        .exec()

      setTimeout(() => {
        console.log('h1', this.data.h1)
        console.log('h2', this.data.h2)
        console.log('h3', this.data.h3)
        let ht = this.data.h1 - this.data.h2 - this.data.h3 / 2
        this.setData({
          popHgt: ht,
        })
      }, 1000)
    },
    //关闭转赠弹框
    closetpop() {
      this.setData({
        isShowTrans: false,
      })
    },

    //生成海报弹框
    sendposter() {
      this.handleTransferdata()
    },

    //更新转赠记录
    uptransinfo() {
      let mid = getApp().globalData.mallId
      var postData = {
        MallID: mid,
        GiftID: this.data.zzid,
        Title: this.data.inputval1,
        SubTitle: this.data.inputval2,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomGift/UpdateGiftRecord`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
          }
        },
        errorCallback: res => {
          common.showToast(res?.e || '请求失败')
        },
      })
    },

    //转赠码
    getTransCode() {
      let self = this
      let mid = getApp().globalData.mallId
      let transdata = self.data.transdata
      var postData = {
        MallID: mid,
        WineCellarID: transdata.WineCellarID,
        Quantity: this.data.transfcount,
        Title: self.data.inputval1,
        SubTitle: self.data.inputval2,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomGift/SendAsGift?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res.m == 1) {
            transdata.GiftCode = res.d.GiftCode
            self.setData({
              transdata,
            })
          }
        },
        errorCallback: function(res) {
          common.showToast(res?.e || '请求失败')
        },
      })
    },

    onShowTextare1() {
      this.setData({
        ishowinput: true,
        isShowText1: false,
        textareafouce1: true,
      })
    },
    onShowTextare2() {
      this.setData({
        ishowinput: true,
        isShowText2: false,
        textareafouce2: true,
      })
    },
    //textarea统计输入字数 blur
    textinput1(e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let inputval1 = this.data.inputval1
      let areanum1 = this.data.areanum1
      let posterdata = this.data.posterdata
      if (len == 0) {
        inputval1 = '赠酒鬼私定，享馥郁真情'
        areanum1 = 11
      } else if (len > 20) {
        inputval1 = value.substring(0, 20)
        areanum1 = 0
      } else if (len <= 20 && len > 0) {
        inputval1 = value
        areanum1 = 20 - len
      }
      posterdata.wtit = inputval1
      this.setData({
        textareafouce1: false,
        isShowText1: true,
        areanum1,
        inputval1,
        posterdata,
      })
    },
    //input
    textinput11(e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let areanum1 = this.data.areanum1
      let inputval1 = this.data.inputval1
      if (len == 0) {
        inputval1 = ''
        areanum1 = 20
      } else if (len > 20) {
        inputval1 = value.substring(0, 20)
        areanum1 = 0
      } else if (len <= 20 && len > 0) {
        inputval1 = value
        areanum1 = 20 - len
      }
      this.setData({
        areanum1,
        inputval1,
      })
    },
    //input
    textinput22(e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let inputval2 = this.data.inputval2
      let areanum2 = this.data.areanum2
      if (len == 0) {
        inputval2 = ''
        areanum2 = 150
      } else if (len > 150) {
        inputval2 = value.substring(0, 150)
        areanum2 = 0
      } else if (len <= 150 && len > 0) {
        inputval2 = value
        areanum2 = 150 - len
      }
      this.setData({
        areanum2,
        inputval2,
      })
    },
    //blur
    textinput2(e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let inputval2 = this.data.inputval2
      let areanum2 = this.data.areanum2
      const posterdata = this.data.posterdata
      if (len == 0) {
        inputval2 = '特别的情意，给特别的你。酒鬼私定是限量藏品级产品，源于神秘湘西，为您专属定制。'
        areanum2 = 111
      } else if (len > 150) {
        inputval2 = value.substring(0, 150)
        areanum2 = 0
      } else if (len <= 150 && len > 0) {
        inputval2 = value
        areanum2 = 150 - len
      }
      posterdata.wstit = inputval2
      this.setData({
        textareafouce2: false,
        isShowText2: true,
        inputval2,
        posterdata,
        areanum2,
      })
    },

    //点击转赠好友
    sendfriend() {
      this.setData({
        isShowfriend: true,
      })
    },

    //关闭二次确认弹框
    closefred() {
      this.setData({
        isShowfriend: false,
      })
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function(e) {
      //转赠弹框中的分享
      this.setData({
        isShowTrans: false,
        isShowfriend: false,
      })
      this.uptransinfo()
      return new Promise((resolve, reject) => {
        let self = this
        let mid = getApp().globalData.mallId
        let transdata = self.data.transdata
        let img = self.data.posterdata.wineImg1
        let miniurl = `${getApp().globalData.domain}a/view/shopping/transfer?mallId=${getApp().globalData.mallId}&WineCellarID=${
          transdata.WineCellarID
        }&GiftCode=${transdata.GiftCode}&mid=${mid}` //跳转链接;
        let shareUrl = '/pages/index/index?q=' + encodeURIComponent(miniurl)

        resolve({
          title: self.data.inputval1,
          path: shareUrl,
          imageUrl: img,
        })
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},
  }),
)
