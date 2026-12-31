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
      windowHeight: app.globalData.windowHeight,
      scrollHeight: app.globalData.windowHeight - (app.globalData.statusBarHeight + 44),
      istoggle: false, //是否折叠
      islook: false, //查看小票
      hasNoDataText: false, //显示无数据文案
      isShow: true,
      istaped: '0',
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      ConsumeDetails: null,
      ConsumeShopList:[],
      isimgtoggle:false
    },
    //展开收起
    togclick: function() {
      var value = !this.data.istoggle
      this.setData({
        istoggle: value,
      })
    },
    //查看小票
    lookbtn: function() {
      var url = this.data.ConsumeDetails.Other;
      console.log(url);
      if (url.startsWith("http")) {
        wx.previewImage({
          current: ''+url+'', // 当前显示图片的http链接
          urls: [''+url+''] // 需要预览的图片http链接列表
        })
      }
      
    },
    closepop: function() {
      this.setData({
        islook: false,
      })
    },
    onLoad: function(options) {
      var that = this
      that.getConsumeDetails(options.tradeID);
    },

    getConsumeDetails: function(tradeID) {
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
        UID: common.getUid(),
        TradeID:tradeID
      }

      common.invokeAPI(app.globalData.domain + 'api/custom/Point/QueryConsumeDetails', postData, {
        successCallback(res) {
          if (res.d) {
            let resList = res.d
            if (resList) {
              var loadmeg='';
              if (resList.ConsumeSkuList==null||resList.ConsumeSkuList.length==0) {
                that.setData({
                  ConsumeDetails: resList,
                  loadText: '空空如也哦...'
                })
              }else 
              {
                that.setData({
                  ConsumeDetails: resList,
                  istoggle:!that.data.istoggle,
                  loadText: loadmeg,
                  ConsumeShopList:resList.ConsumeSkuList,
                  isimgtoggle:resList.Other!=null&&resList.Other.startsWith("http")
                })
                console.log(that.data.isimgtoggle);
              }            
            } else {
                that.setData({
                  hasLoadingText: false,
                  hasNoDataText: true,
                  loading: false,
                })
            }
          } else {
            that.setData({
              hasLoadingText: false,
              hasNoDataText: true,
              loading: false,
            })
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
        }
      })
    }
  })
)
