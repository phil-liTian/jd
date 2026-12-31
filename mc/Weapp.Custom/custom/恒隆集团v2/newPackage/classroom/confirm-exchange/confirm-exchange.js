const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const obj = require('../../../extra/utils.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      url: getApp().globalData.domain + 'a/successexchange/' + getApp().globalData.mallId, 
      unitPoints: 0,
      allPonints: 0,
      unitPointsShow: 0,
      allPonintsShow: 0,
      num: 1,
      name: '',
      img: '',
      id: '',
      exchangeUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/pointshop?t=1',
      RedempClause: '',
      showShopIdea:true
    },
    getList() {
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        PageIndex: that.data.PageIndex,
        PageSize: 10,
        RewardUse: 100000002,
        MinPoint:-1,
        MaxPoint:-1
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetRewardList', postData, {
        successCallback(res)   {
          if(res.d){
            //整理数据
            var data = that.handleData(res.d.RewardList)
            that.setData({
              rewardList: data.concat(that.data.rewardList),
              maxIndex: Math.floor(res.d.RecordCount)
            })
          }
        }
      })
    },
    //计算所需积分
    getNum() {
      let unitPoints = this.data.unitPoints,
      num = this.data.num;
      this.setData({
        allPonints: unitPoints * num,
        allPonintsShow: obj.toThousands(unitPoints * num),
      })
    },
    changeNum(e) {
      let status = e.currentTarget.dataset.status
      if(status == 'add'){
        this.data.num++
      }else{
        this.data.num > 1 ? this.data.num-- : 1 
      }
      this.setData({
        num: this.data.num
      }, function() {
        this.getNum()        
      })
      // wx.showToast({
      //   title: '兑换失败',
      //   icon: 'none',
      //   duration: 1000
      // })
    },
    // 立即兑换
    exchange() {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        RewardCode: this.data.id + '',
        RewardQuantity: Number(this.data.num)
      }
      wx.showLoading({
        title: '兑换中',
        mask: true,
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetRewardRedemption', postData, {
        successCallback(res)   {
          wx.hideToast()
          // 进入 successCallback 即代表服务端已扣分成功，必须跳转；
          // 不能用 res.d 判空（部分兑换返回 d 为空，会出现“loading 消失但毫无反应”）
          that.next()
        },
        errorCallback(err) {
          wx.hideToast();
          wx.showToast({
            title: err.e,
            icon: 'none',
            duration: 2000
          })
        }
      })
    },
    //兑换成功
    //积分已由服务端扣除，必须保证「要么跳成功页、要么给可见兜底」；
    //全程不走 common.goRoutePage（其内部 await 隐私校验可能永不 resolve，导致静默卡死）
    next() {
      //只传成功页实际用到的参数，全部 encode，避免条款长文本/特殊字符导致跳转失败
      let name = encodeURIComponent(this.data.name || '')
      let imgUrl = encodeURIComponent(this.data.img || '')
      let points = this.data.allPonints === undefined || this.data.allPonints === null ? '' : this.data.allPonints
      let query = `name=${name}&points=${points}&img=${imgUrl}&id=${this.data.id}&num=${this.data.num}&RewardType=${
        this.data.RewardType || ''
      }`
      this.jumpAfterSuccess(query)
    },
    getTopRoute() {
      let pages = getCurrentPages() || []
      let top = pages[pages.length - 1]
      return (top && top.route) || ''
    },
    jumpAfterSuccess(query) {
      let that = this
      let beforeTop = that.getTopRoute()
      let targetList = `/newPackage/classroom/list-exchange/list-exchange`
      let targetSuccess = `/newPackage/classroom/success-exchange/success-exchange?${query}`
      let step = 0
      let goList = () => {
        wx.navigateTo({
          url: targetList,
          fail() {
            that.showSuccessTip()
          },
        })
      }
      let goSuccess = () => {
        step = 1
        wx.navigateTo({
          url: targetSuccess,
          fail: goList,
        })
      }
      goSuccess()
      //看门狗：navigateTo 被吞掉时，1s 后强制走兑换记录页
      setTimeout(() => {
        if (step === 1 && that.getTopRoute() === beforeTop) {
          goList()
        }
      }, 1000)
    },
    showSuccessTip() {
      wx.showModal({
        title: '兑换成功',
        content: '积分已扣除，可在「兑换记录」中查看订单',
        showCancel: false,
        confirmText: '查看记录',
        success() {
          wx.navigateTo({
            url: '/newPackage/classroom/list-exchange/list-exchange',
          })
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let that = this
      let safeDecode = function(val) {
        if (val === undefined || val === null || val === '') return ''
        try {
          return decodeURIComponent(val)
        } catch (e) {
          return val
        }
      }
      console.log(options)
      this.setData({
        unitPoints: options.points,
        unitPointsShow: obj.toThousands(options.points),
        name: safeDecode(options.name),
        img: safeDecode(options.img),
        id: options.id,
        RedempClause: safeDecode(options.RedempClause),
        RewardType: options.RewardType || ''
      }, function() {
        that.getNum()
      })
      if(
        getApp().globalData.mallId == 10127 ||
        getApp().globalData.mallId == 10126 ||
        getApp().globalData.mallId == 10208 ||
        getApp().globalData.mallId == 10209 ||
        getApp().globalData.mallId == 10086 ||
        getApp().globalData.mallId == 10132 ||
        getApp().globalData.mallId == 10243 ||
        getApp().globalData.mallId == 10205 ||
        getApp().globalData.mallId == 10207 ||
        getApp().globalData.mallId == 10211 ||
        getApp().globalData.mallId == 11053 ||
        getApp().globalData.mallId == 10131 ||
        getApp().globalData.mallId == 11092 ||
        getApp().globalData.mallId == 10206 ||
        getApp().globalData.mallId == 10210 ||
        getApp().globalData.mallId == 10202 ||
        getApp().globalData.mallId == 10204||
        getApp().globalData.mallId == 11407 ||
        getApp().globalData.mallId == 11408)
        {
        this.setData({
          showShopIdea:false
        })
      }
      // this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      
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
