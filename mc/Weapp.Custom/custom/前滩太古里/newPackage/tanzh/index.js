//logs.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
let isClick = false
Page(
  master.build({
    data: {
      backgroundValue: 'transparent',
      showModal: false,
      showTags: false,
      loading: true,
      pointNum: '',
      initNum: '',
      level: 0,
      count: '',
      integral: 0,
      carbonNeutral: 0,
      begin: '',
      endTime: '',
      rules: [],
      bonus: '',
      carbonNum: '',
      fenmu: '',
      headDiagram: [],
      autoWidth: 170,
      isDonation: false,
    },
    onShareAppMessage() {
      return {
        title: '捐赠优活值 支持碳中和',
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/711bsddb-0b4a-4def-9aec-baf4e9e830f6.jpg',
        path: common.getShareUrl(getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/tanzh/index'),
      }
    },
    onShow() {
      isClick = false
      this._getDomationRecord()
      this._getCarbonConfig()
      this._getUserInfo()
    },
    onLoad: function() {},
    _getDomationRecord() {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/Carbon/IsDonation`, postData, {
        successCallback: res => {
          console.log('捐赠记录', res)
          this.setData({
            isDonation: res.d,
          })
        },
      })
    },
    bindPoint(e) {
      const value = Number(e.detail.value)
      if (value >= 9007199254740992) {
        common.showToast('输入数值过大,请重新输入')
        this.setData({
          pointNum: 9007199254740992,
        })
        return
      }
      const valueStr = e.detail.value
      console.log(valueStr.length)
      const defaultWidth = this.data.autoWidth
      const num1 = valueStr.length - this.data.pointNum.toString().length
      console.log('num1', num1)
      if (num1 == 1) {
        const autoWidth = this.data.autoWidth + 40
        this.setData({
          autoWidth,
        })
      } else if (valueStr.length > 4 && num1 == -1) {
        this.setData({
          autoWidth: this.data.autoWidth - 40,
        })
      } else if (valueStr.length <= 4 && valueStr.length > 0 && num1 == -1) {
        this.setData({
          autoWidth: this.data.autoWidth - 40,
        })
      }
      this.setData(
        {
          pointNum: value,
        },
        () => {
          console.log(11)
          this.caluateCar(value)
        },
      )
    },
    reduceNum() {
      const level = this.data.level
      const initNum = this.data.initNum
      const pointNum = this.data.pointNum
      if (pointNum <= 0) {
        return
      }
      this.setData({
        pointNum: this.data.pointNum - level,
      })
      this.caluateCar(this.data.pointNum)
    },
    addNum() {
      const level = Number(this.data.level)
      const pointNum = Number(this.data.pointNum)
      this.setData(
        {
          pointNum: Number(pointNum + level),
        },
        () => {
          this.caluateCar(this.data.pointNum)
        },
      )
    },
    caluateCar(pointNum) {
      const carbonNum = pointNum / this.data.fenmu
      this.setData({
        carbonNum,
      })
    },
    showDesc() {
      this.setData({
        showModal: true,
      })
    },
    closeModal() {
      this.setData({
        showModal: false,
      })
    },
    stopPageScroll() {
      return
    },
    numFormat(num) {
      num = num.toString().split('.')
      let arr = num[0].split('').reverse()
      let res = []
      for (var i = 0; i < arr.length; i++) {
        if (i % 3 == 0 && i != 0) {
          res.push(',')
        }
        res.push(arr[i])
      }
      res.reverse()
      if (num[1]) {
        res = res.join('').concat('.' + num[1])
      } else {
        res = res.join('')
      }
      console.log(res)
      return res
    },
    _getUserInfo() {
      const postData = {
        mallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
        successCallback: res => {
          const bonus = this.numFormat(res.d.Bonus)
          console.log('bonus', bonus)
          this.setData({
            bonus,
          })
        },
      })
    },
    formatTwo(val) {
      if (val < 10) {
        val = '0' + val
      }
      return val
    },
    formatTime(time) {
      const Dates = new Date(time)
      const year = Dates.getFullYear()
      const month = Dates.getMonth() + 1 < 10 ? '0' + (Dates.getMonth() + 1) : Dates.getMonth() + 1
      const day = Dates.getDate() < 10 ? '0' + Dates.getDate() : Dates.getDate()

      return year + '-' + month + '-' + day
    },
    _getCarbonConfig() {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/Carbon/GetCarbonConfig`, postData, {
        successCallback: res => {
          console.log('配置', res)
          const initPoint = res.d.initPoint
          const level = res.d.addNum
          const count = res.d.count
          const integral = res.d.integral
          const carbonNeutral = res.d.carbonNeutral
          const begin = this.formatTime(res.d.begin.replace(/\-/g, '/'))
          const endTime = this.formatTime(res.d.endTime.replace(/\-/g, '/'))

          const rules = res.d.explain.split('\n')
          const fenmu = integral / carbonNeutral
          const carbonNum = initPoint / fenmu
          console.log('rules', rules)
          console.log('initPoint', initPoint.toString().length)
          const initLength = initPoint.toString().length * 40 + 48
          this.setData({
            autoWidth: initLength,
          })
          const headDiagram = res.d.headDiagram.map(element => {
            element = common.formatImgUrl(element, 750, 810, 1, 100, 'png') //头图
            return element
          })
          this.setData({
            headDiagram,
            carbonNum,
            fenmu,
            pointNum: initPoint,
            initNum: initPoint,
            level,
            count,
            integral,
            carbonNeutral,
            begin,
            endTime,
            rules,
          })
        },
      })
    },
    gotoPage() {
      const isDonation = this.data.isDonation
      if (!isDonation) {
        common.showToast('还未捐赠，请先参与捐赠活动')
        return
      }
      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)
      const url = `https://www-garbage-lvdoya-com.mallcoo.co/static/taikoo/taikoo-certificate.html?mobile=${cookieMobile}`
      console.log(url)
      common.goRoutePage(url)
    },
    givePoint() {
      const bonus = this.data.bonus
      const points = this.data.pointNum
      console.log('isClick', isClick)
      if (isClick) {
        return
      }

      if (points > bonus) {
        common.showToast('积分值不足')
        return
      }
      if (points <= 0) {
        common.showToast('捐赠优活值需大于0')
        return
      }
      isClick = true

      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        userId: common.getUid(),
        points: this.data.pointNum,
      }
      wx.showLoading({
        title: '捐赠中',
        mask: true,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/Carbon/Donation`, postData, {
        successCallback: res => {
          console.log('捐赠', res)
          wx.showToast({
            title: '捐赠成功',
            success: () => {
              wx.hideLoading()
              setTimeout(() => {
                const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/domationSuccess/index`
                common.goRoutePage(url)
              }, 1000)
            },
          })
        },
        errorCallback: error => {
          console.log('error', error)
          isClick = false

          common.showToast(error.e)
        },
      })
    },
    hideTagWrap() {
      this.setData({
        showTags: false,
      })
    },
    subData() {},
  }),
)
