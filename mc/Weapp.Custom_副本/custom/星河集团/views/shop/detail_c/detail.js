// views/shop/detail/index.js
var $mid = 0
var $drop = 0
var $num = 2
var $SiteDomain_API = ''
var $SiteDomain_Map_WebSite = ''
var $SiteDomain_Content_API = ''
var $SiteDomain_Cinema_API = ''
var $SiteDomain_Cinema_WebSite = ''
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      signid: 0,
      hasHeaderImg: false, //是否有头图
      _sid: '', //商铺id,
      pageTitle: '商户详情',
      shopDetailData: {}, //商户详情数据
      isAddress: 1,
      shopData: {}, //商户 优惠、团购、活动 数据
      giftdata: {}, //积分换礼数据
      pModel: 0, //优惠
      aModel: 0, //活动
      gModel: 0, //团购
      anum: $num, //活动默认展示数量
      pnum: $num, //优惠默认展示数量
      gnum: $num, //团购默认展示数量
      hnum: $num, //积分换礼默认展示数量
      aRetract: true,
      pRetract: true,
      gRetract: true,
      hRetract: true,
      isShowPhoneModal: false,
      beginShare: false, //是否分享
      isHaveShops: false, //是否有电商商品
      shopsList: [], //电商列表
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      isShowShoppingCard: false,
      showPrdMsgCon: false,
      showPrdMsgBtn: false,
      prdMsg: '展开阅读全文',
    },
    /**
     * 获取商户详情
     */
    getShopDetail: function () {
      var that = this
      var postData = {
        ID: this.data._sid,
        Source: 1,
        MallID: $mid,
      }
      common.invokeAPI($SiteDomain_API + 'shop/get', postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return
          var result = res.d
          var floorID = res.d.FloorID == null ? 0 : res.d.FloorID
          result.Desc = common.formatRichText(res.d.Desc)
          if (common.isNullOrEmpty(res.d.Photo)) {
            result.shopPhoto = ''
          } else {
            result.shopPhoto = common.formatImgUrl(res.d.Photo, 750, 562, '', '', '', '', 2) //头图
          }
          result.Photo = common.formatImgUrl(res.d.Photo, 300, 300)
          if (common.isNullOrEmpty(res.d.Logo)) {
            result.logo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
          } else {
            result.logo = common.formatImgUrl(res.d.Logo, 160, 160) //Logo
          }
          if (result.SPhoto != '') {
            result.SPhoto = common.formatImgUrl(res.d.SPhoto, 300, 240, 1, 100, '_raw') //分享图片
          }

          if (common.isNullOrEmpty(result.PromotionInfo)) {
            result.PromotionInfo = ''
          }
          if (common.isNullOrEmpty(result.AddressExt)) {
            result.AddressExt = ''
          }
          if (common.isNullOrEmpty(result.Desc)) {
            result.Desc = ''
          }
          if (!common.isNullOrEmpty(result.TelphoneList)) {
            let telArr = []
            for (var telItem of result.TelphoneList) {
              if (!common.isNullOrEmpty(telItem.Phone)) {
                telArr.push(telItem.Phone)
              }
            }
            result.TelphoneString = telArr.join()
            result.TelPhoneStringCopy = telArr.join('，')
          } else {
            result.TelphoneString = ''
            result.TelPhoneStringCopy
          }
          //虚拟商户无地址
          if (result.ShopMode == 2) {
            var isAddress = 0
            that.setData({
              isAddress: isAddress,
            })
          }

          result.mapURL = $SiteDomain_Map_WebSite + $mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + that.data._sid
          if (!common.isNullOrEmpty(result.Tag)) {
            var tagArr = result.Tag.split(',')
            var tagList = []
            tagArr.forEach(function (item) {
              let obj = {}
              obj.tagName = item
              obj.tagUrl = getApp().globalData.domain + 'a/home/' + $mid + '/shop/list?key=' + encodeURI(item)
              if (item.includes('支持提货卡支付')) {
                obj.tagUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`
              }
              if (item.includes('消费集星')) {
                obj.tagUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegral`
              }
              tagList.push(obj)
            })
            result.tagList = tagList
          }

          that.setData({
            shopDetailData: result,
          })
          // 关联埋点
          let _sa = that.data._sa
          that.setData({
            _sa: {
              ..._sa,
              tit: result.Name,
              id: that.data.signid,
            },
          })

          if (result.HasGift) {
            that.getgift()
          }
          setTimeout(function () {
            that.setPrdBtnStatus()
          }, 1000)
        },
        errorCallback: function (res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) { },

    //商户 活动、优惠、团购 数据
    promotionList: function () {
      var that = this
      var postData = {
        ID: this.data._sid,
        MallID: $mid,
      }
      common.invokeAPI($SiteDomain_API + 'Shop/GetPG_ByShop', postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return
          var result = res.d

          //优惠 Start
          if (res.d.PModelList && res.d.PModelList.length > 0) {
            var pModel = 1
            that.setData({
              pModel: pModel,
            })
            result.PModelList.forEach(function (item) {
              item.Photo = common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
              item.detailUrl = getApp().globalData.domain + 'a/hui/' + $mid + '/promotion/detail?id=' + item.ID
            })
          }
          //优惠 End
          //活动 Start
          if (res.d.AModelList && res.d.AModelList.length > 0) {
            var aModel = 1
            that.setData({
              aModel: aModel,
            })
            result.AModelList.forEach(function (item) {
              item.Photo = common.formatImgUrl(item.Photo, 710, 360, 3, 80, 'png')
              item.detailUrl = getApp().globalData.domain + 'a/hui/' + $mid + '/Activity/detailV2?id=' + item.ID
            })
          }
          //活动 End
          //团购 Start
          if (res.d.GModelList && res.d.GModelList.length > 0) {
            var gModel = 1
            that.setData({
              gModel: gModel,
            })
            result.GModelList.Photo = common.formatImgUrl(result.GModelList.Photo, 104, 104)
            result.GModelList.forEach(function (item) {
              item.Photo = common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
              item.detailUrl = getApp().globalData.domain + 'a/tuan/' + $mid + '/tuan/detail?tid=' + item.ID
            })
          }
          //团购 End
          that.setData({
            shopData: result,
          })
        },
        errorCallback: function (res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //积分换礼数据
    getgift() {
      let postData = {
        ShopId: this.data._sid,
        ps: 200,
        mid: $mid,
      }
      common.invokeAPI(api.ApiRootUrl_Gift + 'GiftManager/GetGiftInfoList', postData, {
        successCallback: res => {
          if (!common.isNullOrEmpty(res.d) && res.d.length > 0) {
            let result = res.d
            result.forEach(item => {
              item.Photo = common.formatImgUrl(item.p, 120, 120, 1, 100, 'png')
              item.integralOrg = item.IsVipPrice ? item.DiscountBonus : item.b
              item.integral = common.numSeparateFormat(item.integralOrg)
              item.payMoneys = item.IsVipPrice ? item.DiscountPayMoney : item.PayMoney
              item.payMoney = common.numSeparateFormat(item.payMoneys)
              item.marketPrice = item.MarketPrice
              item.href = this.data.giftWebDomain + getApp().globalData.mallId + '/detail?gid=' + item.id
            })
            this.setData({
              giftdata: result,
            })
          }
        },
      })
    },

    // 商品列表
    getShops: function (first) {
      let self = this

      //iCan bool 默认false ;myBonus 我的积分
      var url = api.ApiRootUrl_Shopping + 'Product/GetList?_mid=' + getApp().globalData.mallId + '&categoryId=&typeId=401&pi=1&ps=10&_sid=' + this.data._sid
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            if (res.m == 1 && res.d.ProducList != null && res.d.ProducList.length > 0) {
              self.setData({
                isHaveShops: true,
              })
              var list = []
              for (var i = 0; i < res.d.ProducList.length; i++) {
                if (i < 2) {
                  var data = res.d.ProducList[i]
                  var urlold = 'i1.mallcoo.cn/'
                  var url = data.PhotoDefault
                  if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  data.img = common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg')
                  data.pageurl =
                    getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID
                  list.push(data)
                }
              }
              self.setData({
                shopsList: list,
              })
            }
          },
          errorCallback: function (res) { },
        },
      )
    },

    gotoShops: function () {
      var gourl =
        getApp().globalData.domain +
        'a/shopping/' +
        getApp().globalData.mallId +
        '/product/list?cateID=&parentName=' +
        this.data.shopDetailData.Name +
        '&shopID=' +
        this.data._sid
      common.goRoutePage(gourl)
    },

    //评论列表
    commentList: function () {
      var that = this
      var postData = {
        RID: this.data._sid,
        MallID: $mid,
        CommentType: 1,
      }
      common.invokeAPI($SiteDomain_API + 'Comment/GetList', postData, {
        successCallback: function (res) {
          var result = res.d
          result.List.forEach(function (item) {
            if (common.isNullOrEmpty(item.UserAvatar)) {
              item.imgAvatar = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/user-avatar.png'
            } else {
              item.imgAvatar = common.getAvatar(item.UserAvatar, 100, 100)
            }
            item.CommentTime = common.dateSlotFromat(item.CommentTime)
            if (common.isNullOrEmpty(item.ReplyContent)) {
              item.ReplyContent = ''
            }
            var arrImg = item.Photo.split(',')
            item.arrImg = arrImg.filter(item => item != '').map(item => common.formatImgUrl(item))
          })
          result.commentListUrl = getApp().globalData.domain + 'a/home/' + $mid + '/Comment/List?rid=' + that.data._sid
          result.addCommentUrl = getApp().globalData.domain + 'a/home/' + $mid + '/Comment/Add?rid=' + that.data._sid
          that.setData({
            commentListData: result,
          })
        },
        errorCallback: function (res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //查看更多
    findMore: function (e) {
      var that = this
      var id = e.currentTarget.dataset['id']
      if (id == 'a') {
        var anum = that.data.shopData.AModelList.length
        var aRetract = false
        that.setData({
          anum: anum,
          aRetract: aRetract,
        })
      } else if (id == 'p') {
        var pnum = that.data.shopData.PModelList.length
        var pRetract = false
        that.setData({
          pnum: pnum,
          pRetract: pRetract,
        })
      } else if (id == 'g') {
        var gnum = that.data.shopData.GModelList.length
        var gRetract = false
        that.setData({
          gnum: gnum,
          gRetract: gRetract,
        })
      } else if (id == 'h') {
        var hnum = that.data.giftdata.length
        var hRetract = false
        that.setData({
          hnum,
          hRetract,
        })
      }
      that.promotionList()
    },

    //收起
    shou: function (e) {
      var that = this
      var id = e.currentTarget.dataset['id']
      if (id == 'a') {
        var anum = $num
        var aRetract = true
        that.setData({
          anum: anum,
          aRetract: aRetract,
        })
      } else if (id == 'p') {
        var pnum = $num
        var pRetract = true
        that.setData({
          pnum: pnum,
          pRetract: pRetract,
        })
      } else if (id == 'g') {
        var gnum = $num
        var gRetract = true
        that.setData({
          gnum: gnum,
          gRetract: gRetract,
        })
      } else if (id == 'h') {
        var hnum = $num
        var hRetract = true
        that.setData({
          hnum,
          hRetract,
        })
      }
      that.promotionList()
    },

    imgPreview: function (e) {
      common.imgPreview(e)
    },

    call: function (e) {
      var num = e.currentTarget.dataset.num
      wx.makePhoneCall({
        phoneNumber: num, // 仅为示例，并非真实的电话号码
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var that = this
      $mid = getApp().globalData.mallId
      $SiteDomain_Map_WebSite = getApp().globalData.domain + 'a/map/'
      $SiteDomain_API = api.ApiRootUrl_Home // home api
      $SiteDomain_Content_API = api.ApiRootUrl_Content

      $SiteDomain_Cinema_API = getApp().globalData.domain + 'api/cinema/'
      $SiteDomain_Cinema_WebSite = `${getApp().globalData.domain}a/cinema/${$mid}/`

      this.setData({
        _sid: that.options.id,
        signid: that.options.id, //埋点需要
        jifen: getApp().globalData.jifen,
      })

      that.getShopDetail() // 获取商户数据
      that.promotionList()
      that.getShops()
      that.checkShoppingCardPayments()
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
    //点击分享操作
    shareThis: function () {
      if (Object.keys(this.data.shopDetailData).length == 0) return
      this.setData({
        beginShare: true,
      })
    },

    closepal: function () {
      this.setData({
        beginShare: false,
      })
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      var that = this
      var shareTitle = ''
      var sharePhoto = ''
      if (this.data.shopDetailData.STitle != '') {
        shareTitle = this.data.shopDetailData.STitle
      } else {
        shareTitle = this.data.shopDetailData.Name
      }

      if (this.data.shopDetailData.SPhoto != '') {
        sharePhoto = this.data.shopDetailData.SPhoto
      } else {
        sharePhoto = this.data.shopDetailData.shopPhoto
      }
      let shareUrl = this.shareUrl
      return {
        title: shareTitle,
        path: shareUrl, //"/views/shop/detail/detail?id=" + this.data.shopDetailData.ID + "&mallId=" + $mid,
        imageUrl: sharePhoto,
      }
    },
    onShareTimeline: function () {
      var shareTitle = ''
      if (this.data.shopDetailData.STitle != '') {
        shareTitle = this.data.shopDetailData.STitle
      } else {
        shareTitle = this.data.shopDetailData.Name
      }
      return {
        title: shareTitle,
        query: 'id=' + this.data._sid + '&changeMid=' + getApp().globalData.mallId + '&pageUrl=' + encodeURIComponent(this.pageUrl),
      }
    },
    //设置查看商户简介按钮初始状态
    setPrdBtnStatus: function () {
      wx.createSelectorQuery().select('#shopDesc').boundingClientRect((rect) => {
        if (rect && rect.height && rect.height > 330) {
          console.log('rect', rect.height)
          this.setData({
            showPrdMsgCon: true,
            showPrdMsgBtn: true
          })
        }
      }).exec()
    },

    //查看商户简介详情
    showPrdMsg: function () {
      if (this.data.showPrdMsgCon) {
        this.setData({
          showPrdMsgCon: false,
          prdMsg: '收起',
        })
      } else {
        this.setData({
          showPrdMsgCon: true,
          prdMsg: '展开阅读全文',
        })
      }
    },

    // 打开电话弹窗
    openPhoneModal: function () {
      this.setData({
        isShowPhoneModal: true,
      })
    },

    // 关闭电话弹窗
    closePhoneModal: function () {
      this.setData({
        isShowPhoneModal: false,
      })
    },
    //是否支持储值卡
    checkShoppingCardPayments: function () {
      let that = this
      var postData = {
        MallID: $mid,
        shopID: this.data._sid,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/XingHe/CheckShoppingCardPayments', postData, {
        successCallback: function (res) {
          that.setData({
            isShowShoppingCard: res.d.data,
          })
        },
        errorCallback: function (res) { },
      })
    },
  }),
)
