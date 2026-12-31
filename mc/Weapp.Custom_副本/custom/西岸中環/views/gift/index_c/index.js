// views/activity/list/index.js
import getIcon from '../../../extra/extraUtils/iconManager'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    giftAPIDomain: api.ApiRootUrl_Gift, // api域名
    giftWebDomain: `${getApp().globalData.domain}a/gift/`, // web域名
    jifen: getApp().globalData.jifen,
    recordHref: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/record`,
    pointListHref: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,
    tabData: [{
      title: `${getApp().globalData.jifen}换礼`,
      select: true,
      url: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`,
    }, {
      title: '活动',
      select: false,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1`,
    }],
    showPop: false,
    giftList: [],
    cateList: [],
    sortList: [
      {
        title: '默认排序',
        type: 0,
        select: true,
      },
      {
        title: '我可兑换',
        type: 1,
        select: false,
      },
      {
        title: '积分从高到低',
        type: 2,
        select: false,
      },
      {
        title: '积分从低到高',
        type: 3,
        select: false,
      },
    ],
    rangeList: [
      {
        title: '全部积分',
        type: 0,
        select: true,
      },
      {
        title: '1-100',
        type: 1,
        select: false,
      },
      {
        title: '101-1000',
        type: 2,
        select: false,
      },
      {
        title: '1001-3000',
        type: 3,
        select: false,
      },
      {
        title: '3001-20000',
        type: 4,
        select: false,
      },
      {
        title: '20000以上',
        type: 5,
        select: false,
      },
    ],
    pageIndex: 0, // 正常页数
    pageSize: 10, // 数量
    loadText: '', // 加载提醒文案
    hasLoadingText: true, // 显示加载提示文案
    hasNoDataText: false, // 显示无数据文案
    isOver: false, // 是否结束加载数据（正常）
    categoryID: '',
    bonusSort: '',
    canExchange: 0,
    from: 0,
    to: 0,
    levelIcon: '',
  },

  getMallCard2: function () {
    let self = this
    wx.showLoading({
      title: '',
    })
    common.invokeAPI(`${getApp().globalData.domain}/api/custom/Common/GetUserAndMallCard`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        wx.hideLoading()
        self.setData({
          isNotMember: false,
        })
        var data = res.d
        var cardnoArr = res.d.CardNo.split('')
        var cardnoformat = ''
        for (var i = 0; i < cardnoArr.length; i++) {
          if ((i + 1) % 4 != 0) {
            cardnoformat += cardnoArr[i]
          } else {
            cardnoformat += (`${cardnoArr[i]} `)
          }
        }
        data.cardnoformat = cardnoformat
        var img
        if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
          img = common.formatImgUrl(res.d.CardPhoto, 710, 420)
        } else {
          img = `${self.domain_res}mobile/css/1.0.0/images/card.png`
        }
        if (data.Avatar) {
          data.Avatar = common.formatImgUrl(data.Avatar, 80, 80, 1, 80, '_raw')
        }
        data.img = img
        self.setData({
          mallCardData: data,
        })
        getIcon(String(data.CardLevel), '卡级图标').then(iconItem => {
          self.setData({
            levelIcon: iconItem?.icon ? common.formatImgUrl(iconItem.icon, 36, 22, 4, 100, '_raw') : '',
          })
        })

      },
      errorCallback: function (res) {
        wx.hideLoading()
        // 如果没有会员卡的话，就跳转到开卡页面
        if (res.m == 403) {
          self.gotoOBC()
        } else {
          common.showToast(common.errMsg(res.e))
          // ui_ctrl.showError(errMsg(res.e));
        }
      },
    })
  },

  basicInit: function () {
    let _this = this
    let postData = {
      mid: getApp().globalData.mallId,
    }
    // 获取分类
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetGiftCategoryList`, postData, {
      successCallback: function (res) {
        let cateDatas = []
        let result = res.d
        for (let i = 0; i < result.length; i++) {
          cateDatas.push({
            ID: result[i].ID,
            Name: result[i].n,
            select: i == 0 ? true : false,
          })
        }
        _this.setData({
          cateList: cateDatas,
        })
        _this.getData()
      },
      errorCallback: function (res) { },
    }, 1)
  },

  // 获取banner图
  getbanner () {
    var postData = {
      MallID: getApp().globalData.mallId,
      templateName: 'banner图',
    }
    let that = this
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: function (res) {
        if (res?.d?.data?.length) {
          const result = res.d.data

          // banner
          let list = result.filter((item) => {
            return item.moduleId == 'module2'
          })
          let bannerdata = {}
          bannerdata.pic = common.formatImgUrl(list[0].elementList[0].property.module2ele0.value, 750, 414, 0, 100, '_raw')
          bannerdata.tit = list[0].elementList[0].property.module2ele1.value
          bannerdata.stit = list[0].elementList[0].property.module2ele2.value
          bannerdata.url = list[0].elementList[0].linkConfig?.url

          that.setData({
            bannerdata,
          })
        } else {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res?.d?.msg || '为配置模板，请联系开发人员',
          })
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res?.d?.msg || '为配置模板，请联系开发人员',
        })
      },
    })
  },
  // 查询会员信息
  getMallCard: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    // 获取分类
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        let userInfo = res.d
        userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 80, 80, 1, 100, '_raw')
        switch (userInfo.CardTitle) {
        case 'ONE HUB':
          userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/74q28111-c62e-4d66-bf7b-988304439167.png'
          break
        case 'T1':
          userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/7cq98a95-8d02-471a-ab9d-d10d2781eccb.png'
          break
        case 'T2':
          userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/77qe8bfa-1b9f-4881-acc4-6b50b917edbb.png'
          break
        case 'T3':
          userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/7eqe87d4-eaf8-489a-9988-2ceb013f1d3c.png'
          break
        case 'T4':
          userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/7fq2842d-621d-4300-87f2-0e3aaf5897a2.png'
          break
        case 'T5':
          userInfo.cardImg = 'https://i1.mallcoo.cn/sp_mall/76qb8155-e26c-4fe6-b641-fb35ae4920c5.png'
          break
        }
        _this.setData({
          userInfo,
        })
      },
      errorCallback: function (res) {

      },
    }, 1)
  },
  /**
   * 获取列表数据
   */
  getData: function () {
    let that = this
    let isOver = this.data.isOver
    if (isOver) {
      return
    } // //有效期数据加载完
    let pageIndex = this.data.pageIndex
    pageIndex++
    this.setData({
      loading: true,
      pageIndex: pageIndex,
      hasNoDataText: false,
      hasLoadingText: true,
      loadText: '正在加载中...',
    })
    let postData = {
      mid: getApp().globalData.mallId,
      pi: this.data.pageIndex,
      ps: this.data.pageSize,
      cid: this.data.categoryID,
      bs: this.data.bonusSort,
      ce: this.data.canExchange,
    }
    if (that.data.from > 0 && that.data.to > 0) {
      postData.MinBonus = this.data.from
      postData.MaxBonus = this.data.to
    }

    common.invokeAPI(`${this.data.giftAPIDomain}giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        let result = res.d
        if ((!result || result.length == 0) && that.data.pageIndex == 1) {
          that.setData({
            hasNoDataText: true,
            hasLoadingText: false,
          })
          return
        }
        let giftList = that.data.giftList
        if (result && result.length > 0) {
          result.forEach(element => {
            element.imgUrl = element.iht ? common.formatImgUrl(element.tn, 325, 325, 1) : common.formatImgUrl(element.p, 325, 325, 1)
            element.integral = element.IsVipPrice ? element.DiscountBonus : element.b
            element.payMoney = element.IsVipPrice ? element.DiscountPayMoney : element.PayMoney
            element.startTime = new Date(element.ExchangeStartTime.replace(/-/g, '/')).getTime()
            element.endTime = new Date(element.ExchangeEndTime.replace(/-/g, '/')).getTime()
            element.dateNow = new Date(element.CurrentTime.replace(/-/g, '/')).getTime()
            let after7day = new Date(element.CurrentTime.replace(/-/g, '/'))
            after7day.setDate(after7day.getDate() + 7)
            element.href = `${that.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${element.id}`
            if (element.dateNow < element.startTime) {
              element.states = '将开始'
              element.statesCss = 'blue'
            }
            if (element.dateNow >= element.startTime && element.dateNow < element.endTime && after7day.getTime() < element.endTime) {
              element.states = '进行中'
              element.statesCss = 'green'
            }
            if (element.dateNow >= element.startTime && element.dateNow < element.endTime && after7day.getTime() >= element.endTime) {
              element.states = '将到期'
              element.statesCss = 'yellow'
            }
            if (element.dateNow >= element.endTime) {
              element.states = '已结束'
              element.statesCss = 'grey'
            }
          })
          giftList = giftList.concat(result)
        }
        if (result.length < that.data.pageSize) {
          that.setData({
            isOver: true,
            hasNoDataText: false,
            hasLoadingText: true,
            loadText: '以上为全部',
          })

        }
        // if (that.data.from > 0 && that.data.to > 0) {
        //   giftList = giftList.filter(ele => ele.integral >= that.data.from && ele.integral <= that.data.to)
        // }
        that.setData({
          loading: false,
          giftList,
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


  /**
   * 页面上拉触底事件的处理函数
   */
  loadMore: function () {
    let loading = this.data.loading
    if (!loading) {
      this.getData()
    }
  },


  gotoPage: function (e) {
    if (e.currentTarget.dataset.url) {
      common.goRoutePage(e.currentTarget.dataset.url)
    }
  },

  sortPopShow () {
    this.setData({
      showPop: !this.data.showPop,
    })
  },

  cateTap (e) {
    let categoryID = e.currentTarget.dataset.id
    let cateList = this.data.cateList
    cateList.forEach(ele => {
      ele.select = ele.ID == categoryID
    })
    this.setData({
      cateList,
      categoryID,
    })
  },
  sortTap (e) {
    let type = e.currentTarget.dataset.type
    let sortList = this.data.sortList
    let bonusSort = this.data.bonusSort
    let canExchange = this.data.canExchange
    switch (type) {
    case 0:
      sortList.forEach(ele => {
        ele.select = ele.type == 0
      })
      canExchange = 0
      bonusSort = ''
      break
    case 1:
      sortList[0].select = false
      sortList[1].select = true
      canExchange = 1
      break
    case 2:
      sortList[0].select = false
      sortList[2].select = true
      sortList[3].select = false
      bonusSort = '1'
      break
    case 3:
      sortList[0].select = false
      sortList[2].select = false
      sortList[3].select = true
      bonusSort = '0'
      break
    }
    this.setData({
      sortList,
      canExchange,
      bonusSort,
    })
  },
  rangeTap (e) {
    let type = e.currentTarget.dataset.type
    let rangeList = this.data.rangeList
    let from = this.data.from
    let to = this.data.to
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', type, from, to)
    switch (type) {
    case 0:
      from = 0
      to = 0
      break
    case 1:
      from = 1
      to = 100
      break
    case 2:
      from = 101
      to = 1000
      break
    case 3:
      from = 1001
      to = 3000
      break
    case 4:
      from = 3001
      to = 20000
      break
    case 5:
      from = 20000
      to = 99999999
      break
    }
    rangeList.forEach(ele => {
      ele.select = ele.type == type
    })
    this.setData({
      rangeList,
      from,
      to,
    })
  },
  closePop: function () {
    this.setData({
      showPop: false,
    })
  },
  reset () {
    let sortList = this.data.sortList
    let cateList = this.data.cateList
    let rangeList = this.data.rangeList
    cateList.forEach((ele, index) => {
      ele.select = index == 0
    })
    sortList.forEach(ele => {
      ele.select = ele.type == 0
    })
    rangeList.forEach(ele => {
      ele.select = ele.type == 0
    })
    this.setData({
      categoryID: '',
      canExchange: 0,
      bonusSort: '',
      from: 0,
      to: 0,
      cateList,
      sortList,
      rangeList,
    })
    this.search()
  },
  search () {
    this.setData({
      showPop: false,
      giftList: [],
      pageIndex: 0, // 正常页数
      pageSize: 10, // 数量
      loadText: '', // 加载提醒文案
      hasLoadingText: true, // 显示加载提示文案
      hasNoDataText: false, // 显示无数据文案
      isOver: false, // 是否结束加载数据（正常）
    })
    this.getData()
  },


  /**
* 用户点击右上角分享
*/
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : `${getApp().globalData.jifen}换礼`
    let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
    return {
      title: title,
      path: shareUrl,
      imageUrl: photo,
    }
  },
  onShareTimeline: function () {
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : `${getApp().globalData.jifen}换礼`
    return {
      title: title,
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight - 88,
        })
      },
    })
    this.getShareContent()
    this.basicInit()
    this.getMallCard()
    this.getMallCard2()
    this.getbanner()
  },
  getShareContent: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    // 获取推荐图
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetShareContent`, postData, {
      successCallback: function (res) {
        let result = res.d
        if (result.Photo) {
          result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1)
        }
        _this.setData({
          shareData: result,
        })
      },
      errorCallback: function (res) { },
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getMallCard()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

}))
