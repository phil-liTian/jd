const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //酒窖详情
      wListData: {},
      //续费记录
      payRecord: [],
      //寄送记录
      sendRecord: [],
      //转赠记录
      transRecord: [],
      //转库记录
      transurl: '', //转赠记录地址
      transportRecord: [],
      // 储存方式弹框
      showStorePop: false,
      showStorePopConten: {
        tit: '',
        subtit: '',
        isShowClose: true, //是否展示X 关闭
        height: '60%',
        backgroundcolor: '#F2F2F6',
      },
      //接收赠礼弹框
      isShowRecieptComfirm: false,
      //取消转赠弹框
      iscancelTrans: false,
      //取消转赠id
      cancelTransId: '',
      isShowPreview: false, //是否显示预览弹框
      reviewpics: {}, //预览图片数据
      reviewtype: '',
      wid: '',
      DeliveryID: '', //当前寄送记录的DeliveryID
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      let id = options.id
      this.setData({
        wid: id,
        transurl: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/bodega/translist?id=${id}`,
      })
      //酒窖订单详情
      this.getWineDetail(id)

      //寄送记录
      this.getsendRecord(id)

      //续费记录
      this.getpayRecord(id)
      //转库记录
      this.gettransportRecord(id)
    },
    //修改酒标寄语

    //获取订单数据
    getWineDetail(id) {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        ID: id,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/GetCellarDetail?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          let result = res.d.wineCellar
          if (!common.isNullOrEmpty(result)) {
            result.Photo = common.formatImgUrl(result.Photo, 750, 750, 0, 100, 'jpg')
          }
          result.subdesc = `${result.PropertyValueName1} | ${result.PropertyValueName2} | ${result.WineLabel} `
          //总价
          result.TotalPriceShow = common.numSeparateFormat(parseFloat(result.SubTotalPrice).toFixed(2)).split('.')
          result.OrderTime = common.isNullOrEmpty(result.OrderTime) ? '' : result.OrderTime
          result.StartTime = common.isNullOrEmpty(result.StartTime) ? '' : result.StartTime
          result.ExpireTime = common.isNullOrEmpty(result.ExpireTime) ? '' : result.ExpireTime
          result.oinfoList = [
            { tit: '订单编号', info: result.OrderNo, hidden: false },
            { tit: '下单时间', info: common.dateFormat(result.OrderTime, 'yyyy-MM-dd HH:mm:ss'), hidden: false },
            { tit: '储存时间', info: common.dateFormat(result.StartTime, 'yyyy-MM-dd HH:mm:ss'), hidden: result.HideTime },
            { tit: '储存有效期至', info: common.dateFormat(result.ExpireTime, 'yyyy-MM-dd HH:mm:ss'), hidden: result.HideTime },
          ]
          let url = `${self.domain}a/view/shopping/newpreview?fixtype=fixBodegaDetail&shopcartid=${result.ID}&ShopID=${result.ShopID}&mallId=${
            getApp().globalData.mallId
          }&isauth=${common.isLogin() ? 'login' : 'none'}`
          result.goPreviewURL = result.ActType == 2 ? '' : url
          self.setData({
            wListData: result,
          })
        },
        errorCallback: function() {},
      })
    },
    //获取转库记录数据
    gettransportRecord(id) {
      let mid = getApp().globalData.mallId
      var postData = {
        ID: id,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/GetChangeOrders?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.d) {
            let result = res.d
            result.forEach(item => {
              item.UpdateTime = common.dateFormat(item.UpdateTime, 'yyyy-MM-dd HH:mm:ss')
              item.PayPriceShow = common.numSeparateFormat(parseFloat(item.PayPrice).toFixed(2)).split('.')
            })
            this.setData({
              transportRecord: res.d,
            })
          }
        },
        errorCallback: function(res) {},
      })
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
                item.GiftUserAvator = common.formatImgUrl(item.GiftUserAvator, 40, 40, 0, 100, 'jpg')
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

    //获取寄送记录数据
    getsendRecord(id) {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        ID: id,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/GetDeliveries?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          let result = res.d
          if (!common.isNullOrEmpty(result)) {
            result.map(item => {
              item.expressUrl =
                getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/Express/ExpressList?orderId=' + item.ID + '&sourceType=20'
              //修改地址
              item.addressdata = {
                addressURL: `${self.domain}a/shopping/${getApp().globalData.mallId}/User/UserAddressList&attrId=''&callbackUrl=${encodeURIComponent(
                  self.pageUrl,
                )}`,
                DeliveryID: item.ID,
              }
              //变更酒标寄语
              let url = `${self.domain}a/view/shopping/newpreview?fixtype=fixoutDetail&shopcartid=${item.ID},${self.data.wid}&ShopID=${item.ID}&mallId=${
                getApp().globalData.mallId
              }&isauth=${common.isLogin() ? 'login' : 'none'}`
              item.goPreviewURL = url
              item.isshowDetail = true
            })
          }
          self.setData({
            sendRecord: result,
          })
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    //修改寄送记录的地址
    modifyaddress(e) {
      let data = e.currentTarget.dataset.item
      let url = data.addressURL
      this.setData({
        DeliveryID: data.DeliveryID,
      })
      common.goRoutePage(url)
    },

    UpdateAddress(newdata, callback) {
      let url = api.ApiRootUrl_Shopping + 'CustomDelivery/UpdateReceiveAddress'
      let data = {
        MallID: getApp().globalData.mallId,
        DeliveryID: this.data.DeliveryID,
        UserAddressID: newdata.addrId,
      }
      common.invokeAPI(url, data, {
        successCallback: res => {
          if (res.m == 1) {
            common.showToast('修改成功')
          } else {
            common.showToast(res?.e || '修改失败，请重试')
          }
          callback && callback()
        },
        errorCallback: err => {
          common.showToast(err?.e || '修改失败，请重试')
          callback && callback()
        },
      })
    },

    //修改地址回调
    newAddressData(newdata) {
      this.UpdateAddress(newdata, () => {
        this.getWineDetail(this.data.wid)
        this.getsendRecord(this.data.wid)
      })
    },

    //取消寄送
    cancelsend(e) {
      let mid = getApp().globalData.mallId
      let cellarid = e.currentTarget.dataset.cellarid
      let deliveryid = e.currentTarget.dataset.deliveryid
      var postData = {
        MallID: mid,
        CellarID: cellarid,
        DeliveryID: deliveryid,
      }
      var url = `${api.ApiRootUrl_Shopping}/CustomDelivery/CellarDeliveryCancel`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            common.showToast('取消寄送成功')
            this.setData({
              showStorePop: false,
              showpop2: false,
            })
            this.getWineDetail(this.data.wid)
            this.getsendRecord(this.data.wid)
          }
        },
        errorCallback: res => {
          common.showToast(res?.e)
        },
      })
    },

    //展开收起
    showtoggle(e) {
      let sendRecord = this.data.sendRecord
      let idx = e.currentTarget.dataset.index
      sendRecord[idx].isshowDetail = !sendRecord[idx].isshowDetail
      this.setData({
        sendRecord,
      })
    },

    //获取续费记录数据
    getpayRecord(id) {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        ID: id,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/GetRenewOrders?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          let result = res.d
          if (!common.isNullOrEmpty(result)) {
            result.map(item => {
              item.PayPrice = common.numSeparateFormat(parseFloat(item.PayPrice).toFixed(2)).split('.')
            })
          }
          self.setData({
            payRecord: result,
          })
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    //显示记录弹框
    recordtap(e) {
      var idx = e.currentTarget.dataset.ridx
      var name = `showpop${idx}`
      let showStorePopConten = this.data.showStorePopConten
      if (idx == 1) {
        showStorePopConten.tit = '续费记录'
      } else if (idx == 2) {
        showStorePopConten.tit = '寄送记录'
      } else if (idx == 3) {
        showStorePopConten.tit = '转赠记录'
      } else {
        showStorePopConten.tit = '转库记录'
      }
      this.setData({
        showStorePop: true,
        [name]: true,
        showStorePopConten,
      })
    },

    //关闭记录弹框
    closeinfopop() {
      this.setData({
        showStorePop: false,
        showpop1: false,
        showpop2: false,
        showpop4: false,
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
    //复制功能
    copytext: function(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        showToast: false,
        success: function(res) {
          common.showToast('复制成功')
        },
      })
    },

    //预览弹框
    reviewClick(e) {
      const url = e.currentTarget.dataset.url
      const type = e.currentTarget.dataset.type
      this.setData({
        reviewpics: url,
        isShowPreview: true,
        reviewtype: type,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      //转赠记录
      this.gettransRecord(this.data.wid)
    },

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
