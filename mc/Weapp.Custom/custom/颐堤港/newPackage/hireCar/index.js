const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import {getUserAuditInfo,isCompanyInside,getMonthConfig,getUserType, getUserTypeById} from '../apis/hire'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      confirmTitle: '您还不是内部员工，是否前往认证？',
      isShowConfirm: false,
      confirmText: '去认证',
      plateList: [],
      effectUser: false,
      showCarPopup: false,
      plateNo: '',
      CompanyId: '',
      userType: 1,
      jumpUrl: '',
      effectiveOrder: false,
      effectTingTime: '',
      invalidingTime: '',
      carId: '',
      confirmunBindTitle: '',
      isShowUnBindComfirm: false,
      cardNo: '',
      unbindIndex: -1,
      btnDesc: '购买月租卡',
      btnDisabled: false,
      showBtn: true,
      cnName: '',
      lastdDays: 0,
      effectOrderId: '',
      noEffect: false,
      isNormal: true,
      showApply: false,
      showPlateNo: false,
      showPage: true,
      auditStatus: '',

    },
    autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        step: +options.step || 1,
      })
      this.getMonthConfig()
    },
    async reChoose () {
      this.setData({
        confirmText: '确认',
        confirmTitle: '是否选择新的月租类型？',
        isShowConfirm: true,
        isShowCancelBtn: true,
        isShowConfirmBtn: true,
      })
      this.data.reChoosePromise = await new Promise((resolve) => {
        this.data.reChoosePromiseResolve = resolve
      }).then(() => {
        this.setData({
          step: 1,
          isReChoose: true,
        })
        // this.gotoApply({}, this.data.typeStatus)
      })
      return {}
    },
    headBackEvent () {
      if(this.data.step === 2) {
        this.setData({
          step: 1,
        })
      }
    },
    getMonthConfig () {
      getMonthConfig().then(res => {
        if(res.d.bizCode === 1) {
          const {topPhoto, type0, type1} = res.d.data
          this.setData({
            showType0: type0,
            showType1: type1,
            topPhoto: common.formatImgUrl(topPhoto, 750, 712, 1, 100, 'png'),
          })
        }
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.setData({
        step: +this.options.step || 1,
      })
      this.getMemberStatus()
      this.setData({
        showApply: false,
      })
    },
    showPlate () {
      this.setData({
        showPlateNo: true,
      })
    },
    hideEvent () {
      this.setData({
        showPlateNo: false,
      })
    },
    applyCard () {
      this.setData({
        showApply: true,
      })
    },
    getMemberStatus () {
      if(!common.isLogin()) {
        this.setData({
          isNormal: true,
        })
        return
      }
      this.isCompanyMember()
      getUserAuditInfo().then(res => {
        if (!res.d) {
          this.setData({
            isNormal: true,
          })
          return
        }
        const {isEnable, auditStatus, companyId, cnName} = res.d
        this.data.auditStatus = auditStatus
        if (!isEnable) {
          this.setData({
            isNormal: true,
          })
        } else if (isEnable && auditStatus === 1) {
          this.setData({
            isNormal: false,
            cnName: cnName,
            userType: 2,
            CompanyId: companyId,
          })
        } else if (isEnable && (auditStatus === 0 || auditStatus === 2)) {
          this.setData({
            isNormal: true,
            cnName: cnName,
            CompanyId: companyId,
          })
        }
        this.isCompanyMember()
      })
    },
    isCompanyMember (showLoading = true) {
      if(showLoading){
        wx.showLoading({
          title: '加载中',
        })
      }


      isCompanyInside({
        // CompanyId: CompanyId,
      },showLoading).then(res => {
        if (res.d.data) {
          if(showLoading){
            wx.hideLoading()
          }
          const effectUser = res.d.data.effectiveUser
          const companyInside = res.d.data.companyInside
          const effectiveOrder = res.d.data.effectiveOrder // 是否有订单
          let monthCardOrders = res.d.data.monthCardOrders
          const beginReletDay = res.d.data.beginReletDay
          const endReletDay = res.d.data.endReletDay
          this.getUserTypeDetail(res.d.data.currUserType, showLoading)
          const {currUserType} = res.d.data || {}
          const hasOrderStatus3 = monthCardOrders.some(n => n.orderStatus === -1) && !monthCardOrders.some(n => n.orderStatus === 1)

          if (!monthCardOrders) {
            this._getRenew(2, [], beginReletDay, endReletDay)
          }

          if (monthCardOrders && monthCardOrders.length > 0) {
            monthCardOrders = monthCardOrders?.filter( n=> n.orderStatus !== -1 ).slice(0, 3)
            const invalidOrder = monthCardOrders.filter(ele => ele.orderStatus === 2) // 过期的订单
            const effectOrder = monthCardOrders.filter(ele => ele.orderStatus === 0) // 生效中的订单
            const waitEffectOrder = monthCardOrders.filter(ele => ele.orderStatus === 1) // 待生效的订单

            this.setData({
              hasWaitOrEffect: !!effectOrder.length || !!waitEffectOrder.length,
            })
            if (effectOrder.length > 0) {
              // 有生效的订单 无待生效订单 可续约文案
              const firOrder = effectOrder[0]
              this._getRenew(1, effectOrder, beginReletDay, endReletDay)
              const invdTime = common.dateFormat(firOrder.invalidTime, 'yyyy-MM-dd')
              // 计算剩余天数
              this._queryLastDays(invdTime)
              this.setData({
                plateList: JSON.stringify([firOrder.carNumOne, firOrder.carNumTwo].filter(ele => ele)),
                currentPlateList: [firOrder.carNumOne, firOrder.carNumTwo].filter(ele => ele),
                invalidMonthTime: firOrder.invalidTime,
                usergroupId: firOrder.usergroupId,
              })
            }
            if (invalidOrder.length === monthCardOrders.length) {
              // 2个都是过期订单 或者只有一个失效订单 显示购买按钮
              this.setData({
                noEffect: true,
              })
              this._getRenew(2, effectOrder, beginReletDay, endReletDay)
            }
            if (waitEffectOrder.length > 0) {
              // 有待生效订单，隐藏按钮
              this.setData({
                showBtn: false,
              })
            }

            for (const item of monthCardOrders) {
              item.plateList = [item.carNumOne, item.carNumTwo].filter(ele => ele)
              item.effectTime = common.dateFormat(item.effectTime, 'yyyy.MM.dd')
              item.invalidTime = common.dateFormat(item.invalidTime, 'yyyy.MM.dd')
            }
          }

          this.setData({
            hasOrderStatus3,
            currUserType,
            monthCardOrders,
            effectiveOrder,
            effectUser,
            companyInside,
          })
        } else {
          if(showLoading){
            wx.hideLoading()
          }
          common.showToast(res.d.msg)
        }
      }).catch(() => {
        if(showLoading){
          wx.hideLoading()
        }
      })
    },
    /* 判断是否可以续费 */
    getUserTypeDetail (id, showLoading = true) {
      if(!id){
        return
      }
      getUserTypeById({
        id,
      },showLoading).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const now = new Date()
        const {effective, expiration, type,typeName,validity} = res.d.data || {}

        this.setData({
          canRenewal: now >=  new Date(effective.replace(/-/g, '/')) && now <= new Date(expiration.replace(/-/g, '/')),
          typeStatus: type,
          currUserTypeName: typeName,
          currentTypeValidity: validity,
        })
      })
    },
    // 剩余天数
    _queryLastDays (time) {
      var date1 = new Date()
      var date2 = new Date(time)
      var date = (date2.getTime() - date1.getTime()) / (24 * 60 * 60 * 1000)
      this.setData({
        lastdDays: Math.ceil(date),
      })



    },
    // 可续费
    _getRenew (type, effectOrder, beginReletDay, endReletDay) {
      // let nextMonth = new Date().getMonth() + 1
      // let nextYear = new Date().getFullYear()
      // if (type == 1 && effectOrder.length > 0) {
      //   // 续约
      //   const invalidTime = common.dateFormat(effectOrder[0].invalidTime, 'yyyy-MM-dd')
      //   nextYear = new Date(invalidTime.replace(/\-/g, '/')).getFullYear()
      //
      //   nextMonth = new Date(invalidTime.replace(/\-/g, '/')).getMonth() + 1
      //
      //
      //   if (nextMonth === 13) {
      //     nextMonth = 1
      //   }
      // }
      // const curDate = new Date().getDate()
      // const curYear = new Date().getFullYear()
      // let btnDisabled = true
      // if (curDate <= endReletDay && curDate >= beginReletDay && curYear >= nextYear) {
      //   btnDisabled = false
      // } else {
      //   btnDisabled = true
      // }
      // this.setData({
      //   btnDisabled,
      // })
    },
    // 解绑
    unBindCarNo (e) {
      const cardNo = e.currentTarget.dataset.item
      if (e.currentTarget.dataset.id) {
        const id = e.currentTarget.dataset.id
        this.setData({
          effectOrderId: id,
        })
      }
      this.setData({
        isShowUnBindComfirm: true,
        confirmunBindTitle: `确认解绑车牌${cardNo}吗？`,
        cardNo,
      })
    },
    unBindConfirm () {
      const cardNo = this.data.cardNo
      const params = {
        MallID: getApp().globalData.mallId,
        cardNo,
        type: 2,
        // userId: common.getUid(),
      }
      const orderId = this.data.effectOrderId
      if (orderId) {
        params.orderId = orderId
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/UnbindCardNo`, params, {
        successCallback: (res) => {
          if(res.d.bizCode === 1) {
            common.showToast('解绑成功')
            this.isCompanyMember(false)
          }else {
            common.showToast(res.d.msg)
          }
        },
      })
    },
    gotoApply (e, type) {
      if(!common.isLogin()){
        const {domain, mallId} = getApp().globalData
        const url = `${domain}a/custom/${mallId}/ydg/hireCar`
        common.goAuthPage(url,'', '', 'redirectTo' )
        return
      }
      const {usergroupId} = this.data
      getUserType({
        type: type || 0,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const timeFormat = 'yyyy.MM.dd'
        this.setData({
          typeList: res.d.data?.map(n => ({
            ...n,
            effective: common.dateFormat(n.effective, timeFormat),
            expiration: common.dateFormat(n.expiration, timeFormat),
            end: common.dateFormat(n.end || '',timeFormat),
            begin: common.dateFormat(n.begin || '',timeFormat),
            canSelected: usergroupId ? usergroupId === n.usergroupId : true,
            canRenewal: true,
          }))?.sort(n => {
            return  !n.canSelected || !n.canRenewal ? 1: -1
          }),
        })
      })

      this.setData({
        userType: type === 1? 2: 1,
        step: 2,
      })
    },
    employApply (e) {
      const {auditStatus} = this.data
      if (auditStatus === '') {
        this.setData({
          confirmText: '去认证',
          confirmTitle: '您还不是写字楼员工是否前往认证？',
          isShowConfirm: true,
          isShowCancelBtn: true,
          isShowConfirmBtn: true,
          jumpUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/ytg/medalCertification`,
        })
        return
      }
      if (auditStatus === 0) {
        this.setData({
          confirmTitle: '审核还未通过，请耐心等待',
          isShowConfirm: true,
          isShowCancelBtn: true,
          isShowConfirmBtn: false,
          jumpUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/ytg/medalCertification?auditStatus=${auditStatus}`,
        })
        return
      }
      if (auditStatus === 2) {
        this.setData({
          confirmText: '查看失败原因',
          confirmTitle: '您的认证记录未申请通过',
          isShowConfirm: true,
          isShowCancelBtn: false,
          isShowConfirmBtn: true,
          jumpUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/ytg/medalCertification?auditStatus=${auditStatus}`,
        })
        return
      }
      this.gotoApply(e, 1)

    },
    bindCancel () {
      this.setData({
        isShowConfirm: false,
        isShowUnBindComfirm: false,
      })
      this.data.modalPromiseReslove = null
      this.data.reChoosePromiseResolve = null
    },
    bindConfirm () {
      if(this.data.reChoosePromiseResolve) {
        this.data.reChoosePromiseResolve()
        this.data.reChoosePromiseResolve = null
        return
      }
      if(this.data.modalPromiseReslove) {
        this.data.modalPromiseReslove()
        this.data.modalPromiseReslove = null
        return
      }
      const url = this.data.jumpUrl
      common.goRoutePage(url)
    },
    gotoApplyRecord () {
      const url = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/applyRecord`
      common.goRoutePage(url)
    },
    gotoOrderRecord () {
      const url = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/orderRecord`
      common.goRoutePage(url)
    },
    _tapEvent (e) {
      this.setData({
        plateNo: e.detail.plateNo,
      })
    },
    addCars (e) {
      const item = e.currentTarget.dataset.item
      const id = item.id
      console.log(item)
      this.setData({
        effectTingTime: item.effectTime,
        invalidingTime: item.invalidTime,
        carId: id,
      })
      this.setData({
        showCarPopup: true,
      })
    },
    addCarsTwo () {
      this.setData({
        showCarPopup: true,
      })
    },
    hideCarPopup () {
      this.setData({
        showCarPopup: false,
      })
    },
    bindaddPlate (e) {
      const value = e.detail.value
      this.setData({
        plateNo: value,
      })
    },
    confirmAddCar () {
      const carId = this.data.carId
      const plateNo = this.data.plateNo
      const orderId = carId
      let params = {
        MallID: getApp().globalData.mallId,
        cardNo: plateNo,
        orderId,
        type: 1,
        // userId: common.getUid(),
      }
      if (!orderId) {
        // 无有效订单 添加车牌
        params = {
          MallID: getApp().globalData.mallId,
          cardNo: plateNo,
          type: 1,
          // userId: common.getUid(),
        }
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/AddbindCardNo`, params, {
        successCallback: res => {
          if (res.d.data) {
            this.isCompanyMember()
            this.hideCarPopup()
          } else {
            common.showToast(res.d.msg)
          }
        },
      })
    },
    async goBuy () {
      const {effectiveOrder, currentTypeValidity} = this.data
      if(effectiveOrder && !currentTypeValidity) {
        this.setData({
          confirmText: '知道了',
          confirmTitle: '此月租类型已过期，请重新选择其他月租类型办理',
          isShowConfirm: true,
          isShowCancelBtn: false,
          isShowConfirmBtn: true,
        })
        this.data.modalPromise = await new Promise((resolve) => {
          this.data.modalPromiseReslove = resolve
        })
        await this.reChoose()
        return
      }
      let plateList = this.data.plateList
      if (plateList.length > 0) {
        plateList = JSON.stringify(plateList)
      }
      const userType = this.data.userType

      const monthCardOrders = this.data.monthCardOrders
      let invalidMonthTime = ''
      if (monthCardOrders && monthCardOrders.length > 0) {
        const effectOrder = monthCardOrders.filter(ele => ele.orderStatus === 0) // 生效中的订单
        if (effectOrder.length > 0) {
          invalidMonthTime = effectOrder[0].invalidTime
          plateList = JSON.stringify([effectOrder[0].carNumOne, effectOrder[0].carNumTwo].filter(ele => ele))
        }
      }
      const {domain, mallId} = getApp().globalData
      const url = `${domain}a/custom/${mallId}/ydg/buyCard?hasWaitOrEffect=${this.data.hasWaitOrEffect}&userType=${userType}&plateList=${plateList}&invalidMonthTime=${invalidMonthTime}&id=${this.data.currUserType}`
      common.goRoutePage(url)
    },
    goDetail (e) {
      const id = e.currentTarget.dataset.id
      const url = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/orderDetail?id=${id}`
      common.goRoutePage(url)
    },
  })
)
