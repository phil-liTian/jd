const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isShowPop: false,
      _left: '-100%',
      latitude: 0,
      longitude: 0,
      searchMallName: '',
      locationData: {},
      selectData: {},
      tuanList: [],
      pageIndex: 1,
      pageSize: 10,
      letterList: [],
      isShowSearchBtn: false,
      toLetter: '',
      currentIndex: 0,
      currentIndexCity: '',
      loading: false,
      hasLoadingText: false,
      loadText: '',
      over: false,
      isShowInfo: true,
      hasNoDataText: false,
      nodataHeight: 0,
      isShowDelBtn: false,
      searchVal: '',
      jifen: "积分",
    },
    preventTouchMove: function () {
    },
    handleLetterOrder(ev) {
      console.log('父-字母排序变化', ev);
      // this.gotoLetter()
      this.setData({
        toLetter: ev.detail.id
      })
    },
    /**
     * 显示省市区
     */
    showPop: function () {
      this.setData({
        isShowPop: true,
      })
      setTimeout(() => {
        this.setData({
          _left: '0px',
        })
      }, 100)
    },
    /**
     * 隐藏省市区
     */
    hidePop: function () {
      setTimeout(() => {
        this.setData({
          isShowPop: false,
          _left: '-100%',
        })
      }, 200)
    },
    inputSearch: function (e) {
      let val = e.detail.value
      if (!val) {
        this.setData({
          searchMallName: val,
          isShowSearchBtn: false,
          isShowDelBtn: false,
        })
        this.getMallTuan()
      } else {
        this.setData({
          searchMallName: val,
          isShowSearchBtn: true,
          isShowDelBtn: false,
        })
      }
    },
    delSearchMallList: function () {
      this.setData({
        searchVal: '',
        searchMallName: '',
        isShowDelBtn: false,
      })
      this.getMallTuan()
    },
    gotoLetter: function (e) {
      let id = e.currentTarget.dataset.letter
      let index = e.currentTarget.dataset.index
      this.setData({
        toLetter: id,
        currentIndex: index,
      })
    },
    getLocation: function () {
      let _this = this
      wx.getLocation({
        type: 'wgs84',
        success(res) {
          let { latitude, longitude } = res
          _this.setData({
            latitude,
            longitude,
          })
          _this.getGISLocat()
        },
        fail(err) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '位置认证失败，请允许位置获取',
          })
          _this.setData({
            latitude: 0,
            longitude: 0,
          })
          _this.getAllTuanList()
          console.log(err)
        },
      })
    },
    /**
     *根据经纬度获取 省市区信息
     */
    getGISLocat: function () {
      let data = {
        Lat: this.data.latitude,
        Ing: this.data.longitude,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/QCRG/GetGISLocat', data, {
        successCallback: res => {
          let result = res.d
          if (result) {
            this.setData({
              locationData: Object.assign({}, result),
              selectData: Object.assign({}, result),
            })
            this.getMallTuan()
          }
        },
        errorCallback: () => { },
      })
    },

    /**
     * 根据省市区 商场名称获取多个商场的团购列表
     */
    getMallTuan: function () {
      let { selectData, pageIndex, pageSize, searchMallName, over, tuanList } = this.data,
        data = {
          ProvinceID: selectData.ProvinceID,
          CityID: selectData.CityID,
          DistrictID: selectData.DistrictID,
          pageIndex: pageIndex,
          pageSize: pageSize,
          MallName: searchMallName,
        }
      if (over) return
      this.setData({
        loading: true,
        loadText: "正在加载中...",
        hasLoadingText: true,
        hasNoDataText: false,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/QCRG/GetMallTuan', data, {
        successCallback: res => {
          wx.hideLoading()
          let data = res.d
          if (data) {
            //如果没有数据
            if (!data.length && pageIndex == 1) {
              this.setData({
                loading: false,
                hasNoDataText: true,
                hasLoadingText: false
              })
              return
            }
            //遍历数据
            data.forEach(item => {
              item.BigImage = common.formatImgUrl(item.BigImage, 240, 240, 1, 100, '_raw')
              //item.tuanPrice = item.ShowPriceOnly ? ('¥' + item.Price) : ("¥" + item.PayAmount + "+" + item.PayScore + this.data.jifen)
            })
            //数据已加载完
            if (data.length < pageSize) {
              tuanList.push(...data)
              this.setData({
                loading: false,
                tuanList,
                over: true,
                loadText: '以上为全部'
              })
              wx.hideLoading()
              return
            }

            pageIndex++

            tuanList.push(...data)
            this.setData({
              tuanList,
              pageIndex,
              loading: false
            })
          } else {
            this.setData({
              loading: false,
              hasNoDataText: true,
              hasLoadingText: false
            })
          }

        },
        errorCallback: () => { },
      })
    },
    getRegion: function () {
      let data = {}
      common.invokeAPI(getApp().globalData.domain + 'api/custom/QCRG/GetRegion', data, {
        successCallback: res => {
          let result = res.d
          let letterList = []
          let arr = []
          let newCityList = []
          let arrCityList = []
          if (result) {
            result.forEach(item => {
              let letter = item.ProvinceInitialsPinyin
              arr.push(letter)
              let cityNameList = []
              let ProvinceCode = item.ProvinceCode
              if (item.District) {
                item.District.forEach(item2 => {
                  let CityCode = item.City[0].CityCode
                  let CityName = item.City[0].CityName
                  let DistrictCode = item2.DistrictCode
                  let name = CityName + "-" + item2.DistrictName
                  let cityObj = {
                    ProvinceCode,
                    CityCode,
                    DistrictCode,
                    CityName,
                    name,
                  }
                  cityNameList.push(cityObj)
                })
              } else {
                item.City.forEach(item2 => {
                  let CityCode = item2.CityCode
                  let CityName = item2.CityName
                  let DistrictCode = '0'
                  let name = item.ProvinceName + "-" + item2.CityName
                  let cityObj = {
                    ProvinceCode,
                    CityCode,
                    DistrictCode,
                    CityName,
                    name,
                  }
                  cityNameList.push(cityObj)
                })
              }
              let o = {
                letter,
                cityNameList,
              }
              arrCityList.push(o)
            })
            letterList = Array.from(new Set(arr)).sort()

            letterList.forEach(item => {
              let arrList = []
              arrCityList.forEach(item1 => {
                if (item == item1.letter) {
                  let cityNameList = item1.cityNameList
                  arrList.push.apply(arrList, cityNameList)
                }
              })
              let newObj = {
                letter: item,
                cityNameList: arrList,
              }
              newCityList.push(newObj)
            })
            this.setData({
              letterList,
              cityList: newCityList,
            })
          }
        },
        errorCallback: () => { },
      })
    },
    getSearchMallTuan: function () {
      this.setData({
        pageIndex: 1,
        over: false,
        hasNoDataText: false,
        tuanList: [],
      })
      this.getMallTuan()
      this.setData({
        isShowDelBtn: true,
        isShowSearchBtn: false,
      })
    },
    getMallTuanlist: function (e) {
      let index = e.currentTarget.dataset.index
      let provincecode = e.currentTarget.dataset.provincecode
      let citycode = e.currentTarget.dataset.citycode
      let districtcode = e.currentTarget.dataset.districtcode == 0 ? "" : e.currentTarget.dataset.districtcode
      let cityname = e.currentTarget.dataset.cityname
      this.setData({
        currentIndexCity: index,
        ['selectData.ProvinceID']: provincecode,
        ['selectData.CityID']: citycode,
        ['selectData.DistrictID']: districtcode,
        ['selectData.City']: cityname,
        pageIndex: 1,
        over: false,
        hasNoDataText: false,
        tuanList: [],
      })
      this.getMallTuan()
      this.hidePop()
    },
    getMallByCurrent: function () {
      let provincecode = this.data.locationData.ProvinceID
      let citycode = this.data.locationData.CityID
      let districtcode = this.data.locationData.DistrictID == 0 ? "" : this.data.locationData.DistrictID
      let cityname = this.data.locationData.City
      this.setData({
        ['selectData.ProvinceID']: provincecode,
        ['selectData.CityID']: citycode,
        ['selectData.DistrictID']: districtcode,
        ['selectData.City']: cityname,
        pageIndex: 1,
        over: false,
        hasNoDataText: false,
        tuanList: [],
      })
      this.getMallTuan()
      this.hidePop()
    },
    getAllTuanList: function () {
      this.setData({
        ['selectData.ProvinceID']: '',
        ['selectData.CityID']: '',
        ['selectData.DistrictID']: '',
        ['selectData.City']: '全部',
        pageIndex: 1,
        over: false,
        hasNoDataText: false,
        tuanList: [],
      })
      this.getMallTuan()
      this.hidePop()
    },
    gotoMallTuanDetail: function (e) {
      let mallId = e.currentTarget.dataset.mallid
      let TuanID = e.currentTarget.dataset.tuanid
      let data = {
        MallID: mallId,
      }
      common.invokeAPI(api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetBasicAppMessageRequest', data, {
        successCallback: res => {
          let result = res.d
          if (result) {
            let appId = result.AppId
            let url = getApp().globalData.domain + 'a/tuan/' + mallId + '/tuan/detail?tid=' + TuanID
            let path = 'pages/index/index?q=' + encodeURIComponent(url)
            wx.navigateToMiniProgram({
              appId,
              path,
              success(res) {
                console.log("成功跳转第三方小程序")
              },
              fail: function (res) {
                wx.showModal({
                  title: '提示',
                  content: '跳转小程序失败',
                  showCancel: false,
                  confirmText: '确认',
                })
              },
            })
          }
        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getLocation()
      this.getRegion()
      this.setData({
        jifen: getApp().globalData.jifen,
        nodataHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44) - 90 - 32 - 44 - 32
      })
    },
    handleInformation: function () {
      this.setData({
        isShowInfo: false
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (options) { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      let { loading } = this.data;
      if (loading) return;
      this.getMallTuan();
    },
  }),
)
