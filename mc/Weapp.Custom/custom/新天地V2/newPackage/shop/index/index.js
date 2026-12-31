// views/shop/list/index.js
const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js")
const app = getApp();

var $mid = 0;//10008;
var $Domain_Home_API = "";//'https://m-t.mallcoo.cn/api/home/';
var $Domain_Home_WebSite = "";//'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = "";//'https://m-t.mallcoo.cn/a/map/';

//顶部切换数据
const defaultNavData = [{
  type: 'floor',
  title: '楼层',
  defaultTitle: '楼层',
  iconName: 'Siconv2-floor',
  eventName: 'getFloorData',
  selected: false,
  scsaeventKey: 24
}, {
  type: 'cate',
  title: '分类',
  defaultTitle: '分类',
  iconName: 'Siconv2-allpos',
  eventName: 'getCateData',
  selected: false,
  scsaeventKey: 22
}, {
  type: 'sort',
  title: '默认排序',
  defaultTitle: '默认排序',
  iconName: 'Siconv2-sort',
  eventName: 'getSortData',
  selected: false,
  scsaeventKey: 20
}];

//默认数据类型
const dataAttrObj = {
  windowHeight: '',
  hiddenShopWrap: false, //是否隐藏内容主体
  hiddenHispanel: true, //是否隐藏搜索
  hiddenSeachRecording: true, //是否隐藏查询记录
  hiddenFloorBox: true, //是否隐藏楼层弹窗框
  hiddenCateBox: true, //是否隐藏分类弹窗框
  hiddenSortBox: true, //是否隐藏排序弹窗框
  hiddenMask: true, //是否隐藏遮罩层
  //hasMapShow: false,
  mapbarStyle: '',
  mapUrl: '',
  focus: false,  //搜索框是否获取焦点
  key: '', // 默认搜索值
  blockID: null,  // 初始街区
  floorID: null,  // 初始楼层
  categoryID: 0,  // 初始业态
  orderField: 1,  // 初始排序
  searchHistoryData: [], //历史记录数据
  searchListData: [], //搜索结果数据
  onlyFloorData: [], //无街区数据
  firColData: [],  // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  cateData: [],  // 分类数据
  sortData: [], // 默认排序数据
  shopList: [],
  pageIndex: 1,
  pageSize: 10,
  navBarData: JSON.parse(JSON.stringify(defaultNavData)),  //顶部NavBar数据
  loadText: '', //加载提醒文案
  loading: true, //是否开启加载
  hasLoadingText: true, //显示加载提示文案
  hasNoDataText: false, //显示无数据文案
  scrollTop: 0,   //滚动条置顶,
}

