const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const msgtem = require('../../../utils/page/msgTemplate.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _tid: 0,
      st_rid: 0,
      st_title: '',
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
      isShowChanceModal: false,
      beginShare: false,
      refuseTitle: '',
      refuseCon: '',
      applyMessageResult: '',
      applyMessageCon: '',
      chanceTitle: '',
      chanceDes: '',
      statusRemarks: [],
      isOpen: false,
      groupListShow: false,
      maskShow: false,
      groupOrderShow: false,
      groupOrder: {}, //拼单信息
      groupDetail: {}, //拼单详情
      serverTime: '', //系统时间
      setTimeInterval: '',
      setListInterval: '',
      timeDiff: 0,
      timer: 0,
      backPreShow: false,
      pinTuanEndShow: false,
      pinState: '',
      isHiddenFriends: false,
      //canvas所需变量
      qrImg: '',
      goodsImg: '',
      logoImg: '',
      rightImg: '',
      posterCanShare: false,
      isfloatShow: false, //是否显示浮层
      activityLimitShow: false,
      isLevel: false, //拼团优惠弹框
      groupAllEndType: 0, //拼团虚拟库存按钮 0，缺省 1，已售罄 2，还有未完成的拼单
      isShowLivingSymbol: false, //商品是否直播中
      isHaveNoChance: false,
      tuanTypeName: '', //团购分享朋友圈名称
      roomid: 0, //直播中的房间id
      logoUrl: '',
      posterdata: {}, //海报分享数据
      subscribeMessageConfig: [
        {
          msgkey: 101,
          template: null,
        },
      ],
      isShowActivityConModal: false,
      userInfo: {},
      discountData: [],
      isMemberLevel: false,
      nowSelectDiscountData: null, //选中的优惠
    },
    getdata: function () {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: this.data._tid,
        DataSource: 10,
      }

      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/Detail', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var dataResult = res.d
            self.setData({
              applied: dataResult.Applied,
              newPay: dataResult.NewPay,
              tuanStartTime: dataResult.Tuan.BeginTime,
              tuanEndTime: dataResult.Tuan.EndTime,
              tuanType: dataResult.Tuan.type,
              paidMembersOnly: dataResult.Tuan.PaidMembersOnly,
            })
            self.handel_Tuan(dataResult.Tuan, dataResult.Tuan.BuyLimitParams.IsOpenLimit, dataResult.Tuan.ActivityDes)
            self.handel_Goods(dataResult.TuanGoods)
            dataResult.Tuan.bigImageShare = common.formatImgUrl(dataResult.Tuan.BigImage, 680, 380, 1)
            dataResult.Tuan.qrSharePath = '/' + getApp().globalData.mallId + '/tu/de?id=' + self.data._tid //跳转链接
            dataResult.Tuan.qrShare = api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCode?appid=' + getApp().globalData.appId + '&path='
            let postdataImg = dataResult.Tuan.BigImage //生成海报需要
            let postBiImage = 'https://i1.mallcoo.cn/sp_mall/63scw028-2ddb-4f6a-a7bc-fc0f3e4a0483.png'
            let imgWidth = dataResult.TuanImageShowType == 1 ? 738 : 750
            let imgHeight = dataResult.TuanImageShowType == 1 ? 410 : 750
            dataResult.Tuan.BigImage = common.formatImgUrl(dataResult.Tuan.BigImage, imgWidth, imgHeight, 1)
            console.log(dataResult.Tuan.bigImageShare)
            console.log(dataResult.Tuan.qrShare)
              ; (dataResult.Tuan.Price = self.ShowMoney(dataResult.Tuan.Price)), (dataResult.Tuan.MarketPrice = self.ShowMoney(dataResult.Tuan.MarketPrice))
            dataResult.Tuan.GroupPrice = self.ShowMoney(dataResult.Tuan.GroupPrice)
            dataResult.Tuan.showPrice = dataResult.Tuan.Price
            let postdataBouns = 0
            let postdataPrice = 0
            if (dataResult.Tuan.ActivityInfo && dataResult.Tuan.ActivityInfo.activityDetails.length > 0) {
              self.setData({
                isfloatShow: true,
              })
            } else {
              self.setData({
                isfloatShow: false,
              })
            }
            let tuanTypeName = ''
            let logoUrl = ''
            if (dataResult.Tuan.Type == 2) {
              tuanTypeName = '拼单'
              logoUrl = 'https://i1.mallcoo.cn/sp_mall/61f564df-2bff-4e44-9ec0-693f9be29f25_500x1_3_0_0.png'
              dataResult.Tuan.qrPrice = dataResult.Tuan.GroupPrice
              postBiImage = 'https://i1.mallcoo.cn/sp_mall/66s7wbce-6d18-41da-b0ad-1f311feebbeb.png'
              self.setData({
                isHiddenFriends: false,
              })
              if (dataResult.Tuan.GroupMasterPrice > 0) {
                dataResult.Tuan.isHaveGMPrice = true
                dataResult.Tuan.GroupMasterPrice = self.ShowMoney(dataResult.Tuan.GroupMasterPrice)
              } else {
                dataResult.Tuan.isHaveGMPrice = false
              }
            } else {
              if (dataResult.Tuan.Type == 1) {
                tuanTypeName = '团购'
                logoUrl = 'https://i1.mallcoo.cn/sp_mall/60l9l209-4a85-4847-b3a7-0253dbe53200.png'
              } else {
                tuanTypeName = '秒杀'
                postBiImage = 'https://i1.mallcoo.cn/sp_mall/65s1wfe4-8488-452d-841d-8b815e7c2a14.png'
                logoUrl = 'https://i1.mallcoo.cn/sp_mall/6clel71f-5a27-4c9a-b50e-804043c93324.png'
              }
              dataResult.Tuan.qrPrice = dataResult.Tuan.Price
              // self.setData({
              //   isHiddenFriends: true
              // })
            }
            var str2 = ''
            var strbuy = ''
            var text = dataResult.Tuan.Type == 3 ? '马上抢' : '立即抢购'
            var str = ''
            // if (dataResult.Tuan.BuyLimitParams.IsOpenLimit && dataResult.Tuan.BuyLimitParams.BuyableQuantity == 0) {
            //   str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已达上限</button>';
            // } else {
            if (dataResult.IsBuyChanceLimit && dataResult.CanUseBuyChance == 0) {
              let chanceTitle = '很抱歉'
              let chanceDes = dataResult.Tuan.ActivityTagName
              if (!common.isNullOrEmpty(chanceDes)) {
                chanceDes += '活动商品，您最多可选购' + dataResult.BuyChanceTotalLimit + '件'
              } else {
                chanceDes = '活动商品，您最多可选购' + dataResult.BuyChanceTotalLimit + '件'
              }
              if (!common.isNullOrEmpty(dataResult.ExtraChanceDesc)) {
                chanceDes = dataResult.ExtraChanceDesc
                chanceTitle = '本团购仅限特殊机会参与'
              }
              self.setData({
                isShowChanceModal: true,
                isHaveNoChance: true,
                chanceDes: chanceDes,
                chanceTitle: chanceTitle,
              })
            }
            //}
            if (dataResult.ServerTime <= dataResult.Tuan.BeginTime) {
              text = self.data.applied ? '取消提醒' : '设置提醒'
              self.setData({
                payButtonText: text,
              })
              var style = self.data.applied ? ' style="background-color: #f4f4f4 !important;color:#ff8500"' : ''
              str = '<button class="flm-pay-btn fr" id="btngopay" onclick="detail.applyMsg()"' + style + '>' + text + '</button>'
            } else {
              if (dataResult.Tuan.IsHidePresetBuy == null || dataResult.Tuan.IsHidePresetBuy != true) {
                strbuy = '<em class="fc_default font14">' + dataResult.Tuan.TotalSaled + '</em>人已团'
              }
              str2 = dataResult.Tuan.Type == 3 ? '<em class="fc_default font14">仅剩' + dataResult.Tuan.Stock + '</em>件' : strbuy
            }
            if (dataResult.Tuan.Stock <= 0) {
              str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已售罄</button>'
            }
            if (dataResult.ServerTime >= dataResult.Tuan.EndTime) {
              str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已结束</button>'
              str2 = ''
            }
            if (str.length < 1) {
              self.data.detailButton = true
            }
            let pinState = ''
            let groupAllEndType = self.data.groupAllEndType
            if (dataResult.Tuan.Type == 2) {
              self.groupOrderListInterval()
              if (dataResult.Tuan.GroupPeopleNumber > dataResult.Tuan.Stock) {
                pinState = 'disabled'
              }
            } else {
              if (dataResult.Tuan.Stock <= 0) {
                groupAllEndType = 1
              }
            }
            dataResult.Tuan.showPriceOnly = true
            if (dataResult.Tuan.IsAllowScoreDeduct) {
              let json = {}
              json.Text = '支持' + self.data.jifen + '抵扣'
              json.Order = 0
              json.Color = null
              dataResult.Tuan.Remarks.push(json)
            }
            if (dataResult.Tuan.IsCompatFullScore && dataResult.Tuan.IsAllowScoreDeduct) {
              dataResult.Tuan.showPriceOnly = false
              if (dataResult.Tuan.Type == 2 && !dataResult.Tuan.IsAllowDynamicDeduct) {
                let groupDiscountList = []
                let tuanJson = {}
                tuanJson.Name = '团购价'
                tuanJson.NameInfo = '(单独购买)'
                if (dataResult.Tuan.TuanPayAmount > 0) {
                  tuanJson.payment = '￥' + dataResult.Tuan.TuanPayAmount
                  postdataPrice = dataResult.Tuan.TuanPayAmount
                  if (dataResult.Tuan.TuanPayScore > 0) {
                    tuanJson.payment += '+' + dataResult.Tuan.TuanPayScore + self.data.jifen
                    postdataBouns = dataResult.Tuan.TuanPayScore
                  }
                } else {
                  tuanJson.payment = dataResult.Tuan.TuanPayScore + self.data.jifen
                  postdataBouns = dataResult.Tuan.TuanPayScore
                }
                groupDiscountList.push(tuanJson)
                let groupJson = {}
                groupJson.Name = '拼团价'
                groupJson.NameInfo = ''
                if (dataResult.Tuan.GroupPayAmount > 0) {
                  groupJson.payment = '￥' + dataResult.Tuan.GroupPayAmount
                  postdataPrice = dataResult.Tuan.GroupPayAmount
                  if (dataResult.Tuan.GroupPayScore > 0) {
                    groupJson.payment += '+' + dataResult.Tuan.GroupPayScore + self.data.jifen
                    postdataBouns = dataResult.Tuan.GroupPayScore
                  }
                } else {
                  groupJson.payment = dataResult.Tuan.GroupPayScore + self.data.jifen
                  postdataBouns = dataResult.Tuan.GroupPayScore
                }
                groupDiscountList.push(groupJson)
                let groupMasterJson = {}
                groupMasterJson.Name = '拼主优惠价'
                groupMasterJson.NameInfo = '(发起拼单)'
                if (dataResult.Tuan.GroupMasterPayAmount > 0) {
                  groupMasterJson.payment = '￥' + dataResult.Tuan.GroupMasterPayAmount
                  postdataPrice = dataResult.Tuan.GroupMasterPayAmount
                  if (dataResult.Tuan.GroupMasterPayScore > 0) {
                    groupMasterJson.payment += '+' + dataResult.Tuan.GroupMasterPayScore + self.data.jifen
                    postdataBouns = dataResult.Tuan.GroupMasterPayScore
                  }
                  groupDiscountList.push(groupMasterJson)
                } else {
                  if (dataResult.Tuan.GroupMasterPayScore > 0) {
                    groupMasterJson.payment = dataResult.Tuan.GroupMasterPayScore + self.data.jifen
                    postdataBouns = dataResult.Tuan.GroupMasterPayScore
                    groupDiscountList.push(groupMasterJson)
                  }
                }

                self.setData({
                  isLevel: true,
                  groupDiscountList: groupDiscountList,
                })
                dataResult.Tuan.payAmount = dataResult.Tuan.GroupPayAmount
                dataResult.Tuan.payScore = dataResult.Tuan.GroupPayScore
              } else if (dataResult.Tuan.Type == 2 && dataResult.Tuan.IsAllowDynamicDeduct) {
                dataResult.Tuan.showPriceOnly = true
              } else {
                if (dataResult.Tuan.IsAllowDynamicDeduct) {
                  dataResult.Tuan.showPriceOnly = true
                } else {
                  dataResult.Tuan.payAmount = dataResult.Tuan.TuanPayAmount
                  dataResult.Tuan.payScore = dataResult.Tuan.TuanPayScore
                }
              }

              if (dataResult.Tuan.payAmount > 0) {
                dataResult.Tuan.payment = '￥' + dataResult.Tuan.payAmount
                postdataPrice = dataResult.Tuan.payAmount
                if (dataResult.Tuan.payScore > 0) {
                  dataResult.Tuan.payment += '+' + dataResult.Tuan.payScore + self.data.jifen
                  postdataBouns = dataResult.Tuan.payScore
                }
              } else {
                if (dataResult.Tuan.payScore > 0) {
                  postdataBouns = dataResult.Tuan.payScore
                  dataResult.Tuan.payment = dataResult.Tuan.payScore + self.data.jifen
                }
              }
            }
            let miniurl = dataResult.Tuan.qrSharePath
            if (dataResult.Tuan.showPriceOnly) {
              if (dataResult.Tuan.Type == 2) {
                postdataPrice = dataResult.Tuan.GroupPrice
              } else {
                postdataPrice = dataResult.Tuan.Price
              }
              postdataBouns = 0
            }
            dataResult.Tuan.AllowShare ? wx.showShareMenu() : wx.hideShareMenu()
            let discountData = []
            if (dataResult.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
              let paidMemberCardDiscount = dataResult.Tuan.MemberCardDiscountParams.PaidMemberCardDiscount
              let mallCardDiscount = discountData.concat(dataResult.Tuan.MemberCardDiscountParams.MallCardDiscount)
              paidMemberCardDiscount.forEach(element => {
                element.IsVipCard = true
                element.url = self.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm' + '?paymemberID=' + element.Id
                discountData.push(element)
              })
              mallCardDiscount.forEach(element => {
                element.IsVipCard = false
                discountData.push(element)
              })
            }
            wx.getImageInfo({
              src: common.formatImgUrl(postdataImg, null, null, 0, 100),
              success(res) {
                console.log(res.width)
                console.log(res.height)
                let w = res.width
                let h = res.height
                let goodsImg = common.formatImgUrl(postdataImg, 686, 382, 1, 80, 'jpg')
                let isSquareGoodsImg = false
                if (w == h || w < h) {
                  //如果是方形图或者高度大于宽度裁剪为方图
                  goodsImg = common.formatImgUrl(postdataImg, 686, 686, 1, 80, 'jpg')
                  isSquareGoodsImg = true
                }
                self.setData({
                  posterdata: {
                    titType: dataResult.Tuan.Type, //团购 秒杀 拼团
                    Bonus: postdataBouns,
                    SkuPrice: postdataPrice,
                    MarketPrice: dataResult.Tuan.MarketPrice,
                    Name: dataResult.Tuan.Name, //商品名称
                    miniQrcode:
                      api.ApiRootUrl_LiteApp +
                      'WxMiniAppCode/GetWxaShortCode?appId=' +
                      getApp().globalData.appId +
                      '&path=' +
                      encodeURIComponent(miniurl) +
                      '&mallId=' +
                      getApp().globalData.mallId, //分享链接地址
                    bImg: postBiImage, //爆款图标
                    goodsImg,//商品图片
                    isSquareGoodsImg, // 分享海报图片是否是方形
                  },
                })
              }
            })
            self.setData({
              applied: dataResult.Applied,
              detailData: dataResult,
              detailButton: self.data.detailButton,
              pinState: pinState,
              groupAllEndType: groupAllEndType,
              tuanTypeName: tuanTypeName,
              logoUrl: logoUrl,
              updateStatusData: dataResult.ServerTime,
              discountData,
            })
            getApp().sensors.track('$MPViewScreen',{'page_ref_name':dataResult.Tuan.Name,'page_ref_id':self.data._tid})
            if (common.isLogin() && dataResult.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
              self.getMallCard()
            }
          }
        },
        errorCallback: function (res) {
          if (res != null) {
            if (res.m == 1601 || res.m == 1602 || res.m == 1607 || res.m == 1608) {
              self.setData({
                backPreShow: true,
              })
            } else {
              common.showToast(res.e)
            }

            //common.goRoutePage(self.domain + "a/tuan/" + getApp().globalData.mallId + '/tuan/index');
          }
        },
      })
    },
    //获取商品是否直播中
    getDetailLiving: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        AppId: getApp().globalData.appId,
        SystemId: 13,
        GoodsId: self.data._tid,
      }
      common.invokeAPI(api.ApiRootUrl_LiteApp + 'LiveInfo/GoodsIsLive', postData, {
        successCallback: function (res) {
          if (res.m == 1 && res.d != null) {
            self.setData({
              isShowLivingSymbol: res.d.IsLive,
              roomid: res.d.RoomId,
            })
          }
        },
      })
    },

    //拼团优惠弹框
    levelpop: function () {
      if (this.data.detailData.Tuan.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
        this.setData({
          isMemberLevel: !this.data.isMemberLevel,
        })
        return
      }
      if (this.data.groupDiscountList.length > 0) {
        this.setData({
          isLevel: !this.data.isLevel,
        })
      }
    },
    chooseItem: function (e) {
      if (this.data.groupDiscountList && this.data.groupDiscountList.length > 0) {
        let index = e.currentTarget.dataset.index
        let detailData = this.data.detailData
        detailData.Tuan.payment = this.data.groupDiscountList[index].payment

        this.setData({
          isLevel: false,
          detailData: detailData,
        })
      }
    },

    popmask: function () {
      this.setData({
        isLevel: false,
      })
    },
    getGroupOrderList: function () {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: this.data._tid,
        UserId: this.getUid(),
        Count: 10,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/GetGroupOrderList', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            let serverTime = res.d.ServerTime * 1000
            let now = Date.now()
            let timeDiff = now - serverTime
            let groupOrders = res.d.GroupOrders
            let groupAllEndType = 1
            if (groupOrders.length > 0) {
              clearInterval(self.data.setTimeInterval)
              let timer = 0
              self.setData({
                timer: timer,
              })
              for (var i in groupOrders) {
                if (groupOrders[i].OfferedNumber < groupOrders[i].GroupPeopleNumber) {
                  groupAllEndType = 2
                }
                if (common.isNullOrEmpty(groupOrders[i].LeaderAvatar)) {
                  groupOrders[i].LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                } else {
                  if (groupOrders[i].LeaderAvatar.indexOf('http') == -1) {
                    groupOrders[i].LeaderAvatar = common.formatImgUrl(groupOrders[i].LeaderAvatar, 48, 48, 1, 80)
                  }
                }
                if (!common.isNullOrEmpty(groupOrders[i].ExpireTime)) {
                  groupOrders[i].ExpireTime = groupOrders[i].ExpireTime * 1000
                }
                let groupMemberInfos = groupOrders[i].GroupMemberInfos
                if (groupMemberInfos.length > 0) {
                  for (var n in groupMemberInfos) {
                    if (common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                      groupMemberInfos[n].Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                    } else {
                      if (groupMemberInfos[n].Avatar.indexOf('http') == -1) {
                        groupMemberInfos[n].Avatar = common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80)
                      }
                    }
                  }
                }
              }
              self.timeInterval()
            }
            let groupOrder = res.d
            self.setData({
              serverTime: serverTime,
              timeDiff: timeDiff,
              groupOrder: groupOrder,
              groupAllEndType: groupAllEndType,
            })
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e)
        },
      })
    },
    touchmoveTap(e) {
      console.log('touchmoveTap', e)
    },
    getUid: function () {
      return common.getCookie('_uid') || ''
    },
    groupOrderListInterval: function () {
      var self = this
      self.getGroupOrderList()
      var setListInterval = setInterval(function () {
        self.getGroupOrderList()
      }, 30000)
      self.setData({
        setListInterval: setListInterval,
      })
    },

    timeInterval: function () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countDown()
      }, 100)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countDown: function () {
      let groupOrder = this.data.groupOrder
      if (groupOrder == null) {
        return
      }
      let list = groupOrder.GroupOrders
      if (list.length == 0) {
        return
      }
      let groupDetail = this.data.groupDetail
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      let isDetailInList = false
      for (var i in list) {
        let expire = list[i].ExpireTime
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
            if (groupDetail) {
              if (list[i].ID == groupDetail.ID) {
                isDetailInList = true
                groupDetail.lastTime = list[i].lastTime
              }
            }
            //console.log(list[i].lastTime)
          } else if (timeDifference == 0) {
            this.getGroupOrderList()
          }
        }
      }
      if (groupDetail && !isDetailInList) {
        let expire = groupDetail.ExpireTime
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
            groupDetail.lastTime = '剩余' + day + hour + ':' + min + ':' + sec + '.' + ms
          } else if (timeDifference == 0) {
          }
        }
      }
      groupOrder.GroupOrders = list
      timer += 100
      this.setData({
        groupOrder: groupOrder,
        timer: timer,
        groupDetail: groupDetail,
      })
    },

    checkMore: function () {
      this.setData({
        groupListShow: true,
        maskShow: true,
      })
    },
    joinGroup: function () {
      this.checkMore()
      common.showToast('当前库存不足，无法开团，可参与其他用户的拼单。')
    },
    alreadyJion: function () {
      common.showToast('已达购买数量上限。')
    },
    //关闭浮层
    closefloat: function () {
      this.setData({
        isfloatShow: false,
      })
    },
    showActivitys: function () {
      this.setData({
        isShowActivityConModal: true,
      })
    },
    //正在拼单弹框
    closepinpop: function () {
      this.setData({
        groupListShow: false,
        maskShow: false,
      })
    },
    getGroupOrder: function (e) {
      let groupId = e.currentTarget.dataset.gid
      let isOffered = e.currentTarget.dataset.offered
      if (isOffered) {
        this.getCanvasImg(groupId)
        this.setData({
          beginShare: true,
          shareGid: groupId,
          sharePin: true,
          groupListShow: false,
          maskShow: false,
        })
        return
      }
      this.getGroupDetail(groupId)
      this.setData({
        groupListShow: false,
        groupOrderShow: true,
        maskShow: true,
      })
    },
    getGroupDetail: function (groupId) {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: this.data._tid,
        GroupId: groupId,
        UserId: this.getUid(),
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/GetGroupDetail', postData, {
        successCallback: function (res) {
          console.log(JSON.stringify(res))
          if (res != null && res.d != null) {
            let groupDetail = res.d.GroupInfo
            let pinTuanEndShow = false
            let gid = self.data.gid
            //console.log("gid = " + gid)
            if (groupDetail) {
              if (common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
                groupDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else {
                if (groupDetail.LeaderAvatar.indexOf('http') == -1) {
                  groupDetail.LeaderAvatar = common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80)
                }
              }
              let groupMemberInfos = groupDetail.GroupMemberInfos
              if (groupMemberInfos.length > 0) {
                for (var n in groupMemberInfos) {
                  if (common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                    groupMemberInfos[n].Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (groupMemberInfos[n].Avatar.indexOf('http') == -1) {
                      groupMemberInfos[n].Avatar = common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80)
                    }
                  }
                }
              }
              if (!common.isNullOrEmpty(groupDetail.ExpireTime)) {
                groupDetail.ExpireTime = groupDetail.ExpireTime * 1000
              }
              if (gid && gid == groupDetail.ID) {
                if (groupDetail.IsOffered) {
                  var orderDetailUri = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/detail?oid=' + groupDetail.OfferedOrderID
                  common.goRoutePage(orderDetailUri, 'redirectTo')
                  return
                } else {
                  if (groupDetail.ExpireTime <= res.d.ServerTime * 1000) {
                    pinTuanEndShow = true
                  }
                  if (groupDetail.OfferedNumber >= groupDetail.GroupPeopleNumber) {
                    pinTuanEndShow = true
                  }
                }
                console.log('pinTuanEndShow = ' + pinTuanEndShow)
                if (!pinTuanEndShow) {
                  self.setData({
                    groupListShow: false,
                    groupOrderShow: true,
                    maskShow: true,
                  })
                }
              }
            }
            self.setData({
              groupDetail: groupDetail,
              pinTuanEndShow: pinTuanEndShow,
            })
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e)
        },
      })
    },
    closeorderpop: function () {
      this.setData({
        groupOrderShow: false,
        maskShow: false,
      })
    },
    ShowMoney: function (money) {
      return money.toFixed(2)
    },
    handel_Tuan: function (data, isLimit, activityDes) {
      let self = this
      var memberCard1 = ''
      if (data.CardTypes != undefined && data.CardTypes != null && data.CardTypes.length > 0) {
        for (var i = 0; i < data.CardTypes.length; i++) {
          memberCard1 += data.CardTypes[i] + '、'
        }
        memberCard1 = memberCard1.substring(0, memberCard1.length - 1)
      }
      self.setData({
        meberCard: memberCard1,
      })
      self.arrangeState(data, isLimit, activityDes)
      self.handelTime(data.BeginTime, data.EndTime, data.Type)
    },
    //团购相关状态标记
    arrangeState: function (data, isLimit, activityDes) {
      //团购类型标记
      var self = this
      var type = ''
      var remarkarr = []
      switch (data.Type) {
        case 1:
          type = ''
          break
        case 3:
          type = '[秒杀]'
          remarkarr.push(type)
          break
        default:
          type = '[多人拼团]'
          remarkarr.push(type)
      }

      //限购标记
      if (common.isNullOrEmpty(data.ActivityTagName)) {
        var buylimit = ''
        let bLiParams = data.BuyLimitParams
        if (isLimit) {
          let limitStr = bLiParams.DayBuyLimit > 0 ? '[每日限购' + bLiParams.DayBuyLimit + '件]' : ''
          limitStr = bLiParams.WeekBuyLimit > 0 ? '[每周限购' + bLiParams.WeekBuyLimit + '件]' : limitStr
          limitStr = bLiParams.MonthBuyLimit > 0 ? '[每月限购' + bLiParams.MonthBuyLimit + '件]' : limitStr
          limitStr += bLiParams.SingleBuyLimit > 0 ? limitStr ? ' [单笔限购' + bLiParams.SingleBuyLimit + '件]' : '[单笔限购' + bLiParams.SingleBuyLimit + '件]' : ''
          var maxLimit = bLiParams.GeneralBuyLimit

          buylimit = limitStr ? limitStr : '[限购' + maxLimit + '件]'
        } else {
          buylimit = '[不限购]'
        }
        remarkarr.push(buylimit)
      }
      //任性退标记
      var refundFree = ''
      if (data.CanRefund) {
        refundFree = '[任性退]'
        remarkarr.push(refundFree)
      }

      //过期退标记
      var expireRefund = ''
      if (data.ExpireAutoRefund) {
        expireRefund = '[过期退]'
        remarkarr.push(expireRefund)
      }

      //不可退逻辑
      var notAllowRefund = ''
      if (!refundFree && !expireRefund) {
        notAllowRefund = '[不可退]'
        remarkarr.push(notAllowRefund)
      }
      self.setData({
        statusRemarks: remarkarr,
      })
    },
    //团购时间状态处理
    handelTime: function (beginTime, endTime, type) {
      let self = this
      var correct = null
      var dateNow = Math.round(new Date() / 1000)
      var postData = {}
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Common/ServerTime', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            dateNow = res.d
            correct = res.d - Math.round(new Date() / 1000)
            var begin = beginTime
            var end = endTime
            if (dateNow < begin) {
              //团购未开始
              self.countdown(begin, 1, type, correct)
            } else {
              self.countdown(end, 2, type, correct)
            }
          }
        },
      })
    },
    //团购倒计时处理
    countdown: function (end, type, type2, correct) {
      //type: 1:团购未开始 2：团购已开始
      let self = this
      var dateNow = Math.round(new Date() / 1000)
      var lastTimeClassStr
      var lastTimeClass
      var lastTimeClass2
      if (correct != null) {
        dateNow = dateNow + correct
      }
      if (dateNow < end) {
        var leftTime = parseInt(end - dateNow)
        var day = parseInt(leftTime / 3600 / 24)
        if (day == 0) {
          //团购开始倒计时
          if (type2 == 3) {
            lastTimeClassStr = type == 1 ? '距开始时间' : '距结束时间'
            lastTimeClass = type == 1 ? '' : 'going'
          } else {
            lastTimeClassStr = type == 1 ? '即将开始' : '距结束'
          }
          if (type == 1) {
            //团购未开始
            lastTimeClass2 = 'start'
          } else {
            lastTimeClass2 = 'over'
          }
        } else {
          //距团购开始大于一天
          if (type2 == 3) {
            lastTimeClass = type == 1 ? '' : 'end'
          } else {
            var text = type == 1 ? '开始' : '结束'
          }
        }
        setTimeout(function () {
          self.countdown(end, type, type2, correct)
        }, 1000)
      } else {
        self.UpdateStatus(type)
      }
      var wen = function (leftTime) {
        var s = leftTime % 60
        var m = parseInt((leftTime / 60) % 60)
        var h = parseInt((leftTime / 3600) % 24)
        var ss = s < 10 ? '0' + s : s
        var mm = m < 10 ? '0' + m : m
        var hh = h < 10 ? '0' + h : h
        let time = {
          hour: hh,
          minute: mm,
          second: ss,
        }
        return time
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
          lastTimeClass2: lastTimeClass2,
        },
      })
    },
    UpdateStatus: function (type) {
      let self = this
      var postData = {}
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Common/ServerTime', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var data = res.d
            var begin = self.data.tuanStartTime
            var end = self.data.tuanEndTime
            var correct = res.d - Math.round(new Date() / 1000)
            self.setData({
              updateStatusData: data,
            })
            if (data < self.data.tuanStartTime) {
              if (self.data.applied) {
                self.setData({
                  payButtonText: '取消提醒',
                })
              } else {
                self.setData({
                  payButtonText: '设置提醒',
                })
              }
              self.countdown(begin, 1, self.data.tuanType, correct)
            }
            if (data < self.data.tuanEndTime && data >= self.data.tuanStartTime) {
              self.countdown(end, 2, self.data.tuanType, correct)
            }
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            title: res.e,
          })
          if (res != null) {
            if (res.m == 1601 || res.m == 1602 || res.m == 1607) common.goRoutePage(self.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index')
          }
        },
      })
    },
    handel_Goods: function (data) {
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
            quanList,
          },
        })
      }
    },
    checkMarketActivityLimit: function () { },
    applyMsg: function () {
      let self = this
      var postData = {
        TuanId: self.data._tid,
        Canceled: self.data.applied,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'TuanMessage/ApplyMessageV2', postData, {
        successCallback: function (res) {
          if (res.d) {
            self.setData({
              applied: !self.data.applied,
            })
            if (self.data.applied) {
              self.setData({
                payButtonText: '取消提醒',
                isShowApplyMessageModal: true,
                applyMessageResult: '设置成功',
                applyMessageCon: `将于开抢前${res.d.RemindMinutes}分钟提醒您！`,
              })
            } else {
              self.setData({
                payButtonText: '设置提醒',
                isShowApplyMessageModal: true,
                applyMessageResult: '取消提醒成功',
                applyMessageCon: '您可能会错失抢购机会哦~',
              })
            }
          } else {
            common.showToast(res.e.replace(/<[^>]+>/g, ''))
          }
        },
        errorCallback: function (res) { 
           common.showToast(res.e)
        },
      })
    },
    //会员专享弹框
    memberLimit: common.throttle(function () {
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
        isShowMemberLimitModal: true,
      })
    }),
    showRefuse: common.throttle(function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/RefundReadme', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            self.setData({
              refuseTitle: '退款详情',
              refuseCon: res.d,
              isShowRefuseConModal: true,
            })
          }
        },
      })
    }),

    getMallCard: function () {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      let userInfo = this.data.userInfo
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetMallCard', requestData, {
        successCallback: function (res) {
          userInfo.cardTypeID = res.d.CardTypeID
          userInfo.cardTitle = res.d.CardTitle
          that.setData({
            userInfo,
          })
          that.getMemberPlus()
        },
        errorCallback: function (res) { },
      })
    },
    //付费会员
    getMemberPlus: function () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      let that = this
      let userInfo = this.data.userInfo
      let discountData = this.data.discountData
      let detailData = this.data.detailData
      let nowSelectDiscountData = this.data.nowSelectDiscountData
      common.invokeAPI(getApp().globalData.domain + 'a/vip/API/MemberPlus/Get', postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            userInfo.isMemberPlus = data.MemberPlusStatus == 2 && detailData.Tuan.MemberCardDiscountParams.PaidMemberCardDiscount.length > 0
            userInfo.cardLevelID = data.CardLevelID
            userInfo.showDiscountFloat = data.MemberPlusStatus != 2
            that.setData({
              userInfo,
            })
          }
          discountData.forEach(ele => {
            ele.IsOpen = ele.Id == that.data.userInfo.cardTypeID
            ele.IsOpen = ele.Id == that.data.userInfo.cardLevelID && data.MemberPlusStatus == 2 ? true : ele.IsOpen
            ele.ischoosed = ele.Id == that.data.userInfo.cardTypeID
            if (!userInfo.isMemberPlus) {
              nowSelectDiscountData = ele.Id == that.data.userInfo.cardTypeID ? ele : nowSelectDiscountData
            }
            if (userInfo.isMemberPlus) {
              ele.ischoosed = ele.Id == that.data.userInfo.cardLevelID
              nowSelectDiscountData = ele.Id == that.data.userInfo.cardLevelID ? ele : nowSelectDiscountData
            }
          })
          that.setData({
            showName: that.dealName(discountData[0].Name),
            discountData,
            nowSelectDiscountData,
          })

          if (that.data.nowSelectDiscountData) {
            if (detailData.Tuan.showPriceOnly) {
              detailData.Tuan.showPrice = that.data.nowSelectDiscountData.Price
            } else {
              detailData.Tuan.payment = ''
              if (that.data.nowSelectDiscountData.PayAmount > 0) {
                detailData.Tuan.payment = '￥' + that.data.nowSelectDiscountData.PayAmount
              }
              if (that.data.nowSelectDiscountData.PayAmount > 0 && that.data.nowSelectDiscountData.PayScore > 0) {
                detailData.Tuan.payment += '+'
              }
              if (that.data.nowSelectDiscountData.PayScore > 0) {
                detailData.Tuan.payment += that.data.nowSelectDiscountData.PayScore + that.data.jifen
              }
            }
            that.setData({
              detailData,
            })
            return
          }
        },
        errorCallback: function (res) { },
      })
    },

    // 付费会员名字处理
    dealName: function (name) {
      if (!common.isNullOrEmpty(name)) {
        name = name.substring(0, name.indexOf('('))
      }
      return name
    },
    /**
     * 选中某一行优惠
     */
    chooseItem: function (e) {
      var itemindex = e.currentTarget.dataset.itemdata
      var choosedata = this.data.discountData[itemindex]
      let detailData = this.data.detailData
      let discountData = this.data.discountData
      if (choosedata.IsOpen) {
        discountData.forEach(item => {
          item.ischoosed = choosedata.Id == item.Id
        })
        if (detailData.Tuan.showPriceOnly) {
          detailData.Tuan.showPrice = choosedata.Price
        } else {
          detailData.Tuan.payment = ''
          if (choosedata.PayAmount > 0) {
            detailData.Tuan.payment = '￥' + choosedata.PayAmount
          }
          if (choosedata.PayAmount > 0 && choosedata.PayScore > 0) {
            detailData.Tuan.payment += '+'
          }
          if (choosedata.PayScore > 0) {
            detailData.Tuan.payment += choosedata.PayScore + this.data.jifen
          }
        }
        this.setData({
          nowSelectDiscountData: choosedata,
          isMemberLevel: false,
          discountData,
          detailData,
        })
      }
    },

    pay: common.throttle(function (e) {
      let type = e.currentTarget.dataset.type
      let gid = e.currentTarget.dataset.id
      if (type == 2 && gid == 0) {
        if (this.data.detailData.Tuan.GroupPeopleNumber > this.data.detailData.Tuan.Stock) {
          wx.showToast({
            icon: 'none',
            title: '当前库存不足 无法开团',
          })
          return
        }
      }
      let self = this

      if (!self.data.isHaveNoChance) {
        self.setData({
          payButtonStatus: true,
        })
      }
      if (!common.isLogin()) {
        let pageUrl = self.pageUrl
        common.goAuthPage(pageUrl)
        // 去登陆界面
      } else {
        // if (common.isNullOrEmpty(this.data.detailData.Tuan.ActivityDes)) {
        //   self.checkUserMember(e)
        // } else {
        if (this.data.isHaveNoChance) {
          this.setData({
            isShowChanceModal: true,
          })
          return
        }
        let self = this
        var postData = {
          TuanId: self.data._tid,
          MallID: getApp().globalData.mallId,
        }
        common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/CheckMarketActivityLimit', postData, {
          successCallback: function (res) {
            if (res.d.IsCanBuy) {
              self.checkUserMember(e)
            }
          },
          errorCallback: function (res) {
            self.setData({
              payButtonStatus: false,
            })
            if (res.m == 1631) {
              self.setData({
                activityLimitShow: true,
                activityLimitDes: res.e,
              })
            } else {
              common.showToast(res.e)
            }
          },
        })
        //}
      }
    }),
    checkUserMember: function (e) {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: self.data._tid,
      }
      if ( self.data.nowSelectDiscountData ) {
        postData.MemberTypeId = self.data.nowSelectDiscountData.Id
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/CheckUserMember', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            self.setData({
              payButtonStatus: false,
            })
            var data = res.d
            var isPaidMembersOnlySucces = !self.data.paidMembersOnly || (self.data.paidMembersOnly && data.IsPaidMembersOnly)
            if (data.IsMember && data.IsMatchMallCard && isPaidMembersOnlySucces) {
              let type = e.currentTarget.dataset.type
              let gid = e.currentTarget.dataset.id
              var href =
                self.domain +
                'a/tuan/' +
                getApp().globalData.mallId +
                (self.data.newPay ? '/order/create?tid=' : '/order/confirm?tid=') +
                self.data._tid +
                (type == 2 ? '&type=' + self.data.detailData.Tuan.Type + '&gid=' + gid : '') //参团跳转链接
              if (self.data.nowSelectDiscountData) {
                href += '&cardId=' + self.data.nowSelectDiscountData.Id + '&IsVipCard=' + self.data.nowSelectDiscountData.IsVipCard
              }
              console.log(href)
              common.goRoutePage(href)
              self.setData({
                groupOrderShow: false,
                maskShow: false,
              })
              return
            }
            if (!data.IsMember) {
              wx.showModal({
                content: '该团购需要开通会员卡后才能购买',
                showCancel: true,
                cancelText: '取消',
                confirmText: '立即开卡',
                success: function (res) {
                  if (res.confirm) {
                    //这里是点击了确定以后
                    var local = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + self.data._tid //跳转链接
                    var url = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(local) //"/obc?isGoSuccessPage=0&redirecturl="
                    common.goRoutePage(url)
                  }
                },
              })
              return
            }

            if (!data.IsMatchMallCard || !isPaidMembersOnlySucces) {
              self.memberLimit()
              return
            }
          }
        },
        errorCallback: function (res) {
          if ( res.m === 416 ) {
            common.showToast(res.e)
          }
          self.setData({
            payButtonStatus: false,
          })
        },
      })
    },
    //获取分享数据
    getShareData: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        TuanId: self.data._tid,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/Share', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var data = res.d
            if (data.Picture) {
              data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw')
            } else {
              data.Picture = ''
            }

            self.setData({
              shareData: data,
            })
          }
        },
        errorCallback: function () { },
      })
    },
    /**
     * 点击展开适用商户
     */
    checkapply: function (e) {
      this.setData({
        isOpen: !this.data.isOpen,
      })
    },
    //设置提醒
    remindclick: common.throttle(function (e) {
      // let self = this;
      // if(self.data.applied) {
      this.applyMsg()
      // } else {
      //   const temp = this.data.subscribeMessageConfig.find(f => f.msgkey == 101)
      //   if(temp && temp.template) {
      //     msgtem.requestSubscribeMessageByTemplate(temp.template, function(res) {
      //       self.applyMsg()
      //     })
      //   }else {
      //     self.applyMsg()
      //   }
      // }
      // if (e.currentTarget.id == 1) {
      //   this.setData({
      //     payButtonText: "取消提醒"
      //   })
      // } else {
      //   this.setData({
      //     payButtonText: "设置提醒"
      //   })
      // }
    }),
    getCanvasImg: function (gid) {
      var that = this
      let tuanDetail = this.data.detailData
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件
      let qrShareUrl = ''
      let url = tuanDetail.Tuan.qrSharePath
      let qrShare = tuanDetail.Tuan.qrShare
      if (gid) {
        url += '-' + gid
      }
      qrShareUrl = qrShare + encodeURIComponent(url) + '&mallId=' + getApp().globalData.mallId
      console.log('qrShareUrl = ' + qrShareUrl)
      tuanDetail.Tuan.qrShareUrl = qrShareUrl
      this.setData({
        detailData: tuanDetail,
        [`posterdata.miniQrcode`]:
          api.ApiRootUrl_LiteApp +
          'WxMiniAppCode/GetWxaShortCode?appId=' +
          getApp().globalData.appId +
          '&path=' +
          encodeURIComponent(url) +
          '&mallId=' +
          getApp().globalData.mallId,
      })
      return
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
      if (option && option.mallId && option.mallId != getApp().globalData.mallId) {
        getApp().setMallId(option.mallId)
        common.switchMall()
        common.setCookie('selectMallId', option.mallId)
      }
      this.setData({
        jifen: getApp().globalData.jifen,
        isLogin: common.isLogin(),
      })
      let id = option.id
      if (id) {
        this.setData({
          payButtonText: '设置提醒',
          _tid: id,
        })
        if (id.indexOf('-') > -1) {
          let array = id.split('-')
          this.setData({
            _tid: array[0],
            gid: array[1],
          })
          this.getGroupDetail(array[1])
        } else {
          this.setData({
            _tid: id,
          })
        }
      } else {
        //提醒按钮
        this.setData({
          payButtonText: '设置提醒',
          _tid: option.tid,
        })
        let gid = option.gid
        if (gid) {
          console.log('gid = ' + gid)
          this.getGroupDetail(gid)
          this.setData({
            gid: gid,
          })
        }
      }
      this.statistics = {
        _st_url: 'wsk_tuan/tuan/detail',
        _r: this.data._tid,
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getdata()
      this.getShareData()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.data.groupOrder != null && this.data.groupOrder.GroupOrders && this.data.groupOrder.GroupOrders.length > 0) {
        let timeDiff = this.data.timeDiff
        let serverTime = Date.now() - timeDiff
        this.setData({
          serverTime: serverTime,
        })
        this.timeInterval()
      }
      if (this.data.detailData != null && this.data.detailData.Tuan && this.data.detailData.Tuan.Type == 2) {
        this.groupOrderListInterval()
      }
      this.getDetailLiving()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setListInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setListInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    //点击分享操作
    shareThis: function () {
      if (!this.data.isHiddenFriends) {
        this.getCanvasImg()
      }
      this.setData({
        beginShare: true,
      })
    },

    closepal: function () {
      this.setData({
        beginShare: false,
      })
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      let shareUrl = this.shareUrl
      let shareGid = this.data.shareGid
      let sharePin = this.data.sharePin
      if (shareGid && sharePin) {
        let url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + this.data._tid + '&gid=' + shareGid //跳转链接;
        shareUrl = common.getShareUrl(url)
        this.setData({
          sharePin: false,
        })
      }
      let title = this.data.shareData.Title
      if (!title || common.isNullOrEmpty(title)) {
        title = this.data.detailData.Tuan.Name
      }
      return {
        title: title,
        path: shareUrl,
        imageUrl: this.data.shareData.Picture,
      }
    },
    onShareTimeline: function () {
      this.closepal()
      let title = this.data.shareData.Title
      if (!title || common.isNullOrEmpty(title)) {
        title = this.data.detailData.Tuan.Name
      }
      let url = 'id=' + this.data._tid + '&changeMid=' + getApp().globalData.mallId + '&pageUrl=' + encodeURIComponent(this.pageUrl)
      if (this.data.gid) {
        url += '&gid=' + this.data.gid
      }
      return {
        title: title,
        query: url,
      }
    },

    hideMemberLimitModal: function () {
      this.setData({
        isShowMemberLimitModal: false,
      })
    },

    hideRefuseConModal: function () {
      this.setData({
        isShowRefuseConModal: false,
      })
    },

    hideApplyMessageModal: function () {
      this.setData({
        isShowApplyMessageModal: false,
      })
    },
    hideChanceModal: function () {
      this.setData({
        isShowChanceModal: false,
      })
    },
    hideActivityConModal: function () {
      this.setData({
        isShowActivityConModal: false,
      })
    },
    backToPre: function () {
      // wx.navigateBack({
      //   delta: 1
      // })
      var url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index' //跳转链接
      common.goRoutePage(url, 'redirectTo')
    },
  })
)
