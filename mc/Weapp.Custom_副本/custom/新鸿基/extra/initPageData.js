/**
 * 首页、个人中心、自定义页面通用数据整合
 * @author shenyang
 * @datetime 2020-7-3
 */

const common = require('../utils/common.js')
const getData = require('../extra/getData.js')
const api = require('../utils/config/api.js')
var that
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
      data.swiperHeight = data.IsFull ? `${getApp().globalData.windowHeight}px` : `${(data.DisplayHeight / data.DisplayWidth) * (750 - (data.attr['padding-left'] || '').replace(/rpx/g, '') * 2)}rpx`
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
            function getSize(str) {
              var obj = {}
              str.split('?')[1].split('&').map(item => {
                let arr = item.split('=')
                obj[arr[0]] = arr[1]
              })
              return obj
            }
            // 组装属性
            function getAttr(arr) {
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
      if (indexMenuType == 0) {
        // 首页类型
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
      data.promotionUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=2&orderF=5&IsNew=true`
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
      data.isLogin = common.isLogin()
      data.url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      var url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`// + '/center'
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
        return !value ? value : String(value).replace(/&gt;/g, '>').replace(/&lt;/g, '<').replace(/&quot;/g, '"').replace(/&amp;/g, '&')
      }
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${data.BgColor} !important;">${htmlDecode(data.Content)}</div>`
      return data
    },
  },
  {
    key: '新鸿基-小程序-首页Tab组件',
    value: 'customHomeTemp',
    PageAsse: 2,
    convert: function (data) {
      return data
    },
  },
  {
    key: '新鸿基-小程序-首页-用户信息组件',
    value: 'customUserInfo',
    convert: function (data) {
      data.isLogin = common.isLogin()
      return data
    },
  },
  {
    key: '新鸿基-小程序-积分换礼组件',
    value: 'customGift',
    convert: function (data) {
      return data
    },
  },
  {
    key: '新鸿基-小程序-个人中心组件',
    value: 'customCenterInfo',
    convert: function (data) {
      data.isLogin = common.isLogin()
      return data
    },
  },
  {
    key: '新鸿基-小程序-首页-直播组件',
    value: 'customLive',
    convert: function (data) {
      data.isLogin = common.isLogin()
      return data
    },
  },
  {
    key: '新鸿基-小程序-限时秒杀组件',
    value: 'customSale',
    convert: function (data) {
      data.isLogin = common.isLogin()
      return data
    },
  },
  {
    key: '新鸿基-小程序-滚动消息组件',
    value: 'customScrollMessage',
    convert: function (data) {
      data.isLogin = common.isLogin()
      return data
    },
  },
]

function setPage(page) {
  that = page
  common.extend(page, ext)
}

