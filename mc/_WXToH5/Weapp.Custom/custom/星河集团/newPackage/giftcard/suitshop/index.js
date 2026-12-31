const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()
var $mid = 0 //10008;
var $Domain_Home_API = ''
var $Domain_Home_WebSite = '' //'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' //'https://m-t.mallcoo.cn/a/map/';

//顶部切换数据
const defaultNavData = [
  {
    type: 'cate',
    title: '选择业态',
    defaultTitle: '选择业态',
    iconName: 'Siconv2-allpos',
    eventName: 'getCateData',
    selected: false,
  },
  {
    type: 'floor',
    title: '全部楼层',
    defaultTitle: '全部楼层',
    iconName: 'Siconv2-floor',
    eventName: 'getFloorData',
    selected: false,
  },
]

Page(
  master.build({
    data: {
      hiddenShopWrap: false, //是否隐藏内容主体
      hiddenHispanel: true, //是否隐藏搜索
      hiddenSeachRecording: true, //是否隐藏查询记录
      hiddenFloorBox: true, //是否隐藏楼层弹窗框
      hiddenCateBox: true, //是否隐藏分类弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      searchHistoryData: [], //历史记录数据
      searchListData: [], //搜索结果数据
      navBarData: JSON.parse(JSON.stringify(defaultNavData)), //顶部NavBar数据
      cateData: [], // 分类数据
      sortData: [], // 默认排序数据
      onlyFloorData: [], //无街区数据
      firColData: [], // 楼层左侧数据
      secColData: [], // 楼层右侧数据
      shopdata: [],
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      loading: true, //是否开启加载
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.cardActivityID = options?.cardActivityID || '0'
      $mid = getApp().globalData.mallId
      $Domain_Home_WebSite = getApp().globalData.domain + 'a/home/' //home_website;
      $Domain_Map_WebSite = getApp().globalData.domain + 'a/map/' //map_website;
      $Domain_Home_API = api.ApiRootUrl_Home

      //获取推荐位数据
      Promise.all([this.getshoplist()]).then(() => {
        setTimeout(() => {
          wx.createSelectorQuery().select('#topheadId').boundingClientRect(res => {
            console.log('res.height', res.height)
            this.setData({
              NavtopHeight: res.height,
            })
          })
            .exec()
        }, 800)
      })
    },

    // 适用商家
    getshoplist () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        cardActivityID: Number(this.data.cardActivityID),
        categoryID: this.data.categoryID,
        floorID: this.data.floorID,
      }
      this.setData({
        loading: false,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetShopList`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              result.map(item => {
                item.logo = common.formatImgUrl(item.logo, 80, 80, 1, 100, '_raw')
                item.dataHref = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.shopID}`
              })
              this.setData({
                shopdata: result,
              })
            }
          }
          wx.hideLoading()
        },
      })
    },

    /**
     * 加载更多
     */
    loadMore: function () {
      if (this.data.loading) {
        this.getshoplist()
      }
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
      this.searchHistoryList()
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
      var that = this
      try {
        const value = wx.getStorageSync('shopSearch' + $mid)
        if (value) {
          that.setData({
            searchHistoryData: JSON.parse('[' + value + ']'),
          })
        } else {
          that.setData({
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
    removeLocalShop: function () {
      var that = this
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success (res) {
          if (res.confirm) {
            wx.removeStorage({
              key: 'shopSearch' + $mid,
              success: function (res) {
                that.searchHistoryList()
              },
            })
          } else if (res.cancel) {
            console.log('用户点击取消')
          }
        },
      })
    },
    inputSearch: function (e) {
      this.setData({
        key: e.detail.value,
      })
      this.suggestJS()
    },

    /**
     * 查询搜索结果
     */
    suggestJS: function (str) {
      var that = this

      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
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
        key: v,
        cardActivityID: Number(this.data.cardActivityID),
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetShopList`, postData, {
        successCallback: function (res) {
          that.setData({
            hiddenShopWrap: true, //是否隐藏内容主体
            hiddenHispanel: false, //是否隐藏搜索
          })
          if (res.d.bizCode == 1) {
            var result = res.d.data
            for (var i = 0; i < result.length; i++) {
              result[i].Address =
                (!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '') +
                ' ' +
                (!common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : '')
              result[i].dataURL = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].shopID
              result[i].logo = common.formatImgUrl(result[i].logo, 72, 72, 1, 100, '_raw')
            }
            that.setData({
              searchListData: result,
            })
          } else {
            that.setData({
              searchListData: [],
            })
          }
        },
        errorCallback: function (res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function (e) {
      try {
        let listOld = []
        const value = wx.getStorageSync('shopSearch' + $mid)
        if (value) {
          listOld = JSON.parse('[' + value + ']')
        }
        const { id, name, logo } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + id
        let itemStr = `{"id":"${id}","name":"${name}","url": "${url}","logo":"${logo}"}`
        if (!isHas) {
          if (listOld.length > 9) {
            listOld.pop()
          }
          listOld.unshift(JSON.parse(itemStr))
          var str = JSON.stringify(listOld)
          var targetStr = str.substr(1).substr(0, str.length - 2)
          wx.setStorage({
            key: 'shopSearch' + $mid,
            data: targetStr,
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    /**
     * 获取分类数据
     */
    getCateData: function (callback) {
      var that = this
      if (!this.data.cateData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI($Domain_Home_API + 'shop/GetListMallCategory', postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
            if (!common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
            }
            var result = res.d.List

            for (var i = 0; i < result.length; i++) {
              result[i].imgURL = common.formatImgUrl(result[i].Icon, 64, 64, 2)
            }

            var defaultObj = {
              Code: 0,
              Name: '全部',
              imgURL: defCateUrl,
            }

            result.unshift(defaultObj)

            for (var j = 0; j < result.length; j++) {
              result[j].selected = false
              if (result[j].Code == that.data.categoryID) {
                result[j].selected = true
              }
            }

            if (typeof callback == 'function') {
              that.setData({
                cateData: result,
              })
              callback()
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
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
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

    /**
     * 获取楼层数据
     */
    getFloorData: function () {
      var that = this
      if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI($Domain_Home_API + 'shop/GetBlockAndFloor', postData, {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              var blockList = res.d.BlockList //街区数据
              var floorList = res.d.FloorList //楼层数据
              var allBFoorList = res.d.AllBFloorList //全部楼层数据

              var blockData = []
              var floorData = []
              var hasAll = true

              //全部街区选项（默认）
              var defaultBlockData = {
                ID: '',
                Name: '全部',
                Description: '',
                FloorList: [],
                selected: that.data.blockID == null,
              }

              //全部楼层选项（默认）
              var defaultFloorData = {
                ID: '',
                Name: '全部',
                Tag: null,
              }

              if (blockList != null && blockList.length > 0) {
                //有街区数据
                //处理全部楼层数据
                if (allBFoorList != null && allBFoorList.length > 0) {
                  if (hasAll) {
                    allBFoorList.unshift(defaultFloorData)
                  }
                  for (var item of allBFoorList) {
                    item.blockID = ''
                  }
                  floorData.push({ data: allBFoorList })
                }

                for (var item of blockList) {
                  blockData.push(item)
                  if (hasAll) {
                    item.FloorList.unshift({ ID: '', Name: '全部', Tag: null, blockID: item.ID })
                  }
                  for (var item2 of item.FloorList) {
                    item2.blockID = item.ID
                  }

                  floorData.push({ data: item.FloorList })
                }

                // 处理街区数据
                blockData.forEach(function (item) {
                  if (that.data.blockID != null && item.ID == that.data.blockID) {
                    item.selected = true
                  } else {
                    item.selected = false
                  }
                })

                blockData.unshift(defaultBlockData)

                //判断左侧算中了哪项，对应显示该项对应的2级楼层
                blockData.forEach(function (item, index) {
                  if (item.selected == true) {
                    floorData.forEach(function (itemF, indexF) {
                      if (index == indexF) {
                        itemF.hasShow = true
                      } else {
                        itemF.hasShow = false
                      }
                    })
                  }
                })

                that.setData({
                  firColData: blockData,
                  secColData: floorData,
                })
              } else if (floorList != null && floorList.length > 0) {
                //无街区数据,有楼层数据
                var arr = []
                for (var item of floorList) {
                  arr.push(item)
                }
                arr.unshift(defaultFloorData)
                that.setData({
                  onlyFloorData: arr,
                })
              } else {
                //无街区和楼层数据
                blockData.push(defaultBlockData)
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
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
      } else {
        that.setData({
          hiddenFloorBox: false,
          hiddenSortBox: true,
          hiddenCateBox: true,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },

    /**
     * 选择分类-子项
     */
    selectedCateMenu: function (e) {
      var key = e.currentTarget.dataset.key
      this.filterCatekey(key)
    },
    filterCatekey: function (key) {
      var data = [],
        data1 = []
      var name

      this.data.cateData.forEach(function (item) {
        if (item.Code == key) {
          item.selected = true
          name = item.Name
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'cate') {
          item.selected = true
          if (key === 0) {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      data = this.data.cateData
      data1 = this.data.navBarData

      this.setData({
        categoryID: key == '0' ? '' : key,
        cateData: data,
        navBarData: data1,
        hiddenCateBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getshoplist()
    },

    /**
     * 选择排序-子项
     */
    selectedSortMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name

      var data = [],
        data1 = []

      this.data.sortData.forEach(function (item) {
        if (item.ShopSort === key) {
          item.selected = true
          name = item.Name
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'sort') {
          item.selected = true
          if (key === 1) {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      data = this.data.sortData
      data1 = this.data.navBarData

      this.setData({
        orderField: key,
        sortData: data,
        navBarData: data1,
        hiddenSortBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getshoplist()
    },

    /**
     * 初始数据状态
     */
    resetDataStatus () {
      this.setData({
        pageIndex: 1,
        loadText: '',
        loading: true,
        shopdata: [],
        hasLoadingText: true,
        hasNoDataText: false,
      })
    },

    /**
     * 切换顶部选项卡
     */
    selectedNavMenu: function (e) {
      var data = []
      var type = e.currentTarget.dataset.type

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == type) {
          item.selected = true
        } else if (item.title == item.defaultTitle) {
          item.selected = false
        }
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
      })
    },

    /**
     * 有街区时，切换左侧街区事件
     */
    selectedBlockMenu: function (e) {
      var that = this
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var data = [],
        data1 = []

      this.data.firColData.forEach(function (item, index) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
          //显示对应的2级菜单
          that.data.secColData.forEach(function (itemF, indexF) {
            if (index == indexF) {
              itemF.hasShow = true
            } else {
              itemF.hasShow = false
            }
          })
        } else {
          item.selected = false
        }
      })

      data = this.data.firColData
      data1 = this.data.secColData

      this.setData({
        firColData: data,
        secColData: data1,
      })
    },

    /**
     * 有街区时,选择右侧楼层事件
     */
    selectedFloorMenu: function (e) {
      var that = this
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var blockid = e.currentTarget.dataset.blockid

      var data = [],
        data1 = []
      this.data.secColData.forEach(function (item) {
        item.data.forEach(function (item2) {
          if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
            item2.selected = true
          } else {
            item2.selected = false
          }
        })
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'floor') {
          item.selected = true
          if (key === '') {
            var fitem = that.data.firColData.filter(function (d) {
              return d.selected == true
            })[0]

            if (fitem.ID != '') {
              name = fitem.Name
            } else {
              name = item.defaultTitle
              item.selected = false
            }
          }
          item.title = name
        }
      })

      data = this.data.secColData
      data1 = this.data.navBarData

      this.setData({
        floorID: key,
        blockID: blockid,
        secColData: data,
        navBarData: data1,
        hiddenFloorBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getshoplist()
    },

    /**
     * 无街区,有楼层时,选择楼层事件
     */
    selectedOnlyFloorMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name

      var data = [],
        data1 = []

      this.data.onlyFloorData.forEach(function (item) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'floor') {
          item.selected = true
          if (key === '') {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      data = this.data.onlyFloorData
      data1 = this.data.navBarData

      this.setData({
        floorID: key,
        onlyFloorData: data,
        navBarData: data1,
        hiddenFloorBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getshoplist()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
    /**
  * 用户点击右上角分享
  */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      return {
        path: shareUrl
      }
    },
    onShareTimeline: function () {
      return {
        title: '适用商家',
      }
    },
  }),
)
