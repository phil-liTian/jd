const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      payUrl: '',
      chargeUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`,
      bindUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/cardbind`,
      recordUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/consumelist`,
      orderUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/myorderlist`,
      coupondata: {},
      tabdata: [
        {
          name: '可使用',
          num: 1,
        },
        {
          name: '转赠',
          num: 2,
        },
        {
          name: '已使用',
          num: 3,
        },
      ],
      pageIndex: 1,
      curtab: 0,
      isShow: false, // 是否显示支付密码弹框
      isShowPhoneModal: false,
      infoList: null,
      transtype: 1,
      shareData: {},
      showBalance:false,
    },

    /**
     * 生命周期函数--监听页面加
     */
    onLoad: function (options) {
      this.gettotalnum()
    },

    // 切换tab
    changetab (e) {
      let idx = e.currentTarget.dataset.index
      let num = e.currentTarget.dataset.num
      this.setData({
        curtab: idx,
        pageIndex: 1,
      })
      this.GetMyCardBag(num, () => {
        let coupondata = this.data.coupondata
        let transtype = this.data.transtype
        if (num == 1) {
          coupondata.cardExtInfo = coupondata.cardExtInfo1
          transtype = 1
        } else if (num == 2) {
          coupondata.cardExtInfo = coupondata.cardExtInfo2
          transtype = 2
        } else {
          coupondata.cardExtInfo = coupondata.cardExtInfo3
          transtype = 3
        }

        this.setData({
          coupondata,
          transtype,
        })
      })
    },

    // 查询顶部轮播文案和待领取卡
    GetTopCarouselAndReceiveList () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetTopCarouselAndReceiveList`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result.topCarouselConfig)) {
              let data1 = result.topCarouselConfig.concat(result.topCarouselConfig)
              this.setData({
                topCarouselConfig: data1,
              })
            }

            //接受转赠的数据
            if (!common.isNullOrEmpty(result.infoList)) {
              result.infoList.map((item) => {
                let t1 = new Date(item.createTime).getTime()
                let t2 = result.transferValidity * 60 * 60 * 1000
                // 转赠时间+时效
                let t3 = t1 + t2
                let t4 = new Date(t3)
                let t5 = common.judgeDate(common.dateFormat(t4, "yyyy/MM/dd HH:mm:ss"))
                let t6 = common.formatTime(t4).substr(11, 5)
                let t7 = `${t5} ${t6} 前领取有效`
                item.lasttime = t7
              })
              //只显示最早的那条
              let showinfo = result.infoList[result.infoList.length - 1]
              this.setData({
                infoList: result.infoList,
                showinfo,
              })
            }
          }
        },
      })
    },

    // 查询我的卡包列表 可使用|已使用
    GetMyCardBag (num, callback) {
      let postData = {
        MallID: getApp().globalData.mallId,
        pageIndex: this.data.pageIndex,
        pageSize: 50,
        cardStatus: num,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetMyCardBag`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            let coupondata = this.data.coupondata
            // cardStatus：卡状态：1-可使用 , 2-转赠中 , 3-已使用 、 失效卡、 转赠成功
            // cardLever: "P",  P代表主卡,可充值
            if (!common.isNullOrEmpty(result)) {
              if (!common.isNullOrEmpty(result.cardExtInfo)) {
                result.cardExtInfo.map(item => {
                  item.cardlast = item.cardNo.substr(-4)
                  if(item.cardLever == 'P'){
                    //主卡写死图
                    item.cardDetailImage = 'https://i1.mallcoo.cn/sp_mall/70t37ba0-c11e-463f-9f44-776cf3aacb84.png'
                  }else{
                    item.cardDetailImage = common.formatImgUrl(item.cardImage, 700, 275, 3, 100, '_raw')
                  }
                  if (item.cardLever == 'P') {
                    // 主卡
                    item.buydetailUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/buyDetail?cardNo=${item.cardNo
                      }&cardLever=${item.cardLever}&cardBalance=${item.cardBalance}&cardName=${item.cardName}`
                  } else {
                    //如果是历史卡（cardActivityID为nul）则不能跳去购卡详情；想进入详情，cardActivityID必须有值，主卡除外。
                    if (common.isNullOrEmpty(item.cardActivityID)) {
                      item.buydetailUrl = ''
                      item.cardDetailImage = 'https://i1.mallcoo.cn/sp_mall/70t37ba0-c11e-463f-9f44-776cf3aacb84.png'
                    } else {
                      // 副卡且是新数据
                      item.buydetailUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/buyDetail?cardNo=${item.cardNo
                        }&cardLever=${item.cardLever}&cardBalance=${item.cardBalance}&cardName=${item.cardName}&cardExpiredDateStr=${item.cardExpiredDateStr}`
                    }
                  }
                })
              }
              if (num == 1) {
                //手动把可使用列表里余额为0的卡挪到已使用列表下
                let filtlist = result.cardExtInfo.filter((item) => {
                  return item.cardLever == 'P' || (item.cardBalance !== '0.00' && item.cardLever != 'P')
                })

                //筛选出余额为0的副卡
                let zerolist = result.cardExtInfo.filter((item) => {
                  return item.cardBalance == '0.00' && item.cardLever != 'P'
                })
                coupondata.cardExtInfo1 = filtlist
                coupondata.cardExtInfo = filtlist
                this.setData({
                  totalnum1: filtlist.length,
                  coupondata,
                  zerolist,
                  totalAmount: result.totalAmount,
                })
              } else if (num == 2) {
                coupondata.cardExtInfo2 = result.cardExtInfo || []
                coupondata.transtype = 2
                if (coupondata.cardExtInfo2.length > 0) {
                  coupondata.cardExtInfo2.map((citem) => {
                    if (citem.cardLever == 'P') {
                      // 主卡
                      citem.edetailUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/ecardDetail?cardNo=${citem.cardNo
                        }&cardLever=P&cardBalance=${citem.cardBalance}&cardName=${citem.cardName}&istransfer=true`
                    } else {
                      // 其它品类卡
                      // citem.buydetailUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/buyDetail?cardNo=${citem.cardNo
                      // }&cardLever=P&cardBalance=${citem.cardBalance}&cardName=${citem.cardName}&cardExpiredDateStr=${citem.cardExpiredDateStr}&istransfer=true`

                      citem.buydetailUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/buyDetail?cardNo=${citem.cardNo
                      }&cardLever=${citem.cardLever}&cardBalance=${citem.cardBalance}&cardName=${citem.cardName}&cardExpiredDateStr=${citem.cardExpiredDateStr}&istransfer=true`
                    }
                  })
                }

                this.setData({
                  coupondata,
                  totalnum2: !common.isNullOrEmpty(result.cardExtInfo) ? result.cardExtInfo.length : 0,
                })
              } else {
                let zerolist = this.data.zerolist || []
                coupondata.transtype = 3
                let totalnum3 = this.data.totalnum3
                if (!common.isNullOrEmpty(result.cardExtInfo)) {
                  totalnum3 = result.cardExtInfo.length + zerolist.length
                  coupondata.cardExtInfo3 = result.cardExtInfo.concat(zerolist)
                } else {
                  totalnum3 = zerolist.length
                  coupondata.cardExtInfo3 = zerolist
                }
                this.setData({
                  coupondata,
                  totalnum3,
                })
              }
            }
            if (typeof callback === 'function') {
              callback()
            }
          } else {
            this.setData({
              coupondata: {},
            })
          }
        },
      })
    },

    // 价格加密
    showcount () {
      let showBalance =this.data.showBalance
      showBalance = !showBalance
      this.setData({
        showBalance,
      })
    },

    //点击转赠
    gotocharge (e) {
      let cardno = e.currentTarget.dataset.cardno
      let img = e.currentTarget.dataset.img
      let shareData = this.data.shareData
      shareData.imageUrl = img

      console.log('shareData', shareData)
      this.setData({
        istransfer1: true,
        shareData,
        transfercardNo: cardno,
      })
    },

    sendno (e) {
      let no = e.detail
      let shareData = this.data.shareData
      shareData.path = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/acceptgift?cardNo=${this.data.transfercardNo}&sendno=${no}`
      this.setData({
        shareData,
        sendno: no,
      })
      //组件转赠后刷新列表数据
      this.gettotalnum()
    },

    //关闭转赠弹框
    closepal1: function () {
      this.setData({
        istransfer1: false,
      })
    },

    // 获取各个状态下的列表数据
    gettotalnum () {
      this.GetMyCardBag(1, () => {
      })
      this.GetMyCardBag(2, () => {
      })
      this.GetMyCardBag(3, () => {
      })
      let tabdata = this.data.tabdata
      setTimeout(() => {
        tabdata[0].usednum = this.data.totalnum1
        tabdata[1].usednum = this.data.totalnum2
        tabdata[2].usednum = this.data.totalnum3
        this.setData({
          tabdata,
        })
      }, 1500)
    },

    // 点击支付码
    showpaypop (e) {
      let type = e.currentTarget.dataset.name || ''
      let level = e.currentTarget.dataset.level
      let activityId = level == "S" ? e.currentTarget.dataset.activityid : '0'
      let cardsigle = e.currentTarget.dataset.cardsigle
      let cardno = e.currentTarget.dataset.cardno
      this.setData({
        isShow: true,
        ctype: type,
        clevel: level,
        activityId,
        cardsigle,
        cardno,
      })
    },

    // 关闭支付弹框
    closepal: function () {
      this.setData({
        isShow: false,
      })
    },

    // 获取电话
    getphone () {
      let postData = {
        MallID: getApp().globalData.mallId,
        type: 6,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ShoppingCardConfig`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              phone: result,
            })
          }
        },
      })
    },

    // 打开电话弹窗
    openPhoneModal: function () {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    // 关闭电话弹窗
    closePhoneModal: function () {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    //获取logo
    getMallConfig () {
      common.invokeAPI(getApp().globalData.domain + 'api/home/Mall/Get', {
        ID: getApp().globalData.mallId
      }, {
        successCallback: (res) => {
          res.d.Logo = common.formatImgUrl(res.d.Logo, 230, 230)
          this.setData({
            malllogo: res.d.Logo
          })
        }
      })
    },

    //去领取
    gorecept (e) {
      let sendno = e.currentTarget.dataset.sendno
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/acceptgift?cardNo=${this.data.showinfo.cardNo}&sendno=${sendno}`
      common.goRoutePage(url)
    },

    onShareAppMessage () {
      let shareData = this.data.shareData
      return {
        title: '您给好友赠送了一张提货卡',
        path: common.getShareUrl(shareData.path),
        imageUrl: shareData.imageUrl,
      }
    },

    // 查询我的购物卡信息
    GetMyStoredCard (callback) {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetMyStoredCard`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              result.avatar = common.formatImgUrl(result.avatar, 62, 62, 1, 100, '_raw')
              if (!common.isNullOrEmpty(result.rechargeAdImageList)) {
                result.rechargeitem = common.formatImgUrl(result.rechargeAdImageList[0].image, 670, 140, 1, 100, '_raw')
                result.rechargeUrl = result.rechargeAdImageList[0].url
              }
              if (!common.isNullOrEmpty(result.openCardTopImage)) {
                result.openCardTopImage.image = common.formatImgUrl(result.openCardTopImage.image, 610, 320, 1, 100, '_raw')
              }
              if (!common.isNullOrEmpty(result.openCardImageList)) {
                result.openCardImageList.map(item => {
                  item.image = common.formatImgUrl(item.image, 336, 144, 1, 100, '_raw')
                })
              }
              if (!result.activate) {
                common.showToast('请开通储值卡')
                setTimeout(() => {
                  common.goRoutePage(this.data.giftcardurl, "reLaunch");
                }, 300)
              }

              this.setData({
                cuserdata: result,
              })
            }
          }
          callback()
        },
      })
    },

    // 查询列表
    GetStoredCardList () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardType:0,
        pageIndex:1,
        pageSize:100,
        rankSort:2,  //综合排序
        amountSort:0, //面值排序
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetStoredCardListV2`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              result.map((item)=>{
                item.cardImage = common.formatImgUrl(item.cardImage, 700, 275, 3, 100, '_raw')
                item.cardDetailImage = common.formatImgUrl(item.cardDetailImage, 670, 375, 1, 90, '_raw')
                item.linkUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/ecardDetail?cardActivityID=${item.id}&cardNo=${item.cardActivityNo}&cardimg=${item.cardDetailImage}`
              })
              this.setData({
                cardlist:result
              })
            }
          }
        },
      })
    },


    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      // this.setData({
      //   curtab:0,
      // })
      this.GetTopCarouselAndReceiveList()
      
      this.getphone()
      this.getMallConfig()
      this.GetMyStoredCard(()=>{
        this.GetStoredCardList()
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.setData({
        istransfer1: false,
      })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        istransfer1: false,
      })
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)
