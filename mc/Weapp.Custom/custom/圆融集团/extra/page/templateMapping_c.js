import common from '../../utils/common'
module.exports = {
  templates: [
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
          try{
            data.SideBarContent = JSON.parse(data.SideBarContent)
          }catch (e) {}
        }

        if (data.SideBarStyle4Content) {
          try{
            data.SideBarStyle4Content = JSON.parse(data.SideBarStyle4Content)
          }catch (e) {}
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
            getApp().globalData.mallInfoList = arr
          }
        }

        if (data.SideBar == 4) {
          // 整理数组
          if (data.SideBarStyle4Content) {
            getApp().globalData.mallInfoList = data.SideBarStyle4Content
            data.SideBarContent =  data.SideBarStyle4Content
          }
        }
        console.log('-------------------data',data)
        return data
      },
    },
  ],
}
