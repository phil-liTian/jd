//const { lastRun } = require('gulp');
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const _domain = `${getApp().globalData.domain}`
const baseBehavior = require('../../utils/behavior/baseBehavior.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    ua_page: {
      type: String,
      value: '',
    },
    idx: {
      type: Number,
      value: 0,
    },
  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],

  data: {
    dtoData: {
      isShowShopList: false,
      showShopTitle: '品牌推荐',
      dtolist: [],
      shopCount: 0,
    },
  },
  methods: {
    loadfuc: function() {
      this.getdtoList()
    },
    goshoplist: function() {
      var url = _domain + 'a/shopping/' + getApp().globalData.mallId + '/product/shoplist?parentName=' + this.data.dtoData.showShopTitle
      common.goRoutePage(url)
    },
    getdtoList: function() {
      let self = this
      var url = api.ApiRootUrl_Shopping + 'shop/getshowshopList?_mid=' + getApp().globalData.mallId + '&ps=8'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null && res.d.ShowShopConfigModelList != null && res.d.ShowShopConfigModelList.length > 0) {
              var data = res.d
              var urlold = 'i1.mallcoo.cn/'
              for (var i = 0; i < data.ShowShopConfigModelList.length; i++) {
                var dataitem = data.ShowShopConfigModelList[i]
                dataitem.ShopName = common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
                var gourl = _domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&shopID=' + dataitem.ShopID
                if (common.isNullOrEmpty(dataitem.ShopLogo)) {
                  dataitem.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png'
                } else {
                  var url = dataitem.ShopLogo
                  if (url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  dataitem.ShopLogo = common.formatImgUrl(url, 200, 100, 0, 100, 'jpg', 1)
                }
                if (dataitem.LinkType == 1) {
                  gourl = `${_domain}a/custom/${getApp().globalData.mallId}/foodorder/index?id=${dataitem.ShopID}`
                }
                dataitem.gourl = gourl
              }
              var title = '品牌推荐'
              if (!common.isNullOrEmpty(res.d.ShowShopTitle)) {
                title = res.d.ShowShopTitle
              }
              self.setData({
                dtoData: {
                  isShowShopList: data.IsShowShopList,
                  showShopTitle: title,
                  dtolist: data.ShowShopConfigModelList,
                  shopCount: res.d.ShowShopCount,
                },
              })
            }
          },
        }
      )
    },
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
  },
  lifetimes: {
    ready() {
      this.loadfuc()
    },
  },
})