var ext = {
  autologinCallback: function () {
    console.log('身份获取结束')
  },
  _click() {
    console.log('点击')
    that.setData({
      isShowPhone: true,
    })
  },
  closePhone() {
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
  endVideo() {
    that.setData({
      [that.data.obj]: false,
    })
  },
  directMallGet: function () {
    // directMallID
    let id = common.getCookie('directMallID')
    if (!common.isNullOrEmpty(id)) {
      that.selectMallId = id
      common.removeCookie('directMallID')
    }
  },
  closecallback() {
    that.setData({
      isAddminiShow: false,
    })
  },
  getLocation(res) {
    if (!res.arr) return
    var arr = res.arr
    if (!getApp().globalData.setMallStatus) {
      getApp().globalData.setMallStatus = 0
    }
    // 获取当前位置
    common.getLocation({
      type: 'wgs84',
      succFunc: function (res) {
        let { latitude, longitude } = res
        let minDistance = 0
        let nearBy = {}
        arr.map(item => {
          let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
          if (minDistance == 0 || minDistance - distance > 0) {
            minDistance = distance
            nearBy = item
          }
        })
        if (getApp().globalData.mallId != nearBy.MallId && getApp().globalData.setMallStatus == 0) {
          let mallid = common.getCookie('selectMallId')
          if (!common.isNullOrEmpty(mallid) && !that.selectMallId) {
            // 不一致且非首次进入
            that.setData({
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
      fail(err) {
        console.log(err)
      },
    })
  },
  // 新鸿基首页定制落位
  getLocationDZ(res) {
    if (!res.arr) return
    var arr = res.arr
    if (!getApp().globalData.setMallStatus) {
      getApp().globalData.setMallStatus = 0
    }
    // 获取当前位置
    common.getLocation({
      type: 'wgs84',
      succFunc: function (res) {
        let { latitude, longitude } = res
        let minDistance = 0
        let nearBy = {}
        arr.map(item => {
          let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
          if (minDistance == 0 || minDistance - distance > 0) {
            minDistance = distance
            nearBy = item
          }
        })
        if (getApp().globalData.mallId != nearBy.MallID && getApp().globalData.setMallStatus == 0) {
          let mallid = common.getCookie('selectMallId')
          if (!common.isNullOrEmpty(mallid) && !that.selectMallId) {
            // 不一致且非首次进入
            that.setData({
              isShowModal: true,
              nearby: {
                minDistance,
                nearbyLocation: nearBy,
              },
            })
          } else {
            // 不一致且首次进入
            if (nearBy.MallID && common.isNullOrEmpty(mallid)) {
              getApp().setMallId(nearBy.MallID)
              common.switchMall()
              common.setCookie('selectMallId', nearBy.MallID)
              that.onPullDownRefresh(true)
            }
          }
          getApp().globalData.setMallStatus = 1 // 弹窗的状态
        }
      },
      fail(err) {
        console.log(err)
      },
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
  // 头部调用loadPageData方法，不调参数
  loadPageDataadd: function () {
    this.loadPageData()
    this.getLocationDZ(this.data.dzmalllist)
    this.Getmallconfig()
  },
  // 重载页面的内容
  loadPageData: function (reloadCallback) {
    that.longImgStatus = false
    wx.showLoading({
      title: '内容加载',
    })
    // 创建video实例
    that.myVideo = wx.createVideoContext('myVideo')
    that.myVideo.stop()

    getData.getPageData(that, that.data.loadPageData, templateMaping,
      function (res, d) {
        var globalSetting = d
        var mainStyle = `background-color: ${globalSetting.BgColor};min-height:100vh;`
        wx.setBackgroundColor({
          backgroundColorBottom: common.hexify(globalSetting.BgColor),
        })
        if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
          globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
          mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
        }

        // 小程序收藏指引
        if (globalSetting.IsCollect) {
          that.addMini()
        }
        that.data.dzgiftdata.curidx = 0
        // 先初始化值再设置值
        that.setData({
          pageJson: [],
          mainStyle: '',
          mainClass: '',
          menuBottom: '',
          bottomMenuHeight: '',
          fAdBottom: '',
          isFirstIn: false,
          dzgiftdata: that.data.dzgiftdata,
          swiper: {             // tab功能清单
            autoplay: false,
            interval: 5000,
            duration: 1000,
            current: 0,
            itemnum: 4,
          },
        })

        that.getgifttab() // 积分换礼tab
        // that.Getmallconfig();//获取商场列表
        // 加一些活动数据
        if (common.isLogin()) {
          that.getUserAndMallCard()
        }

        res.map(async (item, index) => {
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
            } else if (item.PageAsse == 19) {
              // _that.getUserAndMallCard()
              if (common.isLogin()) {
                that.getMyCouponCount()
              }
            } else if (item.PageAsse == 20) {
              that.longImgData = item
              // 重置页面index
              that.data.longImgPageIndex = 1
              that.getLongImgData()
            } else if (item.PageAsse == 101) {
              if (common.isLogin()) {
                that.getNoticeFavoriteAndCheckinCount()
              }
            } else if (item.PageAsse == 102) {
              if (common.isLogin()) {
                that.getUserGiftPackage()
                that.getUserGiftPackageForMemerInfo()
              }
            } else if (item.PageAsse == 103) {
              if (common.isLogin()) {
                that.getMemberPlus()
              }
            } else if (item.PageAsse == 2) {
              if (common.isLogin()) {
                that.getMyCouponCount()
              }
            } else if (item.PageAsse == 108) {
              if (common.isLogin()) {
                that.getDistribtutionSummary()
              }
            } else if (item.Name == '新鸿基-小程序-首页-用户信息组件') {
              if (common.isLogin()) {
                that.getCustomCenterInfo() // 个人信息
                that.getexpireddata()// 获取到期积分
                that.getMyCouponCount() // 券包
                try {
                  await that.getlvgrade()
                } catch (e) {
                  console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
                }
                that.getGradeChangeRuleList() // 升级条件
                that.getNoticeFavoriteAndCheckinCount() // 未读消息
                that.getUnreadMsg()
              }
            } else if (item.Name == '新鸿基-小程序-首页-直播组件') {
              that.getlivelist() // 直播列表
            } else if (item.Name == '新鸿基-小程序-限时秒杀组件') {
              that.getQueryGoodsList() // 限时秒杀
            } else if (item.Name == '新鸿基-小程序-个人中心组件') {
              if (common.isLogin()) {
                that.getCustomCenterInfo() // 个人信息
                that.getexpireddata()// 获取到期积分
                that.getMyCouponCount() // 券包
                await that.getlvgrade()
                that.getGradeChangeRuleList()// 升级条件
              }
            } else if (item.Name == '新鸿基-小程序-首页Tab组件') {
            }
          }
        })
        // 计算位置
        if (res[0] && res[0].PageAsse == 5 && res[0].SideBar == 3) {
          // 获取场景值
          that.getLocation(res[0])
        }
        console.log('显示数据=======', res)
        // 更新数据

        that.setData({
          pageJson: res,
          mainStyle: mainStyle,
          mainClass: 'wrap wrap_v2',
        })

        that.setMenuBottom(globalSetting.BgColor)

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
  // 获取消息中心2.0未读消息
  getUnreadMsg() {
    common.invokeAPI(`${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`, {
      mallId: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (res.d != null) {
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].PageAsse == 101 || pageJson[item]?.Name === '新鸿基-小程序-首页-用户信息组件') {
                const m = pageJson[item]
                const { count: UnReadNoticeCount } = res.d
                m.UnReadNoticeCount = UnReadNoticeCount
                m.NoticeInfo = {
                  UnReadNoticeCount,
                  ...(m?.NoticeInfo || {}),
                }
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
  gotoLogin(e) {
    let url = ''
    common.goAuthPage(url)
  },
  // 页面上拉触底
  reachBottom() {
    console.log('页面上拉触底')
    that.data.pageJson.map(res => {
      if (res && res.PageAsse == 20) {
        if (!that.longImgStatus) {
          that.data.longImgPageIndex++
          that.getLongImgData()
        }
      } else if (res && res.PageAsse == 21) {
        if (!that.selectComponent('#shop-wf').data.loading) {
          that.selectComponent('#shop-wf').getList()
        }
      }
    })
  },
  gotoUserInfo: function () {
    let userinfoUrl = that.data.urlJson.userinfoUrl
    if (common.isLogin()) {
      common.goRoutePage(userinfoUrl)
    } else {
      common.goAuthPage(userinfoUrl)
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
  imgLoad(e) {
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
  setLongImgArr() {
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
  getHeight(arr) {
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
  getLongImgData() {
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
      successCallback(res) {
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
      errorCallback(res) { },
    }
    )
  },
  // 关闭打开二维码弹窗
  changeCodeStatus(e) {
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
              if (pageJson[item] && (pageJson[item].PageAsse == 101 || pageJson[item].Name == '新鸿基-小程序-首页-用户信息组件')) {
                // eslint-disable-next-line @typescript-eslint/no-unused-vars
                const { UnReadNoticeCount, ...rest } = res.d || {}
                pageJson[item].NoticeInfo = {
                  ...(pageJson[item].NoticeInfo || {}),
                  ...rest,
                }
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

  // 我的券包，展示可用券数
  getMyCouponCount: function () {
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
        pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            obj = `pageJson[${index}].quanNum`
            loginStatus = `pageJson[${index}].isLogin`
            that.setData({
              [obj]: quanNum,
              [loginStatus]: true,
            })
          } else if (item && (item.PageAsse == 2 || item.Name == '新鸿基-小程序-个人中心组件' || item.Name == '新鸿基-小程序-首页-用户信息组件')) {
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
  getDistribtutionSummary() {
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
      }, errorCallback(res) {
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
        let reOpenCardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/reopencard?redirectUrl=${encodeURIComponent(redirect)}`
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
    var redirect = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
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
    let selfIntegralurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfIntegral`  // 跳转自助积分页
    let couponUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // 券包列表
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
      selfIntegralurl: selfIntegralurl,
      couponUrl: couponUrl,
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
          let barCode = data.BarCode
          let qrCode = data.QrCode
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
  getUserAndMallCard: function (isRefresh) {
    if (!common.isLogin()) {
      return
    }
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d) {
          // memberCenter组件
          let obj = {}
          let userInfo = {}
          let pageJson = that.data.pageJson
          var loginStatus = {}
          let isHaveMC = false
          pageJson.map((item, index) => {
            if (item && item.PageAsse == 19) {
              isHaveMC = true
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
            info.mAvatar = `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')}`; + ')'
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
            var redirect = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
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
                    info.mAvatar = `background-image:url(${common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')}`; + ')'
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
      },
      errorCallback: function (res) { },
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
            // pageJson[i].promotionUrl = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/list?t=2'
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
          for (var i in proList) {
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
            console.log(pageJson[i])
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
  changeMall(e) {
    getApp().globalData.setMallStatus = 1
    let mallId = e.currentTarget.dataset.id
    let name = e.currentTarget.dataset.name
    getApp().setMallId(mallId)
    common.switchMall()
    common.setCookie('selectMallId', mallId)
    that.onPullDownRefresh(true)
  },
  // 切换商场确认
  confirmCallBack: function () {
    that.setData({
      isShowModal: false,
    })
    let mid = that.data.nearby.nearbyLocation.MallID || that.data.nearby.nearbyLocation.MallId
    getApp().setMallId(mid)
    common.setCookie('selectMallId', mid)
    that.onPullDownRefresh(true)
    that.Getmallconfig()// 获取商场列表
  },
  // 切换商场取消
  cancelCallBack: function () {
    that.setData({
      isShowModal: false,
    })
  },
  // 积分点击跳转
  toPointList() {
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
            json[item].leftMenuState = 'left_menu .on'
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
          that.selectComponent('#mcPopAd').check(check)
          // 切换商场弹窗广告的处理
          that.selectComponent('#mcFloatAd').check()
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
          menuBottom: `padding-bottom:${rect.height}px;background-color: ${color}`,
          bottomMenuHeight: rect.height,
        })
      }
    }).exec()
  },
  showToast() {
    this.setData({
      isShowDistributionInfo: true,
    })
    setTimeout(() => {
      this.setData({
        isShowDistributionInfo: false,
      })
    }, 2000)

  },


  // 定制
  getCustomCenterInfo() {
    var self = this
    var login = common.isLogin()
    if (!login) {
      return
    }
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`, postData, {
      isShowLoading: true,
      successCallback(res) {
        if (res.d) {
          let data = res.d
          if (common.isNullOrEmpty(data.Avatar)) {
            data.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else if (data.Avatar.indexOf('http') < 0) {
            data.Avatar = `https://i1.mallcoo.cn/${data.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
          }
          if (!common.isNullOrEmpty(data.CardPhoto)) {
            data.CardPhoto = common.formatImgUrl(data.CardPhoto, 622, 368, 0, 100, '_raw')
          } else {
            data.CardPhoto = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 622, 368, 0, 100, '_raw')
          }
          data.NickName = !!data.UserName ? data.UserName : data.NickName
          data.Bonus = common.numSeparateFormat(data.Bonus)
          data.cardtypeClass = `cardtype${data.CardLevel}`
          self.setData({
            conditionData: data,
          })
        }
      },
      errorCallback(err) {

      },
    })
  },

  getDay: function (num, str, today) {
    if (!today) {
      today = new Date()
    }
    today = new Date(today)
    var nowTime = today.getTime()
    var ms = 24 * 3600 * 1000 * num
    today.setTime(parseInt(nowTime + ms))
    var oYear = today.getFullYear()
    var oMoth = (today.getMonth() + 1).toString()
    if (oMoth.length <= 1) oMoth = `0${oMoth}`
    var oDay = today.getDate().toString()
    if (oDay.length <= 1) oDay = `0${oDay}`
    return oYear + str + oMoth + str + oDay
  },
  // 到期积分数据
  getexpireddata() {
    var self = this
    var login = common.isLogin()
    if (!login) {
      return
    }
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMallClearBonus`, postData, {
      isShowLoading: true,
      successCallback(res) {
        if (res.d) {
          let result = res.d
          let conditionData = self.data.conditionData
          conditionData.cleardata = result.slice(0, 2)
          conditionData.cleardata.forEach((item) => {
            item.ClearTime = common.dateFormat(item.ClearTime, 'yyyy-MM-dd')
            item.ClearTime = self.getDay(-1, '-', item.ClearTime)
            item.ClearTime = common.dateFormat(item.ClearTime, 'yyyy年MM月dd日')
          })
          var cleararr = conditionData.cleardata[0]
          conditionData.expiredtip = `您有${cleararr.ClearBonus}积分即将于${cleararr.ClearTime}清零，请及时使用`
          self.setData({
            conditionData: conditionData,
          })
        }
      },
    })
  },
  // 升级条件
  getGradeChangeRuleList() {
    let self = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/custom/common/GetMallCardUpCondition`, postData, {
      successCallback: function (res) {
        let result = res.d
        let ruleList = res.d.GradeConditionList
        let conditionData = self.data.conditionData
        if (res.m == 1 && ruleList !== null && result !== null) {
          // 处理升级条件数据
          ruleList.forEach((item) => {
            // 等级二时，目标消费值写死50000
            if (conditionData.CardLevel == 2) {
              item.ConditionSumValue = '50000'
            }

            item.schedule = item.CurrentConditionValue / item.ConditionSumValue * 100
            item.schedule = item.schedule > 100 ? 100 : parseInt(item.schedule)
            item.CurrentConditionValue1 = common.numSeparateFormat(item.CurrentConditionValue)
            item.ConditionSumValue1 = common.numSeparateFormat(item.ConditionSumValue)

            if (item.UpGradeTimeConditionDes == '本财年内再消费') {
              item.conditiontit = `自然年内累计消费满RMB ${item.ConditionSumValue1}` || {}
            } else if (item.UpGradeTimeConditionDes == '今日内再消费') {
              item.conditiontit = `当日消费满RMB ${item.ConditionSumValue1}` || {}
            }

            var conditionsumtit = []
            if (ruleList.length == 1) {
              conditionsumtit.push(item.conditiontit)
            } else {
              conditionsumtit.push(`${item.conditiontit}或`)
            }
            ruleList.conditionsumtit = conditionsumtit
          })
          // 筛选upGradeTimeCondition为 5（对应自然年消费）
          conditionData.yearcondition = ruleList.filter(item => {
            return item.UpGradeTimeCondition == 5
          })
          conditionData.conditionsumtit = ruleList.conditionsumtit[0] || {}
          conditionData.yearcondition = conditionData.yearcondition[0] || {}
          conditionData.result = result
          conditionData.ruleList = ruleList.slice(0, 2)

          // 绿卡等级且(当前消费满5w或者lvgradetag为true时)
          conditionData.isshowlvtag = conditionData.CardLevel == 2 && (conditionData.yearcondition.CurrentConditionValue > 50000 || conditionData.lvgradetag == true)
          if (!common.isNullOrEmpty(conditionData.cleardata)) {

            // 绿卡等级时，有清零积分同时又是(绿卡消费满5w或lvgradetag为true时)显示底部绿条
            if (conditionData.isshowlvtag) {
              conditionData.cardtypeClass = `cardtype${conditionData.CardLevel} cardlv2`
            } else {
              conditionData.cardtypeClass = `cardtype${conditionData.CardLevel} cardlv1`
            }

          } else {
            // 等级二时，无清零积分同时又是(绿卡消费满5w或lvgradetag为true时)显示底部绿条
            if (conditionData.isshowlvtag) {
              conditionData.cardtypeClass = `cardtype${conditionData.CardLevel} cardlv3`
            }
          }

        }
        self.setData({
          conditionData: conditionData,
        })
      },
    })
  },

  // 绿卡1自动升级
  getlvgrade() {
    let self = this
    return new Promise((resolve) => {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/custom/xhj/GetMemberUpgradeTag`, postData, {
        successCallback: function (res) {
          let result = res.d
          let conditionData = self.data.conditionData
          if (!common.isNullOrEmpty(result)) {
            conditionData.lvgradetag = result
            self.setData({
              conditionData: conditionData,
            })
          }

          resolve()
        },
        errorCallback() {
          resolve()
        },
      })
    })
  },

  // 获取会籍制度地址
  GetuserArticle: function () {
    var _this = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: ' XHJ_MembershipSystem_URL',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: function (res) {
        var ConfigValue = JSON.parse(res.d.ConfigValue)
        let conditionData = _this.data.conditionData
        var obj = ConfigValue.filter(item => {
          return item.CardLevel == conditionData.CardLevel
        })
        conditionData.articleUrl = obj[0].URL
        conditionData.elevatorRulesUrl = obj[0].ElevatorRulesUrl
        _this.setData({
          conditionData: conditionData,
        })
      },
      errorCallback: function (res) {
      },
    })
  },

  // 获取商场列表读config
  Getmallconfig: function () {
    let self = this
    // let selectMallId = common.getCookie('selectMallId')
    // let mallid= ''
    // if (selectMallId){
    //   mallid = selectMallId
    // }else{
    //   mallid = getApp().globalData.mallId
    // }
    const { appId } = getApp().globalData
    let postData = {
      MallID: 10000,
      /* 测试wxea5634114868161d */
      ConfigKey: appId === 'wxea5634114868161d' ? 'XHJ_MallConfig_test' : 'XHJ_MallConfig',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: function (res) {
        let result = JSON.parse(res.d.ConfigValue).GroupMall
        if (result) {
          const { mallId } = getApp().globalData
          let dzmalllist = self.data.dzmalllist
          dzmalllist.arr = result
          dzmalllist.currentMallItem = dzmalllist?.arr?.find?.(n => n.MallID === mallId),

            self.setData({
              dzmalllist: dzmalllist,
            })
          self.getLocationDZ(dzmalllist)
        }
      },
      errorCallback: function (res) {
      },
    })
  },
  getmallconfigValue: function () {
    let self = this
    const { mallId } = getApp().globalData
    let malllogo = self.data.malllogo
    let postData = {
      MallID: mallId,
      ConfigKey: 'Online_service_logo',
    }
    common.invokeAPI(`${that.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: (res) => {
        if (res.d) {
          let ConfigValue = JSON.parse(res.d.ConfigValue)
          let conditionData = self.data.conditionData
          malllogo = ConfigValue.logo
          self.setData({
            conditionData: conditionData,
            malllogo: malllogo,
          })
        }
      },
      errorCallback: (res) => { },
    })
  },

  // 显示升级规则弹框
  showupcondpop() {
    var self = this
    self.data.conditionData.isshowuppop = true
    self.setData({
      conditionData: self.data.conditionData,
    })
    self.GetuserArticle()
  },
  hideupcondpop() {
    var self = this
    self.data.conditionData.isshowuppop = false
    self.setData({
      conditionData: self.data.conditionData,
    })
  },

  // 上一页
  prevImg: function () {
    let self = this
    let swiper = self.data.swiper
    let current = self.data.swiper.current
    if (current > 0) {
      swiper.current = current - 1
    } else { return }

    self.setData({
      swiper: swiper,
    })
  },

  // 下一页
  nextImg: function () {

    let self = this
    let swiper = self.data.swiper
    let current = self.data.swiper.current
    self.data.pageJson.map((item, index) => {
      if (item && item.Name == '新鸿基-小程序-首页Tab组件') {
        var obj = item.MenuItemList
        if (current < obj.length && current != obj.length - 4) {
          swiper.current = current + 1
        } else { return }
      }
    })

    self.setData({
      swiper: swiper,
    })
  },

  // 定制积分换礼组件
  getgifttab() {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHG/GetConfig`, postData, {
      successCallback(res) {
        if (res.d) {
          var result = res.d
          var dzgiftdata = self.data.dzgiftdata
          dzgiftdata.Tabs = result.Tabs
          dzgiftdata.Gotos = result.Gotos
          self.setData({
            dzgiftdata: dzgiftdata,
          })
          self.getgiftlist(0)
        }
      },
    })
  },

  // 切换tab
  tabclick(e) {
    let self = this
    let dzgiftdata = self.data.dzgiftdata
    let curidx = e.currentTarget.dataset.index
    dzgiftdata.curidx = curidx
    self.setData({
      dzgiftdata: dzgiftdata,
    })
    self.getgiftlist(curidx)
  },

  // 定制积分换礼列表
  getgiftlist(item) {
    let self = this
    let postData = self.data.dzgiftdata.Tabs[item]
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHG/GetHomeGiftSource`, postData, {
      successCallback(res) {
        if (res.d) {
          var result = res.d
          var dzgiftdata = self.data.dzgiftdata
          result.forEach(item => {
            if (!common.isNullOrEmpty(item.Img)) {
              item.Img = common.formatImgUrl(item.Img, 330, 330, 1, 100, '_raw').replace(/sp_mall/g, 'sp_mall/')
            }
          })

          dzgiftdata.giftlist = result
          self.setData({
            dzgiftdata: dzgiftdata,
          })
        }
      },
    })
  },

  // 查看更多
  showgifturl() {
    let self = this
    var dzgiftdata = self.data.dzgiftdata
    dzgiftdata.isshowmore = true
    self.setData({
      dzgiftdata: dzgiftdata,
    })
  },
  hidegifturl() {
    let self = this
    var dzgiftdata = self.data.dzgiftdata
    dzgiftdata.isshowmore = false
    self.setData({
      dzgiftdata: dzgiftdata,
    })
  },

  // 活动列表跳转第三方小程序
  gotother: function (e) {
    let appid = e.currentTarget.dataset.appid
    let path = e.currentTarget.dataset.path || ''
    let extra = e.currentTarget.dataset.extra || {}

    wx.navigateToMiniProgram({
      appId: appid,
      path: path,
      extra: extra,
      success(res) {
        console.log('成功跳转第三方小程序')
      },
      fail: function (res) {
        wx.showModal({
          title: '提示',
          content: '跳转小程序失败',
          showCancel: false,
          confirmText: '确认',
        })
      },
    })
  },

  // 限时秒杀
  getQueryGoodsList() {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: '1',
      PageSize: '100',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHJ/QueryGoodsList`, postData, {
      successCallback(res) {
        if (res.d) {
          let result = res.d
          let dzstrike = self.data.dzstrike
          result.map((item) => {
            item.price = common.numSeparateFormat(item.price)
          })
          dzstrike.list = result
          self.setData({
            dzstrike: dzstrike,
          })
        }
      },
    })
  },

  // 处理定时器
  handleInterval: function () {
    let self = this
    let dzstrike = self.data.dzstrike
    if (dzstrike.list == null || dzstrike.list.length == 0) {
      return
    }
    if (dzstrike.intervalStarted) {
      return
    }
    self.setData({
      intervalStarted: true,
    })
    // todo 开启定时器
    self.timeInterval()
  },

  scountDown: function () {
    let self = this
    let dzstrike = self.data.dzstrike
    let list = dzstrike.list
    let dateNow = dzstrike.dateNow
    if (list.length == 0)
      return
    for (var i in list) {
      var tuan = list[i]
      if (dateNow < tuan.start) { // 团购未开始
        var leftTime = parseInt((tuan.start - dateNow) / 1000)
        var day = parseInt(leftTime / 3600 / 24)
        console.log(`day = ${day}`)
        if (day == 0) { // 团购开始倒计时
          tuan.time = self.wen(leftTime)
        }
        tuan.day = day
      } else if (dateNow < tuan.end) { // 团购进行中
        var endTime = parseInt((tuan.end - dateNow) / 1000)
        var endday = parseInt(endTime / 3600 / 24)
        if (endday == 0) { // 团购开始倒计时
          tuan.time = self.wen(endTime)
        }
        tuan.endday = endday
      }
      list[i] = tuan
    }
    dzstrike.list = list
    dateNow += 1000
    dzstrike.dateNow = dateNow
    self.setData({
      dzstrike: dzstrike,
    })
  },
  wen: function (leftTime) {
    let s = leftTime % 60
    let m = parseInt(leftTime / 60 % 60)
    let h = parseInt(leftTime / 3600 % 24)

    let ss = s < 10 ? (`0${s}`) : s
    let mm = m < 10 ? (`0${m}`) : m
    let hh = h < 10 ? (`0${h}`) : h

    let time = {
      hour: hh,
      minute: mm,
      second: ss,
    }

    return time
  },
  timeInterval: function () {
    let self = this
    let dzstrike = self.data.dzstrike
    dzstrike.setTimeInterval = setInterval(function () {
      self.scountDown()
    }, 1000)

    self.setData({
      dzstrike: dzstrike,
    })
  },
  // 限时秒杀跳转第三方地址
  gotostrike(e) {
    let appid = e.currentTarget.dataset.appid
    let url = e.currentTarget.dataset.path || ''
    wx.navigateToMiniProgram({
      appId: appid,
      path: url,
      success(res) {
        console.log('成功跳转第三方小程序')
      },
      fail: function (res) {
        wx.showModal({
          title: '提示',
          content: '跳转小程序失败',
          showCancel: false,
          confirmText: '确认',
        })
      },
    })
  },
  // 限时秒杀查看更多跳转小程序
  GetStrikeMore: function () {
    var _this = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'XHJ_GoodsPageIndex',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: function (res) {
        if (!common.isNullOrEmpty(res.d)) {
          let ConfigValue = JSON.parse(res.d.ConfigValue)
          let appid = ConfigValue.AppID
          let url = ConfigValue.PageIndex || ''
          wx.navigateToMiniProgram({
            appId: appid,
            path: url,
            success(res) {
              console.log('成功跳转第三方小程序')
            },
            fail: function (res) {
              wx.showModal({
                title: '提示',
                content: '跳转小程序失败',
                showCancel: false,
                confirmText: '确认',
              })
            },
          })
        }
      },
      errorCallback: function (res) {
      },
    })
  },

  // 获取直播列表
  getlivelist() {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: '1',
      PageSize: '10',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHG/GetLiveRooms`, postData, {
      successCallback(res) {
        if (res.d) {
          let result = res.d
          let livedata = self.data.livedata
          result.map((item) => {
            if (!common.isNullOrEmpty(item.Logo)) {
              item.Logo = common.formatImgUrl(item.Logo, 180, 180, 1, 80, '_raw')
            } else {
              item.Logo = 'https://res.mallcoo.net/img/noimage1.png'
            }
          })

          livedata.homelive = result[0]
          self.setData({
            livedata: livedata,
          })
        }
      },
    })
  },

}


module.exports = {
  setPage,
}
