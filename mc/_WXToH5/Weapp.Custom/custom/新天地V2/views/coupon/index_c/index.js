const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const CUtil = require("../utils/CUtil.js")
var siteCommon = require("../../../utils/config/site.js")
const app = getApp()

var page = {
  /**
   * 页面的初始数据
   */
  data: {
    cuponTabsData: [
      {
        name: "可用券",
        state: 1,
      },
      {
        name: "历史券",
        state: 3,
      },
    ],
    currentTab: "0",
    cuponTypeList: [
      {
        name: "所有券",
        val: 0,
      },
      {
        name: "代金券",
        val: 1,
      },
      {
        name: "折扣券",
        val: 2,
      },
      {
        name: "兑换券",
        val: 3,
      },
      {
        name: "优惠券",
        val: 4,
      },
      {
        name: "停车券",
        val: 5,
      },
      {
        name: "入场券",
        val: 7,
      },
    ],
    currentTypeItem: {
      name: "所有券",
      val: 0,
    },
    checkTypeItem: {},
    showTypePicker: true,

    // cuponTypes: ['所有券', '代金券', '折扣券', '兑换券', '优惠券', '停车券', '入场券'],
    // index: 0,
    // currentType: ['所有券'],
    // checkType: [],

    cuponbagList: [], // 可用券
    cuponbagListHis: [], // 历史券

    // 每页显示的数量
    pageSize: 10,
    // 最小ID
    minID: 0,
    // 是否有数据
    isData: false,
    // 是否结束加载数据
    isOver: false,
    // 券类型 0：代表全部
    type: 0,
    // 券状态 1：代表可用券 3：代表历史券
    UseState: 1,
    // 已加载数据数量
    LoadDataCount: 0,
    // 是否已调用过初始化方法
    isInit: false,
    // 即将过期的券是否有数据
    isAboutToExpireCoupon: false,

    isScroll: false,
    isDataTemp: false,
    isShowX: false,
    isShow: false,
    isShowD: false,

    // 埋点信息
    _st_data: {
      _cp: "wsk_coupon/",
      _signid: 0,
      _tit: "券包",
    },
    mDomain: `${app.globalData.domain}a/coupon`,
    // mallId: app.globalData.mallId,
    apiDomain: `${app.globalData.domain}a/coupon/API`,
    park_mDomain_list: `${app.globalData.domain}a/park/`, // 停车场券核销列表页面
    home_mDomain: `${app.globalData.domain}a/home`,
    userCenter_WebSite: `${app.globalData.domain}a/user/`,
    bindmobile_url: `${app.globalData.domain}a/user/`,
    isIphoneX: app.globalData.isIphoneX || false,
    topPx: app.globalData.statusBarHeight + 44,
    _type: 3, // 数据来源，暂时为微信
    echossApi: `${app.globalData.domain}api/echoss`, // 电子印章相关配置信息
    // appId: 'wx4b967a22c172d061',
    echoss_type: "SPM",
    echoss_service: "COUPON",
    echoss_type_N: "101",
    echoss_service_N: "1001",
    echoss_price: "0",
    openid: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
    subscribeMessageConfig: [
      {
        msgkey: 1100,
        template: null,
      },
    ],
    subscribeMsgIsShow: false,
     // 添加券弹窗是否显示
      addCouponPopIsShow: false,
      // 添加券弹窗表单校验是否通过
      addCouponPopFormValidateIsPass: true,
      // 添加券弹窗表单校验失败文案
      addCouponPopFormValidateFailText: '',
      // 券码输入框的值
      couponCodeValue: '',
      // 券码输入框是否聚焦
      couponCodeIsFocus: false,
      // 确认添加按钮是否禁用
      confirmAddBtnDisabled: true,
      // 确认添加按钮是否loading状态
      confirmAddBtnLoading: false,
      // 页面路径中券码参数code
      code: null,
  },
  // 动态设置订阅消息提示栏是否显示
  async setSubscribeMsgIsShow() {
    const needReAuth = await common.getSubscribeMessageAuth({ msgkey: 1100 })
    const subscribeMsgIsShow =
      needReAuth &&
      this.data.subscribeMessageConfig.find(item => item.msgkey === 1100)
        .template
    this.setData({
      subscribeMsgIsShow,
    })
  },

  // 订阅消息
  handleSubscribeMsg(e) {
    setTimeout(() => {
      // 动态设置订阅消息提示栏是否显示
      this.setSubscribeMsgIsShow()
    }, 500)
  },
  /**
   * 生命周期函数--监听页面加载
   */

  onLoad: function(options) {
    this.setData({
      mallId: app.globalData.mallId,
      scrollHeight:
        app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      href: `${this.data.mDomain}/${app.globalData.mallId}/MyCoupon/Details?couponID=`,
    })
    this.data.isInit = true
    this.data.checkTypeItem = this.data.cuponTypeList[0]

    this.Controllers()
  },
  changeData() {
    this.setData({
      currentTab: "0",
      // 最小ID
      minID: 0,
      // 是否有数据
      isData: false,
      // 是否结束加载数据
      isOver: false,
      isScroll: false,
      isDataTemp: false,
      cuponbagList: [], // 可用券
      cuponbagListHis: [], // 历史券
      // 已加载数据数量
      LoadDataCount: 0,
      // 从详情页返回，修改了记录
      isReturn: true,
    })
  },
  onShow: function() {
    if (this.data.isReturn) {
      this.data.isReturn = false
      this.Controllers()
    }
    this.setSubscribeMsgIsShow()
  },
  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {
    // this._pullRefresh();
  },
  _pullRefresh() {
    wx.stopPullDownRefresh()
    this.setData({
      currentTab: "0",
      cuponbagList: [], // 可用券
      cuponbagListHis: [], // 历史券
      // 最小ID
      minID: 0,
      // 是否有数据
      isData: false,
      // 是否结束加载数据
      isOver: false,
      // 券类型 0：代表全部
      type: 0,
      // 券状态 1：代表可用券 3：代表历史券
      UseState: 1,
      // 已加载数据数量
      LoadDataCount: 0,
      checkTypeItem: this.data.cuponTypeList[0],
    })
    this.data.isInit = true
    this.GetAboutToExpireCoupon()
  },
  // 获取即将到期的券
  GetAboutToExpireCoupon() {
    let postData = {},
      that = this,
      index = that.data
    postData.MinID = index.minID
    postData.PageSize = 999
    postData.MallID = index.mallId
    common.invokeAPI(
      `${that.data.apiDomain}/mycoupon/GetAboutToExpireCoupon`,
      postData,
      {
        successCallback: function(res) {
          if (res.d != null) {
            index.isDataTemp = true
            let list = res.d
            list.forEach(item => {
              item.icon = CUtil.GetCouponTypeIcon(item.Type)
              item.ValidityPeriodDesc =
                common.isNullOrEmpty(item.EnableTime) ||
                common.isNullOrEmpty(item.OverdueTime)
                  ? item.ValidityPeriodDesc
                  : `${common.dateFormat(
                      item.EnableTime,
                      "yyyy.MM.dd HH:mm:ss",
                    )}-${common.dateFormat(
                      item.OverdueTime,
                      "yyyy.MM.dd HH:mm:ss",
                    )}`
              item.toExpire = true
            })
            list = list.concat({ isLine: true })
            console.log(list)
            // 加载数据
            that.setData({
              cuponbagList: list,
              isData: true,
            })
          }
          index.minID = 0
          that.GetNotAboutToExpireCoupon()
        },
        errorrCallBack: function(res) {
          console.log(res)
        },
      },
    )
  },
  // 获取非即将到期的券
  GetNotAboutToExpireCoupon: function() {
    let that = this,
      index = that.data,
      $mid = index.mallId
    // 判断是否还需要继续加载数据
    if (index.isOver) {
      return
    }
    index.isOver = true
    let postData = {}
    postData.MinID = index.minID
    postData.PageSize = index.pageSize
    postData.MallID = $mid
    common.invokeAPI(
      `${that.data.apiDomain}/mycoupon/GetNotAboutToExpireCoupon`,
      postData,
      {
        successCallback: function(res) {
          if (res.d == null) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              ;(opt.isData = index.isDataTemp),
                (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          let len = res.d.length,
            list = res.d,
            minid = 0
          // 设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type)
            // 取得最小ID
            minid =
              minid == 0
                ? item.CouponID
                : item.CouponID < minid
                ? item.CouponID
                : minid
            item.ValidityPeriodDesc =
              common.isNullOrEmpty(item.EnableTime) ||
              common.isNullOrEmpty(item.OverdueTime)
                ? item.ValidityPeriodDesc
                : `${common.dateFormat(
                    item.EnableTime,
                    "yyyy.MM.dd HH:mm:ss",
                  )}-${common.dateFormat(
                    item.OverdueTime,
                    "yyyy.MM.dd HH:mm:ss",
                  )}`
          })
          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.cuponbagList.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
          })
        },
      },
    )
  },
  // 获取历史券
  GetHistoryCoupon: function() {
    let that = this,
      index = that.data,
      $mid = index.mallId
    // 判断是否还需要继续加载数据
    if (index.isOver) {
      return
    }
    index.isOver = true
    var postData = {}
    postData.MinID = index.minID
    postData.PageSize = index.pageSize
    if (index.type > 0) {
      postData.CouponTypeList = [index.type]
    }
    postData.MallID = $mid
    common.invokeAPI(
      `${that.data.apiDomain}/mycoupon/GetHistoryCoupon`,
      postData,
      {
        successCallback: function(res) {
          if (res.d == null) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              ;(opt.isData = index.isDataTemp),
                (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          index.isData = true
          let len = res.d.length,
            list = res.d,
            minid = 0
          // 设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type)
            // 取得最小ID
            minid =
              minid == 0
                ? item.CouponID
                : item.CouponID < minid
                ? item.CouponID
                : minid
            item.ValidityPeriodDesc =
              common.isNullOrEmpty(item.EnableTime) ||
              common.isNullOrEmpty(item.OverdueTime)
                ? item.ValidityPeriodDesc
                : `${common.dateFormat(
                    item.EnableTime,
                    "yyyy.MM.dd HH:mm:ss",
                  )}-${common.dateFormat(
                    item.OverdueTime,
                    "yyyy.MM.dd HH:mm:ss",
                  )}`
          })
          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagListHis: index.cuponbagListHis.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
          })
        },
      },
    )
  },
  // 获取分类下的券
  GetCouponByType: function() {
    let that = this,
      index = that.data,
      $mid = index.mallId
    // 判断是否还需要继续加载数据
    if (index.isOver) {
      return
    }
    index.isOver = true
    var postData = {}
    postData.MinID = index.minID
    postData.PageSize = index.pageSize
    postData.CouponTypeList = [index.type]
    postData.SearchType = index.UseState
    postData.MallID = $mid
    common.invokeAPI(
      `${that.data.apiDomain}/mycoupon/GetCouponByType`,
      postData,
      {
        successCallback: function(res) {
          if (res.d == null) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              ;(opt.isData = index.isDataTemp),
                (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          index.isData = true
          let len = res.d.length,
            list = res.d,
            minid = 0
          // 设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type)
            // 取得最小ID
            minid =
              minid == 0
                ? item.CouponID
                : item.CouponID < minid
                ? item.CouponID
                : minid
            item.ValidityPeriodDesc =
              common.isNullOrEmpty(item.EnableTime) ||
              common.isNullOrEmpty(item.OverdueTime)
                ? item.ValidityPeriodDesc
                : `${common.dateFormat(
                    item.EnableTime,
                    "yyyy.MM.dd HH:mm:ss",
                  )}-${common.dateFormat(
                    item.OverdueTime,
                    "yyyy.MM.dd HH:mm:ss",
                  )}`
          })
          // 加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList:
              index.UseState == 1 ? index.cuponbagList.concat(list) : [],
            cuponbagListHis:
              index.UseState == 3 ? index.cuponbagListHis.concat(list) : [],
            isOver: len < index.pageSize,
            minID: minid,
          })
        },
      },
    )
  },
  hidePick(e) {
    this.changetype(false)
  },
  // tab切换
  checkedTypenav: function(e) {
    if (this.data.currentTab != e.currentTarget.dataset.index) {
      this.setData({
        currentTab: e.currentTarget.dataset.index,
      })
      console.log(e.currentTarget.dataset.state)
      this.GetState(e.currentTarget.dataset.state)
    }
  },
  changetypeT(e) {
    this.changetype(true)
  },
  /**
   * 选择券类型
   */
  changetype(isShow) {
    // this.setData({
    //   showTypePicker: !this.data.showTypePicker
    // })
    const that = this
    if (isShow) {
      that.setData({
        showTypePicker: false,
        isShowX: isShow,
        isShowD: false,
      })
      setTimeout(function() {
        that.setData({
          isShow: isShow,
        })
      }, 100)
    } else {
      that.setData({
        isShowX: isShow,
        isShowD: true,
      })
      setTimeout(function() {
        that.setData({
          showTypePicker: true,
          isShowD: false,
          isShow: isShow,
        })
      }, 250)
    }
  },

  /**
   * 滑动获取当前券
   */
  bindChange(e) {
    const val = e.detail.value
    this.setData({
      // checkType: this.data.cuponTypes[val[0]],
      checkTypeItem: this.data.cuponTypeList[val[0]],
    })
  },

  /**
   * 取消
   */
  cancelfuc() {
    // this.setData({
    //   showTypePicker: !this.data.showTypePicker
    // })
    this.changetype(false)
  },

  /**
   * 确定
   */
  submitfuc() {
    if (this.data.isScroll) {
      return
    }
    this.setData({
      showTypePicker: !this.data.showTypePicker,
      // currentType: this.data.checkType,
      currentTypeItem: this.data.checkTypeItem,
    })
    this.GetType(this.data.currentTypeItem.val)
  },
  loadMore() {
    let that = this,
      index = that.data
    if (index.currentTypeItem.name == "所有券" && index.currentTab == 0) {
      if (!index.isInit) {
        return
      }
      that.GetNotAboutToExpireCoupon()
    } else if (
      index.currentTypeItem.name != "所有券" &&
      index.currentTab == 0
    ) {
      that.GetCouponByType()
    } else if (index.currentTab == 1) {
      that.GetHistoryCoupon()
    }
  },
  // 通过券类型查询的数据
  GetType: function(type) {
    let that = this,
      index = that.data
    index.type = type
    that.Controllers()
  },
  // 通过券状态查询数据
  GetState: function(state) {
    let that = this,
      index = that.data
    index.UseState = state
    that.Controllers()
  },
  // 路由
  Controllers: function() {
    let that = this,
      index = that.data
    index.minID = 0
    index.LoadDataCount = 0

    that.setData({
      isOver: false,
      isData: false,
      isDataTemp: false,
      hasNoData: false,
      cuponbagList: [],
      cuponbagListHis: [],
    })

    if (index.type == 0 && index.UseState == 1) {
      that.GetAboutToExpireCoupon()
    } else if (index.type == 0 && index.UseState == 3) {
      that.GetHistoryCoupon()
    } else {
      that.GetCouponByType()
    }
  },
  start(e) {
    this.setData({
      isScroll: true,
    })
  },
  end(e) {
    this.setData({
      isScroll: false,
    })
  },
  // 添加券按钮
  handleOpenAddCouponPop() {
    const that = this
    wx.getClipboardData({
      complete: res => {
        if (res.data && res.data.indexOf("MQM") === 0) {
          that.setData({
            addCouponPopIsShow: true,
            couponCodeIsFocus: false,
            couponCodeValue: res.data,
          })
          that.handleInputCoupon({
            detail: {
              value: res.data,
            },
          })
        } else {
          that.setData({
            addCouponPopIsShow: true,
            couponCodeIsFocus: true,
          })
        }
      },
    })
  },

  // 监听添加券弹窗中表单输入事件
  handleInputCoupon(e) {
    const val = e.detail.value.replace(/-/g, "")
    if (val) {
      this.setData({
        confirmAddBtnDisabled: false,
      })
      if (val.indexOf("MQM") === 0) {
        const valArr = val.split("")
        let valStr = ""
        for (let i = 0; i < valArr.length; i++) {
          if ((i + 1) % 4 === 0 && i + 1 !== valArr.length) {
            valStr += valArr[i] + "-"
          } else {
            valStr += valArr[i]
          }
        }
        this.setData({
          couponCodeValue: valStr,
        })
      } else {
        this.setData({
          couponCodeValue: val,
        })
      }
    } else {
      this.setData({
        couponCodeValue: "",
        confirmAddBtnDisabled: true,
      })
    }
  },

  // 添加券弹窗中清除按钮
  handleClearInput() {
    this.setData({
      couponCodeValue: "",
      couponCodeIsFocus: true,
    })
    this.handleInputCoupon({
      detail: {
        value: "",
      },
    })
  },

  // 添加券弹窗中扫一扫按钮
  handleScan() {
    const that = this
    common.scanQRCode(res => {
      let content = ""
      if (res.result.indexOf("code=") !== -1) {
        // 结果为可扫码券码
        content = res.result.split("code=")[1]
      } else {
        // 结果为券码
        content = res.result
      }
      that.setData({
        couponCodeValue: content,
        couponCodeIsFocus: true,
      })
      that.handleInputCoupon({
        detail: {
          value: content,
        },
      })
    })
  },

  // 添加券弹窗中放弃按钮
  handleCloseAddCouponPop() {
    this.setData({
      addCouponPopIsShow: false,
      addCouponPopFormValidateIsPass: true,
      addCouponPopFormValidateFailText: "",
    })
    this.handleClearInput()
  },

  // 添加券弹窗中确认添加按钮
  handleConfirmAdd() {
    if (this.data.confirmAddBtnLoading) {
      return
    }
    this.setData({
      confirmAddBtnLoading: true,
    })
    let postData = {},
      that = this,
      index = that.data
    postData.Code = index.couponCodeValue.replace(/-/g, "") // 去掉"-"后的值才是真正的提交券码
    postData.MallID = index.mallId
    common.invokeAPI(
      `${app.globalData.domain}api/couponcodeexport/codeexchange/exchange`,
      postData,
      {
        successCallback: function(res) {
          that.setData({
            confirmAddBtnLoading: false,
          })
          if (res.m === 1 && res.d.bizCode === 1) {
            // 添加成功
            const data = common.transformObjectPropertyFirstWordToUpperCase(
              res.d.data.couponRuleDetailDto,
            ) // 这个接口返回的字段首字母不是大写的，需要这个方法转一下才能统一
            data.CouponID = data.CouponId // 统一方法转完之后发现 券ID 这个字段比较特殊，需要CouponID这样子，因此特殊处理下这一个字段

            data.isNew = true // 手动添加的券

            data.icon = CUtil.GetCouponTypeIcon(data.Type, data.PlatformType)
            data.TypeDesc = CUtil.GetCouponTypeName(data.Type)
            const defaultLogoName = data.Type == 5 ? "logo2" : "logo",
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            data.LogoList = CUtil.GetLogo(data, defImg) //商户logo处理

            const descObj = CUtil.GetRightDesc(data) //券列表右侧描述
            data.isSupportMulti = descObj.isSupportMulti
            data.isShowRight = descObj.isShowRight
            data.text = descObj.text
            data.unit = descObj.unit

            that.setData({
              cuponbagList: [data].concat(that.data.cuponbagList),
              isData: true,
              hasNoData: false,
            })
            that.handleCloseAddCouponPop()
          } else {
            // 添加失败
            that.setData({
              addCouponPopFormValidateIsPass: false,
              addCouponPopFormValidateFailText: res.d.msg,
            })
          }
        },
      },
    )
  },
}
// var layout = require('../layoutConfig.js')
// common.extend(page, layout.layoutConfig)
Page(master.build(page))

// Page(master.build({
// }))
