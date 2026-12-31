//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');
const _domain = `${getApp().globalData.domain}`

Component({
  properties: {
    BgColor: {
      type: String,
      value: '',
      observer: function(newval) {
        this.setData({
          BgColor: newval,
        })
      },
    }
  },
  data: {
    BgColor: ''
  },
  lifetimes: {
    ready() {
      this.setData({ jifen: getApp().globalData.jifen })
      this.loadfuc();
    },
  },
  methods: {
    loadfuc() {
      this.getPinTuanList()
    },
    
    
    //获取拼团列表
    getPinTuanList: function () {
      let self = this;
      let url = api.ApiRootUrl_Shopping + '/Group/Index?_mid=' + getApp().globalData.mallId + "&maxSize=6"
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          let data = res.d;
          if (data != null) {
            if (data.GroupItems != null && data.GroupItems.length > 0) {
              var urlold = 'i1.mallcoo.cn/'
              data.Title = common.isNullOrEmpty(data.Title) ? "超值拼团" : data.Title;
              data.SubTitle = common.isNullOrEmpty(data.SubTitle) ? "省钱省时限时拼" : data.SubTitle;
              for (let i in data.GroupItems) {
                let item = data.GroupItems[i];
                var goUrl = _domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + item.ProductID + '&GAID=' + item.GAID + '&propertyValueIds=' + item.PropertyValueIds
                var url = item.PhotoDefault;
                if (url.indexOf(urlold) != -1) {
                  url = url.substring(url.indexOf(urlold) + urlold.length)
                }
                item.goUrl = goUrl;
                item.PhotoDefault = common.formatImgUrl(url, 218, 218, 0, 100, 'jpg', 1);
                item.JoinCountStr = item.JoinCount;
                if (item.JoinCount > 9999 && item.JoinCount < 100000) {
                  item.JoinCountStr = parseInt(item.JoinCount / 10000) + "W+";
                } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
                  item.JoinCountStr = parseInt(item.JoinCount / 10000) + "W+";
                } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
                  item.JoinCountStr = parseInt(item.JoinCount / 10000) + "W+";
                }
              }

              self.setData({
                pinTuanData: data
              })
            }
          }
        }, errorCallback: function (res) {

        },
      }
      )
    },

    getMorePinTuan: function () {
      let url = _domain + 'a/shopping/' + getApp().globalData.mallId + '/pintuan/aggregation?title=' + this.data.pinTuanData.Title;
      common.goRoutePage(url)

    },

    eventhandle: function (e) {
      var b = e.detail.scrollLeft / (e.detail.scrollWidth - wx.getSystemInfoSync().windowWidth)
      var categoryLineMove = b * 32
      this.setData({
        categoryLineMove: categoryLineMove,
      })
    },
    // 跳转
    redirectTo: function (e) {
      let url = e.currentTarget.dataset.url
      //一级页redirectTo
      if (url == this.data.tabbarList[1].src) {
        common.goRoutePage(url, 'redirectTo')
      } else {
        common.goRoutePage(url)
      }
    },
    
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },

  },
})