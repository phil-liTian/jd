// views/activity/record/result.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const {getUserTypeById} = require('../apis/hire')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      userType: '',
      durationMonth: 1,
      price: '',
      monthNum: 1,
      totalMoney: 0,
      carNumOne: '',
      carNumTwo: '',
      effectTime: '',
      invalidTime: '',
      callbackUrl: '',
      isShowPay: false,
      cnName: '',
      unit: -1,
      btnDisabled: false,
      btnLoading: false,
      toll: true,
      showBottom: false,
      iscontinue: false,
      canupOne: true,
      canupTwo: true,
      isWhite:false,
      bottomHeight:0,
      plateKeyData: {},
      dfPlateOne: '',
      dfPlateTwo: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const {userType ,plateList:plateListStr,hasWaitOrEffect} = options
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', options)
      if (userType) {
        this.setData({
          userType: +userType,
        })
      }
      if (plateListStr) {
        const plateList = JSON.parse(plateListStr)
        this.setData({
          carNumOne: plateList[0] || '',
          originOne: plateList[0] || '',
          hasWaitOrEffect: hasWaitOrEffect === 'true' || hasWaitOrEffect === '1',
        })
        if (plateList.length > 1) {
          this.setData({
            carNumTwo: plateList[1],
          })
        }
      }

      if (options.invalidMonthTime) {
        if (this.data.carNumOne) {
          this.setData({
            canupOne: false,
          })
        }

        if (this.data.carNumTwo) {
          this.setData({
            canupTwo: false,
          })
        }
      }
      this.getDetail()
    },
    choosePlate (e) {
      if(this.data.hasWaitOrEffect){
        return
      }

      const {name} = e.currentTarget.dataset
      if(!this.data[`canup${name}`]) {
        return
      }
      const dfPlate = this.data[`carNum${name}`] || ''
      this.setData({
        [`dfPlate${name}`]: dfPlate || '',
      })
      const plateKeyComponent =  this.selectComponent(`#plateKeyComponent${name}`)
      const length = this.data[`carNum${name}`]?.length
      plateKeyComponent.data.itemIndex = Math.min(length, 7)
      plateKeyComponent.flexItemTap()
    },
    selectPlate (e) {
      const {currentTarget: {dataset: {name}}, detail: {plateNo} } = e
      this.setData({
        [`carNum${name}`] : plateNo,
      })
    },
    getDetail () {
      getUserTypeById({
        id: this.options.id,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const timeFormat = 'yyyy.MM.dd'
        const {effective,unit, expiration,integerVal, end,begin,...rest} = res.d.data || {}
        this.setData({
          unit: unit,
          durationMonth: integerVal,
          price: rest.price,
          totalMoney: rest.price,
          detail:{
            ...rest,
            unit,
            integerVal,
            effective: common.dateFormat(effective, timeFormat),
            expiration: common.dateFormat(expiration, timeFormat),
          },
          effectTime: begin ?  `${common.dateFormat(begin || '',timeFormat)} 00:00:00` : '',
          invalidTime: end ? `${common.dateFormat(end || '',timeFormat)} 23:59:59` : '',
        })
        this.initTime()
        this._calculateMoney()
      })

    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent('#popPay')
      let query = wx.createSelectorQuery()
      query.select('.botFixed').boundingClientRect(rect=>{
        let height = rect.height
        this.setData({
          bottomHeight:height,
        })
      }).exec()
    },
    formatTime (time) {
      const Dates = new Date(time)
      const year = Dates.getFullYear()
      const month = Dates.getMonth() + 1 < 10 ? `0${Dates.getMonth() + 1}` : Dates.getMonth() + 1
      const day = Dates.getDate() < 10 ? `0${Dates.getDate()}` : Dates.getDate()
      return `${year}-${month}-${day}`
    },
    initTime () {
      let curDat = common.dateFormat(new Date(), 'yyyy-MM-dd 00:00:00').replace(/-/g, '.')
      const {monthNum, unit} = this.data
      let effectTime = curDat
      const {invalidMonthTime} = this.options
      if (invalidMonthTime && invalidMonthTime !== '') {
        // 续租带过来的失效时间
        curDat = this.formatTime(this.options.invalidMonthTime.replace(/\./g, '/'))
        effectTime = `${this._calTime(this.options.invalidMonthTime, 2).replace(/-/g, '.')} ` + '00:00:00'
      }
      if(unit === 2) {
        return
      }
      let invalidTime = ''

      if(unit === 0) {
        invalidTime = this._calTime(effectTime, monthNum).replace(/-/g, '.')
      }else if(unit === 1){
        invalidTime = this._calMonthdate(effectTime, monthNum).replace(/-/g, '.')
      }else if(unit === 3){
        invalidTime = this._calMonthdate(effectTime, this.data.detail.integerVal).replace(/-/g, '.')
      }
      this.setData({
        effectTime,
        invalidTime: `${invalidTime} 23:59:59`,
      })
    },
    bindOne (e) {
      this.setData({
        carNumOne: e.detail.value,
      })
    },
    bindTwo (e) {
      this.setData({
        carNumTwo: e.detail.value,
      })
    },
    showPlate (e) {
      this.setData({
        showBottom: true,
      })
      wx.pageScrollTo({ scrollTop: 258 })
    },
    hideEvent () {
      this.setData({
        showBottom: false,
      })
    },

    _reduce () {
      let monthNum = this.data.monthNum
      if (monthNum === 1) {
        return
      }
      monthNum--
      this.setData({
        monthNum,
      })
      this.calcTimeAndPrice()
    },
    calcTimeAndPrice () {
      const { unit,effectTime, monthNum} = this.data
      if (unit === 0) {  // 天
        this._getdayInvilidTime(effectTime, monthNum)
      } else if (unit === 1) {  // 月
        this._getdayInvilidTime(effectTime, 30*monthNum)
      } else { // 月
        this._getdayInvilidTime(effectTime, 30*monthNum)
      }
      this._calculateMoney()
      
    },
    _add () {
      let {  unit,durationMonth,monthNum,effectTime } = this.data

      if (monthNum >= durationMonth) {
        common.showToast(`最长可购买${durationMonth}${unit === 0 ? '天' : '个月'}`)
        return
      }
      monthNum++

      this.setData({
        monthNum,
      })
      this.calcTimeAndPrice()
    },
    _getdayInvilidTime (time, d) {
      const end = `${this._calTime(time, d).replace(/-/g, '.')} ` + '23:59:59'
      this.setData({
        invalidTime: end,
      })
    },
    _getMonthInvilidTime (time, d) {
      const end =`${this._calMonthdate(time, d).replace(/-/g, '.')} ` + '23:59:59'
      this.setData({
        invalidTime: end,
      })
    },
    _calculateMoney () {
      const price = this.data.price
      const monthNum = this.data.monthNum
      const totalMoney = price * monthNum
      this.setData({
        totalMoney: totalMoney.toFixed(2),
      })
    },

    // 加减天数
    _calTime (now, d) {
      d = d > 0 ? d - 1: d+1
      const news = new Date(now.replace(/\./g, '/'))
      const endTime = news.setDate(news.getDate() + d)
      return common.dateFormat(new Date(endTime), 'yyyy-MM-dd')
    },
    // 加减月数
    _calMonthdate (now, d) {
      return this._calTime(now, d * 30)
    },

    closepayToast () {
      this.setData({
        isShowPay: false,
        btnLoading: false,
        btnDisabled: false,
      })
    },

    _buyCard () {
      if(this.data.hasWaitOrEffect && !this.data.originOne) {
        common.showToast('请返回月租车首页绑定车牌后再购买')
        return
      }
      this.setData({
        btnDisabled: true,
        btnLoading: true,
      })
      const callbackUrl = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/buyResult/?id=`
      const params = {
        MallID: getApp().globalData.mallId,
        carNumOne: this.data.carNumOne,
        carNumTwo: this.data.carNumTwo,
        duration: this.data.monthNum,
        effectTime: this.data.effectTime,
        invalidTime: this.data.invalidTime,
        totalAmount: this.data.totalMoney,
        callbackUrl,
      }

      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/CreateOrder`, params, {
        successCallback: res => {
          if (res.d.data) {
            if (this.data.totalMoney <= 0) {
              const callbackUrl = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/buyResult/?id=${res.d.data.orderID}`
              common.goRoutePage(callbackUrl, 'redirectTo')
              return
            }
            this.popPay.accquireOrderInfo(res.d.data.payOrderID)
            this.setData({
              isShowPay: true,
            })
          } else {
            this.setData({
              btnDisabled: false,
              btnLoading: false,
            })
            common.showToast(res.d.msg)
          }
        },
        errorCallback: err => {
          this.setData({
            btnDisabled: false,
            btnLoading: false,
          })
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

  })
)
