// 兼容async
// eslint-disable-next-line no-unused-vars
const regeneratorRuntime = getApp().globalData.regeneratorRuntime

const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js");
const app = getApp();
const util = require("../../utils/util.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    _status: false,
    pageTitle:'影院详情',
    _sid: 0,
    _cid: 0,
    title: '',
    address: '',

    movieData: {
      dayList: [],
      playList: []
    },
    currentItem: 0,
    currentDay: 0,
    showHui: false,

    laudCount: 0, //点赞数
    isCancel: false, //是否取消收藏，true：取消；false：收藏
    laudClass: "", //点赞高亮class
    cellectClass: "", //收藏高亮class

    beginShare: false,

    defaultAllowanceIsOpen: false, //是否有优惠
    firstAllowanceIsOpen: false, //是否有优惠
    memberAllowanceIsOpen: false, //是否有优惠
    fisrtDiscount: [],
    secDiscount: [],

    // _hasMap: false, //是否支持地图

    isShow: false,
    cTitle: '',
    isShowTitle:false,
    cBtnCancel:'取消',
    cBtnCon:'确定',
    content:'',
    btnType:1,

    isShowselectDay: false,

    myOrderUrl: ''

  },
  /**
   * 获取电影院配置
   */
  GetCinemaConfig(){
    let that = this
    let postData = {
      ShopID: that.data._sid,
      MallID: getApp().globalData.mallId
    }
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetCinemaConfig`, postData, {
      successCallback: function (res) {
        if(res.m == 1){
          let data = res.d;
          that.data._cid = data.CinemaID
          that.setData({
            title: data.ShopName || '',
            address: data.Position || ''
          })
          that.getMvieData()
          that.getCinemaDiscount()
        } else {
          that.setData({
            isShow: true,
            content:'请先配置影院相关信息'
          })
          return
        }
      },
      errorCallback: function (res) {
      }
    })
  },
  onLoad:function(){
    let that = this;
    console.log('生命周期函数options', that.options);
    that.setData({
      jifen: getApp().globalData.jifen, 
      _sid: that.options.SID || 0, 
      filmDetailUrl: `${util.constObject().mDomain}home/detail`,
      myOrderUrl: `${util.constObject().mDomain}Order/List?type=0`,
    })
    that.GetCinemaConfig()
    // that.getMvieData();
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {
    let that = this;
    console.log('生命周期函数options', that.options);
    that.setData({
      _sid: that.options.SID || 0,
      filmDetailUrl: `${util.constObject().mDomain}home/detail`,
      myOrderUrl: `${util.constObject().mDomain}Order/List?type=0`,
    })
    console.log('生命周期函数options', that.data);

  },
  gotoMap(e){
    if (!this.data._hasMap){
      return;
    }
    util.newGoToPage(this.data._mapURL);
  },
  tapFilm(e){
    let stopTime = e.currentTarget.dataset.stoptime, now = new Date(), that = this
      , showID = e.currentTarget.dataset.showid, fid = e.currentTarget.dataset.fid;
    
    if(!common.isNullOrEmpty(stopTime) && new Date(common.dateFormat(stopTime,"yyyy/MM/dd HH:mm:ss")) < now){
      wx.showModal({
        title: '已停售',
        content: '该场次已停售，请选择其他场次',
        showCancel: false,
      })
      return;
    }
    let url = `${util.constObject().mDomain}home/seat?SID=${that.data._sid}&CID=${that.data._cid}&ShowID=${encodeURIComponent(showID)}&FID=${fid}&title=${encodeURIComponent(that.data.title)}`;
    console.log(url);
    util.newGoToPage(url);
  },
  /**
  * 获取电影院配置
  */
  getCinemaDiscount() {
    let that = this;
    let postData = {
      ShopID: that.data._sid,
      MallID: getApp().globalData.mallId,
      isNeed: true
    }
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetCinemaDiscount`, postData, {
      successCallback: function (res) {
        console.log('GetCinemaDiscountGetCinemaDiscount', res);
        if (res.m == 1) {
          let data = res.d,dList = [];
          if (data.FirstAllowanceIsOpen){
              dList.push({
                tit: `新用户首单购票立减${util.priceToYuan(data.FirstAllowance.Discount)}元`,
                con: [`${data.FirstAllowance.Desc}`]
              });
          }
          if (data.DefaultAllowanceIsOpen) {
            dList.push({
              tit: `购票立减${util.priceToYuan(data.DefaultAllowance.Discount)}元`,
              con: [`${data.DefaultAllowance.Desc}`]
            });
          }
          if (data.MemberAllowanceIsOpen) {
            let tit = `${data.MemberAllowance.Desc}` || '会员优惠特权', con = [];
            if (!data.MemberAllowance.IsUnify){
              data.MemberAllowance.MemberGradeAllowance.forEach((item)=>{
                if (item.Discount > 0){
                  con.push(`${item.MemberLevel}会员享受：${util.priceToYuan(item.Discount)}元/每单`)
                }
              })
            }else{
              if (data.MemberAllowance.UnifyDiscount>0){
                con.push(`会员享受：${util.priceToYuan(data.MemberAllowance.UnifyDiscount)}元/每单`)
              }
            }
            if (data.PaidMemberDiscount > 0){
              con.push(`付费会员享受：${util.priceToYuan(data.PaidMemberDiscount)}元/每单`)
            }
            dList.push({
              tit: tit,
              con: con
            });
          }
          console.log(dList);
          that.setData({
            defaultAllowanceIsOpen: data.DefaultAllowanceIsOpen, 
            firstAllowanceIsOpen: data.FirstAllowanceIsOpen, 
            memberAllowanceIsOpen: data.MemberAllowanceIsOpen,
            isIntegral: (data.CinemaPayType == 2), // 2为混合支付
            fisrtDiscount: dList.length > 0 ? dList.slice(0,1) : [],
            secDiscount: dList.length > 1 ? dList.slice(1): []
          })
        }
      },
      errorCallback: function (res) {

      }
    })
  },
  //获取电影列表
  getMvieData: function() {
    let that = this

    var postData = {
      ShopID: that.data._sid,
      MallID: getApp().globalData.mallId,
      CinemaID: that.data._cid,
    }
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetFilmList`, postData, {
      successCallback: function (res) {
        console.log("Cinema/GetFilmList", res);
        if(res.m == 1){
          if(res.d == null || res.d.length == 0){
            that.setData({
              isShow: true,
              content:'当前影院暂无电影上映'
            })
            return;
          }
          let data = res.d, payList = (data.length > 0 && data[0].Plays != null && data[0].Plays.CinemaPlayList && data[0].Plays.CinemaPlayList != null ? data[0].Plays.CinemaPlayList : []);
          data.forEach((x,i)=>{
            x.filmTypes_Desc = util.getStrSplit(x.filmTypes);
            x.cast_Desc = util.getStrSplit(x.cast, ' ', 3);
            x.filmDetailUrl = `${that.data.filmDetailUrl}?CID=${that.data._cid}&FID=${x.filmId}`;
          })
          that.setData({
            _status: true,
            currentItem: 0,
            ['movieData.dayList']: data
          })
          payList.forEach((x,i)=>{
            x.dayList.forEach((y,iy)=>{
              x.dayList[iy].showTime_Desc = util.showTimeFormat(y.showTime);
              x.dayList[iy].endTime_Desc = util.showTimeFormat(y.endTime);
            })
          });
          console.log(payList);
          that.setData({
            // currentItem: 0,
            // ['movieData.dayList']: data,
            ['movieData.playList']: payList,
            isShowselectDay: payList.length > 0
          })
        }
      },
      errorCallback: function (res) {
         
      }
    })
  },
  //获取单电影信息
  getPlayList: function(){
    let that = this, fid = that.data.movieData.dayList[that.data.currentItem].filmId;
    let postData = {
      FilmID: fid,
      MallID: getApp().globalData.mallId,
      CinemaID: that.data._cid,
    }
    // that.setData({
    //   ['movieData.playList']: []
    // })
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetPlayList`, postData, {
      successCallback: function (res) {
        console.log("Cinema/GetPlayList", res);
        if (res.m == 1) {
          let data = res.d, payList = (data != null && data.CinemaPlayList && data.CinemaPlayList != null ? data.CinemaPlayList : []);
          payList.forEach((x, i) => {
            x.dayList.forEach((y, iy) => {
              x.dayList[iy].showTime_Desc = util.showTimeFormat(y.showTime);
              x.dayList[iy].endTime_Desc = util.showTimeFormat(y.endTime);
            })

          });
          console.log(payList);
          that.setData({
            isLoading: false,
            currentDay: 0,
            ['movieData.playList']: payList,
            isShowselectDay: payList.length > 0
          })
        }
      },
      errorCallback: function (res) {
        that.setData({
          isLoading: false,
          currentDay: 0,
          ['movieData.playList']: [],
          isShowselectDay: false
        })
      }
    })

  },
  bindanimationfinish: function(e) {
    console.log('bindanimationfinish');
    console.log('bindanimationfinish', e);
    let curidx = e.detail.current
    // if (curidx == this.data.currentItem) {
    //   return;
    // }
    this.setData({
      currentItem: curidx,
    })
    this.getPlayList()
  },
  bindchange: function(e) {
    // let curidx = e.detail.current
    // this.setData({
    //   currentItem: curidx,
    // })
    // this.getPlayList()
    console.log('bindchange');
    console.log('bindchange', e);
    this.setData({
      isLoading : true
    })
  },
  selectItem: function(e) {
    let curidx = e.currentTarget.dataset.itemidx
    if(curidx == this.data.currentItem){
      let url = `${this.data.filmDetailUrl}?CID=${this.data._cid}&FID=${this.data.movieData.dayList[this.data.currentItem].filmId}`;
      util.newGoToPage(url)
      return;
    }
    this.setData({
      currentItem: curidx,
    })
  },
  selectDay: function(e) {
    let curidx = e.currentTarget.dataset.dayidx
    this.setData({
      currentDay: curidx,
    })
  },
  switchHui: function() {
    this.setData({
      showHui: !this.data.showHui,
    })
  },
  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  //点击分享操作
  shareThis: function () {
    if (Object.keys(this.data.movieData.dayList).length == 0) return;
    this.setData({
      beginShare: true
    });
  },

  closepal: function () {
    this.setData({
      beginShare: false
    });
  },
  //评论列表
  commentList: function () {
    var that = this;
    var postData = {
      RID: this.data._sid,
      MallID: getApp().globalData.mallId,
      CommentType: 1
    }
    common.invokeAPI(api.ApiRootUrl_Home + 'Comment/GetList', postData, {
      successCallback: function (res) {
        var result = res.d;
      
        result.addCommentUrl = that.domain + 'a/home/' + getApp().globalData.mallId + '/Comment/Add?rid=' + that.data._sid
        that.setData({
          commentListData: result,
        })

      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });

  },
  //点赞数
  laudCount: function () {
    var that = this;
    var postData = {
      RID: this.data._sid,
      MID: getApp().globalData.mallId,
      Type: 1
    }
    common.invokeAPI(api.ApiRootUrl_Home  + 'shop/IsLaud', postData, {
      successCallback: function (res) {
        var laudClass = ""
        if (res.d != null && res.d.IsLaud) {
          var laudClass = "Siconv2-assist cur"
        }
        if (res.d != null) {
          var laudCount = "0";
          var count = res.d.LaudCount;
          if (count > 0 && count < 1000) {
            laudCount = count;
          } else if (count >= 1000) {
            laudCount = "999+";
          }
        }
        that.setData({
          laudCount: laudCount,
          laudClass: laudClass,
        })

      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });

  },
  //是否收藏
  favourite: function () {
    var that = this;
    var postData = {
      RID: this.data._sid,
      MID: getApp().globalData.mallId,
      Type: 3
    }
    common.invokeAPI(api.ApiRootUrl_Home + 'shop/IsCollection', postData, {
      successCallback: function (res) {
        var cellectClass = "";
        if (res.d) { //true 收藏
          cellectClass = "Siconv2-store cur";
          var isCancel = true;
          that.setData({
            isCancel: isCancel,
            cellectClass: cellectClass
          })
        } else { //false 未收藏
          var isCancel = false;
          that.setData({
            isCancel: isCancel,
            cellectClass: cellectClass
          })
        }


      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });

  },
  //点赞
  toLaud: function (e) {
    var that = this;
    if (!common.isLogin()) {
      let pageUrl = this.pageUrl;
      common.goAuthPage(pageUrl);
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
        MID: getApp().globalData.mallId,
        Type: 1
      }
      common.invokeAPI(api.ApiRootUrl_Home + 'shop/LaudInsertAsy', postData, {
        successCallback: function (res) {
          var laudClass = "Siconv2-assist cur"
          //更新点赞数
          var count = res.d;
          var laudCount = "0";
          if (count > 0 && count < 1000) {
            laudCount = count;
            that.setData({
              laudCount: laudCount,
            })
          } else if (count >= 1000) {
            laudCount = "999+";
            that.setData({
              laudCount: laudCount,
            })
          }
          that.setData({
            laudClass: laudClass,
          })

        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res));
        }
      });

    }

  },
  //收藏
  collection: function (e) {
    var that = this;
    if (!common.isLogin()) {
      // 去登陆界面
      let pageUrl = this.pageUrl;
      common.goAuthPage(pageUrl);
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
        MID: getApp().globalData.mallId,
        Type: 3,
        IsCancel: that.data.isCancel

      }
      common.invokeAPI(api.ApiRootUrl_Home + 'shop/Favourite', postData, {
        successCallback: function (res) {
          var cellectClass = "";
          if (res.d) { //true收藏
            cellectClass = "Siconv2-store cur";
            var isCancel = true;
            that.setData({
              isCancel: isCancel,
              cellectClass: cellectClass
            })
          } else { //false 取消收藏
            var isCancel = false;
            that.setData({
              isCancel: isCancel,
              cellectClass: cellectClass
            })
          }
        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res));
        }
      });

    }

  },
  confirmCallBack(e){
    this.setData({
      isShow: false,
      content: ''
    });
    wx.navigateBack({
      delta: 1
    })
  },
  cancelCallBack(e){

  }

}))
