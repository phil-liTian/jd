const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
let { domain, statusBarHeight, windowHeight } = getApp().globalData
Page(
  master.build({
    
    data: {
      tabCount: 2,
      initStatus: [],
      psObj: {
        activity: 50,
        points: 50,
        coupons: 50,
      },
      isFirstIn: true, // 是否首次进入
      ua_page:'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData:{},
      setListInterval:'',
      qrCodeShowLoading: false,
      isShowDistributionInfo:false,
      IsGrayTheme: '',
      // 微信模板消息数据配置

      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },{
          msgkey: 10006,
          template: null,
        },{
          msgkey: 10007,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
    },

    onReady: function () { 
      
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    onLoad: function () {
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()



    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    showSelectPop (data) {
      let mallid = common.getCookie('selectMallId')
      if (common.isNullOrEmpty(mallid)) {
        // 处理数据
        let detailData = data.detail.map(item => {
          return item.mall
        })
        detailData = this.flatten(detailData)
        detailData = detailData.map(item => {
          item.MallId = item.mallId
          item.MallName = item.mallName
          return item
        })
        this.setData({
          showSelect: true,
          selectArr: detailData,
        })
      }
    },
    changeMall (e) {
      let mallid = e.currentTarget.dataset.id || e.detail.currentTarget.dataset.id
      this.setData({
        showSelect: false,
      })
      getApp().setMallId(mallid)
      common.switchMall()
      getApp().globalData.setMallStatus = 1
      common.setCookie('selectMallId', mallid)
      this.onPullDownRefresh()
    },
    showPop ({ detail }) {
      this.setData({
        isShowModal: true,
        nearbyMall: detail.nearbyMall,
        nearbyMid: detail.nearbyMid,
      })
    },
    computeHead ({ scrollTop }) {
      if (scrollTop > 0 && !this.data.newHeadFixedStatus) {
        this.data.newHeadFixedStatus = true
        if (this.selectComponent('#xtdNew')) {
          this.selectComponent('#xtdNew').setFixed(true)
        }
      } else if (scrollTop <= 0 && this.data.newHeadFixedStatus) {
        this.data.newHeadFixedStatus = false
        if (this.selectComponent('#xtdNew')) {
          this.selectComponent('#xtdNew').setFixed(false)
        }
      }
    },
    onPageScroll (e) {
      this.initscroll(e)
      this.computeHead(e)
    },
    getGiftInfo: function () {
      let that = this
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: this.data.psObj.points,
        cid: 0,
        bs: '',
      }

      common.invokeAPI(`${this.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
        successCallback: function (res) {
          let result = res.d
          let giftList = []
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            let price = `${result[i].b}积分`
            if (result[i].PayType == 1) {
              price += `+${result[i].PayMoney}元`
            }
            var IsBegin = false
            var NowDate = new Date()
            var OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
            var ExchangeStartData = common.isNullOrEmpty(result[i].ExchangeStartTime)
              ? result[i].ExchangeStartTime
              : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
            if (OnlineData > NowDate || ExchangeStartData > NowDate) {
              IsBegin = true
            }
            giftList.push({
              img: imgUrl,
              title: result[i].n,
              price: price,
              stock: result[i].sc,
              href: `${that.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              IsBegin: IsBegin,
              bonus: result[i].b,
              id: result[i].id,
            })
          }
          let pageJson = that.data.pageJson
          const index = pageJson?.findIndex(n => n?.Name === '武汉摩尔城-小程序-首页-活礼惠组件')
          if(index === -1 ){
            return
          }
          that.hlhListAlias = `pageJson[${index}]`
          that.setData({
            [`pageJson[${index}].giftList`]:giftList,
            [`pageJson[${index}].giftUrl`]: `${that.domain}a/gift/${getApp().globalData.mallId}`,
            [`pageJson[${index}].giftAll`]: giftList.length < that.data.psObj.points,
          },() => {
            that.data.initStatus.push(true)
            that.init()
          })
        },
        errorCallback: function (res) {
          wx.showToast({
            title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },

    getPromotionList: function () {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
        pageIndex: 1,
        pageSize: this.data.psObj.coupons,
        dataType: 0,
        orderField: 6,
        shopID: null,
        CategoryID: -1,
        timeType: 0,
        isNeedSign: null,
      }

      common.invokeAPI(`${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList?_type=3`, postData, {
        successCallback: function (res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', proList, 'prolist')
          if (proList && proList.length > 0) {
            for (var i in proList) {
              proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${proList[i].ID}`
              if (common.isNullOrEmpty(proList[i].PhotoSmall)) {
                proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
              } else {
                proList[i].Photo = common.formatImgUrl(proList[i].PhotoSmall, 180, 180, 1, 100, '_raw')
              }
              proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            }
          }
          const index = that.data.pageJson?.findIndex(n => n?.Name === '武汉摩尔城-小程序-首页-活礼惠组件')
          if(index === -1 ){
            return
          }
          that.setData({
            [`pageJson[${index}].promotionList`]: proList,
            [`pageJson[${index}].promotionUrl`]: `${that.domain}a/custom/${getApp().globalData.mallId}/xtd/offerlist`,
            [`pageJson[${index}].giftAll`]: proList.length < that.data.psObj.coupons,
          },() => {
            that.data.initStatus.push(true)
            that.init()
          })
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    getActivityList: function () {
      let that = this
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = -1
      postData.pageIndex = 1
      postData.pageSize = this.data.psObj.activity
      postData.orderField = 6
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = 0
      common.invokeAPI(`${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`, postData, {
        successCallback: function (res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
              }
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
              var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
              var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
              var week = ` 周${'日一二三四五六'.charAt(date.getDay())}`
              proList[i].dataStr = `${common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week} ${common.dateFormat(proList[i].StartTime, 'HH:mm')}`
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = '进行中'
              } else if (status == 2) {
                proList[i].flag = '即将开始'
              } else if (status == 3) {
                proList[i].flag = '已经结束'
              }

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'http://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  }else {
                    proList[i].Avatars[n] = common.formatImgUrl(proList[i].Avatars[n])
                  }
                }
              }
            }
          }
          let pageJson = that.data.pageJson

          const index = pageJson?.findIndex(n => n?.Name === '武汉摩尔城-小程序-首页-活礼惠组件')
          if(index === -1 ){
            return
          }
          that.setData({
            [`pageJson[${index}].activityList`]: proList,
            [`pageJson[${index}].activityUrl`]: `${that.domain}a/custom/${getApp().globalData.mallId}/xtd/activitylist`,
            [`pageJson[${index}].activityAll`]:proList.length < that.data.psObj.activity,
          },() => {
            that.data.initStatus.push(true)
            that.init()
          })

        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    init () {
      if (!this.hlhListAlias || this.data.initStatus.length < this.data.tabCount) return false
      const query = wx.createSelectorQuery()
      query.select('.home-titleout').boundingClientRect()
      query.select('.home-tab2').boundingClientRect()
      query.exec(res => {
        if (res[0]) {
          this.data.fixedtabTitleTop = res[0].height
          this.setData({
            [`${this.hlhListAlias}fixedtabTitleTop`]: res[0].height,
          })
        }

        if (res[1]) {
          this.data.twoHeight = res[1].height + this.data.fixedtabTitleTop + 140
        }
      })
    },
    initscroll (e) {
      if (e.scrollTop > windowHeight && !this.data.isShowBackTop) {
        this.setData({
          isShowBackTop: true,
        })
      } else if (e.scrollTop <= windowHeight && this.data.isShowBackTop) {
        this.setData({
          isShowBackTop: false,
        })
      }
      if (!this.hlhListAlias) return false
      const query = wx.createSelectorQuery()
      query
        .select('.home-tabtitleout')
        .boundingClientRect()
        .select('.home-tabpointexchange')
        .boundingClientRect()
        .select('.home-tabcoupon')
        .boundingClientRect()
        .select('.home-end')
        .boundingClientRect()
        .exec(res => {
          if (res[0]) {
            var rect = res[0]
            // console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;',rect.top, this.data.fixedtabTitleTop ,res[3].top)

            if (rect.top < this.data.fixedtabTitleTop && res[3].top >= 0) {
              if (!this.data.setStatus) {
                this.setData({
                  [`${this.hlhListAlias}isFixedtabTitle`]: true,
                })
                this.data.setStatus = true
              }
            } else if (this.data.setStatus || res[3].top < 0) {
              this.setData({
                [`${this.hlhListAlias}isFixedtabTitle`]: false,
              })
              this.data.setStatus = false
            }
          }

          if (res[0]?.top <= this.data.twoHeight && res[1]?.top > this.data.twoHeight && !this.data.res0) {
            this.data.res0 = true
            this.data.res1 = false
            this.data.res2 = false
            this.setData({
              [`${this.hlhListAlias}tabindex`]: 0,
            })
          }

          if (res[1]?.top <= this.data.twoHeight && res[2]?.top > this.data.twoHeight && !this.data.res1) {
            this.data.res0 = false
            this.data.res1 = true
            this.data.res2 = false
            this.setData({
              [`${this.hlhListAlias}tabindex`]: 1,
            })
          }

          if ( res[2]?.top <= this.data.twoHeight && !this.data.res2) {
            this.data.res0 = false
            this.data.res1 = false
            this.data.res2 = true
            this.setData({
              [`${this.hlhListAlias}tabindex`]: 2,
            })
          }
        })
    },
    tabClickHandle (e) {
      this.tabChangeHandle(e)
      this.tabScrollHandle(e)
    },
    // tab选项单击切换
    tabChangeHandle (e) {
      let { tabindex } = e.currentTarget.dataset
      this.setData({
        [`${this.hlhListAlias}tabindex`]: tabindex,
      })
    },
    // tab选项单击页面滚动
    tabScrollHandle (e) {
      const query = wx.createSelectorQuery()
      query.select(`.home-${e.currentTarget.dataset.id}`).fields({
        rect: true,
      })
      query.selectViewport().scrollOffset()
      query.exec(res => {

        wx.pageScrollTo({
          scrollTop: res[0].top - (this.data.twoHeight - 140) + res[1].scrollTop,
        })
      })
    },
  })
)
