const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()
import getMallInfo from '../../../../extra/extraUtils/getMallInfo'
Page(
  master.build({
    /**
     * 页面的初始数据height
     */
    data: {
      indicatorDots: false,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      // imgUrls: ['https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png', 'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png', 'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png'],
      curMcwxSwiperIdx: 0,
      showHeader: false,
      circle: {},
      circleCouponList: [],
      communityContentList: [],
      btnIcon: '',
      _ID: '',
      isCircleHas: true,
      giftAPIDomain: `${getApp().globalData.domain}api/custom/`, // api域名
      giftWebDomain: `${getApp().globalData.domain}a/custom/`, // web域名
      showPage: true,
      communityPageIndex: 1,
      communityPageSize: 4,
      loading: false, // 加载状态   true表示加载中
      loadText: '',
      over: false,
      beginShare: false,
      headerHeight: 0,
      backgroundValue: 'rgba(255, 255, 255, 0)',
      shareData: {
        ShareTitle: '新天地社群',
        SharePhoto: '',
      },
      isShowConfirm: false,
      circleCouponEvent: {},
      isShowNoUser: false,
      publicShareData:null,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function (options) {
      wx.createSelectorQuery().select('#circle-header').boundingClientRect((rect) => {
        if (rect && rect.height) {
          this.setData({
            headerHeight: rect.height,
          })
        }
      }).exec()
      this.setData({
        fixedHeaderStyle: `top:${app.globalData.statusBarHeight + 44}px`,
      })
      this.setData({
        _ID: options.ID,
      })
      wx.createSelectorQuery().select('#circle-header').boundingClientRect((rect) => {
        if (rect && rect.height) {
          this.setData({
            headerHeight: rect.height,
          })
        }
      }).exec()
      this.getCircle()
      // this.getCircleCoupon();
      this.getCommunityContentList(true)
      this.getBtnIcon()
      this.getShareContent()
      this.getCommunityConfig()
      wx.getSystemInfo({
        success: (res) => {
          let bool = /iPhone 11|iPhone X/.test(res.model)
          this.setData({
            isIphone11: bool,
          })
        },
      })
      this.setData({
        mallInfo: await getMallInfo(),
      })
    },
    getCommunityConfig: function () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let _this = this
      common.invokeAPI(`${this.domain}api/custom/Community/GetCommunityConfig`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d
            // console.log("communityConfig" + JSON.stringify(resData));
            for (var i in resData.BannerList) {
              resData.BannerList[i].Photo = common.formatImgUrl(resData.BannerList[i].Photo)
            }
            let PublishBtnPhoto = resData.PublishBtnPhoto ? common.formatImgUrl(resData.PublishBtnPhoto, 260, 0, 3, 100, '_raw') : ''
            _this.setData({
              BannerList: resData.BannerList,
              TopicList: resData.TopicList,
              PublishBtnPhoto,
              IsShowPublishBtn: resData.IsShowPublishBtn,
              IsShowUserLike: resData.IsShowUserLike,
            })
          }
        },
        errorCallback: function (res) {
          // self.showError(res);=\
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    gotoCircleList: function (e) {
      common.goRoutePage(`${this.domain}a/custom/${getApp().globalData.mallId}/circle/list`, 'redirectTo')
    },
    gotoCircleDetail: function (e) {
      let { id } = e.currentTarget.dataset
      common.goRoutePage(`${this.domain}a/custom/${getApp().globalData.mallId}/circle/detail?ID=${id}`, 'redirectTo')
    },
    getCircleList: function () {
      let pageIndex = 0,
        pageSize = 6,
        postData = {
          MallID: getApp().globalData.mallId,
          UID: common.getUid(),
          PageIndex: pageIndex,
          PageSize: pageSize,
        },
        _this = this
      common.invokeAPI(`${_this.domain}api/custom/Community/GetCircleList`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d
            for (let i in resData) {
              resData[i].BackGroundImage = common.formatImgUrl(resData[i].BackGroundImage, 624, 414, 0, 100, '_raw')
              for (let j in resData[i].UserAvatars) {
                resData[i].UserAvatars[j] = common.formatImgUrl(resData[i].UserAvatars[j], 54, 54, 0, 100, '_raw')
              }
            }
            _this.setData({
              circleList: resData,
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    onShow: function (options) {
      this.getCircle()
      // this.getCircleCoupon();
    },
    onPageScroll: function ({ scrollTop }) {
      let opacity = (scrollTop / 44) * 0.2
      // console.log(opacity, '透明度')
      let backgroundValue = common.hexToRgba('#ffffff', opacity)
      if (opacity < 2) {
        this.setData({
          backgroundValue,
        })
      }
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      let shareUrl = this.shareUrl
      let publicShareData = this.data.publicShareData
      if (publicShareData) {
        return {
          title: publicShareData.Title ? `#${publicShareData.NickName || 'i天地粉丝'}#${publicShareData.Title}` : this.data.shareData.ShareTitle,
          path: shareUrl,
          imageUrl: publicShareData.Photo || this.data.shareData.SharePhoto,
        }
      }
      return {
        title: this.data.shareData.ShareTitle,
        path: shareUrl,
        imageUrl: this.data.shareData.SharePhoto,
      }
    },
    mcwxSwiperChage: function (e) {
      this.setData({
        curMcwxSwiperIdx: e.detail.current,
      })
    },
    ahaStartCamera () {
      let _this = this
      this.checkUser().then((res) => {
        let isUser = res.IsUser
        if (!isUser) {
          _this.setData({
            isShowNoUser: true,
          })
        } else {
          if (common.isLogin()) {
            wx.chooseImage({
              count: 1,
              sizeType: ['original', 'compressed'],
              sourceType: ['album', 'camera'],
              success: (res) => {
                let CircleName = _this.data.circle.Name ? _this.data.circle.Name : ''
                let url = `${this.data.giftWebDomain + getApp().globalData.mallId}/topic/choosetopic?img=${encodeURIComponent(res.tempFiles[0].path)}&CircleID=${_this.data._ID}&CircleName=${CircleName}`
                common.goRoutePage(url, '', false, true)
              },
            })
          } else {
            common.goAuthPage(encodeURIComponent(this.pageUrl))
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
    scrollChangeHeader: function (e) {

      let opacity = (e.detail.scrollTop / 44) * 0.2
      let backgroundValue = common.hexToRgba('#ffffff', opacity)
      if (opacity < 2) {
        this.setData({
          backgroundValue,
        })
      }

      let headerHeight = this.data.headerHeight - (app.globalData.statusBarHeight + 44)
      if (e.detail.scrollTop > headerHeight) {
        this.setData({
          showHeader: true,
        })
      } else if (e.detail.scrollTop < headerHeight) {
        this.setData({
          showHeader: false,
        })
      }
      // e.detail = {scrollLeft, scrollTop, scrollHeight, scrollWidth, deltaX, deltaY}
    },
    getCircle: function () {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        ID: this.data._ID,
      }
      common.invokeAPI(`${this.domain}api/custom/Community/GetCircle`, postData, {
        successCallback: function (res) {
          if (res.m == 1 && res.d) {
            let resData = res.d
            let SharePhoto = common.formatImgUrl(resData.BackGroundImage, 750, 600, 3, 100, '_raw')

            resData.BackGroundImage = common.formatImgUrl(resData.BackGroundImage, 750, 600, 0, 100, '_raw')
            for (let i in resData.UserAvatars) {
              resData.UserAvatars[i] = common.formatImgUrl(resData.UserAvatars[i], 54, 54, 0, 100, '_raw')
            }
            for (let j in resData.CouponList) {
              resData.CouponList[j].Photo = common.formatImgUrl(resData.CouponList[j].Photo, 246, 70, 0, 100, '_raw')
            }
            for (let j in resData.BannerList) {
              resData.BannerList[j].Photo = common.formatImgUrl(resData.BannerList[j].Photo, 702, 136, 0, 100, '_raw')
            }
            _this.setData({
              circle: resData,
              shareData: {
                ShareTitle: resData.Name,
                SharePhoto,
              },
            }, () => {
              _this.getCircleCoupon()
            })

          }

        },
        errorCallback: function (res) {
          if (res.m == 0) {
            _this.setData({
              isCircleHas: false,
            })
            _this.getCircleList()
          } else {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          }
        },
      })

    },
    getCircleCoupon: function () {
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        ID: this.data._ID,
      }
      let _this = this
      common.invokeAPI(`${this.domain}api/custom/Community/GetCircleCoupon`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d
            for (let j in resData) {
              let src = resData[j].Photo ? resData[j].Photo : 'sp_mall/60/n9/fb/2b-7701-45da-98dd-9dca26864174.png'
              src = common.formatImgUrl(src, 196, 0, 3, 100, '_raw')
              resData[j].Photo = src
            }
            _this.setData({
              circleCouponList: resData,
            })
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    getCommunityContentList: function (first) {
      let _this = this
      if (_this.data.loading) { // 加载中
        return
      }
      if (_this.data.over) { // 加载完成
        return
      }
      _this.setData({
        loading: true,
        loadText: '正在加载中...',
      })
      if (!first) {
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
      }
      let pageIndex = _this.data.communityPageIndex
      let pageSize = _this.data.communityPageSize
      let circleId = _this.data._ID

      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        PageIndex: pageIndex,
        PageSize: pageSize,
        CircleID: circleId,
        TopicID: '',
      }
      common.invokeAPI(`${_this.domain}api/custom/Community/GetCommunityContentList`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res.d) {
            let resData = res.d
            // console.log("resdddddddd"+JSON.stringify(resData));
            if (resData == null || resData.length == 0) {
              if (first) {
                _this.setData({
                  loading: false,
                  loadText: '暂无数据',
                })
              } else {
                _this.setData({
                  loading: false,
                  loadText: '以上为全部',
                })
              }
              _this.data.over = true
            } else {
              for (var i in resData) {
                resData[i].UserAvatar = common.formatImgUrl(resData[i].UserAvatar)
                resData[i].OriginalPhoto = common.formatImgUrl(resData[i].OriginalPhoto, 345, 0, 3, 100, '_raw')
              }
              if (first) {
                if (resData.length > pageSize) {
                  _this.setData({
                    communityContentList: resData,
                    loading: false,
                    loadText: '',
                  })
                } else {
                  _this.setData({
                    communityContentList: resData,
                    loading: false,
                    loadText: '以上为全部',
                  })
                }
              } else {
                let communityContentList = _this.data.communityContentList.concat(resData)
                _this.setData({
                  communityContentList: communityContentList,
                  loading: false,
                })
              }
            }
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          _this.setData({
            loading: false,
            loadText: '',
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    getBtnIcon: function () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let _this = this
      common.invokeAPI(`${this.domain}api/custom/Community/GetBtnIcon`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d
            // console.log("btnIconnnnnnnnnnn" + JSON.stringify(resData));
            resData = common.formatImgUrl(resData, 260, 0, 3, 100, '_raw')
            _this.setData({
              btnIcon: resData,
            })
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    scrollToLower: function () {
      // console.log("this is to lower");
      let pageIndex = this.data.communityPageIndex
      this.setData({
        communityPageIndex: pageIndex + 1,
      })
      // console.log(this.data.communityPageIndex);
      this.getCommunityContentList(false)
    },
    gotoCouponList () {
      let id = this.data._ID
      wx.navigateTo({
        url: `/views/sns/circle/coupon/index?ID=${id}`,
        events: {
          acceptDataFromCoupon: ({
            id: _ID,
          }) => {
            this.setData({
              _ID,
            }, () => {
              this.getCircle()
            })
          },
        },
      })
      // common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/circle/coupon?ID=' + id);
    },
    joinCircle () {
      let _this = this
      this.checkUser().then((res) => {
        let isUser = res.IsUser
        if (!isUser) {
          _this.setData({
            isShowNoUser: true,
          })
        } else {
          let postData = {
            MallID: getApp().globalData.mallId,
            UID: common.getUid(),
            CircleID: _this.data._ID,
          }
          common.invokeAPI(`${_this.domain}api/custom/Community/JoinCircle`, postData, {
            successCallback: function (res) {
              if (res.m === 1) {
                // let j = "circle.IsJoin";
                //  _this.setData({
                //   [j]:true
                //  })
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '加入成功',
                })
                _this.getCircle()
              }
            },
            errorCallback: function (res) {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: res.e ? res.e : res.errMsg,
              })
            },
          })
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
    modifyCouponState: function (putId, CVIID, RemainCount) {
      let circleCouponList = this.data.circleCouponList
      circleCouponList.forEach(e => {
        if (e.PutID === putId) {
          e.IsCollect = true
          e.RemainCount = RemainCount
          e.CVIID = CVIID
        }
      })
      this.setData({
        circleCouponList: circleCouponList,
      })
    },
    collectCircleCouponData: function (e) {
      let _this = this
      let putId = e.currentTarget.dataset.putid
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        CircleID: _this.data._ID,
        PutID: putId,
      }
      common.invokeAPI(`${_this.domain}api/custom/Community/CollectCircleCoupon`, postData, {
        successCallback: function (res) {
          if (res.m === 1) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '领取成功',
            })
            _this.setData({
              isShowConfirm: false,
            })
            _this.getCircle()
            _this.modifyCouponState(putId, res.d, res.RemainCount)
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          _this.setData({
            isShowConfirm: false,
          })
        },
      })
    },
    collectCircleCoupon: function (e) {
      let _this = this
      this.checkUser().then((res) => {
        let isUser = res.IsUser
        if (!isUser) {
          _this.setData({
            isShowNoUser: true,
          })
        } else {
          this.setData({
            circleCouponEvent: e,
          })
          let isJoin = _this.data.circle.IsJoin
          if (!isJoin) {
            this.setData({
              isShowConfirm: true,
            })
          } else {
            _this.collectCircleCouponData(e)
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
    cancelJoinConfirm: function () {
      this.setData({
        isShowConfirm: false,
      })
    },
    cancelIsUser: function () {
      this.setData({
        isShowNoUser: false,
      })
    },
    gotoFeedback: function () {
      this.setData({
        isShowNoUser: false,
      })
      let mallid = getApp().globalData.mallId
      let url = `${getApp().globalData.domain}a/home/${mallid}/Feedback/List`
      common.goRoutePage(url)
    },
    confirmJoinCircleGetCoupon: function () {
      let e = this.data.circleCouponEvent
      this.collectCircleCouponData(e)
    },
    useCircleCoupon: function (e) {
      let cviid = e.currentTarget.dataset.cviid
      let mallid = getApp().globalData.mallId
      let url = `${getApp().globalData.domain}a/coupon/${mallid}/MyCoupon/Details?couponID=${cviid}`
      // console.log("urllllllllllllll" + url);
      common.goRoutePage(url)
    },
    gotoShare: function () {
      this.setData({
        beginShare: true,
      })
    },
    closepal: function () {
      this.setData({
        beginShare: false,
      })
    },
    gotoTopicDetail: function (e) {
      let id = e.currentTarget.dataset.id
      // console.log("iddddddddddddddddddddddd"+this.data.giftWebDomain + getApp().globalData.mallId + '/topic/aha?ID=' + id);
      common.goRoutePage(`${this.data.giftWebDomain + getApp().globalData.mallId}/topic/aha?ID=${id}`)
    },
    checkUser: function () {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(`${getApp().globalData.domain}api/custom/Community/CheckUser`, postData, {
          successCallback: function (res) {
            if (res.d) {
              let IsUser = res.d.IsUser
              resolve({ IsUser })
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res)
          },
        })
      })
    },
     // 获取分享信息
     getShareContent: function () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let _this = this
      common.invokeAPI(`${this.domain}api/custom/community/GetShareContent`, postData, {
        successCallback: function (res) {
          let shareData = { Title: '', Photo: '', NickName: '', UserName: '' }
          // 分享相关
          if (res.d) {
            shareData={...shareData,...res.d}
            if (!common.isNullOrEmpty(res.d.Photo)) {
              shareData.Photo = common.formatImgUrl(res.d.Photo, undefined, undefined, 3, 100, '_raw')
            }
          }
          _this.setData({
            publicShareData:shareData,
          })
        },
        errorCallback: function (res) {
        },
      })
    },
  })
)
