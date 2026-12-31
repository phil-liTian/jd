// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
import { getHomePageList } from '../../../extra/apis/home'

var $mid = 0 // 10008;
var $Domain_Home_WebSite = '' // 'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' // 'https://m-t.mallcoo.cn/a/map/';

// 顶部切换数据
const defaultNavData = [
  {
    type: 'cate',
    title: '全部类别',
    defaultTitle: '全部类别',
    iconName: 'ifont-category',
    eventName: 'getCateData',
    selected: false,
  },
  {
    type: 'sort',
    title: '默认排序',
    defaultTitle: '默认排序',
    iconName: 'ifont-sort',
    eventName: 'getSortData',
    selected: false,
  },
  {
    type: 'floor',
    title: '楼层',
    defaultTitle: '楼层',
    iconName: '',
    eventName: 'getFloorData',
    selected: false,
  },
]

// 默认数据类型
const dataAttrObj = {
  title: '商户列表',
  fTop: getApp().globalData.statusBarHeight + 44,
  windowHeight: 0,
  navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  shopmenuHeight: getApp().globalData.statusBarHeight + 44 + 30,
  hiddenShopWrap: false, // 是否隐藏内容主体
  hiddenHispanel: true, // 是否隐藏搜索
  hiddenSeachRecording: true, // 是否隐藏查询记录
  hiddenFloorBox: true, // 是否隐藏楼层弹窗框
  hiddenCateBox: true, // 是否隐藏分类弹窗框
  hiddenSortBox: true, // 是否隐藏排序弹窗框
  hiddenMask: true, // 是否隐藏遮罩层
  hasMapShow: false,
  mapbarStyle: '',
  mapUrl: '',
  focus: false, // 搜索框是否获取焦点
  key: '', // 默认搜索值
  blockID: null, // 初始街区
  floorID: null, // 初始楼层
  floorName: '', // 楼层名称
  categoryID: 0, // 初始业态
  orderField: 1, // 初始排序
  searchHistoryData: [], // 历史记录数据
  searchListData: [], // 搜索结果数据
  onlyFloorData: [], // 无街区数据
  firColData: [], // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  cateData: [], // 分类数据
  sortData: [], // 默认排序数据
  shopList: [],
  pageIndex: 1,
  pageSize: 10,
  navBarData: JSON.parse(JSON.stringify(defaultNavData)), // 顶部NavBar数据
  loadText: '', // 加载提醒文案
  loading: false, // 是否开启加载
  hasLoadingText: true, // 显示加载提示文案
  hasNoDataText: false, // 显示无数据文案
  scrollTop: 0, // 滚动条置顶,
  shopListScrollTop: 0,
  index: 0,
  isCur: false,
  isopen: false,
  ctitle: '分类',
  isfloor: true,
  shopListDisplayType: 0,
  discoverList: [],
  currentFloorList: [], // 初始楼层列表
  currentBlockID: null, // 初始街区
  toViewID: '',
  hideFirstLoadData: false,
  hasScrollY: true,
  discoverHeight: 0,
  catchNavMove: false,
  hideDiscover: false,
  currentScrollTop: 0,
  windowHeight2: 0,
  isReachScroll: false,
  topHeight: 0,
  cateThumbTop: 0,
  sortThumbTop: 0,
  floorThumbTop: 0,
  scrollBarHeight: 0,
  scrollThumbHeight: 0,
  thumbScollHeight: 0,
}

