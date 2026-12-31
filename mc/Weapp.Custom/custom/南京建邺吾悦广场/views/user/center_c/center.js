// views/user/center/center.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const centerUtil = require('/centerPageData.js')
import { getGroupCardRights, getCurrentUpgradeDifference, getUserAndMallCard, getMallExtentionConfig, getInternalEmployee } from '../../../extra/apis/vip'
import { getMyCouponTotal } from '../../../extra/apis/coupons/coupons'

const templateMaping = [
  {
    key: 101,
    value: 'userInfo',
    convert: function (res) {
      // console.log('222222'+JSON.stringify(res));
      res.jifen = getApp().globalData.jifen
      let mUserStyle = res.UserInfoStyle
      let mHasCardBg = res.HasCardBg
      let mBgType = res.BgType
      let mUserBG = ''
      // if (common.isNullOrEmpty(mUserBG)){
      //   mUserBG = null;
      // }
      let mCssUserTopA = mUserStyle == 2 ? 'mine-topA' : ''
      let mCssUserBG = mUserStyle == 2 ? 'mine-hd-bg1' : ''
      mCssUserBG = mUserStyle == 2 ? 'mine-hd-bg1' : ''
      mCssUserBG = (mUserStyle == 1 || mUserStyle == 3) && res._UserInfoBgPhotoUrl ? 'mine-hd-bg1 mine-hd-mask' : mCssUserBG
      let mCssMineHead = res._DisplayBtnCount > 0 ? '' : 'mine-head'
      let mBtn1 = res.ButtonList && res.ButtonList[0] ? res.ButtonList[0] : {}
      let mBtn2 = res.ButtonList && res.ButtonList[1] ? res.ButtonList[1] : {}
      let mBtn3 = res.ButtonList && res.ButtonList[2] ? res.ButtonList[2] : {}
      res.mUserStyle = mUserStyle
      res.mHasCardBg = mHasCardBg
      res.mBgType = mBgType
      res.mUserBG = mUserBG
      res.mCssUserTopA = mCssUserTopA
      res.mCssUserBG = mCssUserBG
      res.mCssMineHead = mCssMineHead
      res.mBtn1 = mBtn1
      res.mBtn2 = mBtn2
      res.mBtn3 = mBtn3
      // 设置和会员卡图标处理
      res.CardIcon = res.CardIcon && `https://i1.mallcoo.cn/${res.CardIcon.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
      res.SetUpIcon = res.SetUpIcon && `https://i1.mallcoo.cn/${res.SetUpIcon.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
      console.log(res)
      // 判断是否有积分这个选项
      res.refreshStatus = false
      res.ButtonList.map(item => {
        if (item.ButtonType == 4 && item.Display) {
          res.refreshStatus = true
        }
      })
      // 按钮宽度
      if (res.UserInfoStyle == 5) {
        var btnNum = 0
        res.ButtonList.map(res => {
          if (res.Display) {
            btnNum++
          }
        })
        if (btnNum == 1) {
          res.btnWidth = '100%'
        } else if (btnNum == 2) {
          res.btnWidth = '50%'
        } else if (btnNum == 3) {
          res.btnWidth = '33%'
        } else {
          res.btnWidth = '25%'
        }
      }
      // 2019年10月25新增样式5背景
      (function () {
        if (res.UserInfoStyle == 5) {
          if (res._UserInfoBgPhotoUrl) {
            res.unbg5 = `background-image:url(${res._UserInfoBgPhotoUrl})`
          } else if (res.BgColor) {
            res.unbg5 = `background-color:${res.BgColor}`
          } else {
            res.unbg5 = ''
          }
          // 处理付费会员信息
          if (res.IsSeniorMember) {
            if (res.SeniorMember.BgPhoto) {
              res.SeniorMember.bgStyle = `background-image:url(${common.formatImgUrl(res.SeniorMember.BgPhoto)})`
            } else if (res.SeniorMember.BgColor) {
              res.SeniorMember.bgStyle = `background-color:${res.SeniorMember.BgColor}`
            }
            // 处理图片
            res.SeniorMember.Content.map(item => {
              if (item.Icon) {
                item.size = getSize(item.Icon)
                item.Icon = common.formatImgUrl(item.Icon)
              } else {
                item.size = { w: 0, h: 0 }
                item.Icon = ''
              }
              item.attr = getAttr(item.Attributes)
              item.subAttr = getAttr(item.SubAttributes)
              item.Attributes.map(item2 => {
                if (item2.Name == 'font-size') {
                  item2.Value = `${item2.Value.replace(/px/g, '') * 2}rpx`
                }
              })
              item.SubAttributes.map(item2 => {
                if (item2.Name == 'font-size') {
                  item2.Value = `${item2.Value.replace(/px/g, '') * 2}rpx`
                }
              })
            })
            // 读取图片的尺寸
            function getSize (str) {
              var obj = {}
              str
                .split('?')[1]
                .split('&')
                .map(item => {
                  let arr = item.split('=')
                  obj[arr[0]] = arr[1]
                })
              return obj
            }
            // 组装属性
            function getAttr (arr) {
              var obj = ''
              arr.map(res => {
                obj += `${res.Name}:${res.Value};`
              })
              return obj
            }
            // 处理文字
            if (res.SeniorMember.LeftIcon) {
              res.SeniorMember.leftSize = getSize(res.SeniorMember.LeftIcon)
              res.SeniorMember.LeftIcon = common.formatImgUrl(res.SeniorMember.LeftIcon)
            } else {
              res.SeniorMember.leftSize = { w: 0, h: 0 }
              res.SeniorMember.LeftIcon = ''
            }
          }
        }
      })()
      return res
    },
  },
  {
    key: 102,
    value: 'userCard',
    convert: function (res) {
      return res
    },
  },
  {
    key: 103,
    value: 'userCardPlus',
    convert: function (res) {
      return res
    },
  },
  {
    key: 14,
    value: 'emplty',
    convert: function (res) {
      return res
    },
  },
  {
    key: 2,
    value: 'ucMenu',
    convert: function (res) {
      let menuItemList = res.MenuItemList
      // console.log(JSON.stringify(res));
      for (var item in menuItemList) {
        if (!common.isNullOrEmpty(menuItemList[item].Photo)) {
          menuItemList[item].Photo = common.formatImgUrl(menuItemList[item].Photo, 92, 92, 3, 100, '_raw')
        } else {
          menuItemList[item].Photo = 'https://res.mallcoo.net/img/noimage1.png'
        }
      }
      return res
    },
  },
  {
    key: 9,
    value: 'row',
    convert: function (data) {
      if (data.TitleBlocks && data.TitleBlocks.length > 0) {
        var block1 = data.TitleBlocks[0]
          ? data.TitleBlocks[0]
          : {
              Styles: {},
            }
        var block2 = data.TitleBlocks[1]
          ? data.TitleBlocks[1]
          : {
              Styles: {},
            }
        var content1 = block1 && block1.Contents && block1.Contents[0] ? block1.Contents[0] : {}
        var content2 = block2 && block2.Contents && block2.Contents[0] ? block2.Contents[0] : {}
        var isCountDown = data.TmplClass == 'temp_title2'
        content1.Title = content1.Title ? content1.Title : ''
        data.block1 = block1
        data.block2 = block2
        data.content1 = content1
        data.content2 = content2
        data.isCountDown = isCountDown
        data.countdownClass = isCountDown ? '' : 'dis_flex'
        data.countDownStyle = isCountDown ? 'display:inline-block;' : ''
      }

      // 图文
      for (var k = 0; k < data.Blocks.length; k++) {
        var block3 = data.Blocks[k]
        var content = block3.Contents && block3.Contents[0] ? block3.Contents[0] : {}
        var width = content.Photo && content.Width ? content.Width : content.DisplayWidth
        var height = content.Photo && content.Height ? content.Height : content.DisplayHeight
        content.calcWidth = width
        content.calcHeight = height
        content.photoSrc = common.formatImgUrl(data.Blocks[k].Contents[0].Photo, width, height, 1, 80, '_raw')
        content.divStyle = `padding-top:${(height / width) * 100}%;`

        if (data.TmplClass == 'temp24' || data.TmplClass == 'temp25') {
          content.divStyle += `width: ${width}rpx;height: ${height}rpx;`
        }
      }

      // 垂直滑动标题
      for (var m = 0; m < data.VDyTitleBlocks.length; m++) {
        var block4 = data.VDyTitleBlocks[m]
        var content = block4.Contents && block4.Contents[0] ? block4.Contents[0] : {}
        var width = content.Width ? content.Width : content.DisplayWidth
        content.divStyle = `width:${width / 2}px`
      }

      for (var m1 = 0; m1 < data.VDyBlocks.length; m1++) {
        var blockM = data.VDyBlocks[m1]
        for (var m2 = 0; m2 < blockM.Contents.length; m2++) {
          var cm = blockM.Contents[m2]
          var width = cm.Photo && cm.Width ? cm.Width : cm.DisplayWidth
          var height = cm.Photo && cm.Height ? cm.Height : cm.DisplayHeight
          blockM.Contents[m2].photoSrc = common.formatImgUrl(cm.Photo, width, height, 1, 28, '_raw')
        }
      }

      // 水平和垂直滑块处理
      for (var n = 0; n < data.DyBlocks.length; n++) {
        var block5 = data.DyBlocks[n]
        var slideItem = block5.Contents

        var itemHeight = slideItem[0]._Height
        var itemWidth = slideItem[0]._Width

        // 找出一个数组中最大的height和width
        for (var t = 0; t < slideItem.length; t++) {
          if (itemHeight < slideItem[t]._Height) {
            itemHeight = slideItem[t]._Height
          }
          if (itemWidth < slideItem[t]._Width) {
            itemWidth = slideItem[t]._Width
          }
        }

        /**
         * 1.设置为水平方向滑动且数据条数大于1的情况下，根据宽高比来计算height的高度,
         *   为实现每次滑动一个的效果copy一遍数据
         * 2.其它情况直接计算高度
         */
        if (block5._SlideCount > 1 && block5._DirectionClass == 'tmpl-slide-horz') {
          var _height = (itemHeight * (750 / block5._SlideCount)) / itemWidth
          if (block5._SlideCount == 3) {
            _height = _height - 19.5 * 2
          } else if (block5._SlideCount == 4) {
            _height = _height - 19 * 2
          }
          block5._HeightStyle = `height:${_height}rpx`
          block5.Contents = slideItem.concat(block5.Contents)
        } else {
          var _height = (itemHeight * (750 - 32 * 2)) / itemWidth
          block5._HeightStyle = `height:${_height}rpx`
        }
      }
      return data
    },
  },
  {
    key: 12,
    value: 'Article',
    convert: function (data) {
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${
        data.BgColor
      } !important;">${common.formatRichText(data.Content)}</div>`
      return data
    },
  },
  {
    key: '吾悦集团-小程序-个人中心-用户组件',
    value: 'centerTop',
    convert: function (data) {
      data.jifen = getApp().globalData.jifen
      return data
    },
  },
  {
    key: '吾悦集团-小程序-个人中心-会员会员卡及会员尊享权益组件',
    value: 'centerVipTop',
    convert: function (data) {
      data.jifen = getApp().globalData.jifen
      return data
    },
  },
]

