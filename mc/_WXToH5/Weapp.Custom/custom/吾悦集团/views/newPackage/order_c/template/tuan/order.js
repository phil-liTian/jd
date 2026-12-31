const common = require("../../../../../utils/common.js");
const data = {
    loading_tuan:false,//加载状态
    count_tuan:5,//订单查询数量
    dataSource_tuan: 10,
    last_tuan:'',//最后一条记录ID
    pi_tuan: 1,
    orderStatus_tuan:"",
    loadmsg_tuan: "加载中",
    dataNone_tuan: "none",
    _loadlist_tuan: true, //是否加载列表，如果列表已到达尾部，不需要再加载
    listdata_tuan:[],//列表数据
    navigationBarHeight_tuan: (getApp().globalData.statusBarHeight + 44),
    windowHeight_tuan: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    dateNow_tuan:'',//服务器时间，
    expriemData_tuan:'',
    time_tuan:{},//倒计时时间
    statusText_tuan:"",//订单状态
    statusClass_tuan:"",//订单状态颜色
    intervalStarted_tuan: false, //定时器是否开启
    setTimeInterval_tuan: "",
    categories_tuan: [{
      Id: '',
      Name: "全部",
    }, {
        Id: '0-10',
        Name: "待支付",
      },
      {
        Id: '40-50-60-61',
        Name: "已支付",
      },
      {
        Id: '20-30-70-80',
        Name: "订单关闭",
      }
    ],
    indexNum_tuan: 0,
};
const fn = {
  getList_tuan: function (first) { //first:是否初次加载
    let self = this;
    if (!this.data._loadlist_tuan) {
      return
    }

    var postData = {
      MallId: getApp().globalData.mallId,
      Count: self.data.count_tuan,
      CutId: self.data.last_tuan,
      OrderStatus: self.data.orderStatus_tuan,
      DataSource: self.data.dataSource_tuan,
      PageIndex: self.data.pi_tuan
    };
    this.setData({
      loading_tuan: true
    });
    common.invokeAPI(self.domain + 'api/tuan/Order/ListById2', postData, {
      successCallback: function (res) {
        var list = null;//订单List
        
        if (res != null && res.d != null)
          list = res.d.Orders;
        if (list == null) {
          let loadmsg;
          let dataNone_tuan = "none";
          if (first) {
            loadmsg = "";
            dataNone_tuan = "display";
          } else {
            loadmsg = "以上为全部";
          }
          self.setData({
            _loadlist_tuan: false,
            loadmsg_tuan: loadmsg,
            dataNone_tuan: dataNone_tuan
          })
        }else{
          let loadmsg;
          let dataNone_tuan = "none";
          if (list.length == 0) {
              if (first) {
                loadmsg = "";
                dataNone_tuan = "display";
              } else {
                loadmsg = "以上为全部";
              }
            self.setData({
              loadmsg_tuan: loadmsg,
              dataNone_tuan: dataNone_tuan,
            })
          } else {
              if (list.length < self.data.count_tuan){
                self.setData({
                  _loadlist_tuan: false,
                  loadmsg_tuan : "以上为全部",
                })
              }
            self.handel_tuan(list, res.d.NewPay);
          } 
        }

        self.handleInterval_tuan();
        self.setData({
          loading_tuan: false
        })
       
      },

      })
    
  },
  handel_tuan: function (data, newPay){
    let self = this;
    var bindButton = false;
    var list = self.data.listdata_tuan;
    var pi_tuan = self.data.pi_tuan;
    var lastID = '';
    if (data.length > 0){
      pi_tuan++;
    }
    for (var i in data) {
      lastID = data[i].Id;
      var imgSrc = '';//Logo
      
      if (!common.isNullOrEmpty(data[i].TuanSmallImage))
        imgSrc = common.formatImgUrl(data[i].TuanSmallImage, 160, 160);
      else
        imgSrc = common.formatImgUrl(data[i].TuanBigImage, 750, 750, 1);
      data[i].imgSrc = imgSrc;
      data[i].TuanPrice = self.ShowMoney_tuan(data[i].TuanPrice);
      data[i].type = data[i].TuanType == 1 ? '普通团购' : data[i].TuanType == 3 ? '秒杀' : '多人拼团';
      data[i].c_time = common.dateFormat(new Date(data[i].CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
      data[i].timeCounter = common.dateFormat(new Date(data[i].CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
      
      var orderRedirect = '';
      var orderClass = '';
      var oldPayUri = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Order/Payment?oid=' + data[i].Id;
      //var newPayUri = '';//GetNewPayUri(data[i].Id);
      var orderDetailUri = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/detail?oid=' + data[i].Id;
      switch (data[i].OrderStatus) {
        case 0://初始化
        case 10://待支付
          // self.data.statusText_tuan = '待支付';
          // self.data.statusClass_tuan = 'cor-blue';
          if (newPay) {
            if (data[i].PayOrderCreated)
              orderRedirect = orderDetailUri;//   newPayUri;
            else {
              bindButton = true;
              orderClass = 'createpayorderbtn';
            }
          } else {
            orderRedirect = oldPayUri;
          }
          //timeCounter = '倒计时：<em class="m"></em>分<em class="s"></em>秒';
          //self.countdown_tuan(data[i], +new Date(data[i].ExpireTimestamp * 1000));
          break;
        case 20://已取消
        case 30://已过期
          self.data.statusText_tuan = '订单关闭';
          self.data.statusClass_tuan = 'f_color999';
          orderRedirect = orderDetailUri;
          break;
        case 40://已支付
        case 50://等待发货
        case 60://已完成
        case 61://发货失败
          self.data.statusText_tuan = '已支付';
          self.data.statusClass_tuan = 'f-green';
          orderRedirect = orderDetailUri;
          break;
        case 70://订单关闭
        case 80://订单关闭
          self.data.statusText_tuan = '订单关闭';
          self.data.statusClass_tuan = 'f_color999';
          orderRedirect = orderDetailUri;
          break;
      }
      if (data[i].TuanType == 2){
        switch (data[i].GroupStatus) {
          case 0://初始化
            break;
          case 10://待开团
            self.data.statusText_tuan = '待支付';    
            self.data.statusClass_tuan = 'cor-blue';         
            break;
          case 20://拼团中
            self.data.statusText_tuan = '已支付，待拼单';  
            self.data.statusClass_tuan = 'fc_default';  
            //data[i].showbt = true;   
            //data[i].btText = "邀请好友"; 
            break;
          case 30://拼团失败
            self.data.statusText_tuan = '拼单失败';
            self.data.statusClass_tuan = "f_tipcolor";   
            data[i].showbt = true; 
            data[i].btText = "重新发起"; 
            break;
          case 40://拼团成功
            self.data.statusText_tuan = '拼团成功';
            self.data.statusClass_tuan = "f-green";
            break;
        }
        if(data[i].OrderStatus == 30){
          self.data.statusText_tuan = '订单关闭';
        }
      }
      data[i].statusText = self.data.statusText_tuan;
      data[i].statusClass = self.data.statusClass_tuan;
      data[i].orderRedirect = orderDetailUri;
      list.push(data[i]);
    }
    self.setData({
      listdata_tuan: list,
      last_tuan: lastID,
      pi_tuan: pi_tuan
    })
    if (bindButton){

    }
  },
  reGroup_tuan: function(e){
    let tid = e.currentTarget.dataset.tid;
    let url = this.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + tid; //跳转链接;
    common.goRoutePage(url)
  },
  ShowMoney_tuan : function (money) {
    return money.toFixed(2)
  },
  //处理定时器
  handleInterval_tuan: function () {
    if (this.data.listdata_tuan == null || this.data.listdata_tuan.length == 0) {
      return;
    }
    if (this.data.intervalStarted_tuan) {
      return;
    }
    this.setData({
      intervalStarted_tuan: true,
    });
    //todo 开启定时器
    this.timeInterval_tuan();
  },
  timeInterval_tuan: function () {
    var self = this;
    self.countdown_tuan();
    var setTimeInterval_tuan = setInterval(function () {
      self.countdown_tuan();
    }, 1000);
    self.setData({
      setTimeInterval_tuan: setTimeInterval_tuan
    });
  },
  countdown_tuan: function () {

    let list = this.data.listdata_tuan;
    let self = this;
    var now = +new Date();
    let dateNow_tuan = +new Date();// +new Date(order.ServiceTimestamp * 1000);//ServiceTimestamp +new Date();
    if (list.length == 0)
      return;
    for (var i in list) {
      var order = list[i];
      switch (order.OrderStatus) {
        case 10://待支付
          var exprimdata = +new Date(order.ExpireTimestamp * 1000);
          order.exprimdata = +new Date(order.ExpireTimestamp * 1000);
          if (dateNow_tuan < +new Date(order.ExpireTimestamp * 1000)) {
            order.statusText = '待支付';
            order.statusClass = 'cor-blue';
            var leftTime = parseInt((+new Date(order.ExpireTimestamp * 1000) - now) / 1000);
            var s = leftTime % 60;//秒
            var m = parseInt(leftTime / 60 % 60);//分
            let time = {
              minute: m,
              second: s
            };
            order.time= time;
          }else{
            //clearInterval(self.data.setTimeInterval_tuan)
            //list.splice(i,1);
            order.statusText = '订单关闭',
            order.statusClass = 'f_color999'
            
          }
      }
      list[i]=order;
    }
      //dateNow_tuan += 1000;
      if(list.length > 0){
        this.setData({
          listdata_tuan: list,
          dateNow_tuan: dateNow_tuan,
        });
      }else{
        this.setData({
          loadmsg_tuan:'',
          dataNone_tuan:"display"
        })
      }
      

  },
  
  //订单状态按钮点击
  
  orderstateBtnClicked_tuan: common.throttle(function(e){
    var self = this;
    var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum_tuan;
    var status = self.data.categories_tuan[navigitionIndex].Id;
    this.setData({
      indexNum_tuan: navigitionIndex,
      orderStatus_tuan: status,
      _loadlist_tuan: true,
      dataNone_tuan: "none",
      last_tuan:'',
      loadmsg_tuan: "",
      pi_tuan:1,
      listdata_tuan: [] //清空列表
    })
    if (e != undefined) {
      this.getList_tuan(true);
    }
  },300),
  loadMore_tuan: function () {
    //console.log("loadMore");
     this.getList_tuan(false);
   },
  gotoTuan_tuan: function () {
    let url = this.data.tuanUrl;
    common.goRoutePage(url, "redirectTo");
  },
}

const expObjTuan = {
  data,
  fn
}

module.exports = expObjTuan