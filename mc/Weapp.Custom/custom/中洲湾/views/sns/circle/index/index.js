const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js');
const windowHeight = getApp().globalData.windowHeight;
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      indicatorDots: false,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      imgUrls: ['https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png', 'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png', 'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png'],
      curMcwxSwiperIdx: 0,//当前选中swiper
      recommendCircleList: [],
      communityContentList: [],
      communityContentList02: [],
      BannerList: [],
      TopicList: [],
      // PublishBtnPhoto: "",
      giftAPIDomain: getApp().globalData.domain + 'api/custom/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/custom/', //web域名
      showPage: true,
      communityPageIndex: 1,
      communityPageSize: 4,
      loading: false, //加载状态   true表示加载中
      loadText: "",
      over: false,
      isShowBackTop: false,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight,
      isShowNoUser: false,
      shareData: null,
      nickName: "",//用户昵称
      scrollTop: 0
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        options
      })
      this.getRecommendCircle();
      this.getCommunityConfig();
      this.getShareContent();
      wx.getSystemInfo({
        success: (res) => {
          let bool = /iPhone 11|iPhone X/.test(res.model);
          this.setData({
            isIphone11: bool
          })
        },
      })
    },
    
    // onPageScroll: function ({ scrollTop }) {
    //   let opacity = (scrollTop / 22) * 0.2;
    //   let backgroundValue = common.hexToRgba('#ffffff', opacity);
    //   if (opacity < 2) {
    //     this.setData({
    //       backgroundValue
    //     })
    //   }
    // },

    checkUser: function () {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
          successCallback: function (res) {
            if (res.d) {
              let IsUser = res.d.IsUser;
              resolve({ IsUser })
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res);
          }
        })
      })
    },
    cancelIsUser: function () {
      this.setData({
        isShowNoUser: false
      })
    },
    gotoFeedback: function () {
      this.setData({
        isShowNoUser: false
      })
      let mallid = getApp().globalData.mallId;
      let url = getApp().globalData.domain + "a/home/" + mallid + "/Feedback/List";
      common.goRoutePage(url);
    },
    refreshHandle: function () {
      this.setData({
        communityPageIndex: 1,
        communityContentList: [],
        over: false
      }, () => {
        this.getRecommendCircle();
        this.getCommunityConfig();
        this.getShareContent();
      })

      setTimeout(() => {
        this.setData({
          pullLoading: false
        })
      }, 900)
    },
    mcwxSwiperChage: function (e) {
      this.setData({
        curMcwxSwiperIdx: e.detail.current
      })
    },
    ahaStartCamera() {
      let _this = this;
      this.checkUser().then((res) => {
        let isUser = res.IsUser;
        if (!isUser) {
          _this.setData({
            isShowNoUser: true
          })
        } else {
          if (common.isLogin()) {
            wx.chooseImage({
              count: 4,
              sizeType: ['original', 'compressed'],
              sourceType: ['album', 'camera'],
              success: (res) => {
                let url = this.data.giftWebDomain + getApp().globalData.mallId + '/topic/choosetopic?img=' + encodeURIComponent(JSON.stringify(res.tempFiles));
                common.goRoutePage(url, '', false, true);
              }
            })
          } else {
            common.goAuthPage(encodeURIComponent(this.pageUrl));
            return
          }
        }
      },
        (err) => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        }
      )

    },
    //获取广场首页推荐的圈子
    getRecommendCircle: function () {
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid()
      }
      let that = this;
      common.invokeAPI(this.domain + 'api/custom/Community/GetRecommendCircle', postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d;
            //console.log("resdddddddddddddddddddddddddd" + JSON.stringify(resData));
            for (var i in resData) {
              resData[i].SmallImage = common.formatImgUrl(resData[i].SmallImage);
            }
            that.setData({
              recommendCircleList: resData
            })
          }
        },
        errorCallback: function (res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    getCommunityContentList: function () {
      let { loading, over, communityPageIndex: PageIndex, communityPageSize: PageSize, communityContentList } = this.data;
      if (loading || over) { //加载中
        return;
      }

      this.setData({
        loading: true,
        loadText: '正在加载中...'
      })

      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        PageIndex,
        PageSize
      }

      //针对topic存在时feed流接口做特殊处理,增加CurrentSize参数
      if (this.data.TopicList.length > 0) {
        postData.PageSize = postData.PageIndex === 1 ? 5 : 4
        postData.CurrentSize = postData.PageIndex === 1 ? 0 : 5 + (postData.PageIndex - 2) * postData.PageSize
      }

      common.invokeAPI(this.domain + 'api/custom/Community/GetCommunityContentList', postData, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let resData = res.d;

            if (!resData.length && PageIndex == 1) {
              this.setData({
                loading: false,
                loadText: ''
              });
              return;
            }

            for (var i in resData) {
              resData[i].UserAvatar = common.formatImgUrl(resData[i].UserAvatar);
              resData[i].OriginalPhoto = common.formatImgUrl(resData[i].OriginalPhoto, 332, 352, 1, 100, '_raw');
            }


            //数据已加载完
            if (resData.length < PageSize) {
              communityContentList.push(...resData);
              this.setData({
                loading: false,
                over: true,
                communityContentList,
                loadText: '以上为全部'
              });
              return;
            }

            PageIndex++;

            communityContentList.push(...resData);
            this.setData({
              communityContentList,
              communityPageIndex: PageIndex,
              loading: false
            });

          }
        },
        errorCallback: (res) => {
          this.setData({
            loading: false,
            loadText: ""
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    getCommunityConfig: function () {
      let postData = {
        MallID: getApp().globalData.mallId
      }
      let _this = this;
      common.invokeAPI(this.domain + 'api/custom/Community/GetCommunityConfig', postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d;
            //console.log("communityConfig" + JSON.stringify(resData));
            for (var i in resData.BannerList) {
              resData.BannerList[i].Photo = common.formatImgUrl(resData.BannerList[i].Photo);
            }
            // let PublishBtnPhoto = resData.PublishBtnPhoto ? common.formatImgUrl(resData.PublishBtnPhoto, 260, 0, 3, 100, '_raw') : '';
            _this.setData({
              BannerList: resData.BannerList || [],
              TopicList: resData.TopicList || [],
              // PublishBtnPhoto,
            }, () => {
              _this.getCommunityContentList()
            })
          }
        },
        errorCallback: function (res) {
          //self.showError(res);=\
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    backTop() {
      this.setData({
        pageScrollTop: 0
      })
    },
    scrollHandle: function (e) {
      let scrollTop = e.detail.scrollTop;
      this.setData({
        scrollTop: scrollTop
      })

      if (scrollTop > windowHeight && !this.data.isShowBackTop) {
        this.setData({
          isShowBackTop: true,
          pageScrollTop: scrollTop
        })
      } else if (scrollTop <= windowHeight && this.data.isShowBackTop) {
        this.setData({
          isShowBackTop: false
        })
      }
    },
    scrollToLower: function () {
      this.getCommunityContentList();
    },
    gotoCircleList: function (e) {
      //console.log(this.data.giftWebDomain + ",,,," + getApp().globalData.mallId);
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/circle/list');
    },
    gotoCircleDetail: function (e) {
      // console.log("idddddddddddddddddd"+JSON.stringify(e.currentTarget.dataset.id));
      let id = e.currentTarget.dataset.id;
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/circle/detail?ID=' + id);
    },
    gotoTopicIndex: function (e) {
      let id = e.currentTarget.dataset.id;
      // console.log("iddddddddddddddddddddddd"+this.data.giftWebDomain + getApp().globalData.mallId + '/topic/index?TopicID=' + id);
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/topic/index?TopicID=' + id);
    },
    gotoTopicDetail: function (e) {
      let id = e.currentTarget.dataset.id;
      // console.log("iddddddddddddddddddddddd"+this.data.giftWebDomain + getApp().globalData.mallId + '/topic/aha?ID=' + id);
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/topic/aha?ID=' + id);
    },
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      let shareData = this.data.shareData;
      if (shareData) {
        return {
          title: shareData.Title ? `#${shareData.NickName || "中洲湾C Future City粉丝"}#${shareData.Title}` : '中洲湾C Future City',
          path: shareUrl,
          imageUrl: shareData.Photo || ""
        }
      }
      return {
        title: '中洲湾C Future City',
        path: shareUrl
      }
    },
    //获取分享信息
    getShareContent: function () {
      let postData = {
        MallID: getApp().globalData.mallId
      }
      let _this = this;
      common.invokeAPI(this.domain + 'api/custom/community/GetShareContent', postData, {
        successCallback: function (res) {
          let shareData = { Title: "", Photo: "", NickName: "", UserName: "" };
          //分享相关
          if (res.d) {
            shareData={...shareData,...res.d};
            if (!common.isNullOrEmpty(res.d.Photo)) {
              shareData.Photo = common.formatImgUrl(res.d.Photo, undefined, undefined, 3, 100, '_raw')
            }
          }
          _this.setData({
            shareData
          })
        },
        errorCallback: function (res) {
        },
      })
    },
  })
)
