// views/activity/detail/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
import { salesCountByDay, salesSessionByDayRange, notifySession, lockSession } from '../../../../extra/apis/iceCreamMuseum/index'
import { getActivityInfo, getActivitySignDetail, getSessionList, changeSignInformation, getOrderRealName } from '../../../../extra/apis/active'
import { getMallExtentionConfig } from '../../../../extra/apis/common'
import moment from '../../components/moment.min'
import IdentityCodeValid from '../../../../extra/extraUtils/IdentityCodeValid'
const weekDayList = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
const dateFormatStr = 'YYYY/MM/DD hh:mm:ss'

function getWeekList (date) {
  const today = moment()
  let start = moment(date).startOf('week')
  let diff = 0
  if (start._d < today._d) {
    diff = today.diff(start, 'days')
    start = today
  }
  const end = moment(date)
    .endOf('week')
    .add(diff, 'day')
  const result = []
  while (start._d <= end._d) {
    result.push({
      day: start.format('M.DD'),
      day2: start.format('M月DD日'),
      week: weekDayList[start.day()],
      dateTime: start.format(dateFormatStr),
    })

    if (start._d < end._d) {
      start = moment(start).add(1, 'day')
    } else {
      return result
    }
  }
  return result
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showConfirm: false,
      showUserEdit: false,
      moreDatePopup: false,
      selectedDate: '',
      userIdOptions: [
        {
          ID: '0',
          Name: '身份证',
          Status: 0,
        },
        {
          ID: '1',
          Name: '其他',
          Status: 0,
        },
      ],
      orderDetail: {},
      userList: [],
      dateList: [],
      notShare: false,
      sessionID: '',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      promotionID: -1,
      activityInfo: {},
      shareData: {},
      beginShare: false,
      isLogin: false,
      changeTimes: 1,
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 1002,
          template: null,
        },
      ],
    },
    getChangeTimes () {
      getMallExtentionConfig({
        ConfigKey: 'Qttgl_IceCream_changeOrderTimes',
      }).then(res => {
        if (res.d) {
          this.data.changeTimes = res.d.ConfigValue || 1
        }
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    getTip () {
      getMallExtentionConfig({
        ConfigKey: 'QTTGL_IceCream_ChangeSessionTip',
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          changeSessionTip: JSON.parse(res.d.ConfigValue || '{}')?.changeTip,
        })
      })
    },
    onLoad: function (options) {
      this.getTip()
      this.getChangeTimes()
      const { domain, mallId } = getApp().globalData
      const homeUrl = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/index`
      this.setData({
        jifen: getApp().globalData.jifen,
        scoreUnitDec: `${getApp().globalData.jifen}+`,
        span_DeductionBonus2Dec: `，若未通过审核，则会返还${getApp().globalData.jifen}`,
        span_DeductionBonusUnitDec: `${getApp().globalData.jifen}+`,
      })
      let promotionID = options.id
      this.setData({
        promotionID: promotionID,
        homeUrl,
      })
      this.setCanShare()
    },
    async salesSessionByDayRange () {
      const res = await salesSessionByDayRange({
        activityID: this.options.id,
        startDay: moment().format('YYYY-MM-DD'),
        endDay: moment()
          .add(5, 'month')
          .endOf('month')
          .format('YYYY-MM-DD'),
      })
      return res.d || []
    },
    initPageData () {
      this.getOrderRealName()
      Promise.all([this.getOrderDetail(), this.getSessionList(), this.getActivityInfo(), this.salesSessionByDayRange()])
        .then(([orderDetail, sessionList, , customSessionList]) => {
          const { SessionStartTime } = orderDetail
          const allDaySessList = []
          sessionList.forEach(n => {
            const dateMoment = moment(n.SessionStartTime)
            const dateTime = `${dateMoment.format('YYYY/MM/DD')} 00:00:00`
            const hasItem = allDaySessList.some(m => m.ShowDate === dateTime)
            if (!hasItem) {
              allDaySessList.push({
                IsShowBG: true,
                IsSignIn: true,
                ShowDate: dateTime,
              })
            }
          })
          allDaySessList?.forEach(n => {
            const date = moment(n.ShowDate).format('YYYY-MM-DD')
            n.IsHasSession = !!customSessionList.find(n => n.day === date)
          })
          const sessionDateMoment = moment(SessionStartTime)

          const dateList = getWeekList(SessionStartTime)
          this.setData({
            dateList,
            selectedInfo: {
              day: sessionDateMoment.format('M.DD'),
              day2: sessionDateMoment.format('M月DD日'),
              week: weekDayList[sessionDateMoment.day()],
            },
            selectedDate: sessionDateMoment.format('M.DD'),
            selectedDateTime: sessionDateMoment.format(dateFormatStr),
            allSessionList: sessionList,
            allDaySessList,
          })
          this.setSessionList()
          this.setDateTimeScroll(SessionStartTime)
        })
        .catch(console.warn)
    },
    setSessionList () {
      const { allSessionList, selectedDateTime, activityInfo } = this.data
      const dateStr = moment(selectedDateTime).format('YYYY/MM/DD')
      const sessionList = allSessionList?.filter(n => n.SessionStartTime.includes(dateStr))
      salesCountByDay({
        activityID: this.options.id,
        day: dateStr,
      }).then(res => {
        if (!res.d) {
          return
        }
        const { d: dateListObj } = res
        const timeList = sessionList.filter(n => {
          const startTime = moment(n.SessionStartTime).format('HH:mm')
          n.sessionTime = startTime
          const store = dateListObj[startTime]
          if (store) {
            return store > activityInfo.SubTitle
          }
          return false
        })
        this.setData({
          timeList,
          selectedTime: timeList[0]?.sessionTime,
          selectedSessionId: timeList[0]?.SessionID,
        })
      })
    },
    /**
     * @describe: 日期点击
     * @user: holmes
     * @date: 2022/8/9
     * @return:
     */
    dateTapHandler (e) {
      const { item } = e.currentTarget.dataset
      const itemMoment = moment(item.dateTime)
      this.setData({
        selectedInfo: item,
        selectedDate: itemMoment.format('M.DD'),
        selectedDateTime: itemMoment.format(dateFormatStr),
      })
      this.setSessionList()
    },
    timeTapHandler (e) {
      const { item } = e.currentTarget.dataset
      this.setData({
        selectedTime: item.sessionTime,
        selectedSessionId: item.SessionID,
      })
    },
    showMoreDate () {
      this.setData({
        moreDatePopup: true,
      })
    },
    async getSessionList () {
      const { id } = this.options
      try {
        const res = await getSessionList({
          ActivityID: id,
          Version: 2,
        })
        return res.d
      } catch (e) {
        console.log(e)
      }
      wx.nextTick(() => {
        this.selectComponent('#canlender').showCalendar()
      })
    },
    /* 获取订单详情 */
    async getOrderDetail () {
      const { id, orderId, SessionID } = this.options
      const res = await getActivitySignDetail({
        PromotionID: id,
        SessionID,
        OrderID: orderId,
      })
      if (res.d) {
        this.setData({
          orderDetail: {
            ...res.d,
            originSessionDateTime: moment(res.d.SessionStartTime).format('YYYY-MM-DD HH:mm'),
          },
        })
      }
      return res.d
    },
    getOrderRealName () {
      const { id, orderId } = this.options
      getOrderRealName({
        ActivityID: id,
        OrderID: orderId,
      }).then(res => {
        if (!res.d) {
          return
        }
        const { RealName: Remark1, IDCard: Remark2 } = res.d
        const list1 = Remark1?.split(';')
        const list2 = Remark2?.split(';')
        const userList = list1?.map((n, i) => ({
          DescName1: '姓名',
          DescName2: '证件号',
          name: n,
          id: list2[i],
        }))
        this.setData({
          userList,
        })
      })
    },
    cancelInput () {},
    closePopupHandler () {
      this.setData({
        showUserEdit: false,
        moreDatePopup: false,
      })
    },
    closePopup () {
      this.setData({
        showUserEdit: false,
        moreDatePopup: false,
      })
    },
    /* 设置是否可以分享 */
    setCanShare () {
      getMallExtentionConfig({
        ConfigKey: 'iceCreamNoShareIds',
      }).then(res => {
        if (!res.d) {
          return
        }
        const { ConfigValue } = res.d
        const id = this.options.id
        const notShare = JSON.parse(ConfigValue)?.some(n => +n === +id)
        if (notShare) {
          this.setData({
            notShare: true,
          })
          wx.hideShareMenu({
            menus: ['shareAppMessage', 'shareTimeline'],
          })
        }
      })
    },
    async getActivityInfo () {
      wx.removeStorageSync('SignInfo')
      var that = this
      const res = await getActivityInfo({
        PromotionID: this.options.id,
        UserToken: common.getAuthToken(),
        Version: 2,
      })
      if (res?.d) {
        var promo = res.d
        const Pact = res.d.Pact.split('\n')
        that.setData({
          Pact,
        })
        that.getShareData(promo)
        promo.Photo = common.formatImgUrl(promo.Photo, 750, 338, 1, 100, '_raw')
        let promotionStartTime = promo.StartTime
        let time = `${common.dateFormat(promo.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(promo.EndTime, 'yyyy.MM.dd')}`
        promo.time = time
        that.setData({
          promotionStartTime: promotionStartTime,
          activityInfo: promo,
          isCanSignUp: true,
        })
        return res.d
      }
    },

    getQueryString: function (parUrl, name) {
      var reg = new RegExp(`(^|&)${name}=([^&]*)(&|$)`, 'i')
      var num = parUrl.indexOf('?')
      parUrl = parUrl.substr(num + 1).match(reg)
      if (parUrl != null) return unescape(parUrl[2])
      return null
    },

    getShareData: function (data) {
      let shareData = this.data.shareData
      if (common.isNullOrEmpty(data.ShareTitle)) {
        shareData.ShareTitle = data.Name
      } else {
        shareData.ShareTitle = data.ShareTitle
      }
      if (common.isNullOrEmpty(data.ShareContent)) {
        shareData.ShareContent = data.SubTitle
      } else {
        shareData.ShareContent = data.ShareContent
      }
      if (common.isNullOrEmpty(data.SharePhoto)) {
        shareData.SharePhoto = data.Photo
      } else {
        shareData.SharePhoto = data.SharePhoto
      }
      shareData.SharePhoto = common.formatImgUrl(shareData.SharePhoto, 200, 200, 3, 100, '_raw')
      this.setData({
        shareData: shareData,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.selectComponent('#canlender').showCalendar()
      const query = wx.createSelectorQuery()
      query
        .select('.flm-footer')
        .boundingClientRect(rect => {
          let height = rect.height
          this.setData({
            botHeight: height * 2,
          })
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.popPay = this.selectComponent('#popPay')
      let isLogin = common.isLogin()
      this.setData({
        isLogin: isLogin,
        activeDate: decodeURIComponent(this.options.date)?.replace(/\//g, '-'),
        isCanSignUp: false, // 详情接口拉取完之后才能点击按钮
      })
      this.initPageData()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    // 点击分享操作
    shareThis: function () {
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
      return {
        title: this.data.shareData.ShareTitle,
        path: shareUrl,
        imageUrl: this.data.shareData.SharePhoto,
      }
    },
    onShareTimeline: function () {
      this.closepal()
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    getCurrentPageUrl () {
      const { id, date } = this.options
      const { domain, mallId } = getApp().globalData
      return `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/detail?id=${id}&RemainingCount=${this.data.RemainingCount}date=${date}`
    },
    getSelectData (e) {
      this.data.calendarSelectedDate = e.detail.date
    },
    /**
     * @describe: 日历选择日期
     * @user: holmes
     * @date: 2022/8/10
     * @return:
     */
    changeTime () {
      const { calendarSelectedDate } = this.data
      const itemMoment = moment(calendarSelectedDate)
      this.setData({
        dateList: getWeekList(calendarSelectedDate),
        selectedDate: itemMoment.format('M.DD'),
        selectedDateTime: itemMoment.format(dateFormatStr),
      })
      this.setSessionList()
      this.closePopupHandler()
      this.setDateTimeScroll(calendarSelectedDate)
    },
    /* 设置日期滚动条 */
    setDateTimeScroll (date) {
      const week = new Date(date).getDay()
      this.setData({
        dateTimeScroll: 80 * week,
      })
    },
    editUser (e) {
      const { index } = e.currentTarget.dataset
      const item = this.data.userList[index]
      const { name: userName, id: userId, userIdType = '', userIdIndex = '' } = item || {}
      this.setData({
        currentUserIndex: index,
        showUserEdit: true,
        userName,
        userId,
        userIdType,
        userIdIndex,
      })
    },
    inputHandler (e) {
      const { type } = e.currentTarget.dataset
      this.setData({
        [type]: e.detail.value,
      })
    },
    bindDropDownChange (e) {
      const { value } = e.detail
      this.setData({
        userIdType: this.data.userIdOptions[value].Name,
        userIdIndex: +value,
      })
    },
    popupConfirm () {
      const { currentUserIndex, userName, userIdType, userId, userIdIndex, userList } = this.data
      const { name, id, userIdType: userIdTypeCurrent } = userList[currentUserIndex]
      if (name === userName && id === userId && userIdType === userIdTypeCurrent) {
        this.setData({
          [`userList[${currentUserIndex}].userIdType`]: userIdType,
          [`userList[${currentUserIndex}].userIdIndex`]: userIdIndex,
        })
        this.closePopupHandler()
        return
      }

      if (!userName) {
        common.showToast('请输入姓名')
        return
      }
      if (!userIdType) {
        common.showToast('请选择证件类型')
        return
      }
      if (!userId) {
        common.showToast('请输入证件号')
        return
      }
      if (userIdType === '身份证') {
        if (!IdentityCodeValid(userId)) {
          common.showToast('请输入正确的身份证号码')
          return
        }
      }
      this.setData({
        [`userList[${currentUserIndex}].name`]: userName,
        [`userList[${currentUserIndex}].id`]: userId,
        [`userList[${currentUserIndex}].userIdType`]: userIdType,
        [`userList[${currentUserIndex}].userIdIndex`]: userIdIndex,
        [`userList[${currentUserIndex}].isChange`]: true,
      })
    },
    async changeInfoHandler () {
      const { id, orderId } = this.options
      const { selectedSessionId, userList, selectedDateTime, selectedTime } = this.data
      const userRes = userList?.reduce(
        (res, item, index) => ({
          realNameValue: `${res.realNameValue}${index === 0 ? '' : ';'}${item.name}`,
          ids: `${res.ids}${index === 0 ? '' : ';'}${item.id}`,
        }),
        {
          ids: '',
          realNameValue: '',
        }
      )
      const selectedDateTimeMoment = moment(selectedDateTime)
      const lockSessionData = await lockSession({
        day: selectedDateTimeMoment.format('YYYY-MM-DD'),
        sessionStart: selectedTime,
        orderID: orderId,
      })
      const fn = lockSessionData?.d
      try {
        await changeSignInformation({
          ActivityID: id,
          OrderID: orderId,
          SessionID: selectedSessionId,
          IDCard: userRes.ids,
          RealName: userRes.realNameValue,
          Quantity: this.data.changeTimes,
        }).then(res => {
          if (!res.e) {
            this.setData({
              showSuccess: true,
            })
            this.notifySession(fn, 1)
          } else {
            this.notifySession(fn, 0)
            common.showToast(res.e)
          }
        })
      } catch (error) {
        this.notifySession(fn, 0)
      }
    },
    back () {
      wx.navigateBack()
    },
    notifySession (fn, notifyType) {
      const { orderId } = this.options
      notifySession({
        orderID: orderId,
        fn: fn,
        notifyType: notifyType,
      })
    },
    hideConfirm () {
      this.setData({
        showConfirm: false,
      })
    },
    showConfirmHandler () {
      this.setData({
        showConfirm: true,
      })
    },
  })
)
