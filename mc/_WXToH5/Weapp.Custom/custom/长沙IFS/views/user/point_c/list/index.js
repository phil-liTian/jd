// views/point/list/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      giftUrl: getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/list', //积分换礼地址
      expireBonus: '',
      totalBonus: '',
      phoneNumber: '',
      bonusHistoryList: [],
      pageIndex: 1,
      pageSize: 10,
      over: false,
      loading: false,
      //是否有数据
      isData: false,
      isScroll: false,

      isfresh1: false, //是否刷新
      isfresh2: false, //是否刷新
      // intervalStarted: false, //倒计时是否开始

      datePickerIsShow: true,
      showTypePicker: true,

      ctimearea: [], //时间选择范围
      datePickerValue: ['2020', '02', '15'],
      curidx: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.checkOBC()
      //时间选择范围
      let ctimearea = this.data.ctimearea
      let currentDate = common.dateFormat(new Date(), 'yyyy年MM月dd日')
      ctimearea[0] = '2020年02月15日'
      ctimearea[1] = currentDate
      this.setData({
        jifen: getApp().globalData.jifen,
        isIphoneX: getApp().globalData.isIphoneX || false,
        ctimearea,
      })
      this.selectComponent('#datepicker').onValue()
    },

    //判断是否开卡
    checkOBC: function() {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetMallCard', requestData, {
        successCallback: function(res) {
          that.getBonusTips()
          that.getBonusHistoryList()
        },
        errorCallback: function(res) {
          var redirect = that.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
          var obcUrl = that.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
          common.goRoutePage(obcUrl, 'redirectTo')
        },
      })
    },

    //获取过期积分
    getBonusTips: function() {
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetUserExpiredBonus', requestData, {
        successCallback: function(res) {
          if (!common.isNullOrEmpty(res.d)) {
            let ebonus = ''
            let etips = ''
            let time = common.dateFormat(res.d.ClearTime, 'yyyy.MM.dd')
            ebonus = common.numSeparateFormat(res.d.Bonus)
            etips = res.d.Bonus > 0 ? `将于${time}零点过期，请及时使用 !` : ''
            that.setData({
              expiredBonus: ebonus,
              expiredTips: etips,
            })
          }
        },
      })
    },

    //刷新积分
    refreshtap(e) {
      const type = e.currentTarget.dataset.type
      this.setData({
        [`isfresh${type}`]: true,
      })
      if (type == 1) {
        this.getBonusHistoryList()
      } else {
        this.getBonusTips()
      }
      setTimeout(() => {
        this.setData({
          [`isfresh${type}`]: false,
        })
      }, 300)
    },
    //获取积分列表
    getBonusHistoryList(a, b) {
      let over = this.data.over
      this.setData({ loading: true })
      let pageIndex = this.data.pageIndex
      let pageSize = this.data.pageSize
      let bonusHistoryList = this.data.bonusHistoryList
      let that = this

      var requestData = {
        MallID: getApp().globalData.mallId,
        PageIndex: pageIndex,
        PageSize: pageSize,
        BonusStartTime: a ? a : '',
        BonusEndTime: b ? b : '',
      }
      common.invokeAPI(api.ApiRootUrl_User + 'Bonus/GetBonusHistoryList', requestData, {
        successCallback: function(res) {
          var result = res.d
          that.setData({
            phoneNumber: result.TelPhone,
            totalBonus: result.TotalBonusStr,
          })
          //刷新总积分时不加载列表数据
          if (that.data.isfresh1) return
          if (result.GetBonusHistoryList.length == 0) {
            that.setData({
              hasNoData: true,
              over: over,
            })
          }
          if (result.GetBonusHistoryList.length < pageSize) {
            over = true
            that.setData({
              over: over,
            })
          }

          let list = that.data.bonusHistoryList
          result.GetBonusHistoryList.map(item => {
            let desc = item.Desc ? item.Desc : item.BonusType
            let TotalAmount = common.isNullOrEmpty(item.TotalAmount) ? '' : encodeURIComponent(item.TotalAmount)
            let PromotionAmount = common.isNullOrEmpty(item.PromotionAmount) ? '' : encodeURIComponent(item.PromotionAmount)
            let ConsumeSkuList = common.isNullOrEmpty(item.ConsumeSkuList) ? '' : JSON.stringify(item.ConsumeSkuList)
            let data =
              'BonusType=' +
              encodeURIComponent(item.BonusType) +
              '&BonusTime=' +
              encodeURIComponent(item.BonusTime) +
              '&Bonus=' +
              encodeURIComponent(item.Bonus) +
              '&Desc=' +
              encodeURIComponent(desc) +
              '&Remark1=' +
              encodeURIComponent(item.Remark1) +
              '&Remark2=' +
              encodeURIComponent(item.Remark2) +
              '&Remark3=' +
              encodeURIComponent(item.Remark3) +
              '&Remark4=' +
              encodeURIComponent(item.Remark4) +
              '&MallName=' +
              encodeURIComponent(item.MallName) +
              '&TotalAmount=' +
              TotalAmount +
              '&PromotionAmount=' +
              PromotionAmount +
              '&ConsumeSkuList=' +
              ConsumeSkuList

            item.url = that.domain + 'a/user/' + getApp().globalData.mallId + '/point/listDetails?' + data
            let bonus = common.numSeparateFormat(Math.abs(item.Bonus))
            item.Bonus = item.Bonus > 0 ? '+' + bonus : '-' + bonus
            list.push(item)
          })
          that.setData({
            bonusHistoryList: list,
            loading: false,
            pageIndex: pageIndex,
          })
        },
        errorCallback: function(res) {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },

    call: function() {
      if (!this.data.phoneNumber) return
      wx.makePhoneCall({
        phoneNumber: this.data.phoneNumber,
      })
    },

    hidePick(e) {
      this.changetype(false)
    },

    //点击筛选按钮出弹框
    changeTime(e) {
      this.changetype(true)
    },

    //选择时间
    changetype(isShow) {
      if (isShow) {
        this.setData({
          showTypePicker: false,
          isShow: isShow,
        })
      } else {
        this.setData({
          showTypePicker: true,
          isShow: isShow,
        })
      }
    },

    //时间选择
    showDatePicker: function(e) {
      const idx = e.currentTarget.dataset.index
      const val = e.currentTarget.dataset.val
      let y = val.slice(0, 4)
      let m = val.slice(5, 7)
      let d = val.slice(8, 10)
      let arr = [y, m, d]

      this.setData({
        datePickerIsShow: true,
        curidx: idx,
        datePickerValue: arr,
        bonusHistoryList: [],
      })
      this.selectComponent('#datepicker').onValue()
    },

    //选择日期后实施更新到日期选择区间tab上
    datePickerOnSureClick: function(e) {
      var time = `${e.detail.value[0]}年${e.detail.value[1]}月${e.detail.value[2]}日`
      let curidx = this.data.curidx
      let ctimearea = this.data.ctimearea
      ctimearea[curidx] = time
      this.setData({
        datePickerValue: time,
        ctimearea,
      })
    },

    //取消时间选择
    cancelfuc() {
      this.changetype(false)
    },

    //确认时间选择
    submitfuc(e) {
      if (this.data.isScroll) {
        return
      }
      let ctimearea = this.data.ctimearea
      let arr = []
      ctimearea.map(item => {
        item = item.match(/\d+/g).join('-')
        arr.push(item)
      })
      arr[0] = arr[0] + ' 00:00:00'
      arr[1] = arr[1] + ' 23:59:59'
      this.setData({
        pageIndex: 1,
        bonusHistoryList: [],
      })

      //接口传入筛选开始结束时间
      this.getBonusHistoryList(arr[0], arr[1])

      setTimeout(() => {
        this.setData({
          showTypePicker: !this.data.showTypePicker,
        })
      }, 500)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      let loading = this.data.loading
      let over = this.data.over
      if (loading || over) {
        return
      }

      let pageIndex = this.data.pageIndex
      pageIndex = pageIndex + 1
      this.setData({
        pageIndex,
      })
      this.getBonusHistoryList()
    },
  }),
)
