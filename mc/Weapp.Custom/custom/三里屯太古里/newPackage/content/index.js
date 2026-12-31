const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
var $mid = getApp().globalData.mallId
var $Domain_custom_WebSite = `${getApp().globalData.domain}a/custom/`

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    title: '太新鲜',
    categoryData: {},
    articleData: {},
    loadText: '',
    hasLoadingText: true,
    hasNoDataText: false,
    artiPi: 1,
    ps: 20,
    over: false,
    loading: false,
    gifarr: ['https://i1.mallcoo.cn/sp_mall/68q8239f-5a44-4be6-80f9-c07e34dcf63d.gif', 'https://i1.mallcoo.cn/sp_mall/6fq82152-ce12-4b15-b484-7ed7de3b37f1.gif'],  // 首页切换图
    gifImage: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let cid = options.cid
    if (!common.isNullOrEmpty(cid)) {
      this.setData({
        cid: cid,
      })
    }
    let scid = options.scid
    if (!common.isNullOrEmpty(scid)) {
      this.setData({
        scid: scid,
      })
    }

    let showArt = options.showart
    if (!common.isNullOrEmpty(showArt)) {
      this.setData({
        showArt: showArt,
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

  // 获取头图
  gethdpic () {
    let self = this
    // 根据时间切换gift
    var date = new Date().getHours()
    if (date >= 6 && date <= 18) {
      self.setData({
        gifImage: self.data.gifarr[0],
      })
    } else {
      self.setData({
        gifImage: self.data.gifarr[1],
      })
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
    let cid = this.data.cid
    let scid = this.data.scid
    let artiPi = this.data.artiPi
    let pi = this.data.pi
    let ps = this.data.ps
    let showArt = this.data.showArt
    let postData = {}
    postData.mallid = getApp().globalData.mallId
    postData.cid = cid
    postData.scid = scid
    postData.pi = pi
    postData.ps = ps
    postData.pi = artiPi
    postData.showArt = showArt
    loading = true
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
          list[i].img = common.formatImgUrl(list[i].p, 540, 360, 1, 100, '_raw')
          list[i].pt = list[i].pt.substring(5, 10).replace('-', '.')
          articleData.l.push(list[i])
        }
        artiPi++

        if (length < ps) {
          if (articleData.l.length == 0) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
              over: true,
            })
          }
          that.setData({
            loadText: '',  // 以上为全部隐藏用图片代替
            over: true,
            loading: true,
          })
        } else {
          over = false
          loading = false
        }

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
          loadText: '',  // 以上为全部隐藏用图片代替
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
      url = `${$Domain_custom_WebSite + $mid}/TGL/wdetail?id=${id}&t=${encodeURIComponent(this.data.title)}`
    }
    common.goRoutePage(url)
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.gethdpic()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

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

  },
}))