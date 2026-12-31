// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    listDataType: 1,
    listPageSize: 5,
    listPageIndex: 1,
    listData: [],
    loading: false, //加载状态   true表示加载中
    loadText: "",
    over: false,
    APIDomain: getApp().globalData.domain + 'api/fun', //api域名
    WebDomain: getApp().globalData.domain + 'a/fun/', //web域名
    tabCurrentList: [true, false, false],
    tabIndex: 0,
    showExp: false,
    ExpCompany: "",
    ExpNo: "",
    headerHeight: "",
    showConfirm: false,
    itemInfo: "",
    jifen: getApp().globalData.jifen,
    quanUrl: getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId + '/mycoupon/index'
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let that = this;
    //this.getWinList();
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight
        })
      },
    })
    wx.createSelectorQuery().select('#normal-header').boundingClientRect((rect) => {
      if (rect && rect.height) {
        this.setData({
          headerHeight: rect.height
        })
      }
    }).exec()
    this.getDrawList(true);
    if (options.tabIndex && options.tabIndex == 2) {
      let e = {
        "currentTarget": {
          "dataset": {
            "index": "2"
          }
        }
      }
      that.getTabList(e);
    }
  },
  onShow: function () {

    if (this.data.tabIndex == 2) {
      this.getWinList(true);
    }
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
  getTabList: function (e) {
    let index = e.currentTarget.dataset.index;
    let tabCurrentList = [false, false, false];
    tabCurrentList[index] = true;
    this.setData({
      tabCurrentList: tabCurrentList,
      listPageIndex: 1,
      listData: [],
      loading: false, //加载状态   true表示加载中
      loadText: "",
      over: false,
    })
    if (index == 0) {
      this.setData({
        listDataType: 1,
      })
      this.getDrawList(true);
    } else if (index == 1) {
      this.setData({
        listDataType: 2,
      })
      this.getDrawList(true);
    } else {
      this.setData({
        listDataType: "",
      })
      this.getWinList(true);
    }
  },
  loadMore: function (e) {
    let listPageIndex = this.data.listPageIndex;
    this.setData({
      listPageIndex: listPageIndex + 1
    })
    if (this.data.listDataType == 1) {
      this.getDrawList(false);
    } else if (this.data.listDataType == 2) {
      this.getDrawList(false);
    } else {
      this.getWinList(false);
    }
  },
  getDrawList: function (first) {
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (_this.data.over) { //加载完成
      return;
    }
    _this.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    if (!first) {
      wx.showLoading({
        title: '加载中',
        mask: true
      })
    }
    let postData = {
      MallID: getApp().globalData.mallId,
      DataType: this.data.listDataType,
      UserID: common.getUid(),
      PageSize: this.data.listPageSize,
      PageIndex: this.data.listPageIndex,
    }
    common.invokeAPI(this.data.APIDomain + '/Lottery/V1/Fortune/User/GetDrawList', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d) {
          let resData = res.d.DataList;
          if (resData == null || resData.length == 0) {
            if (first) {
              _this.setData({
                loading: false,
                loadText: "暂无数据"
              })
            } else {
              _this.setData({
                loading: false,
                loadText: "以上为全部"
              })
            }
            _this.data.over = true;
          } else {
            for (var i in resData) {
              resData[i].Photo = common.formatImgUrl(resData[i].Photo);
            }
            if (first) {
              _this.setData({
                listData: resData,
                loading: false,
                loadText: ""
              })
            } else {
              let listData = _this.data.listData.concat(resData);
              _this.setData({
                listData: listData,
                loading: false,
                loadText: ""
              })
            }
          }
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
        _this.setData({
          loading: false,
          loadText: ""
        })
      },
    })
  },
  //处理结束
  handleCountDownEnd(e) {

  },
  getWinList: function (first) {
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (_this.data.over) { //加载完成
      return;
    }
    _this.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    if (!first) {
      wx.showLoading({
        title: '加载中',
        mask: true
      })
    }
    let postData = {
      MallID: getApp().globalData.mallId,
      UserID: common.getUid(),
      PageSize: this.data.listPageSize,
      PageIndex: this.data.listPageIndex,
    }
    common.invokeAPI(this.data.APIDomain + '/Lottery/V1/Fortune/User/GetWinList', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d) {
          let resData = res.d.DataList;
          if (resData == null || resData.length == 0) {
            if (first) {
              _this.setData({
                loading: false,
                loadText: "暂无数据"
              })
            } else {
              _this.setData({
                loading: false,
                loadText: "以上为全部"
              })
            }
            _this.data.over = true;
          } else {
            for (var i in resData) {
              resData[i].Photo = common.formatImgUrl(resData[i].Photo);
            }
            if (first) {
              _this.setData({
                listData: resData,
                loading: false,
                loadText: ""
              })
            } else {
              let listData = _this.data.listData.concat(resData);
              _this.setData({
                listData: listData,
                loading: false,
                loadText: ""
              })
            }
          }
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
        _this.setData({
          loading: false,
          loadText: ""
        })
      },
    })
  },
  receive: function (WinRecordID) {
    let _this = this;
    let postData = {
      WinRecordID,
      UserID: common.getUid(),
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Record/User/Receive', postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: "领取成功",
            success: function (res) {
            },
          })
          _this.setData({
            listDataType: "",
            listPageIndex: 1,
            listData: [],
            loading: false, //加载状态   true表示加载中
            loadText: "",
            over: false,
          })
          _this.getWinList(true);
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  getPrize: function (e) {
    let FortuneID = e.currentTarget.dataset.item.ID;
    let WinRecordID = e.currentTarget.dataset.item.WinRecordId;
    let PrizeID = e.currentTarget.dataset.item.PrizeID;
    let PrizeType = e.currentTarget.dataset.item.PrizeType;
    if (PrizeType == 1) {
      common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/lottery/prize?FortuneID=' + FortuneID + '&WinRecordID=' + WinRecordID + '&PrizeID=' + PrizeID);
    } else {
      this.receive(WinRecordID);
    }
  },
  goToExchange(e) {
    var obj = e.currentTarget.dataset.item;
    var str = ''
    Object.keys(obj).forEach(item => {
      str += `${item}=${obj[item]}&`
    })
    let from = "from=1";
    let url = this.domain + 'a/lipstickmachine/' + getApp().globalData.mallId + '/winningrecord/index?' + str + from;
    common.goRoutePage(url)
  },
  getDetail(e) {
    let WinRecordId = e.currentTarget.dataset.item.WinRecordId;
    common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/lottery/rechargeInfo?WinRecordID=' + WinRecordId);
  },
  getExp(e) {
    let { item } = e.currentTarget.dataset;
    let url = `${getApp().globalData.domain}a/lipstickmachine/${getApp().globalData.mallId}/logistics/index?num=${item.ExpNo}&company=${item.ExpComany}&companyCode=${item.CompanyCode}&type=10`

    common.goRoutePage(url)
    // let postData = {
    //   WinRecordID: e.currentTarget.dataset.item.WinRecordId,
    //   UserID: common.getUid(),
    // }
    // let _this = this;
    // common.invokeAPI(this.data.APIDomain + '/Lottery/V1/Express/User/GetExp', postData, {
    //   successCallback: function (res) {
    //     if (res.d) {
    //       let resData = res.d;
    //       _this.setData({
    //         ExpCompany: resData.ExpCompany,
    //         ExpNo: resData.ExpNo,
    //         showExp: true
    //       });
    //     }
    //   },
    //   errorCallback: function (res) {
    //     //self.showError(res);
    //     wx.showToast({
    //       icon: 'none',
    //       duration: 2000,
    //       title: res.e ? res.e : res.errMsg,
    //     })
    //   },
    // })
  },
  remarkBack(e) {
    let content = e.currentTarget.dataset.remarkback ? e.currentTarget.dataset.remarkback : "暂无备注信息";
    wx.showModal({
      title: '备注信息',
      content: content,
      showCancel: false,
      confirmColor: "#f5a623",
      success(res) {
      }
    })
  },
  confirmGoods() {
    //console.log("itemInfoitemInfoitemInfoitemInfoitemInfoitemInfoitemInfoitemInfoitemInfo"+this.data.itemInfo);
    let _this = this;
    let postData = {
      WinRecordID: this.data.itemInfo.currentTarget.dataset.item.WinRecordId,
      UserID: common.getUid(),
    }
    common.invokeAPI(_this.data.APIDomain + '/Lottery/V1/Record/User/Confirm', postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: "收货成功",
          })
          _this.setData({
            showConfirm: false,
            listPageIndex: 1,
            listData: [],
            loading: false, //加载状态   true表示加载中
            loadText: "",
            over: false,
          })
          _this.getWinList(true);
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
        _this.setData({
          showConfirm: false
        })
      },
    })
  },
  confirm(e) {
    this.setData({
      showConfirm: true,
      itemInfo: e
    })
  },
  btnCancel() {
    this.setData({
      showConfirm: false
    })
  },
  btnConfirm() {
    this.confirmGoods();
  },
  btnCancelExp() {
    this.setData({
      showExp: false
    })
  },
  btnConfirmExp(e) {
    let _this = this;
    var text = this.data.ExpNo;
    wx.setClipboardData({
      data: text,
      success: function (res) {
        console.log(res)
      }
    })
  }
}))