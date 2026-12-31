import common from '@/libs/utils/common.js'
import store from '@/store'

function getSize(str) {
  var obj = {}
  str
    .split('?')[1]
    .split('&')
    .map((item) => {
      const arr = item.split('=')
      obj[arr[0]] = arr[1]
    })
  return obj
} //组装属性

function getAttr(arr) {
  var obj = ''
  arr.map((res) => {
    obj += res.Name + ':' + res.Value + ';'
  })
  return obj
} //处理文字

export const templateMaping = [
  {
    key: 1,
    value: 'focusPhotos',
    convert: function (data) {
      if(data.PhotoInfoList?.length) {
        data.PhotoInfoList = data.PhotoInfoList.filter(f => {
          const nt = new Date().getTime()
          if(f.ShowTimeType === 2) {
            if(f.ShowStartTime && nt < new Date(f.ShowStartTime).getTime()) {
              return false
            }
            if(f.ShowEndTime && nt > new Date(f.ShowEndTime).getTime()) {
              return false
            }
          }
          return true
        })
      }
      for (var i = 0; i < data.PhotoInfoList.length; i++) {
        data.PhotoInfoList[i].Photo = common.formatImgUrl(data.PhotoInfoList[i].Photo, data.DisplayWidth, data.DisplayHeight, 4, 80, '_raw')
      }

      data.curMcwxSwiperIdx = 0
      data.showDots = data.PhotoInfoList.length > 1 && (data.IsFull || data.IsBow)
      data.indicatorColor = '#fff'
      data.indicatorActiveColor = '#f5a623' //处理圆角、边距和描边

      var obj = {}
      if (data.Attributes) {
        data.Attributes.map((item) => {
          if (item.Name == 'sub-border') {
            obj[item.Name] = item.Value
          } else {
            if (item.Value == '1px') {
              obj[item.Name] = item.Value.replace(/px/g, 'rpx')
            } else {
              obj[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
            }
          }
        })
      }

      data.attr = obj
      data.swiperHeight = data.IsFull ? store.getters.systemInfo.windowHeight + 'px' : (data.DisplayHeight / data.DisplayWidth) * (750 - (data.attr['padding-left'] || '').replace(/rpx/g, '') * 2) + 'rpx' //判断是否有视频

      if (data.FocusVideo && data.VideoType == 2) {
        data.auto = false //自动轮播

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
      res.jifen = store.getters.ext.jifen
      const mUserStyle = res.UserInfoStyle
      const mHasCardBg = res.HasCardBg
      const mBgType = res.BgType
      const mUserBG = '' // if (common.isNullOrEmpty(mUserBG)){
      //   mUserBG = null;
      // }

      const mCssUserTopA = mUserStyle == 2 ? 'mine-topA' : ''
      let mCssUserBG = mUserStyle == 2 ? 'mine-hd-bg1' : ''
      mCssUserBG = mUserStyle == 2 ? 'mine-hd-bg1' : ''
      mCssUserBG = (mUserStyle == 1 || mUserStyle == 3) && res._UserInfoBgPhotoUrl ? 'mine-hd-bg1 mine-hd-mask' : mCssUserBG
      const mCssMineHead = res._DisplayBtnCount > 0 ? '' : 'mine-head'
      const mBtn1 = res.ButtonList && res.ButtonList[0] ? res.ButtonList[0] : {}
      const mBtn2 = res.ButtonList && res.ButtonList[1] ? res.ButtonList[1] : {}
      const mBtn3 = res.ButtonList && res.ButtonList[2] ? res.ButtonList[2] : {}
      res.mUserStyle = mUserStyle
      res.mHasCardBg = mHasCardBg
      res.mBgType = mBgType
      res.mUserBG = mUserBG
      res.mCssUserTopA = mCssUserTopA
      res.mCssUserBG = mCssUserBG
      res.mCssMineHead = mCssMineHead
      res.mBtn1 = mBtn1
      res.mBtn2 = mBtn2
      res.mBtn3 = mBtn3 //设置和会员卡图标处理

      res.CardIcon = res.CardIcon && '/@sources_i1/' + res.CardIcon.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      res.SetUpIcon = res.SetUpIcon && '/@sources_i1/' + res.SetUpIcon.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      // console.log(res) //判断是否有积分这个选项

      res.refreshStatus = false
      res.ButtonList.map((item) => {
        if (item.ButtonType == 4 && item.Display) {
          res.refreshStatus = true
        }
      }) //按钮宽度

      if (res.UserInfoStyle == 5) {
        var btnNum = 0
        res.ButtonList.map((res) => {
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
        if (res._UserInfoBgPhotoUrl) {
          res.unbg5 = 'background-image:url(' + res._UserInfoBgPhotoUrl + ')'
        } else if (res.BgColor) {
          res.unbg5 = 'background-color:' + res.BgColor
        } else {
          res.unbg5 = ''
        } //处理付费会员信息

        if (res.IsSeniorMember) {
          if (res.SeniorMember.BgPhoto) {
            res.SeniorMember.bgStyle = 'background-image:url(' + common.formatImgUrl(res.SeniorMember.BgPhoto) + ')'
          } else if (res.SeniorMember.BgColor) {
            res.SeniorMember.bgStyle = 'background-color:' + res.SeniorMember.BgColor
          } //处理图片
          res.SeniorMember.Content.forEach((item) => {
            if (item.Icon) {
              item.size = getSize(item.Icon)
              item.Icon = common.formatImgUrl(item.Icon)
            } else {
              item.size = {
                w: 0,
                h: 0,
              }
              item.Icon = ''
            }

            item.attr = getAttr(item.Attributes)
            item.subAttr = getAttr(item.SubAttributes)
            item.Attributes.map((item2) => {
              if (item2.Name == 'font-size') {
                item2.Value = item2.Value.replace(/px/g, '') * 2 + 'rpx'
              }
            })
            item.SubAttributes.map((item2) => {
              if (item2.Name == 'font-size') {
                item2.Value = item2.Value.replace(/px/g, '') * 2 + 'rpx'
              }
            })
          }) //读取图片的尺寸
          if (res.SeniorMember.LeftIcon) {
            res.SeniorMember.leftSize = getSize(res.SeniorMember.LeftIcon)
            res.SeniorMember.LeftIcon = common.formatImgUrl(res.SeniorMember.LeftIcon)
          } else {
            res.SeniorMember.leftSize = {
              w: 0,
              h: 0,
            }
            res.SeniorMember.LeftIcon = ''
          }
          store.dispatch('userCard/setSeniorMember', res.SeniorMember)
        }
      }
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
      if (_data.UserCardAvatar) {
        _data.UserCardAvatar = common.formatImgUrl(_data.UserCardAvatar, 100, 100, 1, 80, '_raw')
      }
      if (_data.UserCardBgImg) {
        _data.UserCardBgImg = common.formatImgUrl(_data.UserCardBgImg)
      }
      return _data
    },
  },
  {
    key: 2,
    value: 'menu',
    valueCenter: 'ucMenu',
    convert: function (data) {
      const indexMenuType = data.IndexMenuType

      for (var i = 0; i < data.MenuItemList.length; i++) {
        if (!common.isNullOrEmpty(data.MenuItemList[i].Photo)) {
          data.MenuItemList[i].Photo = common.formatImgUrl(data.MenuItemList[i].Photo, 90, 90, 1, 80, '_raw')
        } else {
          data.MenuItemList[i].Photo = '/@sources_res/img/noimage1.png'
        }

        data.MenuItemList[i].animtetype = 'atime' + parseInt(Math.random() * 9 + 1)
      }

      let colwidth = 33.33

      if (indexMenuType == 0) {
        //首页类型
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
        data.scrollbarWidth = 0 // 列数

        const rowNumber = Math.ceil(data.MenuItemList.length / (data.RevealRows * data.IndexMenuStyle)) // 每列icons数

        const rowItemNumber = data.RevealRows * data.IndexMenuStyle
        data.rows = [] // 末列宽度

        const lastRowNumber = data.MenuItemList.length - (rowNumber - 1) * rowItemNumber

        for (let i = 0; i < rowNumber; i++) {
          if (i === rowNumber - 1 && i !== 0) {
            const lastRowWidth = `${Math.ceil(lastRowNumber / data.RevealRows) * colwidth}%`
            const lastRowIconWidth = `${(100 / Math.ceil(lastRowNumber / data.RevealRows)).toFixed(2)}%`
            data.rows.push({
              MenuItemList: data.MenuItemList.slice(i * rowItemNumber, data.MenuItemList.length),
              lastRowWidth: lastRowWidth,
              lastRowIconWidth: lastRowIconWidth,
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
      console.log(data)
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

      var tImgOpen = '/@sources_res/mobile/css/1.0.0/images/leftMenu.png'

      if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
        tImgOpen = common.formatImgUrl(data.SideBarOpenIcon, 54, 54, 2, 80, '_raw', 2)
      }

      data.tImgOpen = tImgOpen
      data.mTopStyle = `padding-top:${store.getters.systemInfo.statusBarHeight}px;top: 0px;`
      data.navComStyle = `top:${store.getters.systemInfo.statusBarHeight + 44}px;padding-top: 26rpx;`
      var cssSideBar = 'menu_default'

      if (data.IsCustomerSideBarMenuIcon) {
        cssSideBar = ''
      }

      data.cssSideBar = cssSideBar //左侧功能

      let cssNavi = ''
      let cssNaviStyle = ''
      let photoForNameType = ''

      if (data.NaviLeftAlign == 1 && data.NaviRightStyle == 0 && !data.HasSideBar) {
        cssNavi = 'taL'
        cssNaviStyle = 'padding-left: 10px;'
      }

      if (!common.isNullOrEmpty(data.NaviLeftPhoto)) {
        data.NaviLeftPhoto = common.formatImgUrl(data.NaviLeftPhoto, 1, 60, 4, 80, '_raw')
      }

      data.cssNavi = cssNavi
      data.cssNaviStyle = cssNaviStyle //右侧功能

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
      var lImgOpen = '/@sources_res/mobile/css/1.0.0/images/Left_menu.png'
      var lImgClose = '/@sources_res/mobile/css/1.0.0/images/close.png'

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
      } //处理位置数据

      if (data.SideBar == 3) {
        //整理数组
        if (data.SideBarContent && data.SideBarContent.length) {
          const arr = [].concat(
            ...data.SideBarContent.map((item, index) => {
              return item.Mall
            })
          )
          data.arr = arr
        }
      }
      if (data.SideBar === 4 && data.SideBarStyle4Content && data.SideBarStyle4Content.length) {
        store.dispatch('headSideBar/setMallInfoList', data.SideBarStyle4Content)
        let arr = []
        data.SideBarStyle4Content.forEach((f) => {
          if (f.Mall && f.Mall.length) {
            arr = [...arr, ...f.Mall]
          }
        })
        data.arr = arr
      }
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
      } // 图文

      for (var k = 0; k < data.Blocks.length; k++) {
        var block3 = data.Blocks[k]
        var content = block3.Contents && block3.Contents[0] ? block3.Contents[0] : {}
        var width = content.Photo && content.Width ? content.Width : content.DisplayWidth
        var height = content.Photo && content.Height ? content.Height : content.DisplayHeight
        content.calcWidth = width
        content.calcHeight = height
        content.photoSrc = common.formatImgUrl(data.Blocks[k].Contents[0].Photo, width, height, 1, 80, '_raw')
        content.divStyle = 'padding-top:' + (height / width) * 100 + '%;'

        if (data.TmplClass == 'temp24' || data.TmplClass == 'temp25') {
          content.divStyle += `width: ${width}rpx;height: ${height}rpx;`
        }
      } // 垂直滑动标题

      for (var m = 0; m < data.VDyTitleBlocks.length; m++) {
        var block4 = data.VDyTitleBlocks[m]
        const content = block4.Contents && block4.Contents[0] ? block4.Contents[0] : {}
        const width = content.Width ? content.Width : content.DisplayWidth
        content.divStyle = 'width:' + width / 2 + 'px'
      }

      for (var m1 = 0; m1 < data.VDyBlocks.length; m1++) {
        var blockM = data.VDyBlocks[m1]

        for (var m2 = 0; m2 < blockM.Contents.length; m2++) {
          var cm = blockM.Contents[m2]
          const width = cm.Photo && cm.Width ? cm.Width : cm.DisplayWidth
          const height = cm.Photo && cm.Height ? cm.Height : cm.DisplayHeight
          blockM.Contents[m2].photoSrc = common.formatImgUrl(cm.Photo, width, height, 1, 28, '_raw')
        }
      } //处理圆角、描边和左右边距

      var obj = {}
      data.WholeStyle = ''
      data.paddingBetween = '0rpx'

      if (data.Attributes) {
        data.Attributes.map((item) => {
          if (item.Name == 'sub-border') {
            obj[item.Name] = item.Value
          } else if (item.Name == 'background-color') {
            obj[item.Name] = item.Value
          } else {
            if (item.Value == '1px') {
              obj[item.Name] = item.Value.replace(/px/g, 'rpx')
            } else {
              obj[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
            }
          }

          data.WholeStyle += item.Name + ':' + obj[item.Name] + ';'
        })
        data.attr = obj
      } //水平和垂直滑块处理

      for (var n = 0; n < data.DyBlocks.length; n++) {
        var block5 = data.DyBlocks[n]
        var slideItem = block5.Contents
        var itemHeight = slideItem[0]._Height
        var itemWidth = slideItem[0]._Width // 找出一个数组中最大的height和width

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
          let _height = (itemHeight * (750 / block5._SlideCount)) / itemWidth //判断多图模式下是细分割还是粗分割或者是不分割
          if (data.attr['margin-between'] == '20rpx') {
            //粗分割
            data.paddingBetween = '10rpx'
            _height = _height - 16
          } else if (data.attr['margin-between'] == '1rpx') {
            data.paddingBetween = '1px'
          } else {
            data.paddingBetween = '0rpx'
          }

          block5._HeightStyle = 'height:' + _height + 'rpx'
          block5.Contents = slideItem.concat(block5.Contents)
        } else {
          const _height = (itemHeight * (750 - (data.attr['padding-left'] || '').replace(/rpx/g, '') * 2)) / itemWidth

          block5._HeightStyle = 'height:' + _height + 'rpx'
        }
      }
      //判断当前图片分分割模式

      if (data.attr['margin-between'] && data.attr['margin-between'] == '20rpx') {
        data.imgClass = 'wide'
      } else if (data.attr['margin-between'] && data.attr['margin-between'] == '1rpx') {
        data.imgClass = 'thin'
      } else {
        data.imgClass = 'none'
      }

      return data
    },
  }, //活动组件
  {
    key: 15,
    value: 'activity',
    convert: function (data) {
      data.TitlePhoto = data.TitlePhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      data.BtnPhoto = data.BtnPhoto ? data.BtnPhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/') : ''
      var attr = {}

      if (data.Attributes) {
        data.Attributes.map((item, index) => {
          attr[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
        })
      }

      data.attr = attr
      return data
    },
  }, //优惠组件
  {
    key: 16,
    value: 'discount',
    convert: function (data) {
      data.TitlePhoto = data.TitlePhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      data.BtnPhoto = data.BtnPhoto ? data.BtnPhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/') : ''
      data.promotionUrl = 'v/marketing/promotion/index?t=2&orderF=5&IsNew=true'
      var attr = {}

      if (data.Attributes) {
        data.Attributes.map((item, index) => {
          attr[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
        })
      }

      data.attr = attr
      return data
    },
  }, //积分换礼
  {
    key: 17,
    value: 'exchange',
    convert: function (data) {
      data.TitlePhoto = data.TitlePhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      data.BtnPhoto = data.BtnPhoto ? data.BtnPhoto.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/') : ''
      var attr = {}

      if (data.Attributes) {
        data.Attributes.map((item, index) => {
          attr[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
        })
      }

      data.attr = attr
      data.jifen = store.getters.ext.jifen
      return data
    },
  }, //商品瀑布流
  {
    key: 21,
    value: 'shopWaterfall',
    convert: function (data) {
      data.top = store.getters.systemInfo.statusBarHeight + 44 + 'px'
      var attr = {}

      if (data.Attributes) {
        data.Attributes.map((item, index) => {
          attr[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
        })
      }

      data.attr = attr
      return data
    },
  }, //商品2.0
  {
    key: 113,
    value: 'shoppingModel',
    convert: function (data) {
      data.top = store.getters.systemInfo.statusBarHeight + 44 + 'px'
      var attr = {}

      if (data.Attributes) {
        data.Attributes.map((item, index) => {
          attr[item.Name] = item.Value ? item.Value.replace(/px/g, '') * 2 + 'rpx' : ''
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
      return data
    },
  },
  {
    key: 117,
    value: 'payMemberBottom',
    convert: (data) => {
      return data
    },
  },
  {
    key: 118,
    value: 'payMemberModal',
    convert: (data) => {
      return data
    },
  }, //瀑布流组件
  {
    key: 18,
    value: 'waterfall',
    convert: function (data) {
      //处理圆角、描边和左右边距
      var obj = {}
      data.Attributes = data.Attributes.map((item) => {
        if (item.Name == 'sub-border') {
          obj[item.Name] = item.Value
        } else {
          obj[item.Name] = item.Value.replace(/px/g, 'rpx')
        }

        if (item.Name == 'margin-between') {
          obj['between'] = Math.floor(item.Value.replace(/px/g, '') / 2) + 'rpx'
        }
      }) //获取累加的高度

      var getHeight = function (arr) {
        var total = 0
        arr.map((item, index) => {
          total += item.Height
        })
        return total
      }

      data.attr = obj //处理图片数据

      var imgArr = data.Blocks[0].Contents //所有的源数据

      var left = [] //左边数组

      var right = [] //右边数组
      //处理数据

      imgArr.map((item, index) => {
        var leftHeight = getHeight(left) //获取左边的高度

        var rightHeight = getHeight(right) //获取右边的高度

        item.Photo = '/@sources_i1/' + item.Photo.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')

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
      data.url = 'v/home/user/index'
      var url = 'v/home/index/index'
      data.cardUrl = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(url)
      data.quanUrl = 'v/coupon/mycoupon/index'
      data.loginUrl = 'v/home/user/index'
      data.jifen = store.getters.ext.jifen
      return data
    },
  }, //长图
  {
    key: 20,
    value: 'longimg',
    convert: function (data) {
      data.leftArr = [] //左边数组

      data.rightArr = [] //右边数组

      var obj = {}

      if (data.Attributes) {
        data.Attributes.map((item) => {
          obj[item.Name] = item.Value.replace(/px/g, '') * 2 + 'rpx'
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

      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${data.BgColor} !important;">${htmlDecode(data.Content)}</div>`
      return data
    },
  },
  {
    key: 116,
    value: 'payMemberCard',
    convert: (data) => {
      return data
    },
  },
  {
    key: 117,
    value: 'payMemberBottom',
    convert: (data) => {
      return data
    },
  },
  {
    key: 118,
    value: 'payMemberModal',
    convert: (data) => {
      return data
    },
  },
]
