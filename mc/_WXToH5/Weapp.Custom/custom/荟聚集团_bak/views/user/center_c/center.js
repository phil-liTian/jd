// views/user/center/center.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const centerUtil = require('/centerPageData.js')

const templateMaping = [
  {
    key: 101,
    value: 'userInfo',
    convert: function (res) {
      // console.log('222222'+JSON.stringify(res));
      res.jifen = getApp().globalData.jifen
      res.statusBarHeight = getApp().globalData.statusBarHeight + 44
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
        var block1 = data.TitleBlocks[0] ? data.TitleBlocks[0] : { Styles: {} }
        var block2 = data.TitleBlocks[1] ? data.TitleBlocks[1] : { Styles: {} }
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
      // 处理圆角、描边和左右边距
      var obj = {}
      data.WholeStyle = ''
      if (data.Attributes) {
        data.Attributes.map(item => {
          if (item.Name == 'sub-border') {
            obj[item.Name] = item.Value
          } else if (item.Name == 'background-color') {
            obj[item.Name] = item.Value
          } else {
            if (item.Value == '1px') {
              obj[item.Name] = item.Value.replace(/px/g, 'rpx')
            } else {
              obj[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
            }
          }
          data.WholeStyle += `${item.Name}:${obj[item.Name]};`
        })
        data.attr = obj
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
          // 判断多图模式下是细分割还是粗分割或者是不分割
          if (data.attr['margin-between'] == '20rpx') {
            // 粗分割
            data.paddingBetween = '10rpx'
            if (block5._SlideCount == 3) {
              _height = _height - 19.5 * 2
            } else if (block5._SlideCount == 4) {
              _height = _height - 19 * 2
            }
          } else if (data.attr['margin-between'] == '1rpx') {
            data.paddingBetween = '1rpx'
            if (block5._SlideCount == 3) {
              _height = _height - 13 * 2
            } else if (block5._SlideCount == 4) {
              _height = _height - 13 * 2
            }
          } else {
            data.paddingBetween = '0rpx'
            if (block5._SlideCount == 3) {
              _height = _height - 13 * 2
            } else if (block5._SlideCount == 4) {
              _height = _height - 13 * 2
            }
          }
          block5._HeightStyle = `height:${_height}rpx`
          block5.Contents = slideItem.concat(block5.Contents)
        } else {
          var _height = (itemHeight * (750 - (data.attr['padding-left'] || '').replace(/rpx/g, '') * 2)) / itemWidth
          block5._HeightStyle = `height:${_height}rpx`
        }
      }
      // data.WholeStyle = data.WholeStyle.replace(/px/g, "rpx")
      // 判断当前图片分分割模式
      if (data.attr['margin-between'] && data.attr['margin-between'] == '20rpx') {
        data.imgClass = 'wide'
      } else if (data.attr['margin-between'] && data.attr['margin-between'] == '1rpx') {
        data.imgClass = 'thin'
      } else {
        data.imgClass = 'none'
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
    key: 11,
    value: 'bottomMenu',
    convert: function (data) {
      for (var i = 0; i < data.ItemList.length; i++) {
        var photo = common.formatImgUrl(data.ItemList[i].Photo, data.ItemList[i].PhotoWidth, data.ItemList[i].PhotoHeight, 1, 80, '_raw')
        data.ItemList[i].Photo = photo
        const item = data.ItemList[i]
        item.msgkey = item.Name === '首页' ? 10006 : ['个人中心', '我的', '我', '会员中心'].includes(item.Name) || item.ResDesc === '个人中心>会员首页' ? 10007: ''
      }

      return data
    },
  },
  {
    key: '荟聚集团-小程序-个人中心会员活动模块',
    value: 'memberActivity',
    convert: function (data) {
      return data
    },
  },
  {
    key: '荟聚集团-小程序-个人中心会员章程及隐私条款模块',
    value: 'memberInfo',
    convert: function (data) {
      return data
    },
  },
]

Page(
  master.build({
    data: {
      ua_page:'center',
      isFirstIn: true, // 是否首次进入个人中心页面
      isLogin: false,
      globalSetting: {},
      pageJson: [],
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      codeJson2: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      hjcodeJson: {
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
      swiperIndex: 1,
      tabIndex: 0,
      isDoublemember: false,
      yijiaCardNo: '',
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 503,
          template: null,
        },
        {
          msgkey: 10006,
          template: null,
        },
        {
          msgkey: 10007,
          template: null,
        },
      ],
    },
    changeTab (e) {
      const isDoublemember = this.data.isDoublemember
      if (!isDoublemember) {
        return
      }
      const index = e.currentTarget.dataset.val
      this.setData({
        tabIndex: index,
      })
      const self = this
      if (index == 1) {
        const yijiaCardNo = this.data.yijiaCardNo
        let barCode = yijiaCardNo
        let qrCode = yijiaCardNo

        let barCodeUrl = yijiaCardNo
        let qrCodeUrl = yijiaCardNo
        if (!common.isNullOrEmpty(barCode)) {
          barCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
        }
        if (!common.isNullOrEmpty(qrCode)) {
          qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
        }
        let codeJson = self.data.codeJson2

        codeJson.barCodeUrl = barCodeUrl
        codeJson.qrCodeUrl = qrCodeUrl
        codeJson.codeHide = false
        codeJson.cardNo = yijiaCardNo
        codeJson.cardTitle = '宜家俱乐部'
        self.setData({
          codeJson,
        })
      } else {
        self.setData({
          codeJson: self.data.hjcodeJson,
        })
      }
    },

    _isMember () {
      const postData = {
        Mallid: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/IsDoubleMember`, postData, {
        successCallback: res => {
          console.log('是否是会员', res)
          const ismember = res.d
          const cardNo = res.d
          if (ismember) {
            this.setData({
              isDoublemember: true,
              yijiaCardNo: cardNo,
            })
          }
        },
      })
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
              self.setData({
                isOpenCheckIn: isOpenCheckIn,
              })
              let pageJson = self.data.pageJson
              if (pageJson != null) {
                for (var item in pageJson) {
                  if (pageJson[item] && pageJson[item].PageAsse == 101) {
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
                if ((pageJson[item] && pageJson[item].PageAsse == 2) || (pageJson[item] && pageJson[item].PageAsse == 101)) {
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
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      self.setData({
        tabIndex: 0,
      })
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
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }
            let hjcodeJson = self.data.hjcodeJson
            hjcodeJson.barCodeUrl = barCodeUrl
            hjcodeJson.qrCodeUrl = qrCodeUrl
            hjcodeJson.codeHide = false
            hjcodeJson.cardNo = data.CardNo
            hjcodeJson.cardTitle = '荟聚俱乐部'

            self.setData({
              codeJson: hjcodeJson,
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
      const url = `${this.domain}a/user/${getApp().globalData.mallId}/center`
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
    // 用户和会员卡信息
    getUserAndMallCard: function (isRefresh) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/user/user/GetUserAndMallCard`, postData, {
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
            // let signUrl = self.domain + "a/hui/" + getApp().globalData.mallId + "/activity/SignUpRecord?"; //跳转链接
            // let couponUrl = self.domain + "a/coupon/" + getApp().globalData.mallId; //跳转链接
            let syncErrCode = info.SyncErrCode
            let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard
            let avatar = self.data.userAvatarUrl ? self.data.userAvatarUrl : info.Avatar
            info.Sex = sex
            if (!common.isNullOrEmpty(avatar) && self.data.isLogin) {
              info.Avatar = `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')}`
              ;+')'
            } else {
              info.Avatar = `background-image:url(${getApp().globalData.defaultImgUrl})`
            }
            info.NickName = self.data.userNickName ? self.data.userNickName : info.NickName
            info.userinfoUrl = userinfoUrl
            info.noticelistUrl = noticelistUrl
            info.favourlistUrl = favourlistUrl
            // info.signUrl = signUrl;
            // info.couponUrl = couponUrl;
            self.setData({
              syncErrCode: syncErrCode,
              isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard,
            })
            if (info.SyncState == 2) {
              // 会员卡图片
              let imgUserCard = info.CardPhoto
              if (!common.isNullOrEmpty(imgUserCard)) {
                imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw')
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
                if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                  if (pageJson[item].PageAsse == 101) {
                    let userInfoStyle = pageJson[item].UserInfoStyle
                    if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && self.data.isLogin) {
                      info.Avatar = `background-image:url(${common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')}`
                      ;+')'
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
                  }
                  pageJson[item].UserInfo = info
                  // 2019年10月25新增样式5背景
                  ;(function () {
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
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const {domain, mallId} = getApp().globalData
      this.setData({
        doubleMemberUrl: `${domain}a/custom/${mallId}/member`,
        /* 是否是双会员商城 */
        configIsDoubleMember: /(10228|10229|10435|10553|11842|12720)/.test(mallId),
      })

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
      this.initUrl()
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
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }

      this.getData()
    },
    // 获取荟聚集团定制组件数据
    getHJCustomData () {
      common.invokeAPI(
        `${this.domain}api/custom/HJ/GetComponentsConfig`,
        {
          mallid: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            const data = res.d
            let pageJson = this.data.pageJson
            if (data !== null && pageJson !== null) {
              pageJson.forEach(item => {
                if (item && item.Name == '荟聚集团-小程序-个人中心会员活动模块') {
                  let memberActivityList = data.MemberActivityList
                  if (memberActivityList && memberActivityList.length > 0) {
                    memberActivityList.forEach(activity => {
                      activity.ImageUrl = common.formatImgUrl(activity.ImageUrl, 216, 158, 1, 80)
                    })
                  }
                  item.memberActivityList = memberActivityList
                }
              })
              this.setData({
                pageJson: pageJson,
              })
            }
          },

          errorCallback: err => {
            // wx.showToast({
            //   icon: 'none',
            //   duration: 2000,
            //   title: err.e ? err.e : err.errMsg
            // });
          },
        }
      )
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
    initUrl: function () {
      var redirect = `${this.domain}a/user/${getApp().globalData.mallId}/center`
      var obcUrl = `${this.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
      var openCardUrl = `${this.domain}a/user/${getApp().globalData.mallId}/register?redirectUrl=${encodeURIComponent(redirect)}` // 注册即开卡
      var ccUrl = `${this.domain}a/user/${getApp().globalData.mallId}/changecard?_type=changecard&redirectUrl=${encodeURIComponent(redirect)}`
      var loginUrl = `${this.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
      var pointListUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Point/List`
      var userRightUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
      var checkInUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Checkin/Detail`
      var raidersUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
      var notOpenCheckTipUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Checkin/NotOpenCheckTip`
      let favourlistUrl = `${this.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList` // 跳转链接
      let noticelistUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
      let userinfoUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
      let signUrl = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpRecord?` // 跳转链接
      let couponUrl = `${this.domain}a/coupon/${getApp().globalData.mallId}` // 跳转链接

      var urlJson = {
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
        signUrl: signUrl,
        couponUrl: couponUrl,
      }
      this.setData({
        urlJson: urlJson,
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
      let cardNo = this.data.cardNo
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
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                  pageJson[item].UserInfo.Bonus = bonus
                  pageJson[item].UserInfo.CardTitle = title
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

          self.getData(data)
        },
        function () {}
      )
    },

    getData (data) {
      let dataInfo = data ? data : this.data.pageJson
      const isLogin = this.data.isLogin
      this.getHJCustomData()
      if (isLogin) {
        this.getUserAndMallCard()
        this._isMember()
        for (var item in dataInfo) {
          if (dataInfo[item]) {
            if (dataInfo[item].PageAsse == 101) {
              console.log('PageAsse', dataInfo[item].PageAsse)
              this.getNoticeFavoriteAndCheckinCount()
              this.getMyCouponCount()
            } else if (dataInfo[item].PageAsse == 102) {
              this.getUserGiftPackage()
              this.getUserGiftPackageForMemerInfo()
            } else if (dataInfo[item].PageAsse == 103) {
              this.getMemberPlus()
            } else if (dataInfo[item].PageAsse == 2) {
              this.getMyCouponCount()
            } else if (dataInfo[item].PageAsse == 108) {
              this.getDistribtutionSummary()
            } else if (dataInfo[item].Name == '荟聚集团-小程序-个人中心会员章程及隐私条款模块') {
              this.getHJCustomRoutes()
            }
          }
        }
      } else {
        this.getMallCardImage()
        for (var item in dataInfo) {
          if (dataInfo[item]) {
            if (dataInfo[item].Name == '荟聚集团-小程序-个人中心会员章程及隐私条款模块') {
              this.getHJCustomRoutes()
            }
          }
        }
      }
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

    // 定制会员活动swiper滑动
    swiperChange (e) {
      const { current, source } = e.detail
      if (source === 'autoplay' || source === 'touch') {
        this.setData({
          swiperIndex: current,
        })
      }
    },

    // 未登陆获取卡样
    getMallCardImage: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetMemberCardConfig`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var result = res.d
            if (result.length > 0) {
              let cardImage = common.formatImgUrl(result[0].Photo, 710, 420, 1, 80, '_raw')
              let pageJson = self.data.pageJson
              pageJson.forEach(item => {
                if (item?.PageAsse == 101) {
                  item.cardImage = cardImage
                }
              })
              self.setData({
                pageJson: pageJson,
              })
            }
          }
        },
      })
    },

    // 获取会员及隐私跳转链接
    getHJCustomRoutes () {
      const postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'HJ_Member_Routes',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: res => {
          if (res.d && res.d.ConfigValue) {
            const routeObj = JSON.parse(res.d.ConfigValue)
            let urlJson = this.data.urlJson
            for (let key in routeObj) {
              urlJson[key] = routeObj[key]
            }
            this.setData({
              urlJson,
            })
          }
        },
        errorCallback: err => {},
      })
    },

    gotoPage (e) {
      const url = e.currentTarget.dataset.url
      if (url) {
        const type = e.currentTarget.dataset.routeType
        const pages = getCurrentPages()
        const currentPage = pages[pages.length - 1]
        console.log(currentPage)
        if (currentPage.pageUrl != url) {
          common.goRoutePage(url, type || 'navigateTo', false, true)
        }
      }
    },
  })
)
