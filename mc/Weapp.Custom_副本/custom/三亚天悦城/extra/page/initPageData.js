/**
 * 首页、个人中心、自定义页面通用数据整合
 * @author shenyang11
 * @datetime 2020-7-3
 */
const siteCommon = require('../../utils/config/site.js')
const common = require('../../utils/common.js')
const getData = require('./getData.js')
const api = require('../../utils/config/api.js')
const { getLocationPoint } = require('../../utils/util/locationUtil.js')
const app = getApp()
var that
const templates = [{
  key: 1,
  value: 'focusPhotos',
  convert: function (data) {
    for (var i = 0; i < data.PhotoInfoList.length; i++) {
      data.PhotoInfoList[i].Photo = common.formatImgUrl(data.PhotoInfoList[i].Photo, data.DisplayWidth, data.DisplayHeight, 4, 80, '_raw')
    }
    data.curMcwxSwiperIdx = 0
    data.showDots = data.PhotoInfoList.length > 1 && (data.IsFull || data.IsBow) ? true : false
    data.indicatorColor = '#fff'
    data.indicatorActiveColor = '#f5a623'
    // 处理圆角、边距和描边
    var obj = {}
    if (data.Attributes) {
      data.Attributes.map(item => {
        if (item.Name == 'sub-border') {
          obj[item.Name] = item.Value
        } else {
          if (item.Value == '1px') {
            obj[item.Name] = item.Value.replace(/px/g, 'rpx')
          } else {
            obj[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
          }
        }
      })
    }
    data.attr = obj
    data.swiperHeight = data.IsFull ? `${app.globalData.windowHeight}px` : `${(data.DisplayHeight / data.DisplayWidth) * (750 - (data.attr['padding-left'] || '').replace(/rpx/g, '') * 2)}rpx`
    // 判断是否有视频
    if (data.FocusVideo && data.VideoType == 2) {
      data.auto = false // 自动轮播
      data.PhotoInfoList.unshift({
        Photo: common.formatImgUrl(data.VideoCover, data.DisplayWidth, data.DisplayHeight, 4, 80, '_raw'),
        isVideo: true,
      })
    } else {
      data.auto = true
    }
    data.play = false
    return data
  },
},
{
  key: 101,
  value: 'userInfo',
  convert: function (res) {
    res.jifen = getApp().globalData.jifen
    res.isLogin = common.isLogin()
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
    // 判断是否有积分这个选项
    res.refreshStatus = false
    res.ButtonList.map(item => {
      if (item.ButtonType == 4 && item.Display) {
        res.refreshStatus = true
      }
    })
    res.UnReadNoticeCount = 0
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
            str.split('?')[1].split('&').map(item => {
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
    res.isLogin = common.isLogin()
    return res
  },
}, {
  key: 103,
  value: 'userCardPlus',
  convert: function (res) {
    return res
  },
}, {
  key: 14,
  value: 'emplty',
  convert: function (res) {
    return res
  },
},
{
  key: 108,
  value: 'distribution',
  convert: function (res) {
    return res
  },
},
{
  key: 109,
  value: 'tuanShopping',
  convert: function (res) {
    return res
  },
},
{
  key: 110,
  value: 'shopList',
  convert: function (res) {
    return res
  },
},
{
  key: 111,
  value: 'shoppingLimit',
  convert: function (res) {
    return res
  },
},
{
  key: 112,
  value: 'shoppingLimitNormal',
  convert: function (res) {
    return res
  },
},
{
  key: 114,
  value: 'floatNavi',
  convert: function (res) {
    if (res.BuoyMenuItem && res.BuoyMenuItem.Photo) {
      res.BuoyMenuItem.Photo = common.formatImgUrl(res.BuoyMenuItem.Photo, 106, 106, 1, 80, '_raw')
    }
    return res
  },
},
{
  key: 115,
  value: 'userkb',
  convert: function (res) {
    const _data = res
    _data.isLogin = common.isLogin()
    if (_data.UserCardAvatar) {
      _data.UserCardAvatar = common.formatImgUrl(_data.UserCardAvatar, 100, 100, 1, 80, '_raw')
    }
    if (_data.UserCardBgImg) {
      _data.UserCardBgImg = common.formatImgUrl(_data.UserCardBgImg)
    }
    _data.bgStyle = ''
    if (_data.UserCardBgImg && _data.DisplayEffect === 2) {
      _data.bgStyle += `background-image: url(${_data.UserCardBgImg});`
    }
    if (_data.UserCardColor && _data.DisplayEffect === 1) {
      _data.bgStyle += `background-color: ${_data.UserCardColor};`
    }
    _data.IsISVMemberNormal = false
    _data.IsAuthorized = false
    _data.wxmchid = ''
    _data.IsHasPendingPoint = false
    _data.MemberCardTemplateID = ''
    _data.showWxPoint = _data.SupportApplyList.findIndex((f) => f === 4) > -1
    return _data
  },
},
{
  key: 2,
  value: 'menu',
  valueCenter: 'ucMenu',
  convert: function (data) {
    let indexMenuType = data.IndexMenuType
    for (var i = 0; i < data.MenuItemList.length; i++) {
      if (!common.isNullOrEmpty(data.MenuItemList[i].Photo)) {
        data.MenuItemList[i].Photo = common.formatImgUrl(data.MenuItemList[i].Photo, 90, 90, 1, 80, '_raw')
      } else {
        data.MenuItemList[i].Photo = 'https://res.mallcoo.net/img/noimage1.png'
      }
      data.MenuItemList[i].animtetype = `atime${parseInt(Math.random() * 9 + 1)}`
    }
    let colwidth = 33.33
    if (indexMenuType == 0) {
      // 首页类型
      data.BgPhoto = data.BgPhoto ? common.formatImgUrl(data.BgPhoto, 750, 0, 3) : ''
      var cssCol = 'col-3'
      if (data.IndexMenuStyle == 5) {
        cssCol = 'col-5'
        colwidth = 20
      } else if (data.IndexMenuStyle == 4) {
        cssCol = 'col-4'
        colwidth = 25
      } else if (data.IndexMenuStyle == 3) {
        cssCol = 'col-3'
        colwidth = 33.33
      }
      data.cssCol = cssCol
    }
    if (data.RevealEffect === 2) {
      // 每列行数
      // data.RevealRows = 1
      // 计算滚动条长度
      data.scrollbarWidth = 0
      // 列数
      let rowNumber = Math.ceil(data.MenuItemList.length / (data.RevealRows * data.IndexMenuStyle))
      // 每列icons数
      let rowItemNumber = data.RevealRows * data.IndexMenuStyle
      data.rows = []
      // 末列个数
      let lastRowNumber = data.MenuItemList.length - (rowNumber - 1) * rowItemNumber
      for (var i = 0; i < rowNumber; i++) {
        if (i === rowNumber - 1 && i !== 0) {
          data.rows.push({
            MenuItemList: data.MenuItemList.slice(i * rowItemNumber, data.MenuItemList.length),
            lastRowWidth: '100%',
            lastRowIconWidth: `${colwidth}%`,
          })
          data.scrollbarWidth = ((100 / ((rowNumber - 1) * 100 + Math.ceil(lastRowNumber / data.RevealRows) * colwidth)) * 32).toFixed(2)
        } else {
          data.rows.push({
            MenuItemList: data.MenuItemList.slice(i * rowItemNumber, i * rowItemNumber + rowItemNumber),
            lastRowWidth: '100%',
            lastRowIconWidth: `${colwidth}%`,
          })
        }
      }
    }
    if (data.BgChoise === 2 || data.BgChoise === 3) {
      data.BgColor = 'none'
    }
    return data
  },
},
{
  key: 5,
  value: 'navi',
  convert: function (data) {
    var css_pos_sideBar = ''
    if (data && data.NaviLeftStyle == 0 && data.NaviRightStyle) {
      css_pos_sideBar = 'posAb-top'
      data.css_pos_sideBar = css_pos_sideBar
    }
    if (data) {
      var isNaviFloat = data ? data.IsNaviFloat : false
      if (data.HasSideBar && data.SideBar == 1 && data.NaviRightStyle == 0) {
        isNaviFloat = true
      }
      data.isNaviFloat = isNaviFloat
    }
    var tImgOpen = 'https://res.mallcoo.net/mobile/css/1.0.0/images/leftMenu.png'
    if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
      tImgOpen = common.formatImgUrl(data.SideBarOpenIcon, 54, 54, 2, 80, '_raw', 2)
    }
    data.tImgOpen = tImgOpen
    data.mTopStyle = `padding-top:${getApp().globalData.statusBarHeight}px`
    data.navComStyle = `top:${getApp().globalData.statusBarHeight + 44}px;padding-top: 26rpx;`
    var cssSideBar = 'menu_default'
    if (data.IsCustomerSideBarMenuIcon) {
      cssSideBar = ''
    }
    data.cssSideBar = cssSideBar
    // 左侧功能
    var cssNavi = '',
      cssNaviStyle = '',
      photoForNameType
    if (data.NaviLeftAlign == 1 && data.NaviRightStyle == 0 && !data.HasSideBar) {
      cssNavi = 'taL'
      cssNaviStyle = 'padding-left: 10px;'
    }
    if (!common.isNullOrEmpty(data.NaviLeftPhoto)) {
      data.NaviLeftPhoto = common.formatImgUrl(data.NaviLeftPhoto, 1, 60, 4, 80, '_raw')
    }
    data.cssNavi = cssNavi
    data.cssNaviStyle = cssNaviStyle
    // 右侧功能
    data.NaviRightPhoto = common.formatImgUrl(data.NaviRightPhoto, 50, 50, 4, 80, '_raw')
    data.leftMenuState = 'left_menu'
    data.maskState = 'mask'
    var leftSideList = data ? data.SideBarButtonList || [] : []
    data.SideBarTopPhoto = common.formatImgUrl(data.SideBarTopPhoto, 280, 180, 2, 80, '_raw', 2)
    for (var i = 0; i < leftSideList.length; i++) {
      var lsbWidth = leftSideList[i].PhotoWidth
      var lsbHeight = leftSideList[i].PhotoHeight
      lsbWidth = !common.isNullOrEmpty(lsbWidth) && lsbWidth > 0 ? lsbWidth : 42
      lsbHeight = !common.isNullOrEmpty(lsbHeight) && lsbHeight > 0 ? lsbHeight : 42
      leftSideList[i].PhotoWidth = lsbWidth
      leftSideList[i].PhotoHeight = lsbHeight
      leftSideList[i].Photo = common.formatImgUrl(leftSideList[i].Photo, lsbWidth, lsbHeight, 1, 80, '_raw', 2)
      if (data.SideBarButtonStyle == 2) {
        if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
          leftSideList[i].PhotoForName = common.formatImgUrl(leftSideList[i].PhotoForName, 180, 70, 0, 80, '_raw', 2)
          photoForNameType = 1
        } else {
          leftSideList[i].PhotoForName = common.formatImgUrl(leftSideList[i].PhotoForName, 124, 40, 4, 80, '_raw', 2)
          photoForNameType = 2
        }
        if (leftSideList[i].PhotoForNameWidth != 0 && leftSideList[i].PhotoForNameHeight != 0) {
          var h = photoForNameType == 1 ? 27 : 20
          var w = (h * leftSideList[i].PhotoForNameWidth) / leftSideList[i].PhotoForNameHeight
          leftSideList[i].PhotoForNameStyle = `width:${w * 2}rpx;height:${h * 2}rpx;`
        } else {
          leftSideList[i].PhotoForNameStyle = ''
        }
      }
    }
    data.SideBarButtonList = leftSideList
    var lImgOpen = 'https://res.mallcoo.net/mobile/css/1.0.0/images/Left_menu.png'
    var lImgClose = 'https://res.mallcoo.net/mobile/css/1.0.0/images/close.png'
    if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
      lImgOpen = common.formatImgUrl(data.SideBarOpenIcon, 54, 54, 2, 80, '_raw', 2)
    }
    if (!common.isNullOrEmpty(data.SideBarCloseIcon)) {
      lImgClose = common.formatImgUrl(data.SideBarCloseIcon, 54, 54, 2, 80, '_raw', 2)
    }
    data.SideBarOpenIcon = lImgOpen
    data.SideBarCloseIcon = lImgClose
    if (data.SideBarContent) {
      data.SideBarContent = JSON.parse(data.SideBarContent)
    }

    if (data.SideBarStyle4Content) {
      data.SideBarStyle4Content = JSON.parse(data.SideBarStyle4Content)
    }

    // 处理位置数据
    if (data.SideBar == 3) {
      // 整理数组
      if (data.SideBarContent) {
        let arr = [].concat(
          ...data.SideBarContent.map((item, index) => {
            return item.Mall
          })
        )
        data.arr = arr
        getApp().globalData.mallInfoList = data.SideBarContent
      }
      data.isLocating = false
      data.locationFailed = false
      data.nearbyMallList = []
    }

    if (data.SideBar == 4) {
      // 整理数组
      if (data.SideBarStyle4Content) {
        getApp().globalData.mallInfoList = data.SideBarStyle4Content
      }
    }
    return data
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
          _height = _height - 16
        } else if (data.attr['margin-between'] == '1rpx') {
          data.paddingBetween = '1rpx'
        } else {
          data.paddingBetween = '0rpx'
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
// 活动组件
{
  key: 15,
  value: 'activity',
  convert: function (data) {
    data.TitlePhoto = data.TitlePhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
    data.BtnPhoto = data.BtnPhoto ? data.BtnPhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/') : ''
    var attr = {}
    if (data.Attributes) {
      data.Attributes.map((item, index) => {
        attr[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
      })
    }
    data.attr = attr
    return data
  },
},
// 优惠组件
{
  key: 16,
  value: 'discount',
  convert: function (data) {
    data.TitlePhoto = data.TitlePhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
    data.BtnPhoto = data.BtnPhoto ? data.BtnPhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/') : ''
    data.promotionUrl = `${getApp().globalData.domain}a/hui/${app.globalData.mallId}/promotion/index?t=2&orderF=5&IsNew=true`
    var attr = {}
    if (data.Attributes) {
      data.Attributes.map((item, index) => {
        attr[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
      })
    }
    data.attr = attr
    return data
  },
},
// 积分换礼
{
  key: 17,
  value: 'exchange',
  convert: function (data) {
    data.TitlePhoto = data.TitlePhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
    data.BtnPhoto = data.BtnPhoto ? data.BtnPhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/') : ''
    var attr = {}
    if (data.Attributes) {
      data.Attributes.map((item, index) => {
        attr[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
      })
    }
    data.attr = attr
    data.jifen = getApp().globalData.jifen
    return data
  },
},
// 商品瀑布流
{
  key: 21,
  value: 'shopWaterfall',
  convert: function (data) {
    data.top = `${getApp().globalData.statusBarHeight + 44}px`
    var attr = {}
    if (data.Attributes) {
      data.Attributes.map((item, index) => {
        attr[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
      })
    }
    data.attr = attr
    return data
  },
},
// 商品2.0
{
  key: 113,
  value: 'shoppingModel',
  convert: function (data) {
    data.top = `${getApp().globalData.statusBarHeight + 44}px`
    var attr = {}
    if (data.Attributes) {
      data.Attributes.map((item, index) => {
        attr[item.Name] = item.Value ? (`${item.Value.replace(/px/g, '') * 2}rpx`) : ''
      })
    }
    data.attr = attr
    return data
  },
},
{
  key: 116,
  value: 'payMemberCard',
  convert: (data) => {
    data.isLogin = common.isLogin()
    return data
  },
},
{
  key: 117,
  value: 'payMemberBottom',
  convert: (data) => {
    data.isLogin = common.isLogin()
    return data
  },
},
{
  key: 118,
  value: 'payMemberModal',
  convert: (data) => {
    data.isLogin = common.isLogin()
    return data
  },
},
// 瀑布流组件
{
  key: 18,
  value: 'waterfall',
  convert: function (data) {
    // 处理圆角、描边和左右边距
    var obj = {}
    data.Attributes = data.Attributes.map(item => {
      if (item.Name == 'sub-border') {
        obj[item.Name] = item.Value
      } else {
        obj[item.Name] = item.Value.replace(/px/g, 'rpx')
      }
      if (item.Name == 'margin-between') {
        obj['between'] = `${Math.floor(item.Value.replace(/px/g, '') / 2)}rpx`
      }
    })
    // 获取累加的高度
    var getHeight = function (arr) {
      var total = 0
      arr.map((item, index) => {
        total += item.Height
      })
      return total
    }
    data.attr = obj
    // 处理图片数据
    var imgArr = data.Blocks[0].Contents // 所有的源数据
    var left = [] // 左边数组
    var right = [] // 右边数组
    // 处理数据
    imgArr.map((item, index) => {
      var leftHeight = getHeight(left) // 获取左边的高度
      var rightHeight = getHeight(right) // 获取右边的高度
      item.Photo = `https://i1.mallcoo.cn/${item.Photo.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
      if (leftHeight > rightHeight) {
        right.push(item)
      } else {
        left.push(item)
      }
    })
    data.leftArr = left
    data.rightArr = right
    return data
  },
},
{
  key: 19,
  value: 'memberCenter',
  convert: function (data) {
    data.isLogin = common.isLogin()
    data.url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
    var url = that.pageUrl // getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId;//+ '/center'
    data.cardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(url)}`
    data.quanUrl = `${getApp().globalData.domain}a/coupon/${+getApp().globalData.mallId}`
    data.loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
    data.jifen = getApp().globalData.jifen
    data.hasAuthorized = false
    data.wxmchid = ''
    data.IsHasPendingPoint = false
    data.showWxPoint = data.SupportApplyList.findIndex((f) => f === 4) > -1
    return data
  },
},
// 长图
{
  key: 20,
  value: 'longimg',
  convert: function (data) {
    data.leftArr = [] // 左边数组
    data.rightArr = [] // 右边数组
    var obj = {}
    if (data.Attributes) {
      data.Attributes.map(item => {
        obj[item.Name] = `${item.Value.replace(/px/g, '') * 2}rpx`
      })
      data.attr = obj
    }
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
    }
    return data
  },
},
{
  key: 12,
  value: 'Article',
  convert: function (data) {
    var htmlDecode = function (value) {
      return !value ? value : String(value).replace(/&gt;/g, '>').replace(/&lt;/g, '<').replace(/&quot;/g, '"').replace(/&amp;/g, '&')
    }
    data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${data.BgColor} !important;">${htmlDecode(data.Content)}</div>`
    return data
  },
},
{
  key: '三亚天悦城-首页-热门活动',
  value: 'customHomeActivity',
  convert: function (data) {
    return data
  },
},
{
  key: '三亚天悦城-个人中心-用户信息',
  value: 'customCenterInfor',
  convert: function (data) {
    data.isLogin = common.isLogin()
    data.loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(that.pageUrl)}`
    return data
  },
},
]

// 定制模板兼容
let temps = []
try {
  temps = require('../../extra/page/templateMapping_c').templates
} catch (error) {
  temps = []
}
const templateMaping = [...templates, ...temps]

function setPage (page) {
  that = page
  common.extend(page, ext)
}

var ext = {
  autologinCallback: function () {
    if (that.data.needRenderLoginTemps && common.isLogin()) {
      that.getUserAndMallCard()
      that.renderLoginTemps(that.data.renderData)
    }
  },
  _click () {
    that.setData({
      isShowPhone: true,
    })
  },
  closePhone () {
    that.setData({
      isShowPhone: false,
    })
  },
  // 播放视频
  showVideo: function (e) {
    that.data.pageJson.map((item, index) => {
      if (item && item.ID == e.currentTarget.dataset.id) {
        var obj = `pageJson[${index}].play`
        that.setData({
          [obj]: true,
          obj,
        }, function () {
          that.myVideo.play()
        })
      }
    })
  },
  // 隐藏停止视频播放
  hideVideo: function (e) {
    that.data.pageJson.map((item, index) => {
      if (item && item.ID == e.currentTarget.dataset.id) {
        var obj = `pageJson[${index}].play`
        that.setData({
          [obj]: false,
          obj,
        }, function () {
          that.myVideo.pause()
        })
      }
    })
  },
  // 播放结束
  endVideo () {
    that.setData({
      [that.data.obj]: false,
    })
  },
  directMallGet: function () { },
  closecallback () {
    that.setData({
      isAddminiShow: false,
    })
  },
  addMini: function () {
    // 小程序收藏指引
    let scene = that.data.scene
    let nowTime = Date.now()
    if (scene != 1001 && scene != 1089 && scene != 1103 && scene != 1104) {
      let addMiniTime = common.getCookie('_addMiniTime')
      if (common.isNullOrEmpty(addMiniTime)) {
        that.setData({
          isAddminiShow: true,
        })
        common.setCookie('_addMiniTime', nowTime)
      } else {
        let timeDiff = (nowTime - addMiniTime) / 1000 / 3600 / 24
        console.log(`timeDiff = ${timeDiff}`)
        // 未收藏小程序7天提醒一次
        if (timeDiff > 7) {
          that.setData({
            isAddminiShow: true,
          })
          common.setCookie('_addMiniTime', nowTime)
        }
      }
    } else {
      common.setCookie('_addMiniTime', nowTime)
    }
  },
  // 重载页面的内容
  loadPageData: function (reloadCallback) {
    that.longImgStatus = false
    that.setData({
      isShowLoading: true,
    })
    // 创建video实例
    that.myVideo = wx.createVideoContext('myVideo')
    that.myVideo.stop()

    var pageJson = getData.getPageData(that, that.data.loadPageData, templateMaping,
      function (res, d) {
        that.setData({
          renderData: res,
        })
        var globalSetting = d
        var mainStyle = `background-color: ${globalSetting.BgColor};min-height:100vh;`
        wx.setBackgroundColor({
          backgroundColorBottom: common.hexify(globalSetting.BgColor),
          backgroundColorTop: common.hexify(globalSetting.BgColor),
        })
        if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
          globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
          mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
        }

        // 小程序收藏指引
        if (globalSetting.IsCollect) {
          that.addMini()
        }
        // if (globalSetting.IsGrayTheme) {
        //   that.setData({
        //     IsGrayTheme: 'graytheme',
        //   })
        // } //灰白主题
        // 先初始化值再设置值
        that.setData({
          pageJson: [],
          mainStyle: '',
          mainClass: '',
          menuBottom: '',
          bottomMenuHeight: '',
          fAdBottom: '',
          isFirstIn: false,
        })
        // 加一些活动数据
        if (common.isLogin()) {
          that.getUserAndMallCard()
          that.renderLoginTemps(res)
        } else {
          that.setData({
            needRenderLoginTemps: true,
          })
        }

        res.map((item, index) => {
          if (item) {
            item.playTime = 0
            if (item.PageAsse == 15) {
              // 活动
              that.getActivityList(item)
            } else if (item.PageAsse == 16) {
              // 优惠
              that.getPromotionList(item)
            } else if (item.PageAsse == 17) {
              // 积分
              that.getGiftInfo(item)
            } else if (item.PageAsse == 20) {
              that.longImgData = item
              // 重置页面index
              that.data.longImgPageIndex = 1
              that.getLongImgData()
            } else if (item.Name === '三亚天悦城-首页-热门活动') {
              that.getNewlist()
            } else if (item.Name === '三亚天悦城-个人中心-用户信息') {
              that.getUserAndMallCard(true, () => {
                that.getCardlist()
                that.getMallCardList()
                that.getMyCouponCount()
              })
              that.getMemberRaidersCard()
              that.getMallCardUpCondition()
            }
          }
        })
        // 更新数据
        that.setData({
          pageJson: res,
          mainStyle: mainStyle,
          mainClass: 'wrap wrap_v2',
        })

        that.setMenuBottom(globalSetting.BgColor)

        // wx.hideLoading()
        setTimeout(() => {
          that.setData({
            isShowLoading: false,
          })
        }, 2200)
        reloadCallback && reloadCallback()
      },
      function () {
        // 如果电商首页未配置。跳转旧电商首页
        if (that.data.loadPageData.PageType === 5) {
          var url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/index`
          common.goRoutePage(url, 'redirectTo', false)
        } else if (that.data.loadPageData.PageType === 6) {
          var url = `${getApp().globalData.domain}a/vip/${getApp().globalData.mallId}/home`
          common.goRoutePage(url, 'redirectTo', false)
        } else {
          setTimeout(() => {
            that.setData({
              isShowLoading: false,
            })
          }, 2200)
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      }
    )
  },
  renderLoginTemps (res) {
    res.map((item) => {
      if (item) {
        item.playTime = 0
        item.isLogin = true
      }
    })
    let checkPageAsse = (val) => {
      return res.findIndex(f => f && f.PageAsse === val) > -1
    }
    if (checkPageAsse(19) || checkPageAsse(2) || checkPageAsse(13)) {
      that.getMyCouponCount()
    }
    if (checkPageAsse(19) || checkPageAsse(115)) {
      that.getQueryUserAuthStatus()
    }
    if (checkPageAsse(115)) {
      that.getIsMember()
      that.getWxMemberConfig()
    }
    if (checkPageAsse(101)) {
      that.getNoticeFavoriteAndCheckinCount()
      that.getUnreadMsg()
    }
    if (checkPageAsse(102)) {
      that.getMemberGradeSetting()
      that.getUserGiftPackage()
      that.getUserGiftPackageForMemerInfo()
    }
    if (checkPageAsse(103)) {
      that.getMemberPlus()
    }
    if (checkPageAsse(108)) {
      that.getDistribtutionSummary()
    }
    if (checkPageAsse(2)) {
      that.getNewTip()
    }
    that.setData({
      pageJson: res,
      needRenderLoginTemps: false,
    })
  },
  getNewTip () {
    common.invokeAPI(`${getApp().globalData.domain}api/goldpark/Member/GetNewTip`, {
      MallId: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (res.m === 1) {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 2) {
                pageJson[item].showtipnew = res.d
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  setNewTip (e) {
    const { taroption, showtipnew } = e.currentTarget.dataset
    if (taroption === 220 && showtipnew) {
      common.invokeAPI(`${getApp().globalData.domain}api/goldpark/Member/SetNewTip`, {
        MallId: getApp().globalData.mallId,
      }, {
        successCallback: function (res) { },
        errorCallback: function (res) { },
      })
    }
  },
  gotoLogin (e) {
    let url = that.pageUrl
    common.goAuthPage(url)
  },
  // 页面上拉触底
  reachBottom () {
    console.log('页面上拉触底')
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        if (!that.longImgStatus) {
          that.data.longImgPageIndex++
          that.getLongImgData()
        }
      } else if (res && res.PageAsse == 21) {
        if (!that.selectComponent('#shop-wf')) return
        if (!that.selectComponent('#shop-wf').data.loading && res.ProductShowType !== 3) {
          that.selectComponent('#shop-wf').getMoreList()
        }
      }
    })
  },
  gotoUserInfo: function () {
    if (common.isLogin()) {
      common.goRoutePage(`${that.data.urlJson.userinfoUrl}?redirectUrl=${encodeURIComponent(that.pageUrl)}`)
    } else {
      common.goAuthPage(that.pageUrl)
    }
  },
  // 关闭二维码，条形码
  codeClose: function () {
    let codeJson = that.data.codeJson
    codeJson.codeHide = true
    that.setData({
      codeJson: codeJson,
    })
    clearInterval(that.data.setListInterval)
  },
  // 获取图片的宽高
  imgLoad (e) {
    var allLoad = true
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        res.imgArr[e.currentTarget.dataset.index].width = e.detail.width
        res.imgArr[e.currentTarget.dataset.index].height = e.detail.height
        // 判断是否全部加载完毕
        res.imgArr.map(item => {
          if (!item.height) {
            allLoad = false
          }
        })
      }
    })
    // 校验是否加载完毕
    if (allLoad) {
      that.setLongImgArr()
    }
  },
  // 设置数组的位置
  setLongImgArr () {
    var sourceArr = []
    var leftArr = []
    var rightArr = []
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        sourceArr = res.imgArr
      }
    })
    // 处理数据
    sourceArr.map((item, index) => {
      var leftHeight = that.getHeight(leftArr) // 获取左边的高度
      var rightHeight = that.getHeight(rightArr) // 获取右边的高度
      if (leftHeight > rightHeight) {
        rightArr.push(item)
      } else {
        leftArr.push(item)
      }
    })
    var arr = that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        res.leftArr = leftArr
        res.rightArr = rightArr
      }
      return res
    })
    that.setData({
      pageJson: arr,
    })
  },
  getHeight (arr) {
    if (arr.length == 0) return 0
    // 计算各个位置的高度
    var total = 0
    arr.map((item, index) => {
      var imgHeight = (item.height / item.width) * 331
      var titleHeight = item.t ? 28 + 12 : 0
      var subtitleHeight = item.s ? 24 + 16 : 0
      var authorHeight = item.a ? 67 : 0
      var zanHeight = (item.rc == 0 || item.lc == 0 || item.rc || item.lc) && !item.iol && !item.isndb ? 62 : 0
      // console.log(index, imgHeight, titleHeight, subtitleHeight, authorHeight, zanHeight)
      // var totalImg = imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight;
      total += imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight
    })
    return total
  },
  getLongImgData () {
    let postData = {
      mallid: getApp().globalData.mallId,
      pi: that.data.longImgPageIndex,
      ps: 10,
      cid: that.longImgData.CategoryID,
      scid: that.longImgData.SubCategoryID,
    }
    // var index = that.data.longImgPageIndex
    var arr = that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        res.loading = true
      }
      return res
    })
    that.setData({
      pageJson: arr,
    })
    common.invokeAPI(`${getApp().globalData.domain}api/content/article/GetList?_type=3`, postData, {
      successCallback (res) {
        // that.data.longImgPageIndex = index
        if (res.d.l.length == 0 || res.d.l.length < 10) {
          // 没有数据了或者没有下一页了
          var arr2 = that.data.pageJson.map(res => {
            if (res && res.PageAsse == 20) {
              res.loading = false
            }
            return res
          })
          that.setData({
            pageJson: arr2,
          })
          if (res.d.l.length == 0) {
            that.longImgStatus = true // true代表已经不需要触底加载了
            return
          } else {
            that.longImgStatus = true // true代表已经不需要触底加载了
          }
        }
        var arr = res.d.l
        var pageJson = that.data.pageJson
        arr.map(item => {
          item.p = `https://i1.mallcoo.cn/${item.p.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
          if (item.iol) {
            item.url = item.olu
          } else {
            item.url = `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=${item.ID}&t=${item.t}`
          }
        })
        pageJson = pageJson.map(res => {
          if (res && res.PageAsse == 20) {
            if (that.data.longImgPageIndex != 1) {
              res.imgArr = res.imgArr.concat(arr)
            } else {
              res.imgArr = arr
            }
            res.loading = false
          }
          return res
        })
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback (res) { },
    }
    )
  },
  // 关闭打开二维码弹窗
  changeCodeStatus (e) {
    var obj = {}
    that.data.pageJson.map((item, index) => {
      if (item && item.PageAsse == 19) {
        obj = `pageJson[${index}].userInfo.codeHide`
        if (that.data.pageJson[index].userInfo.codeHide) {
          clearInterval(that.data.setListInterval)
        } else {
          // 获取
          that.getMallCard(e)
        }
        that.setData({
          [obj]: !that.data.pageJson[index].userInfo.codeHide,
        })
      }
    })
  },
  // 获取未读消息数、关注品牌数、签到次数
  getNoticeFavoriteAndCheckinCount: function () {
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetNoticeFavoriteAndCheckinCount`, {
      MallId: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (res.d != null) {
          let isOpenCheckIn = res.d.IsOpenCheckin
          that.setData({
            isOpenCheckIn: isOpenCheckIn,
          })
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 101) {
                pageJson[item].NoticeInfo = res.d
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 获取消息中心2.0未读消息
  getUnreadMsg () {
    common.invokeAPI(`${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`, {
      mallId: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (res.d != null) {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 101) {
                pageJson[item].UnReadNoticeCount = res.d.count
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
    })
  },
  // 获取升降级规则
  getMemberGradeSetting: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMemberGradeSetting`, postData, {
      successCallback: function (res) {
        if (res.d != null) {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 102) {
                let result = res.d
                let rurl = ''
                if(result.StrategyType == 1){
                  rurl = that.data.urlJson.raidersUrl
                }else if(result.StrategyType == 2){
                  rurl = result.StrategyURL
                }else{
                  rurl = ''
                }
                pageJson[item].IsCardAutoUpgrade = res.d.IsCardAutoUpgrade
                pageJson[item].radiersUrl = rurl
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 新人礼包
  getUserGiftPackage: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
      GiftPackageType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserGiftPackage`, postData, {
      successCallback: function (res) {
        if (res.d != null) {
          let giftList = res.d
          for (var item in giftList) {
            if (!giftList[item].IsGet) {
              let url = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${giftList[item].GiftPackageRefID}&giftPackageID=${giftList[item].GiftPackageID}`
              giftList[item].url = url
            }
          }
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 102) {
                pageJson[item].giftList = giftList
              }
            }
            that.setData({
              pageJson: pageJson,
            })
            // console.log(JSON.stringify(that.data.pageJson))
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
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
    var postData = {
      MallId: getApp().globalData.mallId,
      GiftPackageType: 2,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserGiftPackage`, postData, {
      successCallback: function (res) {
        if (res.d != null) {
          let giftMemerberList = res.d
          for (var item in giftMemerberList) {
            if (!giftMemerberList[item].IsGet) {
              let url = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${giftMemerberList[item].GiftPackageRefID}&giftPackageID=${giftMemerberList[item].GiftPackageID}`
              giftMemerberList[item].url = url
            }
          }
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 102) {
                pageJson[item].giftMemerberList = giftMemerberList
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      },
      errorCallback: function (res) {
        // that.showError(res);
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
    that.setData({
      giftHide: true,
    })
  },

  // 关闭完善个人资料礼包
  giftMemerberDel: function () {
    that.setData({
      giftMemerberHide: true,
    })
  },
  // 查询是否开通支付即积分
  getQueryUserAuthStatus () {
    const postData = {
      MallId: getApp().globalData.mallId,
      AppID: getApp().globalData.appId,
      ChannelUserId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      OffLinePayChannel: 2,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/pay/OfflineAccount/QueryUserAuthStatus`, postData, {
      successCallback: function (res) {
        if (res.m === 1 && res.d) {
          let pageJson = that.data.pageJson
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 19) {
              const IsAuthorized = `pageJson[${index}].IsAuthorized`
              const hasAuthorized = `pageJson[${index}].hasAuthorized`
              that.setData({
                [IsAuthorized]: res.d.AuthorizeState == 2 ? true : false,
                [hasAuthorized]: true,
              })
            }
            if (item && item.PageAsse == 115) {
              const IsAuthorized = `pageJson[${index}].IsAuthorized`
              that.setData({
                [IsAuthorized]: res.d.AuthorizeState == 2 ? true : false,
              })
            }
          })
          if (res.d.AuthorizeState == 2) {
            that.getQueryUserPointCommitStatus()
          }
        }
      },
      errorCallback: function () {
        let pageJson = that.data.pageJson
        pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            const IsAuthorized = `pageJson[${index}].IsAuthorized`
            const hasAuthorized = `pageJson[${index}].hasAuthorized`
            that.setData({
              [IsAuthorized]: false,
              [hasAuthorized]: true,
            })
          }
          if (item && item.PageAsse == 115) {
            const IsAuthorized = `pageJson[${index}].IsAuthorized`
            that.setData({
              [IsAuthorized]: false,
            })
          }
        })
      },
    })
    that.getWxMchInfo()
  },
  // 查询积分补录
  getQueryUserPointCommitStatus () {
    const postData = {
      MallId: getApp().globalData.mallId,
      AppID: getApp().globalData.appId,
      ChannelUserId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      OffLinePayChannel: 5,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/pay/OfflineAccount/QueryUserPointCommitStatus`, postData, {
      successCallback: function (res) {
        if (res.m === 1 && res.d) {
          let pageJson = that.data.pageJson
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 19) {
              const IsHasPendingPoint = `pageJson[${index}].IsHasPendingPoint`
              that.setData({
                [IsHasPendingPoint]: res.d.IsHasPendingPoint,
              })
            }
            if (item && item.PageAsse == 115) {
              const IsHasPendingPoint = `pageJson[${index}].IsHasPendingPoint`
              that.setData({
                [IsHasPendingPoint]: res.d.IsHasPendingPoint,
              })
            }
          })
        }
      },
    })
  },
  // 获取微信商圈商户号
  getWxMchInfo: function () {
    var url = `${getApp().globalData.domain}api/pay/mppay/GetWxMchInfo`
    var data = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(url, data, {
      successCallback: function (res) {
        if (res.d && res.d.MchId) {
          let pageJson = that.data.pageJson
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 19) {
              const wxmchid = `pageJson[${index}].wxmchid`
              that.setData({
                [wxmchid]: res.d.MchId || '',
              })
            }
            if (item && item.PageAsse == 115) {
              const wxmchid = `pageJson[${index}].wxmchid`
              that.setData({
                [wxmchid]: res.d.MchId || '',
              })
            }
          })
        }
      },
    })
  },
  // 查询开卡状态
  getIsMember: function () {
    var url = `${getApp().globalData.domain}api/user/WeixinMember/GetOpenCardStatus`
    const postData = {
      MallId: getApp().globalData.mallId,
      OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      UID: common.getUid(),
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
    }
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        let pageJson = that.data.pageJson
        pageJson.map((item, index) => {
          if (item && item.PageAsse == 115) {
            const IsISVMemberNormal = `pageJson[${index}].IsISVMemberNormal`
            that.setData({
              [IsISVMemberNormal]: res.d.IsISVMemberNormal ? 1 : 0,
            })
          }
        })
      },
    })
  },
  // 获取微信会员卡配置
  getWxMemberConfig () {
    var url = `${getApp().globalData.domain}api/user/WeixinMember/GetConfig`
    var data = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(url, data, {
      successCallback: function (res) {
        if (res.m === 1 && res.d) {
          let pageJson = that.data.pageJson
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 115) {
              const MemberCardTemplateID = `pageJson[${index}].MemberCardTemplateID`
              that.setData({
                [MemberCardTemplateID]: res.d.MemberCardTemplateID || '',
              })
            }
          })
        }
      },
    })
  },
  // 跳转会员卡包
  handleMember (e) {
    if (e.currentTarget.dataset.membercardtemplateid && e.currentTarget.dataset.ismembernormal) {
      wx.navigateToMiniProgram({
        appId: 'wxeb490c6f9b154ef9', // 固定为此 appId，不可改动
        path: 'pages/card_open/card_open',// 固定为此path
        // envVersion: 'release',//商家正式版小程序拉起正式版组件；若此时为商家体验版小程序拉起体验版组件，则envVersion传值trial（体验版拉起，需找微信支付产品单独开权限）
        extraData: {
          create_card_appid: common.getCookie(siteCommon.Cookie_WxOpenIDName),
          card_id: e.currentTarget.dataset.membercardtemplateid,
          activate_type: 'ACTIVATE_TYPE_NORMAL',// 指定跳转激活
        },
        success: function (res) {
          // console.log(res)
        },
      })
    } else {
      common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/businessCircle`)
    }
  },
  // 跳转商圈积分插件
  goBusinesscirclePlugin (e) {
    common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/businessCircle`)
  },
  // 我的券包，展示可用券数
  getMyCouponCount: function () {
    // 避免多个组件重复请求
    if (that.data.hasReqCoupon) {
      return
    }
    that.setData({
      hasReqCoupon: true,
    })
    var postData = {
      MallId: getApp().globalData.mallId,
      SearchType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
      successCallback: function (res) {
        let pageJson = that.data.pageJson
        var quanNum = res.d
        var obj = {}
        var loginStatus = ''
        var couponCount = {}
        that.setData({
          qbnum:quanNum,
        })
        pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            obj = `pageJson[${index}].quanNum`
            loginStatus = `pageJson[${index}].isLogin`
            that.setData({
              [obj]: quanNum,
              [loginStatus]: true,
            })
          } else if (item && (item.PageAsse == 2 || item.PageAsse == 13 || item.Name === '三亚天悦城-个人中心-用户信息')) {
            couponCount = `pageJson[${index}].CouponCount`
            that.setData({
              [couponCount]: quanNum,
            })
          }
        })

      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 电商用户分销
  getDistribtutionSummary () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Shopping}Distribution/Summary?_mid=${getApp().globalData.mallId}`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            data.withdrawURL = `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/index`
            data.disIncomeURL = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/user/disIncome`
            data.ordersURL = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/order/list`
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 108) {
                pageJson[item].distributionData = data
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
        }
      }, errorCallback (res) {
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
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/vip/API/MemberPlus/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd')
          let icon = data.Icon
          let isHaveIcon = true
          let url = data.DescUrl
          let rightUrl = `${getApp().globalData.domain}a/vip/${getApp().globalData.mallId}`
          let rightConfirmUrl = `${getApp().globalData.domain}a/vip/${getApp().globalData.mallId}/order/confirm`
          if (common.isNullOrEmpty(icon)) {
            isHaveIcon = false
          }
          data.DescUrl = url
          data.CurrentDate = currentDate
          data.rightUrl = rightUrl
          data.rightConfirmUrl = rightConfirmUrl
          data.isHaveIcon = isHaveIcon
          let pageJson = that.data.pageJson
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
            // .log("pageJsonpageJson= ", pageJson)
            that.setData({
              pageJson: pageJson,
            })
          }

        }
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 刷新会员卡
  refresh: function () {
    var intervalStarted = that.data.intervalStarted
    if (intervalStarted) {
      return
    }
    that.setData({
      intervalStarted: true,
    })
    that.getUserAndMallCard()
    var time = 30
    var setTimeInterval = setInterval(function () {
      that.setData({
        countdown: `${time}s`,
      })
      time--
      if (time <= 0) {
        clearInterval(that.data.setTimeInterval)
        that.setData({
          countdown: '刷新',
          intervalStarted: false,
        })
      }
    }, 1000)
    that.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  // 重新绑卡
  reOpenCard: function () {
    let syncErrCode = that.data.syncErrCode
    let isNotFillFieldForReCreateMallCard = that.data.isNotFillFieldForReCreateMallCard
    if (syncErrCode == 7) { // 开卡超时

    } else {
      if (isNotFillFieldForReCreateMallCard) { // 如果是绑卡，则 直接重置开卡任务，无需进开卡字段页面

      } else {
        let reOpenCardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/reopencard?redirectUrl=${encodeURIComponent(that.pageUrl)}`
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
    common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/ReCreateMallcard`, postData, {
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
    var redirect = that.pageUrl
    var obcUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
    var openCardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/register?redirectUrl=${encodeURIComponent(redirect)}` // 注册即开卡
    var ccUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?_type=changecard&redirectUrl=${encodeURIComponent(redirect)}`
    var loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
    var pointListUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
    var userRightUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    var checkInUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Checkin/Detail`
    var raidersUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
    var notOpenCheckTipUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Checkin/NotOpenCheckTip`
    let favourlistUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList` // 跳转链接
    let noticelistUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
    let userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
    let cardinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/cardinfo` // 完善会员资料
    let couponUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // 券包
    let contentUrl = `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/category/List` // 文章列表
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
      cardinfoUrl: cardinfoUrl,
      couponUrl,
      contentUrl,
    }
    that.setData({
      urlJson: urlJson,
    })
  },

  // 签到
  checkIn: function () {
    let isOpenCheckIn = that.data.isOpenCheckIn
    // if (!isOpenCheckIn){
    //   return
    // }
    if (!common.isLogin()) {
      common.goRoutePage(that.data.urlJson.loginUrl)
      return
    }
    let cardNo = that.data.cardNo
    if (cardNo) {
      common.goRoutePage(that.data.urlJson.checkInUrl)
    } else {
      // if (isOpenCheckIn) {
      wx.showModal({
        content: '未开通会员卡，是否去开通？',
        success: function (res) {
          if (res.confirm) { // 这里是点击了确定以后
            common.goRoutePage(that.data.urlJson.obcUrl)
          } else { }
        },
      })
    }
  },

  // 展示二维码、条形码
  getMallCard: function (e) {
    let type = e.currentTarget.dataset.type // 0: membercenter 1:usercard、userinfo

    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let obj = {}
          let userInfo = that.data.userInfo
          let barCode = encodeURIComponent(data.BarCode)
          let qrCode = encodeURIComponent(data.QrCode)
          let vCode = data.VerificationCode
          let refreshTime = data.RefreshTime
          let barCodeUrl = data.BarCode
          let qrCodeUrl = data.QrCode
          if (!common.isNullOrEmpty(barCode)) {
            barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
          }
          if (!common.isNullOrEmpty(qrCode)) {
            qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
          }


          if (type == 0) {
            let RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            let VerificationCode = data.VerificationCode
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            that.data.pageJson.map((item, index) => {
              if (item && item.PageAsse == 19) {
                obj = `pageJson[${index}].userInfo`
                userInfo.RefreshTime = RefreshTime
                userInfo.VerificationCode = VerificationCode
                that.setData({
                  [obj]: userInfo,
                })
              }
            })
          } else {
            let codeJson = that.data.codeJson
            codeJson.barCodeUrl = barCodeUrl
            codeJson.qrCodeUrl = qrCodeUrl
            codeJson.codeHide = false
            codeJson.RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            codeJson.VerificationCode = data.VerificationCode
            that.setData({
              codeJson: codeJson,
            })
          }

          if (data.RefreshTime > 0) {
            clearInterval(that.data.setListInterval)
            var setListInterval = setInterval(function () {
              that.getMallCardNew(e)
            }, data.RefreshTime * 1000)
            that.setData({
              setListInterval: setListInterval,
            })
          }
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  // 积分查询
  pointList: function () {
    let cardNo = that.data.cardNo
    if (cardNo) {
      common.goRoutePage(that.data.urlJson.pointListUrl)
    } else {
      wx.showModal({
        content: '未开通会员卡，是否去开通？',
        success: function (res) {
          if (res.confirm) { // 这里是点击了确定以后
            common.goRoutePage(that.data.urlJson.obcUrl)
          } else { }
        },
      })
    }
  },

  // 刷新会员卡信息
  refreshMember: function () {
    let ref = that.data.ref
    if (ref) {
      that.setData({
        ref: false,
      })
      var postData = {
        MallId: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMallCard`, postData, {
        successCallback: function (res) {
          let title = res.d.CardTitle
          let bonus = res.d.Bonus
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                pageJson[item].UserInfo.Bonus = bonus
                pageJson[item].UserInfo.CardTitle = title
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          }
          that.getUserAndMallCard(true)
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
      that.setData({
        ref: true,
      })
    }, 10000)
  },

  getMallCardNew: function (e) {
    let type = e.currentTarget.dataset.type
    if (type == 0) {
      let obj = {}
      let userInfo = that.data.userInfo
      that.data.pageJson.map((item, index) => {
        if (item && item.PageAsse == 19) {
          obj = `pageJson[${index}].userInfo`
          userInfo.qrCodeShowLoading = true
          that.setData({
            [obj]: userInfo,
          })
        }
      })
      setTimeout(() => {
        let userInfo = that.data.userInfo
        that.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            obj = `pageJson[${index}].userInfo`
            userInfo.qrCodeShowLoading = false
            that.setData({
              [obj]: userInfo,
            })
          }
        })
      }, 500)
    } else {
      let codeJson = that.data.codeJson
      codeJson.qrCodeShowLoading = true
      that.setData({
        codeJson: codeJson,
      })
      setTimeout(() => {
        let codeJson = that.data.codeJson
        codeJson.qrCodeShowLoading = false
        that.setData({
          codeJson: codeJson,
        })
      }, 500)
    }
    that.getMallCard(e)
  },

  // 获取会员的一些登录信息
  getUserAndMallCard (isRefresh, callback) {
    if (!common.isLogin()) {
      return
    }
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: (res) => {
        if (res.d) {
          // memberCenter组件
          let obj = {}
          let userInfo = {}
          let pageJson = that.data.pageJson
          var loginStatus = {}
          let isHaveMC = false
          pageJson.map((item, index) => {
            if (item && (item.PageAsse == 19 || item.PageAsse == 13)) {
              isHaveMC = true
              userInfo = res.d
              if (common.isNullOrEmpty(userInfo.Avatar)) {
                userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else if (userInfo.Avatar.indexOf('http') < 0) {
                userInfo.Avatar = getApp().globalData.domain_dynamicImagePath + userInfo.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/').replace(/mc/g, 'mc/')
              }
              obj = `pageJson[${index}].userInfo`
              loginStatus = `pageJson[${index}].isLogin`
            }
          })

          if (isHaveMC) {
            if (!common.isNullOrEmpty(userInfo.QrCode)) {
              var qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${userInfo.QrCode}&w=440&h=440`
              var barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${userInfo.BarCode}&w=710&h=140`
            }
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            userInfo.codeHide = false
            that.setData({
              [obj]: userInfo,
              [loginStatus]: true,
              userInfo: userInfo,
            })
          }

          // userinfo组件、usercard组件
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
          let userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
          let noticelistUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
          let favourlistUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList?` // 跳转链接
          let syncErrCode = info.SyncErrCode
          let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard
          let avatar = !!that.data.userAvatarUrl ? that.data.userAvatarUrl : info.Avatar
          info.Sex = sex
          if (!common.isNullOrEmpty(avatar) && common.isLogin()) {
            // info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw'); + ")";
            info.mAvatar = `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')}`; +')'
          } else {
            info.mAvatar = `background-image:url(${getApp().globalData.defaultImgUrl})`
          }
          info.NickName = !!that.data.userNickName ? that.data.userNickName : info.NickName
          info.userinfoUrl = userinfoUrl
          info.noticelistUrl = noticelistUrl
          info.favourlistUrl = favourlistUrl
          that.setData({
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
                  cardnoformat += (`${cardnoArr[i]} `)
                }
              }
            }
            info.CardNo = cardnoformat
            let codeJson = that.data.codeJson
            codeJson.cardNo = cardnoformat
            codeJson.cardTitle = info.CardTitle
            var redirect = that.pageUrl // getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/center";
            that.setData({
              codeJson: codeJson,
              cardNo: cardNo,
              'urlJson.ccUrl': `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?_type=changecard&cardNo=${cardNo}&redirectUrl=${encodeURIComponent(redirect)}`,
            })
          }
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102)) {
                if (pageJson[item].PageAsse == 101) {
                  let userInfoStyle = pageJson[item].UserInfoStyle
                  if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && common.isLogin()) {
                    info.mAvatar = `background-image:url(${common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')}`; +')'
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
                    that.getMemberPlus(item)
                  }
                }
                if (isRefresh && pageJson[item].UserInfo) {
                  info.CardTitle = pageJson[item].UserInfo.CardTitle
                  info.Bonus = pageJson[item].UserInfo.Bonus
                }
                pageJson[item].UserInfo = info;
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

            that.setData({
              pageJson: pageJson,
            })
          }
        }
        callback && callback()
      },
      errorCallback: function (res) {
        callback && callback()
      },
    }
    )
  },
  // 获取积分换礼数据
  getGiftInfo: function (obj) {
    let postData = {
      mid: getApp().globalData.mallId,
      pi: 1,
      ps: obj.ExhibitNum ? obj.ExhibitNum : 3,
      cid: 0,
      bs: '',
    }

    common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        let result = res.d
        let giftList = []
        for (let i = 0; i < result.length; i++) {
          let imgUrl = common.formatImgUrl(result[i].p, 375, 375, 1)
          if (result[i].iht) {
            imgUrl = common.formatImgUrl(result[i].tn, 375, 375, 1)
          }
          let price = result[i].b
          let priceRmb = ''
          if (result[i].PayType == 1) {
            priceRmb = result[i].PayMoney
          }
          var IsBegin = false
          var NowDate = new Date()
          var OnlineData = Date.parse(
            result[i].OnlineTime.replace(/\-/g, '/')
          )
          var ExchangeStartData = common.isNullOrEmpty(
            result[i].ExchangeStartTime
          ) ?
            result[i].ExchangeStartTime :
            Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
          if (OnlineData > NowDate || ExchangeStartData > NowDate) {
            IsBegin = true
          }
          giftList.push({
            img: imgUrl,
            title: result[i].n,
            price: price,
            stock: result[i].sc,
            href: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
            IsBegin: IsBegin,
            priceRmb: priceRmb,
          })
        }
        let pageJson = that.data.pageJson
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].PageAsse == 17) {
            pageJson[i].giftList = giftList
            pageJson[i].giftUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
          }
        }
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
          icon: 'none',
          duration: 2000,
        })
      },
    }
    )
  },
  // 获取优惠数据
  getPromotionList: function (obj) {
    var postData = {
      MallID: getApp().globalData.mallId,
      Type: 2,
      pageIndex: 1,
      pageSize: obj.ExhibitNum ? obj.ExhibitNum : 3,
      dataType: 0,
      orderField: 6,
      shopID: null,
      CategoryID: -1,
      timeType: 0,
      isNeedSign: null,
    }

    common.invokeAPI(`${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList?_type=3`, postData, {
      successCallback: function (res) {
        let result = res.d
        var proList = result.PromotionModelList ? result.PromotionModelList : []
        if (proList && proList.length > 0) {
          for (var i in proList) {
            proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${proList[i].ID}`
            if (proList[i].PhotoSmall) {
              proList[i].Photo = common.formatImgUrl(proList[i].PhotoSmall, 180, 180, 1, 100, '_raw')
            } else {
              if (common.isNullOrEmpty(proList[i].Photo)) {
                proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
              } else {
                proList[i].Photo = common.formatImgUrl(proList[i].Photo, 180, 180, 1, 100, '_raw')
              }
            }
            proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
          }
        }
        let pageJson = that.data.pageJson
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].PageAsse == 16) {
            pageJson[i].promotionList = proList
          }
        }
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    }
    )
  },
  // 获取活动数据
  getActivityList: function (obj) {
    let postData = {}
    postData.MallID = getApp().globalData.mallId
    postData.Type = 1
    postData.shopID = null
    postData.CategoryID = -1
    postData.pageIndex = 1
    postData.pageSize = obj.ExhibitNum ? obj.ExhibitNum : 2
    postData.orderField = 6
    postData.timeType = 0
    postData.isNeedSign = null
    postData.dataType = 0
    common.invokeAPI(`${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`, postData, {
      successCallback: function (res) {
        let result = res.d
        var proList = result.PromotionModelList ? result.PromotionModelList : []
        if (proList && proList.length > 0) {
          for (var i = 0; i < proList.length; i++) {
            let version = proList[i].Version
            if (version == 2) {
              proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
            } else {
              proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
            }
            proList[i].Photo = common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
            // var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
            // var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
            // var week = ' 周' + '日一二三四五六'.charAt(date.getDay())
            proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            // proList[i].dataStr = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')
            // let status = proList[i].Status
            // if (status == 1) {
            //   proList[i].flag = '进行中'
            // } else if (status == 2) {
            //   proList[i].flag = '即将开始'
            // } else if (status == 3) {
            //   proList[i].flag = '已经结束'
            // }

            if (proList[i].Avatars && proList[i].Avatars.length > 0) {
              for (var n in proList[i].Avatars) {
                if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                  proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                }
              }
            }
          }
        }
        let pageJson = that.data.pageJson
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].PageAsse == 15) {
            pageJson[i].activityList = proList
            pageJson[i].activityUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index`
          }
        }
        that.setData({
          pageJson: pageJson,
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 切换商场
  triggerNearbyLocation: function () {
    let that = this
    // 找到 SideBar 3 所在的 pageJson key
    let pageJson = that.data.pageJson
    let sidebarKey = null
    for (var i in pageJson) {
      if (pageJson[i] && pageJson[i].PageAsse == 5 && pageJson[i].SideBar == 3) {
        sidebarKey = i
        break
      }
    }
    if (!sidebarKey) return
    // 防止重复点击
    if (pageJson[sidebarKey].isLocating) return
    let updateData = {}
    updateData['pageJson[' + sidebarKey + '].isLocating'] = true
    updateData['pageJson[' + sidebarKey + '].locationFailed'] = false
    that.setData(updateData)

    getLocationPoint({
      type: 'gcj02',
      convertTo: 'bd09',
      success: res => {
        that.showNearbyMallInSidebar(res.latitude, res.longitude, sidebarKey)
      },
      fail: res => {
        let failData = {}
        failData['pageJson[' + sidebarKey + '].isLocating'] = false
        failData['pageJson[' + sidebarKey + '].locationFailed'] = true
        that.setData(failData)
        if (res && res.errMsg && res.errMsg.indexOf('auth deny') > -1) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '定位授权失败，请手动开启定位',
          })
        }
      },
      complete: res => {
        if (res.errMsg == 'getLocation:ok') return
      },
    })
  },
  showNearbyMallInSidebar: function (latitude, longitude, sidebarKey) {
    let that = this
    if (latitude == '') return
    var mallInfoList = []
    let pageJson = that.data.pageJson
    if (pageJson[sidebarKey] && pageJson[sidebarKey].SideBarContent) {
      // 深拷贝，避免 distance 赋值污染 pageJson 中的 SideBarContent
      mallInfoList = JSON.parse(JSON.stringify(pageJson[sidebarKey].SideBarContent))
    }
    if (mallInfoList.length == 0) {
      let emptyData = {}
      emptyData['pageJson[' + sidebarKey + '].isLocating'] = false
      that.setData(emptyData)
      return
    }
    // 展平所有商场
    let allMalls = []
    mallInfoList.forEach(group => {
      if (group.Mall) {
        group.Mall.forEach(mall => {
          allMalls.push(mall)
        })
      }
    })
    // 计算距离并过滤当前商场
    let nearbyArr = []
    allMalls.forEach(item => {
      if (item.Location) {
        let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
        item.distance = Math.round(distance * 1000)
        nearbyArr.push(item)
      }
    })
    // 按距离排序，取前3条
    nearbyArr.sort((a, b) => a.distance - b.distance)
    let nearbyTop3 = nearbyArr.slice(0, 3)

    let nearbyData = {}
    nearbyData['pageJson[' + sidebarKey + '].isLocating'] = false
    nearbyData['pageJson[' + sidebarKey + '].locationFailed'] = false
    nearbyData['pageJson[' + sidebarKey + '].nearbyMallList'] = nearbyTop3
    that.setData(nearbyData)
  },
  changeMall (e) {
    getApp().globalData.setMallStatus = 1
    let mallId = e.currentTarget.dataset.id
    let name = e.currentTarget.dataset.name
    getApp().setMallId(mallId)
    common.switchMall()
    // let selectMallId = mallId
    common.setCookie('selectMallId', mallId)
    that.onPullDownRefresh(true)
  },
  // 切换商场确认
  confirmCallBack: function () {
    that.setData({
      isShowModal: false,
    })
    let mid = that.data.nearby.nearbyLocation.MallId
    // var selectMallId = mid
    getApp().setMallId(mid)
    // that.setData({
    //   popShow: true,
    // })
    common.setCookie('selectMallId', mid)
    that.onPullDownRefresh(true)
  },
  // 切换商场取消
  cancelCallBack: function () {
    that.setData({
      isShowModal: false,
    })
    // selectMallId = getApp().globalData.mallId
    // that.onPullDownRefresh();
  },
  // 积分点击跳转
  toPointList () {
    var pointListUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
    common.goRoutePage(pointListUrl)
  },

  menuTap: function () {
    var json = that.data.pageJson
    var mainClass = 'wrap wrap_v2'
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        if (json[item].leftMenuState == 'left_menu') {
          // 模板4时跳转到商场选择页
          if (json[item].SideBar == 4) {
            var mallListUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/chooseMall/index`
            common.goRoutePage(mallListUrl)
          } else {
            json[item].leftMenuState = 'left_menu on'
            if (json[item].SideBar != 3) {
              mainClass = 'wrap wrap_v2 on'
            } else { }
            json[item].maskState = 'mask on'
          }
        } else {
          json[item].leftMenuState = 'left_menu'
          mainClass = 'wrap wrap_v2'
          json[item].maskState = 'mask'
        }
      }
    }
    console.log(that)
    that.setData({
      pageJson: json,
      mainClass: mainClass,
    })
  },
  openSiderBar: function () {
    var json = that.data.pageJson
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        json[item].SideBarOpen = true
      }
    }
    that.setData({
      pageJson: json,
    })
  },
  closeSiderBar: function () {
    var json = that.data.pageJson
    for (var item in json) {
      if (json[item] && json[item].PageAsse == 5) {
        json[item].SideBarOpen = false
      }
    }
    that.setData({
      pageJson: json,
    })
  },
  mcwxSwiperChage: function (e) {
    if (that.data.pageKey === e.target.dataset.pagekey) {
      var json = that.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 1) {
          json[item].curMcwxSwiperIdx = e.detail.current
        }
      }
      that.myVideo.pause()
      that.setData({
        pageJson: json,
      })
    }
  },
  onPullDownRefresh: function (check) {
    // 需要对下拉高度进行判断
    that.loadPageData(function () {
      wx.stopPullDownRefresh({
        complete: function (res) {
          // 下拉刷新Ad
          if (check) {
            that.selectComponent('#mcPopAd').setSetting()
            that.selectComponent('#mcPopAd').maskADClose()
          }
          try {
            that.selectComponent('#mcPopAd').check(check)
            // 切换商场弹窗广告的处理
            that.selectComponent('#mcFloatAd').check(check)
          } catch (error) {
            //
          }
        },
      })
    })
  },

  // 如果有浮动广告且广告在底部，设置页面距离底部高度
  addfAdBottom: function (e) {
    that.setData({
      fAdBottom: `padding-bottom:${e.detail.h}rpx;`,
    })
  },

  // 底部有menu时，设置页面距底部的距离
  setMenuBottom: function (color) {
    wx.createSelectorQuery().select('.fixed_b_menu').boundingClientRect(rect => {
      if (rect != null) {
        that.setData({
          menuBottom: `padding-bottom:${rect.height + 10}px`,
          bottomMenuHeight: rect.height,
        })
      }
    }).exec()
  },
  // 付费会员首页底部
  setPayvipMenuBottom (e) {
    const rect = e.detail
    this.setData({
      menuBottom: `padding-bottom:${rect.height + 10}px`,
      bottomMenuHeight: rect.height,
    })
  },
  showToast () {
    this.setData({
      isShowDistributionInfo: true,
    })
    setTimeout(() => {
      this.setData({
        isShowDistributionInfo: false,
      })
    }, 2000)

  },
  // menucode scroll event
  barScroll (e) {
    let obj = this.data.scrollbarLeft || {}
    obj[e.target.dataset.idx] = (e.detail.scrollLeft * 32 / e.detail.scrollWidth).toFixed(2)
    this.setData({
      scrollbarLeft: obj,
    })
  },
  // 付费会员组件联动
  payMemberSwiperChange (val) {
    const { CardLevelID, CardLevelName, hideComponent } = val.detail
    this.selectComponent('#payMemberBottom').getFoolter(CardLevelID, hideComponent)
    this.selectComponent('#payMemberModal').getAll(CardLevelID, CardLevelName)
  },


  // 首页定制功能
  getNewlist () {
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, {
      MallID: getApp().globalData.mallId,
      templateName: '三亚天悦-首页',
    }, {
      successCallback: (res) => {
        if (res.m === 1 && !common.isNullOrEmpty(res.d?.data)) {
          let result = res.d.data
          let dzdata = this.data.dzdata
          let titdata = result.filter((item)=>{
            return item.moduleId === 'module3'
          })
          let actdata = result.filter((item)=>{
            return item.moduleId === 'module1'
          })
          let newdata = result.filter((item)=>{
            return item.moduleId === 'module2'
          })
          dzdata.titlist = titdata[0].elementList || []
          dzdata.actilist = actdata[0].elementList || []
          dzdata.newlist = newdata[0].elementList || []

          // 标题
          dzdata.tit1 = common.formatImgUrl(dzdata.titlist[0].property.titlepic.value, 696, 60, 1, 100)
          dzdata.titUrl1 = dzdata.titlist[0].linkConfig.url
          dzdata.tit2 = common.formatImgUrl(dzdata.titlist[1].property.titlepic.value, 696, 60, 1, 100)
          dzdata.titUrl2 = dzdata.titlist[1].linkConfig.url

          // 热门活动
          dzdata.actilist.map((item) => {
            item.Pic = common.formatImgUrl(item.property.pic.value, 497, 182, 0, 100)
            item.Url = item.linkConfig?.url
          })

          // 热门推荐
          dzdata.newlist.map((item) => {
            item.Pic = common.formatImgUrl(item.property.pic.value, 210, 156, 1, 100)
            item.Title = item.property.title.value
            item.Price = item.property.price.value
            item.Url = item.linkConfig.url
          })
          this.setData({
            dzdata,
            swiperList: dzdata.actilist,
          })
        }
      },
      errorCallback: (res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  // 个人中心定制功能
  getCardlist () {
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, {
      MallID: getApp().globalData.mallId,
      templateName: '三亚天悦-个人中心',
    }, {
      successCallback: (res) => {
        if (res.m === 1 && !common.isNullOrEmpty(res.d?.data)) {
          let result = res.d.data
          let dzdata = this.data.dzdata
          dzdata.cardlist = result[1].elementList || []

          // 会员卡样
          dzdata.cardlist.map((item) => {
            item.Pic = common.formatImgUrl(item.property.module1ele0.value, 694, 208, 1, 100)
          })

          let cardlist = dzdata.cardlist
          let userInfo = this.data.userInfo
          // 当前等级
          let cardlevel = cardlist.findIndex((citem) => {
            return citem.name.indexOf(userInfo.CardTitle) > 0
          })
          // 三亚天悦城个人中心的卡样通过配置
          if (!common.isNullOrEmpty(userInfo.CardPhoto)) {
            dzdata.CardPhoto = cardlist[cardlevel].Pic
          } else {
            dzdata.CardPhoto = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 694, 208, 1, 100)
          }
          dzdata.CardTitle = userInfo.CardTitle

          // 查看会员权益地址，读配置地址
          dzdata.rightUrl = result[0].elementList[0].linkConfig.url

          this.setData({
            dzdata,
          })
        }
      },
      errorCallback: (res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  // 获取会员升级条件
  getMemberRaidersCard () {
    let self = this
    common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle`, { MallID: getApp().globalData.mallId }, {
      successCallback: (res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          let result = res.d.data
          let procondition = self.data.procondition

          if (result.MemberCardConfigId != null) {
            // 该用户已开卡

            // 升级到下一个等级条件
            if (result.GradeConditionList && result.GradeConditionList.length > 0) {
              let narr = result.GradeConditionList.map(item => {
                return (item.ConditionTitle + item.ConditionValue)
              })

              // GradeConditionType 1：或 2：且
              procondition = result.GradeConditionType == 2 ? narr.join(' 且 ') : narr.join(' 或 ')
              self.setData({
                procondition,
              })
            }
          }
        }
      },
    })
  },


  // 升级到下一个等级条件
  getMallCardUpCondition () {
    if(!common.isLogin()) {
      return
    }
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpCondition`, { MallID: getApp().globalData.mallId }, {
      successCallback: (res) => {
        let dzdata = this.data.dzdata
        let result = res.d
        if (!common.isNullOrEmpty(result)) {
          dzdata.NextMemberCardName = result.NextMemberCardName
          this.setData({
            dzdata,
          })
        }
      },
    })
  },

  // 获取全部会员等级
  getMallCardList () {
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetMemberRaidersCard`, { MallID: getApp().globalData.mallId }, {
      successCallback: (res) => {
        let dzdata = this.data.dzdata
        let result = res.d
        if (!common.isNullOrEmpty(result)) {
          let MemberCardConfigList = result.MemberCardConfigList
          let userInfo = this.data.userInfo
          let idx = MemberCardConfigList.findIndex((item)=>{
            return item.Title === userInfo.CardTitle
          })
          dzdata.cardLevel = MemberCardConfigList[idx].CardLevel
          this.setData({
            dzdata,
          })
        }
      },
    })
  },



  // 点击跳转
  golink (e) {
    let url = e.currentTarget.dataset.url
    common.goRoutePage(url)
  },

  // 活动滚图
  handleSwiper (e) {
    this.setData({
      crrentIndex: e.detail.current,
    })
  },
}

module.exports = {
  setPage,
}
