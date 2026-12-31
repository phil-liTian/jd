//const { lastRun } = require('gulp');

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
      list: [],
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      pageIndex: 1,
      pageSize: 10,
      tabsData: [
        { Name: '储值卡', cur: true, type: 1 },
        { Name: '实体卡', cur: false, type: 2 },
        { Name: '已失效', cur: false, type: 3 },
      ],
      currentTabsIndex: 0, //顶部 储值卡  实体卡  无效 三种
      currentIndex: 0, //选中的item
      isShowHandleBindCard: false, //解绑的弹框
      isShowCode: false, //券码展示
      isShowPayDialog: false, //展示充值弹框
      isShowPay: false, //支付组件
      isShowInfor: false, //是否展示 详细说明
      isShowTranfer: false, //转赠弹框
      // isShowBianjiIcon: true,//编辑iconfont
      isShowPoster: false, //海报弹框
      posterdata: {}, //生成海报的数据
      cardDetailData: {}, //获取卡的充值梯度  说明解绑等信息
      itemCardCodeData: {}, //二维码以及条码信息
      payDialogContent: {
        tit: '',
        subtit: '',
        cancleBtn: '', //为空时候不显示
        confirmBtn: '立即充值',
        isShowBottomBtn: true, //显示底部按钮
        isShowClose: true, //是否展示X 关闭
      },
      priceList: [
        { Name: '50', cur: true, promotion: 0 },
        { Name: '100', cur: false, promotion: 0 },
        { Name: '200', cur: false, promotion: 0 },
        { Name: '500', cur: false, promotion: 0 },
        { Name: '1000', cur: false, promotion: 0 },
        { Name: '其他金额', cur: false, promotion: 0 },
      ],
      currentPriceIndex: 0,
      inputValue: '送一份大礼，多一份感情',
      textValue: '最美好的事情就是默默的送出我的祝福，毫无保留',
      times: 0, //
      setTimeInterval: '',
      storeShopURL: '',
      myWalletURL: '',
      transferID: '', //转赠id
      SharePhoto: '',
      showView: false,
      isshowAuth: false, //授权弹框
      authdata: '',
      baseInfo: {}, //基础信息
      agreeUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/agreement`,
      subscribeMessageConfig: [
        {
          msgkey: 601, // key值根据msg.js中的来
          template: null,
        },
        {
          msgkey: 602, // key值根据msg.js中的来
          template: null,
        },
      ],
      supportdata: {}, //配置数据
      realNameAuthShow: false,
    },
    realNameAuthCallback(e) {
      let self = this
      const { needAuth, authed } = e.detail
      self.setData({
        realNameAuthShow:false,
      })
      if (needAuth && !authed) {
        common.showToast('请先实名认证')
        return
      }
      self.setData({
        isShowPayDialog: true,
        payDialogContent: {
          tit: '商场尊享卡',
          subtit: '',
          cancleBtn: '', //为空时候不显示
          confirmBtn: '立即充值',
          isShowBottomBtn: self.data.cardDetailData.hasPromotion && self.data.cardDetailData.pricePromotionInfo != '' ? false : true, //显示底部按钮
          isShowClose: true, //是否展示X 关闭
        },
      })
    },
    //点击item
    handleItemTap(e) {
      if (this.data.currentTabsIndex == 2) return
      let toucheIndex = e.currentTarget.dataset.index
      this.data.list.forEach((item, index) => {
        if (index == toucheIndex) {
          item.isShowItemBtm = !item.isShowItemBtm
          if (item.isShowItemBtm) {
            this.getCardDetail(item.cardTempId) //获取卡的配置 定价梯度 详细说明 等信息
          }
        } else {
          item.isShowItemBtm = false
        }
      })
      this.setData({
        currentIndex: toucheIndex,
        list: this.data.list,
      })
    },
    //长按item
    handleItemLongTap(e) {
      if (this.data.currentTabsIndex == 2) return
      let toucheIndex = e.currentTarget.dataset.index
      let item = this.data.list[toucheIndex]
      this.setData({
        [`list[${toucheIndex}]`]: item,
        currentIndex: toucheIndex,
      })
      this.getCardCode()
    },
    //转赠时候生成转赠海报
    HandlePosterShare() {
      let miniurl = `${this.domain}a/storedCard/${getApp().globalData.mallId}/cardTransfer?id=${this.data.transferID}&inputTitle=${
        this.data.inputValue
      }&textValue=${this.data.textValue}`
      let curItemData = this.data.list[this.data.currentIndex]
      this.setData({
        posterdata: {
          titType: 4,
          storedCardImg: 'https://i1.mallcoo.cn/sp_mall/67vfx207-7ee8-4627-ae21-fb0f450cd13d.png',
          otherData: {
            infor: this.data.inputValue,
            name: curItemData.cardTempName, //.splice(0, 3, "..."),
            num: curItemData.cardNo,
          },
          Bonus: '',
          SkuPrice: curItemData.faceValue,
          MarketPrice: 0,
          Name: this.data.textValue, //商品名称
          goodsImg: curItemData.cardStylePic, //商品图片
          miniQrcode:
            api.ApiRootUrl_LiteApp +
            'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
            getApp().globalData.appId +
            '&path=' +
            encodeURIComponent(miniurl) +
            '&mallId=' +
            getApp().globalData.mallId, //分享链接地址
        },
      })
      this.selectComponent('#shareConmponent').getCanvasImgOnly()
    },
    HandlePoster() {
      this.setData({
        isShowTranfer: false,
        isShowPoster: true,
      })
      this.HandlePosterShare()
    },
    //转赠点击postNewData//用于区分点击分享后更新输入内容
    handleTransferClick() {
      let self = this
      var postData = {
        mallId: getApp().globalData.mallId,
        cardNo: this.data.list[this.data.currentIndex].cardNo,
        message: this.data.textValue,
        title: self.data.inputValue,
      }

      var url = `${api.ApiRootUrl_storedCard}cardGift/sendAsGift`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res?.d?.data?.id) {
            self.setData({
              isShowTranfer: true,
              transferID: res.d.data.id,
            })
            self.HandlePosterShare()
          } else {
            common.showToast(res.d.msg)
          }
        },
        errorCallback: function(err) {
          common.showToast(err.e)
        },
      })
    },
    //充值金额输入
    handleBlur(e) {
      let self = this
      if (common.isNullOrEmpty(e.detail.value)) {
        self.setData({
          [`priceList[${5}].Name`]: '其他金额',
          [`priceList[${5}].promotion`]: 0,
        })
      } else {
        let promotionInfo = 0
        const value = e.detail.value
        if (self.data.cardDetailData?.hasPromotion && value >= self.data.cardDetailData?.promotionLimit) {
          if (self.data.cardDetailData.chargePromotionType == 1) {
            promotionInfo = self.data.cardDetailData.chargePromotionValue
          }
          if (self.data.cardDetailData.chargePromotionType == 2) {
            promotionInfo = parseFloat(value * self.data.cardDetailData.chargePromotionValue).toFixed(2)
          }
        }
        self.setData({
          [`priceList[${5}].Name`]: value,
          [`priceList[${5}].promotion`]: promotionInfo,
        })
      }
    },

    //价格选择
    handlePriceSelected(e) {
      let self = this
      let curindex = e.currentTarget.dataset.index
      self.data.priceList.forEach((item, index) => {
        if (index == curindex) {
          item.cur = true
        } else {
          item.cur = false
        }
        if (index == curindex && index == self.data.priceList.length - 1 && !common.isNullOrEmpty(item.Name)) {
          item.Name = ''
        }
      })
      self.setData({
        currentPriceIndex: curindex,
        priceList: self.data.priceList,
      })
    },
    //确认支付
    async HandlePayConfirm() {
      let self = this
      if (this.data.isShowPayDialog) {
        const applyId = await self.requestSubscribeMessageByMsgkey(601)
        let requestData = {
          mallId: getApp().globalData.mallId,
          chargeAmount: self.data.priceList[self.data.currentPriceIndex].Name,
          orderType: 2, //1|购卡 2|充值
          dataSource: 11, //数据来源 11| 微信小程序
          cardStyleId: self.data.list[self.data.currentIndex].cardTempId, //卡样ID
          cardNo: self.data.list[self.data.currentIndex].cardNo,
          msgAuthApplyId: applyId,
        }
        common.invokeAPI(api.ApiRootUrl_storedCard + 'order/submit', requestData, {
          successCallback: function(res) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              if (result?.payAmount > 0) {
                self.setData({
                  isShowPay: true,
                })
                self.popPay.accquireOrderInfo(result.PayOrderID)
              } else {
                var _urlPayResult = self.domain + 'a/prevaluecard/' + getApp().globalData.mallId + '/order/payresult?orderTradeNo=' + result.orderTradeNo
                common.goRoutePage(_urlPayResult, 'redirectTo')
              }
            } else {
              common.showToast(res?.d?.msg ? res.d.msg : '充值失败')
            }
          },
          errorCallback(err) {
            common.showToast(err?.d?.msg ? err.d.msg : '充值失败')
          },
        })
      }
      self.setData({
        isShowPayDialog: false,
        isShowInfor: false,
      })
    },
    payconfirm(e) {
      let self = this
      let requestData = {
        mallId: getApp().globalData.mallId,
        chargeAmount: self.data.priceList[self.data.currentPriceIndex].Name,
        orderType: 2, //1|购卡 2|充值
        dataSource: 11, //数据来源 11| 微信小程序
        cardStyleId: self.data.list[self.data.currentIndex].cardTempId, //卡样ID
        cardNo: self.data.list[self.data.currentIndex].cardNo,
        msgAuthApplyId: e?.applyId,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'order/submit', requestData, {
        successCallback: function(res) {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            if (result?.payAmount > 0) {
              self.setData({
                isShowPay: true,
              })
              self.popPay.accquireOrderInfo(result.PayOrderID)
            } else {
              var _urlPayResult = self.domain + 'a/prevaluecard/' + getApp().globalData.mallId + '/order/payresult?orderTradeNo=' + result.orderTradeNo
              common.goRoutePage(_urlPayResult, 'redirectTo')
            }
          } else {
            common.showToast(res?.d?.msg ? res.d.msg : '充值失败')
          }
        },
        errorCallback(err) {
          common.showToast(err?.d?.msg ? err.d.msg : '充值失败')
        },
      })
    },
    //支付关闭
    closepal: function() {
      this.setData({
        isShowPay: false,
      })
      //跳转到订单页
      let orderUrl = `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/order?orderType=3`
      common.goRoutePage(orderUrl)
    },
    // 海报关闭
    closeQrSharePop() {
      this.setData({
        isShowPoster: false,
      })
    },
    //支付取消
    HandlePayCancle() {
      this.setData({
        isShowPayDialog: false,
        isShowInfor: false,
      })
    },
    //item 底部btn 处理
    HandleNormBtn(e) {
      let self = this
      let seletedIndex = e.currentTarget.dataset.index
      if (seletedIndex == 1) {
        //充值
        self.setData({
         realNameAuthShow: true,
        })
      } else if (seletedIndex == 2) {
        // 转赠
        self.handleTransferClick()
      } else if (seletedIndex == 3) {
        // 解绑以及详细说明 == 1 储值卡 弹出详细说明
        if (self.data.currentTabsIndex == 0) {
          self.setData({
            isShowInfor: true,
            payDialogContent: {
              tit: '',
              subtit: '',
              cancleBtn: '', //为空时候不显示
              confirmBtn: '知道了',
              isShowBottomBtn: true, //显示底部按钮
              isShowClose: false, //是否展示X 关闭
            },
          })
        } else {
          // 解绑
          self.setData({
            isShowHandleBindCard: true,
          })
        }
      }
    },
    //二维码刷新
    HandleRefreshCardCode() {
      let self = this
      clearInterval(self.data.setTimeInterval)
      self.setData({
        [`itemCardCodeData.qrCodeShowLoading`]: true,
      })
      setTimeout(() => {
        self.getCardCode(true)
      }, 500)
    },
    HandleShowCode(e) {
      //用于区分 刷新 跟显示
      if (this.data.currentTabsIndex != 2) {
        let curindex = e.currentTarget.dataset.curindex
        this.setData({
          currentIndex: curindex,
        })
        this.getCardCode()
      }
    },
    closeCodeAlert() {
      this.setData({
        isShowCode: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    getscrollHeight() {
      let self = this
      wx.createSelectorQuery()
        .in(self)
        .select('#bottom')
        .boundingClientRect(rect => {
          wx.createSelectorQuery()
            .in(self)
            .select('#top')
            .boundingClientRect(rect1 => {
              self.setData({
                windowHeight: self.data.windowHeight - rect.height - rect1.height,
              })
            })
            .exec()
        })
        .exec()
    },
    HandletabsBtn: common.throttle(function(e) {
      let self = this
      let curindex = e.currentTarget.dataset.index

      self.data.tabsData.forEach((item, index) => {
        if (index == curindex) {
          item.cur = true
        } else {
          item.cur = false
        }
      })
      self.setData({
        currentTabsIndex: curindex,
        tabsData: self.data.tabsData,
        pageIndex: 1,
        list: [],
        showView: false,
      })
      this.getList()
    }, 1500),
    handleRefresh() {
      this.setData({
        list: [],
        pageIndex: 1,
        showView: false,
      })
      this.getList()
    },

    handleLoadMore() {
      this.getList()
    },
    onLoad: function(options) {
      this.setData({
        currentTabsIndex: options.index ? options.index : 0,
        storeShopURL: `${this.domain}a/storedCard/${getApp().globalData.mallId}/index`,
        myWalletURL: `${this.domain}a/storedCard/${getApp().globalData.mallId}/mywallet`,
      })

      if (!!options.index) {
        this.HandletabsBtn({ currentTarget: { dataset: { index: 1 } } })
      } else {
        this.getList()
      }
      this.getscrollHeight()
      this.getbaseinfo()
      this.getAuthState()
      this.getconfig()
    },
    //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
    getAuthState() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'grantRecord/getByUser', postData, {
        successCallback: function(res) {
          self.data.authdata = res.d.data
          self.checkauth()
        },
      })
    },

    //关闭授权弹框
    closepop() {
      this.setData({
        isshowAuth: false,
      })
      //强制返回
      this.cancelAuth()
    },

    //不同意授权
    cancelAuth() {
      if (getCurrentPages().length == 1) {
        //说明当前是第一页
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      } else {
        //返回上一页
        wx.navigateBack({
          delta: 1,
        })
      }
    },

    //同意授权
    confirmAuth() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'GrantRecord/Confirm', postData, {
        successCallback: function(res) {
          if (!(res.m == 1 && res.d.bizCode == 1)) {
            self.cancelAuth()
          }
        },
      })
    },
    checkauth() {
      let self = this
      let baseInfo = self.data.baseInfo
      let authdata = self.data.authdata
      if (baseInfo.grantNeed && (authdata == null || authdata.grant == false)) {
        //出授权弹框
        self.setData({
          isshowAuth: true,
        })
      }
    },
    //获取计处配置
    getbaseinfo() {
      let postData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'baseConfig/get', postData, {
        successCallback: function(res) {
          if (res?.d?.data) {
            let result = res.d.data
            self.data.tabsData[0].Name = result.name
            self.setData({
              baseInfo: result,
              tabsData: self.data.tabsData,
            })
          }
          self.checkauth()
        },
      })
    },
    //解绑实体卡
    HandleBindCard(e) {
      let self = this
      var postData = {
        mallId: getApp().globalData.mallId,
        cardNo: self.data.list[self.data.currentIndex].cardNo,
      }
      var url = `${api.ApiRootUrl_storedCard}card/unBindEntityCard`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res?.d?.bizCode == 1) {
            common.showToast('解绑成功')
            self.setData({
              pageIndex: 1,
              list: [],
              showView: false,
            })
            self.getList()
          } else {
            common.showToast(res?.d?.msg ? res.d.msg : '解绑失败，请重试')
          }
        },
        errorCallback: function(err) {
          common.showToast(err?.d?.e ? err.d.e : '解绑失败，请重试')
        },
      })
    },

    //获取二维码
    getCardCode(isRefresh) {
      let self = this
      self.setData({
        [`itemCardCodeData.qrCodeShowLoading`]: true,
      })
      var postData = {
        mallId: getApp().globalData.mallId,
        cardNos: [self.data.list[self.data.currentIndex].cardNo],
      }
      var url = `${api.ApiRootUrl_storedCard}card/getQRCode`

      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res?.d?.data) {
            let result = res.d.data
            result.cardTempName = self.data.list[self.data.currentIndex].cardTempName
            result.cardNo = self.data.list[self.data.currentIndex].cardNo
            result.qrCodeShowLoading = false
            result.qrCodeUrl =
              getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + result.qrCode + '&w=440&h=440'
            result.barCodeUrl =
              getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + result.qrCode + '&w=710&h=140'
            if (result?.expires && result?.serverTime) {
              result.expires = common.dateFormat(result.expires, 'yyyy/MM/dd HH:mm:ss')
              result.serverTime = common.dateFormat(result.serverTime, 'yyyy/MM/dd HH:mm:ss')
              result.expiresTimes = (new Date(result.expires).getTime() - new Date(result.serverTime).getTime()) / 1000
            } else {
              result.expiresTimes = 0
            }
            if (isRefresh) {
              self.setData({
                itemCardCodeData: result,
              })
            } else {
              self.setData({
                isShowCode: true,
                itemCardCodeData: result,
              })
            }
            self.startCountdown(result.expiresTimes)
          } else {
            common.showToast(res?.d?.msg)
          }
        },
        errorCallback: function(err) {
          common.showToast(err.e)
        },
      })
    },
    startCountdown: function(countdown) {
      if (countdown < 1) return
      let that = this
      let countdownNum = countdown
      // 设置定时器
      let timer = setInterval(function() {
        countdownNum--
        // 倒计时结束
        if (countdownNum <= 0) {
          clearInterval(timer)
          that.HandleRefreshCardCode()
        }
      }, 1000)
      that.setData({
        setTimeInterval: timer,
      })
    },
    getCardDetail(id) {
      let self = this
      var postData = {
        mallId: getApp().globalData.mallId,
        cardTempId: id,
      }
      var url = `${api.ApiRootUrl_storedCard}cardTemplate/getDetail`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res?.d?.data?.detail) {
            let result = res.d.data.detail
            let list = result.chargeLadders
            let listItem = self.data.list[self.data.currentIndex]
            result.shopDTOListNew = result.shopDTOList?.map(item => {
              return item.name
            })
            result.times = `${listItem.validityBeginDate}至${listItem.validityEndDate}`

            result.shopDTOListNew = result.shopDTOListNew?.length > 0 ? result.shopDTOListNew.join('；') : ''
            result.pricePromotionInfo = ''
            if (result.hasPromotion && !common.isNullOrEmpty(result.chargePromotionType)) {
              result.pricePromotionInfo =
                result.chargePromotionType == 1
                  ? result.promotionLimit > 0
                    ? `充值满${result.promotionLimit}立减${result.chargePromotionValue}`
                    : result.chargePromotionValue
                    ? `充值立减${result.chargePromotionValue}`
                    : ''
                  : result.promotionLimit > 0
                  ? `充值满${result.promotionLimit}立享${result.chargePromotionValue}折优惠`
                  : `充值立享${result.chargePromotionValue}折优惠`
            }
            self.setData({
              cardDetailData: result,
            })
            if (list?.length > 0) {
              let newlist = []
              list.forEach(item => {
                newlist.push({ Name: item.price, cur: false, promotion: item.promotion })
              })
              self.setData({
                priceList: newlist.concat({ Name: '其他金额', cur: false, promotion: 0 }),
              })
            }
          }
        },
        errorCallback: function(err) {
          common.showToast(err.e)
        },
      })
    },
    getList: function() {
      //first:是否初次加载
      let self = this
      // self.pullDownComponent?.loadingStatus(1)
      var postData = {
        mallId: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
        type: self.data.tabsData[self.data.currentTabsIndex].type,
      }
      wx.showLoading({
        title: '加载中...',
      })
      var url = `${api.ApiRootUrl_storedCard}card/getList`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res?.d?.data?.cardList?.length > 0) {
            let result = res.d.data.cardList
            self.handelResult(result)
            self.setData({
              showView: true,
            })
            self.data.pageIndex += 1
            self.selectComponent('#pulldown')?.loadingStatus(2, result.length === self.data.pageSize)
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                list: [],
              })
            }
            self.setData({
              showView: true,
            })
            self.selectComponent('#pulldown')?.loadingStatus(0, self.data.pageIndex === 1)
          }
          self.setData({
            pageIndex: self.data.pageIndex,
            showView: true,
          })
        },
        errorCallback: function(err) {
          wx.hideLoading()
          common.showToast(err?.d?.msg)
          self.setData({
            showView: true,
          })
          self.selectComponent('#pulldown')?.loadingStatus(-1)
        },
      })
    },
    handelResult(data) {
      data.forEach(item => {
        item.expireTime = common.isNullOrEmpty(item.expireTime) ? '' : common.dateFormat(item.expireTime, 'yyyy-MM-dd HH:mm:ss')
        item.cardStylePic = common.formatImgUrl(item.cardStylePic, 343 * 2, 420, 0, 100, 'png')
        item.cardTempName = common.isNullOrEmpty(item.cardTempName) && this.data.currentTabsIndex == 1 ? '实体卡' : item.cardTempName
        if (item.invalidType == 1) {
          item.invalidstate = '过期'
        } else if (item.invalidType == 2) {
          item.invalidstate = '冻结'
        } else if (item.invalidType == 3) {
          item.invalidstate = '作废'
        }
      })
      this.setData({
        list: this.data.list.concat(data),
      })
    },

    //获取高级配置
    getconfig() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'AdvanceConfig/get', postData, {
        successCallback: res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              supportdata: result,
            })
          }
        },
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.selectComponent('#pulldown')?.pullDownScrollTop()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      clearInterval(this.data.setTimeInterval)
    },
    inputValue(e) {
      this.setData({
        inputValue: e.detail.value,
      })
    },
    textValue(e) {
      this.setData({
        textValue: e.detail.value,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      //this.getdata();
      this.popPay = this.selectComponent('#popPay')
    },
    shareImgeSuccess(e) {
      this.setData({
        SharePhoto: e.detail,
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function(e) {
      if (!!e && e.from != 'button') {
        return {
          title: `我的卡包`,
          path: this.shareUrl,
          imageUrl: '', //后期需要完善
        }
      } else {
        //转赠弹框中的分享
        this.setData({
          isShowTranfer: false,
        })
        let img = this.data.SharePhoto // common.formatImgUrl(this.data.SharePhoto, 750, 600, 0);
        let miniurl = `${this.domain}a/storedCard/${getApp().globalData.mallId}/cardTransfer?id=${this.data.transferID}&inputTitle=${
          this.data.inputValue
        }&textValue=${this.data.textValue}` //跳转链接;
        return {
          title: this.data.inputValue,
          path: common.getShareUrl(miniurl),
          imageUrl: img,
        }
      }
    },
  })
)
