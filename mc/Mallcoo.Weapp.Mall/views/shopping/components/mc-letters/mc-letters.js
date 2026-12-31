const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  properties: {
    isShowPop: {
      type: Boolean,
      value: false,
      observer: function (val) {
        if (val) {
          this.getData()
        }
      },
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    arrIdArr: [],
    idItemHeight: 25,
    //每个字母 的高度
    indexShow: false,
    indexEnglish: '',
    toView: '',
    //scroll-iew的跳转位置  元素id
    touchStartPageY: 0,
    //获取鼠标点击的Y轴位置
    currentIndex: 0,
    _left: '-100%',
    locationData: {},
    toLetter: '',
    //一下data搜索结果
    searchResult: false,
    txtInput: '',//搜索文案
    nosearchdata: false,//没有搜索记录或者没搜索到
    isfocus: true,
    searchHistoryData: [], //搜索历史
    searchEnd: true, //搜索结果是否有商品
    searchList: [],
    storageKey: 'regionsSearch',
    isIphoneX: getApp().globalData.isIphoneX || false,
  },
  ready() {
    const that = this
    wx.getLocation({
      type: 'wgs84',
      fail:function(res){
        common.logError(res.errMsg, 3);
      },
      complete: function (res) {
        that.getLocationletters({ latitude: res?.latitude || 0, longitude: res?.longitude || 0 })
      }
    })
  },
  methods: {
    hidePop() {
      setTimeout(() => {
        this.setData({
          _left: '-100%',
        })
      }, 200)
      this.triggerEvent("cancleLoacationCallback")
    },
    preventTouchMove() { },
    getCurrentLocation(e) {
      let selectedIndex = e.currentTarget.dataset.currentindex
      let selectedType = e.currentTarget.dataset.type
      if (selectedType == 'now') {
        //当前选中的商品
        this.triggerEvent("loacationCallback", this.data.locationData)
      } else if (selectedType == 'all') {
        // 全部城市
        this.triggerEvent("loacationCallback", {
          all: true,
          PrceId: '',
          CityId: '',
          AreaId: '',
        })
      } else {
        // 选中列表种城市
        this.triggerEvent("loacationCallback", this.data.cityList[selectedIndex[0]].Regions[selectedIndex[1]])
      }
      this.hidePop()
    },
    getLocationletters(lo) {
      if (lo?.latitude == 0 || lo?.longitude == 0) {
        this.handlelocationF({ Prce: "北京", City: "北京市", Area: "", PrceId: 110000, CityId: 110100, AreaId: '' })
        return
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}/Region/GetLocation`, { Lat: lo.latitude, Ing: lo.longitude }, {
        successCallback: res => {
          this.handlelocationF(res.d)
        }
      })
    },
    handlelocationF(result) {
      if (result.all) {
        result.nameS = "全部城市"
      } else {
        result.nameS = `${common.isNullOrEmpty(result.Area) ? '' : (result.Area + "-")}${result.City}-${result.Prce}`
      }
      this.setData({
        locationData: result
      })
      if (result.sortClick) return
      this.triggerEvent("loacationCallback", result)
    },
    getData() {
      let data = {}
      common.invokeAPI(`${api.ApiRootUrl_Shopping}/Region/GetListByInitial`, data, {
        successCallback: res => {
          let result = res.d
          let arr = []
          result.forEach((item) => {
            arr.push(item.Initial)
            item.Regions.forEach((items) => {
              items.name = `${common.isNullOrEmpty(items.Area) ? '' : (items.Area + "-")}${items.City}-${items.Prce}`
            })
          })
          this.setData({
            arrIdArr: arr,
            cityList: result
          })
          setTimeout(() => {
            this.setData({
              _left: '0px',
            })
          }, 100)
        },
        errorCallback: () => { },
      })
    },
    bindlinkto() {
      this.setData({
        searchResult: true,
      })
      this.searchHistoryList();
    },
    clearSearch() {
      this.setData({
        txtInput: '',
        isfocus: true,
        searchEnd: true,
      })
    },
    handleSearResultBack() {
      this.setData({
        txtInput: '',
        searchResult: false,
      })
    },
    //输入框聚焦
    bindfocus: function () {
      this.setData({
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
      var txtInput = event.detail.value
      this.setData({
        txtInput: txtInput,
        searchList: []
      })
      this.smartSearch();
    },
    smartSearch: function () {
      var that = this;
      var str = that.data.txtInput;
      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, "")); //清空输入文本的两侧空格
      } else {
        var v = str;
      }
      if (common.isNullOrEmpty(v)) {
        this.searchHistoryList();
        return;
      }
      let url = `${api.ApiRootUrl_Shopping}/Region/Search?_mid=${getApp().globalData.mallId}`
      let postData = {
        Keyword: v
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res?.d?.length) {
            res.d.forEach((item) => {
              let catelocationStr = `${common.isNullOrEmpty(item.Area) ? '' : (item.Area + '-')}${item.City}-${item.Prce}`
              let locationShowArrays = catelocationStr.split("")
              let curitemA = []
              let vIndex = catelocationStr.indexOf(v)
              locationShowArrays.forEach((items, index) => {
                let curclasss = ''
                if (index >= vIndex && index < vIndex + v.length) {
                  curclasss = "current"
                }
                curitemA.push({ curclass: curclasss, name: items })
              })
              item.locationShowArray = curitemA
              item.catelocationStr = catelocationStr
            })
            that.setData({
              searchList: res.d,
              nosearchdata: false
            })

          } else {
            that.setData({
              nosearchdata: true
            })
          }
        },
        errorCallback: function (res) {
          that.setData({
            nosearchdata: true
          })
        }
      });
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch(e) {
      var listOld = [];
      var listNew = [];
      var self = this;
      var data = e.currentTarget.dataset.item;
      data.locationShowArray = {}
      try {
        const value = wx.getStorageSync(self.data.storageKey + getApp().globalData.mallId);
        if (value) {
          listOld = JSON.parse('[' + value + ']');
        }
        listNew.push(data)
        if (listOld.length) {
          for (var i in listOld) {
            let item = listOld[i]
            if (item.AreaId == data.AreaId && item.CityId == data.CityId && item.PrceId == data.PrceId) {
              return false;
            }
            listNew.push(item);
            if (i >= 9) {
              return false;
            }
          }
        }
        var str = JSON.stringify(listNew);
        this.handleSearResultBack();
        this.setData({
          txtInput: ''
        })
        wx.setStorage({
          key: self.data.storageKey + getApp().globalData.mallId,
          data: str.substr(1).substr(0, str.length - 2),
        })
        this.triggerEvent("loacationCallback", data)
      } catch (e) {
      }

    },
    clearHistory() {
      var that = this;
      wx.removeStorage({
        key: that.data.storageKey + getApp().globalData.mallId,
        success: function (res) {
          that.searchHistoryList();
        }
      })
    },
    gonextpage(e) {
      this.handleSearResultBack();
      this.triggerEvent("loacationCallback", e.currentTarget.dataset.item)
    },
    /**
     * 查询搜索记录
    */
    searchHistoryList: function () {
      var that = this;
      try {
        const value = wx.getStorageSync(that.data.storageKey + getApp().globalData.mallId)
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
      }
    },
    getArrEnglish(dataArr, num, index) {
      if (!dataArr[index + num]) {
        return
      }
      return dataArr[index + num]
    },

    handleTouchstart(ev) {
      this.setData({
        toView: ev.currentTarget.id,
        touchStartPageY: ev.touches[0].pageY,
        //获取鼠标点击的Y轴位置
        indexShow: true,
        //让提示框显示
        indexEnglish: ev.currentTarget.id,
        //提示框显示的英文字母
        currentIndex: this.data.arrIdArr.indexOf(ev.currentTarget.id),
      })
      //触发父组件 事件
      this.setData({
        toLetter: ev.currentTarget.id
      })
    },
    handleTouchmove(ev) {
      var touchStartLetterIndex = this.data.arrIdArr.indexOf(ev.target.id) //第一次鼠标移动上去的  字母 所在数组的 索引
      var touchmovePageY = ev.touches[0].pageY // 鼠标移动时 距离 所左上角的 Y坐标
      //鼠标 自点击后， 鼠标移动了 几个 字母  的距离
      let offsetNumber = Math.round((touchmovePageY - this.data.touchStartPageY) / this.data.idItemHeight)
      //获取 鼠标下 的  字母
      let moveLetter = this.getArrEnglish(this.data.arrIdArr, offsetNumber, touchStartLetterIndex)
      if (moveLetter) {
        this.setData({
          indexEnglish: moveLetter,
          currentIndex: offsetNumber,
        })
        //触发父组件 事件
        this.setData({
          toLetter: moveLetter
        })

      }
    },
    handleTouchend(ev) {
      this.setData({
        indexShow: false,
      })
    },
  },
})
