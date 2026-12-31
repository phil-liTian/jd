/* eslint-disable no-case-declarations */
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      tabList: [
        {
          name: '全部',
          type: 'all',
          orderType: 6,
        },
        {
          name: '排队',
          type: 'queue',
          orderType: 7,
        },
        {
          name: '租赁服务',
          type: 'rent',
          orderType: 5,
        },
        {
          name: '失物招领',
          type: 'lost',
          orderType:4,
        },
        {
          name: '便民服务',
          type: 'goods',
          orderType: 1,
        },
        {
          name: '广播',
          type: 'broadcast',
          orderType:3,
        },
        {
          name: '礼品包装',
          type: 'gift',
          orderType: 2,
        },
      ],
      statusList: [
        {
          name: '全部',
          status: 0,
        },
        {
          name: '待支付',
          status: 1,
        },
        {
          name: '已支付',
          status: 2,
        },
        {
          name: '订单关闭',
          status: 3,
        },
      ],
      activeIndex: 0,
      statusIndex: 0,
      loststatusIndex: 0,
      lostStatusList: [
        {
          name: '全部',
          LostArticleStatus: '',
        },
        {
          name: '未找到',
          LostArticleStatus: -1,
        },
        {
          name: '已找到',
          LostArticleStatus: 1,
        },
      ],
      LostArticleStatus: '',
      broadStatusList: [
        {
          name: '全部',
          OrderStatus: '',
        },
        {
          name: '已下单',
          OrderStatus: 1,
        },
        {
          name: '已取消',
          OrderStatus: -1,
        },
      ],
      broadstatusIndex: 0,
      topHeight: 0,
      mallId: getApp().globalData.mallId,
      windowHeight: 0,
      lostOrderList: [],
      broadOrderList: [],
      orderList: [],
      orderType: 'all',
      hasLostNextPage: false, // 失物招领订单 是否有下一页
      hasBroadNextPage: false, // 广播招领订单 是否有下一页
      hasGiftandGoodsPage: false, // 礼品包装 物品领用 是否有下一页
      OrderStatus: '', // 筛选广播记录
      lostPage: {
        PageIndex: 1,
        PageSize: 10,
      },
      broadPage: {
        PageIndex: 1,
        PageSize: 10,
      },
      giftPage: {
        pageIndex: 1,
        pageSize: 10,
      },
      Page:{
        PageIndex:1,
        PageSize:20,
      },
      allOrders:[],
      queueList:[],
      type: 2, // 2  礼品包装   1物品领用
      status: 0, // 0  全部 1待支付 2已支付 3已关闭
      alllastPage:false,
    },
    onShow () {
      this.data.allOrders = []
      this.data.queueList = []
      const tab = this.data.tabList[+this.options.tab || 0] || this.data.tabList[0]
      this.data.Page = {
        PageIndex:1,
        PageSize:20,
      }
      this.tapname({
        currentTarget: {
          dataset: {
            type: tab.type,
            orderType: tab.orderType,
            index: +this.options.tab || 0,
          },
        },
      })
    
      this._getAllOrders(this.data.activeIndex)
    },

    onLoad () {
      wx.getSystemInfo({
        success: res => {
          this.setData({
            windowHeight: res.windowHeight,
          })
        },
      })
      let query = wx.createSelectorQuery()
      query
        .select('.topFixed')
        .boundingClientRect(rect => {
          let topHeight = rect.height
          this.setData({
            topHeight,
          })
        })
        .exec()

      // this._getGiftAndGoodsOrders()
    },
    _gettabsWeight () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      const {tabList} = this.data
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/hj/orderType`,params,{
        successCallback: res => {
          const list = res.d.data || []
          for (const item of tabList) {
            for (const ele of list) {
              if (item.orderType == ele.id) {
                item.typeRank = ele.typeRank
              }
            }
          }
          tabList.sort((a,b) => {
            return b.typeRank  - a.typeRank
          })
          console.log('tabList',tabList)
          this.setData({
            tabList,
          })
        },
      })
    },
    loadGiftAndGoodsOrder () {
      const { hasGiftandGoodsPage } = this.data
      if (hasGiftandGoodsPage) {
        this.data.giftPage.pageIndex++
        this._getGiftAndGoodsOrders()
      }
    },
    loadMoreAllData () {
      const {alllastPage,Page} = this.data
      if (alllastPage) {
        Page.PageIndex++
        
        this._getAllOrders()
      }
    },
    // 全部订单
    refreshQueueOrders () {
      const { orderType } = this.data
      this.setData({ allOrders: [], queueList: [], 'Page.PageIndex': 1 })
      this._getAllOrders(orderType === 'queue' ? 5 : 0)
    },
    _getAllOrders (Type) {
      const params = {
        MallID: getApp().globalData.mallId,
        Type,
        ProjectType: 2,
        Page:this.data.Page,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/hj/ServiceOrderList`,params,{
        successCallback:(res => {
          const list = res.d.data.data || [] 
          const totalCount = res.d.data.totalCount
          const allOrders = this.data[Type === 0 ? 'allOrders' : 'queueList']
          if (list && list.length > 0) {
            for (const ele of list) {
              ele.type = ele.Type
              ele.id = ele.ID
              if (ele.Type === 1 || ele.Type === 2 ) {   // 便民服务（物品领取）  礼品包装
                ele.createTime = ele.CreateTime
                ele.orderNo =  ele.OrderNo
              }
              if (ele.Type === 4 || ele.Type === 3) {   // 3 广播  4失物
                ele.OrderStatus = ele.orderStatus
              } 
            }
          }
          if(Type === 0) {
            this.setData({
              allOrders: allOrders.concat(list),
            })
          }else {
            this.setData({
              queueList: allOrders.concat(list),
            })
          }

          if (this.data[Type === 0 ? 'allOrders' : 'queueList'].length >= totalCount) {
            this.setData({
              alllastPage:false,
            })
          } else {
            this.setData({
              alllastPage:true,
            })
          }
          
        }),
      })
    },
    _getGiftAndGoodsOrders () {
      const params = {
        pageModel: this.data.giftPage,
        MallID: getApp().globalData.mallId,
        type: this.data.type,
        status: this.data.status,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/serviceReceiveOrderorderList`, params, {
        successCallback: res => {
          console.log('礼品订单', res)
          const list = res.d.data.data
          console.log('orderList', this.data.orderList)

          console.log('list', list)
          const totalCount = res.d.data.totalCount
          const ordersList = [...this.data.orderList, ...list]

          this.setData({
            orderList: ordersList,
          })
          if (this.data.orderList.length >= totalCount) {
            this.setData({
              hasGiftandGoodsPage: false,
            })
          } else {
            this.setData({
              hasGiftandGoodsPage: true,
            })
          }
        },
      })
    },
    bindLostStatus (e) {
      const { index, loststatus } = e.currentTarget.dataset
      let lostPage = 'lostPage.PageIndex'
      this.setData({
        lostOrderList: [],
        loststatusIndex: index,
        LostArticleStatus: loststatus,
        [lostPage]: 1,
      })
      this._getLostOrder()
    },
    _getLostOrder () {
      const params = {
        MallID: getApp().globalData.mallId,
        ProjectType: 2,
        LostArticleStatus: this.data.LostArticleStatus,
        Page: this.data.lostPage,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/GetLostArticleRegistrationRecordList`, params, {
        successCallback: res => {
          console.log('失物', res)
          const totalCount = res.d.totalCount
          const list = res.d.data
          const lostList = [...this.data.lostOrderList, ...list]
          this.setData({
            lostOrderList: lostList,
          })
          if (this.data.lostOrderList.length >= totalCount) {
            this.setData({
              hasLostNextPage: false,
            })
          } else {
            this.setData({
              hasLostNextPage: true,
            })
          }
        },
      })
    },
    loadLostOrder () {
      const { hasLostNextPage, lostPage } = this.data
      if (hasLostNextPage) {
        lostPage.PageIndex++
        this._getLostOrder()
      }
    },
    loadBroadOrder () {
      const { hasBroadNextPage, broadPage } = this.data
      if (hasBroadNextPage) {
        broadPage.PageIndex++
        this._getBroadOrder()
      }
    },
    bindBroadStatus (e) {
      const { index, orderstatus } = e.currentTarget.dataset
      let broadPage = 'broadPage.PageIndex'
      this.setData({
        broadOrderList: [],
        broadstatusIndex: index,
        [broadPage]: 1,
        OrderStatus: orderstatus,
      })
      this._getBroadOrder()
    },
    _getBroadOrder () {
      const params = {
        MallID: getApp().globalData.mallId,
        Page: this.data.broadPage,
        OrderStatus: this.data.OrderStatus,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/GetBroadcastRegistrationRecordList`, params, {
        successCallback: res => {
          const totalCount = res.d.totalCount
          const list = res.d.data
          const broadList = [...this.data.broadOrderList, ...list]
          this.setData({
            broadOrderList: broadList,
          })
          if (this.data.broadOrderList.length >= totalCount) {
            this.setData({
              hasBroadNextPage: false,
            })
          } else {
            this.setData({
              hasBroadNextPage: true,
            })
          }
        },
      })
    },
    tapname (e) {
      const { index, type, ordertype } = e.currentTarget.dataset
      this.setData({
        activeIndex: index,
        orderType: type,
        type: ordertype,
      })
      this.data.allOrders = []
      this.data.queueList = []
      this._getOrders(type)
    },
    _getOrders (type) {
      const rentUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList?tabStatus=8`
      let giftPage = 'giftPage.pageIndex'
      // eslint-disable-next-line default-case
      switch (type) {
      case 'all' :
        this.setData({
          // allOrders: [],
        })
        this._getAllOrders(0)
        break
      case 'gift':
        this.setData({
          [giftPage]: 1,
          status: 0,
          statusIndex: 0,
          orderList: [],
        })
        this._getGiftAndGoodsOrders()
        break
      case 'lost':
        let lostPage = 'lostPage.PageIndex'
        this.setData({
          [lostPage]: 1,
          lostOrderList: [],
        })
        this._getLostOrder()
        break
      case 'broadcast':
        let broadPage = 'broadPage.PageIndex'
        this.setData({
          broadOrderList: [],
          [broadPage]: 1,
        })
        this._getBroadOrder()
        break
      case 'goods':
        this.setData({
          [giftPage]: 1,
          status: 0,
          statusIndex: 0,
          orderList: [],
        })
        this._getGiftAndGoodsOrders()
        break
      case 'rent':
        common.goRoutePage(rentUrl)
        break
      case 'queue':
        this._getAllOrders(5)
        break
      }
    },
    bindStatus (e) {
      const { index, status } = e.currentTarget.dataset
      let giftPage = 'giftPage.pageIndex'
      this.setData({
        statusIndex: index,
        status,
        orderList: [],
        [giftPage]: 1,
      })
      this._getGiftAndGoodsOrders()
    },
    goDetail () {
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/orderDetail`
      common.goRoutePage(url)
    },
  })
)
