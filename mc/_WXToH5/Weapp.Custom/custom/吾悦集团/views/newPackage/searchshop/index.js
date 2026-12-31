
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
    searchEnd: true, //搜索结果是否有商场
    cancleName: '取消',
    nosearchdata: false,//搜索时候无数据展示	
    searchList: []
  },
  onShow: function (options) {
    this.searchHistoryList();
  },
  onHide: function () {
    this.setData({
      txtInput: '',
      showSearchPage: true,
    })
  },
  onLoad: function () {
    this.getShops();

  },
  getShops() {
    let data = { "groupId": getApp().globalData.groupId },
      groupmalls = common.getCookie('xcwyGroupMalls') || '[]';

    groupmalls = JSON.parse(groupmalls);

    if (groupmalls.length) {
      this.setData({
        mallShops: groupmalls
      });
      return;
    }

    common.invokeAPI(domain + 'api/custom/XCWY/GroupMalls', data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let mallShops = res.d;
          this.setData({
            mallShops
          });
        }
      },
      errorCallback(err) {
      }
    }
    )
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
      txtInput: txtInput,
      searchList: []
    })
    this.debounce(this.suggestJS, 600);
    //this.suggestJS();

  },
  debounce: function (fn, wait) {
    let timer = null;
    timer && clearTimeout(timer);
    timer = setTimeout(fn, wait);
  },
  // 点击完成触发
  bindconfirm: function () {
    this.reachBtn();
  },
  //取消
  cancel: function () {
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
      showSearchPage: true,
      searchEnd: true,
    })
    // this.bindfocus()
  },
  //清空历史搜索
  clearHistory: function () {
    wx.removeStorage({
      key: 'shopsListOld',
      success: () => {
        this.searchHistoryList();
      }
    })
  },
	/**
   *确认按钮
   */
  reachBtn: function () {
    this.suggestJS();
  },
	/**
   * 查询搜索结果
   */
  suggestJS: function () {
    let { txtInput, mallShops, list = [],mallshopList} = this.data;

    if (!txtInput) {
      this.searchHistoryList();
      return;

    }
    txtInput = txtInput.replace(/(^\s*)|(\s*$)/g, ""); //清空输入文本的两侧空格
    if(!mallshopList){
      mallshopList=[]
      mallShops.forEach(x=>{
        x.list.forEach(k=>{
          k.list.forEach(l=>{
            mallshopList.push(l);
          })
        })
      })
      this.setData({
        mallshopList:mallshopList
      })
    }
    
    list= mallshopList.filter(x=>{
       return  x.MallName.indexOf(txtInput)>=0
      })

    this.setData({
      searchList: list,
      nosearchdata: list.length ? false : true
    })
  },
  selectCityItem(e) {
    let { mallid, mallname } = e.currentTarget.dataset;
    this.setHistoryShop({ id: mallid, name: mallname });
    this.changeMallId(mallid);
  },
  changeMallId: function (mallId) {
    let url = `${domain}a/home/${mallId}`;

    common.setCookie('selectMallId', mallId)
    common.setCookie('c_selectMallId', mallId, 1)
    common.removeCookie('cancelSelectMallId')

    wx.navigateTo({
      url: '/pages/index/index?q=' + encodeURIComponent(url),
    })
  },
  /**
   * 将搜索结果保存到本地
   */
  setLocalShopSearch: function (e) {
    let oldList = [],
      newList = [],
      { mallid, mallname } = e.currentTarget.dataset,
      item = { mallid, mallname };

    const value = wx.getStorageSync('shopsListOld');
    if (value) {
      oldList = JSON.parse(value);
    }

    let bool = oldList.some((item) => {
      return item.mallid == mallid
    })
    !bool && newList.push(item);

    oldList.splice(5);

    oldList.length && newList.push(...oldList);

    wx.setStorage({
      key: 'shopsListOld',
      data: JSON.stringify(newList),
    });
    this.setHistoryShop({ id: mallid, name: mallname });
    this.changeMallId(mallid);

  },
  //设置历史访问广场
  setHistoryShop: function ({ id, name }) {
    let oldList = [],
      newList = [],
      item = { id, name };

    const value = wx.getStorageSync('shopsListHistory');
    if (value) {
      oldList = JSON.parse(value);
    }

    let bool = oldList.some((item) => {
      return item.id == id
    })
    !bool && newList.push(item);

    oldList.length && newList.push(...oldList);

    newList.splice(4);

    wx.setStorage({
      key: 'shopsListHistory',
      data: JSON.stringify(newList),
    })

  },
	/**
   * 查询搜索记录
  */
  searchHistoryList: function () {
    let value = wx.getStorageSync('shopsListOld');
    this.setData({
      searchHistoryData: value ? JSON.parse(value) : [],
    });
  }
}))
