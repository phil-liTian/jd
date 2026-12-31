const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    subId: {
      type: String,
      value: "",
      observer(newVal) {
        this.data.SubDataID = newVal
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {

    SubDataID: '',
    domain: getApp().globalData.domain,
    list: [],
    jifen: getApp().globalData.jifen,

    loadmsg: "加载中",


    shopList: [],


  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getShops () {
      this.setData({
        loading: true
      })
      var url = this.data.domain + 'api/custom/CustomControl/GetTabModuleShoppingList';
      let postData = {
        MallID: getApp().globalData.mallId,
        SubDataID: this.data.SubDataID
      };
      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          if (res.m == 1 && res.d != null && res.d.length > 0) {
            this.setData({
              loadmsg: "以上为全部",
            })

            var list = this.data.shopList;
            for (var i = 0; i < res.d.length; i++) {
              var data = res.d[i];
              var urlold = "i1.mallcoo.cn/";
              var url = data.Image;
              if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length);
              }
              data.img = common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg');
              data.pageurl = this.data.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID
              list.push(data);
            }
            this.setData({
              shopList: list,


            })
            wx.hideLoading()
          } else {
            let loadmsg;
            loadmsg = "暂无数据";
            this.setData({
              loadmsg: loadmsg,
            })
          }

        },
        errorCallback: (res) => {
          w_this.setData({
            loadmsg: ""
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      })
    },
  },

  ready() {
    this.getShops()
  },
})
