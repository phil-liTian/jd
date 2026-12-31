const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(master.build({

  /**
	 * 页面的初始数据
	 */
  data: {
    isShow: false,
    detailInfo: {},
    UseBonus: 0,
    previewBonus: 0, // 弹窗内滑块的预览值，未确认前不影响实际提交的积分
    TotalMoney: '0.00',
    PayCost: '0.00元', // 首屏数据返回前也要有合法文案，避免按钮出现 undefined
    switchChecked: true,
    showPopup: false,
    isShowpop: false, //显示手动调节弹框
    isOn: true, //开关
    isusepoint: true,
    PayMoney: 0,//最后支付的
    leaseOrderListUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList`,
  },


  /**
	 * 生命周期函数--监听页面加载
	 */
  onLoad: function (options) {
    this._getLeaseDetail()
  },


  //开关
  switchOn () {
    const isOn = !this.data.isOn
    // 手动切换开关视为重新选择抵扣方案，不再沿用上一次保存的积分
    this._planBonus = null
    this.setData({
      isOn,
      isusepoint: isOn,
    })
    this.handlePrice(this.data.detailInfo)
  },


  //调整使用积分
  mAdjust () {
    // 以已确认的方案作为滑块初始值，预览期间不修改已确认的数据
    this._previewBonus = null
    this.setData({
      isShowpop: true,
      previewBonus: this.data.UseBonus,
      paySlideShow: this.data.PayCost,
      totalUseFee: this.data.PayCost,
    })
  },

  //滑动组件的取消
  cancelact () {
    // 取消只回滚未确认的预览，不能改动已确认的积分与金额
    this._previewBonus = null
    this.setData({
      isShowpop: false,
      previewBonus: this.data.UseBonus,
      paySlideShow: this.data.PayCost,
      totalUseFee: this.data.PayCost,
    })
  },

  // 金额统一按“分”计算，规避 toFixed 与浮点误差造成的 1 分钱偏差
  _toCent (value) {
    const num = Number(value)
    return Number.isFinite(num) ? Math.round(num * 100) : 0
  },

  // 当前应付总额（分）
  _totalCent () {
    const { detailInfo = {} } = this.data
    return Math.max(0, this._toCent(detailInfo.TotalMoney))
  },

  // 本次最多可用积分：既不超过持有积分，也不超过抵扣完应付总额所需积分
  _maxBonus () {
    const { detailInfo = {} } = this.data
    const exchange = Number(detailInfo.BonusExchange)
    const owned = Math.max(0, Math.floor(Number(detailInfo.TotleBonus) || 0))
    if (!Number.isFinite(exchange) || exchange <= 0) return 0
    // 1.1 * 100 这类浮点结果会多出 1 个积分，先减掉极小误差再向上取整
    const needBonus = Math.ceil(this._totalCent() / 100 * exchange - 1e-6)
    return Math.max(0, Math.min(owned, needBonus))
  },

  // 由使用积分推导抵扣方案：抵扣金额与现金金额按分互补，保证两者相加等于应付总额
  _calcPlan (value) {
    const { detailInfo = {} } = this.data
    const exchange = Number(detailInfo.BonusExchange)
    const totalCent = this._totalCent()
    const bonus = Math.max(0, Math.min(Math.round(Number(value) || 0), this._maxBonus()))
    let discountCent = 0
    if (Number.isFinite(exchange) && exchange > 0) {
      discountCent = Math.round(bonus / exchange * 100)
    }
    discountCent = Math.max(0, Math.min(discountCent, totalCent))
    return {
      bonus,
      discountCent,
      cashCent: totalCent - discountCent,
    }
  },

  // 金额展示规则：统一保留两位小数，0 值返回 '0.00'（调用处拼「元」）；'' / null / NaN 原样返回
  formatMoney (value) {
    if (value === '' || value === null) return value
    const num = Number(value)
    if (num !== num) return value
    return (Math.round(num * 100) / 100).toFixed(2)
  },

  // 支付文案：'0.00元' | '1.50元' | '500积分' | '300积分+1.50元'
  _formatPayText (plan) {
    const cash = this.formatMoney(plan.cashCent / 100)
    if (!plan.bonus) return `${cash}元`
    return plan.cashCent > 0 ? `${plan.bonus}积分+${cash}元` : `${plan.bonus}积分`
  },

  //滑动组件的确认
  confirmact () {
    if (!this.data.isusepoint) {
      this.setData({
        isShowpop: false,
      })
      return
    }
    // 以最后一次拖动的值确认：bindchange 在拖出滑块区域/快速滑动时可能丢失，
    // 此时 data.previewBonus 还停留在拖动前的值（如满格）
    const latestBonus = this._previewBonus
    this._previewBonus = null
    const plan = this._calcPlan(Number.isFinite(latestBonus) ? latestBonus : this.data.previewBonus)
    const payText = this._formatPayText(plan)
    this._planBonus = plan.bonus
    this.setData({
      isShowpop: false,
      UseBonus: plan.bonus,
      previewBonus: plan.bonus,
      paySlideShow: payText,
      totalUseFee: payText,
      PayCost: payText,
      detailInfo: {
        ...this.data.detailInfo,
        useamout: this.formatMoney(plan.discountCent / 100),
      },
    })
  },

  //滑动滑块：bindchanging 与 bindchange 共用同一个处理函数
  // 真机上松手位置超出滑块区域或快速滑动时，bindchange 可能不触发，只绑它会漏掉计算
  bindslidechanging (e) {
    const plan = this._calcPlan(e.detail.value)
    const payText = this._formatPayText(plan)
    // 记住最后一次拖动值，确认/展示都以它为准
    this._previewBonus = plan.bonus
    if (plan.bonus === this.data.previewBonus && payText === this.data.totalUseFee) return
    // 只更新弹窗预览，不回写滑块 value（value 双向绑定会造成真机拖拽回弹），
    // 点「确定抵扣」后才写入 UseBonus，避免取消后仍按拖动值扣款
    this.setData({
      previewBonus: plan.bonus,
      paySlideShow: payText,
      totalUseFee: payText,
    })
  },

  //获取租借信息数据
  _getLeaseDetail () {
    // onLoad 与 onShow 会连续触发，避免并发请求：后到的响应会把用户已保存的抵扣方案重置成默认值
    if (this._detailLoading) return
    this._detailLoading = true
    const params = {
      MallID: getApp().globalData.mallId,
      OrderNo: this.options.orderno,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/GetPayLeaseItemInfo`, params, {
      successCallback: (res) => {
        // successCallback 是解密后异步触发的，completeCallback 往往会先执行，
        // 这里提前复位，避免 onShow 的请求在 handlePrice 之前插队把已选方案冲掉
        this._detailLoading = false
        const result = (res && res.d) || null
        if (!result) return

        //二次扫码查询是否有待支付订单，如果有待支付订单需要直接跳转支付页而不是支付确认页
        if (result.UFStatus == 5 && !common.isNullOrEmpty(result.UFPayOrderID)) {
          // 支付明细接口不返回租借物品图片，物品图通过 url 透传给支付明细页展示
          const itemImg = common.isNullOrEmpty(result.LImage) ? '' : common.formatImgUrl(result.LImage, 80, 80, 1, 100, '_raw')
          const imgQuery = itemImg ? `&img=${encodeURIComponent(itemImg)}` : ''
          let url = `${getApp().globalData.domain}a/pay/${getApp().globalData.mallId}/pay/payorder?id=${result.UFPayOrderID}${imgQuery}`
          common.goRoutePage(url, 'redirectTo')
          return
        }

        //如果UFStatus有值，说明是使用了积分但还没支付的情况，强制让回到租借订单列表页
        if(result.UFStatus > 0){
          common.goRoutePage(this.data.leaseOrderListUrl, 'redirectTo')
          return
        }

        result.LImage = common.formatImgUrl(result.LImage, 80, 80, 1, 100, '_raw')
        result.UseTime = Number(result.UseTime || 0).toFixed(2)
        result.UseMoney = this.formatMoney(result.UseMoney || 0)
        result.StatusName = this.getOrderStatus(result.Status).objStatus

        this.setData({
          detailInfo: result,
        })
        //处理计算数据，保留用户已保存的抵扣方案
        this.handlePrice(result, this._planBonus)
      },
      errorCallback: (err)=> {
        this._detailLoading = false
        // 网络失败时 netUtil 回传的 err 可能为空，直接取 err.e 会抛异常
        common.showToast((err && err.e) || '网络出现异常,请重试')
        //支付完成后点击返回到确认页没有订单了让跳去订单列表页
        if(err && err.e === '当前订单状态异常'){
          common.goRoutePage(this.data.leaseOrderListUrl, 'redirectTo')
        }
      },
      completeCallback: () => {
        this._detailLoading = false
      },
    })
  },

  //处理显示金额逻辑
  handlePrice (result, keepBonus){
    const { isOn } = this.data
    const info = result || this.data.detailInfo || {}
    const detailInfo = this.data.detailInfo || {}
    const exchange = Number(detailInfo.BonusExchange)
    const owned = Math.max(0, Math.floor(Number(detailInfo.TotleBonus) || 0))
    const totalCent = this._totalCent()
    const maxBonus = this._maxBonus()
    // 积分抵扣开启、且持有积分够最低兑换门槛时才允许使用积分
    const canUsePoint = !!info.IsOpenBonusExchange && Number.isFinite(exchange) && exchange > 0 &&
      owned >= exchange && maxBonus > 0
    // 默认使用可抵扣的全部积分；页面刷新时保留用户已保存的方案
    const hasKeepBonus = Number.isFinite(keepBonus)
    const plan = canUsePoint && isOn
      ? this._calcPlan(hasKeepBonus ? keepBonus : maxBonus)
      : { bonus: 0, discountCent: 0, cashCent: totalCent }
    const payText = this._formatPayText(plan)
    this._previewBonus = null
    this.setData({
      detailInfo: {
        ...detailInfo,
        useamout: this.formatMoney(plan.discountCent / 100),
      },
      TotalMoney: this.formatMoney(totalCent / 100),
      UseBonus: plan.bonus,
      previewBonus: plan.bonus,
      UseBonusCal: canUsePoint ? maxBonus : 0,
      PayCost: payText,
      totalUseFee: payText,
      paySlideShow: payText,
    })
  },

  // 确认支付
  goPay () {
    // 防止连续点击重复创建支付单；超过 5 秒放开重试，
    // 避免请求被限流(429)等既没有成功也没有失败回调的情况把按钮永久锁死
    const now = Date.now()
    if (this._paying && now - this._payingAt < 5000) return
    this._paying = true
    this._payingAt = now
    var postData = {
      MallID: getApp().globalData.mallId,
      OrderNo: this.options.orderno,
      UseMoney: this.data.detailInfo.UseMoney,
      OverMoney: this.data.detailInfo.OverMoney,
      UseBonus: this.data.UseBonus,
      AddressId: this.options.fid,
      LID: this.data.detailInfo.LID,
      CallbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/wxPaymentResult?orderNo=`,
      Count: this.data.detailInfo.Num,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/PayUseFee`, postData, {
      successCallback: res => {
        const resultData = (res && res.d) || {}
        if (resultData.PayOrderID != '' && resultData.PayOrderID != null) {
          // 支付明细接口不返回租借物品图片，物品图通过 url 透传给支付明细页展示
          const itemImg = this.data.detailInfo.LImage || ''
          const imgQuery = itemImg ? `&img=${encodeURIComponent(itemImg)}` : ''
          common.goRoutePage(`${getApp().globalData.domain}a/pay/${getApp().globalData.mallId}/pay/payorder?id=${resultData.PayOrderID}${imgQuery}`, 'redirectTo')
          return
        }
        if (resultData.PaySuccess == 1) {
          const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/wxPaymentResult?orderNo=${resultData.OrderNo}`
          common.goRoutePage(url, 'redirectTo')
          return
        }
        // 未跳转说明后端没有生成支付单，放开按钮让用户重试
        this._paying = false
      },
      errorCallback: (err)=> {
        this._paying = false
        common.showToast(err?.e || '网络出现异常,请重试')
      },
    })
  },

  //获取交易状态值
  getOrderStatus (status) {
    let objStatus = ''
    // Status:1 交易成功；2交易关闭；3退款失败；4退款中；5待支付；6已预约；7待提货；8待归还；9待归还超时
    // 接口偶尔返回字符串状态值，统一转数字后再匹配
    switch (Number(status)) {
    case 1:
      objStatus = '交易成功'
      break
    case 2:
      objStatus = '交易关闭'
      break
    case 3:
      objStatus = '退款失败'
      break
    case 4:
      objStatus = '退款中'
      break
    case 5:
      objStatus = '待支付'
      break
    case 6:
      objStatus = '已预约'
      break
    case 7:
      objStatus = '待提货'
      break
    case 8:
      objStatus = '待归还'
      break
    case 9:
      objStatus = '待归还'
      break
    case 10:
      objStatus = '遗失'
      break
    case 11:
      objStatus = '已归还待支付'
      break
    }

    var obj = {
      objStatus,
    }
    return obj
  },

  //关闭租金说明弹框
  closePopup () {
    this.setData({
      showPopup: false,
    })
  },
  // 阻止遮罩层滑动穿透
  preventTouchMove () {
    return false
  },
  // 点击积分弹窗遮罩等同于取消
  hidemask () {
    this.cancelact()
  },
  // mc-poppay 关闭回调
  closepal () {
    this.setData({
      isShow: false,
    })
  },
  //租借说明
  showAppoint (e) {
    const { id } = e.currentTarget.dataset
    const params = {
      ID: id,
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/GetLeaseItemInfo`, params, {
      successCallback: res => {
        // 详情接口返回空对象时，下面大量字段取值会直接抛错
        let result = (res && res.d) || {}
        const selArr = [{ Address: '请选择', AddressId: '' }]
        const StockAddressList = [...selArr, ...(result.StockAddressList || [])]

        let aValue, aid
        StockAddressList.forEach(function (item, index) {
          if (item.IsDefault == 1) {
            aValue = index
            aid = item.AddressId
          }
        })

        //筛选出当前等级卡样信息
        const cardLevelCostList = result.CardLevelCostList || []
        let curitem = cardLevelCostList.filter((item)=>{
          return item.CardID == result.CardTypeID
        })
        let curitem1 = cardLevelCostList.filter((item)=>{
          return item.CardID != result.CardTypeID
        })

        // 会员专享数据
        if(!common.isNullOrEmpty(result.MemberCardConfigList)){
          let narr = []
          result.MemberCardConfigList.map((item)=>{
            narr.push(item.Title)
          })
          let str = narr.join('、')
          this.setData({
            vipcards:str,
          })
        }

        this.setData({
          StockAddressList,
          // 领取地点为空时也保证是数组，避免模板上 .length / wx:for 取到 null
          goodsInfo: { ...result, StockAddressList: result.StockAddressList || [] },
          cardCur:curitem[0],
          cardlist:curitem1,
        }, function () {
          if (aid != null) {
            this.setData({
              addressValue: [aValue],
              addressid: aid,
            })
          }
        })
        const ret = result
        const DateLimitType = ret.DateLimitType
        const LeaseTimeLimit = ret.LeaseTimeLimit || ''
        let returnTimeDesc = ''
        const LeaseDateLimit = ret.LeaseDateLimit
        if (DateLimitType == 2) {
          returnTimeDesc = `最晚归还时间：请于租借后${ret.LeaseTimeLimitEF}小时内归还`
        } else if (DateLimitType == 1) {
          if (LeaseDateLimit == 0) {
            returnTimeDesc = `最晚归还时间：请于当天${LeaseTimeLimit.substring(0, LeaseTimeLimit.lastIndexOf(':'))}前归还`
          } else if (LeaseDateLimit == 1) {
            const time = LeaseTimeLimit.substring(LeaseTimeLimit.lastIndexOf('.') + 1)
            returnTimeDesc = `最晚归还时间：请于次日${time.substring(0, time.lastIndexOf(':'))}前归还`
          } else if (LeaseDateLimit == 2) {
            const time = LeaseTimeLimit.substring(LeaseTimeLimit.lastIndexOf('.') + 1)
            returnTimeDesc = `最晚归还时间：请于第三天${time.substring(0, time.lastIndexOf(':'))}前归还`
          } else if (LeaseDateLimit == 6) {
            const time = LeaseTimeLimit.substring(LeaseTimeLimit.lastIndexOf('.') + 1)
            returnTimeDesc = `最晚归还时间：请于第七天${time.substring(0, time.lastIndexOf(':'))}前归还`
          } else if (LeaseDateLimit == 14) {
            const time = LeaseTimeLimit.substring(LeaseTimeLimit.lastIndexOf('.') + 1)
            returnTimeDesc = `最晚归还时间：请于第十五天${time.substring(0, time.lastIndexOf(':'))}前归还`
          }
        }
        this.setData({
          returnTimeDesc,
        })
      },
    })
    this.setData({
      showPopup: true,
    })
  },
  onReady: function () {
    this.popPay = this.selectComponent('#popPay')
  },
  /**
	 * 生命周期函数--监听页面显示
	 */
  onShow: function () {
    this._getLeaseDetail()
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

  /**
	 * 页面相关事件处理函数--监听用户下拉动作
	 */
  onPullDownRefresh: function () {

  },

  /**
	 * 页面上拉触底事件的处理函数
	 */
  onReachBottom: function () {

  },

}))
