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
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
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
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let pid = options.pid
      let scid = options.scid
      //let title = options.t;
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

    getData() {
      let over = this.data.over
      let loading = this.data.loading
      let categoryOver = this.data.categoryOver
      if (over || loading) {
        return
      }
      if (!loading && !over) {
        if (!categoryOver) {
          this.getCategoryList()
        } else {
          this.getArticleList()
        }
      }
    },

    /**
     * 获取分类列表数据
     */
    getCategoryList: function() {
      let that = this
      let over = this.data.over
      let loading = this.data.loading
      let categoryOver = this.data.categoryOver
      let categoryData = this.data.categoryData
      let pid = this.data.pid
      let catePi = this.data.catePi
      let ps = this.data.ps
      let postData = {}
      postData.mallid = getApp().globalData.mallId
      postData.pid = pid
      postData.pi = catePi
      postData.ps = ps
      loading = true
      this.setData({
        loadText: '加载中',
      })
      common.invokeAPI(api.ApiRootUrl_Content + 'Category/GetList', postData, {
        successCallback: function(res) {
          let list = res.d.l
          let length = res.d.l.length
          let cam = res.d.cam
          let isdt = res.d.isdt
          let n = res.d.n
          categoryData.cam = cam
          categoryData.isdt = isdt
          categoryData.n = n
          if (common.isNullOrEmpty(categoryData.l)) {
            categoryData.l = []
          }

          for (var i in list) {
            if (cam == 0 || cam == 1) {
              list[i].img = common.formatImgUrl(list[i].p, 684, 347, 1, 80, 'jpg')
            } else {
              if (common.isNullOrEmpty(list[i].ps)) {
                list[i].img = common.formatImgUrl(list[i].p, 88, 88, 1, 80, 'jpg')
              } else {
                list[i].img = common.formatImgUrl(list[i].ps, 88, 88, 1, 80, 'jpg')
              }
            }
            categoryData.l.push(list[i])
          }
          if (cam == 2 || cam == 3) {
            categoryData.ltemp = that.sliceArray(categoryData.l, 2)
          }

          if (length < ps) {
            categoryOver = true
          }
          loading = false
          if (categoryOver) {
            // if (common.isNullOrEmpty(pid)) {
              //以上为全部
              over = true
              if (categoryData.l.length == 0) {
                that.setData({
                  hasNoDataText: true,
                  hasLoadingText: false,
                })
              }
              that.setData({
                loadText: '以上为全部',
              })
            // }
          }
          catePi++
          that.setData({
            categoryData: categoryData,
            loading: loading,
            categoryOver: categoryOver,
            over: over,
            catePi: catePi,
            title: n,
          })
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          that.getArticleList()
        },
      })
    },

    /**
     * 获取文章列表数据
     */
    getArticleList: function() {
      let that = this
      let over = this.data.over
      let loading = this.data.loading
      let categoryOver = this.data.categoryOver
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
      this.setData({
        loadText: '加载中',
      })
      common.invokeAPI(api.ApiRootUrl_Content + 'article/GetList', postData, {
        successCallback: function(res) {
          let list = res.d.l
          let length = res.d.l.length
          let c = res.d.c
          if (common.isNullOrEmpty(articleData.l)) {
            articleData.l = []
          }
          articleData.c = c
          for (var i in list) {
            if (c.com == 0 || c.com == 1) {
              list[i].img = common.formatImgUrl(list[i].p, 684, 347, 1, 80, 'jpg')
            } else if (c.com == 2) {
              if (common.isNullOrEmpty(list[i].ps)) {
                list[i].img = common.formatImgUrl(list[i].p, 150, 150, 1, 80, 'jpg')
              } else {
                list[i].img = common.formatImgUrl(list[i].ps, 150, 150, 1, 80, 'jpg')
              }
            } else if (c.com == 3) {
              if (common.isNullOrEmpty(list[i].pm)) {
                list[i].img = common.formatImgUrl(list[i].p, 330, 205, 1, 80, 'jpg')
              } else {
                list[i].img = common.formatImgUrl(list[i].pm, 330, 205, 1, 80, 'jpg')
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
            if (that.data.categoryData.l.length == 0 && articleData.l.length == 0) {
              that.setData({
                hasNoDataText: true,
                hasLoadingText: false,
              })
            }
            wx.hideLoading()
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
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : res.errMsg
          // });
          over = true;
          if (that.data.categoryData.l.length == 0) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false
            })
          }
          that.setData({
            loadText: "以上为全部"
          })
        }
      })
    },

    gotoList: function(e) {
      let scc = e.currentTarget.dataset.scc
      let ac = e.currentTarget.dataset.ac
      let id = e.currentTarget.dataset.id
      if (scc > 0) {
        let url = this.domain + 'a/content/' + getApp().globalData.mallId + '/category/list?pid=' + id + '&t=' + this.data.title
        common.goRoutePage(url)
        return
      }
      if (common.isNullOrEmpty(this.data.pid)) {
        if (scc > 0) {
          let url = this.domain + 'a/content/' + getApp().globalData.mallId + '/category/list?pid=' + id + '&t=' + this.data.title
          common.goRoutePage(url)
          return
        }
        if (ac > 0) {
          let url = this.domain + 'a/content/' + getApp().globalData.mallId + '/article/list?cid=' + id + '&t=' + this.data.title
          common.goRoutePage(url)
          return
        }
      } else {
        if (ac > 0) {
          let url = this.domain + 'a/content/' + getApp().globalData.mallId + '/article/list?scid=' + id + '&cid=' + this.data.pid + '&t=' + this.data.title
          common.goRoutePage(url)
          return
        }
      }
      let url = this.domain + 'a/content/' + getApp().globalData.mallId + '/category/list?pid=' + id + '&t=' + this.data.title
      common.goRoutePage(url)
    },

    gotoDetail: function(e) {
      let id = e.currentTarget.dataset.id
      let olu = e.currentTarget.dataset.olu
      let iol = e.currentTarget.dataset.iol
      let url
      if (iol) {
        url = olu
      } else {
        url = this.domain + 'a/content/' + getApp().globalData.mallId + '/article/detail?id=' + id + '&t=' + this.data.title
      }
      common.goRoutePage(url)
    },

    /*
     * 将一个数组分成几个同等长度的数组
     * array[分割的原数组]
     * size[每个子数组的长度]
     */
    sliceArray(array, size) {
      var result = []
      for (var x = 0; x < Math.ceil(array.length / size); x++) {
        var start = x * size
        var end = start + size
        result.push(array.slice(start, end))
      }
      return result
    },

    splitArr(array) {
      var result = new Array(2)
      result[0] = []
      result[1] = []
      for (var i in array) {
        if (i % 2 == 0) {
          result[0].push(array[i])
        } else {
          result[1].push(array[i])
        }
      }
      return result
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
    onReachBottom: function() {
      this.getData()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        title: this.data.title,
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.title,
      }
    },
  })
)
