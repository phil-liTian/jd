const common = require('../../../utils/common.js')
const homeUtil = require('/homePageData.js')
const app = getApp()
let custom_api = app.globalData.domain + 'api/custom/'
const SiteDomain_Home_WebSite = app.globalData.domain + 'a/home/'

const templateMaping = [
  {
    key: 1,
    value: 'focusPhotos',
    convert: function(data) {
      for (var i = 0; i < data.PhotoInfoList.length; i++) {
        data.PhotoInfoList[i].Photo = common.formatImgUrl(data.PhotoInfoList[i].Photo, data.DisplayWidth, data.DisplayHeight, 4, 80, '_raw')
      }
      data.curMcwxSwiperIdx = 0;
      data.swiperHeight = data.IsFull ? app.globalData.windowHeight + 'px' : data.DisplayHeight / data.DisplayWidth * 750 + 'rpx';
      data.showDots = data.PhotoInfoList.length > 1 && (data.IsFull || data.IsBow) ? true : false;
      data.indicatorColor = '#fff';
      data.indicatorActiveColor = '#f5a623';
      data.previousMargin = !data.IsFull && !data.IsBow ? '32rpx' : '';
      return data
    },
  },
  {
    key: 101,
    value: 'userInfo',
    convert: function(res) {
      console.log('首页个人中心' + JSON.stringify(res))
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

      return res
    },
  },
  {
    key: 2,
    value: 'menu',
    convert: function(data) {
      for (var i = 0; i < data.MenuItemList.length; i++) {
        data.MenuItemList[i].Photo = common.formatImgUrl(data.MenuItemList[i].Photo, 90, 90, 1, 80, '_raw')
        data.MenuItemList[i].animtetype = 'atime' + parseInt(Math.random() * 9 + 1)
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
    convert: function(data) {
      var css_pos_sideBar = ''
      if (data && data.NaviLeftStyle == 0 && data.NaviRightStyle) {
        css_pos_sideBar = 'posAb-top'
        data.css_pos_sideBar = css_pos_sideBar
      }
      if (data) {
        var isNaviFloat = data ? data.IsNaviFloat : false
        if (data.HasSideBar && data.SideBar == 1 && (data.NaviLeftStyle == 0 && data.NaviRightStyle == 0)) {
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
      //左侧功能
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
      //右侧功能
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
      return data
    },
  },
  {
    key: 9,
    value: 'row',
    convert: function(data) {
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
        content.divStyle = 'padding-top:' + (height / width) * 100 + '%;'

        if (data.TmplClass == 'temp24' || data.TmplClass == 'temp25') {
          content.divStyle += `width: ${width}rpx;height: ${height}rpx;`
        }
      }

      // 垂直滑动标题
      for (var m = 0; m < data.VDyTitleBlocks.length; m++) {
        var block4 = data.VDyTitleBlocks[m]
        var content = block4.Contents && block4.Contents[0] ? block4.Contents[0] : {}
        var width = content.Width ? content.Width : content.DisplayWidth
        content.divStyle = 'width:' + width / 2 + 'px'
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

      //水平和垂直滑块处理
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
          block5._HeightStyle = 'height:' + _height + 'rpx'
          block5.Contents = slideItem.concat(block5.Contents)
        } else {
          var _height = (itemHeight * (750 - 32 * 2)) / itemWidth
          block5._HeightStyle = 'height:' + _height + 'rpx'
        }
      }
      return data
    },
  },
  {
    key: 11,
    value: 'bottomMenu',
    convert: function(data) {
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
    convert: function(data) {
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${
        data.BgColor
      } !important;">${common.formatRichText(data.Content)}</div>`
      return data
    },
  },
  {
    key: '群光广场首页头部',
    value: 'login',
    convert: function(data) {
      data.link_Feedback = `${app.globalData.domain}a/home/${app.globalData.mallId}/Feedback/List`
      data.user = {}
      data.qrShow = false
      return data
    },
  },
]

const master = require('../../../utils/app/master.js')
var isFirstIn = true

Page(
  master.build({
    //needAuth:true,
    data: {
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      cardNo: '',
    },
    onReady: function() {},
    onShow: function() {
      if (!isFirstIn) {
        let pageJson = this.data.pageJson
        // 获取用户信息(定制组件)
        let mdata = (this.card = pageJson.find(item => {
          return item && item.Name === '群光广场首页头部'
        }))
        if (mdata) {
          this.getUserAndMallCard()
        }
      }
    },
    onHide: function() {},
    onLoad: function() {
      // 首页配置
      this.reloadHomePageData()
    },
    //重载页面的内容
    reloadHomePageData: function(reloadCallback) {
      wx.showLoading({
        title: '首页内容加载',
      })
      var _that = this

      homeUtil.getHomePageData(
        templateMaping,
        function(res, d) {
          var globalSetting = d
          var mainStyle = `background-color: ${globalSetting.BgColor};`
          isFirstIn = false

          if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
            globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
            mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
          }

          //先初始化值再设置值
          _that.setData({
            pageJson: [],
            mainStyle: '',
            mainClass: '',
            menuBottom: '',
            bottomMenuHeight: '',
            fAdBottom: '',
          })

          // 获取用户信息(定制组件)
          let mdata = (_that.card = res.find(item => {
            return item && item.Name === '群光广场首页头部'
          }))
          if (mdata) {
            _that.getUserAndMallCard()
          }

          _that.setData({
            pageJson: res,
            mainStyle: mainStyle,
            mainClass: 'wrap wrap_v2',
          })

          _that.setMenuBottom()

          wx.hideLoading()
          reloadCallback && reloadCallback()
        },
        function() {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      )
    },
    menuTap: function() {
      var json = this.data.pageJson
      var mainClass = ''
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          if (json[item].leftMenuState == 'left_menu') {
            json[item].leftMenuState = 'left_menu .on'
            mainClass = 'wrap wrap_v2 on'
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
    openSiderBar: function() {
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
    closeSiderBar: function() {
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
    mcwxSwiperChage: function(e) {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 1) {
          json[item].curMcwxSwiperIdx = e.detail.current
        }
      }
      this.setData({
        pageJson: json,
      })
    },
    onPullDownRefresh: function() {
      var that = this
      //需要对下拉高度进行判断
      this.reloadHomePageData(function() {
        wx.stopPullDownRefresh({
          complete: function(res) {
            // 下拉刷新Ad
            that.selectComponent('#mcPopAd').check()
            that.selectComponent('#mcFloatAd').check()
          },
        })
      })
    },
    getUserAndMallCard: function() {
      const isLogin = common.isLogin()
      const MallID = getApp().globalData.mallId
      var that = this

      if (isLogin) {
        common.invokeAPI(
          custom_api + 'Common/GetUserAndMallCard',
          { MallID },
          {
            successCallback: function(res) {
              let pageJson = that.data.pageJson

              if (pageJson != null) {
                let d = (that.card = pageJson.find(item => {
                  return item && item.Name === '群光广场首页头部'
                }))
                if (d !== undefined) {
                  d.qrcodeImg = `${SiteDomain_Home_WebSite}${MallID}/service/CreateQrCode?code=${res.d.QrCode}&w=320&h=320`
                  d.barcodeImg = `${SiteDomain_Home_WebSite}${MallID}/service/CreateBarCode?code=${res.d.QrCode}&w=710&h=140`
                  d.isLogin = isLogin
                  d.user = res.d
                  d.user.Avatar = that.getAvatar(res.d.Avatar, 100, 100)
                  d.qrClose = function() {
                    d.qrShow = false
                    that.setData({ pageJson: pageJson })
                  }
                  that.setData({ pageJson: pageJson })
                }
              }
            },
            errorCallback: function() {},
          }
        )
      }
    },
    //如果有浮动广告且广告在底部，设置页面距离底部高度
    addfAdBottom: function(e) {
      this.setData({
        fAdBottom: `padding-bottom:${e.detail.h}rpx;`,
      })
    },
    //用户头像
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

    // 底部有menu时，设置页面距底部的距离
    setMenuBottom: function() {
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

    onShareAppMessage: function() {
      return {
        path: common.getShareUrl(this.domain + "a/home/" + getApp().globalData.mallId),
      }
    },
    // 首页自定义组件 卡二维码（关闭）
    qrClose() {
      this.card.qrShow = false
      this.setData({ pageJson: this.data.pageJson })
    },
    // 首页自定义组件 卡二维码（打开）
    qrOpen(e) {
      const isLogin = common.isLogin()
      if (isLogin) {
        let s1 = e.currentTarget.dataset.cardno
        if (common.isNullOrEmpty(s1)) {
          var obcUrl = `${app.globalData.domain}a/user/${app.globalData.mallId}/obc?redirectUrl=${encodeURIComponent(app.globalData.homePageUrl)}`
          common.goRoutePage(obcUrl)
          return
        }

        this.card.qrShow = true
        this.setData({ pageJson: this.data.pageJson })
      } else {
        let url = this.pageUrl
        common.goAuthPage(url)
      }
    },
    // 首页自定义组件 卡二维码（用户中心）
    toUser() {
      const isLogin = common.isLogin()
      let url = `${app.globalData.domain}a/user/${app.globalData.mallId}/center`
      if (isLogin) {
        common.goRoutePage(url)
      } else {
        common.goAuthPage(url)
      }
    },
    toMessage() {
      const isLogin = common.isLogin()
      let url = `${app.globalData.domain}a/home/${app.globalData.mallId}/Feedback/List`
      if (isLogin) {
        common.goRoutePage(url)
      } else {
        common.goAuthPage(url)
      }
    },
  })
)