Page(
  master.build({
    data: {
      userTagList: [],
      ua_page: 'center',
      isFirstIn: true, // 是否首次进入个人中心页面
      isLogin: false,
      globalSetting: {},
      pageJson: [],
      scrollHeight: getApp().globalData.windowHeight,
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      isOpenCheckIn: false,
      setTimeInterval: '',
      // currentBrightness: 0, //当前屏幕亮度,
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      condition: null, // 升级规则
      cardLevel: 0, // 卡等级
      isload: true, // loading
      iscat: false, // 显示联系弹框
      IsCallPhone: false,
      swiperIndex: 0,
      indicatorDots: false,
      autoplay: false,
      showright: false, // 显示弹框
      backgroundValue: 'rgba(255,255,255,0)',
      raidersCard: {},
      cardList: {},
      ruleList: [],
      gradefactor: [],
      scrollleft: 0,
      indexNum: 0,
      isShowRightDetail: false,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      tagList: [],
      bannner: [],
      showTags: false,
      showPoster: false,
      gather: {},
      imgUrl: '',
      qrImg: '',
      gatherContent: [],
      vipSwiperIndex: 0,
      groupCardRights: [],
      currentUpgradeDifference: null, // 当前会员卡升级信息
      vipUserInfo: null,
      wyhyCouponCount: 0,
    },

    // 获取未读消息数、关注品牌数、签到次数
    getNoticeFavoriteAndCheckinCount: function () {
      let self = this
      common.invokeAPI(
        `${self.domain}api/user/user/GetNoticeFavoriteAndCheckinCount`,
        {
          MallId: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (res.d != null) {
              let isOpenCheckIn = res.d.IsOpenCheckin
              var UnReadNoticeCount = res.d.UnReadNoticeCount
              self.setData({
                isOpenCheckIn: isOpenCheckIn,
                UnReadNoticeCount: UnReadNoticeCount,
              })
              let pageJson = self.data.pageJson
              if (pageJson != null) {
                for (var item in pageJson) {
                  if (pageJson[item]) {
                    pageJson[item].isLogin = self.data.isLogin
                  }
                  if (
                    pageJson[item] &&
                    (pageJson[item].PageAsse == 101 ||
                      pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件' ||
                      pageJson[item].Name == '吾悦集团-小程序-个人中心用户信息')
                  ) {
                    pageJson[item].NoticeInfo = res.d
                  }
                }
                self.setData({
                  pageJson: pageJson,
                })
              }
            }
          },
          errorCallback: function (res) {
            // self.showError(res);
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },

    // 新人礼包
    getUserGiftPackage: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        GiftPackageType: 1,
      }
      common.invokeAPI(`${self.domain}api/user/user/GetUserGiftPackage`, postData, {
        successCallback: function (res) {
          if (res.d != null) {
            let giftList = res.d
            for (var item in giftList) {
              if (!giftList[item].IsGet) {
                let url =
                  `${self.domain 
                  }a/hui/${ 
                  getApp().globalData.mallId 
                  }/promotion/detail?id=${ 
                  giftList[item].GiftPackageRefID 
                  }&giftPackageID=${ 
                  giftList[item].GiftPackageID}`
                giftList[item].url = url
              }
            }
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item]) {
                  pageJson[item].isLogin = self.data.isLogin
                }
                if (pageJson[item] && pageJson[item].PageAsse == 102) {
                  pageJson[item].giftList = giftList
                }
              }
              self.setData({
                pageJson: pageJson,
              })
              // console.log(JSON.stringify(self.data.pageJson))
            }
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    // 完善个人资料 礼包
    getUserGiftPackageForMemerInfo: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        GiftPackageType: 2,
      }
      common.invokeAPI(`${self.domain}api/user/user/GetUserGiftPackage`, postData, {
        successCallback: function (res) {
          if (res.d != null) {
            let giftMemerberList = res.d
            for (var item in giftMemerberList) {
              if (!giftMemerberList[item].IsGet) {
                let url =
                  `${self.domain 
                  }a/hui/${ 
                  getApp().globalData.mallId 
                  }/promotion/detail?id=${ 
                  giftMemerberList[item].GiftPackageRefID 
                  }&giftPackageID=${ 
                  giftMemerberList[item].GiftPackageID}`
                giftMemerberList[item].url = url
              }
            }
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item]) {
                  pageJson[item].isLogin = self.data.isLogin
                }
                if (pageJson[item] && pageJson[item].PageAsse == 102) {
                  pageJson[item].giftMemerberList = giftMemerberList
                }
              }
              self.setData({
                pageJson: pageJson,
              })
              // console.log(JSON.stringify(self.data.pageJson))
            }
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    // 关闭礼包
    giftDel: function () {
      this.setData({
        giftHide: true,
      })
    },

    // 关闭完善个人资料礼包
    giftMemerberDel: function () {
      this.setData({
        giftMemerberHide: true,
      })
    },
    selectInterest (e) {
      const index = e.currentTarget.dataset.index
      this.setData({
        [`tagList[${index}].checked`]: !this.data.tagList[index].checked,
      })
    },
    // 我的券包，展示可用券数
    getMyCouponCount: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      common.invokeAPI(`${self.domain}api/user/Coupon/GetMyCouponCount`, postData, {
        successCallback: function (res) {
          let couponCount = res.d
          if (couponCount != null && couponCount > 0) {
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item]) {
                  pageJson[item].isLogin = self.data.isLogin
                }
                if (
                  pageJson[item] &&
                  (pageJson[item].PageAsse == 2 ||
                    pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件' ||
                    pageJson[item].Name == '吾悦集团-小程序-个人中心用户信息')
                ) {
                  pageJson[item].CouponCount = couponCount
                }
              }
              self.setData({
                pageJson: pageJson,
              })
              // console.log(JSON.stringify(pageJson));
            }
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    // 付费会员
    getMemberPlus: function (index) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}a/vip/API/MemberPlus/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd')
            let icon = data.Icon
            let isHaveIcon = true
            let url = data.DescUrl
            let rightUrl = `${self.domain}a/vip/${getApp().globalData.mallId}`
            let rightConfirmUrl = `${self.domain}a/vip/${getApp().globalData.mallId}/order/confirm`
            if (common.isNullOrEmpty(icon)) {
              isHaveIcon = false
            }
            data.DescUrl = url
            data.CurrentDate = currentDate
            data.rightUrl = rightUrl
            data.rightConfirmUrl = rightConfirmUrl
            data.isHaveIcon = isHaveIcon
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              if (index) {
                pageJson[index].MemberPlusInfo = data
                if (pageJson[index].MemberPlusInfo.MemberPlusStatus == 2) {
                  pageJson.map(arrItem => {
                    if (arrItem && arrItem.PageAsse == 101) {
                      if (arrItem.SeniorMember.Content[1].LinkType == 2) {
                        arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[1].LinkUrl
                      } else {
                        // 付费会员首页
                        arrItem.SeniorMember.linkUrl = rightUrl
                      }
                    }
                  })
                } else {
                  pageJson.map(arrItem => {
                    if (arrItem && arrItem.PageAsse == 101) {
                      if (arrItem.SeniorMember.Content[0].LinkType == 2) {
                        arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[0].LinkUrl
                      } else {
                        // 付费会员首页
                        arrItem.SeniorMember.linkUrl = rightUrl
                      }
                    }
                  })
                }
              } else {
                for (var item in pageJson) {
                  if (pageJson[item]) {
                    pageJson[item].isLogin = self.data.isLogin
                  }
                  if (pageJson[item] && pageJson[item].PageAsse == 103) {
                    pageJson[item].MemberPlusInfo = data

                    if (pageJson[item].MemberPlusInfo.MemberPlusStatus == 2) {
                      pageJson.map(arrItem => {
                        if (arrItem && arrItem.PageAsse == 101) {
                          if (arrItem.SeniorMember.Content[1].LinkType == 2) {
                            arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[1].LinkUrl
                          } else {
                            // 付费会员首页
                            arrItem.SeniorMember.linkUrl = rightUrl
                          }
                        }
                      })
                    } else {
                      pageJson.map(arrItem => {
                        if (arrItem && arrItem.PageAsse == 101) {
                          if (arrItem.SeniorMember.Content[0].LinkType == 2) {
                            arrItem.SeniorMember.linkUrl = arrItem.SeniorMember.Content[0].LinkUrl
                          } else {
                            // 付费会员首页
                            arrItem.SeniorMember.linkUrl = rightUrl
                          }
                        }
                      })
                    }
                  }
                }
              }
              self.setData({
                pageJson: pageJson,
              })
            }
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    // 展示二维码、条形码
    getMallCard: function () {
      //
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      // wx.setScreenBrightness({
      //   value: 1,
      // })
      common.invokeAPI(`${self.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let barCode = data.BarCode
            let qrCode = data.QrCode
            let vCode = data.VerificationCode
            let refreshTime = data.RefreshTime
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            let cardNo = data.CardNo
            let cardTitle = data.CardTitle
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }
            let codeJson = self.data.codeJson
            codeJson.barCodeUrl = barCodeUrl
            codeJson.qrCodeUrl = qrCodeUrl
            codeJson.codeHide = false
            codeJson.cardNo = cardNo
            codeJson.cardTitle = cardTitle

            self.setData({
              codeJson: codeJson,
            })
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    gotoLogin: function () {
      let url = this.data.urlJson.redirect
      common.goAuthPage(url)
    },

    gotoUserInfo: function () {
      let isLogin = this.data.isLogin
      let userinfoUrl = this.data.urlJson.userinfoUrl
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },

    // 关闭二维码，条形码
    codeClose: function () {
      let codeJson = this.data.codeJson
      // let currentBrightness = this.data.currentBrightness;
      // console.log("currentBrightness = " + currentBrightness)
      // wx.setScreenBrightness({
      // value: currentBrightness
      // })
      codeJson.codeHide = true
      this.setData({
        codeJson: codeJson,
      })
    },

    showError: function (res) {
      wx.showModal({
        content: res.e,
        showCancel: false,
      })
    },
    // 处理数字
    formatCount: function (num) {
      return num > 1e5 ? `${parseInt((num / 1e4).toFixed(2))}W` : num
    },
    // 获取会员卡级列表,此处等同于获取幸福值卡级列表
    getMallCardList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetMemberCardConfig`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var result = res.d
            if (result.length > 0) {
              for (var i = 0; i < result.length; i++) {
                var data = result[i]
                data.CardPhoto = common.formatImgUrl(data.Photo, 582, 320, 3, 80, '_raw')
              }
            }
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心幸福值模块') {
                  pageJson[item].cardList = result
                }
              }
              self.setData({
                pageJson: pageJson,
              })
            }
          }
        },
      })
    },
    getWbValueData () {
      const postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/customv2/WuYue/HappinessDetail`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d) {
            let happinesses = res.d.happinesses
            const happinessValue = res.d.happinessValue
            const curLevelId = res.d.cardTypeID
            const pageJson = this.data.pageJson
            let currentCardIndex = 0

            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心幸福值模块') {
                  pageJson[item].wbValue = happinessValue

                  let innerCardIndex = happinesses.findIndex(item => item.cardTypeID == curLevelId && !item.isUpAndDownGrade) // 是否是内部卡,针对内部卡做特殊处理
                  if (innerCardIndex >= 0) {
                    let innerCard = happinesses[innerCardIndex]
                    innerCard.originIndex = innerCardIndex
                    innerCard.isCurrentLevel = true
                    happinesses = [].concat(innerCard)
                  } else {
                    happinesses = happinesses.filter(item => item.isUpAndDownGrade) // 去除内部卡
                    happinesses.forEach((item, index) => {
                      // 处理权益列表数据
                      if (item.happinessRights && item.happinessRights.length > 0) {
                        item.happinessRights.forEach(subitem => {
                          subitem.icon = common.formatImgUrl(subitem.icon)
                        })
                      }
                      // 当前等级
                      if (item.cardTypeID == curLevelId) {
                        item.isCurrentLevel = true
                        currentCardIndex = index // 当前等级卡片index
                      }
                      // 进度条比例
                      item.percent = (happinessValue / item.maxHappinessValue) * 100
                      item.percent = item.percent > 100 ? 101 : item.percent
                    })
                  }

                  pageJson[item].currentCardIndex = currentCardIndex
                  pageJson[item].wbList = happinesses
                } else if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心用户信息') {
                  pageJson[item].wbValue = this.formatCount(happinessValue)
                }
              }
              this.setData({
                pageJson: pageJson,
              })
            }
          }
        },
        errorCallback: err => {},
      })
    },
    // 幸福值卡片切换
    cardChange (val) {
      const index = val.detail.current
      const pageJson = this.data.pageJson
      if (pageJson != null) {
        for (var item in pageJson) {
          if (
            pageJson[item] &&
            (pageJson[item].Name == '吾悦集团-小程序-个人中心幸福值模块' || pageJson[item].Name == '吾悦集团-小程序-个人中心用户卡级展示')
          ) {
            pageJson[item].currentCardIndex = index
          }
        }
        this.setData({
          pageJson: pageJson,
        })
      }
    },
    // 展示权益弹窗
    showRightDeatil (item) {
      const data = item.currentTarget.dataset.obj
      this.setData({
        isShowRightDetail: true,
        rightDeatilData: data,
      })
    },
    // 用户和会员卡信息
    getUserAndMallCard: function (isRefresh) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/custom/Common/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let info = res.d
            // 2019-10-25新增样式5积分转换
            info.Bonus2 = (function () {
              if (info.Bonus > 9999) {
                return info.Bonus > 1000000 ? '100w+' : `${parseInt((info.Bonus / 10000) * 10) / 10}w`
              }
              return info.Bonus
            })()
            let sex = ''
            if (info.Gender == 1) {
              sex = '男士'
            } else if (info.Gender == 2) {
              sex = '女士'
            }
            let userinfoUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
            let noticelistUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
            let favourlistUrl = `${self.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList?` // 跳转链接
            let syncErrCode = info.SyncErrCode
            let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard
            let avatar = self.data.userAvatarUrl ? self.data.userAvatarUrl : info.Avatar
            info.Sex = sex
            if (!common.isNullOrEmpty(avatar) && self.data.isLogin) {
              info.Avatar = `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')}`
              ;+')'
              info.AvatarUrl = common.getAvatar(avatar, 164, 164, 1, 100, '_raw')
              info.mAvatar = info.Avatar
            } else {
              info.Avatar = `background-image:url(${getApp().globalData.defaultImgUrl})`
              info.AvatarUrl = getApp().globalData.defaultImgUrl
              info.mAvatar = info.Avatar
            }
            info.NickName = self.data.userNickName ? self.data.userNickName : info.NickName
            info.userinfoUrl = userinfoUrl
            info.noticelistUrl = noticelistUrl
            info.favourlistUrl = favourlistUrl
            self.setData({
              syncErrCode: syncErrCode,
              isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard,
            })
            if (info.SyncState == 2) {
              // 会员卡图片
              let imgUserCard = info.CardPhoto
              if (!common.isNullOrEmpty(imgUserCard)) {
                imgUserCard = common.formatImgUrl(imgUserCard, 760, 468, 0, 100, '_raw')
              } else {
                imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 710, 420, 0, 100, '_raw')
              }
              info.CardPhoto = imgUserCard
              // 会员卡号
              let cardNo = info.CardNo
              let cardnoArr = cardNo.split('')
              let cardnoformat = ''
              for (let i = 0; i < cardnoArr.length; i++) {
                if ((i + 1) % 4 != 0) {
                  if (cardnoArr.length > i) {
                    cardnoformat += cardnoArr[i]
                  }
                } else {
                  if (cardnoArr.length > i) {
                    cardnoformat += `${cardnoArr[i]} `
                  }
                }
              }
              info.CardNo = cardnoformat
              let codeJson = self.data.codeJson
              codeJson.cardNo = cardnoformat
              codeJson.cardTitle = info.CardTitle
              var redirect = `${self.domain}a/user/${getApp().globalData.mallId}/center`
              self.setData({
                codeJson: codeJson,
                cardNo: cardNo,
                'urlJson.ccUrl':
                  `${self.domain 
                  }a/user/${ 
                  getApp().globalData.mallId 
                  }/changecard?_type=changecard&cardNo=${ 
                  cardNo 
                  }&redirectUrl=${ 
                  encodeURIComponent(redirect)}`,
              })
            }
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item]) {
                  pageJson[item].isLogin = self.data.isLogin
                }
                if (
                  pageJson[item] &&
                  (pageJson[item].PageAsse == 101 ||
                    pageJson[item].PageAsse == 102 ||
                    pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件' ||
                    pageJson[item].Name == '吾悦集团-小程序-个人中心用户信息')
                ) {
                  if (
                    pageJson[item].PageAsse == 101 ||
                    pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件' ||
                    pageJson[item].Name == '吾悦集团-小程序-个人中心用户信息'
                  ) {
                    let userInfoStyle = pageJson[item].UserInfoStyle
                    if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && self.data.isLogin) {
                      info.Avatar = `background-image:url(${common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')}`
                      ;+')'
                      info.AvatarUrl = common.getAvatar(avatar, 164, 164, 1, 100, '_raw')
                      info.mAvatar = info.Avatar
                    }
                    let mUserBG = ''
                    if (!common.isNullOrEmpty(pageJson[item]._UserInfoBgPhotoUrl)) {
                      mUserBG = common.formatImgUrl(pageJson[item]._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw')
                    }
                    if (pageJson[item].HasCardBg && info.CardNo) {
                      mUserBG = info.CardPhoto
                    }
                    if (!common.isNullOrEmpty(mUserBG)) {
                      pageJson[item].mCssUserBG = 'mine-hd-bg1 mine-hd-mask'
                      if (pageJson[item].mUserStyle == 2) {
                        pageJson[item].mCssUserBG = 'mine-hd-bg1'
                      }
                    }
                    pageJson[item].mUserBG = mUserBG
                    if (pageJson[item].mUserStyle == 3 || pageJson[item].mUserStyle == 4 || pageJson[item].mUserStyle == 5) {
                      self.getMemberPlus(item)
                    }
                  }
                  if (isRefresh && pageJson[item].UserInfo) {
                    info.CardTitle = pageJson[item].UserInfo.CardTitle
                    info.Bonus = pageJson[item].UserInfo.Bonus
                    info.CardLevel = pageJson[item].UserInfo.CardLevel
                    info.TelNum = pageJson[item].UserInfo.TelNum
                    self.getMallCardUpCondition() // 刷新增加刷新升级进度 2020。6。28
                  }
                  if (info.CardPhoto) {
                    info.CardPhotoUrl = common.formatImgUrl(info.CardPhoto, 760, 468, 3, 0, '_raw')
                  }
                  pageJson[item].UserInfo = info
                  // 黑卡时
                  if (info.CardLevel == 4) {
                    self.GetUserTagByUserID()
                  }
                  // 2019年10月25新增样式5背景
                  (function () {
                    if (pageJson[item].UserInfoStyle == 5) {
                      if (pageJson[item].HasCardBg && pageJson[item].UserInfo.CardPhoto) {
                        // 使用卡片的背景
                        pageJson[item].bg5 = `background-image:url(${pageJson[item].UserInfo.CardPhoto})`
                      } else if (pageJson[item]._UserInfoBgPhotoUrl) {
                        pageJson[item].bg5 = `background-image:url(${pageJson[item]._UserInfoBgPhotoUrl})`
                      } else if (pageJson[item].BgColor) {
                        pageJson[item].bg5 = `background-color:${pageJson[item].BgColor}`
                      } else {
                        pageJson[item].bg5 = ''
                      }
                    }
                  })()
                }
              }

              self.setData({
                pageJson: pageJson,
                UserInfo: info,
              })
            }
          }
        },
        errorCallback: function (res) {
          // self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    /**
     * 获取会员标签信息
     */
    GetUserTagByUserID: function () {
      var self = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/BFC/GetUserTagByUserID`, postData, {
        successCallback (res) {
          let pageJson = self.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item]) {
                pageJson[item].isLogin = self.data.isLogin
              }
              if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件') {
                if (!common.isNullOrEmpty(res.d.TagTitle)) {
                  var icon = common.formatImgUrl(res.d.Photo, 480, 654)
                  // pageJson[item].UserInfo.cardTitle = res.d.TagTitle
                  pageJson[item].UserInfo.tagTitle = res.d.TagTitle
                  pageJson[item].UserInfo.tagTelNum = res.d.TelNum
                  pageJson[item].UserInfo.tagTelPhoto = icon
                }
              }
            }
            self.setData({
              pageJson: pageJson,
            })
          }
        },
        errorCallback (err) {},
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      // this.getUserPageJson();
    },
    autologinCallback () {
      if (common.isLogin()) {
        this.getInternalEmployee()
      }
    },
    /*  获取内部标签 */
    getInternalEmployee () {
      getInternalEmployee().then(res => {
        if (res.d) {
          this.setData({
            userTagList: res.d,
          })
        }
      })
    },
    pageScroll (e) {
      let scrollTop = e.detail.scrollTop
      let opacity = (scrollTop / 44) * 0.2
      let backgroundValue = `rgba(255, 255, 255,${opacity})`
      const height = this.data.navigationBarHeight

      if (scrollTop >= height) {
        this.setData({
          backgroundValue: 'rgba(255, 255, 255, 1)',
        })
      } else {
        this.setData({
          backgroundValue: 'rgba(255, 255, 255, 0)',
        })
      }

      // if (opacity >= 2) {
      //   this.setData({
      //     backgroundValue
      //   })
      // }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      let self = this
      // let currentBrightness = wx.getScreenBrightness({
      //   success: function(res) {
      //     self.setData({
      //       currentBrightness: res.value
      //     })
      //   }
      // })
      let isLogin = common.isLogin()
      this.setData({
        isLogin: isLogin,
      })
      this.getMallExtentionConfig(
        {
          MallID: 10000,
          ConfigKey: 'JYXCWY_CustomRights',
        },
        this.initUrl
      )
      this.getUserPageJson()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      // let codeHide = this.data.codeJson.codeHide;
      // if (!codeHide) {
      //   wx.setScreenBrightness({
      //     value: 1,
      //   })
      // }

      // 展示升级弹窗
      // this.selectComponent("#upgrade-alert").showUpgradeAlert();

      if (this.data.IsCallPhone) {
        this.setData({
          IsCallPhone: false,
        })
        return
      }
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      let isLogin = this.data.isLogin
      if (isLogin) {
        let data = this.data.pageJson
        this.getUserAndMallCard()
        for (var item in data) {
          if (data[item]) {
            if (data[item].PageAsse == 101) {
              this.getNoticeFavoriteAndCheckinCount()
            } else if (data[item].PageAsse == 102) {
              this.getUserGiftPackage()
              this.getUserGiftPackageForMemerInfo()
            } else if (data[item].PageAsse == 103) {
              this.getMemberPlus()
            } else if (data[item].PageAsse == 2) {
              this.getMyCouponCount()
            } else if (data[item] && data[item].Name == '吾悦集团-小程序-个人中心-用户组件') {
              this.getMyCouponCount()
              this.getMallCardUpCondition()
              this.getMallCardLevel()
              this.getNoticeFavoriteAndCheckinCount()
              this.UpgradeDifference()
              this.HierarchicalPrivilege()
              const showLabel = wx.getStorageSync('isShowLabel')
              if (showLabel) {
                // 如果已经弹过了  就不在弹出了
                this.setData({
                  showTags: false,
                })
              } else {
                this.setData({
                  showTags: true,
                })
                this._getTags()
              }
            } else if (data[item] && data[item].Name == '吾悦集团-小程序-个人中心-会员会员卡及会员尊享权益组件') {
              // 获取用户当前卡级升级信息
              this.getCurrentUpgradeDifference()
              // 获取会员卡详情列表信息
              this.getGroupCardRights()
              // 获取用户优惠券统计
              this.getMyCouponTotal()
            }
          }
        }
      }
    },
    closecallback () {
      this.setData({
        isAddminiShow: false,
      })
    },
    addMini: function () {
      // 小程序收藏指引
      let scene = this.data.scene
      let nowTime = Date.now()
      if (scene != 1001 && scene != 1089 && scene != 1103 && scene != 1104) {
        let addMiniTime = common.getCookie('_addMiniTime')
        if (common.isNullOrEmpty(addMiniTime)) {
          this.setData({
            isAddminiShow: true,
          })
          common.setCookie('_addMiniTime', nowTime)
        } else {
          let timeDiff = (nowTime - addMiniTime) / 1000 / 3600 / 24
          console.log(`timeDiff = ${timeDiff}`)
          // 未收藏小程序7天提醒一次
          if (timeDiff > 7) {
            this.setData({
              isAddminiShow: true,
            })
            common.setCookie('_addMiniTime', nowTime)
          }
        }
      } else {
        common.setCookie('_addMiniTime', nowTime)
      }
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      // let currentBrightness = this.data.currentBrightness;
      // wx.setScreenBrightness({
      //   value: currentBrightness,
      // })
      this.setData({
        isFirstIn: true,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      console.log('onHide')
      // let currentBrightness = this.data.currentBrightness;
      // wx.setScreenBrightness({
      //   value: currentBrightness,
      // })
    },

    // 刷新会员卡
    refresh: function () {
      var intervalStarted = this.data.intervalStarted
      if (intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      this.getUserAndMallCard()
      var time = 30
      var self = this
      var setTimeInterval = setInterval(function () {
        self.setData({
          countdown: `${time}s`,
        })
        time--
        if (time <= 0) {
          clearInterval(self.data.setTimeInterval)
          self.setData({
            countdown: '刷新',
            intervalStarted: false,
          })
        }
      }, 1000)
      this.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    // 重新绑卡
    reOpenCard: function () {
      let syncErrCode = this.data.syncErrCode
      let isNotFillFieldForReCreateMallCard = this.data.isNotFillFieldForReCreateMallCard
      if (syncErrCode == 7) {
        // 开卡超时
      } else {
        if (isNotFillFieldForReCreateMallCard) {
          // 如果是绑卡，则 直接重置开卡任务，无需进开卡字段页面
        } else {
          let reOpenCardUrl = `${this.domain}a/user/${getApp().globalData.mallId}/reopencard?redirectUrl=${encodeURIComponent(redirect)}`
          common.goRoutePage(reOpenCardUrl)
        }
      }
    },

    // 重新开卡
    reCreateMallcard: function () {
      var postData = {
        MallId: getApp().globalData.mallId,
        GiftPackageType: 1,
      }
      common.invokeAPI(`${this.domain}api/user/MallCard/ReCreateMallcard`, postData, {
        successCallback: function (res) {
          console.log(res)
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    // 跳转链接
    initUrl: function (data) {
      let redirect = `${this.domain}a/user/${getApp().globalData.mallId}/center`
      let obcUrl = `${this.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
      let openCardUrl = `${this.domain}a/user/${getApp().globalData.mallId}/register?redirectUrl=${encodeURIComponent(redirect)}` // 注册即开卡
      let ccUrl = `${this.domain}a/user/${getApp().globalData.mallId}/changecard?_type=changecard&redirectUrl=${encodeURIComponent(redirect)}`
      let loginUrl = `${this.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
      let pointListUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Point/List`
      let userRightUrl = JSON.parse(data.ConfigValue).privilegeUrl // this.domain + "a/user/" + getApp().globalData.mallId + "/Right/Privilege";
      let checkInUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Checkin/Detail`
      let raidersUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
      let notOpenCheckTipUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Checkin/NotOpenCheckTip`
      let favourlistUrl = `${this.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList` // 跳转链接
      let noticelistUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
      let userinfoUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
      let blackRightsUrl = `${this.domain}a/custom/${getApp().globalData.mallId}/BFC/equilty` // 跳转链接
      let myCouponUrl = `${this.domain}a/coupon/${getApp().globalData.mallId}`
      let myWbValueUrl = `${this.domain}a/custom/${getApp().globalData.mallId}/happiness/index`
      let urlJson = {
        redirect: redirect,
        obcUrl: obcUrl,
        openCardUrl: openCardUrl,
        ccUrl: ccUrl,
        loginUrl: loginUrl,
        pointListUrl: pointListUrl,
        userRightUrl: userRightUrl,
        checkInUrl: checkInUrl,
        raidersUrl: raidersUrl,
        notOpenCheckTipUrl: notOpenCheckTipUrl,
        favourlistUrl: favourlistUrl,
        noticelistUrl: noticelistUrl,
        userinfoUrl: userinfoUrl,
        blackRightsUrl: blackRightsUrl,
        myCouponUrl: myCouponUrl,
        myWbValueUrl,
      }
      this.setData({
        urlJson: urlJson,
      })
    },
    getMallExtentionConfig: function (postData, callback) {
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          if (callback) {
            callback(res.d)
          }
        },
      })
    },

    // 签到
    checkIn: function () {
      let self = this
      let isLogin = this.data.isLogin
      let isOpenCheckIn = this.data.isOpenCheckIn
      // if (!isOpenCheckIn){
      //   return
      // }
      if (!isLogin) {
        common.goRoutePage(this.data.urlJson.loginUrl)
        return
      }
      let cardNo = this.data.cardNo
      if (cardNo) {
        common.goRoutePage(this.data.urlJson.checkInUrl)
      } else {
        // if (isOpenCheckIn) {
        wx.showModal({
          content: '未开通会员卡，是否去开通？',
          success: function (res) {
            if (res.confirm) {
              // 这里是点击了确定以后
              common.goRoutePage(self.data.urlJson.obcUrl)
            } else {
            }
          },
        })
        // } else {
        //   common.goRoutePage(this.data.urlJson.notOpenCheckTipUrl);
        // }
      }
    },

    // 积分查询
    pointList: function () {
      let self = this
      let cardNo = self.data.UserInfo.CardNo
      if (cardNo) {
        common.goRoutePage(this.data.urlJson.pointListUrl)
      } else {
        wx.showModal({
          content: '未开通会员卡，是否去开通？',
          success: function (res) {
            if (res.confirm) {
              // 这里是点击了确定以后
              common.goRoutePage(self.data.urlJson.obcUrl)
            } else {
            }
          },
        })
      }
    },

    // 刷新会员卡信息
    refreshMember: function () {
      let self = this
      let ref = this.data.ref
      if (ref) {
        this.setData({
          ref: false,
        })
        var postData = {
          MallId: getApp().globalData.mallId,
          ISRealBonus: true,
        }
        common.invokeAPI(`${this.domain}api/user/user/GetMallCard`, postData, {
          successCallback: function (res) {
            let title = res.d.CardTitle
            let bonus = res.d.Bonus
            let CardLevel = res.d.CardLevel
            let TelNum = res.d.TelNum
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item]) {
                  pageJson[item].isLogin = self.data.isLogin
                }
                if (
                  pageJson[item] &&
                  (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102 || pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件')
                ) {
                  pageJson[item].UserInfo.Bonus = bonus
                  pageJson[item].UserInfo.CardTitle = title
                  pageJson[item].UserInfo.CardLevel = CardLevel
                  pageJson[item].UserInfo.TelNum = TelNum
                }
              }
              self.setData({
                pageJson: pageJson,
              })
            }
            self.getUserAndMallCard(true)
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        wx.showModal({
          content: '请稍后再试',
        })
      }
      setTimeout(function () {
        self.setData({
          ref: true,
        })
      }, 10000)
    },

    // 获取全局页面数据
    getUserPageJson: function () {
      let self = this
      centerUtil.getCenterPageData(
        self,
        templateMaping,
        function (data) {
          self.setData({
            pageJson: data,
            isFirstIn: false,
          })

          self.setMenuBottom()
          let globalSetting = self.data.globalSetting
          // console.log(JSON.stringify(globalSetting))
          if (globalSetting.IsCollect) {
            self.addMini()
          }
          let isLogin = self.data.isLogin
          if (isLogin) {
            self.getUserAndMallCard()
            for (var item in data) {
              if (data[item]) {
                if (data[item].PageAsse == 101) {
                  self.getNoticeFavoriteAndCheckinCount()
                } else if (data[item].PageAsse == 102) {
                  self.getUserGiftPackage()
                  self.getUserGiftPackageForMemerInfo()
                } else if (data[item].PageAsse == 103) {
                  self.getMemberPlus()
                } else if (data[item].PageAsse == 2) {
                  self.getMyCouponCount()
                } else if (data[item] && data[item].Name == '吾悦集团-小程序-个人中心-用户组件') {
                  self.getMyCouponCount()
                  self.getMallCardUpCondition()
                  self.getMallCardLevel()
                  self.getNoticeFavoriteAndCheckinCount()
                  self.UpgradeDifference()
                  self.HierarchicalPrivilege()
                  const showLabel = wx.getStorageSync('isShowLabel')
                  if (showLabel) {
                    // 如果已经弹过了  就不在弹出了
                    self.setData({
                      showTags: false,
                    })
                  } else {
                    self.setData({
                      showTags: true,
                    })
                    self._getTags()
                  }
                } else if (data[item] && data[item].Name == '吾悦集团-小程序-个人中心-会员会员卡及会员尊享权益组件') {
                  // 获取用户当前卡级升级信息
                  self.getCurrentUpgradeDifference()
                  // 获取会员卡详情列表信息
                  self.getGroupCardRights()
                  // 获取用户优惠券统计
                  self.getMyCouponTotal()
                }
              }
            }
          }

          // console.log('1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111')
          // console.log(self.data)
        },
        function () {}
      )
    },
    getMallCardLevel: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/custom/common/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            self.setData({
              cardLevel: res.d.CardLevel,
              CardTitle: res.d.CardTitle,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },
    // 如果有浮动广告且广告在底部，设置页面距离底部高度
    addfAdBottom: function (e) {
      this.setData({
        fAdBottom: `padding-bottom:${e.detail.h}rpx;`,
      })
    },

    // 底部有menu时，设置页面距底部的距离
    setMenuBottom: function () {
      wx.createSelectorQuery()
        .select('.fixed_b_menu')
        .boundingClientRect(rect => {
          if (rect != null) {
            this.setData({
              menuBottom: `padding-bottom:${rect.height}px;`,
              bottomMenuHeight: rect.height,
            })
          }
        })
        .exec()
    },

    getMallCardUpCondition: function () {
      let self = this
      let postData = { MallID: getApp().globalData.mallId, ConfigKey: 'JYXCWY_CustomRights' }
      // postData={ MallID: 10310 }
      common.invokeAPI(`${self.domain}api/custom/XCWY/UpgradeDifferenceV2`, postData, {
        successCallback: function (res) {
          let condition = res.d
          if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
            if (condition.GradeConditionList.length >= 2) {
              condition.GradeConditionList = condition.GradeConditionList.slice(0, 2)
            }
            var list = condition.GradeConditionList
            list.forEach(element => {
              element.ConditionValue = Math.round(element.ConditionValue)
            })
            condition.GradeConditionList = list
          }
          if (condition != null && condition.DeGradeCondition != null && condition.DeGradeCondition.TotalAmountBonus != null) {
            condition.DeGradeCondition.TotalAmountBonus = Math.round(condition.DeGradeCondition.TotalAmountBonus)
          }
          self.setData({
            condition: condition,
          })
          if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
            console.log('condition.GradeConditionList', condition.GradeConditionList)
          }
        },
      })
    },

    // swiper滑动切换
    swiperChange (e) {
      console.log(e)
      let self = this
      var idx = e.detail.current
      if (idx >= 2) {
        self.setData({
          scrollleft: 80 * (idx + 1),
        })
      } else {
        self.setData({
          scrollleft: 0,
        })
      }
      self.setData({
        indexNum: idx,
      })
    },

    // 切换弹框中等级
    exchangecard (e) {
      let self = this
      var navigitionIndex = e.currentTarget.dataset.index
      if (navigitionIndex >= 2) {
        self.setData({
          scrollleft: 80 * (navigitionIndex + 1),
        })
      } else {
        self.setData({
          scrollleft: 0,
        })
      }
      self.setData({
        indexNum: navigitionIndex,
      })
    },

    // 打开弹框
    viewright () {
      var that = this
      that.setData({
        showright: true,
      })
    },
    // 关闭弹框
    closepal () {
      var that = this
      that.setData({
        showright: false,
      })
    },
    gotoright () {
      var that = this
      that.setData({
        showright: false,
      })
      common.goRoutePage('https://m.mallcoo.cn/a/view/12067/page/index?id=16215')
    },
    // 跳转到优惠券
    gotoMyCoupon: function () {
      let isLogin = this.data.isLogin
      let myCouponUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // 跳转链接
      if (isLogin) {
        common.goRoutePage(myCouponUrl)
      } else {
        common.goAuthPage(myCouponUrl)
      }
    },
    // 跳转到消息列表
    gotoMsg: function () {
      let isLogin = this.data.isLogin
      let myMsgUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List`
      if (isLogin) {
        common.goRoutePage(myMsgUrl)
      } else {
        common.goAuthPage(myMsgUrl)
      }
    },
    hideTagWrap () {
      this.setData({
        showTags: false,
      })
      wx.setStorageSync('isShowLabel', true)
    },
    hidePostWrap () {
      this.setData({
        showPoster: false,
      })
    },
    // 开始相遇
    changeInterest () {
      let interestIds = []
      this.data.tagList.forEach(item => {
        if (item.checked) {
          interestIds.push(item.id)
        }
      })
      const postData = {
        MallId: getApp().globalData.mallId,
        UID: common.getUid(),
        InterestIds: interestIds,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv2/WuYue/ChangeUserInterest`, postData, {
        successCallback: res => {
          this.setData({
            showTags: false,
            showPoster: true,
          })
          wx.setStorageSync('isShowLabel', true)
          // 生成海报
          this.createBill()
        },
        errorCallback: res => {
          wx.showToast({
            icon: 'none',
            title: res.e,
          })
        },
      })
    },
    createBill () {
      var that = this
      that.getCanvasImg(function () {
        wx.canvasToTempFilePath(
          {
            x: 0,
            y: 0,
            width: 750,
            height: 940,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1410,
            canvasId: 'myCanvas',
            success (res) {
              console.log('res = ', res.tempFilePath)
              that.setData({
                imgUrl: res.tempFilePath,
                // isQrShow: true,
              })
            },
            complete (res) {
              wx.hideLoading()
            },
            fail (err) {
              console.log('err', err)
            },
          },
          that
        )
      })
    },
    getCanvasImg: function (successCallback) {
      var that = this
      // 二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.gather.qrCode,
          success (res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      Promise.all([qr])
        .then(function (res) {
          that.drawImg(function () {
            successCallback()
          })
        })
        .catch(function (e) {
          console.log('错误！')
        })
    },
    drawImg (successCallback) {
      const gatherContent = this.data.gatherContent
      let that = this
      var ctx = wx.createCanvasContext('myCanvas', this)
      ctx.setFillStyle('#fff')
      ctx.fillRect(0, 0, 750, 1130)
      let strHeight = 60
      for (let i = 0; i < gatherContent.length; i++) {
        ctx.setFillStyle('#000')
        ctx.setFontSize(40)
        const str2 = `${gatherContent[i]}`
        const str2_w = ctx.measureText(str2).width
        const str2_x = (750 - str2_w) / 2

        ctx.fillText(str2, str2_x, strHeight)
        strHeight += 60
      }

      const qr_x = (750 - 480) / 2
      ctx.drawImage(that.data.qrImg, qr_x, strHeight, 480, 480) // 二维码

      ctx.draw(true, function (e) {
        console.log('e = ', e)
        setTimeout(function () {
          console.log('图片画好了')
          successCallback()
        }, 500)
      })
    },
    canvasT () {
      var that = this
      // 判断用户是否授权"保存到相册"
      wx.getSetting({
        success (res) {
          // 没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success () {
                // 用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail () {
                // 用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success () {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success () {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            // 用户已授权，保存到相册
            that.saveFile()
          }
        },
      })
      // that.saveFile()
    },

    saveFile () {
      var that = this
      // console.log(that.data.imgUrl);
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail (err) {
          console.log(err)
        },
        success (res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function (data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function (err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success (settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                    } else {
                      console.log('获取权限失败，给出不给权限就无法正常使用的提示')
                    }
                  },
                })
              }
            },
            complete (res) {
              console.log(res)
            },
          })
        },
      })
    },

    _getTags () {
      console.log('获取标签')
      let postData = {
        MallId: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv2/WuYue/GetTags`, postData, {
        successCallback: res => {
          if (res && res.d) {
            res.d.gather.qrCode = common.formatImgUrl(res.d.gather.qrCode, 480, 480, 1, 100, '_raw')
            let gather = res.d.gather
            console.log('gater===========', gather.content.split('\n'))
            this.setData({
              gatherContent: gather.content.split('\n'),
            })
            // this.setData({
            //   gatherContent:"建邺吾悦让我们彼此相遇\n共同的兴趣成为我们彼此的桥梁\n缘分就在这一刻悄然产生\n扫一扫，让我们遇见更美好的“他/她”".split("\n")
            // })
            let tags = res.d.tags,
              banners = res.d.banners
            tags.forEach(item => {
              item.imgPath = common.formatImgUrl(item.imgPath, 82, 108, 1, 100, '_raw')
            })
            banners.forEach(item => {
              item.path = common.formatImgUrl(item.path, 702, 170, 1, 100, '_raw')
            })
            this.setData({
              tagList: tags,
              bannner: banners,
              gather,
            })
          }
        },
        errorCallback: res => {
          wx.showToast({
            icon: 'none',
            title: res.e,
          })
        },
      })
    },

    UpgradeDifference: function () {
      let self = this
      let postData = { MallID: getApp().globalData.mallId, ConfigKey: 'JYXCWY_CustomRights' }
      // postData={ MallID: 10310 }
      common.invokeAPI(`${self.domain}api/custom/XCWY/UpgradeDifferenceV2`, postData, {
        successCallback: function (res) {
          let data = self.data.pageJson
          for (let item in data) {
            if (data[item] && data[item].Name == '吾悦集团-小程序-个人中心-用户组件') {
              data[item].UpgradeDifference = res.d
              if (data[item].UpgradeDifference.GradeConditionList) {
                let GradeYearConditions = {
                  '1': '1年内',
                  '2': '2年内',
                  '3': '3年内',
                  '4': '4年内',
                  '5': '5年内',
                  '63': '3个月内',
                  '66': '6个月内',
                  '69': '9个月内',
                }
                data[item].UpgradeDifference.GradeConditionList.forEach(item => {
                  let UpGradeTimeConditions = {
                    '1': '',
                    '2': '近1年内',
                    '3': '当天',
                    '4': '当月',
                    '5': '本财年',
                    '6': `办卡之日起${GradeYearConditions[item.GradeYearCondition]}`,
                    '7': `变为当前等级之日起${GradeYearConditions[item.GradeYearCondition]}`,
                    '8': '最近30天',
                    '9': '最近90天',
                    '11': '连续三个月',
                  }
                  switch (item.UpGradeCondition) {
                    case 1:
                      item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}消费`
                      break
                    case 2:
                      item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}增加积分`
                      break
                    case 3:
                      item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}消费积分`
                      break
                  }
                  item.schedule = parseInt((item.CurrentConditionValue / item.ConditionSumValue) * 100)
                })
              }
            }
          }
          self.setData({
            pageJson: data,
          })
        },
      })
    },

    HierarchicalPrivilege: function () {
      let self = this
      let postData = { MallID: getApp().globalData.mallId, ConfigKey: 'JYXCWY_CustomRights' }
      common.invokeAPI(`${self.domain}api/custom/XCWY/HierarchicalPrivilege`, postData, {
        successCallback: function (res) {
          let data = self.data.pageJson
          let caedindex = 0
          for (let item in data) {
            if (data[item] && (data[item].Name == '吾悦集团-小程序-个人中心-用户组件' || data[item].Name == '吾悦集团-小程序-个人中心用户卡级展示')) {
              res.d.forEach((item, index) => {
                item.CardImg = common.formatImgUrl(item.CardImg)
                item.Hierarchicals.forEach(i => {
                  i.HierarchicalIco = common.formatImgUrl(i.HierarchicalIco)
                })
              })
              data[item].HierarchicalPrivilege = res.d
              self.setData({
                pageJson: data,
                indexNum: caedindex,
              })
            }
          }
        },
      })
    },
    gotoVipPrivilege (e) {
      const { cardid, iconindex, showallicon, iconname } = e.currentTarget.dataset
      if (!showallicon && iconindex === 7) {
        this.setData({
          [`groupCardRights[${this.data.vipSwiperIndex}].showAllIcon`]: true,
        })
        return
      }
      let url = `${this.domain}a/custom/${getApp().globalData.mallId}/njjywy/vipPrivilege?cardId=${cardid}&iconName=${iconname}`
      common.goRoutePage(url)
    },
    // 获取卡级信息
    async getGroupCardRights () {
      const postData = {
        MallId: getApp().globalData.mallId,
      }
      // 获取会员card信息，对比等级初始化赋值，原有获取等级异步调用，不改动代码的情况下，重复请求一次
      const userInfoRes = await getUserAndMallCard(postData)
      // 赋值会员信息
      if (userInfoRes.d) {
        let info = userInfoRes.d
        if (info.Bonus > 9999) {
          info.Bonus = info.Bonus > 1000000 ? '100w+' : `${parseInt((info.Bonus / 10000) * 10) / 10}w`
        }
        let avatar = this.data.userAvatarUrl ? this.data.userAvatarUrl : info.Avatar
        if (!common.isNullOrEmpty(avatar) && this.data.isLogin) {
          info.Avatar = `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')}`
          ;+')'
          info.AvatarUrl = common.getAvatar(avatar, 164, 164, 1, 100, '_raw')
          info.mAvatar = info.Avatar
        } else {
          info.Avatar = `background-image:url(${getApp().globalData.defaultImgUrl})`
          info.AvatarUrl = getApp().globalData.defaultImgUrl
          info.mAvatar = info.Avatar
        }
        info.NickName = this.data.userNickName ? this.data.userNickName : info.NickName
        this.setData({
          vipUserInfo: info,
        })
      }
      wx.showLoading({
        title: '内容加载',
      })
      let res = await getGroupCardRights(postData).finally(() => {
        wx.hideLoading()
      })
      if (res && Array.isArray(res.d)) {
        let vipSwiperIndex = 0
        res.d.map((card, cardIndex) => {
          // 对比当前等级
          if (card.level === userInfoRes?.d?.CardLevel) {
            vipSwiperIndex = cardIndex
          }
          card.cardImg = common.formatImgUrl(card.cardImg, 630, 362, 1, 80, '_raw')
          if (Array.isArray(card.memberRights)) {
            card.memberRights.map(icon => {
              icon.memberRightIcon = common.formatImgUrl(icon.memberRightIcon, 80, 80, 1, 100, '_raw')
              return icon
            })
            // showAllIcon：是否显示全部特权
            card.showAllIcon = true
            if ((card.cardTitle.indexOf('黑金') !== -1 || card.cardTitle.indexOf('白金') !== -1) && card.memberRights.length > 8) {
              card.showAllIcon = false
              card.partMemberRights = card.memberRights.slice(0, 7)
              card.partMemberRights.push({
                memberRightIcon:
                  card.cardTitle.indexOf('黑金') !== -1
                    ? 'https://i1.mallcoo.cn/sp_mall/7e062e34-d022-43ee-bd2c-d7a0f5e664b7.png'
                    : 'https://i1.mallcoo.cn/sp_mall/710121f2-8e74-4844-97c9-481234820cb9.png',
                name: '全部特权',
              })
            }
          }
          return card
        })
        const myCardTypeId = this.data.UserInfo.CardTypeID
        /* 内部员工 */
        const innerUserCardIds = [5808, 5809]
        this.setData({
          groupCardRights: res.d?.filter(n => {
            return innerUserCardIds.includes(myCardTypeId) ? n.cardId === myCardTypeId : !innerUserCardIds.includes(n.cardId)
          }),
          vipSwiperIndex,
        })
        this.getVipUpgradeConfig()
      }
    },
    // 获取卡级晋级规则-研发配置
    async getVipUpgradeConfig () {
      const data = {
        MallId: getApp().globalData.mallId,
        ConfigKey: 'NJJYWY_Upgrade_Rules',
      }
      const res = await getMallExtentionConfig(data)
      if (res?.d?.ConfigValue) {
        const ConfigValue = JSON.parse(res.d.ConfigValue) || []
        if (Array.isArray(ConfigValue) && ConfigValue.length) {
          this.data.groupCardRights.forEach(card => {
            ConfigValue.forEach(ruleInfo => {
              if (card.cardTitle === ruleInfo.CardTitle) {
                card.UpgradeRules = ruleInfo.UpgradeRules
              }
            })
          })
          this.setData({
            groupCardRights: this.data.groupCardRights,
          })
        }
      }
    },
    // 获取当前晋级条件
    async getCurrentUpgradeDifference () {
      let postData = { MallID: getApp().globalData.mallId, ConfigKey: 'JYXCWY_CustomRights' }
      this.setData({
        currentUpgradeDifference: null,
      })
      const res = await getCurrentUpgradeDifference(postData)
      if (res && res.d && Array.isArray(res.d.GradeConditionList)) {
        let GradeYearConditions = {
          '1': '1年内',
          '2': '2年内',
          '3': '3年内',
          '4': '4年内',
          '5': '5年内',
          '63': '3个月内',
          '66': '6个月内',
          '69': '9个月内',
        }
        const rep = /[\.]/
        res.d.GradeConditionList.forEach(item => {
          item.remainderConditionValue = item.ConditionSumValue - item.CurrentConditionValue
          if (rep.test(item.remainderConditionValue)) item.remainderConditionValue = Math.floor(item.remainderConditionValue * 100) / 100 // 小数点处理
          let UpGradeTimeConditions = {
            '1': '',
            '2': '近1年内',
            '3': '当天',
            '4': '当月',
            '5': '本财年',
            '6': `办卡之日起${GradeYearConditions[item.GradeYearCondition]}`,
            '7': `变为当前等级之日起${GradeYearConditions[item.GradeYearCondition]}`,
            '8': '最近30天',
            '9': '最近90天',
            '11': '连续三个月',
          }
          switch (item.UpGradeCondition) {
            case 1:
              item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}再消费`
              item.UpGradeConditionUnit = '元'
              break
            case 2:
              item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}再增加积分`
              item.UpGradeConditionUnit = '分'
              break
            case 3:
              item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}再消费积分`
              item.UpGradeConditionUnit = '分'
              break
          }
        })
        this.setData({
          currentUpgradeDifference: res.d,
        })
      }
    },

    // swiper自定义组件滑动切换
    swiperVipChange (e) {
      this.setData({
        vipSwiperIndex: e.detail,
      })
    },
    // TODO 获取用户未使用优惠券统计，Status待确认
    async getMyCouponTotal () {
      const data = {
        MallID: getApp().globalData.mallId,
        Status: 1,
      }
      const res = await getMyCouponTotal(data)
      this.setData({
        wyhyCouponCount: res?.d || 0,
      })
    },
    // 跳转到优惠券详情页
    gotoWyhyCoupon () {
      let url = `${this.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`
      common.goRoutePage(url)
    },
    drawBgImg (startH = 600, endH = 900) {
      wx.createSelectorQuery()
        .select('#cid')
        .boundingClientRect(rect => {
          if (rect) {
            wx.getImageInfo({
              src: 'https://i1.mallcoo.cn/sp_mall/61z4vba2-f91e-4f3c-b216-71243ba19c58.png',
              success (imageInfo) {
                const multipleW = imageInfo.width / rect.width // 等比拉伸比例
                console.log(rect, imageInfo)
                const ctx = wx.createCanvasContext('wyCanvas')
                const start = {
                  sx: 0,
                  sy: 0,
                  sWidth: imageInfo.width,
                  sHeight: startH,
                  dx: 0,
                  dy: 0,
                  dWidth: rect.width,
                  dHeight: startH / multipleW,
                }
                const content = {
                  sx: 0,
                  sy: startH,
                  sWidth: imageInfo.width,
                  sHeight: endH,
                  dx: 0,
                  dy: start.dHeight,
                  dWidth: rect.width,
                  dHeight: rect.height - start.dHeight - (imageInfo.height - endH) / multipleW,
                }
                const end = {
                  sx: 0,
                  sy: endH,
                  sWidth: imageInfo.width,
                  sHeight: imageInfo.height - endH,
                  dx: 0,
                  dy: content.dHeight,
                  dWidth: rect.width,
                  dHeight: (imageInfo.height - endH) / multipleW,
                }
                console.log(start, content, end)
                // ctx.drawImage(imageInfo.path, start.sx, start.sy, start.sWidth, start.sHeight, start.dx, start.dy, start.dWidth, start.dHeight);
                // ctx.drawImage(imageInfo.path, content.sx, content.sy, content.sWidth, content.sHeight, content.dx, content.dy, content.dWidth, content.dHeight);
                // ctx.drawImage(imageInfo.path, end.sx, end.sy, end.sWidth, end.sHeight, end.dx, end.dy, end.dWidth, end.dHeight);
                ctx.drawImage(imageInfo.path, 0, 200, imageInfo.width, imageInfo.height, 0, 0, rect.width, rect.height)
                ctx.draw()
              },
            })
          }
        })
        .exec()
    },
  })
)
