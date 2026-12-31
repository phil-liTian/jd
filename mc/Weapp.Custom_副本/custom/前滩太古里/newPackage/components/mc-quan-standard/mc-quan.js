// components/mc-quan/mc-quan.js
var siteCommon = require('../../../utils/config/site.js')
// var echoss = require('../../certificationKit/echoss/echoss-lite-min.js')
// var template = require('../../certificationKit/template-min.js')
const common = require('../../../utils/common.js')
const apiDomain = `${getApp().globalData.domain}a/coupon/API`
const bindmobile_url = `${getApp().globalData.domain}a/user/`
const home_mDomain = `${getApp().globalData.domain}a/home`
const park_mDomain_list = `${getApp().globalData.domain}a/park/`
const echossApi = `${getApp().globalData.domain}api/echoss` //电子印章相关配置信息
const QRCode = require('./utils/weapp-qrcode-img.js')
import rpx2px from './utils/rpx2px.js'
import util from '../../../utils/util/util.js'
// import { of } from '_rxjs@6.5.2@rxjs';
// const wx_barcode = require("./utils/index.js");

// const wx_barcode = require('./utils/barcode');

// 300rpx 在6s上为 150px
const qrcodeWidth = rpx2px(372).toFixed(0)
// const qrcodeWidth_1 = rpx2px(472).toFixed(0)
// const qrcodeHeight = rpx2px(120).toFixed(0)

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //外部传入数据
    customQuanData: {
      type: Object,
      value: {},
      observer: function(val) {
        if (val) {
          this.setData({
            _customQuanData: val,
          })

          if (val.quanList && val.quanList.length > 0) {
            this.GetRuleByPutIDs()
          } else if (val.BusinessIDList && val.BusinessIDList.length > 0) {
            this.CheckMobileAuth(() => {
              this.setData({
                isOnlyQuanToast: val.isOnlyQuanToast,
              })

              this.GetInfoGroup()
            })
          } else if (val.quanCode) {
            this.CheckMobileAuth(() => {
              this.openCodePop(val.quanCode)
            })
          }
        }
      },
    },
    isnewToast: {
      type: Boolean,
      value: false,
      observer: function(val) {
        this.setData({
          isnewToast: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _type: 3,
    _customQuanData: [],
    quanListData: [],
    quanDetailData: {},
    quanCodeData: {},
    maxDisplay: '', //最大显示条数
    hiddenDisplayBtn: true,
    // hiddenCopyBtn: true,
    hiddenQuanModal: true,
    hiddenDetailModal: true,
    isLogin: false,
    currentIdx: 0, //当前处理的滚动屏幕的索引
    currentItemIdx: 0, //当前处理的数据的索引
    marginTop: (getApp().globalData.statusBarHeight + 44) / 2,
    paddingTop: getApp().globalData.statusBarHeight + 44,
    showStatusMask: false,

    timer_i: null, //定时器
    _secDef: 3, //定时器默认关闭秒数
    _sec: 3, //倒计时秒数
    scrollHeight: '', //券详情滚动区域高度
    scrollTop: 0, //每次打开详情滚动条置顶
    park_mDomain_list: `${park_mDomain_list}${getApp().globalData.mallId}/park/list`,
    _home_mDomain: '',
    isnewToast: false, //用于区分scrollview中券弹框ios异常问题
    isOnlyQuanToast: false, //用于只有一条数据时候直接弹出券弹框
    isRealyOnlyShowQuanToast: false, //外部无法区分是否是一个券还是一个券里面有多个券

    showTypeLimit: null, // 券显示类型控制 1：显示用户未授权获取地理位置 2：显示用户授权了获取地理位置
  },

  /**
   * 组件的方法列表
   */
  attached() {
    // let curPage = getCurrentPages()[0];
    // console.log(curPage)
    // console.log(11)
    if (this.data.timer_i) {
      clearInterval(this.data.timer_i)
    }
  },
  detached() {
    if (this.data.timer_i) {
      clearInterval(this.data.timer_i)
    }
  },
  ready() {
    if (this.data.timer_i) {
      clearInterval(this.data.timer_i)
    }

    // template.initializeSuccess = () => {

    //     console.log('initialize success mc_quan')

    //     this.setData({
    //       hasSignet: true
    //     })
    //   },
    //   template.onBeforeStamp = () => {

    //     console.log('onBeforeStamp')
    //     this.electronicSealLoad()
    //   }

    // template.certSuccess = result => {
    //   console.log('certSuccess', result)
    //   if (result != null) {
    //     this.electronicSealUse(result.token)
    //   }
    // }

    // template.certError = (errorCode, errorMessage) => {
    //   return;
    //   console.log('certError: ' + errorMessage + '(' + errorCode + ')')
    //   //电子印章自检测失败，支持二次印章
    //   this.maskStatusChage(true, 7, errorMessage + '(' + errorCode + ')');
    //   //this.electronicSealStatus(2, errorMessage + '(' + errorCode + ')')
    // }
  },
  methods: {
    // 处理券额外的状态点击事件
    handleQuanExtData(e) {
      this.triggerEvent('handleQuanExtData', e.currentTarget.dataset.extdata)
    },
    // 电子印章
    // echossTouchStart: template.onHandleTouchEvent,
    // echossTouchMove: template.echossTouchMove,
    // echossTouchEnd: template.echossTouchEnd,
    // echossTouchCancel: template.echossTouchCancel,
    // echossCkitEvent: template.echossCkitEvent,
    // echossIconEvent: template.echossIconEvent,
    // echossIconInputEvent: template.echossIconInputEvent,
    electronicSealLoad() {
      this.maskStatusChage(true, 8)
    },
    cancelCopy(e) {
      this.setData({
        ['quanCodeData.GetInfoGroupCouponList[' + this.data.currentItemIdx + '].hiddenCopyBtn']: true,
      })
    },
    //检查手机号码是否通过验证
    CheckMobileAuth: function(callback) {
      if (this.data.isLogin) {
        if (typeof callback === 'function') {
          callback()
        }
        return
      }
      let that = this,
        param = {},
        details = that.data
      param.MallID = getApp().globalData.mallId
      common.invokeAPI(apiDomain + `/mycoupon/CheckMobileAuth`, param, {
        successCallback: function(res) {
          details.isLoadCheckMobileAuth = true
          if (res.m == 1) {
            that.setData({
              isLogin: res.d,
            })
            console.log('sLogin: res.d', res)
            if (res.d) {
              //使用的电子印章初始化
              // if (that.data.initData.isEchoss && that.data.initData.UseState == 3) {
              //   that.initCkit()
              // }
            }
          }
          if (typeof callback === 'function') {
            callback()
          }
        },
        errorCallback: function(res) {
          if (typeof callback === 'function') {
            callback()
          }
          details.isLoadCheckMobileAuth = true //测试用的
          //details.IsAuth = true
        },
      })
    },
    GetLogo: function(item) {
      let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo'
      item.JoinShopList = item.JoinShopList || []
      let w = 72,
        h = w,
        LogoList = [],
        defImg = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
      if (item.Type != 5) {
        if (
          item.Verification == 2 ||
          (item.Verification == 3 && (item.JoinShopList == undefined || item.JoinShopList == null || item.JoinShopList.length > 1))
        ) {
          let imgUrl = item.MallLogo || defImg
          LogoList[0] = {
            url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
            isDefaultPics: true,
          }
        } else {
          let imgUrl = (item.JoinShopList.length > 0 && item.JoinShopList[0].Logo) || defImg
          LogoList[0] = {
            url: common.formatImgUrl(imgUrl, w, h, 1, 100, '_raw'),
            isDefaultPics: true,
          }
        }
      } else {
        LogoList[0] = {
          url: defImg,
          isDefaultPics: true,
        }
      }
      return LogoList
    },
    GetRightDesc: function(item) {
      let text = ''
      let unit = ''
      if (item.Type == 1 || item.Type == 2 || item.Type == 5) {
        switch (item.Type) {
          case 1:
            text = item.ReduceMoney
            unit = '元'
            break
          case 2:
            text = item.DiscountAmount
            unit = '折'
            break
          case 5:
            if (item.InsteadMoney > 0) {
              unit = '元'
              text = item.InsteadMoney
            } else if (item.InsteadTime > 0) {
              text =
                item.InsteadTime % 30 == 0
                  ? item.InsteadTime % 60 == 0
                    ? (item.InsteadTime / 60.0).toFixed(0)
                    : (item.InsteadTime / 60.0).toFixed(1)
                  : item.InsteadTime
              unit = item.InsteadTime % 30 == 0 ? '小时' : '分钟'
            }
            break
        }
      }
      return {
        isSupportMulti: item.Verification == 3 && item.JoinShopList != undefined && item.JoinShopList != null && item.JoinShopList.length > 1,
        isShowRight: !common.isNullOrEmpty(text),
        text: text,
        unit: unit,
      }
    },
    GetRemarkList: function(item) {
      // item.Remark10 = {
      //   DescName: '备用字段测试',
      //   DescValue: '描述信息',
      //   IsShowOnPage: true
      // }
      let maxC = 10,
        list = []
      for (let i = 1; i <= maxC; i++) {
        let AttrString = `Remark${i}`
        let model = item[AttrString]
        if (model != undefined && model != null) {
          list.push({
            DescName: model.DescName,
            DescValue: model.DescValue || '',
            IsShowOnPage: model.IsShowOnPage || false,
          })
        }
      }
      return list
    },
    //券列表
    GetRuleByPutIDs() {
      let _this = this

      let quanList = this.data._customQuanData.quanList,
        maxDisplay = this.data._customQuanData.maxDisplay,
        isDiscount = this.data._customQuanData.isDiscount,
        isCanReceive = this.data._customQuanData.isCanReceive

      let PICMIDList = quanList.map(item => {
        return item.ID
      })

      let postData = {
        MallID: getApp().globalData.mallId,
        PICMIDList: PICMIDList,
      }
      common.invokeAPI(apiDomain + '/CouponRule/GetRuleByPutIDs', postData, {
        successCallback: res => {
          console.log('/CouponRule/GetRuleByPutIDs', res)
          if (res.d != null) {
            // 对返回的数据根据PICMIDList进行排序
            // jtem.PICMID == item 注意：这里不要使用全等===，不同业务返回的ID不一定是同数据类型
            let list = PICMIDList.map(item => {
              return res.d.find(jtem => {
                return jtem.PICMID == item
              })
            })
            let quanHeight = 0
            list.forEach((item, index) => {
              item.tapName = ''
              //商户logo处理
              item.LogoList = _this.GetLogo(item)

              quanList.forEach(item2 => {
                if (item2.ID == item.PICMID) {
                  //查看详情
                  if (item2.showCustomText) {
                    item.tapName = 'showDetails'
                  }
                  //显示自定义文案
                  if (item2.quanText) {
                    item.quanText = item2.quanText
                  }
                  if (isDiscount) {
                    item.title = item2.title
                    item.strText = item2.strText
                    item.disabled = item2.disabled
                    item.Status = item2.Status
                    item.UserGetCount = item2.UserGetCount
                    item.CID = item2.CID
                  }
                  item.quanExtData = item2.quanExtData
                  item.IsShowLeftCouponCount = item2.IsShowLeftCouponCount
                }
              })
              if (index < 2) {
                quanHeight += 80
                if (!!item.JoinShopList && item.JoinShopList.length > 0) {
                  quanHeight += 40
                }
              }

              item.JoinShopList.sort(function(a, b) {
                if (a.MallID == getApp().globalData.mallId) {
                  if (b.MallID == getApp().globalData.mallId) {
                    return 1
                  } else {
                    return -1
                  }
                }
              })

              item.iconName = this.getIconName(item.Type, true, item.PlatformType)
              //为了统一字段，此处CouponRuleID赋值给RuleNo，如果有RuleNo返回，以后直接取RuleNo
              item.RuleNo = item.CouponRuleID

              //特定券类型添加描述字段
              let descObj = _this.GetRightDesc(item)
              item.isSupportMulti = descObj.isSupportMulti
              item.isShowRight = descObj.isShowRight
              item.text = descObj.text
              item.unit = descObj.unit
            })
            this.setData({
              quanListData: list,
              isCanReceive,
            })
            this.triggerEvent('getquanHeight', rpx2px(quanHeight))
            //处理是否展示“商户信息
            list.forEach((item, index) => {
              item.JoinShopList = item.JoinShopList || []
              if (item.JoinShopList.length > 1) {
                let firstOne = 0
                wx.createSelectorQuery()
                  .in(_this)
                  .select(`#JoinShopList_${item.RuleNo}_0`)
                  .boundingClientRect(rect => {
                    if (rect != null) {
                      firstOne = rect.top
                      console.log('firstOne', firstOne)
                    }
                  })
                  .exec()
                let lastIndex = 0,
                  isFinish = false
                item.JoinShopList.forEach(function(iShop, j) {
                  wx.createSelectorQuery()
                    .in(_this)
                    .select(`#JoinShopList_${item.RuleNo}_${j}`)
                    .boundingClientRect(rect => {
                      if (rect != null) {
                        if (rect.top == firstOne) {
                          lastIndex = j
                        } else {
                          if (!isFinish) {
                            isFinish = true
                            console.log('firstOne___End', firstOne, rect.top, lastIndex)
                            if (lastIndex == 0) {
                              lastIndex = lastIndex + 1
                            }
                            item.JoinShopList[lastIndex].Name = '···'
                            item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)
                            _this.setData({
                              quanListData: list,
                            })
                          }
                        }
                      }
                    })
                    .exec()
                })
              }
            })
            //console.log('quanListData = ', _this.data.quanListData)
            if (maxDisplay) {
              this.setData({
                maxDisplay,
                hiddenDisplayBtn: list.length > maxDisplay ? false : true,
              })
            }
            if (isDiscount) {
              this.setData({
                isDiscount,
              })
            }
          }
        },
        errorCallback: res => {
          console.log('/CouponRule/GetRuleByPutIDs', res)
        },
      })
    },
    clickReceive(e) {
      this.btnConfirm()
      this.triggerEvent('clickReceiveCallBack', e)
    },
    GetUseTimeObj(PartTimeList, DPTList) {
      let that = this
      let _partTimeList = PartTimeList || []
      let _dPTList = DPTList || []
      let res = []
      if (_dPTList.length == 0) {
        let tempW = ''
        _partTimeList.forEach((item, index) => {
          tempW += `${that.GetWeekInfo(item)}${index == _partTimeList.length - 1 ? '' : ' '}`
        })
        res.push({
          weekText: tempW,
          timeText: [],
        })
        return res
      }
      let resTemp = []
      PartTimeList.forEach((item, index) => {
        let _str = ''
        if (DPTList.length > 0) {
          let tempTimeArr = DPTList.filter(d => d.Week == item)
          _str = ''
          for (let i = 0, len = tempTimeArr.length; i < len; i++) {
            _str += `${this.GetTime(tempTimeArr[i].TimeBegin)}-${this.GetTime(tempTimeArr[i].TimeEnd)}${i == len - 1 ? '' : '$'}`
          }
          resTemp.push({
            weekText: that.GetWeekInfo(item),
            timeText: _str,
          })
        }
      })
      let hasWeekCal = []
      for (let i = 0, len = resTemp.length; i < len; i++) {
        if (hasWeekCal.indexOf(resTemp[i].timeText) > -1) {
          continue
        }
        let temp = resTemp.filter(item => (item.timeText = resTemp[i].timeText))
        let timeTemp = ''
        let _strT = ''
        for (let j = 0, len1 = temp.length; j < len1; j++) {
          if (timeTemp == '') {
            timeTemp = temp[j].timeText
          }
          _strT += `${temp[j].weekText}${j == len1 - 1 ? '' : ' '}`
        }
        hasWeekCal.push(resTemp[i].timeText)
        res.push({
          weekText: _strT,
          timeText: timeTemp.split('$'),
        })
      }
      return res
    },
    //券详情
    GetRuleTemplate(id, promotion) {
      console.log(promotion)
      let _this = this
      let groupId = this.data._customQuanData.groupId
      let postData = {
        RuleID: id,
      }
      if (groupId && groupId > 0) {
        postData.GroupID = groupId
      } else {
        postData.MallID = getApp().globalData.mallId
      }
      common.invokeAPI(apiDomain + '/CouponRule/GetRuleTemplate', postData, {
        successCallback: res => {
          console.log('/CouponRule/GetRuleTemplate', res)
          if (res.d != null) {
            let list = res.d

            list.promotion = promotion

            //商户logo处理(用的logo在)
            list.LogoList = _this.GetLogo(list)
            //使用时间段
            list.PartTimeList = list.PartTimeList || []
            list.DPTList = list.DPTList || []
            let resPartTime = _this.GetUseTimeObj(list.PartTimeList, list.DPTList)
            list.resPartTime = resPartTime

            list.JoinShopList = list.JoinShopList || []
            if (!common.isNullOrEmpty(list.JoinShopList)) {
              list.JoinShopList.forEach(function(item, index) {
                item.shopUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + item.ID
              })
            }
            let joinMallList = list.JoinMallList
            if (!common.isNullOrEmpty(joinMallList)) {
              joinMallList.sort(function(a, b) {
                if (a.ID == getApp().globalData.mallId) {
                  return -1
                }
              })
              for (var i in joinMallList) {
                joinMallList[i].JoinShopList = []
                if (i == 0) {
                  joinMallList[i].firisOpen = true
                }
                for (var n in list.JoinShopList) {
                  if (joinMallList[i].ID == list.JoinShopList[n].MallID) {
                    joinMallList[i].JoinShopList.push(list.JoinShopList[n])
                  }
                }
              }
              for (var n in joinMallList) {
                //将同一类型商户分类
                var map = {},
                  dest = []
                for (var i = 0; i < joinMallList[n].JoinShopList.length; i++) {
                  var ai = joinMallList[n].JoinShopList[i]
                  if (!map[ai.CommercialTypeID]) {
                    dest.push({
                      ID: ai.CommercialTypeID,
                      Name: ai.CommercialTypeName,
                      shopList: [ai],
                    })
                    map[ai.CommercialTypeID] = ai
                  } else {
                    for (var j = 0; j < dest.length; j++) {
                      var dj = dest[j]
                      if (dj.ID == ai.CommercialTypeID) {
                        dj.shopList.push(ai)
                        break
                      }
                    }
                  }
                }
                joinMallList[n].JoinShopList = dest
              }
              list.copyJoinShopList = joinMallList
            }

            list.iconName = this.getIconName(list.Type, true, list.PlatformType)
            list.TypeDesc = this.getIconName(list.Type, false, list.PlatformType)

            //特定券类型添加描述字段
            let descObj = _this.GetRightDesc(list)
            list.isSupportMulti = descObj.isSupportMulti
            list.isShowRight = descObj.isShowRight
            list.text = descObj.text
            list.unit = descObj.unit
            list.toastType = 1
            //备用字段
            list.RemarkList = _this.GetRemarkList(list)
            if (this.data.isnewToast) {
              this.triggerEvent('showQuanToast', list)
            } else {
              this.setData({
                _home_mDomain: home_mDomain,
                quanDetailData: list,
                hiddenDetailModal: false,
                scrollTop: 0,
              })
              // setTimeout(() => {
              this.initHeight()
              // },500)
              if (!common.isNullOrEmpty(list.copyJoinShopList)) {
                list.copyJoinShopList.forEach((item, index, arr) => {
                  if (item.JoinShopList && item.JoinShopList.length > 0) {
                    item.JoinShopList.forEach((item, index, arr) => {
                      if (item.shopList.length > 1) {
                        let firstOne = 0
                        let firstHeight = 0
                        wx.createSelectorQuery()
                          .in(_this)
                          .select(`#sbord_${item.shopList[0].ID}`)
                          .boundingClientRect(rect => {
                            if (rect != null) {
                              firstOne = rect.top
                              firstHeight = rect.height
                            }
                          })
                          .exec()

                        wx.createSelectorQuery()
                          .in(_this)
                          .select(`#sbord_${item.shopList[item.shopList.length - 1].ID}`)
                          .boundingClientRect(rect => {
                            if (rect != null) {
                              let maxH = 2 * firstHeight
                              item.isShow = rect.top - firstOne >= maxH
                            }
                            console.log('list.copyJoinShopList=', list.copyJoinShopList)
                            _this.setData({
                              'quanDetailData.copyJoinShopList': list.copyJoinShopList,
                            })
                          })
                          .exec()
                      }
                    })
                  }
                })
              }
            }
          }
        },
        errorCallback: function(res) {
          console.log('/CouponRule/GetRuleTemplate', res)
        },
      })
    },
    GetInfoGroup() {
      let quanList = this.data._customQuanData.quanList,
        maxDisplay = this.data._customQuanData.maxDisplay,
        showCustomCode = this.data._customQuanData.showCustomCode,
        BusinessIDList = this.data._customQuanData.BusinessIDList || []

      let _this = this,
        postData = {
          MallID: getApp().globalData.mallId,
          BusinessIDList: BusinessIDList,
        }
      common.invokeAPI(apiDomain + '/CouponInfo/GetInfoGroup', postData, {
        successCallback: res => {
          console.log('/CouponInfo/GetInfoGroup', res)
          if (res.d != null) {
            let list = res.d

            list.forEach(item => {
              //外部数据整合
              item.Subtitle = '' //券码显示时无副标题
              item.showCustomCode = showCustomCode
              item.tapName = showCustomCode ? 'showCodePop' : ''
              item.iconName = _this.getIconName(item.Type, true, item.PlatformType)
              item.TypeDesc = _this.getIconName(item.Type, false, item.PlatformType)

              let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo'

              // 商户logo处理
              item.LogoList = _this.GetLogo(item)

              // 券码日期处理
              if (item.GetInfoGroupCouponList && item.GetInfoGroupCouponList.length > 0) {
                item.GetInfoGroupCouponList.forEach((item2, index) => {
                  // item.GetInfoGroupCouponList[index].ValidityPeriod =
                  //   common.dateFormat(item2.EnableTime, 'yyyy-MM-dd HH:mm') +
                  //   ' - ' +
                  //   common.dateFormat(item2.OverdueTime, 'yyyy-MM-dd HH:mm')
                  item.ValidityPeriod = item2.ValidityPeriod

                  item.GetInfoGroupCouponList[index].EnableTime = common.dateFormat(item2.EnableTime, 'yyyy-MM-dd HH:mm')
                  item.GetInfoGroupCouponList[index].OverdueTime = common.dateFormat(item2.OverdueTime, 'yyyy-MM-dd HH:mm')
                })
              }
              item.JoinShopList.sort(function(a, b) {
                if (a.MallID == getApp().globalData.mallId) {
                  if (b.MallID == getApp().globalData.mallId) {
                    return 1
                  } else {
                    return -1
                  }
                }
              })
              //合并外部数据
              // quanList.forEach(item2 => {
              //   if (item2.Name == item.Name) {
              //     //查看详情
              //     if (item2.showCustomText) {
              //       item.tapName = 'showDetails'
              //     }
              //     //显示自定义文案
              //     if(item2.quanText){
              //       item.quanText = item2.quanText
              //     }
              //     //显示券码
              //     if (item2.showCustomCode) {
              //       item.CouponRuleID = item2.ID
              //       item.showCustomCode = item2.showCustomCode
              //       item.RemainingCount = item2.RemainingCount
              //       item.TotalCount = item2.TotalCount
              //       if (item.RemainingCount != 0) {
              //         item.tapName = 'showCodePop'
              //       }

              //     }
              //   }
              // })

              //特定券类型添加描述字段
              let descObj = _this.GetRightDesc(item)
              item.isSupportMulti = descObj.isSupportMulti
              item.isShowRight = descObj.isShowRight
              item.text = descObj.text
              item.unit = descObj.unit
            })

            _this.setData({
              quanListData: list,
            })

            //处理是否展示“商户信息
            list.forEach((item, index) => {
              item.JoinShopList = item.JoinShopList || []
              if (item.JoinShopList.length > 1) {
                let firstOne = 0
                wx.createSelectorQuery()
                  .in(_this)
                  .select(`#JoinShopList_${item.RuleNo}_0`)
                  .boundingClientRect(rect => {
                    if (rect != null) {
                      firstOne = rect.top
                      console.log('firstOne', firstOne)
                    }
                  })
                  .exec()
                let lastIndex = 0,
                  isFinish = false
                item.JoinShopList.forEach(function(iShop, j) {
                  wx.createSelectorQuery()
                    .in(_this)
                    .select(`#JoinShopList_${item.RuleNo}_${j}`)
                    .boundingClientRect(rect => {
                      if (rect != null) {
                        if (rect.top == firstOne) {
                          lastIndex = j
                        } else {
                          if (!isFinish) {
                            isFinish = true
                            console.log('firstOne___End', firstOne, rect.top, lastIndex)
                            if (lastIndex == 0) {
                              lastIndex = lastIndex + 1
                            }
                            item.JoinShopList[lastIndex].Name = '···'
                            item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)
                            _this.setData({
                              quanListData: list,
                            })
                          }
                        }
                      }
                    })
                    .exec()
                })
              }
            })

            if (maxDisplay) {
              this.setData({
                maxDisplay,
                hiddenDisplayBtn: list.length > maxDisplay ? false : true,
              })
            }
            if (_this.data.isnewToast) {
              if (_this.data.isOnlyQuanToast && list.length == 1) {
                this.setData({
                  isRealyOnlyShowQuanToast: true,
                })
                this.GetPopInfo(list[0].RuleNo, this.data._customQuanData.BusinessIDList || [])
              } else {
                this.setData({
                  isRealyOnlyShowQuanToast: false,
                })
                this.triggerEvent('isShowOringalToast', _this.data.isRealyOnlyShowQuanToast)
              }
            }
          }
        },
        errorCallback: function(res) {
          console.log('/CouponInfo/GetInfoGroup', res)
        },
      })
    },
    gotoDetail(e) {
      let id = e.currentTarget.dataset.id
      let mallid = e.currentTarget.dataset.mallid
      if (mallid == getApp().globalData.mallId) {
        let url = this.data._home_mDomain + '/' + mallid + '/shop/detail?id=' + id
        common.goRoutePage(url)
      }
    },
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    // 商场 展开/收起
    togshop: function(e) {
      var idx = e.currentTarget.dataset.index
      this.setData({
        [`quanDetailData.copyJoinShopList[${idx}].firisOpen`]: !this.data.quanDetailData.copyJoinShopList[idx].firisOpen,
      })
    },
    // 商户 展开/收起
    checkapply: function(e) {
      var idx = e.currentTarget.dataset.idx
      var index = e.currentTarget.dataset.index
      console.log('idx = ' + idx + ', index = ' + index)
      // var copyJoinShopList = this.data.quanDetailData.copyJoinShopList
      // copyJoinShopList[idx].isOpen = !copyJoinShopList[idx].isOpen

      this.setData({
        [`quanDetailData.copyJoinShopList[${index}].JoinShopList[${idx}].isOpen`]: !this.data.quanDetailData.copyJoinShopList[index].JoinShopList[idx].isOpen,
        [`quanDetailData.copyJoinShopList[${index}].JoinShopList[${idx}].isShow`]: false,
      })

      // this.setData({
      //   'quanDetailData.copyJoinShopList': copyJoinShopList,
      // })
    },

    //swiper切换
    swiperChange(e) {
      if (!this.data.hiddenTip) {
        this.setData({
          hiddenTip: true,
        })
      }
      this.setData({
        currentItemIdx: e.detail.current,
      })
    },
    //关闭码弹窗
    closePop() {
      this.setData({
        hiddenQuanModal: true,
        currentItemIdx: 0,
        currentIdx: 0,
        quanCodeData: {},
      })
    },
    //展开更多
    foldup() {
      this.setData({
        maxDisplay: '',
        hiddenDisplayBtn: true,
      })
    },
    inArray: function(array, obj) {
      for (let i = 0; i < array.length; i++) {
        if (array[i] == obj)
          //如果要求数据类型也一致，这里可使用恒等号===
          return true
      }
      return false
    },
    callCkitPage: function(licenseId) {
      if (common.isNullOrEmpty(licenseId)) {
        return
      }
      template.setBackgroundColor('#000000')
      template.setBackgroundOpacity('0')
      template.setDescription('')
      template.setLoadingYn('N')
      template.setIconYn('N')
      let curPage = getCurrentPages()[0]
      console.log('curPage1', curPage)
      let that = this.data._customQuanData.pageRef
      console.log('curPage2', that)
      // const that = curPage;
      // that.__route__ = "views/coupon/mycoupon/details";
      curPage.route = 'views/coupon/mycoupon/details'
      that.route = 'views/coupon/mycoupon/details'
      that.__route__ = 'views/coupon/mycoupon/details'

      var param = {
        app: that,
        appId: getApp().globalData.appId, //this.data.appId,
        regionCode: template.REGION_CODE_TYPE.CHINA,
        languageCode: template.LANGUAGE_CODE_TYPE.CHINESE,
        licenseId: licenseId,
        userCode: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName), //客户会员体系的顾客固有编号
        merchantCode: '',
        authKey: '',
        extData: {
          type: 'DPS', //SPM,DPS
          service: 'COUPON',
          price: 0,
        },
      }
      console.log('param', param)
      template.showEchossCertificationPage(param, function(errorCode, errorMessage) {
        console.log('initError: ' + errorMessage + '(' + errorCode + ')')
      })
    },
    initCkit: function() {
      let postData = {},
        that = this
      common.invokeAPI(
        echossApi + '/Echoss/EchossConfig/v1/GetMallEchossConfig',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          method: 'Get',
          noHeader: true,
          successCallback: function(res) {
            console.log('successCallback', res)
            if (res.m == 1 && res.d.IsOpen == true && res.d.LicenseID != null) {
              that.callCkitPage(res.d.LicenseID)
              that.data.licenseID = res.d.LicenseID
            } else {
            }
          },
          errorCallback: function(res) {
            console.log('errorCallback', res)
          },
        },
      )
    },
    //获取窗口信息
    GetPopInfo(ruleno, businessIDList) {
      let _this = this,
        postData = {
          MallID: getApp().globalData.mallId,
          RuleNo: ruleno,
          BusinessIDList: businessIDList,
        }
      common.invokeAPI(apiDomain + '/CouponInfo/GetInfoGroup', postData, {
        successCallback: res => {
          console.log('获取窗口信息/CouponInfo/GetInfoGroup', res)
          let result = {}
          if (res.d != null) {
            let list = res.d
            result = list.length > 0 ? list[0] : {}
          }

          this.openCodePop(result)
        },
        errorCallback: function(res) {
          console.log('获取窗口信息/CouponInfo/GetInfoGroup', res)
          this.openCodePop()
        },
      })
    },
    formatVCode: function(str) {
      return str.replace(/\s/g, '').replace(/(.{4})/g, '$1 ')
    },
    //开启码弹窗,查看券码左右切换列表
    showCodePop(e) {
      let ruleno = e.currentTarget.dataset.ruleno,
        res = this.data.quanListData[e.currentTarget.dataset.index],
        BusinessIDList = this.data._customQuanData.BusinessIDList || []
      //this.openCodePop(res)
      if (this.data.isShowCodePop) {
        return
      }
      this.data.isShowCodePop = true
      wx.showLoading({
        title: '',
        mask: true,
      })
      this.GetPopInfo(ruleno, BusinessIDList)
    },
    openCodePop(res) {
      // console.log('this.data.quanListData[e.currentTarget.dataset.index]', this.data.quanListData[e.currentTarget.dataset.index])

      if (res == undefined) {
        wx.hideLoading()
        this.data.isShowCodePop = false
        return
      }

      let that = this,
        isEchoss = res.IsAllApplyBusiness || (res.ApplyChannelList != null && res.ApplyChannelList.length > 0 && this.inArray(res.ApplyChannelList, 25))
      res.isEchoss = isEchoss
      if (this.data.isLogin && isEchoss) {
        //this.initCkit()
      }

      // res.ShowType = 5
      // res.OperationTips = '测试提示信息'
      // res.UseButton = {
      //   UseButtonUrl:'www.baidu.com',
      //   UseButtonName: '去百度'
      // }
      res.isShowVCode = res.ShowType == 1 || res.ShowType == 2 || res.ShowType == 3 || res.ShowType == 4

      //商户logo处理
      res.LogoList = that.GetLogo(res)

      //res.ShowType = 2;
      res.GetInfoGroupCouponList.forEach(function(item, index) {
        if (res.ShowType == 1 || res.ShowType == 4) {
          res.GetInfoGroupCouponList[index].ercodeUrl = QRCode.drawImg(item.VCode, {
            typeNumber: 4,
            errorCorrectLevel: 'M',
            size: qrcodeWidth,
          })
        } else if (res.ShowType == 2 || res.ShowType == 3) {
          if (item.VCode > 29) {
            res.GetInfoGroupCouponList[index].ercodeUrl = `${home_mDomain}/service/CreateBarCode?code=${item.VCode}&w=540&h=178`
          } else {
            res.GetInfoGroupCouponList[index].ercodeUrl = `${home_mDomain}/service/CreateBarCode?code=${item.VCode}&w=460&h=152`
          }
          //wx_barcode.barcode(`barcode_${index}`, item.VCode, qrcodeWidth_1, qrcodeHeight);
        }

        item.VCodeShow = that.formatVCode(item.VCode)

        res.GetInfoGroupCouponList[index].hiddenCopyBtn = true
        res.GetInfoGroupCouponList[index].IsPwdForVerify = res.IsPwdForVerify || false
        res.GetInfoGroupCouponList[index].IsPartTimeUse = res.IsPartTimeUse || false
        res.GetInfoGroupCouponList[index].IsParkCoupon = res.Type == 5

        if (item.State == 3) {
          //暂未生效
          var now = new Date()
          var enableTime = new Date(item.EnableTime)
          if (now < enableTime) {
            res.GetInfoGroupCouponList[index].showStatus = 6
            res.GetInfoGroupCouponList[index].showStatusMask = true
            res.GetInfoGroupCouponList[index].IsPwdForVerify = false
            res.GetInfoGroupCouponList[index].IsParkCoupon = false
          }
        } else if (item.State == 2 && item.UseState == 3) {
          res.GetInfoGroupCouponList[index].showStatus = 4
          res.GetInfoGroupCouponList[index].showStatusMask = true
          res.GetInfoGroupCouponList[index].IsPwdForVerify = false
          res.GetInfoGroupCouponList[index].IsParkCoupon = false
        }

        if (item.UseState == 1) {
          res.GetInfoGroupCouponList[index].IsPwdForVerify = false
          res.GetInfoGroupCouponList[index].IsParkCoupon = false
          if (item.State == 3) {
            res.GetInfoGroupCouponList[index].showStatus = 9
            res.GetInfoGroupCouponList[index].showStatusMask = true
          }
        } else if (item.UseState == 2) {
          res.GetInfoGroupCouponList[index].showStatus = 2
          res.GetInfoGroupCouponList[index].showStatusMask = true
          res.GetInfoGroupCouponList[index].IsPwdForVerify = false
          res.GetInfoGroupCouponList[index].IsParkCoupon = false
        } else if (item.UseState == 5) {
          res.GetInfoGroupCouponList[index].showStatus = 5
          res.GetInfoGroupCouponList[index].showStatusMask = true
          res.GetInfoGroupCouponList[index].IsPwdForVerify = false
          res.GetInfoGroupCouponList[index].IsParkCoupon = false
        }
      })

      //特定券类型添加描述字段
      let descObj = that.GetRightDesc(res)
      res.isSupportMulti = descObj.isSupportMulti
      res.isShowRight = descObj.isShowRight
      res.text = descObj.text
      res.unit = descObj.unit
      res.toastType = 2
      console.log('showCodePop', res)
      wx.hideLoading()
      this.data.isShowCodePop = false
      res.isRealyOnlyShowQuanToast = this.data.isRealyOnlyShowQuanToast
      if (this.data.isnewToast) {
        if (this.data.isOnlyQuanToast && this.data.isRealyOnlyShowQuanToast) {
          this.triggerEvent('onlyShowQuanCodeToast', res)
        } else {
          this.triggerEvent('showToastCopon', res)
        }
      } else {
        this.setData({
          quanCodeData: res,
          hiddenQuanModal: false,
          currentItemIdx: 0,
          hiddenTip: false,
        })
        // 券核销依据定位限制核销范围
        if (res.IsUseDist) {
          // showTypeLimit置为null
          this.setData({
            showTypeLimit: null,
          })
          that.limitUseByLocation()
        }
      }
      // setTimeout(function(){
      //   res.GetInfoGroupCouponList.forEach(function (item, index) {
      //     wx_barcode.barcode(`barcode_0`, item.VCode, qrcodeWidth_1, qrcodeHeight);
      //   });
      // },2000);
      // this.setData({
      //   quanCodeData: res,
      //   hiddenQuanModal: false,
      // })
    },

    // 券核销依据定位限制核销范围
    limitUseByLocation() {
      const that = this
      common.getLocation({
        type: 'wgs84',
        compFunc: function(res) {
          console.log('getLocation  1', res)
          if (res.errMsg == 'getLocation:ok') {
            that.limitUseByLocationCheck(res)
          } else if (res.errMsg.includes('getLocation:fail 频繁调用会增加电量损耗')) {
            const res = wx.getStorageSync('userLocation')
            if (res) {
              that.limitUseByLocationCheck(res)
            } else {
              that.setData({
                showTypeLimit: 1, // 显示用户未授权获取地理位置
              })
              wx.showToast({
                title: '请开启定位，并于一分钟后重试',
                icon: 'none',
                duration: 2000,
              })
            }
          } else {
            that.setData({
              showTypeLimit: 1, // 显示用户未授权获取地理位置
            })
            wx.showToast({
              title: '请开启定位，并于一分钟后重试',
              icon: 'none',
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
        apiDomain + '/CouponCheck/CheckUseDist',
        {
          MallID: getApp().globalData.mallId,
          Loc: {
            Longitude: res.longitude,
            Latitude: res.latitude,
          },
          VCodeList: details.quanCodeData.GetInfoGroupCouponList.map(item => {
            return item.VCode
          }),
        },
        {
          successCallback: function(res) {
            if (res.d != null) {
              that.setData({
                showTypeLimit: 2, // 显示用户授权了获取地理位置
              })
              details.quanCodeData.GetInfoGroupCouponList.forEach(item => {
                res.d.CheckUseDistList.forEach(jtem => {
                  if (item.VCode === jtem.VCode) {
                    item.checkPass = jtem.CheckOK
                  }
                })
              })
              that.setData({
                quanCodeData: details.quanCodeData,
              })
            }
          },
        },
      )
    },

    //获取icon class 或者 名称
    getIconName(type, isClassName = true, PlatformType = 1) {
      let className = '',
        DescName = ''
      switch (type) {
        case 1:
          className = 'ptag-2'
          DescName = '代金券'
          break
        case 2:
          className = 'ptag-3'
          DescName = '折扣券'
          break
        case 3:
          className = 'ptag-1'
          DescName = '兑换券'
          break
        case 4:
          className = 'ptag-5'
          DescName = '优惠券'
          break
        case 5:
          className = 'ptag-6'
          DescName = '停车券'
          break
        case 7:
          className = 'ptag-4'
          DescName = '入场券'
          break
        default:
          break
      }
      if (PlatformType == 3) {
        className = 'ptag-11'
      }
      if (PlatformType == 6) {
        className = 'ptag-12'
      }
      return isClassName ? className : DescName
    },
    //显示详情弹窗
    showDetails(e) {
      if (this.data.isnewToast) {
        this.triggerEvent('showQuanToast', { id: e.currentTarget.dataset.id, toastType: 1, quanExtData: e.currentTarget.dataset.item })
      } else {
        this.GetRuleTemplate(e.currentTarget.dataset.id, e.currentTarget.dataset.promotion)
      }
    },
    //关闭详情弹窗
    btnConfirm() {
      this.setData({
        hiddenDetailModal: true,
      })
    },
    // 领取券
    getQuan(e) {
      if (e.currentTarget.dataset.disabled) return
      this.triggerEvent('getQuan', {})
    },
    // 显示复制券按钮
    showCopyBtn() {
      this.setData({
        ['quanCodeData.GetInfoGroupCouponList[' + this.data.currentItemIdx + '].hiddenCopyBtn']: false,
      })
    },
    // 复制订单号
    copyVcode(e) {
      const that = this
      wx.setClipboardData({
        data: e.currentTarget.dataset.code,
        success: res => {
          this.setData({
            ['quanCodeData.GetInfoGroupCouponList[' + this.data.currentItemIdx + '].hiddenCopyBtn']: true,
          })
        },
      })
    },
    preventTouchMove() {
      return
    },
    // 口令输入
    commandInput(e) {
      let idx = e.currentTarget.dataset.index,
        Tempdata = this.data.quanCodeData,
        val = e.detail.value
      Tempdata.GetInfoGroupCouponList.forEach((item, index) => {
        if (index == idx) {
          if (val != '') {
            Tempdata.GetInfoGroupCouponList[index].active = true
          } else {
            Tempdata.GetInfoGroupCouponList[index].active = false
          }
          Tempdata.GetInfoGroupCouponList[index].commandVal = val
        }
      })
      this.setData({
        quanCodeData: Tempdata,
      })
    },
    cfCode(e) {
      console.log(e)
      let index = e.currentTarget.dataset.index,
        Tempdata = this.data.quanCodeData,
        commandVal = Tempdata.GetInfoGroupCouponList[index].commandVal,
        active = Tempdata.GetInfoGroupCouponList[index].active
      if (commandVal == '' || !active) {
        return
      }
      let vcode = Tempdata.GetInfoGroupCouponList[index].VCode
      this.PwdForVerify(vcode, commandVal)
    },
    //口令核销
    PwdForVerify: function(vcode, commandVal) {
      let that = this,
        details = that.data,
        $mid = getApp().globalData.mallId
      if (details.isClick) {
        return
      }

      that.maskStatusChage(true, 8)
      details.isClick = true

      let postData = {}
      postData.vcode = vcode
      postData.pwd = commandVal
      postData.mallID = $mid
      postData.ChangeChannel = that.data._type
      common.invokeAPI(apiDomain + '/mycoupon/PasswordVerification', postData, {
        successCallback: function(res) {
          details.isClick = false
          if (res != null) {
            //核销成功
            that.maskStatusChage(true, 1)
            // that.setData({
            //   showStatusMask: true,
            //   showStatus: 1
            // })
            common.showToast('核销成功')
          }
        },
        errorCallback: function(res) {
          details.isClick = false

          let failReson = ''
          if (res == undefined && res.m == undefined) {
            //common.showToast('核销失败')
            failReson = '核销失败'
            that.maskStatusChage(true, 7, failReson)
            return
          }
          switch (res.m) {
            //判断是否启用啦口令核销功能，而手机没有通过验证
            case 29:
              //跳转到登录页面
              common.goAuthPage(encodeURIComponent(that.pageUrl))
              return
            case 634:
              //common.showToast('口令核销功能已关闭')
              //return
              failReson = '口令核销功能已关闭'
              break
            default:
              // common.showToast(res.e)
              // return
              failReson = res.e
              break
          }
          that.maskStatusChage(true, 7, failReson)
        },
      })
    },
    maskStatusChage(showStatusMask, showStatus, failReson) {
      this.data.quanCodeData.GetInfoGroupCouponList[this.data.currentItemIdx]['showStatusMask'] = showStatusMask || false
      this.data.quanCodeData.GetInfoGroupCouponList[this.data.currentItemIdx]['showStatus'] = showStatus || 0
      this.data.quanCodeData.GetInfoGroupCouponList[this.data.currentItemIdx]['failReson'] = failReson || ''
      if (showStatus == 1) {
        this.data.quanCodeData.GetInfoGroupCouponList[this.data.currentItemIdx]['IsPwdForVerify'] = false
      }
      this.setData({
        quanCodeData: this.data.quanCodeData,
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
            // this.callCkitPage(this.data.licenseID);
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
    //关闭绑定上手机号弹框并刷新当前页面
    closeBindMobile() {
      console.log('closeBindMobile')
      this.CheckMobileAuth()
    },
    bindPhone(e) {
      this.setData({
        isMobileShow: true,
      })
      //跳转到绑定手机号码页面
      // common.goRoutePage(
      //   bindmobile_url + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + encodeURIComponent(this.data._customQuanData.pageUrl || '')
      // )
    }, //阻止滚动的空函数
    preventTouchMove() {},
    initHeight() {
      wx.createSelectorQuery()
        .in(this)
        .select('#contentID')
        .boundingClientRect()
        .exec(res => {
          if (res[0] == null) return
          wx.createSelectorQuery()
            .in(this)
            .select('#headerID')
            .boundingClientRect()
            .exec(res1 => {
              if (res1[0] == null) return
              wx.createSelectorQuery()
                .in(this)
                .select('#footerID')
                .boundingClientRect()
                .exec(res2 => {
                  if (res2[0] == null) return
                  this.setData({
                    scrollHeight: res[0].height - res1[0].height - res2[0].height,
                  })
                })
            })
        })
    },
    GetWeekInfo(num) {
      let str = ''
      switch (num) {
        case 1:
          str = '周一'
          break
        case 2:
          str = '周二'
          break
        case 3:
          str = '周三'
          break
        case 4:
          str = '周四'
          break
        case 5:
          str = '周五'
          break
        case 6:
          str = '周六'
          break
        case 7:
          str = '周日'
          break
        default:
          str = '周一'
          break
      }
      return str
    },
    GetWeekNum(str) {
      let tmpnewchar = -1
      switch (str + '') {
        case '零':
          tmpnewchar = 0
          break
        case '一':
          tmpnewchar = 1
          break
        case '二':
          tmpnewchar = 2
          break
        case '三':
          tmpnewchar = 3
          break
        case '四':
          tmpnewchar = 4
          break
        case '五':
          tmpnewchar = 5
          break
        case '六':
          tmpnewchar = 6
          break
        case '七':
          tmpnewchar = 7
          break
        case '八':
          tmpnewchar = 8
          break
        case '九':
          tmpnewchar = 9
          break
      }
      return tmpnewchar
    },
    GetTime(str) {
      let _str = str || ''
      if (_str == '' || _str.split(':').length < 2) {
        return _str
      }
      return `${_str.split(':')[0]}:${_str.split(':')[1]}`
    },
  },
})
