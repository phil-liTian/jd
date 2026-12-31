const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
let { domain } = app.globalData
import getMallInfo from '../../../../extra/extraUtils/getMallInfo'
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    statusBarHeight: 0,
    isShowShare: false,
    btnIcon: '',
    pageIndex: 1,
    pageSize: 5,
    loading: false,
    over: false,
    contentlist: [],
    hasLoadingText: false,
    hasNoDataText: false,
    isGoDetail: false,
    backgroundValue: 'rgba(255, 255, 255, 0)',
  },
  // 点击分享
  shareThis: function () {
    this.setData({
      isShowShare: true,
    })
  },
  // 点击关闭分享
  closeShare: function () {
    this.setData({
      isShowShare: false,
    })
  },
  // aha一下拍照
  ahaHandle: function () {
    let { TopicID, datalist } = this.data

    if (!common.isLogin()) {
      common.goAuthPage(encodeURIComponent(this.pageUrl))
      return
    }

    wx.chooseImage({
      count: 1,
      sizeType: ['compressed'],
      sourceType: ['album', 'camera'],
      success (res) {
        let url = `${domain}a/custom/${getApp().globalData.mallId}/topic/choosetopic?img=${encodeURIComponent(res.tempFiles[0].path)}&TopicID=${TopicID}&topicContext=${datalist.Name}`
        common.goRoutePage(url, '', false, true)
      },
    })
  },
  // 跳到UGC详情页
  viewDetail: function (e) {
    let { id } = e.currentTarget.dataset,
      url = `${domain}a/custom/${getApp().globalData.mallId}/topic/aha?ID=${id}`
    this.setData({
      isGoDetail: true,
      over: false,
      pageIndex: 1,
    }, () => {
      common.goRoutePage(url, '', false, true)
    })

  },
  onShow: async function () {
    let { isGoDetail } = this.data
    if (isGoDetail) {
      this.getContentList()
    }
    this.setData({
      mallInfo: await getMallInfo(),
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getTopicDetail(options)

    let { CircleID, TopicID } = options
    this.setData({
      CircleID,
      TopicID,
    }, () => {
      this.getContentList()
    })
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
  // 获取话题详情
  getTopicDetail: function ({ TopicID }) {
    let data = { MallID: getApp().globalData.mallId, ID: TopicID }
    common.invokeAPI(`${domain}api/custom/Community/GetTopic`, data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let { UserAvatars, BackGroundImage } = res.d
          UserAvatars.splice(3)
          UserAvatars.forEach((item, index, arr) => {
            arr[index] = common.formatImgUrl(item)
          })
          let datalist = { ...res.d, BackGroundImage: common.formatImgUrl(BackGroundImage, 750, 0, 3, 100, '_raw'), UserAvatars }
          this.setData({
            datalist,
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
  // 获取话题内容列表
  getContentList: function (options) {
    let { pageIndex, pageSize, CircleID, TopicID, over, loading, contentlist } = this.data,
      data = { MallID: getApp().globalData.mallId, UID: common.getUid(), PageIndex: pageIndex, PageSize: pageSize, CircleID, TopicID }


    if (loading || over) return
    this.setData({
      loading: true,
      loadText: '正在加载中..',
      hasLoadingText: true,
    })

    if (pageIndex == 1) {
      contentlist = []
    }

    common.invokeAPI(`${domain}api/custom/Community/GetCommunityContentList`, data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let data = res.d

          // 如果没有数据
          if (!data.length && pageIndex == 1) {
            this.setData({
              loading: false,
              hasNoDataText: true,
              hasLoadingText: false,
            })
            return
          }

          data.forEach((item, index, arr) => {
            arr[index].UserAvatar = common.formatImgUrl(item.UserAvatar)
            arr[index].OriginalPhoto = common.formatImgUrl(item.OriginalPhoto, 340, 0, 3, 100, '_raw')
          })

          // 数据已加载完
          if (data.length < pageSize) {
            contentlist.push(...data)
            this.setData({
              loading: false,
              over: true,
              contentlist,
              loadText: '以上为全部',
            })
            return
          }

          pageIndex++

          contentlist.push(...data)
          this.setData({
            contentlist,
            pageIndex,
            loading: false,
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
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    let { statusBarHeight } = app.globalData
    this.setData({ statusBarHeight })
    this.getBtnIcon()
  },
  // 获取aha一刻图标
  getBtnIcon: function () {
    let data = { MallID: getApp().globalData.mallId }
    common.invokeAPI(`${domain}api/custom/Community/GetBtnIcon`, data, {
      successCallback: (res) => {
        if (res && res.m == 1 && res.d) {
          let btnIcon = res.d ? common.formatImgUrl(res.d, 260, 0, 3, 100, '_raw') : ''
          this.setData({
            btnIcon,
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
  // 页面滚动控制navbar变化
  onPageScroll: function ({ scrollTop }) {
    let opacity = (scrollTop / 44) * 0.2,
      backgroundValue = common.hexToRgba('#ffffff', opacity)
    if (opacity < 2) {
      this.setData({
        backgroundValue,
      })
    }
    this.getContentList()
  },
  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    this.closeShare()
    let shareUrl = this.shareUrl
    let datalist = this.data
    let shareData = this.data.shareData
    if (shareData) {
      return {
        title: shareData.Title ? `#${shareData.NickName || 'i天地粉丝'}#${shareData.Title}` : datalist.Name,
        path: shareUrl,
        imageUrl: shareData.Photo || datalist.BackGroundImage,
      }
    }
    return {
      title: datalist.Name,
      path: shareUrl,
      imageUrl: datalist.BackGroundImage,
    }
  },
   // 获取分享信息
   getShareContent: function () {
    debugger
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
          shareData,
        })
      },
      errorCallback: function (res) {
      },
    })
  },
}))