// Page Build
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: JSON.parse(JSON.stringify(dataAttrObj)),

    /**
     * 生命周期函数--监听页面加载
     */
    async onLoad () {
      const { cid, bid, key } = this.options
      const { mallId, domain } = getApp().globalData

      $mid = mallId
      $Domain_Home_WebSite = `${domain}a/home/`
      $Domain_Map_WebSite = `${domain}a/map/`

      // 设置默认分类
      if (cid) {
        this.setData({
          categoryID: cid,
        })
      }
      // 设置默认街区
      if (bid) {
        this.setData({
          blockID: bid,
          currentBlockID: bid,
        })
      }
      // 设置默认搜索值
      if (key) {
        this.setData({
          key: decodeURI(decodeURIComponent(key)),
        })
      }

      let h1 = await this.getDomHeight('#hdNavID')
      let h2 = await this.getDomHeight('#navSearID')

      // 给分类滑动指示条赋值
      let scrollBarHeight = await this.getDomHeight('#ifsScrollBar')
      let scrollThumbHeight = await this.getDomHeight('#ifsScrollThumb')

      this.setData({
        topHeight: h1 + h2 + getApp().globalData.statusBarHeight + 44,
        mapUrl: $Domain_Map_WebSite + $mid,
        windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - h1 - h2,
        windowHeight2: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        scrollBarHeight,
        scrollThumbHeight,
        thumbScollHeight: scrollBarHeight - scrollThumbHeight,
      })

      await this.getCoverData()

      let currentFloorList = await this.getInitFloorData()
      currentFloorList.sort((a, b) => a.ID - b.ID)
      this.data.currentFloorList = currentFloorList

      if (cid) {
        this.getSortData(true)
      } else {
        this.getData()
      }
    },

    handleScrollCate (e) {
      this.setThumbTop(e, 'cateThumbTop')
    },

    handleScrollSort (e) {
      this.setThumbTop(e, 'sortThumbTop')
    },

    handleScrollFloor (e) {
      this.setThumbTop(e, 'floorThumbTop')
    },

    setThumbTop (e, thumbName) {
      const scrollHeight = e.detail.scrollHeight - this.data.scrollBarHeight
      const precet = e.detail.scrollTop / scrollHeight
      this.setData({
        [thumbName]: Math.floor(precet * this.data.thumbScollHeight),
      })
    },

    stopTouchMove () {
      return false
    },

    getCoverData () {
      return new Promise(resolve => {
        getHomePageList()
          .then(async res => {
            if (res.d) {
              const pageData = res.d
              this.setData(
                {
                  discoverList: pageData.superShopList || [],
                },
                async () => {
                  this.data.discoverHeight = pageData.superShopList?.length ? await this.getDomHeight('#discoverID') : 0
                }
              )
            }
            resolve()
          })
          .catch(() => {
            this.setData(
              {
                discoverList: [],
              },
              async () => {
                this.data.discoverHeight = 0
                console.log('this.data.discoverHeight:', this.data.discoverHeight)
              }
            )
            resolve()
          })
      })
    },

    getDomHeight (dom) {
      return new Promise(resolve => {
        wx.createSelectorQuery()
          .select(dom)
          .boundingClientRect(res => {
            resolve(res.height)
          })
          .exec()
      })
    },
    getDomTop (dom) {
      return new Promise(resolve => {
        wx.createSelectorQuery()
          .select(dom)
          .boundingClientRect(res => {
            resolve(res.top)
          })
          .exec()
      })
    },

    onShow () {},

    scrollViewScroll2 (e) {
      if (!this.data.discoverList.length) return
      if (e.detail.scrollTop >= this.data.discoverHeight - 1) {
        this.data.isReachScroll = true
        if (!this.data.hasScrollY) {
          this.setData({
            hasScrollY: true,
          })
        }
        if (this.data.currentScrollTop <= 0) {
          if (this.data.catchNavMove) {
            this.setData({
              catchNavMove: false,
            })
          }
        } else {
          if (!this.data.catchNavMove) {
            this.setData({
              catchNavMove: true,
            })
          }
        }
      } else {
        if (this.data.isReachScroll) {
          this.refreshFloorTextPosition(true) // 以防滚动到上面定位还没有结束
        }
        this.data.isReachScroll = false
        if (this.data.hasScrollY) {
          this.setData({
            hasScrollY: false,
          })
        }
        if (this.data.catchNavMove) {
          this.setData({
            catchNavMove: false,
          })
        }
      }
    },

    scrollViewScroll (e) {
      // 处理定位问题
      this.refreshFloorTextPosition(!this.data.isReachScroll || e.detail.scrollTop <= 0)

      if (!this.data.discoverList.length) return
      this.data.currentScrollTop = e.detail.scrollTop

      if (e.detail.scrollTop <= 0) {
        if (this.data.catchNavMove) {
          this.setData({
            catchNavMove: false,
          })
        }
      } else {
        if (!this.data.catchNavMove) {
          this.setData({
            catchNavMove: true,
          })
        }
      }
    },

    refreshFloorTextPosition: common.throttle(async function (isOver = false) {
      let shopList = [...this.data.shopList]

      let targetList = shopList
        .map((item, index) => {
          return {
            floorNameFixed: item.floorNameFixed,
            TargetFloorItemID: item.TargetFloorItemID,
            index: index,
            PreFloorName: item.PreFloorName,
          }
        })
        .filter(item => item.TargetFloorItemID)

      if (isOver) {
        // 取消所有定位
        for (let t = 0; t < targetList.length; t++) {
          if (targetList[t].floorNameFixed) {
            this.setData({
              [`shopList[${targetList[t].index}].floorNameFixed`]: false,
            })
          }
        }
        return
      }

      if (!targetList?.length) return

      // 赋值
      let itemHeight = await this.getDomHeight(`#${targetList[0].TargetFloorItemID}`)
      for (let t = 0; t < targetList.length; t++) {
        targetList[t].ScrollTop = await this.getDomTop(`#${targetList[t].TargetFloorItemID}`)
      }

      // 处于上边界，取消所有定位
      let targetItem = []
      for (let k = 0; k < targetList.length; k++) {
        if (targetList[k].ScrollTop > this.data.topHeight && targetList[k].ScrollTop <= this.data.topHeight + itemHeight) {
          targetItem.push(targetList[k])
          break
        }
      }
      if (targetItem.length) {
        for (let t = 0; t < targetList.length; t++) {
          if (targetList[t].floorNameFixed) {
            this.setData({
              [`shopList[${targetList[t].index}].floorNameFixed`]: false,
            })
          }
        }
        return
      }

      // 处于中间，显示上一个
      let targetIndex = -1
      for (let k = 0; k < targetList.length; k++) {
        if (targetList[k].ScrollTop >= this.data.topHeight + itemHeight) {
          targetIndex = k
          break
        }
      }
      if (targetIndex !== -1) {
        if (targetIndex > 0) {
          const index = targetIndex - 1
          let i = targetList.findIndex(item => item.floorNameFixed)
          if (i !== -1 && i !== index) {
            this.setData({
              [`shopList[${targetList[i].index}].floorNameFixed`]: false,
            })
          }
          if (!targetList[index]?.floorNameFixed) {
            this.setData({
              [`shopList[${targetList[index].index}].floorNameFixed`]: true,
            })
          }
          return
        }
      }

      // 都在外面，显示在外面的最后一个
      let filterOutSideItem = []
      for (let k = 0; k < targetList.length; k++) {
        if (targetList[k].ScrollTop <= this.data.topHeight) {
          filterOutSideItem.push(targetList[k])
        }
      }
      if (filterOutSideItem.length) {
        const index = filterOutSideItem.length - 1
        let i = targetList.findIndex(item => item.floorNameFixed)
        if (i !== -1 && i !== index) {
          this.setData({
            [`shopList[${targetList[i].index}].floorNameFixed`]: false,
          })
        }
        if (!targetList[index]?.floorNameFixed) {
          this.setData({
            [`shopList[${targetList[index].index}].floorNameFixed`]: true,
          })
        }
      }
    }, 500),

    /**
     * 加载更多
     */
    loadMore () {
      if (this.data.loading) {
        this.getData(false)
      }
    },

    async getDataM ({ floorID = '', firstLoad = false }) {
      this.setData({
        hasLoadingText: true,
        loading: false,
        loadText: '加载中...',
      })

      if (firstLoad) {
        this.data.currentFloorList.forEach(item => {
          item.loaded = false
        })
        this.setData({
          hideFirstLoadData: true,
          hasScrollY: true,
        })
        wx.showLoading({
          mask: true,
          title: '加载中...',
        })
      }

      let result = [...this.data.shopList]
      let currentData = []
      for (let i = 0; i < this.data.currentFloorList.length; i++) {
        const { ID, loaded, Name } = this.data.currentFloorList[i]
        if (ID <= floorID || result.length < 10 || !currentData.length) {
          if (!loaded) {
            const data = await this.getDataAll(ID, Name)
            this.data.currentFloorList[i].loaded = true
            currentData = data
            if (data.length) {
              result = result.concat(data)
            }
          }
        } else {
          break
        }
      }

      this.setData(
        {
          shopList: result,
        },
        () => {
          if (firstLoad) {
            if (!this.data.toViewID) {
              this.setData(
                {
                  toViewID: 'Floor_0_ID',
                },
                () => {
                  if (this.data.discoverList.length && !this.data.isReachScroll) {
                    this.setData({
                      hasScrollY: false,
                    })
                  }
                  this.setData(
                    {
                      toViewID: '',
                      hideFirstLoadData: false,
                    },
                    () => {
                      wx.hideLoading()
                    }
                  )
                }
              )
            }
          }
        }
      )

      // 加载状态判断
      if (this.data.currentFloorList.every(item => item.loaded)) {
        if (result.length) {
          this.setData({
            hasLoadingText: true,
            loading: false,
            loadText: '以上为全部',
          })
        } else {
          this.setData({
            hasLoadingText: false,
            hasNoDataText: true,
            loading: false,
          })
        }
      } else {
        this.setData({
          hasLoadingText: true,
          loading: true,
        })
      }
    },

    getInitFloorData () {
      return new Promise(resolve => {
        var postData = {
          MallID: $mid,
        }
        common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetBlockAndFloor`, postData, {
          successCallback: res => {
            let currentFloorList = []
            if (res != null && res.d != null) {
              var blockList = res.d.BlockList // 街区数据
              var floorList = res.d.FloorList // 楼层数据
              var allBFoorList = res.d.AllBFloorList // 全部楼层数据

              var blockData = []
              var floorData = []
              var hasAll = true

              // 全部街区选项（默认）
              var defaultBlockData = {
                ID: '',
                Name: 'ALL',
                Description: '',
                FloorList: [],
                selected: this.data.blockID == null,
              }

              // 全部楼层选项（默认）
              var defaultFloorData = {
                ID: '',
                Name: 'ALL',
                Tag: null,
                selected: this.data.floorID == null,
              }

              if (blockList?.length) {
                // 有街区数据
                // 处理全部楼层数据
                if (allBFoorList?.length) {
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
                    item.FloorList.unshift({ ID: '', Name: 'ALL', Tag: null, blockID: item.ID })
                  }
                  for (var item2 of item.FloorList) {
                    item2.blockID = item.ID
                  }

                  floorData.push({ data: item.FloorList })
                }

                // 处理街区数据
                blockData.forEach(item => {
                  if (this.data.blockID != null && item.ID == this.data.blockID) {
                    item.selected = true
                  } else {
                    item.selected = false
                  }
                })

                blockData.unshift(defaultBlockData)

                // 判断左侧算中了哪项，对应显示该项对应的2级楼层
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

                this.setData({
                  firColData: blockData,
                  secColData: floorData,
                })
              } else if (floorList != null && floorList.length > 0) {
                // 无街区数据,有楼层数据
                var arr = []
                for (var item of floorList) {
                  arr.push(item)
                }
                arr.sort((a, b) => a.ID - b.ID)
                arr.unshift(defaultFloorData)
                this.setData({
                  onlyFloorData: arr,
                })
              } else {
                // 无街区和楼层数据
                blockData.push(defaultBlockData)
                this.setData({
                  firColData: blockData,
                })
              }

              // 加载楼层数据
              if (this.data.firColData.length && !this.data.onlyFloorData.length) {
                if (this.data.secColData.length) {
                  const targetItem = this.data.secColData.find(item => item.hasShow)
                  currentFloorList = targetItem ? targetItem.data : []
                }
              } else if (this.data.onlyFloorData.length) {
                currentFloorList = this.data.onlyFloorData
              }
            }
            resolve(currentFloorList.filter(item => item.ID !== ''))
          },
          errorCallback () {
            resolve([])
          },
        })
      })
    },

    getDataAll (floorID, floorName) {
      return new Promise(resolve => {
        var postData = {
          MallID: $mid,
          BlockID: this.data.blockID,
          FloorID: floorID,
          CategoryID: this.data.categoryID,
          Key: this.data.key,
          OrderField: this.data.orderField,
          pageIndex: 1,
          pageSize: -1,
        }

        this.setData({
          loading: false,
        })

        common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetList`, postData, {
          successCallback: res => {
            var hasMap = res.d.HasMap

            if (hasMap) {
              this.setData({
                hasMapShow: true,
                mapbarStyle: 'margin-right: 130rpx',
              })
            } else {
              this.setData({
                mapbarStyle: 'margin-right: 0',
              })
            }

            var result = res.d.ShopList // 商户数据
            if (result != null && result.length > 0) {
              result = this.formatResultData(hasMap, result, floorName, floorID)
              resolve(result)
            } else {
              resolve([])
            }
          },
          errorCallback: () => {
            resolve([])
          },
        })
      })
    },

    formatResultData (hasMap, result, floorName, _floorID) {
      for (var i = 0; i < result.length; i++) {
        if (hasMap) {
          result[i].iconAddress = 'Siconv2-address'
          var floorID = result[i].FloorID == null ? 0 : result[i].FloorID
          result[i].mapURL = `${$Domain_Map_WebSite + $mid}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${result[i].ID}`
        }
        if (result[i].ShopMode == 2) {
          result[i].iconAddress = ''
        }
        result[i].dataHref = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].ID}`
        if (result[i].PromotionInfo?.length) {
          result[i].pInfo = result[i].PromotionInfo.split('<br />')
        }
        if (result[i].Logo) {
          result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160)
        } else {
          result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
        }
        if (result[i].ResvDes?.length) {
          result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
        }

        // 显示shop-item前面的楼层
        if (this.data.categoryID == 0 && this.data.orderField == 1 && this.data.floorID !== '') {
          result[i].ShowPreFloorName = !!floorName
          result[i].PreFloorName = ''
          if (this.data.floorID == null) {
            if (i === 0) {
              result[i].PreFloorName = floorName
              result[i].TargetFloorItemID = `Floor_${_floorID}_ID`
            }
          } else {
            if (!this.data.shopList.length && i === 0) {
              result[i].PreFloorName = floorName
              result[i].TargetFloorItemID = `Floor_${_floorID}_ID`
            }
          }
        }

        result[i].floorNameFixed = false
      }
      return result
    },

    /**
     * 加载商户数据
     */
    getData (firstLoad = true) {
      // 默认情况下按楼层加载数据
      if (this.data.categoryID == 0 && this.data.orderField == 1) {
        if (this.data.floorID === '' || this.data.floorID == null) {
          if (firstLoad) {
            // 重新加载数据
            this.setData({
              floorID: null,
              blockID: this.data.currentBlockID,
            })
            this.getDataM({ floorID: 0, firstLoad: true })
          } else {
            // 上拉加载数据
            const targetFloor = this.data.currentFloorList.find(item => !item.loaded)
            if (targetFloor) {
              this.getDataM({ floorID: targetFloor.ID })
              return
            }
          }
          return
        }
      }

      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      var postData = {
        MallID: $mid,
        BlockID: this.data.blockID,
        FloorID: this.data.floorID,
        CategoryID: this.data.categoryID,
        Key: this.data.key,
        OrderField: this.data.orderField,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }

      this.setData({
        loading: false,
      })

      common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetList`, postData, {
        successCallback: res => {
          var hasMap = res.d.HasMap

          if (hasMap) {
            this.setData({
              hasMapShow: true,
              mapbarStyle: 'margin-right: 130rpx',
            })
          } else {
            this.setData({
              mapbarStyle: 'margin-right: 0',
            })
          }

          var result = res.d.ShopList // 商户数据

          if (result != null && result.length > 0) {
            if (result.length < this.data.pageSize) {
              var flag = false,
                tips = '以上为全部'
            } else {
              var flag = true,
                tips = '加载中...'
            }

            result = this.formatResultData(hasMap, result, this.data.floorName, this.data.floorID)

            var list = this.data.shopList.concat(result)
            var pageIndex = ++this.data.pageIndex

            this.setData({
              shopList: list,
              pageIndex: pageIndex,
              loading: flag,
              loadText: tips,
            })
            wx.hideLoading()
          } else {
            this.setData({
              hasLoadingText: false,
              hasNoDataText: true,
              loading: false,
            })
            wx.hideLoading()
          }

          if (firstLoad) {
            if (this.data.discoverList.length && !this.data.isReachScroll) {
              this.setData({
                hasScrollY: false,
              })
            }
          }
        },
        errorCallback: () => {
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

          if (firstLoad) {
            if (this.data.discoverList.length && !this.data.isReachScroll) {
              this.setData({
                hasScrollY: false,
              })
            }
          }
        },
      })
    },

    /**
     * 显示搜索内容
     */
    showHispanel () {
      this.setData(
        {
          hiddenShopWrap: true,
          hiddenHispanel: false,
        },
        () => {
          setTimeout(() => {
            this.setData({
              focus: true,
            })
          }, 100)
        }
      )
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
          console.log('searchHistoryData=============?:', JSON.parse(`[${value}]`))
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
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success: res => {
          if (res.confirm) {
            wx.removeStorage({
              key: `shopSearch${$mid}`,
              success: () => {
                this.searchHistoryList()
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
      var v = ''
      if (typeof str !== undefined && !common.isNullOrEmpty(str)) {
        v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, '')) // 清空输入文本的两侧空格
      } else {
        v = this.data.key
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
              result[i].Address =
                `${(!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '') 
                } ${ 
                  !common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : ''}`
              result[i].dataURL = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].ID}`
            }
            this.setData({
              searchListData: result,
            })
          }
        },
        errorCallback (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch (e) {
      try {
        let listOld = []
        const value = wx.getStorageSync(`shopSearch${$mid}`)
        if (value) {
          listOld = JSON.parse(`[${value}]`)
        }

        const { id, name, subcategory, address } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${id}`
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
     * 初始数据状态
     */
    resetDataStatus () {
      this.setData({
        pageIndex: 1,
        loadText: '',
        loading: false,
        shopList: [],
        shopListScrollTop: 0,
        hasLoadingText: true,
        hasNoDataText: false,
      })
    },

    /**
     * 切换顶部选项卡
     */
    selectedNavMenu (e) {
      var data = [...this.data.navBarData]
      const { type, eventname } = e.currentTarget.dataset
      data.forEach(function (item) {
        if (item.type == type) {
          item.selected = true
        } else if (item.title == item.defaultTitle) {
          item.selected = false
        }
      })
      this.setData({
        navBarData: data,
      })
      this[eventname]()
    },

    /**
     * 有街区时，切换左侧街区事件
     */
    selectedBlockMenu (e) {
      let { key, name } = e.currentTarget.dataset
      let firColData = [...this.data.firColData]
      let secColData = [...this.data.secColData]

      firColData.forEach(function (item, index) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
          // 显示对应的2级菜单
          secColData.forEach(function (itemF, indexF) {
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

      this.setData({
        firColData,
        secColData,
        floorThumbTop: 0,
      })
    },

    /**
     * 有街区时,选择右侧楼层事件
     */
    selectedFloorMenu (e) {
      let { key, name, blockid } = e.currentTarget.dataset
      this.filterFloorMenuKey({ key, name, blockid })
    },

    filterFloorMenuKey ({ key = '', name = 'ALL', blockid = '' }) {
      let firColData = [...this.data.firColData]
      let secColData = [...this.data.secColData]
      let navBarData = [...this.data.navBarData]

      let isHaveSelected = false

      secColData.forEach(function (item) {
        item.data.forEach(function (item2) {
          if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
            if (!item2.selected) {
              item2.selected = true
            } else {
              isHaveSelected = true
            }
          } else {
            item2.selected = false
          }
        })
      })

      navBarData.forEach(function (item) {
        if (item.type === 'floor') {
          item.selected = true
          if (key === '') {
            var fitem = firColData.filter(function (d) {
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

      this.setData({
        floorID: key,
        floorName: name,
        blockID: blockid,
        secColData,
        navBarData,
        hiddenFloorBox: true,
        hiddenMask: true,
      })

      if (isHaveSelected) {
        return
      }

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 无街区,有楼层时,选择楼层事件
     */
    selectedOnlyFloorMenu (e) {
      let { key, name } = e.currentTarget.dataset
      this.filterOnlyFloorMenuKey({ key, name })
    },

    filterOnlyFloorMenuKey ({ key = '', name = 'ALL' }) {
      let onlyFloorData = [...this.data.onlyFloorData]
      let navBarData = [...this.data.navBarData]
      let isHaveSelected = false

      onlyFloorData.forEach(function (item) {
        if (item.ID === key && item.Name === name) {
          if (!item.selected) {
            item.selected = true
          } else {
            isHaveSelected = true
          }
        } else {
          item.selected = false
        }
      })

      navBarData.forEach(function (item) {
        if (item.type === 'floor') {
          item.selected = true
          if (key === '') {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      this.setData({
        floorID: key,
        floorName: name,
        onlyFloorData,
        navBarData,
        hiddenFloorBox: true,
        hiddenMask: true,
      })

      if (isHaveSelected) {
        return
      }

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 选择分类-子项
     */
    selectedCateMenu (e) {
      var key = e.currentTarget.dataset.key
      this.filterCatekey({ key })
    },
    filterCatekey ({ key }) {
      let name
      let cateData = [...this.data.cateData]
      let navBarData = [...this.data.navBarData]
      let isHaveSelected = false

      cateData.forEach(function (item) {
        if (item.Code == key) {
          if (!item.selected) {
            item.selected = true
            name = item.Name
          } else {
            isHaveSelected = true
          }
        } else {
          item.selected = false
        }
      })

      navBarData.forEach(function (item) {
        if (item.type === 'cate') {
          item.selected = true
          if (key === 0) {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      this.setData({
        categoryID: key,
        cateData,
        navBarData,
        hiddenCateBox: true,
        hiddenMask: true,
      })

      if (isHaveSelected) {
        return
      }

      this.resetDataStatus()
      this.getData()
    },
    /**
     * 选择排序-子项
     */
    selectedSortMenu (e) {
      var key = e.currentTarget.dataset.key
      this.filrtSortKey({ key })
    },
    filrtSortKey ({ key }) {
      let name
      let sortData = [...this.data.sortData]
      let navBarData = [...this.data.navBarData]
      let isHaveSelected = false

      sortData.forEach(function (item) {
        if (item.ShopSort === key) {
          if (!item.selected) {
            item.selected = true
            name = item.Name
          } else {
            isHaveSelected = true
          }
        } else {
          item.selected = false
        }
      })

      navBarData.forEach(function (item) {
        if (item.type === 'sort') {
          item.selected = true
          if (key === 1) {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      this.setData({
        orderField: key,
        sortData,
        navBarData,
        hiddenSortBox: true,
        hiddenMask: true,
      })

      if (isHaveSelected) {
        return
      }

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 获取楼层数据
     */
    getFloorData () {
      this.setData({
        hiddenFloorBox: false,
        hiddenSortBox: true,
        hiddenCateBox: true,
        hiddenMask: false,
        scrollTop: 0,
      })
    },

    /**
     * 获取分类数据
     */
    getCateData (callback) {
      if (!this.data.cateData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetListMallCategory`, postData, {
          successCallback: res => {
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
              Name: '全部类别',
              imgURL: defCateUrl,
            }

            result.unshift(defaultObj)

            for (var j = 0; j < result.length; j++) {
              result[j].selected = false
              if (result[j].Code == this.data.categoryID) {
                result[j].selected = true
              }
            }

            if (typeof callback === 'function') {
              this.setData({
                cateData: result,
              })
              callback()
            } else {
              this.setData({
                cateData: result,
                hiddenFloorBox: true,
                hiddenSortBox: true,
                hiddenCateBox: false,
                hiddenMask: false,
                scrollTop: 0,
              })
            }
          },
          errorCallback (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        this.setData({
          hiddenFloorBox: true,
          hiddenSortBox: true,
          hiddenCateBox: false,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },

    /**
     * 获取排序数据
     */
    getSortData (isFirst = false) {
      if (!this.data.sortData.length) {
        var postData = {
          MallID: $mid,
        }
        common.invokeAPI(`${api.ApiRootUrl_Home}MallConfig/GetByMallID`, postData, {
          successCallback: res => {
            if (res == null || res.d == null) return
            var result = res.d.ShopCollateList
            for (var i = 0; i < result.length; i++) {
              result[i].selected = false
              if (result[i].ShopSort == this.data.orderField) {
                result[i].selected = true
              }
            }
            let shopConfigExt = res.d.ShopConfigExt

            this.setData({
              sortData: result,
              pageSize: shopConfigExt.ShopListDisplayType == 1 ? 10 : 28,
              shopListDisplayType: shopConfigExt.ShopListDisplayType,
              hiddenFloorBox: true,
              hiddenCateBox: true,
              scrollTop: 0,
            })

            if (isFirst) {
              // 加载数据
              if (this.data.categoryID == 0) {
                this.getData()
              } else {
                this.getCateData(() => {
                  // 加载指定分类数据
                  this.filterCatekey(this.data.categoryID)
                })
              }
            } else {
              this.setData({
                hiddenSortBox: false,
                hiddenMask: false,
              })
            }
          },
          errorCallback (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        this.setData({
          hiddenFloorBox: true,
          hiddenCateBox: true,
          hiddenSortBox: false,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },
    resetBoxStatus () {
      this.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
      })
    },
    handleResetFilterData (e) {
      const { type } = e.currentTarget.dataset
      let firColData = [...this.data.firColData]
      let onlyFloorData = [...this.data.onlyFloorData]
      if (type === 'cate') {
        this.filterCatekey({ key: 0 })
      } else if (type === 'sort') {
        this.filrtSortKey({ key: 1 })
      } else if (type === 'floor') {
        if (firColData.length && !onlyFloorData.length) {
          this.filterFloorMenuKey({})
        } else {
          this.filterOnlyFloorMenuKey({})
        }
      }
    },
  })
)
