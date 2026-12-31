import {replaceMallIdInUrl} from '../../../extra/extraUtils/replaceMallIdInUrl.js'
import { getMall } from '../../../extra/apis/home'
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const homeUtil = require('/homePageData.js')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')
const { requireScope } = require('../../../utils/app/permissionGuard.js')
const app = getApp()
const templateMaping = [
  {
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
      data.swiperHeight = data.IsFull
        ? `${app.globalData.windowHeight}px`
        : `${(data.DisplayHeight / data.DisplayWidth) * (750 - (data.attr['padding-left'] || '').replace(/rpx/g, '') * 2)}rpx`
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
    key: 2,
    value: 'menu',
    convert: function (data) {
      for (var i = 0; i < data.MenuItemList.length; i++) {
        data.MenuItemList[i].Photo = common.formatImgUrl(data.MenuItemList[i].Photo, 90, 90, 1, 80, '_raw')
        data.MenuItemList[i].animtetype = `atime${parseInt(Math.random() * 9 + 1)}`
      }
      data.BgPhoto = data.BgPhoto ? common.formatImgUrl(data.BgPhoto, 750, 0, 3) : ''
      var cssCol = 'col-3'
      if (data.IndexMenuStyle == 5) {
        cssCol = 'col-5'
      } else if (data.IndexMenuStyle == 4) {
        cssCol = 'col-4'
      } else if (data.IndexMenuStyle == 3) {
        cssCol = 'col-3'
      }
      data.cssCol = cssCol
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
        if (data.HasSideBar && data.SideBar == 1 && data.NaviLeftStyle == 0 && data.NaviRightStyle == 0) {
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
      }
      // if(getApp().globalData.mallId === 13137) {
      //   data.HasSideBar =  false
      //   data.SideBar =  1
      // }
      return data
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
      var isLogin = common.isLogin()
      data.isLogin = isLogin
      data.url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      var url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}` // + '/center'
      data.cardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(url)}`
      data.quanUrl = `${getApp().globalData.domain}a/coupon/10001`
      data.loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      data.jifen = getApp().globalData.jifen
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
        return !value
          ? value
          : String(value)
            .replace(/&gt;/g, '>')
            .replace(/&lt;/g, '<')
            .replace(/&quot;/g, '"')
            .replace(/&amp;/g, '&')
      }
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${
        data.BgColor
      } !important;">${htmlDecode(data.Content)}</div>`
      return data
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
    key: '长沙金茂-小程序-首页定制限时团购',
    value: 'tuan',
    convert: function (data) {
      data.Js = JSON.parse(data.Js)
      // data.url = mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index
      data.url = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`
      return data
    },
  },
  {
    key: '长沙金茂-小程序-首页定制活动',
    value: 'activity',
    convert: function (data) {
      return data
    },
  },
  {
    key: '长沙金茂-小程序-首页定制瀑布流',
    value: 'shoplongimg',
    convert: function (data) {
      return data
    },
  },
  {
    key: '缤纷金茂-小程序-首页-Banner',
    value: 'customBanner',
    convert: function (data) {
      return data
    },
  },
  {
    key: '金茂集团-小程序-首页-瀑布流组件',
    value: 'waterfallFlow',
    convert: function (data) {
      return data
    }},
]

const master = require('../../../utils/app/master.js')
Page(
  master.build({
    autologinCallback: function () {
      console.log('身份获取结束')
      // 获取用户token
      if (common.getAuthToken()) {
        const tk = common.getCookie(siteCommon.Cookie_TokenName)
        this.setData({
          ptoken: tk,
        })
        console.log('token', this.data.ptoken)
      }
    },
    data: {
      mallId: getApp().globalData.mallId,
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      cardNo: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      ptoken: '',
    },
    _click () {
      console.log('点击')
      this.setData({
        isShowPhone: true,
      })
    },
    closePhone () {
      this.setData({
        isShowPhone: false,
      })
    },
    onReady: function () {},
    setUserInfo () {
      if (!common.isLogin()) {
        const { pageJson } = this.data
        pageJson.map((item, index) => {
          if (item && item.PageAsse === 19) {
            this.setData({
              [`pageJson[${index}].userInfo`]: {},
              [`pageJson[${index}].isLogin`]: false,
            })
          }
        })
      }
    },
    onShow: function () {
      this.setUserInfo()

      var obj = wx.getLaunchOptionsSync()
      console.log('——启动小程序的场景值:', obj.scene)
      this.setData({
        scene: obj.scene,
      })
      this.data.pageJson.map((item, index) => {
        if (item && item.PageAsse == 19) {
          this.getUserAndMallCard()
        }
      })
    },
    // 播放视频
    showVideo (e) {
      this.data.pageJson.map((item, index) => {
        if (item && item.ID == e.currentTarget.dataset.id) {
          var obj = `pageJson[${index}].play`
          this.setData(
            {
              [obj]: true,
              obj,
            },
            function () {
              this.myVideo.play()
            }
          )
        }
      })
    },
    // 隐藏停止视频播放
    hideVideo (e) {
      this.data.pageJson.map((item, index) => {
        if (item && item.ID == e.currentTarget.dataset.id) {
          var obj = `pageJson[${index}].play`
          this.setData(
            {
              [obj]: false,
              obj,
            },
            function () {
              this.myVideo.pause()
            }
          )
        }
      })
    },
    // 播放结束
    endVideo () {
      this.setData({
        [this.data.obj]: false,
      })
    },
    onHide: function () {},
    onLoad: function () {
      var _that = this
      this.pageUrl = getApp().globalData.homePageUrl
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.directMallGet()
      this.reloadHomePageData()
      this.setGotoPage()
    },
    setGotoPage () {
      const gotoPage = this.gotoPage
      this.gotoPage = function (e) {
        const {url, ...rest} = e.currentTarget.dataset
        gotoPage.call(this, {
          currentTarget: {
            dataset: {
              ...rest,
              url: replaceMallIdInUrl(url),
            },
          },
        })
      }
    },
    directMallGet: function () {
      // directMallID
      let id = common.getCookie('directMallID')
      if (!common.isNullOrEmpty(id)) {
        this.selectMallId = id
        common.removeCookie('directMallID')
      }
    },
    closecallback () {
      this.setData({
        isAddminiShow: false,
      })
    },
    getLocation (res) {
      if (!res.arr) return
      var arr = res.arr
      var _that = this
      if (!getApp().globalData.setMallStatus) {
        getApp().globalData.setMallStatus = 0
      }
      var that = this
      // 获取当前位置
      const locate = () => {
        if (getApp().globalData.notSwitchMallByLocation) return
        getLocationPoint({
          type: 'wgs84',
          success (res) {
            if (getApp().globalData.notSwitchMallByLocation) return
            let { latitude, longitude } = res
            let minDistance = 0
            let nearBy = {}
            arr.map(item => {
              if (item.Location) {
                let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
                if (minDistance == 0 || minDistance - distance > 0) {
                  minDistance = distance
                  nearBy = item
                }
              }
            })
            if (getApp().globalData.mallId != nearBy.MallId && getApp().globalData.setMallStatus == 0) {
              let mallid = common.getCookie('selectMallId')
              if (!common.isNullOrEmpty(mallid) && !_that.selectMallId) {
                // 不一致且非首次进入
                _that.setData({
                  isShowModal: true,
                  nearby: {
                    minDistance,
                    nearbyLocation: nearBy,
                  },
                })
              } else {
                // 不一致且首次进入
                if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
                  getApp().setMallId(nearBy.MallId)
                  common.switchMall()
                  common.setCookie('selectMallId', nearBy.MallId)
                  that.onPullDownRefresh(true)
                }
              }
              getApp().globalData.setMallStatus = 1 // 弹窗的状态
            }
          },
          fail (err) {
            console.log(err)
          },
        })
      }
      requireScope({
        scene: 'location',
        checkOnly: true,
        action: locate,
        deny: reason => {
          if (reason === 'firstAsk' && typeof privacyConfig.checkPrivacyAuthorized === 'function') {
            return privacyConfig
              .checkPrivacyAuthorized()
              .then(authorized => {
                if (authorized) locate()
              })
              .catch(error => {
                console.log('定位隐私预检失败', error)
              })
          }
        },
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
    // 重载页面的内容
    reloadHomePageData: function (reloadCallback) {
      this.longImgStatus = false
      wx.showLoading({
        title: '首页内容加载',
      })
      var _that = this
      // 创建video实例
      this.myVideo = wx.createVideoContext('myVideo')
      this.myVideo.stop()

      var pageJson = homeUtil.getHomePageData(
        templateMaping,
        function (res, d) {
          var globalSetting = d
          var mainStyle = `background-color: ${globalSetting.BgColor};`

          if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
            globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
            mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
          }

          // 小程序收藏指引
          if (globalSetting.IsCollect) {
            _that.addMini()
          }

          // for (var item in templateMaping) {
          //   if (templateMaping[item].key == 101) {
          //     _that.getUserAndMallCard();
          //     _that.getNoticeFavoriteAndCheckinCount();
          //   }
          // }

          // 先初始化值再设置值
          _that.setData({
            pageJson: [],
            mainStyle: '',
            mainClass: '',
            menuBottom: '',
            bottomMenuHeight: '',
            fAdBottom: '',
          })
          // 加一些活动数据
          res.map((item, index) => {
            if (item) {
              item.playTime = 0
              if (item.PageAsse == 15) {
                // 活动
                _that.getActivityList(item)
              } else if (item.PageAsse == 16) {
                // 优惠
                _that.getPromotionList(item)
              } else if (item.PageAsse == 17) {
                // 积分
                _that.getGiftInfo(item)
              } else if (item.PageAsse == 19) {
                _that.getUserAndMallCard()
              } else if (item.PageAsse == 20) {
                _that.longImgData = item
                // 重置页面index
                _that.data.longImgPageIndex = 1
                _that.getLongImgData()
              } else if (item.Name == '长沙金茂-小程序-首页定制活动') {
                // 活动
                _that.getActivityList()
              } else if (item.Name == '长沙金茂-小程序-首页定制瀑布流') {
                // _that.longImgData = item
                // 重置页面index
                _that.data.longImgPageIndex = 1
                _that.getShopLongImgData()
              }
              else if (item && item.PageAsse === 5) { 
                getMall().then(res => {
                  _that.setData({
                    [`pageJson[${index}].NaviLeftText`]: res.d.Name,
                  })
                })
              }
            }
          })
          // 计算位置
          if (res[0] && res[0].PageAsse == 5 && res[0].SideBar == 3) {
            // 获取场景值
            _that.getLocation(res[0])
          }
          // 更新数据
          _that.setData({
            pageJson: res,
            mainStyle: mainStyle,
            mainClass: 'wrap wrap_v2',
          })

          _that.setMenuBottom()

          wx.hideLoading()
          reloadCallback && reloadCallback()
        },
        function () {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      )
    },
    gotoLogin (e) {
      let url = ''
      common.goAuthPage(url)
    },
    // 页面上拉触底
    onReachBottom () {
      var that = this
      this.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          if (!this.longImgStatus) {
            that.data.longImgPageIndex++
            that.getLongImgData()
          }
        } else if (res && res.PageAsse == 21) {
          if (!that.selectComponent('#shop-wf').data.loading) {
            that.selectComponent('#shop-wf').getList()
          }
        } else if (res && res.Name == '长沙金茂-小程序-首页定制瀑布流') {
          if (!this.longImgStatus) {
            that.data.longImgPageIndex++
            that.getShopLongImgData()
          }
        }
      })
    },
    // 获取图片的宽高
    imgLoad (e) {
      var allLoad = true
      this.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          res.imgArr[e.currentTarget.dataset.index].width = e.detail.width
          res.imgArr[e.currentTarget.dataset.index].height = e.detail.height
          // 判断是否全部加载完毕
          res.imgArr.map(item => {
            if (!item.height) {
              allLoad = false
            }
          })
        } else if (res && res.Name == '长沙金茂-小程序-首页定制瀑布流') {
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
        this.setLongImgArr()
      }
    },

    // 设置数组的位置
    setLongImgArr () {
      var that = this
      var sourceArr = []
      var leftArr = []
      var rightArr = []
      this.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          sourceArr = res.imgArr
        } else if (res && res.Name == '长沙金茂-小程序-首页定制瀑布流') {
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
      var arr = this.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          res.leftArr = leftArr
          res.rightArr = rightArr
        } else if (res && res.Name == '长沙金茂-小程序-首页定制瀑布流') {
          res.leftArr = leftArr
          res.rightArr = rightArr
        }
        return res
      })
      this.setData({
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
      var that = this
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
      common.invokeAPI(`${this.domain}api/content/article/GetList?_type=3`, postData, {
        successCallback (res) {
          // that.data.longImgPageIndex = index
          if (res.d.l.length == 0 || res.d.l.length < 10) {
            // 没有数据了或者没有下一页了
            if (res.d.l.length == 0) {
              that.longImgStatus = true // true代表已经不需要触底加载了
              return
            } else {
              that.longImgStatus = true // true代表已经不需要触底加载了
            }
            var arr2 = that.data.pageJson.map(res => {
              if (res && res.PageAsse == 20) {
                res.loading = false
              }
              return res
            })
            that.setData({
              pageJson: arr2,
            })
          }
          var arr = res.d.l
          var pageJson = that.data.pageJson
          arr.map(item => {
            item.p = `https://i1.mallcoo.cn/${item.p.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
            if (item.iol) {
              item.url = item.olu
            } else {
              item.url = `${that.domain}a/content/${getApp().globalData.mallId}/article/detail?id=${item.ID}&t=${item.t}`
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
        errorCallback (res) {},
      })
    },
    // 关闭打开二维码弹窗
    changeCodeStatus () {
      var that = this
      var obj = {}
      this.data.pageJson.map((item, index) => {
        if (item && item.PageAsse == 19) {
          obj = `pageJson[${index}].userInfo.codeHide`
          that.setData({
            [obj]: !that.data.pageJson[index].userInfo.codeHide,
          })
        }
      })
    },
    // 获取会员的一些登录信息
    getUserAndMallCard: function () {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      let postDataQuan = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      common.invokeAPI(`${this.domain}api/user/Coupon/GetMyCouponCount`, postDataQuan, {
        successCallback (res) {
          let pageJson = that.data.pageJson
          var quanNum = res.d
          var obj = {}
          var loginStatus = ''
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 19) {
              obj = `pageJson[${index}].quanNum`
              loginStatus = `pageJson[${index}].isLogin`
            }
          })
          that.setData({
            [obj]: quanNum,
            [loginStatus]: true,
          })
        },
      })
      common.invokeAPI(`${this.domain}api/user/user/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let obj = {}
            let userInfo = {}
            let pageJson = that.data.pageJson
            var loginStatus = {}
            pageJson.map((item, index) => {
              if (item && item.PageAsse == 19) {
                userInfo = res.d
                if (common.isNullOrEmpty(userInfo.Avatar)) {
                  userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                } else if (userInfo.Avatar.indexOf('http') < 0) {
                  userInfo.Avatar = `https://i1.mallcoo.cn/${userInfo.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
                }
                obj = `pageJson[${index}].userInfo`
                loginStatus = `pageJson[${index}].isLogin`
              }
            })
            if (!common.isNullOrEmpty(userInfo.QrCode)) {
              var qrCodeUrl = `${that.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${userInfo.QrCode}&w=440&h=440`
              var barCodeUrl = `${that.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${userInfo.BarCode}&w=710&h=140`
            }
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            userInfo.codeHide = false
            that.setData({
              [obj]: userInfo,
              [loginStatus]: true,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },
    // 获取积分换礼数据
    getGiftInfo: function (obj) {
      let that = this
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: obj.ExhibitNum ? obj.ExhibitNum : 3,
        cid: 0,
        bs: '',
      }

      common.invokeAPI(`${this.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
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
            var OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
            var ExchangeStartData = common.isNullOrEmpty(result[i].ExchangeStartTime)
              ? result[i].ExchangeStartTime
              : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
            if (OnlineData > NowDate || ExchangeStartData > NowDate) {
              IsBegin = true
            }
            giftList.push({
              img: imgUrl,
              title: result[i].n,
              price: price,
              stock: result[i].sc,
              href: `${that.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              IsBegin: IsBegin,
              priceRmb: priceRmb,
            })
          }
          let pageJson = that.data.pageJson
          for (var i in pageJson) {
            if (pageJson[i] && pageJson[i].PageAsse == 17) {
              pageJson[i].giftList = giftList
              pageJson[i].giftUrl = `${that.domain}a/gift/${getApp().globalData.mallId}`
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
      })
    },
    // 获取优惠数据
    getPromotionList: function (obj) {
      var that = this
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
              proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${proList[i].ID}`
              if (common.isNullOrEmpty(proList[i].Photo)) {
                proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
              } else {
                // common.formatImgUrl(item.Photo, 176, 175, 1, 80);
                proList[i].Photo = common.formatImgUrl(proList[i].Photo, 180, 180, 1, 100, '_raw')
              }
              proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            }
          }
          let pageJson = that.data.pageJson
          for (var i in pageJson) {
            if (pageJson[i] && pageJson[i].PageAsse == 16) {
              pageJson[i].promotionList = proList
              // pageJson[i].promotionUrl = that.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/list?t=2'
              console.log(pageJson[i])
            }
          }
          that.setData({
            pageJson: pageJson,
          })
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },
    // 获取活动数据
    getActivityList: function (obj) {
      let that = this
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
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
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
              pageJson[i].activityUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/promotion/index`
              console.log(pageJson[i])
            } else if (pageJson[i] && pageJson[i].Name == '长沙金茂-小程序-首页定制活动') {
              pageJson[i].activityList = proList
              pageJson[i].activityUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/promotion/index`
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
    changeMall (e) {
      getApp().globalData.setMallStatus = 1
      let mallId = e.currentTarget.dataset.id
      let name = e.currentTarget.dataset.name
      getApp().setMallId(mallId)
      common.switchMall()
      // let selectMallId = mallId
      common.setCookie('selectMallId', mallId)
      this.onPullDownRefresh(true)
    },
    // 切换商场确认
    confirmCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      let mid = this.data.nearby.nearbyLocation.MallId
      // var selectMallId = mid
      getApp().setMallId(mid)
      // this.setData({
      //   popShow: true,
      // })
      common.setCookie('selectMallId', mid)
      this.onPullDownRefresh(true)
    },
    // 切换商场取消
    cancelCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      // selectMallId = getApp().globalData.mallId
      // this.onPullDownRefresh();
    },
    // 积分点击跳转
    toPointList () {
      var pointListUrl = `${this.domain}a/user/${getApp().globalData.mallId}/Point/List`
      common.goRoutePage(pointListUrl)
    },
    menuTap: function () {
      var json = this.data.pageJson
      var mainClass = 'wrap wrap_v2'
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          if (json[item].leftMenuState == 'left_menu') {
            json[item].leftMenuState = 'left_menu .on'
            if (json[item].SideBar != 3) {
              mainClass = 'wrap wrap_v2 on'
            } else {
            }
            json[item].maskState = 'mask on'
          } else {
            json[item].leftMenuState = 'left_menu'
            mainClass = 'wrap wrap_v2'
            json[item].maskState = 'mask'
          }
        }
      }
      this.setData({
        pageJson: json,
        mainClass: mainClass,
      })
    },
    openSiderBar: function () {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          json[item].SideBarOpen = true
        }
      }
      this.setData({
        pageJson: json,
      })
    },
    closeSiderBar: function () {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          json[item].SideBarOpen = false
        }
      }
      this.setData({
        pageJson: json,
      })
    },
    mcwxSwiperChage: function (e) {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 1) {
          json[item].curMcwxSwiperIdx = e.detail.current
        }
      }
      this.myVideo.pause()
      this.setData({
        pageJson: json,
      })
    },
    onPullDownRefresh: function (check) {
      var that = this
      // 首页下拉刷新时再调一次换金贝接口
      if (common.isLogin()) {
        that.selectComponent('#pointExchange').getPoinData()
      }

      // 需要对下拉高度进行判断
      this.reloadHomePageData(function () {
        wx.stopPullDownRefresh({
          complete: function (res) {
            // 下拉刷新Ad
            if (check) {
              that.selectComponent('#mcPopAd').setSetting()
              that.selectComponent('#mcPopAd').maskADClose()
            }
            that.selectComponent('#mcPopAd').check(check)
            // 切换商场弹窗广告的处理
            that.selectComponent('#mcFloatAd').check()
          },
        })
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

    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },

    // 获取为你推荐列表数据
    getShopLongImgData () {
      var that = this
      if (that.data.longImgPageIndex > 5) return
      let postData = {
        MallID: getApp().globalData.mallId,
        PageIndex: that.data.longImgPageIndex,
        PageSize: 20,
      }
      var arr = that.data.pageJson.map(res => {
        if (res && res.Name == '长沙金茂-小程序-首页定制瀑布流') {
          res.loading = true
        }
        return res
      })
      that.setData({
        pageJson: arr,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/custom/CSJM/GetShopList`, postData, {
        successCallback: function (res) {
          var arr = res.d
          var pageJson = that.data.pageJson
          if (arr.length == 0) {
            that.longImgStatus = true
          }
          arr.map((item, index) => {
            item.Photo = common.formatImgUrl(item.Photo)
          })
          pageJson = pageJson.map(res => {
            if (res && res.Name == '长沙金茂-小程序-首页定制瀑布流') {
              if (that.data.longImgPageIndex != 1) {
                res.imgArr = res.imgArr.concat(arr)
              } else {
                res.imgArr = arr
              }
              res.loading = false
              res.imgArr = res.imgArr.map((item, index) => {
                if (item) {
                  item.url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.ShopID}`
                  if (item.CommentList && item.CommentList[0]) {
                    item.CommentList[0].UserAvatar = that.getAvatar(item.CommentList[0].UserAvatar, 120, 120)
                  }
                  return item
                }
              })
              console.log('----')
              console.log(res)
            }
            return res
          })
          console.log(pageJson)
          that.setData({
            pageJson: pageJson,
          })
        },
      })
    },
    getAvatar: function (avatar, w, h) {
      if (!common.isNullOrEmpty(avatar)) {
        if (avatar.indexOf('http://') == 0) {
          return avatar.replace('http:', 'https:')
        } else {
          return common.formatImgUrl(avatar, w, h)
        }
      } else {
        return common.formatImgUrl('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png')
      }
    },
  })
)
