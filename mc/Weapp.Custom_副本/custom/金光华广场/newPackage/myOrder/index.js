const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    data:{
      actStatus:0,
      tabsData:[{
        name:"全部",
        status:0,
      },{
        name:"已完成",
        status:10,
      },{
        name:'待支付',
        status:2
      },{
        name:'已取消',
        status:30
      }],
      orderList:[],
      pageIndex:1,
      pageSize:10,
      lastPage:false,
      isShow:false
    },
    onLoad() {
      this._getOrders();
    },
    onReady() {
      this.popPay = this.selectComponent("#popPay");
    },
    refreshList () {
      this.setData({
        orderList:[],
        pageIndex:1,
      })
      this._getOrders()
    },
    loadMore () {
      let {lastPage,pageIndex} = this.data;
      if (!lastPage) {
        pageIndex ++;
        this.setData({
          pageIndex:pageIndex
        })
        this._getOrders()
      }
    },
    _getOrders () {
      const orderList = this.data.orderList
      const params = {
        MallID: getApp().globalData.mallId,
        orderStatus:this.data.actStatus,
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoredCardOrderList`,params,{
        successCallback: res => {
          console.log('订单列表',res)
          const {data,totalCount} = res.d.data;
          for (const ele of data) {
            ele.payTime =  ele.payTime?.replace(/T/g, " ")
          }
          this.setData({
            totalCount,
            orderList:[...orderList,...data]
          })
          if (totalCount > this.data.orderList.length) {
            this.setData({
              lastPage:false
            })
          } else {
            this.setData({
              lastPage:true
            })
          }
        }
      })
    },
    changeOrderStatus (e) {
      const {status} = e.currentTarget.dataset;
      this.setData({
        orderList:[],
        pageIndex:1,
        actStatus:status
      })
      this._getOrders()
    },
    confirmClick (e) {
      console.log(e.detail.orderID)
      console.log(e.detail.userId)
      const params = e.detail;
      const postData = {
        ...params,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/CancelOrder`,postData,{
        successCallback: res => {
          if (res.d.data) {
            this.setData({
              pageIndex:1,
              orderList:[]
            })
            
            this._getOrders()
          }
        }
      })

    },
    clickPay (e) {
      const payOrderID = e.detail
      this.popPay.accquireOrderInfo(payOrderID)
      this.setData({
        isShow:true
      })
    },
  })
)