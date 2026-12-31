const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const thousandSeparator = require('../../extra/common.js')
Page(
  master.build({
    data: {
      activeIndex: 0,
      beginTime: '',
      endTime: '',
      rightsUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/myRights`,
      showList: true,
      groupamt: 0,
      startTime: '',
      endingTime: '',
      pageModel: {
        pageIndex: 1,
        pageSize: 20,
      },
      regbranchcode: '',
      showPopup: false,
      saleInfoList: [],
      branchList: [],
      totalcount: 0,
      pickEndTime: '',
      pickStartTime: '',
      tabs: [
        {
          name: '一年内',
          type: 'year',
        },
        // {
        //   name: '三个月内',
        //   type: 'month',
        // },
        {
          name: '自定义',
          type: 'custom',
        },
      ],
    },
    onLoad() {
      const beginTime = this.getBeforeDate(365, new Date())
      const endTime = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
      const pickStartTime = this.getafterDate(12, false)
      const pickEndTime = common.dateFormat(new Date(), 'yyyy-MM-dd')
      this.setData({
        endTime,
        beginTime,
        pickStartTime,
        pickEndTime,
      })
      this._getgroupDetail()
      this._getconsumeDetail()
      // this._getgroupCOnsume()
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    loadMore() {
      const { pageModel, totalcount, saleInfoList } = this.data
      if (saleInfoList.length < totalcount) {
        pageModel.pageIndex++
        this.setData({
          pageModel,
        })
        this._getconsumeDetail()
      } else {
        return
      }
    },
    bindstartTimeChange(e) {
      const value = e.detail.value
      this.setData({
        startTime: value,
      })
    },
    bindendTimeChange(e) {
      const value = e.detail.value
      this.setData({
        endingTime: value,
      })
    },
    hidePopup() {
      this.setData({
        showPopup: false,
      })
    },
    confirmTime() {
      const { startTime, endingTime } = this.data
      if (!startTime) {
        common.showToast('请选择开始时间')
        return
      }
      if (!endingTime) {
        common.showToast('请选择结束时间')
        return
      }
      this.setData({
        showPopup: false,
        beginTime: this.data.startTime + ' ' + '00:00:00',
        endTime: this.data.endingTime + ' ' + '23:59:59',
      })
      this._getconsumeDetail()
    },
    _getgroupDetail() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/WuShang/groupamt`, params, {
        successCallback: res => {
          console.log('集团消费', res)
          const groupamt = thousandSeparator.thousandSeparator(JSON.parse(res.d.data).groupamt)
          const regbranchcode = JSON.parse(res.d.data)?.regbranchcode
          this.setData({
            regbranchcode,
            groupamt,
          })
        },
      })
    },
    sameValueConcat(data) {
      let dataInfo = {}
      data.forEach((item, index) => {
        let { branchname } = item
        if (!dataInfo[branchname]) {
          dataInfo[branchname] = {
            branchname,
            branchcode: item.branchcode,
            children: [],
          }
        }
        dataInfo[branchname].children.push(item)
      })
      let list = Object.values(dataInfo)
      return list
    },
    exchangeStyle() {
      this.setData({
        showList: !this.data.showList,
      })
    },
    _getgroupCOnsume() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/WuShang/getMemBranchList`, params, {
        successCallback: res => {
          console.log('会员消费', res)
          const branchList = res.d.data.branchList
          this.setData({
            branchList,
          })
        },
      })
    },
    fromatTime(time) {
      const formatedDate = `${time.substring(0, 4)}.${time.substring(4, 6)}.${time.substring(6, 8)} ${time.substring(8, 10)}:${time.substring(
        10,
        12,
      )}:${time.substring(12, 14)}`
      return formatedDate
    },
    _getconsumeDetail() {
      const params = {
        MallID: getApp().globalData.mallId,
        begin: this.data.beginTime,
        end: this.data.endTime,
        pageModel: this.data.pageModel,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(`${this.domain}api/customv3/WuShang/getSaleInfo`, params, {
        successCallback: res => {
          console.log('消费明细', res)
          const saleInfoList = this.data.saleInfoList
          const list = res.d.data.saleInfoList
          const saleInfoLists = [...saleInfoList, ...list]
          for (const item of saleInfoLists) {
            for (const ele of item.itemList) {
              ele.billdate = this.fromatTime(ele.billdate)
            }
          }
          const totalcount = res.d.data.totalcount
          this.setData({
            saleInfoList: saleInfoLists,
            totalcount,
          })
          wx.hideLoading()
        },
        errorCallback: () => {
          wx.hideLoading()
        },
      })
    },
    getBeforeDate(n, bcsj) {
      var d = bcsj
      var year = d.getFullYear()
      var mon = d.getMonth() + 1
      var day = d.getDate()
      if (day <= n) {
        if (mon > 1) {
          mon = mon - 1
        } else {
          year = year - 1
          mon = 12
        }
      }
      d.setDate(d.getDate() - n)
      year = d.getFullYear()
      mon = d.getMonth() + 1
      day = d.getDate()

      let s = year + '-' + (mon < 10 ? '0' + mon : mon) + '-' + (day < 10 ? '0' + day : day) + ' ' + '00:00:00'
      return s
    },
    getafterDate(n, showTime = true) {
      let date = new Date()
      let mon = date.getMonth() + 1
      let year = date.getFullYear()
      let days = date.getDate()
      date.setMonth(date.getMonth() - n)
      year = date.getFullYear()
      mon = date.getMonth() + 1 > 10 ? date.getMonth() + 1 : '0' + (date.getMonth() + 1)
      days = date.getDate() > 10 ? date.getDate() : '0' + date.getDate()
      if (!showTime) {
        return year + '-' + mon + '-' + days
      } else {
        return year + '-' + mon + '-' + days + ' ' + '00:00:00'
      }
    },
    changeTime(e) {
      const { type, index } = e.currentTarget.dataset
      this.data.pageModel.pageIndex = 1
      this.setData({
        saleInfoList: [],
        pageModel: this.data.pageModel,
      })
      if (type === 'year') {
        const beginTime = this.getBeforeDate(365, new Date())
        const endTime = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
        this.setData({
          endTime,
          beginTime,
        })
        this._getconsumeDetail()
      } else if (type === 'month') {
        const beginTime = this.getafterDate(3)
        const endTime = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
        this.setData({
          endTime,
          beginTime,
        })
        this._getconsumeDetail()
      } else {
        this.setData({
          showPopup: true,
        })
      }
      this.setData({
        activeIndex: index,
      })
    },
    showDetail(e) {
      const { isshow, index } = e.currentTarget.dataset
      const { saleInfoList } = this.data
      saleInfoList[index].isShow = !isshow
      this.setData({
        saleInfoList,
      })
    },
  }),
)
