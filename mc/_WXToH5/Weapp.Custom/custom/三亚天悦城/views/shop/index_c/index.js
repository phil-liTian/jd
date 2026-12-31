// views/promotion/index_c/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
var $mid = 0
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tabdata: ['楼层', '业态'],
      floordata: [], // 楼层数据
      cateData: [], // 业态数据
      menudata: [],
      curtab: 0,
      curbar: 5,
      floorID: '', // 当前楼层id
      categoryID: 0, // 当前业态
      shopList: null, // 商户列表数据
      pageIndex: 1,
      pageSize: 10,
      loadText: '', // 加载提醒文案
      loading: true, // 是否开启加载
      isLoading: false,
      hasLoadingText: true, // 显示加载提示文案
      hasNoDataText: false, // 显示无数据文案
      hiddenShopWrap: false, // 是否隐藏内容主体
      hiddenHispanel: true, // 是否隐藏搜索
      hiddenSeachRecording: true, // 是否隐藏查询记录
      searchHistoryData: [], // 历史记录数据
      searchListData: [], // 搜索结果数据
      focus: false, // 搜索框是否获取焦点
      key: '', // 默认搜索值
      menuHgt: '',
      toView: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      $mid = getApp().globalData.mallId
      let ht = getApp().globalData.windowHeight - 200
      this.setData({
        menuHgt: ht,
      })
      // 设置默认搜索值
      if (options.key) {
        this.setData({
          key: decodeURI(options.key),
        })
      }
      if (this.data.key !== '') {
        this.setData({
          curtab: null,
          curbar: null,
        })
      }

      this.getFloorData(() => {
        this.getData()
      })
      this.getCateData()
    },

    // 切换tab
    changetab (e) {
      let idx = e.currentTarget.dataset.index
      let menudata = this.data.menudata
      let curbar = this.data.curbar
      let floorID = this.data.floorID
      menudata = idx == 0 ? this.data.floordata : this.data.cateData
      curbar = idx == 1 ? '4' : '5'
      floorID = idx == 1 ? null : menudata[curbar].ID
      this.setData({
        shopList: [],
        curtab: idx,
        categoryID: 0,
        floorID,
        menudata,
        curbar,
        pageIndex: 1,
      })
      this.getData()
    },

    // 切换menu
    changefloor (e) {
      let idx = e.currentTarget.dataset.index
      let menudata = this.data.menudata
      let floorID = this.data.floorID
      floorID = this.data.curtab == 1 ? null : menudata[idx].ID
      this.setData({
        curbar: idx,
        floorID,
        categoryID: menudata[idx].Code,
        shopList: [],
        pageIndex: 1,
      })
      this.getData()
    },

    // 楼层数据
    getFloorData (callback) {
      common.invokeAPI(
        `${api.ApiRootUrl_Home}shop/GetBlockAndFloor`,
        {
          MallID: $mid,
        },
        {
          successCallback: res => {
            if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
              let AllBFloorList = res.d.AllBFloorList
              let newarr = AllBFloorList.reverse()
              newarr.push({
                ID: '',
                Name: '全部',
                Tag: '全部',
              })
              this.setData({
                floordata: newarr,
                menudata: newarr,
                floorID: this.data.curbar !== null ? newarr[this.data.curbar].ID : '',
                toView: this.data.curbar !== null ? `menu${this.data.curbar}` : '',
              })
            }
            callback && callback()
          },
          errorCallback: res => {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            callback && callback()
          },
        }
      )
    },

    /**
     * 获取分类数据
     */
    getCateData () {
      var postData = {
        MallID: $mid,
      }

      common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetListMallCategory`, postData, {
        successCallback: res => {
          if (!common.isNullOrEmpty(res.d)) {
            var result = res.d.List

            var defaultObj = {
              Code: 0,
              Name: '全部',
            }

            result.push(defaultObj)
            this.setData({
              cateData: result,
              categoryID: result[4].Code,
            })
          }
        },
        errorCallback: res => {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 加载商户数据
     */
    getData: function () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      this.setData({
        isLoading: true,
      })

      var postData = {
        MallID: $mid,
        BlockID: null,
        FloorID: this.data.floorID,
        CategoryID: this.data.curtab == 0 ? 0 : this.data.categoryID,
        Key: this.data.key,
        OrderField: 1,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }

      this.setData({
        loading: false,
      })

      common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetList`, postData, {
        successCallback: res => {
          var result = res.d.ShopList // 商户数据
          let shopList = this.data.shopList || []

          if (!common.isNullOrEmpty(result)) {
            result.forEach(item => {
              item.dataHref = `${getApp().globalData.domain}a/home/${$mid}/shop/detail?id=${item.ID}`
              if (item.PromotionInfo && item.PromotionInfo.length > 0) {
                item.pInfo = item.PromotionInfo.split('<br />')
              }
              if (item.Logo) {
                item.logoURL = common.formatImgUrl(item.Logo, 120, 120)
              } else {
                item.logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }
              if (item.ResvDes && item.ResvDes.length > 0) {
                item.ResvDesInfo = item.ResvDes.split('<br />')
              }
              item.Taglist = item.Tag.split(',')
            })
            var list = shopList.concat(result)
            var pageIndex = ++this.data.pageIndex
            this.setData({
              shopList: list,
              pageIndex: pageIndex,
              isLoading: false,
            })
          } else {
            if (this.data.pageIndex === 1) {
              this.setData({
                shopList: [],
                isLoading: true,
              })
            }
          }
          wx.hideLoading()
        },
        errorCallback: function (res) {
          this.setData({
            hasNoDataText: true,
            loading: false,
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 显示搜索内容
     */
    showHispanel () {
      this.setData({
        hiddenShopWrap: true,
        hiddenHispanel: false,
        focus: true,
      })
      this.searchHistoryList()
    },

    /**
     * 显示主体内容
     */
    showShopWrap () {
      this.setData({
        hiddenShopWrap: false,
        hiddenHispanel: true,
      })
    },

    /**
     * 查询搜索记录
     */
    searchHistoryList () {
      try {
        const value = wx.getStorageSync(`shopSearch${$mid}`)
        if (value) {
          this.setData({
            searchHistoryData: JSON.parse(`[${value}]`),
          })
        } else {
          this.setData({
            searchHistoryData: [],
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    /**
     * 删除搜索记录
     */
    removeLocalShop () {
      let that = this
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success (res) {
          if (res.confirm) {
            wx.removeStorage({
              key: `shopSearch${$mid}`,
              success: () => {
                that.searchHistoryList()
              },
            })
          } else if (res.cancel) {
            console.log('用户点击取消')
          }
        },
      })
    },
    inputSearch (e) {
      this.setData({
        key: e.detail.value,
      })
      this.suggestJS()
    },

    /**
     * 查询搜索结果
     */
    suggestJS (str) {
      if (typeof str !== undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, '')) // 清空输入文本的两侧空格
      } else {
        var v = this.data.key
      }

      if (v != '') {
        this.setData({
          hiddenSeachRecording: false,
        })
      } else {
        this.setData({
          hiddenSeachRecording: true,
        })
        this.searchHistoryList()
        return
      }

      var postData = {
        MallID: $mid,
        Key: v,
        pageIndex: 1,
        pageSize: 10,
      }

      common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetListSearch`, postData, {
        successCallback: res => {
          this.setData({
            hiddenShopWrap: true, // 是否隐藏内容主体
            hiddenHispanel: false, // 是否隐藏搜索
          })

          if (res != null && res.d != null && res.d.length > 0) {
            var result = res.d
            for (var i = 0; i < result.length; i++) {
              result[i].Address = `${(!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '')} ${!common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : ''}`
              result[i].dataURL = `${getApp().globalData.domain}a/home/${$mid}/shop/detail?id=${result[i].ID}`
            }
            this.setData({
              searchListData: result,
            })
          }
        },
        errorCallback: res => {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function (e) {
      try {
        let listOld = []
        const value = wx.getStorageSync(`shopSearch${$mid}`)
        if (value) {
          listOld = JSON.parse(`[${value}]`)
        }

        const { id, name, subcategory, address } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = `${getApp().globalData.domain}a/home/${$mid}/shop/detail?id=${id}`
        let itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","address":"${address}","url": "${url}"}`

        if (!isHas) {
          if (listOld.length > 9) {
            listOld.pop()
          }
          listOld.unshift(JSON.parse(itemStr))
          var str = JSON.stringify(listOld)
          var targetStr = str.substr(1).substr(0, str.length - 2)
          wx.setStorage({
            key: `shopSearch${$mid}`,
            data: targetStr,
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (this.data.isLoading) return
      this.getData()
    },

    // 加载更多
    loadMore () {
      if (this.data.isLoading) return
      this.getData()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {},
  })
)