//Page Build
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: JSON.parse(JSON.stringify(dataAttrObj)),

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) { },

  //关闭窗口,重置数据
  onHide: function () {
    setTimeout(() => {
      this.setData({
        ...JSON.parse(JSON.stringify(dataAttrObj))
      });
    }, 150)
  },

  onShow: function () {
    //重置数据
    var that = this;
    //MallID
    $mid = this.mallId;
    //WebSite
    $Domain_Home_API = this.domain + 'api/home/';//home_api;
    $Domain_Home_WebSite = this.domain + 'a/home/';//home_website;
    $Domain_Map_WebSite = this.domain + 'a/map/';//map_website;

    //初始数据为空
    this.setData({
      mapUrl: $Domain_Map_WebSite + $mid,
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44
    });

    //设置默认分类
    if (this.options.cid) {
      this.setData({
        categoryID: this.options.cid
      })
    }
    //设置默认街区
    if (this.options.bid) {
      this.setData({
        blockID: this.options.bid
      })
    }
    //设置默认搜索值
    if (this.options.key) {
      this.setData({
        key: decodeURI(that.options.key)
      })
    }
    this.getRecommend();
    //加载数据
    if (this.data.categoryID == 0) {
      this.getData();
    } else {
      this.getCateData(() => {  //加载指定分类数据
        this.filterCatekey(this.data.categoryID);
      })
    }
    wx.createSelectorQuery().select('#hd_nav1').boundingClientRect((rect) => {
      if (rect && rect.height) {
        this.setData({
          showBoxTopStyle: `top: ${rect.height}px;`
        })
      }
    }).exec()
  },
  gotoPageSelf: function (e) {
    let { url, id, name } = e.currentTarget.dataset;
    let { ahaRelease } = this.options;

    if (Boolean(ahaRelease)) {
      common.setCookie('getShopName', JSON.stringify({ id, name }));
      wx.navigateBack();
    } else {
      common.goRoutePage(url, '', false, true);
    }
  },
  /**
   * 加载更多
   */
  loadMore: function () {
    if (this.data.loading) {
      this.getData();
    }
  },

  /**
   * 加载商户数据
   */
  getData: function () {
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })

    var that = this;

    var postData = {
      MallID: $mid,
      BlockID: this.data.blockID,
      FloorID: this.data.floorID,
      CategoryID: this.data.categoryID,
      Key: this.data.key,
      OrderField: this.data.orderField,
      pageIndex: this.data.pageIndex,
      pageSize: this.data.pageSize
    }

    this.setData({
      loading: false
    })

    common.invokeAPI($Domain_Home_API + 'shop/GetList', postData, {
      successCallback: function (res) {
        var hasMap = res.d.HasMap;

        // if (hasMap) {
        //   that.setData({
        //     hasMapShow: true,
        //     mapbarStyle: 'margin-right: 130rpx'
        //   })
        // } else {
        //   that.setData({
        //     mapbarStyle: 'margin-right: 40rpx'
        //   })
        // }

        var result = res.d.ShopList; //商户数据

        if (result != null && result.length > 0) {

          if (result.length < that.data.pageSize) {
            var flag = false,
              tips = '以上为全部';
          }
          else {
            var flag = true,
              tips = '正在加载中...';
          }

          for (var i = 0; i < result.length; i++) {
            if (hasMap) {
              result[i].iconAddress = 'Siconv2-address';
              var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
              result[i].mapURL = $Domain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
            }
            if (result[i].ShopMode == 2) {
              result[i].iconAddress = '';
            }
            result[i].dataHref = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID + '&t=' + encodeURIComponent(result[i].Name);
            if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
              result[i].pInfo = result[i].PromotionInfo.split('<br />');
            }
            if (result[i].Logo) {
              result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160);
            } else {
              result[i].logoURL = 'https://res.mallcoo.net/custom_mini/10763/images/shop-default.png';
            }
          }

          var list = that.data.shopList.concat(result);
          var pageIndex = ++that.data.pageIndex;

          that.setData({
            shopList: list,
            pageIndex: pageIndex,
            loading: flag,
            loadText: tips
          })
          wx.hideLoading()
        } else {
          that.setData({
            hasLoadingText: false,
            hasNoDataText: true,
            loading: false,
          })
          wx.hideLoading()
        }
      },
      errorCallback: function (res) {
        that.setData({
          hasNoDataText: true,
          loading: false,
        })
        wx.hideLoading();
        wx.showToast({
          icon: "none",
          image: "https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png",
          title: '加载超时',
        })
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },

  /**
   * 显示搜索内容
   */
  showHispanel: function () {
    this.setData({
      hiddenShopWrap: true,
      hiddenHispanel: false,
      focus: true,
    })
    this.searchHistoryList();
  },

  /**
   * 显示主体内容
   */
  showShopWrap: function () {
    this.setData({
      hiddenShopWrap: false,
      hiddenHispanel: true,
    })
  },

  /**
   * 查询搜索记录
  */
  searchHistoryList: function () {
    var that = this;
    try {
      const value = wx.getStorageSync('shopSearch' + $mid)
      if (value) {
        that.setData({
          searchHistoryData: JSON.parse('[' + value + ']'),
        })
      } else {
        that.setData({
          searchHistoryData: []
        })
      }
    } catch (e) {
      console.log(e)
    }
  },

  /**
   * 删除搜索记录
   */
  removeLocalShop: function () {
    var that = this;
    wx.showModal({
      title: '提示',
      content: '确认要删除全部搜索记录么？',
      success(res) {
        if (res.confirm) {
          wx.removeStorage({
            key: 'shopSearch' + $mid,
            success: function (res) {
              that.searchHistoryList();
            }
          })
        } else if (res.cancel) {
          console.log('用户点击取消')
        }
      }
    })

  },
  inputSearch: function (e) {
    this.setData({
      key: e.detail.value
    })
    this.suggestJS();
  },

  /**
   * 查询搜索结果
   */
  suggestJS: function (str) {
    var that = this;

    if (typeof str != undefined && !common.isNullOrEmpty(str)) {
      var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, "")); //清空输入文本的两侧空格
    } else {
      var v = this.data.key;
    }

    if (v != '') {
      this.setData({
        hiddenSeachRecording: false
      })
    } else {
      this.setData({
        hiddenSeachRecording: true
      })
      this.searchHistoryList();
      return;
    }

    var postData = {
      MallID: $mid,
      Key: v,
      pageIndex: 1,
      pageSize: 10
    }

    common.invokeAPI($Domain_Home_API + 'shop/GetListSearch', postData, {
      successCallback: function (res) {
        that.setData({
          hiddenShopWrap: true, //是否隐藏内容主体
          hiddenHispanel: false, //是否隐藏搜索
        })

        if (res != null && res.d != null && res.d.length > 0) {
          var result = res.d;
          for (var i = 0; i < result.length; i++) {
            result[i].Address = (!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') + (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '') + ' ' + (!common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : '');
            result[i].dataURL = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID;
          }
          that.setData({
            searchListData: result
          })
        }
        common.saAddEventArg(`${JSON.stringify({ "eventKey": "26", "eventData": { "key_word": v, "result_number": res && res.d ? res.d.length : 0 } })}`)
      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },

  /**
   * 将搜索结果保存到本地
   */
  setLocalShopSearch: function (e) {
    var listOld = [];
    var listNew = [];

    try {
      const value = wx.getStorageSync('shopSearch' + $mid);
      if (value) {
        listOld = JSON.parse('[' + value + ']');
      }

      var id = e.currentTarget.dataset.id,
        name = e.currentTarget.dataset.name,
        subcategory = e.currentTarget.dataset.subcategory,
        address = e.currentTarget.dataset.address,
        url = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + id;

      var itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","address":"${address}","url": "${url}"}`;

      listNew.push(JSON.parse(itemStr));
      if (listOld.length) {
        for (var i in listOld) {
          if (listOld[i].id == id) {
            return;
          }
          listNew.push(listOld[i]);
          if (i >= 9) {
            return false;
          }
        }
      }
      var str = JSON.stringify(listNew);
      wx.setStorage({
        key: 'shopSearch' + $mid,
        data: str.substr(1).substr(0, str.length - 2),
      })
    } catch (e) {
      console.log(e)
    }
  },

  /**
   * 初始数据状态
   */
  resetDataStatus: function () {
    this.setData({
      pageIndex: 1,
      loadText: '',
      loading: true,
      shopList: [],
      hasLoadingText: true,
      hasNoDataText: false,
    })
  },

  /**
   * 切换顶部选项卡
   */
  selectedNavMenu: function (e) {
    var data = [];
    var type = e.currentTarget.dataset.type;

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == type) {
        item.selected = true;
      } else if (item.title == item.defaultTitle) {
        item.selected = false;
      }
    })
    data = this.data.navBarData;
    this.setData({
      navBarData: data
    })
  },

  /**
   * 有街区时，切换左侧街区事件
   */
  selectedBlockMenu: function (e) {
    var that = this;
    var key = e.currentTarget.dataset.key;
    var name = e.currentTarget.dataset.name;
    var data = [], data1 = [];

    this.data.firColData.forEach(function (item, index) {
      if (item.ID === key && item.Name === name) {
        item.selected = true;
        //显示对应的2级菜单
        that.data.secColData.forEach(function (itemF, indexF) {
          if (index == indexF) {
            itemF.hasShow = true;
          } else {
            itemF.hasShow = false;
          }
        })
      } else {
        item.selected = false;
      }
    })

    data = this.data.firColData;
    data1 = this.data.secColData;

    this.setData({
      firColData: data,
      secColData: data1
    })
  },

  /**
   * 有街区时,选择右侧楼层事件
   */
  selectedFloorMenu: function (e) {
    var that = this;
    var key = e.currentTarget.dataset.key;
    var name = e.currentTarget.dataset.name;
    var blockid = e.currentTarget.dataset.blockid;

    var data = [], data1 = [];

    this.data.secColData.forEach(function (item) {
      item.data.forEach(function (item2) {
        if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
          item2.selected = true;
        } else {
          item2.selected = false;
        }
      })
    })

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'floor') {
        item.selected = true;
        if (key === '') {

          var fitem = that.data.firColData.filter(function (d) {
            return d.selected == true;
          })[0];

          if (fitem.ID != '') {
            name = fitem.Name;
          } else {
            name = item.defaultTitle;
            item.selected = false;
          }
        }
        item.title = name
      }
    })

    data = this.data.secColData;
    data1 = this.data.navBarData;

    this.setData({
      floorID: key,
      blockID: blockid,
      secColData: data,
      navBarData: data1,
      hiddenFloorBox: true,
      hiddenMask: true,
    })
    common.saAddEventArg(`${JSON.stringify({ "eventKey": 25, "eventData": { "floor_name": name } })}`)
    this.resetDataStatus();
    this.getData();
  },

  /**
   * 无街区,有楼层时,选择楼层事件
   */
  selectedOnlyFloorMenu: function (e) {
    var key = e.currentTarget.dataset.key;
    var name = e.currentTarget.dataset.name;

    var data = [], data1 = [];

    this.data.onlyFloorData.forEach(function (item) {
      if (item.ID === key && item.Name === name) {
        item.selected = true;
      } else {
        item.selected = false;
      }
    })

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'floor') {
        item.selected = true;
        if (key === '') {
          item.selected = false;
          name = item.defaultTitle;
        }
        item.title = name
      }
    })

    data = this.data.onlyFloorData;
    data1 = this.data.navBarData;

    this.setData({
      floorID: key,
      onlyFloorData: data,
      navBarData: data1,
      hiddenFloorBox: true,
      hiddenMask: true,
    })

    this.resetDataStatus();
    this.getData();
  },

  /**
   * 选择分类-子项
   */
  selectedCateMenu: function (e) {
    var key = e.currentTarget.dataset.key;
    let cateData = this.data.cateData;
    for (var i in cateData) {
      if (cateData[i].Code == key) {
        cateData[i].selected = true;
      } else {
        cateData[i].selected = false;
      }
    }
    this.setData({
      cateData: cateData
    })
  },
  cateConf: function () {
    this.setData({
      key: ""
    })
    let cateData = this.data.cateData;
    for (var i in cateData) {
      if (cateData[i].selected == true) {
        let key = cateData[i].Code;
        common.saAddEventArg(`${JSON.stringify({ "eventKey": 23, "eventData": { "category_selected": cateData[i].Name } })}`)
        this.filterCatekey(key);
        return;
      }
    }
  },
  cateReset: function () {
    let cateData = this.data.cateData;
    for (var i in cateData) {
      if (i == 0) {
        cateData[i].selected = true;
      } else {
        cateData[i].selected = false;
      }
    }
    this.setData({
      cateData: cateData
    })
  },

  cancelSearch: function () {
    this.setData({
      hiddenShopWrap: false,
      hiddenHispanel: true,
    })
  },

  filterCatekey: function (key) {
    var data = [], data1 = [];
    var name;

    this.data.cateData.forEach(function (item) {
      if (item.Code === key) {
        item.selected = true;
        name = item.Name;
      } else {
        item.selected = false;
      }
    })

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'cate') {
        item.selected = true;
        if (key === 0) {
          item.selected = false;
          name = item.defaultTitle;
        }
        item.title = name
      }
    })

    data = this.data.cateData;
    data1 = this.data.navBarData;

    this.setData({
      categoryID: key,
      cateData: data,
      navBarData: data1,
      hiddenCateBox: true,
      hiddenMask: true,
    })

    this.resetDataStatus();
    this.getData();
  },

  /**
   * 选择排序-子项
   */
  selectedSortMenu: function (e) {
    var key = e.currentTarget.dataset.key;
    var name;

    var data = [], data1 = [];

    this.data.sortData.forEach(function (item) {
      if (item.ShopSort === key) {
        item.selected = true;
        name = item.Name;
      } else {
        item.selected = false;
      }
    })

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'sort') {
        item.selected = true;
        if (key === 1) {
          item.selected = false;
          name = item.defaultTitle;
        }
        item.title = name
      }
    })

    data = this.data.sortData;
    data1 = this.data.navBarData;

    this.setData({
      orderField: key,
      sortData: data,
      navBarData: data1,
      hiddenSortBox: true,
      hiddenMask: true,
    })

    this.resetDataStatus();
    this.getData();
  },

  /**
   * 获取楼层数据
   */
  getFloorData: function () {
    var that = this;
    if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
      var postData = {
        MallID: $mid
      }

      common.invokeAPI($Domain_Home_API + 'shop/GetBlockAndFloor', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var blockList = res.d.BlockList; //街区数据
            var floorList = res.d.FloorList; //楼层数据
            var allBFoorList = res.d.AllBFloorList; //全部楼层数据

            var blockData = [];
            var floorData = [];
            var hasAll = true;

            //全部街区选项（默认）
            var defaultBlockData = {
              "ID": "",
              "Name": "全部",
              "Description": "",
              "FloorList": [],
              "selected": that.data.blockID == null
            }

            //全部楼层选项（默认）
            var defaultFloorData = {
              "ID": "",
              "Name": "全部",
              "Tag": null
            }

            if (blockList != null && blockList.length > 0) {  //有街区数据
              //处理全部楼层数据
              if (allBFoorList != null && allBFoorList.length > 0) {
                if (hasAll) {
                  allBFoorList.unshift(defaultFloorData)
                }
                for (var item of allBFoorList) {
                  item.blockID = '';
                }
                floorData.push({ data: allBFoorList });
              }

              for (var item of blockList) {
                blockData.push(item);
                if (hasAll) {
                  item.FloorList.unshift({ ID: '', Name: "全部", Tag: null, blockID: item.ID })
                }
                for (var item2 of item.FloorList) {
                  item2.blockID = item.ID;
                }

                floorData.push({ data: item.FloorList });
              }

              // 处理街区数据
              blockData.forEach(function (item) {
                if (that.data.blockID != null && item.ID == that.data.blockID) {
                  item.selected = true;
                } else {
                  item.selected = false;
                }
              })

              blockData.unshift(defaultBlockData);

              //判断左侧算中了哪项，对应显示该项对应的2级楼层
              blockData.forEach(function (item, index) {
                if (item.selected == true) {
                  floorData.forEach(function (itemF, indexF) {
                    if (index == indexF) {
                      itemF.hasShow = true;
                    } else {
                      itemF.hasShow = false;
                    }
                  })
                }
              })

              that.setData({
                firColData: blockData,
                secColData: floorData
              })

            } else if (floorList != null && floorList.length > 0) { //无街区数据,有楼层数据
              var arr = [];
              for (var item of floorList) {
                arr.push(item);
              }
              arr.unshift(defaultFloorData);
              that.setData({
                onlyFloorData: arr
              })
            } else { //无街区和楼层数据
              blockData.push(defaultBlockData);
              that.setData({
                firColData: blockData,
              })
            }
          }

          that.setData({
            hiddenFloorBox: false,
            hiddenSortBox: true,
            hiddenCateBox: true,
            hiddenMask: false,
            scrollTop: 0,
          })
        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res));
        }
      });
    } else {
      that.setData({
        hiddenFloorBox: false,
        hiddenSortBox: true,
        hiddenCateBox: true,
        hiddenMask: false,
        scrollTop: 0
      })
    }
  },

  /**
   * 获取分类数据
   */
  getCateData: function (callback) {
    var that = this;
    if (!this.data.cateData.length) {
      var postData = {
        MallID: $mid
      }

      common.invokeAPI($Domain_Home_API + 'shop/GetListMallCategory', postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return;
          var defCateUrl = "https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png";
          if (!common.isNullOrEmpty(res.d.Icon)) {
            defCateUrl = common.formatImgUrl(res.d.Icon, 60, 60, 2);
          }
          var result = res.d.List;

          for (var i = 0; i < result.length; i++) {
            result[i].imgURL = common.formatImgUrl(result[i].Icon, 60, 60, 2);
          }

          var defaultObj = {
            "Code": 0,
            "Name": "全部",
            "imgURL": defCateUrl
          }

          result.unshift(defaultObj);

          for (var j = 0; j < result.length; j++) {
            result[j].selected = false;
            if (result[j].Code == that.data.categoryID) {
              result[j].selected = true;
            }
          }

          if (typeof callback == "function") {
            that.setData({
              cateData: result,
            })
            callback();
          } else {
            that.setData({
              cateData: result,
              hiddenFloorBox: true,
              hiddenSortBox: true,
              hiddenCateBox: false,
              hiddenMask: false,
              scrollTop: 0,
            })
          }
        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res));
        }
      });
    } else {
      that.setData({
        hiddenFloorBox: true,
        hiddenSortBox: true,
        hiddenCateBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    }
  },

  //获取商场推荐位
  getRecommend: function () {
    var self = this;
    var postData = {
      "MallID": getApp().globalData.mallId,
      ModuleID: 1,
      RefID: '',
      SubModuleID: 12,
      photoWidth: 710,
      photoHeight: 120,
    }
    common.invokeAPI(self.domain + "api/content/Recommend/GetRecommend", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo);
          res.d.Photo = imgUrl;
          if (common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = '';
          }
          self.setData({
            recommendData: res.d
          })
        }
      }
    })

  },

  /**
   * 获取排序数据
   */
  getSortData: function () {
    var that = this;

    if (!this.data.sortData.length) {
      var postData = {
        MallID: $mid
      }

      common.invokeAPI($Domain_Home_API + 'MallConfig/GetByMallID', postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return;
          var result = res.d.ShopCollateList;
          for (var i = 0; i < result.length; i++) {
            result[i].selected = false;
            if (result[i].ShopSort == that.data.orderField) {
              result[i].selected = true;
            }
          }

          that.setData({
            sortData: result,
            hiddenFloorBox: true,
            hiddenCateBox: true,
            hiddenSortBox: false,
            hiddenMask: false,
            scrollTop: 0,
          })
        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res));
        }
      });
    } else {
      that.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    }
  },
  /**
  * 用户点击右上角分享
  */
  onShareAppMessage: function () {
    return {
      title: "商户列表",
      path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId + '/shop/list'),
    }
  },
  /**
   * 点击遮罩层时,重置显示状态
   */
  resetBoxStatus: function () {
    this.setData({
      hiddenFloorBox: true,
      hiddenCateBox: true,
      hiddenSortBox: true,
      hiddenMask: true
    })
  }
}))