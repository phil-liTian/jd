const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common')
import { getConfig, getRecommendCircle, getContentList } from '../../../../extra/apis/community/index'
import commonBehavior from '../../../../extra/components/commonBehavior'
Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/community/index',
        _signid: 0,
        _tit: '福利社',
      },
      swiperData: {
        PhotoInfoList: [],
        DisplayWidth: 750,
        DisplayHeight: 320,
        curMcwxSwiperIdx: 0,
        attr: { 'padding-left': '32rpx', 'padding-right': '32rpx' },
        swiperHeight: '320rpx',
        auto: false,
        play: false,
        playTime: 0,
      },
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      pullLoading: false,
      communityList: [],
      avatarList: [],
      contentList: [],
      topicList: [],
      pagination: {
        current: 1,
        pageSize: 6,
      },
      isIniting: false,
    },
    onLoad() {
      this.init()
      this.getShareContent()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.init()
    },
    /*  初始化 */
    init() {
      if (this.data.isIniting) {
        return
      }
      /* 重置数据 */
      this.data.communityList = []
      this.data.avatarList = []
      this.data.contentList = []
      this.data.isIniting = true
      this.data.pagination.current = 1
      /* 设置url */
      const { domain, mallId } = getApp().globalData
      const snsBaseUrl = `${domain}a/custom/${mallId}`
      this.setData({
        listUrl: `${snsBaseUrl}/circle/list`,
        communityUrl: `${snsBaseUrl}/circle/detail?ID=`,
        contentUrl: `${snsBaseUrl}/topic/aha?ID=`,
        myArticleUrl: `${snsBaseUrl}/circle/myArticle`,
      })
      /* 初始化数据 */
      Promise.all([this.getRecommendCircle(), this.getConfig(), this.getContentList()]).finally(() => {
        this.data.isIniting = false
        setTimeout(() => {
          this.setData({
            pullLoading: false,
          })
        }, 900)
      })
    },
    /* 获取配置 */
    async getConfig() {
      return await getConfig({}).then(res => {
        if (!res.d) {
          return
        }
        const { TopicList: topicList, BannerList: bannerList } = res.d
        this.setData({
          topicList: topicList || [],
          ['swiperData.PhotoInfoList']: bannerList?.map(n => ({
            Url: n.Link,
            Photo: this.dealWidthImage(n.Photo) || [],
          })),
        })
      })
    },
    async getContentList() {
      const {
        pagination: { current: PageIndex, pageSize: PageSize },
        contentList,
      } = this.data
      return getContentList({
        PageIndex,
        PageSize,
        UID: common.getUid(),
      }).then(res => {
        if (!res.d) {
          return
        }
        const list = res?.d || []
        this.setData({
          contentList: contentList.concat(
            list.map(n => ({
              ...n,
            })),
          ),
          isAllContent: list.length < PageSize,
        })
      })
    },
    getMore() {
      if (!this.data.isAllContent) {
        this.data.pagination.current += 1
        this.getContentList()
      }
    },
    /* 获取话题列表 */
    async getRecommendCircle() {
      return await getRecommendCircle({
        UID: common.getUid(),
      }).then(res => {
        if (!res.d) {
          return
        }
        const list = res.d || []
        this.setData({
          communityList: list?.map(n => ({
            ...n,
            /* 设置人数 */
            count: n.JoinCount > 9999 ? '9999+' : n.JoinCount,
          })),
          avatarList: list.slice(0, 4),
        })
      })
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

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      let shareData = this.data.shareData
      if (shareData) {
        return {
          title: shareData.Title || '话题',
          path: shareUrl,
          // imageUrl: shareData.Photo || '',
        }
      }
      return {
        title: '发现',
        path: shareUrl,
      }
    },
    //获取分享信息
    getShareContent: function() {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let _this = this
      common.invokeAPI(this.domain + 'api/custom/community/GetShareContent', postData, {
        successCallback: function(res) {
          let shareData = { Title: '', Photo: '', NickName: '', UserName: '' }
          //分享相关
          if (res.d) {
            shareData = { ...shareData, ...res.d }
            if (!common.isNullOrEmpty(res.d.Photo)) {
              shareData.Photo = common.formatImgUrl(res.d.Photo, undefined, undefined, 3, 100, '_raw')
            }
          }
          _this.setData({
            shareData,
          })
        },
        errorCallback: function(res) {},
      })
    },
  }),
)
