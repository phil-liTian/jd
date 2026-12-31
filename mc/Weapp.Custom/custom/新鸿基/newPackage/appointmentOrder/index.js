// newPackage/user/centerTransfer/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageIndex:1,
      pageSize:15,
      hasNextPage:false,
      orderList:[],
      type:1,
      status:null,
      statusName:"全部状态",
      statusList:[{
        statusName:'全部状态',
        status:null
      },{
        statusName:'待审核',
        status:0
      },{
        statusName:'已取消',
        status:3
      },{
        statusName:'已驳回',
        status:2
      },{
        statusName:'已审核',
        status:1
      }]
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getOrders()
    },
    choiceTime () {
      const {type} = this.data;
      let types = type == 0? 1:0
      this.setData({
        type:types,
        pageIndex:1,
        orderList:[]
      })
      this.getOrders()
    },
    changeStatus (e) {
      const value = +e.detail.value
      console.log(value)
      const {statusList} = this.data;
      const status = statusList[value].status;
      const statusName = statusList[value].statusName;
      this.setData({
        statusName,
        status,
        pageIndex:1,
        orderList:[]
      })
      this.getOrders()
    },
    loadMore () {
      const {hasNextPage} = this.data;
      if (hasNextPage) {
        this.data.pageIndex++;
        this.getOrders()
      }
    },
    async getOrders () {
      const params = {
        MallID:getApp().globalData.mallId,
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize,
        type:this.data.type,
        status:this.data.status
      }
      const {d:{data}} = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFC/GetVenueOrderList`,params)
      console.log('顶单列表',data)
      const list = data?.data;
      if (list.length < this.data.pageSize) {
        this.setData({
          hasNextPage:false
        })
      } else {
        this.setData({
          hasNextPage:true
        })
      }
      const orderList = [...this.data.orderList,...list]
      for (const item of orderList) {
        item.statusName = this.getStatusName(item.status).str
        item.statusClass = this.getStatusName(item.status).strClass

        item.appointDate = this.getAppointDate(item.appointmentDate,item.appointmentStartTime,item.appointmentEndTime)
      }
      this.setData({
        orderList
      })
    },
    getStatusName (status) {
      let str = '';
      let strClass = ''
      switch (status) {
        case 0:
          str = '待审核';
          break;
        case 1:
          str = '已审核';
          strClass = 'verify'
          break;
        case 2:
          str = '已驳回';
          strClass = 'reject'
          break;
        case 3:
          str = '已取消';
          strClass = 'cancel'
          break;
      }
      return {
        str,
        strClass
      }
    },

    getAppointDate (date,startTime,endTime) {
      let appointTime = '';
      const appDate = common.dateFormat(date,'yyyy-MM-dd')
      const appStartTime = `${startTime}`.substr(0,2) + ':' + `${startTime}`.substr(2,4)
      const appEndTime = `${endTime}`.substr(0,2) + ':' + `${endTime}`.substr(2,4)
      appointTime = `${appDate} ${appStartTime}-${appEndTime}`
      return appointTime
    },

    cancelOrder (e) {
      const {item:{id}} = e.currentTarget.dataset;
      wx.showModal({
        title:'温馨提示',
        content:'确认取消预定?',

        success:res => {
          if (res.confirm) {
            this.cancelAppoint(id)
          }
        }
      })
    },
    cancelAppoint (id) {
      const params = {
        id,
        MallID:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFC/CancelVenue`,params,{
        successCallback:res => {
          if (res.d.data) {
            this.setData({
              orderList:[],
              pageIndex:1
            })
            this.getOrders()
          } else {
            common.showToast(res.d.msg)
          }
        }
      })

    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
