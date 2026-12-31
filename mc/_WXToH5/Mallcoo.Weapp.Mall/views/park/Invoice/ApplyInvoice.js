var util = require("../utils/util.js");
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '申请开票',
    orderList: [],
    pageIndex: 1,
    pageSize: 10,
    isNormal: false,
    hasData: false,//是否有数据
    loadData: true, //是否加载数据，如果已到达尾部，不需要再加载
    loading: false,//加载状态
    loadText: "加载中",
    showLoadText: true,
    btnEnable: false,//按钮状态
    isCheckAll: false,//是否选中全部
    totalAmount:0,//合计金额
    isShow_modal: false,
    content_modal: '',
    //埋点信息
    _st_data: {
      _cp: "invoice/Applyinvoice",
      _tit: "申请开票"
    },
    isParkInvoice: false, //是否分车场开票
    curParkID: 0,
    hasCheckedCount: 0,
    IsPark: 0,
    shareData: {
      ShareTitle: '申请开票'
    }
  },
  onLoad: function (options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0
    });
  },
  // 校验是否能开票
  validateInvoice(item) {
    // 能开票的情况：支付渠道为线上和无感 且 支付金额大于0 且 订单状态为成功 且 未开过票
    return [0, 2].includes(item.PayChannel) && item.NeedPayAmount > 0 && item.OrderStatus && !item.InvoiceStatus
  },
  //查询列表
  getList: function () {
    let self = this;
    if (!self.data.loadData) {
      return;
    }
    var postData = {
      MallID: self.data.mallID,
      IsCheckInvoice: true,
      pageIndex: self.data.pageIndex,
      pageSize: self.data.pageSize,
      UUID: common.getLigthUID()
    };

    self.setData({
      loading: true,
    })

    util.invokeAPI_Util(util.apiPrefix("/ParkFee/GetListICenter"), postData).then(res => {

      self.setData({ loading: false });

      let result = res.d;
      let _pageIndex = self.data.pageIndex;
      //没有数据
      if (_pageIndex == 1 && (result == null || result.length == 0))
      {
        self.setData({
          isNormal: true,
          loadData: false,
          hasData: false,
          showLoadText: false
        })
      }
      else if (result == null || result.length == 0) {
        self.setData({
          isNormal: true,
          loadData: false,
          loadText: "以上为全部",
          showLoadText: false
        })
      }
      else {
        let nowRes = [];
        for (let i = 0; i < result.length; i++) {
          result[i].FreeAmount = util.priceToYuan((result[i].ParkingFee - result[i].NeedPayAmount));
          result[i].NeedPayAmount = util.priceToYuan(result[i].NeedPayAmount);
          if (result[i].PayTime) {
            result[i].PayTime = common.dateFormat(result[i].PayTime, "yyyy-MM-dd HH:mm");
          }
          result[i].isChecked = false;
          if(self.data.isParkInvoice) {
            // 如果是分车场开票，还需要排除不属于当前车场的开票单
            result[i].disabled = (self.data.curParkID != 0 && result[i].ParkID != self.data.curParkID) || !this.validateInvoice(result[i])
          } else {
            result[i].disabled = !this.validateInvoice(result[i])
          }
          nowRes.push(result[i]);
        }

        let list = self.data.orderList.concat(nowRes);
        let filterList = list.filter(item => !item.disabled)
        let isCheckAll = filterList.length && filterList.every(item => item.isChecked)

        if (result.length < self.data.pageSize) {
          self.setData({
            isNormal: true,
            isCheckAll: isCheckAll,
            hasData: true,
            orderList: list,
            loadData: false,
            loadText: "以上为全部",
          })
        } else {
          self.setData({
            isNormal: true,
            isCheckAll: isCheckAll,
            hasData: true,
            orderList: list,
            pageIndex: ++_pageIndex,
            //loadText: "点击查看18年9月-18年11月缴费记录",
          })
        }
      }
    }).catch(res => {
      wx.showToast({
        icon: 'none',
        title: '加载失败'
      })
    });
  },
  //获取更多
  getMore: function () {
    if (!this.data.loading) {
      this.getList();
    }
  },
  //单选
  checkOne(e) {
    const { id } = e.currentTarget.dataset
    let list = this.data.orderList
    let total = this.data.totalAmount
    const targetItem = list.find(item => item.OrderID == id)

    // 如果不支持选中
    if (targetItem.disabled) return

    // 如果是分车场开票
    if (this.data.isParkInvoice) {
      if (this.data.curParkID == 0) {
         this.data.curParkID = targetItem.ParkID
         list.forEach(item => {
            item.disabled = item.ParkID != this.data.curParkID || !this.validateInvoice(item)
         })
      }
    }
    
    // 如果不支持选中
    if (!this.validateInvoice(targetItem)) return

    targetItem.isChecked = !targetItem.isChecked

    if (targetItem.isChecked) {
      total += targetItem.NeedPayAmount - 0
    } else {
      total -= targetItem.NeedPayAmount - 0
    }

    // 是否都没有选中
    const filterList = list.filter(item => !item.disabled)
    const noChecked = filterList && filterList.every(item => !item.isChecked)

    // 没有选中项，重置disabled项
    if (noChecked && this.data.isParkInvoice) {
      this.data.curParkID = 0
      list.forEach((item) => {
        item.disabled = !this.validateInvoice(item)
      })
    }

    // 是否都选中了
    const filterList2 = list.filter(item => !item.disabled)
    const isCheckAll = filterList2 && filterList2.every(item => item.isChecked)

    this.setData({
      isCheckAll,
      orderList: list,
      btnEnable: total > 0,
      totalAmount: util.signFigures(total)
    })
  },
  //全选
  checkAll: function () {
    if (this.data.isParkInvoice) return

    let list = this.data.orderList;
    let checkAll = this.data.isCheckAll;
    let total = 0;
    
    for (let i = 0; i < list.length; i++) {
      if (list[i].disabled) continue;
      list[i].isChecked = !checkAll;
      if (list[i].isChecked)
        total += list[i].NeedPayAmount - 0;
    }
    
    this.setData({
      isCheckAll: !checkAll,
      orderList: list,
      btnEnable: total > 0,
      totalAmount: util.signFigures(total)
    })
  },
  //确认开票-电子发票
  confirmApply:function(){
    let self = this;
    
    if (self.data.loading) {
      return;
    }
    self.setData({
      loading: true,
    })
    let list = self.data.orderList;
    let orderIds =[];
    for (let i = 0; i < list.length;i++){
      if (list[i].isChecked){
        orderIds.push(list[i].OrderID)
      }
    }
    if(orderIds.length == 0){return;}
    var PkIds = []
    PkIds.push(self.data.curParkID)
    var postData = {
      UID: self.uid || 0,
      MallID: self.data.mallID,
      OrderIDs: orderIds,
      ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?pid=${self.data.pid}`,
      IsPark: self.data.IsPark,
      PkIds: PkIds,
      UUID: common.getLigthUID()
    };
    
    util.invokeAPI_Util(util.apiPrefix("/Invoice/ApplyIC"), postData).then(res => {
      self.setData({
        loading: false,
      })
      if(res != null && res.d != null){
        let data = res.d
        if(res.m != 1){
            self.setData({
              isShow_modal: true,
              content_modal: res.e || ''
            })
            return;
        }
        if (!common.isNullOrEmpty(data.ReturnUrl)){
          util.newGoToPage(data.ReturnUrl);
          return;
        }
        else if (!common.isNullOrEmpty(data.InvoiceOrderNo)){
          util.newGoToPage(self.data.siteDomain_invoiceCenter + '/' + self.data.mallID +"/Invoice/Apply?orderno="+ data.InvoiceOrderNo);
          return;
        }
      }
    }).catch(res => {
      self.setData({
        loading: false,
      })
      if (res.m != undefined && res.m != null) {
        self.setData({
          isShow_modal: true,
          content_modal: res.e || ''
        })
        return;
      }
      wx.showToast({
        icon: 'none',
        title: '开票失败'
      })
    });
  },
  getInvocieSet() {
    let self = this;
    var postData = {
      MallID: self.data.mallID
    };

    util.invokeAPI_Util(util.apiPrefix("/Invoice/InvoiceSet"), postData).then(res => {
      console.log(res);
      if (res.m == 1 && res.d != null) {
        let data = res.d
        var IsParkInvoice = data.IsParkInvoice || 0
        self.setData({
          isParkInvoice: IsParkInvoice == 1
        })
        self.data.IsPark = IsParkInvoice
      }
      self.getList();
    });
  },
  modal_confirm(e){
    this.setData({
      isShow_modal: false
    })
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getInvocieSet()
    // this.getList();
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    this.getMore();
  },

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
      title: this.data.shareData.ShareTitle,
    }
  },
}))