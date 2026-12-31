import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
const common = require('../../../utils/common.js')
const homeUtil = require('/homePageData.js')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')
const { requireScope } = require('../../../utils/app/permissionGuard.js')

const app = getApp()
const windowHeight = getApp().globalData.windowHeight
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
      // console.log('首页个人中心' + JSON.stringify(res));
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
    value: 'xtdNavi',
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
      var tImgOpen = 'https://res.mallcoo.net/custom_mini/10763/images/leftMenu.png'
      if (!common.isNullOrEmpty(data.SideBarOpenIcon)) {
        tImgOpen = common.formatImgUrl(data.SideBarOpenIcon, 54, 54, 2, 80, '_raw', 2)
      }
      data.tImgOpen = tImgOpen
      data.mTopStyle = `padding-top:${getApp().globalData.statusBarHeight}px`
      data.navComStyle = `top:${getApp().globalData.statusBarHeight + 44}px;padding-top: 26rpx;`
      if (data.SideBar == 3) {
        data.navComStyle = `${data.navComStyle}border: 1rpx solid #efefef;`
      }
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

      // 2020-04-29兼容标准版导航
      ;(function () {
        if (data.SideBar == 3) {
          // 整理数组
          if (data.SideBarContent) {
            let arr = [].concat(
              ...JSON.parse(data.SideBarContent).map(item => {
                return item.Mall
              })
            )
            data.arr = arr
          }
        }
        data.SideBarContent = data.SideBarContent && JSON.parse(data.SideBarContent)
      })()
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
  {
    key: '新天地小程序活动列表',
    value: 'xtdHomeActiv',
    convert: function (res) {
      return res
    },
  },
  {
    key: '新天地小程序积分兑换',
    value: 'xtdHomePoint',
    convert: function (res) {
      return res
    },
  },
  {
    key: '新天地小程序优惠列表',
    value: 'xtdHomePromotion',
    convert: function (res) {
      return res
    },
  },
  {
    key: '新天地小程序当前积分',
    value: 'xtdHomeUser',
    convert: function (res) {
      res.Js = JSON.parse(res.Js)
      for (var i in res.Js.Items) {
        res.Js.Items[i].Photo = common.formatImgUrl(res.Js.Items[i].Photo, 335, 113, 1, 80, '_raw')
      }
      return res
    },
  },
  {
    key: '新天地小程序悬浮图标',
    value: 'xtdHomeSusIcon',
    convert: function (res) {
      res.Js = JSON.parse(res.Js)
      // console.log(JSON.stringify(res))
      return res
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
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${
        data.BgColor
      } !important;">${common.formatRichText(data.Content)}</div>`
      return data
    },
  },
  // 新天地v2定制组件
  {
    key: '新天地-小程序-首页-电商组件',
    value: 'xtdOnlineRetailers',
    convert: function (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-滚屏消息组件',
    value: 'xtdscollinfo',
    convert: function (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-直播组件',
    value: 'xtdliveTv',
    convert (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-iTiandi Go组件',
    value: 'xtdgo',
    convert (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-秒杀组件',
    value: 'xtdLimitedTime',
    convert (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-商户组件',
    value: 'xtdmerchant',
    convert (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-头部组件',
    value: 'xtdnewhead',
    convert (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-活礼惠组件',
    value: 'xtdhlh',
    convert (data) {
      data.tabList = [
        {
          id: 'tabactivity',
          img: 'https://i1.mallcoo.cn/sp_mall/64l6dbc8-18b6-4d53-8c30-b44ce359e52f.png',
          lighton: 'https://i1.mallcoo.cn/sp_mall/63l7d1d0-a100-42f5-a25c-fba631fee79c.png',
          cn: '商场活动',
          en: 'WHAT\'S NEW',
        },
        {
          id: 'tabpointexchange',
          img: 'https://i1.mallcoo.cn/sp_mall/68l1dcf5-7120-4a7c-a9d4-d326bf39f9a2.png',
          lighton: 'https://i1.mallcoo.cn/sp_mall/6dldd2cf-55bd-4cd2-b34d-3753ff1da3c8.png',
          cn: '积分兑换',
          en: 'POINTS',
        },
        {
          id: 'tabcoupon',
          img: 'https://i1.mallcoo.cn/sp_mall/62lcdcd0-1b2c-4567-bb1d-361d4fee0a2d.png',
          lighton: 'https://i1.mallcoo.cn/sp_mall/6el8d8d1-bcca-4e6a-97eb-dbc721f00032.png',
          cn: '领优惠券',
          en: 'COUPONS',
        },
      ]
      data.isFixedtabTitle = false
      data.fixedtabTitleTop = ''
      data.tabindex = 0
      data.statusBarHeight = getApp().globalData.statusBarHeight
      return data
    },
  },
  {
    key: '新天地-小程序-首页-社群组件',
    value: 'xtdcommunity',
    convert (data) {
      return data
    },
  },
  {
    key: '新天地-小程序-首页-降级和积分清零组件',
    value: 'xtdRoll',
    convert (data) {
      return data
    },
  },
]
var selectMallId = 0
var isFirstIn = true
const master = require('../../../utils/app/master.js')
Page(
  master.build({
    autologinCallback: function () {
      var _that = this
      setTimeout(function () {
        let pageJson = _that.data.pageJson
        let mdata = pageJson.find(item => {
          return item && item.Name === '新天地小程序当前积分'
        })
        if (mdata) {
          _that.getUserAndMallCard()
        }
      }, 500)
    },
    // needAuth:true,
    data: {
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },
      ],
      isAdPopShow: false,
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      msgTop: getApp().globalData.statusBarHeight + 44,
      msgLink: '',
      msgDot: false,
      isMsg: false,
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
      mallList: [],
      isShowModal: false, // 是否展示定位提示弹框
      popShow: false,
      guide: {
        showGuide: false, // 新手指引弹框显示2019-11-21
        showSider: false,
      },
      psObj: {
        activity: 2,
        points: 4,
        coupons: 3,
      },
      initStatus: [],
      top: getApp().globalData.statusBarHeight,
      headHeight: '',
      isShowBackTop: false,
      showSelect: false, // 选择商场的弹窗
      selectMallId: getApp().globalData.mallId,
      selectArr: [], // 选择商场的数组
    },
    onReady: function () {
      // var that = this
      // wx.createSelectorQuery().select('#newHead').boundingClientRect(function(rect){
      //   debugger
      //   that.setData({
      //     headHeight: rect.height  // 节点的高度
      //   })
      // }).exec()
    },
    computeHead ({ scrollTop }) {
      if (scrollTop > 0 && !this.data.newHeadFixedStatus) {
        this.data.newHeadFixedStatus = true
        if (this.selectComponent('#xtdNew')) {
          this.selectComponent('#xtdNew').setFixed(true)
        }
      } else if (scrollTop <= 0 && this.data.newHeadFixedStatus) {
        this.data.newHeadFixedStatus = false
        if (this.selectComponent('#xtdNew')) {
          this.selectComponent('#xtdNew').setFixed(false)
        }
      }
    },
    onShow: function () {
      const isLogin = common.isLogin()
      if (!isFirstIn) {
        let pageJson = this.data.pageJson
        let isNeedRefresh = false
        for (var i in pageJson) {
          if (pageJson[i] && pageJson[i].Name == '新天地小程序当前积分') {
            if (pageJson[i].isLogin && pageJson[i].isLogin != common.isLogin()) {
              isNeedRefresh = true
              pageJson[i].isLogin = common.isLogin()
            }
            isLogin && this.getUserAndMallCard()
          }
        }
        if (isNeedRefresh) {
          this.setData({
            pageJson: pageJson,
          })
        }
        if (this.data.isMsg) {
          isLogin && this.getUnReadNoticeCount()
        }
      }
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
    getTopImage () {
      getDataByTemplate('homeConfig', 'headerConfig', ['bg']).then(res => {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
        if(res.show) {
          this.setData({
            headerBg: common.formatImgUrl(res.list[0]?.bg, null,null, 1, 100, '_raw'),
          })
        }else {
          this.setData({
            headerBg: '',
          })
        }
      }).catch(() => {
        this.setData({
          headerBg: '',
        })
      })
    },
    onLoad: function () {
      var _that = this
      this.directMallGet()
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid)) {
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.reloadHomePageData()
      this.setData({
        msgLink: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List`,
      })
    },
    directMallGet: function () {
      // directMallID
      let id = common.getCookie('directMallID')
      if (!common.isNullOrEmpty(id)) {
        selectMallId = id
        common.removeCookie('directMallID')
      }
    },

    // 重载页面的内容
    reloadHomePageData: function (reloadCallback) {
      this.getTopImage()

      wx.showLoading({
        title: '首页内容加载',
      })
      // 加载侧边栏数据
      // this.getMallExtentionConfig()
      // 创建video实例
      this.myVideo = wx.createVideoContext('myVideo')
      this.myVideo.stop()
      var _that = this
      this.setData({
        ['guide.showGuide']: false, // 关闭新手指引2019-11-21
        isMsg: false, // 关闭信息
      })
      var pageJson = homeUtil.getHomePageData(
        templateMaping,
        function (res, d) {
          var globalSetting = d
          var mainStyle = `background-color: ${globalSetting.BgColor};`
          isFirstIn = false
          if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
            globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
            mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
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
          for (var i in res) {
            if (res[i] && res[i].PageAsse == 5) {
              res[i].mallList = _that.data.mallList
            } else if (res[i] && res[i].Name == '新天地小程序活动列表') {
              _that.getActivityList()
            } else if (res[i] && res[i].Name == '新天地小程序积分兑换') {
              _that.getGiftInfo()
            } else if (res[i] && res[i].Name == '新天地小程序优惠列表') {
              _that.getPromotionList()
            } else if (res[i] && res[i].Name == '新天地小程序当前积分') {
              var loginUrl = `${_that.domain}a/user/${getApp().globalData.mallId}/login`
              res[i].isLogin = common.isLogin()
              res[i].loginUrl = loginUrl
              _that.getUserAndMallCard()
            } else if (res[i] && res[i].Name == '新天地-小程序-首页-头部组件') {
              var loginUrl = `${_that.domain}a/user/${getApp().globalData.mallId}/login`
              res[i].isLogin = common.isLogin()
              res[i].loginUrl = loginUrl
              _that.getUserAndMallCard()
            } else if (res[i] && res[i].Name == '新天地-小程序-首页-活礼惠组件') {
              _that.hlhIndex = i
              _that.hlhListAlias = `pageJson[${i}]`
              _that.data.psObj = {
                activity: 50,
                points: 50,
                coupons: 50,
              }
              _that.getActivityList()
              _that.getGiftInfo()
              _that.getPromotionList()
            }
            // 计算位置
            if (res[0] && res[0].PageAsse == 5 && res[0].SideBar == 3) {
              // 获取场景值
              _that.getLocation(res[0])
            }
          }
          _that.setData(
            {
              pageJson: res,
              mainStyle: mainStyle,
              mainClass: 'wrap wrap_v2',
            },
            function () {
              _that.showGuide()
            }
          )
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
      // this.getMallExtentionConfig()以前入口
      this.getIsShowMsgForHome()
    },

    getUserAndMallCard: function () {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/Common/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d) {
            let isNeedRefresh = false
            let userInfo = res.d
            let avatar = userInfo.Avatar
            let cardLevel = userInfo.CardLevel
            if (avatar) {
              userInfo.Avatar = `background-image:url(${common.formatImgUrl(avatar, 80, 80, 1, 100, '_raw')}`
              ;+')'
            } else {
              userInfo.Avatar = `background-image:url(${getApp().globalData.defaultImgUrl})`
            }
            if (cardLevel == 1) {
              userInfo.cardType = 'type-1'
            } else if (cardLevel == 2) {
              userInfo.cardType = 'type-2'
            } else if (cardLevel == 3) {
              userInfo.cardType = 'type-3'
            } else if (cardLevel == 4) {
              userInfo.cardType = 'type-4'
            }
            let pageJson = that.data.pageJson
            for (var i in pageJson) {
              if (pageJson[i] && (pageJson[i].Name == '新天地小程序当前积分' || pageJson[i].Name == '新天地-小程序-首页-头部组件')) {
                if (!pageJson[i].userInfo) {
                  pageJson[i].userInfo = userInfo
                  isNeedRefresh = true
                } else {
                  let info = pageJson[i].userInfo
                  if (info.Avatar != userInfo.Avatar || info.cardType != userInfo.cardType || info.Bonus != userInfo.Bonus) {
                    pageJson[i].userInfo = userInfo
                    isNeedRefresh = true
                  }
                }
              }
            }
            if (isNeedRefresh) {
              that.setData({
                pageJson: pageJson,
              })
            }
            that.getXtdMyCouponCount()
          }
        },
        errorCallback: function (res) {},
      })
    },
    getXtdMyCouponCount: function () {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(`${this.domain}api/custom/Common/GetMyCouponCount`, postData, {
        successCallback: function (res) {
          let isNeedRefresh = false
          let pageJson = that.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && (pageJson[item].Name == '新天地小程序当前积分' || pageJson[item].Name == '新天地-小程序-首页-头部组件')) {
                if (common.isNullOrEmpty(pageJson[item].userInfo.couponCount)) {
                  pageJson[item].userInfo.couponCount = res.d
                  isNeedRefresh = true
                } else {
                  if (pageJson[item].userInfo.couponCount != res.d) {
                    pageJson[item].userInfo.couponCount = res.d
                    isNeedRefresh = true
                  }
                }
              }
            }
            if (isNeedRefresh) {
              that.setData({
                pageJson: pageJson,
              })
            }
          }
        },
        errorCallback: function () {},
      })
    },
    getMallExtentionConfig: function (data) {
      return
      let that = this
      // common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      //   successCallback: function(res) {
      let configValue = data.arr
      requireScope({
        scene: 'location',
        checkOnly: true,
        action: () => {
          getLocationPoint({
            type: 'wgs84',
            success (res) {
              let latitude = res.latitude
              let longitude = res.longitude

              for (var i in configValue) {
                let midMallDistance = common.getDistance(latitude, longitude, configValue[i].mall[0].Location.latitude, configValue[i].mall[0].Location.longitude)
                let nearbyMid = configValue[i].mall[0].mallId
                let nearbyMall = configValue[i].mall[0].mallName
                for (var n in configValue[i].mall) {
                  let location = configValue[i].mall[n].Location
                  let distance = common.getDistance(latitude, longitude, location.latitude, location.longitude)
                  if (distance < midMallDistance) {
                    midMallDistance = distance
                    nearbyMid = configValue[i].mall[n].mallId
                    nearbyMall = configValue[i].mall[n].mallName
                  }
                  configValue[i].mall[n].distance = distance
                }
                configValue[i].distance = midMallDistance
                configValue[i].nearbyMid = nearbyMid
                configValue[i].nearbyMall = nearbyMall
                // configValue[i].mall.sort(function (a, b) { return a.distance - b.distance });
              }
              configValue.sort(function (a, b) {
                return a.distance - b.distance
              })
              // console.log(JSON.stringify(configValue));
              let mallid = common.getCookie('selectMallId')
              if (common.isNullOrEmpty(mallid) && getApp().globalData.mallId != configValue[0].nearbyMid) {
                getApp().setMallId(configValue[0].nearbyMid)
                common.switchMall()
                common.setCookie('selectMallId', configValue[0].nearbyMid)
                that.setData({
                  mallList: configValue,
                })
                that.onPullDownRefresh()

                return
              }
              console.log(`当前mallid == ${getApp().globalData.mallId}`)
              console.log(`最近的mallid == ${configValue[0].nearbyMid}`)
              console.log(`selectMallId == ${selectMallId}`)
              if (getApp().globalData.mallId != configValue[0].nearbyMid && selectMallId == 0) {
                that.setData({
                  isShowModal: true,
                  mallList: configValue,
                  nearbyMid: configValue[0].nearbyMid,
                  nearbyMall: configValue[0].nearbyMall,
                })
              } else {
                let pageJson = that.data.pageJson
                if (pageJson != null) {
                  for (var item in pageJson) {
                    if (pageJson[item] && pageJson[item].PageAsse == 5) {
                      pageJson[item].mallList = configValue
                    }
                  }
                  that.setData({
                    pageJson: pageJson,
                  })
                }
                that.setData({
                  mallList: configValue,
                })
                // that.onPullDownRefresh();
              }
            },
            fail (res) {
              // console.log("定位fail="+JSON.stringify(res))
              selectMallId = getApp().globalData.mallId
              let pageJson = that.data.pageJson
              if (pageJson != null) {
                for (var item in pageJson) {
                  if (pageJson[item] && pageJson[item].PageAsse == 5) {
                    pageJson[item].mallList = configValue
                  }
                }
                that.setData({
                  pageJson: pageJson,
                })
              }
              that.setData({
                mallList: configValue,
              })
              // that.onPullDownRefresh();
              // 展示新手指引
              that.showGuide('fail')
            },
            complete (res) {},
          })
        },
        deny: () => { /* 未授权时保留当前商场，由用户手动选场 */ },
      })
      //   },
      //   // errorCallback: function(res) {},
      // })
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
              let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
              if (minDistance == 0 || minDistance - distance > 0) {
                minDistance = distance
                nearBy = item
              }
            })
            if (getApp().globalData.mallId != nearBy.MallId) {
              // 不一致
              let mallid = common.getCookie('selectMallId')
              if (!common.isNullOrEmpty(mallid) && getApp().globalData.setMallStatus == 0) {
                // 不一致且非首次进入
                _that.setData({
                  isShowModal: true,
                  // nearby: {
                  //   minDistance,
                  //   nearbyLocation: nearBy,
                  // },
                  nearbyMall: nearBy.MallName,
                  nearbyMid: nearBy.MallId,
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
            } else {
              getApp().globalData.setMallStatus = 1 // 弹窗的状态
            }
          },
          fail (err) {
            if (getApp().globalData.notSwitchMallByLocation) return
            let mallid = common.getCookie('selectMallId')
            if (common.isNullOrEmpty(mallid)) {
              that.data.pageJson.map(item => {
                if (item && item.PageAsse == 5) {
                  that.setData({
                    selectArr: item.arr,
                    showSelect: true,
                  })
                }
              })
            }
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
    showPop ({ detail }) {
      this.setData({
        isShowModal: true,
        nearbyMall: detail.nearbyMall,
        nearbyMid: detail.nearbyMid,
      })
    },
    // 展示侧边栏
    showSider () {
      var isOld = this.data.pageJson.find(item => {
        return item && item.PageAsse == 5
      })
      if (isOld) {
        // 标准版展开侧边栏
        this.menuTap()
      } else {
        // 定制版展开侧边栏
        this.selectComponent('#xtdNew').menuTap()
        // console.log(this.selectComponent('#xtdNewHead'))
      }
    },
    // 展示新手指引
    showGuide (status) {
      if (!common.getCookie('_guide')) {
        let obj = {
          showGuide: true,
          showSider: status == 'fail' ? true : false,
        }
        this.setData({
          guide: obj,
        })
      }
    },
    // 导航结束
    guideEnd () {
      if (this.data.guide.showSider) {
        this.menuTap()
      }
    },
    confirmCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      let mid = this.data.nearbyMid
      selectMallId = mid
      getApp().setMallId(mid)
      common.switchMall()
      this.setData({
        popShow: true,
      })
      common.setCookie('selectMallId', mid)
      this.onPullDownRefresh()
    },

    cancelCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      selectMallId = getApp().globalData.mallId
      let pageJson = this.data.pageJson
      if (pageJson != null) {
        let mallList = this.data.mallList
        for (var item in pageJson) {
          if (pageJson[item] && pageJson[item].PageAsse == 5) {
            pageJson[item].mallList = mallList
          }
        }
        this.setData({
          pageJson: pageJson,
        })
      }
      // this.onPullDownRefresh();
    },

    changeMall: function (e) {
      let mallid = e.currentTarget.dataset.id || e.detail.currentTarget.dataset.id
      this.setData({
        showSelect: false,
      })
      getApp().setMallId(mallid)
      common.switchMall()
      getApp().globalData.setMallStatus = 1
      common.setCookie('selectMallId', mallid)
      this.onPullDownRefresh()
    },
    // 选择弹窗
    changeSelectMall (e) {
      let mallid = e.currentTarget.dataset.id || e.detail.currentTarget.dataset.id
      this.setData({
        selectMallId: mallid,
      })
    },

    // 展示弹窗
    showSelectPop (data) {
      let mallid = common.getCookie('selectMallId')
      if (common.isNullOrEmpty(mallid)) {
        var that = this
        // 处理数据
        let detailData = data.detail.map(item => {
          return item.mall
        })
        detailData = this.flatten(detailData)
        detailData = detailData.map(item => {
          item.MallId = item.mallId
          item.MallName = item.mallName
          return item
        })
        this.setData({
          showSelect: true,
          selectArr: detailData,
        })
      }
    },

    flatten (arr) {
      while (arr.some(item => Array.isArray(item))) {
        arr = [].concat(...arr)
      }
      return arr
    },

    // 关闭选择商场
    closeSelect () {
      this.setData({
        showSelect: !this.data.showSelect,
      })
    },

    getGiftInfo: function () {
      let that = this
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: this.data.psObj.points,
        cid: 0,
        bs: '',
      }

      common.invokeAPI(`${this.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
        successCallback: function (res) {
          let result = res.d
          let giftList = []
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            let price = `${result[i].b}积分`
            if (result[i].PayType == 1) {
              price += `+${result[i].PayMoney}元`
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
              bonus: result[i].b,
              id: result[i].id,
            })
          }
          let pageJson = that.data.pageJson
          for (var i in pageJson) {
            if (pageJson[i] && (pageJson[i].Name == '新天地小程序积分兑换' || pageJson[i].Name == '新天地-小程序-首页-活礼惠组件')) {
              pageJson[i].giftList = giftList
              pageJson[i].giftUrl = `${that.domain}a/gift/${getApp().globalData.mallId}`
              if (giftList.length < that.data.psObj.points) {
                pageJson[i].giftAll = true
              }
              var obj = pageJson[i]
              that.setData(
                {
                  [`pageJson[${i}]`]: obj,
                },
                function () {
                  that.data.initStatus.push(true)
                  that.init()
                }
              )
            }
          }
          // that.setData({
          //   pageJson: pageJson,
          // }, function() {
          //   that.data.initStatus.push(true)
          //   that.init()
          // })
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

    getPromotionList: function () {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
        pageIndex: 1,
        pageSize: this.data.psObj.coupons,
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
              if (common.isNullOrEmpty(proList[i].PhotoSmall)) {
                proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
              } else {
                proList[i].Photo = common.formatImgUrl(proList[i].PhotoSmall, 180, 180, 1, 100, '_raw')
              }
              proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            }
          }
          let pageJson = that.data.pageJson
          for (var i in pageJson) {
            if (pageJson[i] && (pageJson[i].Name == '新天地小程序优惠列表' || pageJson[i].Name == '新天地-小程序-首页-活礼惠组件')) {
              pageJson[i].promotionList = proList
              pageJson[i].promotionUrl = `${that.domain}a/custom/${getApp().globalData.mallId}/xtd/offerlist`
              if (proList.length < that.data.psObj.coupons) {
                pageJson[i].promotionAll = true
              }
              var obj = pageJson[i]
              that.setData(
                {
                  [`pageJson[${i}]`]: obj,
                },
                function () {
                  that.data.initStatus.push(true)
                  that.init()
                }
              )
            }
          }
          // that.setData({
          //   pageJson: pageJson,
          // }, function() {
          //   that.data.initStatus.push(true)
          //   that.init()
          // })
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    getActivityList: function () {
      let that = this
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = -1
      postData.pageIndex = 1
      postData.pageSize = this.data.psObj.activity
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
              var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
              var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
              var week = ` 周${'日一二三四五六'.charAt(date.getDay())}`
              proList[i].dataStr = `${common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week} ${common.dateFormat(proList[i].StartTime, 'HH:mm')}`
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = '进行中'
              } else if (status == 2) {
                proList[i].flag = '即将开始'
              } else if (status == 3) {
                proList[i].flag = '已经结束'
              }

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'http://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  }
                }
              }
            }
          }
          let pageJson = that.data.pageJson
          for (var i in pageJson) {
            if (pageJson[i] && (pageJson[i].Name == '新天地小程序活动列表' || pageJson[i].Name == '新天地-小程序-首页-活礼惠组件')) {
              pageJson[i].activityList = proList
              pageJson[i].activityUrl = `${that.domain}a/custom/${getApp().globalData.mallId}/xtd/activitylist`
              if (proList.length < that.data.psObj.activity) {
                pageJson[i].activityAll = true
              }
              var obj = pageJson[i]
              that.setData(
                {
                  [`pageJson[${i}]`]: obj,
                },
                function () {
                  that.data.initStatus.push(true)
                  that.init()
                }
              )
            }
          }
          // that.setData({
          //   pageJson: pageJson,
          // }, function () {
          //   that.data.initStatus.push(true)
          //   that.init()
          // })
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

    menuTap: function () {
      var json = this.data.pageJson
      var mainClass = ''
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          if (json[item].leftMenuState == 'left_menu') {
            json[item].leftMenuState = 'left_menu .on'
            if (json[item].SideBar != 3) {
              mainClass = 'wrap wrap_v2 on'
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
      this.setData({
        pageJson: json,
      })
    },
    onPullDownRefresh: function () {
      var that = this
      // 需要对下拉高度进行判断
      this.reloadHomePageData(function () {
        wx.stopPullDownRefresh({
          complete: function (res) {
            // 下拉刷新Ad
            that.selectComponent('#mcPopAd').check()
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
              menuBottom: `padding-bottom:${rect.height + 20}px;`,
              bottomMenuHeight: rect.height,
            })
          }
        })
        .exec()
    },

    gotoUserInfo: function () {
      let userinfoUrl = `${this.domain}a/user/${getApp().globalData.mallId}/center` // 跳转链接
      common.goRoutePage(userinfoUrl)
    },

    gotoCoupon: function () {
      let infourl = `${this.domain}a/coupon/${getApp().globalData.mallId}` // 跳转链接
      common.goRoutePage(infourl)
    },
    /**
     * @describe: 广告弹窗状态改变
     * @user: holmes
     * @date: 2022/3/28
     * @params:
     * @return:
     */
    popAdStatusChange (e) {
      this.setData({
        isAdPopShow: e.detail,
      })
    },

    // //用户和会员卡信息
    // getUserAndMallCard: function () {
    //   let self = this;
    //   var postData = {
    //     MallId: getApp().globalData.mallId,
    //   }
    //   common.invokeAPI(self.domain + 'api/user/user/GetUserAndMallCard', postData, {
    //     successCallback: function (res) {
    //       if (res.d !== null) {
    //         let info = res.d;
    //         let sex = "";
    //         if (info.Gender == 1) {
    //           sex = "男士";
    //         } else if (info.Gender == 2) {
    //           sex = "女士";
    //         }
    //         let userinfoUrl = self.domain + "a/user/" + self.mallId + "/Info"; //跳转链接
    //         let noticelistUrl = self.domain + "a/user/" + self.mallId + "/Notice/List"; //跳转链接
    //         let favourlistUrl = self.domain + "a/home/" + self.mallId + "/Shop/FavouriteList?"; //跳转链接
    //         let syncErrCode = info.SyncErrCode;
    //         let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard;
    //         let avatar = info.Avatar;
    //         info.Sex = sex;
    //         if (!common.isNullOrEmpty(avatar) && self.data.isLogin) {
    //           info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw'); + ")";
    //         } else {
    //           info.Avatar = "background-image:url(" + getApp().globalData.defaultImgUrl + ")";
    //         }
    //         info.userinfoUrl = userinfoUrl;
    //         info.noticelistUrl = noticelistUrl;
    //         info.favourlistUrl = favourlistUrl;
    //         self.setData({
    //           syncErrCode: syncErrCode,
    //           isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard
    //         });
    //         if (info.SyncState == 2) {
    //           //会员卡图片
    //           let imgUserCard = info.CardPhoto;
    //           if (!common.isNullOrEmpty(imgUserCard)) {
    //             imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw');
    //           } else {
    //             imgUserCard = common.formatImgUrl("sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg", 710, 420, 0, 100, '_raw')
    //           }
    //           info.CardPhoto = imgUserCard;
    //           //会员卡号
    //           let cardNo = info.CardNo;
    //           let cardnoArr = cardNo.split("");
    //           let cardnoformat = "";
    //           for (let i = 0; i < cardnoArr.length; i++) {
    //             if ((i + 1) % 4 != 0) {
    //               if (cardnoArr.length > i) {
    //                 cardnoformat += cardnoArr[i];
    //               }
    //             } else {
    //               if (cardnoArr.length > i) {
    //                 cardnoformat += (cardnoArr[i] + " ");
    //               }
    //             }
    //           }
    //           info.CardNo = cardnoformat;
    //           let codeJson = self.data.codeJson;
    //           codeJson.cardNo = cardnoformat;
    //           codeJson.cardTitle = info.CardTitle;
    //           self.setData({
    //             codeJson: codeJson,
    //             cardNo: cardNo
    //           })
    //         }
    //         let pageJson = self.data.pageJson;
    //         if (pageJson != null) {
    //           for (var item in pageJson) {
    //             if (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102) {
    //               if (pageJson[item].PageAsse == 101) {
    //                 let userInfoStyle = pageJson[item].UserInfoStyle;
    //                 if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && self.data.isLogin) {
    //                   info.Avatar = "background-image:url(" + common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw'); + ")";
    //                 }
    //                 let mUserBG = "";
    //                 if (!common.isNullOrEmpty(pageJson[item]._UserInfoBgPhotoUrl)) {
    //                   mUserBG = common.formatImgUrl(pageJson[item]._UserInfoBgPhotoUrl, 750, 0, 3, 100, '_raw');
    //                 }
    //                 if (pageJson[item].HasCardBg && info.CardNo) {
    //                   mUserBG = info.CardPhoto;
    //                 }
    //                 if (!common.isNullOrEmpty(mUserBG)) {
    //                   pageJson[item].mCssUserBG = "mine-hd-bg1 mine-hd-mask";
    //                   if (pageJson[item].mUserStyle == 2) {
    //                     pageJson[item].mCssUserBG = "mine-hd-bg1";
    //                   }
    //                 }
    //                 pageJson[item].mUserBG = mUserBG;
    //                 if (pageJson[item].mUserStyle == 3) {
    //                   self.getMemberPlus(item);
    //                 }
    //               }
    //               pageJson[item].UserInfo = info;
    //             }

    //           }
    //           self.setData({
    //             pageJson: pageJson
    //           })
    //         }
    //       }
    //     },
    //     errorCallback: function (res) {
    //       self.showError(res);
    //       wx.showToast({
    //         icon: 'none',
    //         duration: 2000,
    //         title: res.e ? res.e : res.errMsg
    //       });
    //     }
    //   });
    // },
    // //获取未读消息数、关注品牌数、签到次数
    // getNoticeFavoriteAndCheckinCount: function () {
    //   let self = this;
    //   common.invokeAPI(self.domain + 'api/user/user/GetNoticeFavoriteAndCheckinCount', {
    //     MallId: getApp().globalData.mallId
    //   }, {
    //       successCallback: function (res) {
    //         if (res.d != null) {
    //           let isOpenCheckIn = res.d.IsOpenCheckin;
    //           self.setData({
    //             isOpenCheckIn: isOpenCheckIn
    //           })
    //           let pageJson = self.data.pageJson;
    //           if (pageJson != null) {
    //             for (var item in pageJson) {
    //               if (pageJson[item].PageAsse == 101) {
    //                 pageJson[item].NoticeInfo = res.d;
    //               }
    //             }
    //             self.setData({
    //               pageJson: pageJson
    //             })
    //           }
    //         }
    //       },
    //       errorCallback: function (res) {
    //         common.showError(res);
    //         wx.showToast({
    //           icon: 'none',
    //           duration: 2000,
    //           title: res.e ? res.e : res.errMsg
    //         });
    //       }
    //     });
    // },
    // //付费会员
    // getMemberPlus: function (index) {
    //   let self = this;
    //   var postData = {
    //     MallId: getApp().globalData.mallId,
    //   }
    //   common.invokeAPI(self.domain + 'a/vip/API/MemberPlus/Get', postData, {
    //     successCallback: function (res) {
    //       let data = res.d;
    //       if (data != null) {
    //         let currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd');
    //         let icon = data.Icon;
    //         let isHaveIcon = true;
    //         let url = data.DescUrl;
    //         let rightUrl = self.domain + "a/vip/" + self.mallId;
    //         let rightConfirmUrl = self.domain + "a/vip/" + self.mallId + "/order/confirm";
    //         if (common.isNullOrEmpty(icon)) {
    //           isHaveIcon = false;
    //         }
    //         data.DescUrl = url;
    //         data.CurrentDate = currentDate;
    //         data.rightUrl = rightUrl;
    //         data.rightConfirmUrl = rightConfirmUrl;
    //         data.isHaveIcon = isHaveIcon;
    //         let pageJson = self.data.pageJson;
    //         if (pageJson != null) {
    //           if (index) {
    //             pageJson[index].MemberPlusInfo = data;
    //           } else {
    //             for (var item in pageJson) {
    //               if (pageJson[item].PageAsse == 103) {
    //                 pageJson[item].MemberPlusInfo = data;
    //               }
    //             }
    //           }
    //           self.setData({
    //             pageJson: pageJson
    //           })
    //         }

    //       }
    //     },
    //     errorCallback: function (res) {
    //       common.showError(res);
    //       wx.showToast({
    //         icon: 'none',
    //         duration: 2000,
    //         title: res.e ? res.e : res.errMsg
    //       });
    //     }
    //   });
    // },
    // 是否显示消息入口
    getIsShowMsgForHome: function () {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'XTD_IsShowMsgForHome',
      }
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          let configValue = JSON.parse(res.d.ConfigValue)
          console.log(configValue, 'configValue')
          if (configValue) {
            _this.setData({
              isMsg: configValue,
            })
            common.isLogin() &&  _this.getUnReadNoticeCount()
          } else {
            _this.setData({
              isMsg: false,
            })
          }
        },
        errorCallback: function (res) {
          _this.setData({
            isMsg: false,
          })
        },
      })
    },
    // 获取未读消息数
    getUnReadNoticeCount: function () {
      let self = this
      common.invokeAPI(
        `${self.domain}api/user/user/GetNoticeFavoriteAndCheckinCount`,
        {
          MallId: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (res.d != null) {
              var UnReadNoticeCount = res.d.UnReadNoticeCount
              self.setData({
                msgDot: UnReadNoticeCount > 0,
              })
            }
          },
          errorCallback: function (res) {},
        }
      )
    },
    // 2020-05-06新增活礼惠tab
    // tab选项单击
    tabClickHandle (e) {
      this.tabChangeHandle(e)
      this.tabScrollHandle(e)
    },
    // tab选项单击切换
    tabChangeHandle (e) {
      let { tabindex } = e.currentTarget.dataset
      this.setData({
        [`${this.hlhListAlias}tabindex`]: tabindex,
      })
    },
    // tab选项单击页面滚动
    tabScrollHandle (e) {
      const query = wx.createSelectorQuery()
      query.select(`.home-${e.currentTarget.dataset.id}`).fields({
        rect: true,
      })
      query.selectViewport().scrollOffset()
      // query.select('.home-title').boundingClientRect()
      // query.select('.home-tabtitle').boundingClientRect()
      query.exec(res => {
        // debugger
        // let statusHeight = this.data.pageJson[this.hlhIndex].statusBarHeight,
        //   height = statusHeight + res[2].height + res[3].height,
        //   top = res[0].top + res[1].scrollTop
        // top = this.data.pageJson[this.hlhIndex].isFixedtabTitle ? top - height - statusHeight : top - height * 2
        wx.pageScrollTo({
          scrollTop: res[0].top - (this.data.twoHeight - 140) + res[1].scrollTop,
        })
      })
    },
    init () {
      if (!this.hlhListAlias || this.data.initStatus.length < 3) return false
      const query = wx.createSelectorQuery()
      query.select('.home-titleout').boundingClientRect()
      query.select('.home-tab2').boundingClientRect()
      query.exec(res => {
        if (res[0]) {
          this.data.fixedtabTitleTop = res[0].height
          this.setData({
            [`${this.hlhListAlias}fixedtabTitleTop`]: res[0].height,
          })
        }

        if (res[1]) {
          this.data.twoHeight = res[1].height + this.data.fixedtabTitleTop + 140
        }
      })
    },
    initscroll (e) {
      if (e.scrollTop > windowHeight && !this.data.isShowBackTop) {
        this.setData({
          isShowBackTop: true,
        })
      } else if (e.scrollTop <= windowHeight && this.data.isShowBackTop) {
        this.setData({
          isShowBackTop: false,
        })
      }
      if (!this.hlhListAlias) return false
      const query = wx.createSelectorQuery()
      query
        .select('.home-tabtitleout')
        .boundingClientRect()
        .select('.home-tabpointexchange')
        .boundingClientRect()
        .select('.home-tabcoupon')
        .boundingClientRect()
        .select('.home-end')
        .boundingClientRect()
        .exec(res => {
          if (res[0]) {
            var rect = res[0]
            if (rect.top < this.data.fixedtabTitleTop && res[3].top >= 0) {
              if (!this.data.setStatus) {
                this.setData({
                  [`${this.hlhListAlias}isFixedtabTitle`]: true,
                })
                this.data.setStatus = true
              }
            } else if (this.data.setStatus || res[3].top < 0) {
              this.setData({
                [`${this.hlhListAlias}isFixedtabTitle`]: false,
              })
              this.data.setStatus = false
            }
          }

          if (res[0].top <= this.data.twoHeight && res[1].top > this.data.twoHeight && !this.data.res0) {
            this.data.res0 = true
            this.data.res1 = false
            this.data.res2 = false
            this.setData({
              [`${this.hlhListAlias}tabindex`]: 0,
            })
          }

          if (res[1].top <= this.data.twoHeight && res[2].top > this.data.twoHeight && !this.data.res1) {
            this.data.res0 = false
            this.data.res1 = true
            this.data.res2 = false
            this.setData({
              [`${this.hlhListAlias}tabindex`]: 1,
            })
          }

          if (res[2].top <= this.data.twoHeight && !this.data.res2) {
            this.data.res0 = false
            this.data.res1 = false
            this.data.res2 = true
            this.setData({
              [`${this.hlhListAlias}tabindex`]: 2,
            })
          }
        })
    },
    // 页面滚动事件监听
    tabFixedHandle ({ scrollTop }) {
      // var obj = {}
      // this.data.pageJson.map(item => {
      //   if(item && item.Name == '新天地-小程序-首页-活礼惠组件'){
      //     obj = item
      //   }
      // })
      // if(this.data.hometabconTop <= (scrollTop + this.data.fixedtabTitleTop)) {
      //   if(!this.data.setStatus){
      //     console.log(111)
      //     this.setData({
      //       [this.hlhListAlias + 'isFixedtabTitle']: true
      //     })
      //     this.data.setStatus = true
      //   }
      // }else if(obj.isFixedtabTitle){
      //   obj.isFixedtabTitle = false
      //   console.log(2222)
      //   this.setData({
      //     [this.hlhListAlias + 'isFixedtabTitle']: false
      //   })
      //   this.data.setStatus = false
      // }
      // const query = wx.createSelectorQuery()
      // query
      //   .select('.home-tabcon')
      //   .boundingClientRect(rect => {
      //     let bool = rect.top < 0 ? true : false;
      //       // titleName = bool ? '上海新天地' : 'iTiandi'
      //     this.setData({
      //       [this.hlhListAlias + 'isFixedtabTitle']: bool
      //     })
      //   })
      //   .select('.home-titleout')
      //   .fields({ size: true }, res => {
      //     this.setData({
      //       [this.hlhListAlias + 'fixedtabTitleTop']: res.height
      //     })
      //   })
      //   .exec()
    },
    tabStatusHandle (e) {
      // console.log(e)
      // let { scrollTop, tabindex = -1 } = e,
      //   { tabList, statusBarHeight, isFixedtabTitle } = this.data.pageJson[this.hlhIndex]
      // const query = wx.createSelectorQuery()
      // query.select('.home-title').boundingClientRect()
      // query
      //   .select('.home-tabtitle')
      //   .boundingClientRect()
      //   .exec(res => {
      //     let height = statusBarHeight + res[0].height + res[1].height
      //     tabList.forEach((item, index) => {
      //       if (scrollTop >= item.top - height * 2) {
      //         tabindex = index
      //       }
      //     })
      //     this.setData({  [this.hlhListAlias + 'tabindex']: tabindex })
      //   })
    },
    // 获取tab选项对应内容的top
    getTabAnchorTop () {
      let { tabList } = this.data.pageJson[this.hlhIndex]
      wx.createSelectorQuery()
        .selectAll('.home-tabitem')
        .boundingClientRect(res => {
          res.forEach((item, index) => {
            tabList[index].top = item.top
          })
        })
        .exec()
    },

    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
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
        }
      })
    },
    gotoLogin: function () {
      let url = this.pageUrl
      common.goAuthPage(url)
    },
    backTop () {
      wx.pageScrollTo({
        scrollTop: 0,
      })
    },
    onPageScroll (e) {
      this.tabFixedHandle(e)
      this.tabStatusHandle(e)
      this.initscroll(e)
      this.computeHead(e)
    },
  })
)
