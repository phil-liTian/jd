const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      windowHeight: '',
      newList: [],
      loading: false,
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      hasCurrentData: false, //是否需要加在下一页
      pageSize: 10,
      pageIndex: 1,
      articleId: '',
    },

    onLoad: function() {
      var that = this
      that.getArticleID()

      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },
    //获取ArticleList
    getArticleID: function() {
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'YTC_NewStrange_ArticleID',
      }
      common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              that.setData({
                articleId: ConfigValue,
              })
              that.getArticleList()
            }
          }
        },
        errorCallback(err) {},
      })
    },
    //获取ArticleList
    getArticleList: function() {
      var that = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let postData = {
        cid: that.data.articleId,
        mallid: app.globalData.mallId,
        pi: that.data.pageIndex,
        ps: that.data.pageSize,
        scid: null,
        showArt: '1',
      }
      that.setData({
        loading: false,
      })
      var flag = false
      var loadTips = ''
      common.invokeAPI(app.globalData.domain + 'api/content/article/GetList', postData, {
        successCallback(res) {
          if (res.d) {
            let resList = res.d.l
            var pi = 1
            if (resList && resList.length > 0) {
              for (var i in resList) {
                if(!common.isNullOrEmpty(resList[i].ps)){
                  resList[i].ps = common.formatImgUrl(resList[i].ps, 300, 300, 1, 100, '_raw')
                }
                if(resList[i].iol){
                  resList[i].dataHref = resList[i].olu
                }else{
                  resList[i].dataHref = app.globalData.domain + 'a/content/' + app.globalData.mallId + '/article/detail?id=' + resList[i].ID + '&t=' + encodeURIComponent(resList[i].t)
                }
              }
              if (resList.length < that.data.pageSize) {
                flag = false
                loadTips = '以上为全部'
                pi = 1
              } else {
                flag = true
                loadTips = '正在加载中'
                pi = ++that.data.pageIndex
              }
              let list = that.data.newList.concat(resList)

              that.setData({
                loading: flag,
                newList: list,
                pageIndex: pi,
                loadText: loadTips,
              })
            } else {
              if (that.data.newList.length < 1) {
                that.setData({
                  hasLoadingText: false,
                  hasNoDataText: true,
                  loading: false,
                })
              }else{
                that.setData({
                  loading: false,
                  pageIndex: 1,
                  loadText: '以上为全部',
                })
              }
            }
          } else {
            if (that.data.newList.length < 1) {
              that.setData({
                hasLoadingText: false,
                hasNoDataText: true,
                loading: false,
              })
            }
          }

          wx.hideLoading()
        },
        errorCallback(err) {
          that.setData({
            hasNoDataText: true,
            loading: false,
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        },
      })
    },
    /**
     * 加载更多
     */
    loadMore: function() {
      console.log('loading: ' + this.data.loading)
      if (this.data.loading) {
        this.getArticleList()
      }
    },
  })
)
