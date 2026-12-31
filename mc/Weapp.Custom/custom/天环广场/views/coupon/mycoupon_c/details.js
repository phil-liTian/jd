const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const CUtil = require("../utils/CUtil.js")
const app = getApp()
var echoss = require("../certificationKit/echoss/echoss-lite-min.js")
var template = require("../certificationKit/template-min.js")
import rpx2px from "../utils/rpx2px.js"

// 300rpx 在6s上为 150px
const qrcodeWidth = rpx2px(368).toFixed(0)

var qrcode
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      applyMerchList: [],

      testData: "待确认字段",

      isshowAlert: true,

      //是否启用口令核销
      IsPwdForVerify: false,
      //是否通过手机号码验证 0待验证 ,1未绑定 ,2已绑定
      IsAuth: 0,
      //是否结束加载数据
      isOver: false,
      //是否点击
      isClick: false,
      //初始化数据
      initData: {},
      //是否点击啦核销按钮
      isVeripopClick: false,
      //检查手机号是否通过验证的ajax是否执行完成（True：执行完成）
      isLoadCheckMobileAuth: false,
      //口令确定按钮
      showSureBtn: false,
      hideSureBtn: false,
      //口令数值
      codeVal: "",

      //埋点信息
      _st_data: {
        _cp: "wsk_coupon/MyCoupon/Details",
        _signid: 0,
        _tit: "",
      },

      isEchossInit: false,
      isshowPopArch: false,
      licenseID: "",
      _popArchLoad: false,
      _popArchType: -1,
      _popArchErrMsg: "",

      _testFlag: false,

      hiddenCopyBtn: true,
      hasSignet: false, //是否支持电子印章图标显示
      showStatusMask: false, //验证蒙层
      failReson: "", //失败原因

      timer_i: null, //定时器
      _secDef: 3, //定时器默认关闭秒数
      _sec: 3, //倒计时秒数

      CavsUrl: "",

      timer_Get: null, //自动刷新定时器
      isShow: false, //绑定手机号
      couponBindMobileShowDataContent: {},

      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      windowHeight:
        getApp().globalData.windowHeight -
        getApp().globalData.statusBarHeight -
        44,
      isGiftPopShow: false, //显示转赠弹框
      donationNo: "", //转赠标识
      donationUrl: "", //转赠链接
      beginDonationShare: false,

      showTypeLimit: null, // 券显示类型控制 1：显示用户未授权获取地理位置 2：显示距离校验不通过 3：显示距离校验通过
      customecvrIDList: [
        1779436,
        1779522,
        1779523,
        1779524,
        1779525,
        1828876,
        1829136,
        1829139,
        1829140,
        1829141,
        1829916,
        1829918,
        1829920,
        1829921,
        1829922,
        1952417,
        1952420,
      ], //定制的券码需要核销后展示跳转的链接地址
    },
    initList: function() {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          //list: [],
          refreshLoading: false,
        })
        //this.getlist()
      }, 1000)
    },
    closeGetTimer() {
      if (this.data.timer_Get != null) {
        clearInterval(this.data.timer_Get)
        this.data.timer_Get = null
      }
    },
    openGetTimer() {
      if (this.data.timer_Get != null) {
        return
      }
      this.data.timer_Get = setInterval(() => {
        this.GetItem()
      }, 1000)
    },
    GetItem() {
      let postData = {},
        that = this,
        details = that.data
      postData.CouponID = details.couponID
      postData.UserID = that.uid
      postData.MallID = details.mallId
      if (details.dataType) {
        postData.DataType = 1
      }
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetDetailByID`, postData, {
        successCallback: function(res) {
          if (res.d != null) {
            let tempData = res.d

            if (
              that.data.initData.UseState == tempData.UseState &&
              that.data.initData.State == tempData.State
            ) {
              return
            }

            tempData.TypeDesc = CUtil.GetCouponTypeName(tempData.TypeID) //券类型
            tempData.VCode = CUtil.formatVCode(tempData.VCode)
            tempData.PartTime = CUtil.toNullTrim(tempData.PartTime)
            //使用时间段
            let resPartTime = CUtil.GetUseTimeObj(
              tempData.PartTimeList,
              tempData.DPTList,
            )
            tempData.resPartTime = resPartTime

            tempData.Desc = `<div style="word-break: break-word;white-space: pre-wrap;">${tempData.Desc}</div>`
            tempData.ConsumerHotline = CUtil.toNullTrim(
              tempData.ConsumerHotline,
            )
            tempData.EntranceVoucherInfo = CUtil.toNullTrim(
              tempData.EntranceVoucherInfo,
            )

            tempData.LogoList = that.data.initData.LogoList
            tempData.SplitVCode = (tempData.SplitVCode || "").replace(
              /&nbsp;/gi,
              " ",
            )
            let isSearch = true,
              data = {
                initData: tempData,
              }

            data.CavsUrl = that.data.CavsUrl
            data.IsAuth = 0
            data.showStatusMask = false

            // 卡券状态控制
            if (tempData.UseState == 3) {
              if (tempData.State == 2) {
                isSearch = false
              } else {
                var now = new Date(tempData.ServerTime)
                var enableTime = new Date(tempData.EnableTime)
                // 暂未生效
                if (now < enableTime) {
                  data.IsAuth = 2
                  data.showStatus = 6
                  data.showStatusMask = true
                  isSearch = false
                } else {
                  // 不在可用时段
                  // 非入场券下逻辑 PartTimeList为空一定是入场券
                  if (tempData.PartTimeList?.length) {
                    let isEnableTime = true
                    const week = now.getDay() || 7
                    const isExistEnableWeek = tempData.PartTimeList.some(
                      item => {
                        return item === week
                      },
                    )
                    if (!isExistEnableWeek) {
                      // 不在可用星期内
                      isEnableTime = false
                    } else {
                      const currDayIsExsitTimeControl = tempData.DPTList.filter(
                        item => {
                          return item.Week === week
                        },
                      )
                      // 在可用星期内看看当天是否有具体时间段控制
                      if (currDayIsExsitTimeControl.length) {
                        // 判断当前时间是否不在任何一个时间段内
                        const isNotInAllTimeRange = currDayIsExsitTimeControl.reduce(
                          (acc, current) => {
                            return (
                              acc &&
                              !CUtil.isTimeInRange(
                                tempData.ServerTime,
                                current.TimeBegin,
                                current.TimeEnd,
                              )
                            )
                          },
                          true,
                        )
                        if (isNotInAllTimeRange) {
                          isEnableTime = false
                        }
                      }
                    }
                    if (!isEnableTime) {
                      data.IsAuth = 2
                      data.showStatus = 3
                      data.showStatusMask = true
                      isSearch = false
                      // 格式化接口返回的可用时间段字段为UI设计格式
                      try {
                        const arr = tempData.PartTime.split("  ")
                        tempData.PartTimeWeek = arr[0]
                        tempData.PartTimeDate =
                          arr.slice(1)?.map(item => {
                            return item.replace(/、/g, "").replace(/ /g, "")
                          }) || []
                      } catch (error) {}
                    }
                  }
                }
              }
            }

            //加载数据
            that.setData(data)
            //刷新上一页
            that.changeParentData()
            that.closeGetTimer()
          }
        },
        errorCallback: function(res) {
          that.closeGetTimer()
        },
      })
    },
    //处理券组件数据
    handleQuanData(data, order_status) {
      var GoodsInfos = data.GoodsInfos

      let quanList = GoodsInfos.map(item => {
        return {
          ID: item.CouponPutId,
          Name: item.GoodsName,
          showCustomCode: order_status == "已支付" ? true : false,
          RemainingCount: item.RemainingCount,
          TotalCount: item.TotalCount,
          BusinessIDList: item.BusinessIDList,
        }
      })
      this.setData({
        customQuanData: {
          refThis: this,
          maxDisplay: 2,
          quanList,
        },
      })
    },
    changeParentData: function() {
      var pages = getCurrentPages() //当前页面栈
      if (pages.length > 1) {
        var beforePage = pages[pages.length - 2] //获取上一个页面实例对象
        if (beforePage.changeData) {
          beforePage.changeData() //触发父页面中的方法
        }
      }
    },
    //阻止滚动的空函数
    preventTouchMove() {},
    onLoad: function(options) {
      wx.hideShareMenu()
      console.log("CUtil", CUtil)
      console.log("optionsoptions", options)
      this.setData({
        mallId: getApp().globalData.mallId,
        couponID: options.couponID || 0,
        dataType: options.dataType,
        isIphoneX: getApp().globalData.isIphoneX || false,
        home_mDomain: CUtil.home_mDomain,
      })

      template.initializeSuccess = () => {
        if (this.data._testFlag) {
          common.showToast("template.initialize success")
        }
        console.log("initialize success")

        this.setData({
          hasSignet: true,
        })
      }
      template.preventTouchMove = function() {}
      // template.electronicSealUse = this.electronicSealUse;
      // template.electronicSealLoad = this.electronicSealLoad;
      // template.electronicSealStatus = this.electronicSealStatus;
      template.onBeforeStamp = () => {
        if (!this.data.initData.isEchoss) {
          return
        }
        if (this.data._testFlag) {
          common.showToast("template.onBeforeStamp")
        }
        console.log("onBeforeStamp")
        this.electronicSealLoad()
      }

      template.certSuccess = result => {
        //需要判断当前券的状态来决定
        if (!this.checkState()) {
          return
        }

        if (!this.data.initData.isEchoss) {
          return
        }
        if (this.data._testFlag) {
          common.showToast("template.certSuccess")
        }
        console.log("certSuccess", result)
        if (result != null) {
          this.electronicSealUse(result.token)
        }
      }

      template.certError = (errorCode, errorMessage) => {
        //需要判断当前券的状态来决定
        if (!this.checkState()) {
          return
        }
        if (!this.data.initData.isEchoss) {
          return
        }
        if (this.data._testFlag) {
          common.showToast("template.certError")
        }

        console.log(`certError: ${errorMessage}(${errorCode})`)
        //电子印章自检测失败，支持二次印章
        this.maskStatusChage(true, 7, `${errorMessage}(${errorCode})`)
        //this.electronicSealStatus(2, errorMessage + '(' + errorCode + ')')
      }
    },
    checkState() {
      let canUse = false
      if (this.data.initData.UseState == 3 && this.data.initData.State == 3) {
        var now = new Date()
        var enableTime = new Date(this.data.initData.EnableTime)
        if (now >= enableTime) {
          canUse = true
        }
      }
      return canUse
    },
    electronicSealStatus(type, msg) {
      this.setData({
        _popArchLoad: false,
        _popArchType: type,
        _popArchErrMsg: msg || "",
      })
    },
    electronicSealLoad() {
      this.setData({
        _popArchLoad: true,
        _popArchType: -1,
      })
      this.maskStatusChage(true, 8)
    },
    onShow: function() {
      if (this.data.timer_i) {
        clearInterval(this.data.timer_i)
      }
      if (this.data.timer_Cav) {
        clearInterval(this.data.timer_Cav)
      }

      this.setData({
        showStatusMask: false,
      })
      this.getDetail()
    },
    cancelCopy(e) {
      this.setData({
        hiddenCopyBtn: true,
      })
    },
    getDetail() {
      let postData = {},
        that = this,
        details = that.data
      postData.CouponID = details.couponID
      postData.UserID = that.uid
      postData.MallID = details.mallId
      if (details.dataType) {
        postData.DataType = 1
      }
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetDetailByID`, postData, {
        successCallback: function(res) {
          if (res.d != null) {
            let tempData = res.d,
              imgData = ""

            if (tempData.ShowType == 1 || tempData.ShowType == 4) {
              imgData = `${getApp().globalData.domain}a/home/${
                getApp().globalData.mallId
              }/service/CreateQrCode?code=${
                tempData.VCode
              }&w=${qrcodeWidth}&h=${qrcodeWidth}`
            } else if (tempData.ShowType == 2 || tempData.ShowType == 3) {
              tempData.isBarCode = true
              imgData = `${that.data.home_mDomain}/${tempData.imgUrl}`
            }

            tempData.isShowVCode =
              tempData.ShowType == 1 ||
              tempData.ShowType == 2 ||
              tempData.ShowType == 3 ||
              tempData.ShowType == 4

            tempData.PlatformType = tempData.PlatformType || 1
            tempData.icon = CUtil.GetCouponTypeIcon(
              tempData.TypeID,
              tempData.PlatformType,
            )
            tempData.TypeDesc = CUtil.GetCouponTypeName(tempData.TypeID) //券类型
            // tempData.VCode = CUtil.formatVCode(tempData.VCode)
            tempData.SplitVCode = (tempData.SplitVCode || "").replace(
              /&nbsp;/gi,
              " ",
            )
            tempData.PartTime = CUtil.toNullTrim(tempData.PartTime)
            //使用时间段
            let resPartTime = CUtil.GetUseTimeObj(
              tempData.PartTimeList,
              tempData.DPTList,
            )
            tempData.resPartTime = resPartTime

            tempData.Desc = `<div style="word-break: break-word;white-space: pre-wrap;">${tempData.Desc}</div>`

            tempData.ConsumerHotline = CUtil.toNullTrim(
              tempData.ConsumerHotline,
            )
            tempData.EntranceVoucherInfo = CUtil.toNullTrim(
              tempData.EntranceVoucherInfo,
            )

            tempData.UseDesc =
              CUtil.toNullTrim(tempData.UseDesc) != ""
                ? common.formatRichText(CUtil.toNullTrim(tempData.UseDesc))
                : CUtil.toNullTrim(tempData.UseDesc)

            //备用字段处理
            tempData.RemarkList = CUtil.GetRemarkList(tempData)

            //格式化时间
            // tempData.ValidityPeriodStart = common.dateFormat(tempData.ValidityPeriodStart, 'yyyy.MM.dd HH:mm')
            // tempData.ValidityPeriodEnd = common.dateFormat(tempData.ValidityPeriodEnd, 'yyyy.MM.dd HH:mm')
            // tempData.OperatorTime = common.dateFormat(tempData.OperatorTime, 'yyyy.MM.dd HH:mm')
            // tempData.OverdueTime = common.dateFormat(tempData.OverdueTime, 'yyyy.MM.dd HH:mm')

            //商户logo处理
            // tempData.isDefaultPics = false
            // if (tempData.LogoList.length == 0) {
            //   tempData.isDefaultPics = true
            //   tempData.LogoList.push(
            //     `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/logo.png`
            //   )
            // } else {
            //   let w = ((tempData.LogoList.length == 1) ? 80 : 72), h = w;
            //   tempData.LogoList.forEach((m, i) => { tempData.LogoList[i] = common.formatImgUrl(m, w, h) });
            // }

            //券列表右侧描述
            tempData.Type = tempData.TypeID
            // let descObj = CUtil.GetRightDesc(tempData)
            // tempData.isSupportMulti = descObj.isSupportMulti
            // tempData.isShowRight = descObj.isShowRight
            // tempData.text = descObj.text
            // tempData.unit = descObj.unit

            //根据券码状态判断蒙层是否显示(需要更多条件)
            // if(tempData.UseState == 1 || tempData.UseState == 2){
            //   tempData.showStatusMask = false
            // }else{
            //   tempData.showStatusMask = true
            // }

            //是否显示勋章图标(需要更多条件)
            // if(!that.data.IsAuth || tempData.UseState == 1 || tempData.UseState == 2){
            //   tempData.hasSignet = false
            // }else{
            //   tempData.hasSignet = true
            // }
            // 处理特定券码展示跳转链接的逻辑
            let showJump = tempData.UseState == 3 && tempData.State == 3
            let onlylimitShow = false
            if (that.data.customecvrIDList.includes(tempData.cvrID)) {
              // 包含的这几个券只有在核销后才展示跳转链接
              onlylimitShow = true
              showJump = tempData.UseState == 1 && tempData.State == 3
            }
            tempData.onlylimitShow = onlylimitShow
            tempData.showJump = showJump
            //获取商户信息
            if (tempData.Verification == 2 || tempData.Verification == 3) {
              that.GetShop(tempData.MallLogo)
            } else {
              //券列表右侧描述
              let descObj = CUtil.GetRightDesc(tempData)
              tempData.isSupportMulti = descObj.isSupportMulti
              tempData.isShowRight = descObj.isShowRight
              tempData.text = descObj.text
              tempData.unit = descObj.unit
              let defaultLogoName =
                  that.data.initData.TypeID == 5 ? "logo2" : "logo",
                defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
              //商户logo处理
              tempData.LogoList = CUtil.GetLogo(tempData, defImg)
            }
            //根据返回的值来设定
            tempData.isEchoss =
              tempData.IsAllApplyBusiness ||
              (tempData.ApplyChannelList != null &&
                tempData.ApplyChannelList.length > 0 &&
                CUtil.inArray(tempData.ApplyChannelList, 25))

            // 业务自定义参数处理
            if (tempData.TypeID === 7 && tempData.Remark1 && tempData.Remark2) {
              if (tempData.Remark1.DescValue) {
                // 根据Remark1的值来处理
                tempData.Remark1.DescValue = tempData.Remark1.DescValue.split(
                  ";",
                )
                tempData.Remark2.DescValue = tempData.Remark2.DescValue.split(
                  ";",
                )
              } else {
                tempData.Remark1.DescValue = []
                tempData.Remark2.DescValue = []
              }
            }

            var _popArchData = {
              _pic: `${CUtil.home_mDomain}/${tempData.imgUrl}`,
              _vCode: tempData.VCode,
              _title: tempData.Name,
            }

            let isSearch = true,
              data = {
                initData: tempData,
                _popArchData: _popArchData,
              }
            data.CavsUrl = imgData

            // 卡券状态控制
            if (tempData.UseState == 3) {
              if (tempData.State == 2) {
                isSearch = false
              } else {
                var now = new Date(tempData.ServerTime)
                var enableTime = new Date(tempData.EnableTime)
                // 暂未生效
                if (now < enableTime) {
                  data.IsAuth = 2
                  data.showStatus = 6
                  data.showStatusMask = true
                  isSearch = false
                } else {
                  // 不在可用时段
                  // 非入场券下逻辑 PartTimeList为空一定是入场券
                  if (tempData.PartTimeList?.length) {
                    let isEnableTime = true
                    const week = now.getDay() || 7
                    const isExistEnableWeek = tempData.PartTimeList.some(
                      item => {
                        return item === week
                      },
                    )
                    if (!isExistEnableWeek) {
                      // 不在可用星期内
                      isEnableTime = false
                    } else {
                      const currDayIsExsitTimeControl = tempData.DPTList.filter(
                        item => {
                          return item.Week === week
                        },
                      )
                      // 在可用星期内看看当天是否有具体时间段控制
                      if (currDayIsExsitTimeControl.length) {
                        // 判断当前时间是否不在任何一个时间段内
                        const isNotInAllTimeRange = currDayIsExsitTimeControl.reduce(
                          (acc, current) => {
                            return (
                              acc &&
                              !CUtil.isTimeInRange(
                                tempData.ServerTime,
                                current.TimeBegin,
                                current.TimeEnd,
                              )
                            )
                          },
                          true,
                        )
                        if (isNotInAllTimeRange) {
                          isEnableTime = false
                        }
                      }
                    }
                    if (!isEnableTime) {
                      data.IsAuth = 2
                      data.showStatus = 3
                      data.showStatusMask = true
                      isSearch = false
                      // 格式化接口返回的可用时间段字段为UI设计格式
                      try {
                        const arr = tempData.PartTime.split("  ")
                        tempData.PartTimeWeek = arr[0]
                        tempData.PartTimeDate =
                          arr.slice(1)?.map(item => {
                            return item.replace(/、/g, "").replace(/ /g, "")
                          }) || []
                      } catch (error) {}
                    }
                  }
                }
              }
            }

            //加载数据
            that.setData(data)
            console.log("待使用券，打开监听", isSearch, tempData.UseState)
            if (isSearch && tempData.UseState == 3) {
              //待使用券，打开监听
              console.log("待使用券，打开监听")
              that.openGetTimer()
              that.CheckMobileAuth()
              if (tempData.IsPwdForVerify) {
                that.GetMallHasPasswordForVerify()
              }
            }

            console.log("tempData", tempData)

            // 券核销依据定位限制核销范围
            if (tempData.IsUseDist) {
              that.limitUseByLocation()
            }
          }
        },
      })
    },

    // 券核销依据定位限制核销范围
    limitUseByLocation() {
      const that = this
      common.getLocation({
        type: "wgs84",
        compFunc: function(res) {
          console.log("getLocation  1", res)
          if (res.errMsg == "getLocation:ok") {
            that.limitUseByLocationCheck(res)
          } else if (
            res.errMsg.includes("getLocation:fail 频繁调用会增加电量损耗")
          ) {
            const res = wx.getStorageSync("userLocation")
            if (res) {
              that.limitUseByLocationCheck(res)
            } else {
              that.setData({
                showTypeLimit: 1, // 显示用户未授权获取地理位置
              })
              wx.showToast({
                title: "请开启定位，并于一分钟后重试",
                icon: "none",
                duration: 2000,
              })
            }
          } else {
            that.setData({
              showTypeLimit: 1, // 显示用户未授权获取地理位置
            })
            wx.showToast({
              title: "请开启定位，并于一分钟后重试",
              icon: "none",
              duration: 2000,
            })
          }
        },
      })
    },

    // 券核销依据定位限制核销范围 - 根据距离校验逻辑
    limitUseByLocationCheck(res) {
      const that = this
      const details = that.data
      common.invokeAPI(
        `${CUtil.apiDomain}/CouponCheck/CheckUseDist`,
        {
          MallID: details.mallId,
          Loc: {
            Longitude: res.longitude,
            Latitude: res.latitude,
          },
          CouponIDList: [details.initData.ID],
        },
        {
          successCallback: function(res) {
            if (res.d != null) {
              const checkResult = res.d.CheckUseDistList[0].CheckOK
              if (checkResult) {
                that.setData({
                  showTypeLimit: 3, // 显示距离校验通过
                })
              } else {
                that.setData({
                  showTypeLimit: 2, // 显示距离校验不通过
                })
              }
            }
          },
        },
      )
    },

    //获取商户信息,根据券ID
    GetShop: function(mallLogo) {
      let that = this,
        details = that.data
      var postData = {}
      common.invokeAPI(
        `${CUtil.apiDomain}/mycoupon/GetShopByCouponID?couponID=${
          that.data.couponID
        }&MallID=${getApp().globalData.mallId}${
          details.dataType ? "&DataType=1" : ""
        }`,
        postData,
        {
          successCallback: function(res) {
            console.log("res", res)
            if (res != null) {
              //判断数据是否获取失败
              if (res.m == 0) {
                common.showToast(res.e)
                return
              }
              let data = res.d || []
              if (data.length == 0) {
                let defaultLogoName =
                    that.data.initData.TypeID == 5 ? "logo2" : "logo",
                  defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
                if (mallLogo && that.data.initData.TypeID != 5) {
                  defImg = mallLogo
                }
                //商户logo处理
                let w = 72,
                  h = w
                let LogoList = [
                  {
                    url: common.formatImgUrl(defImg, w, h, 1, 100, "_raw"),
                    isDefaultPics: true,
                  },
                ]
                that.setData({
                  ["initData.LogoList"]: LogoList,
                })
                return
              }
              data.forEach(item => {
                if (item.ShopList) {
                  item.ShopList = item.ShopList.filter(function(item) {
                    return item.ShopName != null && item.ShopName != ""
                  })
                }
              })
              let option = {
                applyMerchList: data,
              }
              let JoinShopList = []
              let firstMallId = 0
              data.forEach((item, index) => {
                item.showMallTitle = true
                if (index == 0) {
                  firstMallId = item.MallID
                  item.firisOpen = true
                } else {
                  if (item.MallID == firstMallId) {
                    item.firisOpen = true
                  } else {
                    item.firisOpen = false
                  }
                  if (item.MallID == data[index - 1].MallID) {
                    item.showMallTitle = false
                  }
                }
                let list = item.ShopList || []
                list.forEach(itemL => {
                  JoinShopList.push({
                    Logo: itemL.Logo,
                  })
                })
              })
              console.log(JSON.stringify(data))
              let defaultLogoName =
                  that.data.initData.TypeID == 5 ? "logo2" : "logo",
                defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
              //商户logo处理
              that.data.initData.Type = that.data.initData.TypeID
              that.data.initData.JoinShopList = JoinShopList
              // that.data.initData.LogoList = CUtil.GetLogo(that.data.initData, defImg)
              // option.initData = that.data.initData

              //券列表右侧描述
              let descObj = CUtil.GetRightDesc(that.data.initData)

              that.setData({
                ["initData.isSupportMulti"]: descObj.isSupportMulti,
                ["initData.isShowRight"]: descObj.isShowRight,
                ["initData.text"]: descObj.text,
                ["initData.unit"]: descObj.unit,
                applyMerchList: data,
                ["initData.LogoList"]: CUtil.GetLogo(
                  that.data.initData,
                  defImg,
                ),
              })

              // that.setData(option)
              //处理”展示“是否存在,初始化商户信息
              data.forEach((item, index) => {
                if (item.ShopList && item.ShopList.length > 1) {
                  let firstOne = 0
                  let firstHeight = 0
                  wx.createSelectorQuery()
                    .select(`#sbord_${item.ShopList[0].ShopID}`)
                    .boundingClientRect(rect => {
                      if (rect != null) {
                        firstOne = rect.top
                        firstHeight = rect.height
                      }
                    })
                    .exec()
                  wx.createSelectorQuery()
                    .select(
                      `#sbord_${
                        item.ShopList[item.ShopList.length - 1].ShopID
                      }`,
                    )
                    .boundingClientRect(rect => {
                      //console.log('rect.top == firstOne', rect.top == firstOne);
                      if (rect != null) {
                        //console.log(firstOne, rect.top);
                        let maxH = 2 * (firstHeight + 10)
                        item.isShow = rect.top - firstOne >= maxH
                        //item.isShow = (rect.top != firstOne)
                      }
                      that.setData({
                        applyMerchList: data,
                      })
                    })
                    .exec()
                }
              })
            }
          },
        },
      )
    },
    //点击核销
    VeripopClick: function() {
      //关闭Loading
      //lib.hideLoading();
      this.ShowPwdForVerifyDiv()
    },
    //打开口令核销DIV
    ShowPwdForVerifyDiv: function() {
      let that = this,
        details = that.data
      //判断手机是否通过验证
      if (!details.IsAuth) {
        //跳转到绑定手机号码页面
        common.goRoutePage(
          `${CUtil.bindmobile_url +
            details.mallId}/bindmobile?redirectUrl=${encodeURIComponent(
            this.pageUrl,
          )}`,
        )
        return
      }
      details.isVeripopClick = false
      //判断电子印章否

      // this.setData({
      //   isshowAlert: details.isEchossInit,
      //   isshowPopArch: details.isEchossInit
      // })
      if (details.isEchossInit) {
        this.callCkitPage(details.licenseID)
      } else {
        // this.setData({
        //   isshowAlert: details.isEchossInit,
        //   isshowPopArch: details.isEchossInit
        // })
        details.isUseClick = false
      }
    },
    maskStatusChage(showStatusMask, showStatus, failReson) {
      this.setData({
        showStatusMask: showStatusMask || false,
        showStatus: showStatus || 0,
        failReson: failReson || "",
      })
      if (showStatusMask && showStatus == 7) {
        if (this.data.timer_i) {
          clearInterval(this.data.timer_i)
        }
        let i = this.data._secDef - 1
        this.data.timer_i = setInterval(() => {
          if (i == 0) {
            clearInterval(this.data.timer_i)
            this.maskStatusChage(false)
            this.callCkitPage(this.data.licenseID)
            this.setData({
              _sec: this.data._secDef,
            })
            return
          }
          this.setData({
            _sec: i,
          })
          i -= 1
        }, 1000)
      }
    },
    //口令核销
    PwdForVerify: function() {
      let that = this,
        details = that.data,
        $mid = details.mallId
      if (details.isClick) {
        return
      }

      that.maskStatusChage(true, 8)
      details.isClick = true
      if (details.codeVal == "" || !details.showSureBtn) {
        common.showToast("核销口令不能为空")
        details.isClick = false
        return
      }
      that.closeAlert()
      let postData = {}
      postData.vcode = CUtil.formatCon(details.initData.VCode)
      postData.pwd = details.codeVal
      postData.mallID = $mid
      postData.ChangeChannel = details._type
      common.invokeAPI(
        `${CUtil.apiDomain}/mycoupon/PasswordVerification`,
        postData,
        {
          successCallback: function(res) {
            if (res != null) {
              //核销成功
              that.setData({
                showStatusMask: true,
                showStatus: 1,
              })
              common.showToast("核销成功")
              that.getDetail()
              //刷新上一页
              that.changeParentData()
            }
          },
          errorCallback: function(res) {
            details.isClick = false

            let failReson = ""
            if (res == undefined && res.m == undefined) {
              //common.showToast('核销失败')
              failReson = "核销失败"
              that.maskStatusChage(true, 7, failReson)
              return
            }

            switch (res.m) {
              //判断是否启用啦口令核销功能，而手机没有通过验证
              case 29:
                //跳转到登录页面
                common.goAuthPage(that.pageUrl)
                return
              case 634:
                //common.showToast('口令核销功能已关闭')
                //return
                failReson = "口令核销功能已关闭"
                break
              default:
                // common.showToast(res.e)
                // return
                failReson = res.e
                break
            }
            that.maskStatusChage(true, 7, failReson)
          },
        },
      )
    },
    //获取商场口令核销开关
    GetMallHasPasswordForVerify: function() {
      let postData = {},
        that = this,
        details = that.data
      common.invokeAPI(
        `${CUtil.apiDomain}/Mall/GetHasPasswordForVerify?mallID=${details.mallId}`,
        postData,
        {
          successCallback: function(res) {
            if (res != null) {
              //判断数据是否获取失败
              if (res.m == 0) {
                common.showToast(res.e)
                return
              }
              //如果商场关闭啦口令核销功能，则不管券是否启用都将被强制关闭
              that.setData({
                IsPwdForVerify: res.d,
              })
            }
          },
        },
      )
    },
    //检查手机号码是否通过验证
    CheckMobileAuth: function() {
      let that = this,
        param = {},
        details = that.data
      param.MallID = details.mallId
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/CheckMobileAuth`, param, {
        successCallback: function(res) {
          details.isLoadCheckMobileAuth = true
          if (res.m == 1) {
            that.setData({
              IsAuth: res.d ? 2 : 1,
            })

            if (res.d) {
              //使用的电子印章初始化
              if (
                that.data.initData.isEchoss &&
                that.data.initData.UseState == 3
              ) {
                that.initCkit()
              }
            }
          }
        },
        errorCallback: function(res) {
          details.isLoadCheckMobileAuth = true //测试用的
          //details.IsAuth = true
        },
      })
    },
    // 商场 展开/收起
    togshop: function(e) {
      var idx = e.currentTarget.dataset.index
      var applyMerchList = this.data.applyMerchList
      var mallid = applyMerchList[idx].MallID
      var firisOpen = applyMerchList[idx].firisOpen
      applyMerchList.forEach(item => {
        if (item.MallID == mallid) {
          item.firisOpen = !firisOpen
        }
      })
      this.setData({
        applyMerchList: applyMerchList,
      })
    },
    gotoDetail(e) {
      let id = e.currentTarget.dataset.id
      let mallid = e.currentTarget.dataset.mallid
      if (mallid == getApp().globalData.mallId) {
        let url = `${this.domain}a/home/${mallid}/shop/detail?id=${id}`
        common.goRoutePage(url)
      }
    },
    /**
     * 点击适用商户
     */
    checkapply: function(e) {
      var idx = e.currentTarget.dataset.index
      // this.data.applyMerchList[idx].isOpen = !this.data.applyMerchList[idx]
      //   .isOpen

      this.setData({
        [`applyMerchList[${idx}].isOpen`]: !this.data.applyMerchList[idx]
          .isOpen,
        [`applyMerchList[${idx}].isShow`]: false,
      })
    },
    closeAlert: function() {
      this.setData({
        // isshowAlert: true,
        hideSureBtn: false,
      })
    },
    focusBtn(e) {},
    inputBtn(e) {
      this.setData({
        showSureBtn: e.detail.value != "",
        hideSureBtn: e.detail.value == "",
        codeVal: e.detail.value,
      })
    },
    blurBtn(e) {
      this.setData({
        codeVal: e.detail.value,
        showSureBtn: e.detail.value != "",
        hideSureBtn: e.detail.value == "",
      })
    },
    cfCode(e) {
      console.log(e)
      let index = e.currentTarget.dataset.index
      if (index != 1) {
        return
      }
      this.PwdForVerify()
    },

    // 电子印章
    echossTouchStart: template.onHandleTouchEvent,
    echossTouchMove: template.echossTouchMove,
    echossTouchEnd: template.echossTouchEnd,
    echossTouchCancel: template.echossTouchCancel,
    echossCkitEvent: template.echossCkitEvent,
    echossIconEvent: template.echossIconEvent,
    echossIconInputEvent: template.echossIconInputEvent,
    initCkit: function() {
      let postData = {},
        that = this,
        details = that.data,
        tempData = details.initData
      common.invokeAPI(
        `${CUtil.echossApi}/Echoss/EchossConfig/v1/GetMallEchossConfig`,
        { MallID: details.mallId },
        {
          method: "Get",
          noHeader: true,
          successCallback: function(res) {
            console.log("successCallback", res)
            if (res.m == 1 && res.d.IsOpen == true && res.d.LicenseID != null) {
              that.callCkitPage(res.d.LicenseID)
              that.data.licenseID = res.d.LicenseID

              // that.setData({
              //   hasSignet: true
              // })
            } else {
              //设置电子印章无效
              tempData.isEchoss = false
              that.setData({
                initData: tempData,
              })
            }
            that.data.isEchossInit = true
          },
          errorCallback: function(res) {
            console.log("errorCallback", res)
            //设置电子印章无效
            tempData.isEchoss = false
            that.setData({
              initData: tempData,
            })
            that.data.isEchossInit = true
          },
        },
      )
    },
    callCkitPage: function(licenseId) {
      template.setBackgroundColor("#000000")
      template.setBackgroundOpacity("0")
      template.setDescription("")
      template.setLoadingYn("N")
      template.setIconYn("N")
      const that = this
      //this.__route__ = "12321441";
      var param = {
        app: this,
        appId: getApp().globalData.appId, //this.data.appId,
        regionCode: template.REGION_CODE_TYPE.CHINA,
        languageCode: template.LANGUAGE_CODE_TYPE.CHINESE,
        licenseId: licenseId,
        userCode: CUtil.openid, //this.data.openid, //客户会员体系的顾客固有编号
        merchantCode: "",
        authKey: "",
        extData: {
          type: CUtil.echoss_type, //this.data.echoss_type,
          service: CUtil.echoss_service, //this.data.echoss_service,
          price: CUtil.echoss_price, //this.data.echoss_price
        },
      }
      //console.log('param', param)
      template.showEchossCertificationPage(param, function(
        errorCode,
        errorMessage,
      ) {
        if (that.data._testFlag) {
          common.showToast(`initError: ${errorMessage}(${errorCode})`)
        }
        console.log(`initError: ${errorMessage}(${errorCode})`)
      })
    },
    btnPopArchClose(e) {
      console.log(this)
      let echossDataTemp = this.data.echossData
      echossDataTemp.ckitClose = true
      this.setData({
        isshowPopArch: false,
        echossData: echossDataTemp,
      })
      this.electronicSealStatus(-1)
    },
    electronicSealUse(token) {
      console.log("token", token)
      // this.electronicSealStatus(0);
      // return;
      const that = this
      let useInfoList = []
      useInfoList.push({
        VCode: CUtil.formatCon(that.data.initData.VCode),
      })
      //useInfoList.push(CUtil.formatCon(that.data.initData.VCode));
      let postData = {
        MallID: that.data.mallId,
        LicenseID: that.data.licenseID,
        Token: token,
        UserID: that.uid,
        Service: CUtil.echoss_type_N,
        ServiceNode: CUtil.echoss_service_N,
        IsAllSuccess: true,
        DataSource: CUtil._type,
        UseInfoList: useInfoList,
      }
      console.log(
        "ElectronicSealUse",
        CUtil.formatCon(that.data.initData.VCode),
        postData,
      )
      common.invokeAPI(
        `${CUtil.apiDomain}/mycoupon/ElectronicSealUse`,
        postData,
        {
          successCallback: function(res) {
            console.log("successCallback_ElectronicSealUse", res)
            //that.electronicSealStatus(1)
            that.maskStatusChage(true, 1)
            that.getDetail()
          },
          errorCallback: function(res) {
            console.log("errorCallback_ElectronicSealUse", res)
            //that.electronicSealStatus(0, res.e || '')
            that.maskStatusChage(true, 7, res.e || "")
            //that.callCkitPage(that.data.licenseID);
          },
        },
      )
    },
    popArchResult(e) {
      const that = this
      if (e.detail.val == 1) {
        //当前页内容刷新
        this.getDetail()
        //刷新上一页
        this.changeParentData()
      } else if (e.detail.val == 0) {
        that.callCkitPage(that.data.licenseID)
      }
    },
    showCopyBtn() {
      this.setData({
        hiddenCopyBtn: false,
      })
    },
    //关闭绑定上手机号弹框并刷新当前页面
    closeBindMobile: function() {
      this.getDetail()
    },
    //绑定手机号时候合并积分等情况
    showDataBindMobile: function() {
      this.setData({
        couponBindMobileShowDataContent: this.data
          .couponBindMobileShowDataContent,
      })
    },
    bindPhone(e) {
      // this.selectComponent('#bindMobile').showBindMobilePop();
      this.setData({
        isShow: true,
      })
      var gotoUrl = `${getApp().globalData.domain}a/user/${
        getApp().globalData.mallId
      }/bindmobile?isCouponBindMobile=true&redirectUrl=${encodeURIComponent(
        this.pageUrl,
      )}`
      common.goRoutePage(gotoUrl)
      // //跳转到绑定手机号码页面
      // common.goRoutePage(
      //   CUtil.bindmobile_url + this.data.mallId + '/bindmobile?redirectUrl=' + encodeURIComponent(this.pageUrl)
      // )
    },

    copyVcode(e) {
      const that = this
      wx.setClipboardData({
        data: e.currentTarget.dataset.code,
        success: function(res) {
          that.setData({
            hiddenCopyBtn: true,
          })
        },
      })
    },
    openGiftPop() {
      //let url = this.domain + "a/coupon/10296/donation/receive";
      // common.goRoutePage(url)
      this.setData({
        isGiftPopShow: true,
      })
      //this.donationCreate()
    },
    closeGiftPop() {
      this.setData({
        isGiftPopShow: false,
      })
    },
    //券创建转赠
    donationCreate: function(callback) {
      let that = this,
        param = {},
        details = that.data
      param.MallID = details.mallId
      param.CouponID = details.initData.ID
      //param.VCode = ""
      common.invokeAPI(`${CUtil.apiDomain}/donation/create`, param, {
        successCallback: function(res) {
          if (res.m == 1) {
            const donationUrl = `${that.domain}a/coupon/${
              getApp().globalData.mallId
            }/donation/receive?donationno=${res.d.DonationNo}`
            that.setData({
              donationNo: res.d.DonationNo,
              donationUrl,
              // donationMiniUrl: `views/coupon/mycoupon/couponReceive?donationno=${res.d.DonationNo}`
              donationMiniUrl: `pages/index/index?url=${encodeURIComponent(
                donationUrl,
              )}`,
            })
            callback()
            that.changeParentData()
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    copyGiftLink() {
      let that = this
      if (common.isNullOrEmpty(that.data.donationNo)) {
        that.donationCreate(function() {
          that.copyLink()
        })
      } else {
        that.copyLink()
      }
    },
    copyLink() {
      let that = this
      wx.setClipboardData({
        data: that.data.donationUrl,
        success: function(res) {
          //zzk2024-05-09删除get-ClipboardData
        },
      })
    },
    closepal: function() {
      this.setData({
        beginDonationShare: false,
      })
    },
    sendToFriend() {
      let that = this
      if (common.isNullOrEmpty(that.data.donationNo)) {
        that.donationCreate(function() {
          that.setData({
            beginDonationShare: true,
          })
        })
      } else {
        that.setData({
          beginDonationShare: true,
        })
      }
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let title = this.data.initData.Name
      let shareUrl = this.shareUrl
      let imageUrl = ""
      if (this.data.beginDonationShare) {
        title = `送给你一张${this.data.initData.TypeDesc}`
        shareUrl = this.data.donationMiniUrl
        imageUrl =
          "https://i1.mallcoo.cn/sp_mall/64ne5b0a-069a-4638-944b-88cc81088604.png"
      }

      console.log(shareUrl)

      this.closepal()
      return {
        title: title,
        path: shareUrl,
        imageUrl: imageUrl,
      }
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {
      this._pullRefresh()
    },
    _pullRefresh() {
      wx.stopPullDownRefresh()

      this.setData({
        IsAuth: 0,
        showStatusMask: false,
      })
      this.closeGetTimer()
      this.getDetail()
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.closeGetTimer()
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.closeGetTimer()
    },
  }),
)
