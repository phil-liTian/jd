const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    _tid: 0,
    st_rid: 0,
    st_title: "",
    applied: false,
    tuanType: 1,
    detailData: {},
    detailTuanTime: {},
    tuanStartTime: 0,
    tuanEndTime: 0,
    paidMembersOnly: false,
    detailButton: false,
    updateStatusData: '',
    meberCard: '',
    sharedData: {},
    newPay: false,
    purchaseList: [],
    payButtonText: '设置提醒',
    payButtonStatus: false,
    shareData: {},
    isShowMemberLimitModal: false,
    isShowRefuseConModal: false,
    isShowApplyMessageModal: false,
    beginShare: false,
    refuseTitle: '',
    refuseCon: '',
    applyMessageResult: '',
    applyMessageCon: '',
		statusRemarks:[],
    isOpen: false,
    groupListShow: false,
    maskShow: false,
    groupOrderShow: false,
    groupOrder: {}, //拼单信息
    groupDetail: {}, //拼单详情
    serverTime: "", //系统时间
    setTimeInterval: "",
    setListInterval: "",
    timeDiff: 0,
    timer: 0,
    backPreShow: false,
    pinTuanEndShow: false,
    pinState: '',
    isHiddenFriends: false,
    //canvas所需变量
    qrImg:'',
    goodsImg: '',
    logoImg: '',
    rightImg: '',
    posterCanShare: false,
    isfloatShow: false,  //是否显示浮层
    activityLimitShow: false,
    activityLimitDes:""
  },
  getdata: function() {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      TuanId: this.data._tid,
      DataSource: 10
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/Detail', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          var dataResult = res.d;
          self.data.applied = dataResult.Applied;
          self.data.newPay = dataResult.NewPay;
          self.data.tuanStartTime = dataResult.Tuan.BeginTime;
          self.data.tuanEndTime = dataResult.Tuan.EndTime;
          self.data.tuanType = dataResult.Tuan.type;
          self.data.paidMembersOnly = dataResult.Tuan.PaidMembersOnly;
          self.handel_Tuan(dataResult.Tuan, dataResult.IsLimit, dataResult.Tuan.ActivityDes);
          self.handel_Goods(dataResult.TuanGoods);
          dataResult.Tuan.bigImageShare = common.formatImgUrl(dataResult.Tuan.BigImage, 680, 380, 1);
          dataResult.Tuan.qrSharePath = "/" + getApp().globalData.mallId + "/tuan/detail?id=" + self.data._tid; //跳转链接
          dataResult.Tuan.qrShare = self.domain + "a/liteapp/api/WxMiniAppCode/GetWxaCodeUnlimit2?appid=" + getApp().globalData.appId + "&path=";
          dataResult.Tuan.BigImage = common.formatImgUrl(dataResult.Tuan.BigImage, 738, 410, 1);
          //dataResult.Tuan.Readme = common.formatRichText(dataResult.Tuan.Readme);
          //dataResult.Tuan.Detail = common.formatRichText(dataResult.Tuan.Detail);
          console.log(dataResult.Tuan.bigImageShare);
          console.log(dataResult.Tuan.qrShare);
          dataResult.Tuan.Price = self.ShowMoney(dataResult.Tuan.Price),
          dataResult.Tuan.MarketPrice = self.ShowMoney(dataResult.Tuan.MarketPrice);
          dataResult.Tuan.GroupPrice = self.ShowMoney(dataResult.Tuan.GroupPrice);
          if (common.isNullOrEmpty(dataResult.Tuan.ActivityDes)){
            self.setData({
              isfloatShow: false
            })
          }else{
            self.setData({
              isfloatShow: true
            })
          }
          if (dataResult.Tuan.Type == 2){
            dataResult.Tuan.qrPrice = dataResult.Tuan.GroupPrice;
            self.setData({
              isHiddenFriends: false
            })
            if (dataResult.Tuan.GroupMasterPrice > 0){
              dataResult.Tuan.isHaveGMPrice = true
            }else{
              dataResult.Tuan.isHaveGMPrice = false
            }
          }else{
            dataResult.Tuan.qrPrice = dataResult.Tuan.Price;
            self.setData({
              isHiddenFriends: true
            })
          }
          var str2 = '';
          var strbuy = '';
          var text = dataResult.Tuan.Type == 3 ? "马上抢" : "立即抢购";
          var str = '';
          if (dataResult.IsLimit && dataResult.BuyLimit == 0) {
            str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已达上限</button>';
          }
          if (dataResult.ServerTime <= dataResult.Tuan.BeginTime) {
            text = self.data.applied ? "取消提醒" : "设置提醒";
            self.setData({
              payButtonText: text
            });
            var style = self.data.applied ? ' style="background-color: #f4f4f4 !important;color:#ff8500"' : '';
            str = '<button class="flm-pay-btn fr" id="btngopay" onclick="detail.applyMsg()"' + style + '>' + text + '</button>';
          } else {
            if (dataResult.Tuan.IsHidePresetBuy == null || dataResult.Tuan.IsHidePresetBuy != true) {
              strbuy = '<em class="fc_default font14">' + dataResult.Tuan.TotalSaled + '</em>人已团';
            }
            str2 = dataResult.Tuan.Type == 3 ? '<em class="fc_default font14">仅剩' + dataResult.Tuan.Stock + '</em>件' : strbuy;
          }
          if (dataResult.Tuan.Stock <= 0) {
            str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已售罄</button>';
          }
          if (dataResult.ServerTime >= dataResult.Tuan.EndTime) {
            str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已结束</button>';
            str2 = '';
          }
          if (str.length < 1) {
            self.data.detailButton = true;
          }
          let pinState = "";
          if (dataResult.Tuan.Type == 2) {
            self.groupOrderListInterval();
            if (dataResult.Tuan.EndTime - dataResult.ServerTime < dataResult.Tuan.ExpireSeconds) {
              pinState = "disabled"
            }
            if (dataResult.Tuan.GroupPeopleNumber > dataResult.Tuan.Stock) {
              pinState = "disabled"
            }
          }
          self.setData({
            detailData: dataResult,
            detailButton: self.data.detailButton,
            pinState: pinState
          });
          //self.getCanvasImg();
        }
      },
      errorCallback: function(res) {
        
        if (res != null) {
          if (res.m == 1601 || res.m == 1602 || res.m == 1607 || res.m == 1608){
            self.setData({
              backPreShow: true
            })
          }else{
            common.showToast(res.e)
          }
            
          //common.goRoutePage(self.domain + "a/tuan/" + getApp().globalData.mallId + '/tuan/index');
        }
      }
    })
  },

  getGroupOrderList: function() {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      TuanId: this.data._tid,
      UserId: this.getUid(),
      Count: 10
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/GetGroupOrderList', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          let serverTime = res.d.ServerTime * 1000;
          let now = Date.now();
          let timeDiff = now - serverTime;
          let groupOrders = res.d.GroupOrders;
          if (groupOrders.length > 0) {
            clearInterval(self.data.setTimeInterval);
            let timer = 0;
            self.setData({
              timer: timer
            })
            for (var i in groupOrders) {
              if (common.isNullOrEmpty(groupOrders[i].LeaderAvatar)) {
                groupOrders[i].LeaderAvatar = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
              } else {
                if (groupOrders[i].LeaderAvatar.indexOf("http") == -1) {
                  groupOrders[i].LeaderAvatar = common.formatImgUrl(groupOrders[i].LeaderAvatar, 48, 48, 1, 80);
                }
              }
              if (!common.isNullOrEmpty(groupOrders[i].ExpireTime)) {
                groupOrders[i].ExpireTime = groupOrders[i].ExpireTime * 1000;
              }
              let groupMemberInfos = groupOrders[i].GroupMemberInfos;
              if (groupMemberInfos.length > 0) {
                for (var n in groupMemberInfos) {
                  if (common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                    groupMemberInfos[n].Avatar = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
                  } else {
                    if (groupMemberInfos[n].Avatar.indexOf("http") == -1) {
                      groupMemberInfos[n].Avatar = common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80);
                    }
                  }
                }
              }
            }
            self.timeInterval();
          }
          let groupOrder = res.d;
          self.setData({
            serverTime: serverTime,
            timeDiff: timeDiff,
            groupOrder: groupOrder
          })
        }
      },
      errorCallback: function(res) {
        common.showToast(res.e)
      }
    })
  },
  touchmoveTap(e) {
    console.log('touchmoveTap', e)
  },
  getUid: function() {
    return common.getCookie("_uid") || "";
  },
  groupOrderListInterval: function() {
    var self = this;
    self.getGroupOrderList();
    var setListInterval = setInterval(function() {
      self.getGroupOrderList();
    }, 30000);
    self.setData({
      setListInterval: setListInterval
    });
  },

  timeInterval: function() {
    var self = this;
    var setTimeInterval = setInterval(function() {
      self.countDown();
    }, 100);
    self.setData({
      setTimeInterval: setTimeInterval
    });
  },
  countDown: function() {
    let groupOrder = this.data.groupOrder;
    if (groupOrder == null) {
      return;
    }
    let list = groupOrder.GroupOrders;
    if (list.length == 0) {
      return;
    }
    let groupDetail = this.data.groupDetail;
    let timer = this.data.timer;
    let serverTime = this.data.serverTime;
    let isDetailInList = false;
    for (var i in list) {
      let expire = list[i].ExpireTime;
      if (!common.isNullOrEmpty(expire)) {
        let timeDifference = expire - serverTime - timer; //时间差的毫秒数
        //console.log("timeDifference = " + timeDifference)
        if (timeDifference > 0) {
          var ms = Math.floor(timeDifference % 1000 / 100);
          var sec = Math.floor(timeDifference / 1000 % 60);
          var min = Math.floor(timeDifference / 1000 / 60 % 60);
          var hour = Math.floor(timeDifference / 1000 / 60 / 60 % 24);
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24);
          if (sec < 10) {
            sec = "0" + sec;
          }
          if (min < 10) {
            min = "0" + min;
          }
          if (hour < 10) {
            hour = "0" + hour;
          }
          var day = "";
          if (days > 0) {
            day = days + "天";
          }
          list[i].lastTime = "剩余" + day + hour + ":" + min + ":" + sec + "." + ms;
          if (groupDetail) {
            if (list[i].ID == groupDetail.ID) {
              isDetailInList = true;
              groupDetail.lastTime = list[i].lastTime;
            }
          }
          //console.log(list[i].lastTime)
        } else if (timeDifference == 0) {
          this.getGroupOrderList();
        }
      }
    }
    if (groupDetail && !isDetailInList) {
      let expire = groupDetail.ExpireTime;
      if (!common.isNullOrEmpty(expire)) {
        let timeDifference = expire - serverTime - timer; //时间差的毫秒数
        //console.log("timeDifference = " + timeDifference)
        if (timeDifference > 0) {
          var ms = Math.floor(timeDifference % 1000 / 100);
          var sec = Math.floor(timeDifference / 1000 % 60);
          var min = Math.floor(timeDifference / 1000 / 60 % 60);
          var hour = Math.floor(timeDifference / 1000 / 60 / 60 % 24);
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24);
          if (sec < 10) {
            sec = "0" + sec;
          }
          if (min < 10) {
            min = "0" + min;
          }
          if (hour < 10) {
            hour = "0" + hour;
          }
          var day = "";
          if (days > 0) {
            day = days + "天";
          }
          groupDetail.lastTime = "剩余" + day + hour + ":" + min + ":" + sec + "." + ms;
         
        } else if (timeDifference == 0) {
          
        }
      }
    }
    groupOrder.GroupOrders = list;
    timer += 100;
    this.setData({
      groupOrder: groupOrder,
      timer: timer,
      groupDetail: groupDetail
    });
  },

  checkMore: function() {
    this.setData({
      groupListShow: true,
      maskShow: true
    })
  },
  //关闭浮层
  closefloat:function(){
    this.setData({
      isfloatShow:false,
    })
  },
  //正在拼单弹框
  closepinpop: function() {
    this.setData({
      groupListShow: false,
      maskShow: false
    })
  },
  getGroupOrder: function(e) {
    let groupId = e.currentTarget.dataset.gid;
    let isOffered = e.currentTarget.dataset.offered;
    if (isOffered) {
      this.getCanvasImg(groupId);
      this.setData({
        beginShare: true,
        shareGid: groupId,
        sharePin: true,
        groupListShow: false,
        maskShow: false
      });
      return;
    }
    this.getGroupDetail(groupId);
    this.setData({
      groupListShow: false,
      groupOrderShow: true,
      maskShow: true
    })
  },
  getGroupDetail: function(groupId) {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      TuanId: this.data._tid,
      GroupId: groupId,
      UserId: this.getUid()
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/GetGroupDetail', postData, {
      successCallback: function(res) {
        console.log(JSON.stringify(res))
        if (res != null && res.d != null) {
          let groupDetail = res.d.GroupInfo;
          let pinTuanEndShow = false;
          let gid = self.data.gid;
          //console.log("gid = " + gid)
          if (groupDetail) {
            if (common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
              groupDetail.LeaderAvatar = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
            } else {
              if (groupDetail.LeaderAvatar.indexOf("http") == -1) {
                groupDetail.LeaderAvatar = common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80);
              }
            }
            let groupMemberInfos = groupDetail.GroupMemberInfos;
            if (groupMemberInfos.length > 0) {
              for (var n in groupMemberInfos) {
                if (common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                  groupMemberInfos[n].Avatar = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
                } else {
                  if (groupMemberInfos[n].Avatar.indexOf("http") == -1) {
                    groupMemberInfos[n].Avatar = common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80);
                  }
                }
              }
            }
            if (!common.isNullOrEmpty(groupDetail.ExpireTime)) {
              groupDetail.ExpireTime = groupDetail.ExpireTime * 1000;
            }
            if (gid && gid == groupDetail.ID) {
              if (groupDetail.IsOffered) {
                var orderDetailUri = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/detail?oid=' + groupDetail.OfferedOrderID;
                common.goRoutePage(orderDetailUri, "redirectTo");
                return;
              } else {
                if (groupDetail.ExpireTime <= res.d.ServerTime * 1000) {
                  pinTuanEndShow = true;
                }
                if (groupDetail.OfferedNumber >= groupDetail.GroupPeopleNumber) {
                  pinTuanEndShow = true;
                }
              }
              console.log("pinTuanEndShow = " + pinTuanEndShow)
              if (!pinTuanEndShow) {
                self.setData({
                  groupListShow: false,
                  groupOrderShow: true,
                  maskShow: true
                })
              }
            }
          }
          self.setData({
            groupDetail: groupDetail,
            pinTuanEndShow: pinTuanEndShow
          })
        }
      },
      errorCallback: function(res) {
        common.showToast(res.e)
      }
    })
  },
  closeorderpop: function() {
    this.setData({
      groupOrderShow: false,
      maskShow: false
    })
  },
  ShowMoney: function(money) {
    return money.toFixed(2)
  },
  handel_Tuan: function (data, isLimit, activityDes) {
    let self = this;
    var memberCard1 = '';
    if (data.CardTypes != undefined && data.CardTypes != null && data.CardTypes.length > 0) {
      for (var i = 0; i < data.CardTypes.length; i++) {
        memberCard1 += data.CardTypes[i] + "、";
      }
      memberCard1 = memberCard1.substring(0, memberCard1.length - 1);
    }
    self.setData({
      meberCard: memberCard1,
    });
    self.arrangeState(data, isLimit, activityDes);
    self.handelTime(data.BeginTime, data.EndTime, data.Type);

  },
	 //团购相关状态标记
  arrangeState: function (data, isLimit, activityDes){
		//团购类型标记
		var self = this;
		var type = "";
		var remarkarr=[];
		switch (data.Type) {
			case 1: type = ''; remarkarr.push(type); break;
			case 3: type = '[秒杀]'; remarkarr.push(type); break;
			default: type = '[多人拼团]'; remarkarr.push(type);
		}
		
		//限购标记
    if (common.isNullOrEmpty(activityDes)){
      var buylimit = "";
      if (isLimit) {
        var maxLimit = data.BuyLimit;
        if (data.BuyLimit > 50) {
          maxLimit = 50;
        }
        buylimit = '[限购' + maxLimit + '件]';
      } else {
        buylimit = '[不限购]';
      }
      remarkarr.push(buylimit);
    }
		//任性退标记
		var refundFree = "";
		if (data.CanRefund) {
			refundFree = '[任性退]';
			remarkarr.push(refundFree);
		}
		

		//过期退标记
		var expireRefund = "";
		if (data.ExpireAutoRefund) {
			expireRefund = '[过期退]';
			remarkarr.push(expireRefund);
		}
		

		//不可退逻辑
		var notAllowRefund = "";
		if (!refundFree && !expireRefund) {
			notAllowRefund = '[不可退]';
			remarkarr.push(notAllowRefund);
		}
		self.setData({
			statusRemarks:remarkarr
		})
    
	},
  //团购时间状态处理
  handelTime: function(beginTime, endTime, type) {
    let self = this;
    var correct = null;
    var dateNow = Math.round(new Date() / 1000);
    var postData = {};
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Common/ServerTime', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          dateNow = res.d;
          correct = res.d - Math.round(new Date() / 1000);
          var begin = beginTime;
          var end = endTime;
          if (dateNow < begin) { //团购未开始
            self.countdown(begin, 1, type, correct);
          } else {
            self.countdown(end, 2, type, correct);
          }
        }
      },
    })
  },
  //团购倒计时处理
  countdown: function(end, type, type2, correct) { //type: 1:团购未开始 2：团购已开始
    let self = this;
    var dateNow = Math.round(new Date() / 1000);
    var lastTimeClassStr;
    var lastTimeClass;
    var lastTimeClass2;
    if (correct != null) {
      dateNow = dateNow + correct;
    }
    if (dateNow < end) {
      var leftTime = parseInt(end - dateNow);
      var day = parseInt(leftTime / 3600 / 24);
      if (day == 0) { //团购开始倒计时
        if (type2 == 3) {
          lastTimeClassStr = type == 1 ? "距开始时间" : "距结束时间";
          lastTimeClass = type == 1 ? '' : 'going';
        } else {
          lastTimeClassStr = type == 1 ? "即将开始" : "距结束";
        }
        if (type == 1) { //团购未开始
          lastTimeClass2 = 'start';
        } else {
          lastTimeClass2 = 'over';
        }
      } else { //距团购开始大于一天
        if (type2 == 3) {
          lastTimeClass = type == 1 ? '' : 'end';
        } else {
          var text = type == 1 ? "开始" : "结束";
        }
      }
      setTimeout(function() {
        self.countdown(end, type, type2, correct);
      }, 1000);
    } else {
      self.UpdateStatus(type);
    };
    var wen = function(leftTime) {
      var s = leftTime % 60;
      var m = parseInt(leftTime / 60 % 60);
      var h = parseInt(leftTime / 3600 % 24);
      var ss = s < 10 ? ('0' + s) : s;
      var mm = m < 10 ? ('0' + m) : m;
      var hh = h < 10 ? ('0' + h) : h;
      let time = {
        hour: hh,
        minute: mm,
        second: ss
      };
      return time;
    }
    self.setData({
      detailTuanTime: {
        dateNow: dateNow,
        end: end,
        type: type,
        type2: type2,
        day: day,
        leftTme: wen(leftTime),
        lastTimeClassStr: lastTimeClassStr,
        lastTimeClass: lastTimeClass,
        lastTimeClass2: lastTimeClass2
      },
    })
  },
  UpdateStatus: function(type) {
    let self = this;
    var postData = {};
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Common/ServerTime', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          var data = res.d;
          var begin = self.data.tuanStartTime;
          var end = self.data.tuanEndTime;
          var correct = res.d - Math.round(new Date() / 1000);
          self.setData({
            updateStatusData: data,
          })
          if (data < self.data.tuanStartTime) {
            if (applied) {
              self.setData({
                payButtonText: "取消提醒"
              });
            } else {
              self.setData({
                payButtonText: "设置提醒"
              });
            }
            self.countdown(begin, 1, self.data.tuanType, correct);
          }
          if (data < self.tuanEndTime && data >= self.tuanStartTime) {
            self.countdown(end, 2, self.data.tuanType, correct);
          }
        }
      },
      errorCallback: function(res) {
        wx.showToast({
          title: res.e,
        });
        if (res != null) {
          if (res.m == 1601 || res.m == 1602 || res.m == 1607)
            common.goRoutePage(self.domain + "a/tuan/" + getApp().globalData.mallId + '/tuan/index');
        }
      }
    })
  },
  handel_Goods: function(data) {
    if (data != null && data.length > 0) {
      let quanList = data.map(item => {
        return {
          ID: item.CouponPutId,
          showCustomText: true,
          quanText: 'X1',
        }
      })
      this.setData({
        customQuanData: {
          maxDisplay: 2, //最大展示条数
          quanList
        }
      })
    }
  },
  checkMarketActivityLimit: function() {
    
  },
  applyMsg: function() {
    let self = this;
    var postData = {
      TuanId: self.data._tid,
      Canceled: self.data.applied,
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'TuanMessage/ApplyMessage', postData, {
      successCallback: function(res) {
        if (res.d) {
          self.setData({
            applied: !self.data.applied,
          });
        }
        if (self.data.applied) {
          self.setData({
            payButtonText: "取消提醒",
            isShowApplyMessageModal: true,
            applyMessageResult: '设置成功',
            applyMessageCon: '将于开抢前5分钟提醒您！'
          });
          // wx.showModal({
          //   title: '设置成功',
          //   content: '将于开抢前5分钟提醒您！',
          //   showCancel: false,
          //   confirmText: '知道了',
          // })

        } else {
          self.setData({
            payButtonText: "设置提醒",
            isShowApplyMessageModal: true,
            applyMessageResult: '取消提醒成功',
            applyMessageCon: '您可能会错失抢购机会哦~'
          });
          // wx.showModal({
          //   title: '取消提醒成功',
          //   content: '您可能会错失抢购机会哦~',
          //   showCancel: false,
          //   confirmText: '知道了',
          // })
        }
      }
    });
  },
  //会员专享弹框
  memberLimit: common.throttle(function() {
    // let self = this;
    // var str = '本活动仅限' + self.data.detailData.Tuan.PaidMembersName + '可参与'
    // var str1 = self.data.meberCard
    // wx.showModal({
    //   title: '以下等级卡可购买',
    //   content: str1 + str,
    //   showCancel: false,
    //   confirmText: "知道了",
    // });
    this.setData({
      isShowMemberLimitModal: true
    })
  }),
  showRefuse: common.throttle(function() {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/RefundReadme', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          self.setData({
            refuseTitle: '退款详情',
            refuseCon: res.d,
            isShowRefuseConModal: true
          })
        }
      }
    })
  }),

  pay: common.throttle(function(e) {
    let type = e.currentTarget.dataset.type;
    let gid = e.currentTarget.dataset.id;
    if (type == 2 && gid == 0) {
      console.log(this.data.detailData.Tuan.EndTime * 1000 - (Date.now() - this.data.timeDiff))
      console.log(this.data.detailData.Tuan.ExpireSeconds * 1000)
      if (this.data.detailData.Tuan.EndTime * 1000 - (Date.now() - this.data.timeDiff) < this.data.detailData.Tuan.ExpireSeconds * 1000) {
        wx.showToast({
          icon: 'none',
          title: '开团有效期已过',
        });
        return;
      }
      if (this.data.detailData.Tuan.GroupPeopleNumber > this.data.detailData.Tuan.Stock) {
        wx.showToast({
          icon: 'none',
          title: '当前库存不足 无法开团',
        });
        return;
      }
    }
    let self = this;
    self.setData({
      payButtonStatus: true,
    })
    if (!common.isLogin()) {
			let pageUrl = self.pageUrl;
			common.goAuthPage(pageUrl);
      // 去登陆界面
    } else {
      // if (common.isNullOrEmpty(this.data.detailData.Tuan.ActivityDes)) {
      //   self.checkUserMember(e)
      // } else {
        let self = this;
        var postData = {
          TuanId: self.data._tid,
          MallID: getApp().globalData.mallId,
        };
        common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/CheckMarketActivityLimit', postData, {
          successCallback: function (res) {
            if (res.d.IsCanBuy) { 
              self.checkUserMember(e)
            }
          },
          errorCallback: function (res) {
            self.setData({
              payButtonStatus: false,
            })
            if(res.m == 1631){
              self.setData({
                activityLimitShow: true,
                activityLimitDes: res.e
              })
            }else{
              common.showToast(res.e)
            }
          }
        });
      //}
      
    }
  }),
  checkUserMember: function(e){
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      TuanId: self.data._tid
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/CheckUserMember', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          self.setData({
            payButtonStatus: false,
          })
          var data = res.d;
          var isPaidMembersOnlySucces = (!self.data.paidMembersOnly || (self.data.paidMembersOnly && data.IsPaidMembersOnly));
          if (data.IsMember && data.IsMatchMallCard && isPaidMembersOnlySucces) {
            let type = e.currentTarget.dataset.type;
            let gid = e.currentTarget.dataset.id;
            var href = self.domain + 'a/tuan/' + getApp().globalData.mallId + (self.data.newPay ? '/order/create?tid=' : '/order/confirm?tid=') + self.data._tid + (type == 2 ? "&type=" + self.data.detailData.Tuan.Type + "&gid=" + gid : ""); //参团跳转链接
            common.goRoutePage(href);
            self.setData({
              groupOrderShow: false,
              maskShow: false
            })
            return;
          }
          if (!data.IsMember) {
            wx.showModal({
              content: '该团购需要开通会员卡后才能购买',
              showCancel: true,
              cancelText: '取消',
              confirmText: '立即开卡',
              success: function (res) {
                if (res.confirm) { //这里是点击了确定以后
                  var local = self.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + self.data._tid; //跳转链接
                  var url = self.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(local); //"/obc?isGoSuccessPage=0&redirecturl="
                  common.goRoutePage(url);
                }
              },

            })
            return;
          }

          if (!data.IsMatchMallCard || !isPaidMembersOnlySucces) {
            self.memberLimit();
            return;
          }
        }
      },
      errorCallback: function (res) {
        self.setData({
          payButtonStatus: false,
        })
      }
    })
  },
  //获取分享数据
  getShareData: function() {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
      TuanId: self.data._tid,
    };
    common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Tuan/Share', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          var data = res.d;
          if (data.Picture){
            data.Picture = common.formatImgUrl(data.Picture, 500, 400, 1);
          }else{
            data.Picture = "";
          }
          
          self.setData({
            shareData: data,
          });
        }
      },
      errorCallback: function() {

      },
    });

  },
  /**
   * 点击展开适用商户
   */
  checkapply: function(e) {
    this.setData({
      isOpen: !this.data.isOpen
    })
  },
  //设置提醒
  remindclick: common.throttle(function(e) {
    let self = this;
    self.applyMsg();
    if (e.currentTarget.id == 1) {
      this.setData({
        payButtonText: "取消提醒"
      })
    } else {
      this.setData({
        payButtonText: "设置提醒"
      })
    }
  }),
  getCanvasImg: function(gid) {
    var that = this
    let tuanDetail = this.data.detailData;
    // 使用 wx.createContext 获取绘图上下文 context
    // 先下载文件
    let qrShareUrl = "";
    let url = tuanDetail.Tuan.qrSharePath;
    let qrShare = tuanDetail.Tuan.qrShare;
    if(gid){
      url += "-" + gid;
    }
    qrShareUrl = qrShare + encodeURIComponent(url);
    console.log("qrShareUrl = " + qrShareUrl)
    tuanDetail.Tuan.qrShareUrl = qrShareUrl;
    this.setData({
      detailData: tuanDetail
    })
    let qr = new Promise(function(resolve, reject) {
      wx.downloadFile({
        url: qrShareUrl,
        success(res) {
          that.setData({
            qrImg: res.tempFilePath
          });
          //现在可以画图了
          // that.drawImg();
          resolve();
        }
      })
    }).catch(err => {
      console.log(err)
    })

    let img = new Promise(function(resolve, reject) {
      wx.downloadFile({
        url: tuanDetail.Tuan.bigImageShare,
        success(res) {
          that.setData({
            goodsImg: res.tempFilePath
          });
          //现在可以画图了
          // that.drawImg();
          resolve();
        }
      })
    }).catch(err => {
      console.log(err)
    })

    let logo = new Promise((resolve, reject) => {
      wx.downloadFile({
        url: 'https://i1.mallcoo.cn/sp_mall/61f564df-2bff-4e44-9ec0-693f9be29f25_500x1_3_0_0.png',    
        success(res) {
          that.setData({
            logoImg: res.tempFilePath
          });
          //现在可以画图了
          // that.drawImg();
          resolve();
        }
      })
    })

    let rightImg = new Promise((resolve, reject) => {
      wx.downloadFile({
        url: 'https://i1.mallcoo.cn/sp_mall//61e2h58b-9ce1-499a-9866-79caf45ef2a7.png',
        success(res) {
          console.log('------');
          console.log(res)
          that.setData({
            rightImg: res.tempFilePath
          });
          //现在可以画图了
          // that.drawImg();
          resolve();
        }
      })
    })
    Promise.all([qr, img, logo, rightImg]).then(function(res) {
      that.drawImg()
    })
  },
  drawImg() {
    var ctx = wx.createCanvasContext('myCanvas');
    // ctx.setFillStyle('green')
    // ctx.fillRect(200, 0, 100, 20)
    ctx.setFillStyle('#FFFFFF')
    ctx.fillRect(0, 0, 320, 360)
    var that = this
    let tuanDetail = this.data.detailData;
    ctx.setFontSize(16)
    ctx.setFillStyle('#000')
    var {
      str1,
      str2
    } = that.handleStr(tuanDetail.Tuan.Name) //字符串处理
    ctx.fillText(str1, 10, 245)
    ctx.setFontSize(16)
    ctx.fillText(str2, 10, 270)
    ctx.setFontSize(14)
    ctx.setFillStyle('#aaa')
    ctx.fillText('拼单价格', 10, 305)
    ctx.setFontSize(16)
    ctx.setFillStyle('#ff8512')
    ctx.fillText('￥' + tuanDetail.Tuan.qrPrice, 67, 304) //价格传入
    ctx.setFontSize(13)
    ctx.setFillStyle('#020202')
    ctx.fillText('长按识别右侧二维码', 10, 330)
    // //绘制右侧二维码
    ctx.drawImage(that.data.qrImg, 210, 255, 80, 80) //二维码
    ctx.drawImage(that.data.goodsImg, 10, 45, 300, 166) //商品图片
    ctx.drawImage(that.data.logoImg, 10, 5, 72, 30); //logo
    ctx.drawImage(that.data.rightImg, 100, 7, 210, 26); //右边图片
    // that.roundRectColor(ctx, 90, 5, 220, 30, 30)
    // ctx.setFontSize(14)
    // ctx.setFillStyle('#fff')
    // ctx.fillText('就等你了，赶快来参加拼单吧！', 105, 25)
    ctx.draw(true, function (e) {
      that.setData({
        posterCanShare: true
      })
    })
  },
  handleStr(str) {
    let len = str.length;
    let str1 = '',
      str2 = '';
    str1 = str.slice(0, 15)
    if (len > 25) {
      str2 = str.slice(16, 24) + "..."
    } else {
      str2 = str.slice(16)
    }
    return {
      str1,
      str2
    }
  },
  canvasT() {
    if (!this.data.posterCanShare){
      return
    }
    var that = this
    var context = wx.createCanvasContext('myCanvas');
    wx.canvasToTempFilePath({
      x: 0,
      y: 0,
      width: 320,
      height: 360,
      destWidth: 300*3,
      fileType: 'jpg',
      destHeight: 337.5*3,
      canvasId: 'myCanvas',
      success(res) {
        that.setData({
          imgUrl: res.tempFilePath
        })
        //判断用户是否授权"保存到相册"
        wx.getSetting({
          success(res) {
            //没有权限，发起授权
            if (!res.authSetting['scope.writePhotosAlbum']) {
              wx.authorize({
                scope: 'scope.writePhotosAlbum',
                success() { //用户允许授权，保存图片到相册
                  that.saveFile()
                },
                fail() { //用户点击拒绝授权，跳转到设置页，引导用户授权
                  wx.openSetting({
                    success() {
                      wx.authorize({
                        scope: 'scope.writePhotosAlbum',
                        success() {
                          that.saveFile()
                        }
                      })
                    }
                  })
                }
              })
            } else { //用户已授权，保存到相册
              that.saveFile()
            }
          }
        })
        //that.saveFile()
      },
      complete(res) {
        console.log(res);
      },
      fail(err) {
        console.log('');
      }
    })
  },
  //保存文件
  saveFile() {
    var that = this
    // console.log(that.data.imgUrl);
    wx.getImageInfo({
      src: that.data.imgUrl,
      fail(err) {
        console.log(err);
      },
      success(res) {
        console.log(res);
        wx.saveImageToPhotosAlbum({
          filePath: res.path,
          success: function(data) {
            wx.showToast({
              title: '保存成功',
              icon: 'success',
              duration: 2000
            })
          },
          fail: function(err) {
            console.log(err);
            if (err.errMsg === "saveImageToPhotosAlbum:fail auth deny") {
              console.log("当初用户拒绝，再次发起授权")
              wx.openSetting({
                success(settingdata) {
                  console.log(settingdata)
                  if (settingdata.authSetting['scope.writePhotosAlbum']) {
                    console.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                  } else {
                    console.log('获取权限失败，给出不给权限就无法正常使用的提示')
                  }
                }
              })
            }
          },
          complete(res) {
            console.log(res);
          }
        })
      }
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(option) {
    let id = option.id;
    if(id){
      this.setData({
        payButtonText: "设置提醒",
        _tid: id,
      });
      if (id.indexOf("-")>-1){
        let array = id.split("-");
        this.setData({
          _tid: array[0],
          gid: array[1]
        });
        this.getGroupDetail(array[1]);
      }else{
        this.setData({
          _tid: id
        });  
      }
    }else{
      //提醒按钮
      this.setData({
        payButtonText: "设置提醒",
        _tid: option.tid,
      });
      let gid = option.gid;
      if (gid) {
        console.log("gid = " + gid);
        this.getGroupDetail(gid);
        this.setData({
          gid: gid
        })
      }    
    }    
    this.statistics = {
      _st_url: "wsk_tuan/tuan/detail",
      _r: this.data._tid
    };
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    this.getdata();
    this.getShareData();
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {
    if (this.data.groupOrder != null && this.data.groupOrder.GroupOrders && this.data.groupOrder.GroupOrders.length > 0) {
      let timeDiff = this.data.timeDiff;
      let serverTime = Date.now() - timeDiff;
      this.setData({
        serverTime: serverTime
      })
      this.timeInterval();
    }
    if (this.data.detailData != null && this.data.detailData.Tuan && this.data.detailData.Tuan.Type == 2) {
      this.groupOrderListInterval();
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
    this.setData({
      timer: 0
    })
    clearInterval(this.data.setTimeInterval);
    clearInterval(this.data.setListInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {
    this.setData({
      timer: 0
    })
    clearInterval(this.data.setTimeInterval);
    clearInterval(this.data.setListInterval);
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

  //点击分享操作
  shareThis: function() {
    if (!this.data.isHiddenFriends){
      this.getCanvasImg();
    }
    this.setData({
      beginShare: true
    });
  },
  sharePoster: function () {
    this.setData({
      beginShare: false,
      isShow: true,
    });
  },
  closepal: function() {
    this.setData({
      beginShare: false
    });
  },
  closepop: function () {
    this.setData({
      isShow: false,
    })
  },
  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    this.closepal();
    let shareUrl = this.shareUrl;
    let shareGid = this.data.shareGid;
    let sharePin = this.data.sharePin;
    if (shareGid && sharePin) {
      let url = this.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + this.data._tid + "&gid=" + shareGid;; //跳转链接;
      shareUrl = "/pages/index/index?q=" + encodeURIComponent(url);
      // let url = decodeURIComponent(shareUrl)
      // url += "&gid=" + shareGid;
      // shareUrl = encodeURIComponent(url);
      this.setData({
        sharePin: false
      })
    }
    console.log(shareUrl)
    let title = this.data.shareData.Title;
    if(!title||common.isNullOrEmpty(title)){
      title = this.data.detailData.Tuan.Name;
    }
    debugger
    return {
      title: title,
      path: shareUrl,
      imageUrl: this.data.shareData.Picture,
    }
  },

  hideMemberLimitModal: function() {
    this.setData({
      isShowMemberLimitModal: false
    })
  },

  hideRefuseConModal: function() {
    this.setData({
      isShowRefuseConModal: false
    })
  },

  hideApplyMessageModal: function() {
    this.setData({
      isShowApplyMessageModal: false
    })
  },
  backToPre: function() {
    // wx.navigateBack({
    //   delta: 1
    // })
    var url = this.domain + 'a/tuan/' + getApp().globalData.mallId + "/tuan/index"; //跳转链接
    common.goRoutePage(url,'redirectTo');
  },
}))