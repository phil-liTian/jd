const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navbarHeight: getApp().globalData.statusBarHeight + 44 + 44,
      categoryData: {},
      articleData: {},
      title: '文章分类',
      loadText: '',
      hasLoadingText: true,
      hasNoDataText: false,
      catePi: 1,
      artiPi: 1,
      ps: 20,
      over: false,
      loading: false,
      categoryOver: false,

      curindex: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let pid = options.pid
      let scid = options.scid
      this.setData({
        pid: pid,
      })
      if (!common.isNullOrEmpty(scid)) {
        this.setData({
          scid: scid,
        })
      }
      this.getData()
    },

    getData () {
      let over = this.data.over
      let loading = this.data.loading
      if (over || loading) {
        return
      }
      if (!loading && !over) {
        this.getArticleList()
      }
    },

    /**
     * 获取文章列表数据
     */
    getArticleList: function () {
      let that = this
      let over = this.data.over
      let loading = this.data.loading
      let articleData = this.data.articleData
      let pid = this.data.pid
      let scid = this.data.scid
      let artiPi = this.data.artiPi
      let ps = this.data.ps
      let postData = {}
      postData.mallid = getApp().globalData.mallId
      postData.cid = pid
      postData.scid = scid
      postData.pi = artiPi
      postData.ps = ps
      loading = true

      postData = {
        MALLID:getApp().globalData.mallId,
        CID:pid,
        SCID:scid,
        PI:artiPi,
        PS:ps,
      }
      this.setData({
        loadText: '加载中',
      })
      common.invokeAPI(`${api.ApiRootUrl_Content}article/GetList`, postData, {
        successCallback: function (res) {
          let list = res.d.l
          let length = res.d.l.length
          let c = res.d.c
          if (common.isNullOrEmpty(articleData.l)) {
            articleData.l = []
          }
          articleData.c = c
          for (var i in list) {
            if (c.com == 0 || c.com == 1) {
              list[i].img = common.formatImgUrl(list[i].p, 684, 684, 1, 100, '_raw')
            } else if (c.com == 2) {
              if (common.isNullOrEmpty(list[i].ps)) {
                list[i].img = common.formatImgUrl(list[i].p, 150, 150, 1, 100, '_raw')
              } else {
                list[i].img = common.formatImgUrl(list[i].ps, 150, 150, 1, 100, '_raw')
              }
            } else if (c.com == 3) {
              if (common.isNullOrEmpty(list[i].pm)) {
                list[i].img = common.formatImgUrl(list[i].p, 330, 205, 1, 100, '_raw')
              } else {
                list[i].img = common.formatImgUrl(list[i].pm, 330, 205, 1, 100, '_raw')
              }
            }
            articleData.l.push(list[i])
          }
          if (c.com == 3) {
            articleData.ltemp = articleData.l
          }
          artiPi++
          if (length < ps) {
            over = true
            if (articleData.l.length == 0) {
              that.setData({
                hasNoDataText: true,
                hasLoadingText: false,
              })
            }
            that.setData({
              loadText: '以上为全部',
            })
          }
          loading = false
          that.setData({
            articleData: articleData,
            loading: loading,
            over: over,
            artiPi: artiPi,
          })
        },
        errorCallback: function (res) {
          over = true
          if (that.data.categoryData.l.length == 0) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
            })
          }
          that.setData({
            loadText: '以上为全部',
          })
        },
      })
    },

    gotoDetail: function (e) {
      let id = e.currentTarget.dataset.id
      let olu = e.currentTarget.dataset.olu
      let iol = e.currentTarget.dataset.iol
      let url
      if (iol) {
        url = olu
      } else {
        url = `${this.domain}a/content/${getApp().globalData.mallId}/article/detail?id=${id}&t=${this.data.title}`
      }
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.getData()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: this.data.title,
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.title,
      }
    },
  })
)
