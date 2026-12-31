// components/mc-pingTuan/mc-pingTuan.js
const app = getApp()

const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 接口数据
    mviewData: {
      type: Object,
      value: '',
      observer: function(val, oldval) {
        this.setData({
          viewData: val,
        })
      },
    },
    //页面类型 1 商品详情页拼团展示 2表示订单详情页未成团 3 订单详情页已经成团 4 拼团规格 5 参加xxx拼团
    mviewType: {
      type: Number,
      value: 0,
      observer: function(val, oldval) {
        this.setData({
          viewType: val,
        })
        if (val == 1) {
          this.getLadderOrderList()
        } else if (val == 2) {
          this.getServerTime1()
          this.setData({
            coutdownType: 4,
          })
        } else if (val == 4) {
          this.getPinOrderDetail()
        } else if (val == 5) {
          this.getPinOrderInfor()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    sharedata: {}, //分享或者海报需要的数据
    groupOrderSummary: {},
    groupOrder: {}, //拼单的订单
    showPinOrderList: false,
    groupListShow: true,
    showPinTuannorm1: false,
    showPinTuannorm: false,
    shownorm: false,
    shownorm1: false,
    detailcolorIndex: 0, //商品详情页拼团阶梯选择color
    groupOrderShow: false, //参加拼团
    successImag: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png',
    viewType: 0,
    viewData: Object,
    defauleimage: '',
    attributes: [], //拼团规格
    //商品规格的参数
    currentColor: [], //颜色选择
    chooseStr: '',
    skuone: [],
    skutwo: [],
    chooseIdarr: [], //选中的id
    skuInfoBoxTemp: {}, //积分元标题
    allprice: {},
    pinDetailData: {},
    skuList: [],
    currentPinColor: 0,
    sellnum: 1, //购买数量
    pinTuanEndShow: false,
    backPreShow: false,
    timer: 0,
    timeDiff: '',
    serverTime: '', //系统时间
    setTimeInterval: '',
    setTimeIntervalPop: '', //用于区分详情页的两个倒计时
    timepop: 0,
    groupOrderDetailData: '', //我要参团数据
    coutdownType: 0, //需要倒计时的数据  1 详情页拼单列表倒计时  2 详情页点击更多弹框倒计时    4 订单详情页倒计时
    coutdeownTypeDetail: false, // 参与xxx 的拼团倒计时
    isShowNMAConfirm: false, //新会员活动
    nmaContent: '', //新会员专享弹框内容
  },

  /**
   * 组件的方法列表
   */
  methods: {
    truncated: function(str) {
      let decodedString
      try {
        decodedString = decodeURIComponent(str)
      } catch (e) {
        // console.error(e);
      }
      let sArray = Array.from(decodedString || str)
      if (sArray.length) {
        let firstChar = sArray.slice(0, 1).join('')
        let lastChar = sArray.slice(-1).join('')
        if (sArray.length == 1) {
          return firstChar
        } else if (sArray.length == 2) {
          return firstChar + '*'
        } else if (sArray.length == 3) {
          return firstChar + '*' + lastChar
        } else {
          return firstChar + '**' + lastChar
        }
      } else {
        return ''
      }
    },
    closePintuannorm: function(e) {
      this.setData({
        showPinTuannorm1: false,
        showPinTuannorm: false,
      })
      this.triggerEvent('closepinTuanAlert')
    },

    //点击弹框隐藏
    showAlertPintuan() {
      this.setData({
        showPinTuannorm1: false,
        showPinTuannorm: false,
      })
      this.triggerEvent('closepinTuanAlert')
    },
    //详情页展示拼团时候选择团购阶梯
    checkcolordetail: function(e) {
      let self = this
      var currentIndex = e.currentTarget.dataset.current
      self.data.viewData.GLadderID = self.data.groupOrderSummary.GroupLadderList[currentIndex].GLadderID
      self.setData({
        detailcolorIndex: currentIndex,
        viewData: self.data.viewData,
      })
      //获取对应阶梯的拼单数据
      self.getLadderOrderList(0, self.data.viewData.GAID, self.data.groupOrderSummary.GroupLadderList[currentIndex].GLadderID)
    },
    //点击查看更多
    checkMore: function() {
      this.setData({
        showPinTuannorm1: true,
        showPinTuannorm: true,
      })
      this.triggerEvent('openalert')
    },
    //订单详情页拼团邀请
    pintuanDetailBtn: function() {
      this.triggerEvent('sharepop')
    },
    //邀请好友 拼团
    pintuanBtn: function(e) {
      let self = this
      let currentindex = e.currentTarget.dataset.itemdata
      let dataitem = self.data.groupOrder.GroupOrders[currentindex]
      let groupOrderNo = dataitem.GroupOrderNo
      let gaid = dataitem.GAID
      let gladderid = dataitem.GLadderID
      let btntype = dataitem.btnnewtype
      self.data.viewData.GAID = gaid
      self.data.viewData.GLadderID = gladderid
      self.data.viewData.gorderid = dataitem.ID
      self.setData({
        viewData: self.data.viewData,
      })
      //获取参团信息 1 去拼单   2 邀请好友  3  去支付
      if (this.data.showPinTuannorm) {
        this.closePintuannorm()
      }
      if (btntype == 1) {
        this.setData({
          timepop: 0,
          setTimeIntervalPop: '',
        })
        clearInterval(this.data.setTimeIntervalPop)
        this.getPinOrderInfor()
      } else if (btntype == 2) {
        //邀请好友
        this.triggerEvent('sharepop', dataitem)
      } else if (btntype == 3) {
        let orderurl = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/Order/Detail?orderTradeId=' + dataitem.OrderTradeID
        common.goRoutePage(orderurl)
      }
    },

    //我要参团
    joinPin: function() {
      let self = this
      self.data.viewData.gorderid = self.data.groupOrderDetailData.ID
      self.data.viewData.GLadderID = self.data.groupOrderDetailData.GLadderID
      self.data.viewData.GAID = self.data.groupOrderDetailData.GAID
      self.data.viewData.pintuantype = 1
      clearInterval(this.data.setTimeIntervalPop)
      self.setData({
        showPinTuannorm1: false,
        showPinTuannorm: false,
        maskShow: false,
        groupOrderShow: false,
      })
      self.getPinOrderDetail('joinSku')
    },
    closeorderpop: function() {
      clearInterval(this.data.setTimeIntervalPop)
      this.setData({
        maskShow: false,
        groupOrderShow: false,
        timepop: 0,
        setTimeIntervalPop: '',
      })
    },

    //点击弹框隐藏
    showAlert() {
      this.setData({
        shownorm: false,
        shownorm1: false,
      })
      this.triggerEvent('closepinTuanAlert')
    },
    closenorm: function() {
      this.setData({
        shownorm: false,
        shownorm1: false,
      })
      //邀请好友
      this.triggerEvent('closepinTuanAlert', '1')
    },
    timeInterval1: function() {
      let self = this
      self.setData({
        timepop: 0,
      })
      clearInterval(self.data.setTimeIntervalPop)
      self.data.setTimeIntervalPop = setInterval(function() {
        self.countDownpop()
      }, 100)
      self.setData({
        setTimeIntervalPop: self.data.setTimeIntervalPop,
      })
    },
    timeInterval: function() {
      var self = this
      if (self.data.coutdownType == 1) {
        self.setData({
          timer: 0,
        })
        clearInterval(self.data.setTimeInterval)
        self.data.setTimeInterval = setInterval(function() {
          self.countDown()
        }, 100)
        self.setData({
          setTimeInterval: self.data.setTimeInterval,
        })
      } else if (self.data.coutdownType == 4) {
        self.setData({
          timepop: 0,
        })
        clearInterval(self.data.setTimeIntervalPop)
        self.data.setTimeIntervalPop = setInterval(function() {
          self.countDownpop()
        }, 100)
        self.setData({
          setTimeIntervalPop: self.data.setTimeIntervalPop,
        })
      }
    },
    countDownpop: function() {
      let self = this
      let groupDetail = self.data.groupOrderDetailData
      if (self.data.coutdownType == 4) {
        groupDetail = self.data.viewData
      }
      let timer = this.data.timepop
      let serverTime = this.data.serverTime
      if (groupDetail == null) {
        return
      }
      let expire = +new Date(common.dateFormat(groupDetail.EndTime, 'yyyy/MM/dd HH:mm:ss'))
      if (!common.isNullOrEmpty(expire)) {
        let timeDifference = expire - serverTime - timer //时间差的毫秒数
        //console.log("timeDifference = " + timeDifference)
        if (timeDifference > 0) {
          var ms = Math.floor((timeDifference % 1000) / 100)
          var sec = Math.floor((timeDifference / 1000) % 60)
          var min = Math.floor((timeDifference / 1000 / 60) % 60)
          var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
          if (sec < 10) {
            sec = '0' + sec
          }
          if (min < 10) {
            min = '0' + min
          }
          if (hour < 10) {
            hour = '0' + hour
          }
          var day = ''
          if (days > 0) {
            day = days + '天'
          }
          groupDetail.lastTime = day + hour + ':' + min + ':' + sec + '.' + ms
        } else {
          clearInterval(this.data.setTimeIntervalPop)
          if (self.data.coutdeownTypeDetail) {
            //我要拼单倒计时结束 隐藏当前拼团的弹框并重新拉取阶梯订单接口
            self.setData({
              groupOrderShow: false,
              maskShow: false,
              coutdeownTypeDetail: false,
              timepop: 0,
              setTimeIntervalPop: '',
            })
            // this.getPinTuanOrderSummary();
            //this.getLadderOrderList(0,self.data.viewData.GAID,self.data.viewData.GLadderID);
          }
          //如果订单详情页倒计时结束，则通知重新拉取数据
          if (self.data.coutdownType == 4) {
            self.triggerEvent('getdata')
          }
        }
      }
      timer += 100
      this.setData({
        timepop: timer,
      })
      if (self.data.coutdeownTypeDetail) {
        this.setData({
          groupOrderDetailData: groupDetail,
        })
      }
      if (self.data.coutdownType == 4) {
        this.setData({
          viewData: groupDetail,
        })
      }
    },
    //列表倒计时
    countDown: function() {
      let self = this
      let groupDetail
      groupDetail = self.data.groupOrder.GroupOrders
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      let list = groupDetail
      if (list.length > 0) {
        for (var i in list) {
          let expire = +new Date(common.dateFormat(list[i].EndTime, 'yyyy/MM/dd HH:mm:ss'))
          if (!common.isNullOrEmpty(expire)) {
            let timeDifference = expire - serverTime - timer //时间差的毫秒数
            //console.log("timeDifference = " + timeDifference)
            if (timeDifference > 0) {
              var ms = Math.floor((timeDifference % 1000) / 100)
              var sec = Math.floor((timeDifference / 1000) % 60)
              var min = Math.floor((timeDifference / 1000 / 60) % 60)
              var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
              var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
              if (sec < 10) {
                sec = '0' + sec
              }
              if (min < 10) {
                min = '0' + min
              }
              if (hour < 10) {
                hour = '0' + hour
              }
              var day = ''
              if (days > 0) {
                day = days + '天'
              }
              list[i].lastTime = '剩余' + day + hour + ':' + min + ':' + sec + '.' + ms
              //console.log(list[i].lastTime)
            } else {
              // clearInterval(self.data.setTimeInterval);
              list.splice(i, 1)
              self.data.groupOrderSummary.TotalJoined -= 1
              self.data.groupOrderSummary.GroupLadderList[self.data.detailcolorIndex].GroupCount -= 1
              self.setData({
                groupOrderSummary: self.data.groupOrderSummary,
              })
              // this.getPinTuanOrderSummary();
            }
          }
        }

        timer += 100
        this.setData({
          timer: timer,
          groupOrder: self.data.groupOrder,
        })
      } else {
        this.setData({
          timer: 0,
          showPinOrderList: false,
          groupOrder: self.data.groupOrder,
        })
        clearInterval(self.data.setTimeInterval)
        // self.getPinTuanOrderSummary();
        //如果是查看更多弹框时候则关闭
        if (this.data.showPinTuannorm) {
          this.closePintuannorm()
        }
        setTimeout(() => {
          self.getPinTuanOrderSummary()
        }, 3000)
      }
    },
    //获取服务器时间 1 参加xxx的拼团倒计时
    getServerTime1: function(timetype) {
      let self = this
      let url = api.ApiRootUrl_Shopping + 'seckill/getservertime'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              let time = res.d
              let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
              // self.setData({
              //   serverTime: serverTime
              // })
              let now = Date.now()
              let timeDiff = now - serverTime
              self.setData({
                serverTime: serverTime,
                timeDiff: timeDiff,
              })
              if (timetype == 1) {
                self.timeInterval1()
              } else {
                self.timeInterval()
              }
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    //拼团订单信息汇总
    getPinTuanOrderSummary: function() {
      let self = this
      let url =
        api.ApiRootUrl_Shopping +
        'Group/GroupOrderSummary?pid=' +
        self.data.viewData.id +
        '&propertyValueIds=' +
        self.data.viewData.propertyValueIds +
        '&_mid=' +
        getApp().globalData.mallId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              if (res.d.TotalJoined > 0) {
                self.data.viewData.GAID = res.d.GAID
                let newsortdata = res.d.GroupLadderList.sort(self.dscompare('JoinCount'))
                self.data.viewData.GLadderID = newsortdata[0].GLadderID
                //self.data.groupOrderSummary.GroupLadderList = newsortdata;
                self.setData({
                  showPinOrderList: true,
                  viewData: self.data.viewData,
                  groupOrderSummary: res.d,
                })
                self.getLadderOrderList(0, res.d.GAID, newsortdata[0].GLadderID)
              } else {
                self.setData({
                  showPinOrderList: false,
                })
              }
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    //根据拼单梯度信息获取拼单数据
    getLadderOrderList: function(gorderid, gaid, gladderid) {
      let self = this
      let url =
        api.ApiRootUrl_Shopping +
          'Group/GroupOrderListByLadder?pid=' +
          self.data.viewData.id +
          '&propertyValueIds=' +
          self.data.viewData.propertyValueIds +
          '&_mid=' +
          getApp().globalData.mallId +
          '&gaID=' +
          gaid +
          '&gaLadderID=' +
          gladderid +
          '&pi=1&ps=10' +
          '&uid=' +
          common.getCookie('_uid') || 0
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              let orderdata = res.d.GroupOrders
              var defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              for (var i in orderdata) {
                let itemdata = orderdata[i]
                itemdata.LeaderAvatar = common.isNullOrEmpty(itemdata.LeaderAvatar)
                  ? defaultimg
                  : common.formatImgUrl(itemdata.LeaderAvatar, 48, 48, 1, 80, 'jpg')
                let name = self.truncated(itemdata.LeaderName)
                // if (name.length > 1) {
                //   if (name.length == 2) {
                //     let end = name.substr(name.length - 1, 1);
                //     name = name.replace(new RegExp('(.*)' + end), '$1*');
                //   } else {
                //     let start = name.substr(0, 1);
                //     let end = name.substr(name.length - 1, 1);
                //     name = start + "**" + end;
                //   }
                // }
                let btntitle = ''
                let btnnewtype = 0
                if (itemdata.CurrentJoinType == 0) {
                  //0 未参与
                  btntitle = '去拼单'
                  btnnewtype = 1
                }
                if ((itemdata.CurrentJoinType == 1 || itemdata.CurrentJoinType == 2) && itemdata.CurrentJoinStatus == 2) {
                  //团长开团成功
                  btntitle = '邀请好友'
                  btnnewtype = 2
                }
                if (itemdata.CurrentJoinType == 2 && itemdata.CurrentJoinStatus == 1) {
                  // 去支付
                  btntitle = '去支付'
                  btnnewtype = 3
                }
                itemdata.btntitle = btntitle
                itemdata.btnnewtype = btnnewtype

                itemdata.LeaderName = name
                for (var j in itemdata.JoinList) {
                  var itemjdata = itemdata.JoinList[j]
                  itemjdata.LeaderAvatar = common.isNullOrEmpty(itemjdata.Avator) ? defaultimg : common.formatImgUrl(itemjdata.Avator, 48, 48, 1, 80, 'jpg')
                }
              }
              self.setData({
                groupOrder: res.d,
                coutdownType: 1,
              })
              //!!res && !!res.d && !!res.d.GroupOrders &&
              clearInterval(self.data.setTimeInterval)
              if (res?.d?.GroupOrders?.length > 0) {
                self.getServerTime1()
              }
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    //获取拼单的人数 拼单人数 剩余天数
    getPinOrderInfor: function() {
      let self = this
      let url =
        api.ApiRootUrl_Shopping +
          'Group/GroupOrderDetail?gOrderID=' +
          self.data.viewData.gorderid +
          '&_mid=' +
          getApp().globalData.mallId +
          '&uid=' +
          common.getCookie('_uid') || 0
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null && !!res.d.groupOrderDetail) {
              var defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              res.d.groupOrderDetail.LeaderAvatar = common.isNullOrEmpty(res.d.groupOrderDetail.LeaderAvatar)
                ? defaultimg
                : common.formatImgUrl(res.d.groupOrderDetail.LeaderAvatar, 48, 48, 1, 80, 'jpg')
              for (var j in res.d.groupOrderDetail.JoinList) {
                var itemjdata = res.d.groupOrderDetail.JoinList[j]
                itemjdata.LeaderAvatar = common.isNullOrEmpty(itemjdata.Avator) ? defaultimg : common.formatImgUrl(itemjdata.Avator, 48, 48, 1, 80, 'jpg')
              }
              let name = res.d.groupOrderDetail.LeaderName
              //  if(name.length > 1){
              //   if(name.length == 2){
              //     let end = name.substr(name.length - 1, 1);
              //     name = name.replace(new RegExp('(.*)' + end), '$1*');
              //   }else{
              //     let start = name.substr(0, 1);
              //     let end = name.substr(name.length - 1, 1);
              //     name = start + "**" + end;
              //   }
              // }
              res.d.groupOrderDetail.LeaderName = self.truncated(name)

              self.setData({
                groupOrderDetailData: res.d.groupOrderDetail,
                groupOrderShow: true,
                maskShow: true,
                showPinTuannorm1: false,
                showPinTuannorm: false,
                coutdeownTypeDetail: true,
                timepop: 0,
              })
              clearInterval(this.data.setTimeIntervalPop)
              self.getServerTime1(1)
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    //获取拼单的规格数据 规格弹框对应
    getPinOrderDetail: function(type) {
      let self = this
      let url =
        api.ApiRootUrl_Shopping +
        'Group/GroupJoinStyles?pid=' +
        self.data.viewData.id +
        '&_mid=' +
        getApp().globalData.mallId +
        '&uid=' +
        (common.getCookie('_uid') || 0) +
        '&gorderID=' +
        (self.data.viewData.pintuantype == 2 ? 0 : self.data.viewData.gorderid) +
        '&gaID=' +
        self.data.viewData.GAID
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              if (type === 'joinSku') {
                self.setData({
                  shownorm: true,
                  shownorm1: true,
                  viewData: self.data.viewData,
                  timepop: 0,
                  setTimeIntervalPop: '',
                })
                self.triggerEvent('openalert')
              }
              //用于区分开团还是拼团 拼团有gorderid
              if (self.data.viewData.gorderid > 0) {
                res.d.pintype = 1
              }
              self.setData({
                pinDetailData: res.d,
                skuList: res.d.GroupJoinStyleList,
              })
              self.initAttributeData(self.data.skuList)
              //设置默认规则自动选中
              self.setDefaultSku(self.data.skuList, res.d.PropertyValueList)
              self.setData({
                defauleimage: self.data.viewData.defaultimage,
              })
            }
          },
          errorCallback: function(res) {
            if (res.m == 5003) {
              //新会员活动专享如果没开卡直接跳转到开卡页面
              common.goRoutePage(
                `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(self.data.viewData.pageURL)}`
              )
              return
            }
            self.setData({
              isShowNMAConfirm: true,
              nmaContent: res?.e || '请求失败',
            })
            //  common.showToast(res.e)
          },
        }
      )
    },

    //数量获取
    callbackA: function(e) {
      let self = this
      var sellnum = parseInt(e.detail.count)
      if (!!self.data.skuInfoBoxTemp && sellnum > self.data.skuInfoBoxTemp.maxlimit) {
        common.showToast('当前商品已达到购买上限')
      }
      let currentPinColor = self.data.currentPinColor
      if (!!self.data.skuInfoBoxTemp && !!self.data.skuInfoBoxTemp.GroupJoinPrices) {
        var allprice1 = sellnum * parseFloat(self.data.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price)
        var allbons = sellnum * parseFloat(self.data.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point)
        self.setData({
          sellnum: sellnum,
          allprice: {
            price: allprice1.toFixed(2),
            bouns: allbons,
          },
        })
      }
    },
    //设置默认规则自动选中
    setDefaultSku: function(skuData, propertyValueData) {
      let self = this
      var defaultSku = null
      let propertyids = self.data.viewData.propertyValueIds
      for (var i = 0; i < skuData.length; i++) {
        let judege = skuData[i].IsDefault
        if (judege) {
          defaultSku = skuData[i]
          break
        }
      }
      if (defaultSku == null) {
        return
      }

      defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.QtyLimit = common.isNullOrEmpty(defaultSku.QtyLimit) ? defaultSku.StoreCount : defaultSku.QtyLimit
      defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
      var proidArray = defaultSku.PropertyValueIds.split(',')
      self.data.viewData.GAID = defaultSku.GAID
      self.data.viewData.GLadderID = defaultSku.GroupJoinPrices[0].GLadderID
      self.setData({
        skuInfoBoxTemp: defaultSku,
        chooseIdarr: proidArray,
        viewData: self.data.viewData,
      })

      self.selectedDeal(proidArray, '')
    },
    //处理商品规格
    initAttributeData: function(skul) {
      let self = this
      let attrl = self.data.pinDetailData.PropertyValueList
      if (!attrl) {
        return
      }

      var num = 1
      var attributesarr = []
      //计算sku选择数据
      var skuarr = skul
      for (var i = 0; i < attrl.length; i++) {
        var arr = attrl[i]
        var index = 0
        var needpush = false //去除没有sku 的标签
        for (var m in skuarr) {
          if (skuarr[m].PropertyValueIds.indexOf(arr.ID) != -1) {
            needpush = true
          }
        }
        if (needpush) {
          for (var j in attributesarr) {
            if (attributesarr[j].ai == arr.PropertyID) {
              index = j
            }
          }
          if (attributesarr.length > 0 && attributesarr[index].ai == arr.PropertyID) {
            attributesarr[index].pp.push({
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
              infor: [],
            })
            attributesarr[index].ids.push({
              id: arr.ID,
              infor: [],
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
            })
          } else {
            attributesarr.push({
              ai: arr.PropertyID,
              an: arr.PropertyName,
              pp: [],
              ids: [],
            })
            attributesarr.length != 1 ? index++ : ''
            attributesarr[index].pp.push({
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
            })
            attributesarr[index].ids.push({
              id: arr.ID,
              infor: [],
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
            })
          }
        }
      }
      var index = 0
      for (var i = 0; i < attributesarr.length; i++) {
        var secdata = attributesarr[i].pp
        var idsecd = attributesarr[i].ids
        for (var g in secdata) {
          var iscontainid = false
          var inforpushArray = []
          var idsg = secdata[g].avi
          for (var j in skuarr) {
            var proidia = skuarr[j].PropertyValueIds
            if (attributesarr.length < 2 && proidia.indexOf(idsg) != -1) {
              inforpushArray = attributesarr[0].pp
            }
            if (proidia.indexOf(idsg) != -1 && attributesarr.length > 1) {
              //有两种规格不销售的时候删除
              var indexi
              if (i == 1) {
                indexi = 0
              }
              if (i == 0) {
                indexi = 1
              }
              var ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
              for (var m in ppArray) {
                var secids = ppArray[m].avi
                if (proidia.indexOf(secids) != -1) {
                  ppArray[m].canSelected = true
                  inforpushArray.push(ppArray[m])
                }
              }
            }
          }
          idsecd[g].infor = inforpushArray
        }
      }
      if (attributesarr.length > 1) {
        for (var i = 0; i < attributesarr.length; i++) {
          var idsecd = attributesarr[i].ids
          var indexi
          if (i == 1) {
            indexi = 0
          }
          if (i == 0) {
            indexi = 1
          }
          var ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
          for (var m in ppArray) {
            var secids = ppArray[m].avi
            for (var w in idsecd) {
              var iscontain = false
              var inforArray = idsecd[w].infor
              for (var p in inforArray) {
                var inforAvi = inforArray[p].avi
                if (inforAvi == secids) {
                  iscontain = true
                }
                if (p == inforArray.length - 1 && !iscontain) {
                  ppArray[m].canSelected = false
                  inforArray.push(ppArray[m])
                }
              }
              idsecd[w].infor = inforArray.sort(self.compare('avi'))
            }
          }
        }
      }
      self.setData({
        attributes: attributesarr,
        shownorm1: true,
        shownorm: true,
      })
    },
    compare: function(property) {
      return function(a, b) {
        var value1 = a[property]
        var value2 = b[property]
        return value1 - value2
      }
    },
    dscompare: function(property) {
      return function(a, b) {
        var value1 = a[property]
        var value2 = b[property]
        return value2 - value1
      }
    },
    //拼团人数选择后
    checkcolorpin: function(e) {
      let self = this
      var nowselectindex = e.currentTarget.dataset.current
      let nowsku = self.data.skuInfoBoxTemp.GroupJoinPrices[nowselectindex]
      var data = self.data.viewData
      data.GLadderID = nowsku.GLadderID
      self.setData({
        currentPinColor: nowselectindex,
        viewData: self.data.viewData,
        // skuList:nowsku,
      })
      let sellnum = self.data.sellnum
      let currentPinColor = self.data.currentPinColor
      var allprice1 = sellnum * parseFloat(self.data.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Price)
      var allbons = sellnum * parseFloat(self.data.skuInfoBoxTemp.GroupJoinPrices[currentPinColor].Point)
      self.setData({
        allprice: {
          price: allprice1.toFixed(2),
          bouns: allbons,
        },
      })
      // self.initAttributeData(self.data.skuList);
    },
    //  color选择
    checkcolor: function(e) {
      let self = this
      var defaultChooseIdArr = self.data.chooseIdarr
      var defaultChooseIndex = self.data.currentColor
      var nowdata = e.currentTarget.dataset.currentid
      var nowid = nowdata.avi
      var nowselectindex = e.currentTarget.dataset.current
      defaultChooseIdArr.splice(nowselectindex[0], 1, nowid)
      if (self.data.attributes.length > 1) {
        if (self.data.skuInfoBoxTemp.StoreCount < 0 || (!nowdata.canSelected && !self.data.skuInfoBoxTemp.notChoose) || !nowdata.canSelected) {
          return
        }
        if (nowselectindex[1] == defaultChooseIndex[nowselectindex[0]] && !self.data.attributes[nowselectindex[0]].showTips) {
          self.data.attributes[nowselectindex[0]].showTips = true
          // nowid = 0;
          defaultChooseIdArr[nowselectindex[0]] = 0
          self.data.currentColor[nowselectindex[0]] = -1
        } else {
          self.data.attributes[nowselectindex[0]].showTips = false
        }
        if (self.data.attributes[0].showTips && self.data.attributes[1].showTips) {
          self.data.attributes[0].allSelect = true
          self.data.attributes[1].allSelect = true
        } else {
          self.data.attributes[0].allSelect = false
          self.data.attributes[1].allSelect = false
        }
      } else {
        if (self.data.skuInfoBoxTemp.StoreCount < 0) {
          return
        }
      }

      self.aVSelected(defaultChooseIdArr)
      self.selectedDeal(defaultChooseIdArr, nowselectindex, nowid)
      this.setData({
        chooseIdarr: defaultChooseIdArr,
        attributes: self.data.attributes,
      })
    },
    //商品规格选中处理
    aVSelected: function(choseidarr) {
      let self = this
      var proidstr = choseidarr.join(',')
      var arr = self.data.skuList
      var defaultSku = null
      for (var i = 0; i < arr.length; i++) {
        var proid = arr[i].PropertyValueIds
        if (proidstr == proid) {
          defaultSku = arr[i]
          break
        }
      }
      if (
        defaultSku == null ||
        self.data.attributes[0].showTips ||
        self.data.attributes[0].allSelect ||
        self.data.attributes[0].showTips ||
        self.data.attributes[0].allSelect
      ) {
        self.setData({
          skuInfoBoxTemp: { notChoose: true },
        })
        self.setData({
          skuInfoBoxTemp: { notChoose: true },
        })
        return
      }
      if (self.data.attributes.length > 1) {
        var canContinue =
          self.data.attributes[0].showTips || self.data.attributes[0].allSelect || self.data.attributes[1].showTips || self.data.attributes[1].allSelect
        if (canContinue) {
          defaultSku.notChoose = true
        } else {
          defaultSku.notChoose = false
        }
      }
      defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
      if (self.data.viewData.GAID != defaultSku.GAID) {
        self.data.viewData.GLadderID = defaultSku.GroupJoinPrices[0].GLadderID
        self.data.currentPinColor = 0
      } else {
        self.data.viewData.GLadderID = defaultSku.GroupJoinPrices[self.data.currentPinColor].GLadderID
      }
      self.data.viewData.GAID = defaultSku.GAID
      self.setData({
        skuInfoBoxTemp: defaultSku,
        viewData: self.data.viewData,
        currentPinColor: self.data.currentPinColor,
      })
      let currentPinColor = self.data.currentPinColor
      var allprice = self.data.sellnum * parseFloat(defaultSku.GroupJoinPrices[currentPinColor].Price)
      var allbons = self.data.sellnum * parseFloat(defaultSku.GroupJoinPrices[currentPinColor].Point)
      if (defaultSku.StoreCount < 1) {
        allbons = 0
        allprice = 0.0
      }
      self.setData({
        allprice: {
          price: allprice.toFixed(2),
          bouns: allbons,
        },
      })
    },
    // 选中商品处理
    selectedDeal: function(chooseidarr, nowselectindex, nowid) {
      let self = this
      var proidArray = chooseidarr
      var arr = self.data.attributes
      var indexarr = []
      var skuNameStr = []
      var skuone = self.data.skuone
      var skutwo = self.data.skutwo
      var nowindex = []
      if (!common.isNullOrEmpty(nowid)) {
        nowindex = self.checkID(nowselectindex, nowid)
      }
      if (nowselectindex[0] == 0) {
        if (!common.isNullOrEmpty(skuone[nowindex[1]].img)) {
          self.setData({
            defauleimage: common.formatImgUrl(skuone[nowindex[1]].img, 160, 160, 0, 80, 'jpg'),
          })
        }
        skutwo = JSON.parse(JSON.stringify(arr[0].ids[nowindex[1]].infor))
        if (chooseidarr[nowselectindex[0]] == 0) {
          skutwo.forEach(function(item) {
            if (!item.canSelected) {
              item.canSelected = true
            }
          })
          if (self.data.attributes[0].allSelect) {
            skuone.forEach(function(item) {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
          }
        }
        var datanow = self.chooseid(chooseidarr, skutwo)
        if (arr.length > 1) {
          skuNameStr = [skuone[nowselectindex[1]].pn, datanow.skuNameStr]
          indexarr = [nowselectindex[1], datanow.id]
        }
      }
      if (nowselectindex[0] == 1) {
        skuone = JSON.parse(JSON.stringify(arr[1].ids[nowindex[1]].infor))
        // if (!common.isNullOrEmpty(skuone[nowselectindex[1]].img)) {
        // 	self.setData({
        // 		defauleimage: common.formatImgUrl(skuone[nowselectindex[1]].img, 80, 80, 0, 100, 'png'),
        // 	})
        // }
        //如果关联规格全部没选中则当前规格可全部选中
        if (chooseidarr[nowselectindex[0]] == 0) {
          skuone.forEach(function(item) {
            if (!item.canSelected) {
              item.canSelected = true
            }
          })
          if (self.data.attributes[0].allSelect) {
            skutwo.forEach(function(item) {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
          }
        }
        var datanow = self.chooseid(chooseidarr, skuone)
        skuNameStr = [datanow.skuNameStr, skutwo[nowselectindex[1]].pn]
        indexarr = [datanow.id, nowselectindex[1]]
      }
      if (nowselectindex == '' || arr.length < 2) {
        for (var i = 0; i < proidArray.length; i++) {
          var proid = parseInt(proidArray[i])
          for (var j = 0; j < arr.length; j++) {
            var arr1 = arr[j].pp
            for (var k in arr1) {
              if (arr1[k].avi == proid) {
                indexarr.push(k)
                skuNameStr.push(arr1[k].pn)
                if (!common.isNullOrEmpty(arr1[k].img)) {
                  self.setData({
                    defauleimage: common.formatImgUrl(arr1[k].img, 160, 160, 0, 80, 'jpg'),
                  })
                }
                break
              }
            }
          }
        }
        skuone = arr.length > 1 ? arr[1].ids[indexarr[1]].infor : arr[0].ids //arr[1].ids[indexarr[1]].infor);
        skutwo = arr.length > 1 ? arr[0].ids[indexarr[0]].infor : []
      }
      self.setData({
        currentColor: indexarr,
        chooseStr: skuNameStr.join(';'),
        skuone: skuone,
        skutwo: skutwo,
      })
      //规格选择以后
    },
    checkID: function(nowselectindex, nowid) {
      var self = this
      var selectedindexarr = [nowselectindex[0]]
      var arr = self.data.attributes
      var index = 0
      for (var i = 0; i < arr[nowselectindex[0]].ids.length; i++) {
        if (nowid == arr[nowselectindex[0]].ids[i].id) {
          index = i
        }
      }
      selectedindexarr.push(index)
      return selectedindexarr
    },
    //处理选中的id
    chooseid: function(chooseidarr, arr) {
      let self = this
      var proidArray = chooseidarr
      var indexarr = 0
      var skuNameStr = ''
      for (var i = 0; i < proidArray.length; i++) {
        var proid = parseInt(proidArray[i])
        for (var j = 0; j < arr.length; j++) {
          var arr1 = arr[j]
          if (arr1.avi == proid) {
            indexarr = j
            skuNameStr = arr1.pn
            break
          }
        }
      }
      return {
        id: indexarr,
        skuNameStr: skuNameStr,
      }
    },
    sure: function() {
      let self = this
      self.setData({
        shownorm: false,
        shownorm1: false,
      })
      this.triggerEvent('closepinTuanAlert')
      //库存数据校验
      var checkStoreCountResult = this.checkStoreCount(this.data.sellnum)
      if (!checkStoreCountResult) {
        return false
      }

      var skuStoreCount = this.data.skuInfoBoxTemp.StoreCount
      if (skuStoreCount <= 0) {
        common.showToast('抱歉，当前规格已经没有库存了!')
        return false
      }
      var url =
        getApp().globalData.domain +
        'a/shopping/' +
        getApp().globalData.mallId +
        '/order/confirm?productId=' +
        self.data.skuInfoBoxTemp.ProductID +
        '&propertyValueIds=' +
        self.data.skuInfoBoxTemp.PropertyValueIds +
        '&quantity=' +
        this.data.sellnum +
        '&fx=' +
        self.data.viewData.fx +
        '&room_id=' +
        self.data.viewData.room_id +
        '&gaID=' +
        self.data.viewData.GAID +
        '&gLadderID=' +
        self.data.viewData.GLadderID +
        '&confirmType=1' +
        '&gOrderID=' +
        (self.data.viewData.pintuantype == 2 ? 0 : self.data.viewData.gorderid)
      if (self.data.viewData.disProptertyID == self.data.skuInfoBoxTemp.PropertyValueIds) {
        url = url + '&distributerNo=' + self.data.viewData.distributerNo + '&daid=' + self.data.viewData.daid
      }
      common.goRoutePage(url)
    },
    //库存数据校验
    checkStoreCount: function(quantity) {
      if (quantity <= 0) {
        common.showToast('请选择购买的商品数量!')
        return false
      }
      var skuStoreCount = this.data.skuInfoBoxTemp.StoreCount
      if (skuStoreCount <= 0) {
        common.showToast('抱歉，当前规格已经没有库存了!')
        return false
      }
      if (quantity > skuStoreCount) {
        common.showToast('抱歉，当前规格库存不足，请重新选择要购买的库存!')
        return false
      }
      return true
    },
  },
  lifetimes: {
    ready() {
      this.setData({
        jifen: getApp().globalData.jifen,
      })
    },
  },
  pageLifetimes: {
    // 组件所在页面的生命周期函数
    show: function() {
      this.setData({
        currentPinColor: 0,
      })
    },
    hide: function() {},
    resize: function() {},
  },
})
