// views/shop/detail/index.js
var $mid = 0
var $drop = 0
var $num = 2
var $SiteDomain_API = ''
var $SiteDomain_Map_WebSite = ''
var $SiteDomain_Content_API = ''
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      signid: 0,
      signTitle: '',
      hasHeaderImg: false, //是否有头图
      _sid: '', //商铺id,
      pageTitle: '商户详情',
      shopDetailData: {}, //商户详情数据
      isAddress: 1,
      shopData: {}, //商户 优惠、团购、活动 数据
      recommendData: {}, //商户推荐位
      commentListData: {}, //评论列表数据
      pModel: 0, //优惠
      aModel: 0, //活动
      gModel: 0, //团购
      recommend: 0, //商户推荐位
      laudCount: 0, //点赞数
      isCancel: false, //是否取消收藏，true：取消；false：收藏
      laudClass: '', //点赞高亮class
      cellectClass: '', //收藏高亮class
      anum: $num, //活动默认展示数量
      pnum: $num, //优惠默认展示数量
      gnum: $num, //团购默认展示数量
      aRetract: true,
      pRetract: true,
      gRetract: true,
      showPrdMsgCon: false,
      showPrdMsgBtn: false,
      dropDown: '',
      prdMsg: '展开阅读全文',
      isShowPhoneModal: false,
      beginShare: false, //是否分享
      promotionUrl: '',
      activityUrl: '',
      hiddenArrow: true,
      toggleDropDown: false,
    },
    /**
     * 获取商户详情
     */
    getShopDetail: function() {
      var that = this
      var postData = {
        ID: this.data._sid,
        MallID: $mid,
      }
      common.invokeAPI($SiteDomain_API + 'shop/get', postData, {
        successCallback: function(res) {
          if (res == null || res.d == null) return
          var result = res.d
          result.Desc = common.formatRichText(res.d.Desc)
          if (common.isNullOrEmpty(res.d.Photo)) {
            result.shopPhoto = ''
          } else {
            result.shopPhoto = common.formatImgUrl(res.d.Photo, 750, 562, '', '', '', '', 2) //头图
          }
          result.Photo = common.formatImgUrl(res.d.Photo, 300, 300)
          if (!common.isNullOrEmpty(res.d.OpStatus) && res.d.OpStatus != '营业中') {
            result.tagOShow = true
            result.OpStatus = res.d.OpStatus
          } else {
            result.tagOShow = false
            result.OpStatus = ''
          }
          if (common.isNullOrEmpty(res.d.Logo)) {
            result.logo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
          } else {
            result.logo = common.formatImgUrl(res.d.Logo, 160, 160) //Logo
          }
          if (result.SPhoto != '') {
            result.SPhoto = common.formatImgUrl(res.d.SPhoto, 375, 375) //分享图片
          }

          if (common.isNullOrEmpty(result.PromotionInfo)) {
            result.PromotionInfo = ''
          }
          if (common.isNullOrEmpty(result.AddressExt)) {
            result.AddressExt = ''
          }
          if (common.isNullOrEmpty(result.BusinessHours)) {
            result.BusinessHours = ''
          }
          if (common.isNullOrEmpty(result.Desc)) {
            result.Desc = ''
          } else {
            result.Desc = common.formatRichText(result.Desc)
          }
          if (!common.isNullOrEmpty(result.TelphoneList)) {
            let telArr = []
            for (var telItem of result.TelphoneList) {
              if (!common.isNullOrEmpty(telItem.Phone)) {
                telArr.push(telItem.Phone)
              }
            }
            result.TelphoneString = telArr.join()
            result.TelPhoneStringCopy = telArr.join(' ')
          } else {
            result.TelphoneString = ''
            result.TelPhoneStringCopy = ''
          }
          //虚拟商户无地址
          if (result.ShopMode == 2) {
            var isAddress = 0
            that.setData({
              isAddress: isAddress,
            })
          }
          var floorID = res.d.FloorID == null ? 0 : res.d.FloorID
          if(result.HasMap){
            result.mapURL = $SiteDomain_Map_WebSite + $mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + that.data._sid
          }
          if(!common.isNullOrEmpty(result.Tag)){
            var tagArr = result.Tag.split(',');
            var tagList = []
            tagArr.forEach(function(item){
              let obj = {};
              obj.tagName = item;
              obj.tagUrl = that.domain + 'a/home/' + $mid + "/shop/list?key="+encodeURI(item)
              tagList.push(obj);
            })
            result.tagList = tagList;
          }
          that.setData({
            shopDetailData: result,
            signTitle:result.Name
          })

          if (result.PromotionInfo) {
            console.log(1111111)
            that.isShowToggleArrow()
          }

          setTimeout(function() {
            that.setPrdBtnStatus()
          }, 1000)
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    //判断是否显示卡优惠右侧箭头
    isShowToggleArrow() {
      wx.createSelectorQuery()
        .select('#couponTagID')
        .boundingClientRect()
        .exec(res => {
          if (res[0] == null) return
          wx.createSelectorQuery()
            .select('#couponDetailID')
            .boundingClientRect()
            .exec(res1 => {
              if (res1[0] == null) return
              console.log(res1[0].height,res[0].height)
              if (res1[0].height > res[0].height) {
                this.setData({
                  hiddenArrow: false,
                  toggleDropDown: true,
                })
              } else {
                this.setData({
                  hiddenArrow: true,
                  toggleDropDown: false,
                })
              }
            })
        })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    //商户 活动、优惠、团购 数据
    promotionList: function() {
      var that = this
      var postData = {
        ID: this.data._sid,
        MallID: $mid,
      }
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Shop/GetPG_ByShop', postData, {
        successCallback: function(res) {
          if (res == null || res.d == null) return
          var result = res.d

          //优惠 Start
          if (res.d.PModelList && res.d.PModelList.length > 0) {
            var pModel = 1
            that.setData({
              pModel: pModel,
            })
            result.PModelList.forEach(function(item) {
              if (common.isNullOrEmpty(item.Photo)) {
                item.Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
              } else {
                item.Photo = common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
              }
              item.detailUrl = that.domain + 'a/hui/' + $mid + '/promotion/detail?id=' + item.ID
            })
          }
          //优惠 End
          //活动 Start
          if (res.d.AModelList && res.d.AModelList.length > 0) {
            var aModel = 1
            that.setData({
              aModel: aModel,
            })
            result.AModelList.forEach(function(item) {
              item.Photo = common.formatImgUrl(item.Photo, 710, 360, 3, 80, 'png')
              item.detailUrl = that.domain + 'a/hui/' + $mid + '/Activity/detailV2?id=' + item.ID
              if (item.Status == 1) {
                item.flag = '进行中'
              } else if (item.Status == 2) {
                item.flag = '即将开始'
              } else if (item.Status == 3) {
                item.flag = '已经结束'
              }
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
            result.GModelList.forEach(function(item) {
              item.Photo = common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
              item.detailUrl = that.domain + 'a/tuan/' + $mid + '/tuan/detail?tid=' + item.ID
            })
          }

          console.log('11111111111', result.AModelList)
          //团购 End
          that.setData({
            shopData: result,
          })
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //商户详情推荐位
    recommend: function() {
      var that = this
      var postData = {
        RefID: this.data._sid,
        MallID: $mid,
        ModuleID: 1, //1、 商户
        SubModuleID: 11, //11、商户详情
      }
      common.invokeAPI($SiteDomain_Content_API + 'Recommend/GetRecommend', postData, {
        successCallback: function(res) {
          if (res == null || res.d == null) return
          var recommend = 1
          var result = res.d
          result.Photo = common.formatImgUrl(result.Photo, 710, 360, 3, 80, 'png')
          that.setData({
            recommendData: result,
            recommend: recommend,
          })
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //评论列表
    commentList: function() {
      var that = this
      var postData = {
        RID: this.data._sid,
        MallID: $mid,
        CommentType: 1,
      }
      common.invokeAPI($SiteDomain_API + 'Comment/GetList', postData, {
        successCallback: function(res) {
          var result = res.d
          result.List.forEach(function(item) {
            if (common.isNullOrEmpty(item.UserAvatar)) {
              item.imgAvatar = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/user-avatar.png'
            } else {
              item.imgAvatar = common.getAvatar(item.UserAvatar, 100, 100)
            }
            item.CommentTime = common.dateSlotFromat(item.CommentTime)
            if (common.isNullOrEmpty(item.ReplyContent)) {
              item.ReplyContent = ''
            }
            var arrImg = item.Photo.split(',');
            item.arrImg = arrImg.filter(item => item != '').map(item => common.formatImgUrl(item));
          })
          result.commentListUrl = that.domain + 'a/home/' + $mid + '/Comment/List?rid=' + that.data._sid
          result.addCommentUrl = that.domain + 'a/home/' + $mid + '/Comment/Add?rid=' + that.data._sid
          that.setData({
            commentListData: result,
          })
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //点赞数
    laudCount: function() {
      var that = this
      var postData = {
        RID: this.data._sid,
        MID: $mid,
        Type: 1,
      }
      common.invokeAPI($SiteDomain_API + 'shop/IsLaud', postData, {
        successCallback: function(res) {
          var laudClass = ''
          if (res.d != null && res.d.IsLaud) {
            var laudClass = 'Siconv2-assist cur'
          }
          if (res.d != null) {
            var laudCount = '0'
            var count = res.d.LaudCount
            if (count > 0 && count < 1000) {
              laudCount = count
            } else if (count >= 1000) {
              laudCount = '999+'
            }
          }
          that.setData({
            laudCount: laudCount,
            laudClass: laudClass,
          })
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //是否收藏
    favourite: function() {
      var that = this
      var postData = {
        RID: this.data._sid,
        MID: $mid,
        Type: 3,
      }
      common.invokeAPI($SiteDomain_API + 'shop/IsCollection', postData, {
        successCallback: function(res) {
          var cellectClass = ''
          if (res.d) {
            //true 收藏
            cellectClass = 'Siconv2-store cur'
            var isCancel = true
            that.setData({
              isCancel: isCancel,
              cellectClass: cellectClass,
            })
          } else {
            //false 未收藏
            var isCancel = false
            that.setData({
              isCancel: isCancel,
              cellectClass: cellectClass,
            })
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    //查看更多
    findMore: function(e) {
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
      }
      that.promotionList()
    },

    //收起
    shou: function(e) {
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
      }
      that.promotionList()
    },

    //点赞
    toLaud: function(e) {
      var that = this
      if (!common.isLogin()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(encodeURIComponent(pageUrl))
        // 去登陆界面
        // wx.showModal({
        //   title: '请先登录',
        //   showCancel: false,
        //   confirmText: '登陆',
        //   success: function (res) {
        //     that.gotoPage(that.domain + 'a/user' + getapp().getdata.mallId + '/login')
        //   },
        // });
      } else {
        var postData = {
          RID: this.data._sid,
          MID: $mid,
          Type: 1,
        }
        common.invokeAPI($SiteDomain_API + 'shop/LaudInsertAsy', postData, {
          successCallback: function(res) {
            var laudClass = 'Siconv2-assist cur'
            //更新点赞数
            var count = res.d
            var laudCount = '0'
            if (count > 0 && count < 1000) {
              laudCount = count
              that.setData({
                laudCount: laudCount,
              })
            } else if (count >= 1000) {
              laudCount = '999+'
              that.setData({
                laudCount: laudCount,
              })
            }
            that.setData({
              laudClass: laudClass,
            })
          },
          errorCallback: function(res) {
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
      }
    },

    //收藏
    collection: function(e) {
      var that = this
      if (!common.isLogin()) {
        // 去登陆界面
        let pageUrl = this.pageUrl
        common.goAuthPage(encodeURIComponent(pageUrl))
        // wx.showModal({
        //   title: '请先登录',
        //   showCancel: false,
        //   confirmText: '登陆',
        //   success: function (res) {
        //     that.gotoPage(that.domain + 'a/user' + getapp().getdata.mallId + '/login')
        //   },
        // });
      } else {
        var postData = {
          RID: this.data._sid,
          MID: $mid,
          Type: 3,
          IsCancel: that.data.isCancel,
        }
        common.invokeAPI($SiteDomain_API + 'shop/Favourite', postData, {
          successCallback: function(res) {
            var cellectClass = ''
            if (res.d) {
              //true收藏
              cellectClass = 'Siconv2-store cur'
              var isCancel = true
              that.setData({
                isCancel: isCancel,
                cellectClass: cellectClass,
              })
            } else {
              //false 取消收藏
              var isCancel = false
              that.setData({
                isCancel: isCancel,
                cellectClass: cellectClass,
              })
            }
          },
          errorCallback: function(res) {
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
      }
    },

    imgPreview: function(e) {
      common.imgPreview(e)
    },

    call: function(e) {
      var num = e.currentTarget.dataset.num
      wx.makePhoneCall({
        phoneNumber: num, // 仅为示例，并非真实的电话号码
      })
    },

    dropDown: function(e) {
      // var that = this
      // var dropDown = ''
      // if ($drop == 0) {
      //   dropDown = 'drop-down'
      //   $drop = 1
      //   that.setData({
      //     dropDown: dropDown,
      //   })
      // } else if ($drop == 1) {
      //   $drop = 0
      //   that.setData({
      //     dropDown: dropDown,
      //   })
      // }
      this.setData({
        toggleDropDown: !this.data.toggleDropDown,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      var that = this
      $mid = that.mallId
      $SiteDomain_API = that.domain + 'api/home/' // home api
      $SiteDomain_Map_WebSite = that.domain + 'a/map/'
      $SiteDomain_Content_API = that.domain + 'api/content/'

      this.setData({
        _sid: that.options.id,
        signid: that.options.id, //埋点需要
        signTitle: that.options.t ? that.options.t : '',
        promotionUrl: that.domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/offerlist?t=2&shopID=' + that.options.id,
        activityUrl: that.domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/activitylist?t=1&shopID=' + that.options.id,
        couponUrl: that.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index?shopID=' + that.options.id,
      })

      that.getShopDetail() // 获取商户数据
      that.promotionList()
      that.recommend()
      that.commentList()
      if (common.isLogin()) {
        that.laudCount()
        that.favourite()
      }
    },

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
    //点击分享操作
    shareThis: function() {
      if (Object.keys(this.data.shopDetailData).length == 0) return
      this.setData({
        beginShare: true,
      })
    },

    closepal: function() {
      this.setData({
        beginShare: false,
      })
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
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

    //设置查看商户简介按钮初始状态
    setPrdBtnStatus: function() {
      wx.createSelectorQuery()
        .select('#shopDesc')
        .boundingClientRect(rect => {
          if (rect && rect.height && rect.height > 330) {
            console.log('rect', rect.height)
            this.setData({
              showPrdMsgCon: true,
              showPrdMsgBtn: true,
            })
          }
        })
        .exec()
    },

    //查看商户简介详情
    showPrdMsg: function() {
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
    openPhoneModal: function() {
      this.setData({
        isShowPhoneModal: true,
      })
    },

    // 关闭电话弹窗
    closePhoneModal: function() {
      this.setData({
        isShowPhoneModal: false,
      })
    },
  })
)
