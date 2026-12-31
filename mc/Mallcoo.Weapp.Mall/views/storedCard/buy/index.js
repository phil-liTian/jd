//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      cardStyleList: [],
      cardTempList: [],
      cardid: '',
      curCard: {},
      minLimit: 0,
      maxLimit: 9999,
      scrollLeft: '', //自动滑动距离
      walletUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/mywallet`,
      isShowInfor: false,
      cardDetail: {}, //卡详情
      buydata: {
        totalPrice: '0.00', //应付总价
        oldPrice: '0.00', //原价
        freePrice: 0, //优惠
        count: 0, //购买份数
      },
      carTempList: [],
      isShow: false, //支付弹框
      czkName: '',
      ctitle: '', //页面标题读选中卡的名称
      subscribeMessageConfig: [
        {
          msgkey: 600, // key值根据msg.js中的来
          template: null,
        },
      ],
      infoDialog: {
        isShowBottomBtn: false,
        isShowClose: false,
        tit: '',
        height: '1000',
      },
      realNameAuthShow: false,
      authBuydata: {},
    },
    realNameAuthCallback(e) {
      let self = this
      // const {needAuth} = e
      const { needAuth, authed } = e.detail
      self.setData({
        realNameAuthShow: false,
      })
      if (needAuth && !authed) {
        common.showToast('请先实名认证')
        return
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'order/submit', self.data.authBuydata, {
        successCallback: function(res) {
          let result = res.d.data
          if (res.d.bizCode == 1 && res.m == 1 && !common.isNullOrEmpty(result)) {
            self.setData({
              isShow: true,
            })
            self.popPay.accquireOrderInfo(result.PayOrderID)
          } else {
            common.showToast(res.d.msg)
          }
          self.setData({
            authBuydata: {},
          })
        },
      })
    },
    onLoad(options) {
      this.getList()
      this.getcardStyleList()
      this.setData({
        cardid: options.id,
        czkName: options.name,
        ctitle: options.cname,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    //获取卡样列表
    getcardStyleList() {
      let requestData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'cardStyle/getStyleList', requestData, {
        successCallback: function(res) {
          let result = res.d.data.cardStyleList
          let scrollLeft = self.data.scrollLeft
          if (!common.isNullOrEmpty(result)) {
            result.forEach(item => {
              item.pic_s = common.formatImgUrl(item.pic, 316, 190)
              item.pic_b = common.formatImgUrl(item.pic, 686, 412, 3, 100, 'row')
            })

            let curCard = result.filter((item, index) => {
              return item.id == self.data.cardid
            })

            let curindex = result.findIndex((item, index) => {
              return item.id == self.data.cardid
            })

            //自动滑动到选中卡样
            scrollLeft = 90 * curindex
            self.setData({
              cardStyleList: result,
              curCard: curCard[0],
              curindex: curindex,
              scrollLeft: scrollLeft,
            })
          }
        },
        errorCallback: function(res) {},
      })
    },

    //选择卡样
    chosecard(e) {
      let self = this
      let idx = e.currentTarget.dataset.index
      let scrollLeft = self.data.scrollLeft
      let cardStyleList = self.data.cardStyleList
      let curCard = self.data.curCard
      let ctitle = self.data.cardStyleList[idx].name

      scrollLeft = 90 * idx - 24
      curCard = cardStyleList[idx]
      self.setData({
        scrollLeft: scrollLeft,
        curindex: idx,
        curCard: curCard,
        ctitle: ctitle,
      })
    },

    //获取卡模板列表
    getList() {
      let requestData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'cardTemplate/getList', requestData, {
        successCallback: function(res) {
          let result = res.d.data.cardTempList
          if (!common.isNullOrEmpty(result)) {
            result.forEach(item => {
              item.faceValue1 = common.numFormat(item.faceValue)
              item.isshowAdd = false //默认不显示加减框
              item.vnum = 1
              item.maxLimit = item.overStock < 1 ? 0 : Math.min(item.overStock, item.perUserLimit)
            })

            self.setData({
              cardTempList: result,
            })
          }
        },
      })
    },

    //获取卡模板详情
    getCardDetail(id) {
      let self = this
      let requestData = {
        mallId: getApp().globalData.mallId,
        cardTempId: id,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'cardTemplate/getDetail', requestData, {
        successCallback: function(res) {
          let result = res.d.data.detail
          if (!common.isNullOrEmpty(result)) {
            result.faceValue1 = common.numFormat(result.faceValue)
            if (!common.isNullOrEmpty(result.shopDTOList) && result.shopDTOList.length > 0) {
              let newarr = []
              result.shopDTOList.map(item => {
                return newarr.push(item.name)
              })
              result.shopname = newarr.join(';')
            }
            result.vnum = 1
            result.maxLimit = result.overStock < 1 ? 0 : Math.min(result.overStock, result.perUserLimit)
            self.setData({
              cardDetail: result,
              isShowInfor: true,
            })
          }
        },
      })
    },

    //储值卡详情弹框
    showdetail(e) {
      let self = this
      let id = e.currentTarget.dataset.id
      // self.setData({
      // })
      self.getCardDetail(id)
    },

    //关闭储值卡详情弹框
    hideShowInfor() {
      let self = this
      self.setData({
        isShowInfor: false,
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function(e) {
      return {
        title: `${this.data.ctitle}`,
        path: this.shareUrl,
        imageUrl: '', //后期需要完善
      }
    },

    //显示加减号
    showcontrol(e) {
      let self = this
      let idx = e.currentTarget.dataset.index
      //单独赋值，不要修改整个列表
      self.setData({
        [`cardTempList[${idx}].isshowAdd`]: true,
      })
    },

    //数量获取
    callbackA(e) {
      let self = this
      let addnum = e.detail.count
      // let idx = e.currentTarget.dataset.index
      // let cardTempList = self.data.cardTempList
      // //显示加减框时再去计算
      // if (cardTempList[idx].isshowAdd) {
      self.caculateNum(addnum)
      // }
    },

    //筛选出已挑选的储值卡并计算总值
    caculateNum(addnum) {
      let self = this
      // let cardTempList = self.data.cardTempList
      let buydata = self.data.buydata
      let item = self.data.cardDetail // cardTempList[idx]
      // if (addnum == 0) {
      //   //如果减到0则加减框隐藏
      //   item.isshowAdd = false

      //   //需单独处理修改的值，否则会死循环
      //   self.setData({
      //     [`cardTempList[${idx}].isshowAdd`]: false,
      //   })
      // } else {
      //否则将选择的份数赋值到列表数据中计算总数
      item.vnum = addnum
      self.setData({
        [`cardDetail.vnum`]: addnum,
      })
      // }

      //选择的所有储值卡数据
      // let newarr = cardTempList.filter(item => {
      //   return item.isshowAdd == true
      // })

      //处理储值卡列表用于购买时数据传入
      // let carTempList = self.data.carTempList

      // carTempList = carTempList.map(item => {
      //   return {
      //     cardTempId: item.id,
      //     num: item.vnum,
      //   }
      // })

      let sum = 0
      let tPrice = 0
      let oPrice = 0
      let fPrice = 0

      // newarr.forEach(item => {
      sum += item.vnum
      oPrice += item.faceValue * item.vnum
      //如果有优惠
      if (item.hasPromotion) {
        tPrice += parseFloat(item.faceValue - item.promotionCalValue) * item.vnum
        fPrice += parseFloat(item.promotionCalValue) * item.vnum
      } else {
        tPrice = oPrice
      }

      //   return sum, tPrice, oPrice
      // })

      buydata.count = sum //总储值卡份数
      buydata.totalPrice = common.numFormat(tPrice.toFixed(2)) //总储值卡应付总价
      buydata.oldPrice = common.numFormat(oPrice) //总储值卡原价
      buydata.freePrice = fPrice.toFixed(2) //总储值卡优惠金额

      self.setData({
        buydata,
        // carTempList,
        // cardDetail: item,
      })
    },

    //立刻购买
    buynow(e) {
      let self = this
      let dettail = self.data.cardDetail
      let requestData = {
        mallId: getApp().globalData.mallId,
        orderType: 1, //1|购卡 2|充值
        dataSource: 11, //数据来源 11| 微信小程序
        cardStyleId: self.data.curCard.id, //卡样ID
        carTempList: [{ cardTempId: dettail.id, num: dettail.vnum }], //卡模板集合
        msgAuthApplyId: e?.applyId,
      }
      this.setData({
        realNameAuthShow: true,
        authBuydata: requestData,
      })
    },

    //支付关闭
    closepal: function() {
      this.setData({
        isShow: false,
      })
      //跳转到订单页
      let orderUrl = `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/order?orderType=3`
      common.goRoutePage(orderUrl)
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)
