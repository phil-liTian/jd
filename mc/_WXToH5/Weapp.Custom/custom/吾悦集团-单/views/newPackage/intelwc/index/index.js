const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // navigationBarHeight: app.globalData.statusBarHeight + 44,
      // windowHeight: app.globalData.windowHeight,
      scrollHeight: app.globalData.windowHeight - (app.globalData.statusBarHeight + 44),
      isShow: true,
      istaped: '0',
      hasNoDataText: false, //显示无数据文案
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      zndatas: [
        {
          index: 0,
          itext: '默认',
        },
        {
          index: 1,
          itext: '空闲男卫生间',
        },
        {
          index: 2,
          itext: '空闲女卫生间',
        },
        {
          index: 3,
          itext: '空闲母婴室',
        },
        {
          index: 3,
          itext: '空闲第三卫生间',
        },
      ],
      toiletList: {},
      configValue: '',
    },
    onPullDownRefresh: function() {
      var that = this
      that.getIntelligentToiletList()
      //需要对下拉高度进行判断
      wx.stopPullDownRefresh()
    },
    //点击排序
    sortclick: function() {
      this.setData({
        isShow: false,
      })
    },
    //取消
    canceltap: function() {
      this.setData({
        isShow: true,
      })
    },
    //tab切换
    tabexchange: function(e) {
      var that = this
      that.setData({
        istaped: e.currentTarget.dataset.index,
      })
      setTimeout(function() {
        that.setData({
          isShow: true,
        })
        that.getIntelligentToiletList()
      }, 800)
    },
    onLoad: function() {
      var that = this
      that.getIntelligentToiletList()
      that.getToiletGoHere()
    },
    //获取 WC
    getIntelligentToiletList: function() {
      var that = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      that.setData({
        loading: false,
      })

      let postData = {
        MallID: app.globalData.mallId,
        Order: that.data.istaped,
      }

      common.invokeAPI(app.globalData.domain + 'api/custom/TnWy/GetIntelligentToiletListMethodNew', postData, {
        successCallback(res) {
          if (res.d) {
            let resList = res.d
            if (resList && resList.length > 0) {
              that.setData({
                toiletList: resList,
                loadText: '',
              })
            } else {
              if (that.data.toiletList.length < 1) {
                that.setData({
                  hasLoadingText: false,
                  hasNoDataText: true,
                  loading: false,
                })
              } else {
                that.setData({
                  loadText: '',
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
        errorCallback() {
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

    //获取地图地址
    getToiletGoHere: function() {
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'Toilet_GoHere',
      }
      common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              //  var gohref = ConfigValue.replace("{1}", toiletid);
              that.setData({
                configValue: ConfigValue,
              })
            }
          }
        },
        errorCallback() {},
      })
    },

    goToilet: function(e) {
      let toiletid = e.currentTarget.dataset.id
      let gohref = this.data.configValue.replace('{1}', toiletid)
      gohref = gohref.replace('{1}', toiletid)
      common.goRoutePage(gohref)
    },
  })
)
