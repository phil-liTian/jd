
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp(),
  { domain, statusBarHeight, windowHeight } = app.globalData;

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    isIphoneX: app.globalData.isIphoneX || false,
    txtInput: '', //搜索框內容
    isfocus: true, //是否聚焦
    showSearchPage: true, //显示搜索页面
    searchHistoryData: [], //搜索历史
    hotData: [],
    searchEnd: true, //搜索结果是否有商场
    btnName: '取消',
    btnHandleName: 'cancelHandle',
    isSearchHandle: false,
    nosearchdata: false,//搜索时候无数据展示	
    searchList: []
  },
  onShow: function () {
    let { isSearchHandle } = this.data;
    if (!isSearchHandle) {
      return;
    }
    let searchHistoryLocalData = common.getCookie('xcwyHistorySearchProducts') || '[]';
    searchHistoryLocalData = JSON.parse(searchHistoryLocalData);
    let { searchHistoryData } = this.data,
      totalData = this.mergeHandle(searchHistoryLocalData, searchHistoryData);
    if (totalData.length) {
      this.setData({
        searchHistoryData: totalData
      });
    }
  },
  onHide: function () {
    this.setData({
      txtInput: '',
      showSearchPage: true,
    })
  },
  onLoad: function () {
    this.getHotProducts();
    this.getHistoryProducts();
  },
  mergeHandle(searchHistoryLocalData, searchHistoryData) {
    let totalData = searchHistoryLocalData.concat(searchHistoryData);
    totalData.sort(function (a, b) {
      return b.LSearchTime - a.LSearchTime;
    });
    totalData = this.uniqueArr(totalData);
    totalData.splice(4);
    return totalData;
  },
  getHistoryProducts() {
    let data = { "Mallid": getApp().globalData.mallId, },
      searchHistoryData = common.getCookie('xcwyHistorySearchProducts') || '[]';

    searchHistoryData = JSON.parse(searchHistoryData);

    if (!common.isLogin()) {
      this.setData({
        searchHistoryData
      });
      return;
    }

    common.invokeAPI(domain + 'api/custom/XCWY/SearchKeys', data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let searchHistoryRequestData = res.d,
            requestKeys = [];
          searchHistoryRequestData.forEach((item) => {
            requestKeys.push(item.SearchKey);
          });

          requestKeys = [...new Set(requestKeys)];

          let totalData = this.mergeHandle(searchHistoryData, searchHistoryRequestData);

          this.setData({
            searchHistoryData: totalData
          });

          let filterData = totalData.filter((item) => {
            return !requestKeys.includes(item.SearchKey);
          });

          filterData.length && this.addSearchProduct(filterData);

        }
      },
      errorCallback(err) {
      }
    })
  },
  getHotProducts() {
    let data = { "Mallid": getApp().globalData.mallId };

    common.invokeAPI(domain + 'api/custom/XCWY/HotSearch', data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let hotData = res.d;
          if (hotData.length) {
            this.setData({
              hotData
            });
          }
        }
      },
      errorCallback(err) {
      }
    }
    )
  },
  uniqueArr: function (data) {
    let result = [],
      obj = {};
    for (let i of data) {
      if (!obj[i.SearchKey]) {
        result.push(i)
        obj[i.SearchKey] = 1;
      }
    }
    obj = null;
    return result;
  },
  //登录之后添加搜索的商品
  addSearchProduct: function (data) {
    if (!common.isLogin()) {
      return;
    }
    data = { SearchProducts: data, Mallid: getApp().globalData.mallId }

    common.invokeAPI(domain + 'api/custom/XCWY/AddHis', data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
        }
      },
      errorCallback(err) {
      }
    })
  },
  //输入框聚焦
  bindfocus: function () {
    this.setData({
      showSearchPage: true,
      searchEnd: true,
    })
  },
  // 输入框失去焦点
  bindblur: function () {
    this.setData({
      searchEnd: false,
    })
  },
  // 键盘输入触发
  bindinput: function (event) {
    let txtInput = event.detail.value;
    this.setData({
      txtInput
    }, () => {
      let { txtInput } = this.data;
      if (txtInput) {
        this.setData({
          btnHandleName: 'confirmHandle',
          btnName: '搜索'
        });
      } else {
        this.setData({
          btnHandleName: 'cancelHandle',
          btnName: '取消'
        })
      }
    })
  },
  // 点击完成触发
  bindconfirm: function () {
    this.confirmHandle();
  },
  confirmRealHandle: function (SearchKey) {
    let url = `${domain}a/shopping/${getApp().globalData.mallId}/searchresult/list?txtInput=${SearchKey}`,
      LSearchTime = new Date().getTime(),
      data = {
        SearchKey,
        LSearchTime
      };

    this.setData({
      isSearchHandle: true
    })

    //点击商品点击搜索记录
    this.addSearchProduct([data]);

    this.setHistoryProduct(data);
    common.goRoutePage(url);
  },
  confirmHandle: function () {
    let { txtInput } = this.data;
    txtInput && this.confirmRealHandle(txtInput);
  },
  //取消
  cancelHandle: function () {
    this.setData({
      txtInput: '',
      isfocus: false,
      showSearchPage: false,
    }, () => {
      wx.navigateBack({
        delta: 1
      })
    })
  },
  //清空搜索内容
  clearSearch: function () {
    this.setData({
      txtInput: '',
      isfocus: true,
      btnHandleName: 'cancelHandle',
      btnName: '取消',
      showSearchPage: true,
    })
  },
  //清空历史搜索
  clearHistory: function () {
    common.removeCookie('xcwyHistorySearchProducts');
    this.delHisSearchKey();
    this.setData({
      searchHistoryData: []
    })
  },
  //清空历史搜索记录
  delHisSearchKey: function () {
    let data = { Mallid: getApp().globalData.mallId };
    common.invokeAPI(domain + 'api/custom/XCWY/DelHisSearchKey', data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
        }
      },
      errorCallback(err) {
      }
    })
  },
  selectProductItem(e) {
    let { name } = e.currentTarget.dataset;
    this.confirmRealHandle(name);
  },
  //设置搜索历史商品
  setHistoryProduct: function ({ SearchKey, LSearchTime }) {
    let oldList = [],
      newList = [],
      item = { SearchKey, LSearchTime };

    const value = common.getCookie('xcwyHistorySearchProducts') || '[]';
    if (value) {
      oldList = JSON.parse(value);
    }

    oldList.forEach((item, index, arr) => {
      if (item.SearchKey == SearchKey) {
        arr.splice(index, 1)
      }
    });

    newList.push(item);

    oldList.length && newList.push(...oldList);

    newList.splice(4);

    common.setCookie('xcwyHistorySearchProducts', JSON.stringify(newList));
  }

}))
