// views/user/center/center.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const centerUtil = require('/centerPageData.js')
var siteCommon = require('../../../utils/config/site.js')
const toThousands = require('../../../extra/utils.js')

const templateMaping = [
  {
    key: 101,
    value: 'userInfo',
    convert: function(res) {
      //console.log('222222'+JSON.stringify(res));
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
      //按钮宽度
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
      //2019年10月25新增样式5背景
      ;(function() {
        if (res.UserInfoStyle == 5) {
          if (res._UserInfoBgPhotoUrl) {
            res.unbg5 = 'background-image:url(' + res._UserInfoBgPhotoUrl + ')'
          } else if (res.BgColor) {
            res.unbg5 = 'background-color:' + res.BgColor
          } else {
            res.unbg5 = ''
          }
        }
      })()
      return res
    },
  },
  {
    key: 102,
    value: 'userCard',
    convert: function(res) {
      return res
    },
  },
  {
    key: 103,
    value: 'userCardPlus',
    convert: function(res) {
      return res
    },
  },
  {
    key: 14,
    value: 'emplty',
    convert: function(res) {
      return res
    },
  },
  {
    key: 2,
    value: 'ucMenu',
    convert: function(res) {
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
    key: 12,
    value: 'Article',
    convert: function(data) {
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${
        data.BgColor
      } !important;">${common.formatRichText(data.Content)}</div>`
      return data
    },
  },
]

Page(
  master.build({
    data: {
      isFirstIn: true, //是否首次进入个人中心页面
      isLogin: false,
      globalSetting: {},
      pageJson: [],
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: '刷新', //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      ref: true, //是否可以刷新会员卡信息
      refreshCardNoteType: true, //
      cardNo: '',
      isOpenCheckIn: false,
      setTimeInterval: '',
      //currentBrightness: 0, //当前屏幕亮度,
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      userInfo: {
        NickName: '',
        UserPhoto: '',
        PrivilegeUrl:
          getApp().globalData.mallId == 10209 || getApp().globalData.mallId == 10208
            ? 'https://mp.weixin.qq.com/s/b5HdLiJW97zCPVa1hfNZng'
            : getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Privilege',
        UserInfoUrl: getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Info',
        RegisterUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/Register',
        FeedbackUrl: getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/Feedback/List',
      },
      cardimglist: [
        'HL_Center_HengKe_Image',
        'HL_Center_VIP1_Image',
        'HL_Center_VIP2_Image',
        'HL_Center_VIP3_Image',
        'HL_Center_VIP4_Image',
        'HL_Center_VIP5_Image',
      ],
      memberInfo: {
        NoteWord: '',
        // getApp().globalData.mallId == 11053 ||
        //   getApp().globalData.mallId == 11092 ||
        //   getApp().globalData.mallId == 10209 ||
        //   getApp().globalData.mallId == 10208 ||
        //   getApp().globalData.mallId == 10211 ||
        //   getApp().globalData.mallId == 10210 ||
        //   getApp().globalData.mallId == 10131 ||
        //   getApp().globalData.mallId == 10132 ||
        //   getApp().globalData.mallId == 10243 ||
        //   getApp().globalData.mallId == 10202 ||
        //   getApp().globalData.mallId == 10207 ||
        //   getApp().globalData.mallId == 10206 ||
        //   getApp().globalData.mallId == 10086 ||
        //   getApp().globalData.mallId == 10087 ||
        //   getApp().globalData.mallId == 10204 ||
        //   getApp().globalData.mallId == 10205 ||
        //   getApp().globalData.mallId == 10127 ||
        //   getApp().globalData.mallId == 10126
        //   ? ''
        //   : '如单日消费满人民币20,000元或以上, 请亲临指定礼宾服务台，由专人为你登记',
        MemberNone: 0, //潜客卡样  //  标准会员卡样
        Addmember: true,
        WeChartImg: '',
        CardPhoto: '',
        BarCodeUrl: '', //会员卡条形码
        QrCodeUrl: '', //会员卡二维码
        CardNo: '', //卡号
        CardTitle: '', //卡标题
        CardBonus: '', //卡积分
        CardBonusIsShow: true,
        ValidityPeriod: '', //卡 有效期
        CSTelNo: '', //客服
        PreMemberStatus: 0, //准会员审核状态
        CardNoteTypeText: '', //提示语
        SyncState: 1, //卡异常状态
        RefreshMembernone: false,
        showWxImg: false,
      },
      ArticleList: [], // 文章按钮
      FocusPhotos: [], //滚屏广告
      MenuInfo: null, //菜单列表配置
    },
    //获取恒隆线下会员信息
    getMemberProfile: function() {
      let self = this
      var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)

      if (common.isNullOrEmpty(cookieMobile)) {
        self.gotoLogin()
        return false
      }

      let postData = {
        MallID: getApp().globalData.mallId,
        CheckMemberKey: cookieMobile,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetMemberProfileV3', postData, {
        successCallback: function(res) {
          if (res.d != null && res.d.MemberProfile != null) {
            let mallid = getApp().globalData.mallId
            if (
              mallid == 10126 ||
              mallid == 10127 ||
              mallid == 10232 ||
              mallid == 10008 ||
              mallid == 10208 ||
              mallid == 10209 ||
              mallid == 10086 ||
              mallid == 10132 ||
              mallid == 10243 ||
              mallid == 10205 ||
              mallid == 10207 ||
              mallid == 10211 ||
              mallid == 11053 ||
              mallid == 10131 ||
              mallid == 10087 ||
              mallid == 11092 ||
              mallid == 10206 ||
              mallid == 10210 ||
              mallid == 10202 ||
              mallid == 10204 ||
              mallid == 11407 ||
              mallid == 11408
            ) {
              if (res.d.MemberProfile && res.d.MemberProfile.TierCode == '000000000') {
                //线下有数据，访客卡，去开卡
                common.goRoutePage(
                  getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(self.pageUrl),
                  'reLaunch',
                )
                return
              }
              if (res.d && res.d.MemberProfile && (res.d.mallcard == null || res.d.mallcard.ID == 0)) {
                //线下有会员信息，MallCoo没有会员信息，去绑卡
                common.goRoutePage(
                  getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/changecard?redirectUrl=' + encodeURIComponent(self.pageUrl),
                  'reLaunch',
                )
                return
              }
            }

            var profile = res.d.MemberProfile
            var hlUserInfo = self.data.memberInfo
            hlUserInfo.showCreate = true
            if (res.d.MemberCardList != null && res.d.MemberCardList.length > 0) {
              for (var i in res.d.MemberCardList) {
                var model = res.d.MemberCardList[i]
                if (model.Code == profile.TierCode) {
                  //当前卡等级
                  self.getWeChartQRCodes(i)
                  if (!common.isNullOrEmpty(model.Photo)) {
                    hlUserInfo.CardPhoto = common.formatImgUrl(model.Photo, 686, 424, 1, 100, '_raw')
                  }
                  self.getFocusPhotos(self.data.cardimglist[i])
                }
              }
            }

            switch (res.d.MemberType) {
              case 1: //会员
                hlUserInfo.MemberNone = 2
                break
              case 2: //准会员
                hlUserInfo.MemberNone = 1
                break
              case 3: //潜客
                hlUserInfo.MemberNone = 1
                break
              default:
                break
            }

            //使用二维码,生成二维码图片地址
            if (profile.DigitalCardNumber != null) {
              let codeNum = profile.DigitalCardNumber
              if (!common.isNullOrEmpty(codeNum)) {
                hlUserInfo.BarCodeUrl =
                  getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + codeNum + '&w=710&h=140'
                hlUserInfo.QrCodeUrl =
                  getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + codeNum + '&w=440&h=440'
                let cardnoArr = codeNum.split('')
                hlUserInfo.CardNo = self.splitCardNumber(cardnoArr)
                hlUserInfo.CardTitle = profile.TierName
                if (profile.TierCode == 100000000 && common.isNullOrEmpty(profile.LastConsume)) {
                  hlUserInfo.CardTitle = '水晶准会员'
                }
              }
            }
            if (common.isNullOrEmpty(profile.AvailablePoints)) {
              hlUserInfo.CardBonusIsShow = false
            } else {
              hlUserInfo.CardBonus = toThousands.toThousands(profile.AvailablePoints)
            }

            if (!common.isNullOrEmpty(profile.ValidityPeriod)) {
              var str = profile.ValidityPeriod
              var reg = /(\d{4})\-(\d{2})\-(\d{2})/
              var date = str.replace(reg, '$3/$2/$1')
              hlUserInfo.ValidityPeriod = '有效期：' + date
            }

            //客服
            if (!common.isNullOrEmpty(profile.CSTelNo)) {
              hlUserInfo.CSTelNo = profile.CSTelNo
            }
            hlUserInfo.NoteWord = ''
            // getApp().globalData.mallId == 11053 ||
            //   getApp().globalData.mallId == 11092 ||
            //   getApp().globalData.mallId == 10209 ||
            //   getApp().globalData.mallId == 10208 ||
            //   getApp().globalData.mallId == 10211 ||
            //   getApp().globalData.mallId == 10210 ||
            //   getApp().globalData.mallId == 10131 ||
            //   getApp().globalData.mallId == 10132 ||
            //   getApp().globalData.mallId == 10243 ||
            //   getApp().globalData.mallId == 10202 ||
            //   getApp().globalData.mallId == 10207 ||
            //   getApp().globalData.mallId == 10206 ||
            //   getApp().globalData.mallId == 10086 ||
            //   getApp().globalData.mallId == 10087 ||
            //   getApp().globalData.mallId == 10204 ||
            //   getApp().globalData.mallId == 10205 ||
            //   getApp().globalData.mallId == 10127 ||
            //   getApp().globalData.mallId == 10126
            //   ? ''
            //   : '如单日消费满人民币20,000元或以上, 请亲临指定礼宾服务台，由专人为你登记'
            // profile.PreMemberStatus = 100000002
            if (profile.PreMemberStatus == 100000000) {
              hlUserInfo.Addmember = false
              hlUserInfo.RefreshMembernone = true
              hlUserInfo.CardNoteTypeText = '会籍审批中'
            } else if (profile.PreMemberStatus == 100000001) {
              hlUserInfo.Addmember = false
              hlUserInfo.RefreshMembernone = true
              hlUserInfo.CardNoteTypeText = '系统现正繁忙，请稍后再试'
            } else if (profile.PreMemberStatus == 100000002) {
              hlUserInfo.NoteWord = '审批未通过，请重新提交'
            }
            hlUserInfo.showWxImg = false

            // hlUserInfo.CardNoteTypeText="正在开卡中,请稍候...";
            // hlUserInfo.MemberNone=1;
            // hlUserInfo.showCreate=false;

            self.setData({
              memberInfo: hlUserInfo,
            })
          }
        },
        errorCallback: function(err) {
          if (err.m == 320) {
            self.gotoLogin()
            return false
          }
          var hlUser = self.data.memberInfo

          hlUser.MemberNone = 1
          hlUser.CardNoteTypeText = '系统现正繁忙，请稍后再试'
          hlUser.RefreshMembernone = true
          hlUser.Addmember = false
          hlUser.showCreate = true

          if (err.m == 10050001) {
            hlUser.Addmember = true
            hlUser.RefreshMembernone = false
            hlUser.CardNoteTypeText = ''
            var mallid = getApp().globalData.mallId
            if (
              mallid == 10126 ||
              mallid == 10127 ||
              mallid == 10232 ||
              mallid == 10008 ||
              mallid == 10208 ||
              mallid == 10209 ||
              mallid == 10086 ||
              mallid == 10132 ||
              mallid == 10243 ||
              mallid == 10205 ||
              mallid == 10207 ||
              mallid == 10211 ||
              mallid == 11053 ||
              mallid == 10131 ||
              mallid == 10087 ||
              mallid == 11092 ||
              mallid == 10206 ||
              mallid == 10210 ||
              mallid == 10202 ||
              mallid == 10204 ||
              mallid == 11407 ||
              mallid == 11408
            ) {
              // 未查到相关数据 //处理 猫酷卡异常
              if (err.d.mallcard != null) {
                hlUser.SyncState = err.d.mallcard.SyncState
                if (!common.isNullOrEmpty(err.d.mallcard.SyncMsg)) {
                  //处理报错信息，取值message后面的值
                  var codeMessage = err.d.mallcard.SyncMsg.split(',')
                  if (codeMessage.length >= 2) {
                    var codeText = codeMessage[0]
                    if (!common.isNullOrEmpty(codeText)) {
                      var codeList = codeText.split('code:')
                      if (codeList.length >= 2) {
                        hlUser.SyncMsgCode = codeList[1]
                      }
                      if (hlUser.SyncState == 1 && hlUser.SyncMsgCode == 0) {
                        hlUser.SyncState = 3
                      }
                    }
                    var messageText = codeMessage[1]
                    if (!common.isNullOrEmpty(codeText)) {
                      var messageList = messageText.split('message:')
                      if (messageList.length >= 2) {
                        hlUser.SyncMsg = messageList[1]
                      }
                    }
                  }
                }
              }
            }
          }

          self.setData({
            memberInfo: hlUser,
          })
        },
      })
    },
    //分割卡号
    splitCardNumber: function(cardnoArr) {
      var cardnoformat = ''
      for (var i = 0; i < cardnoArr.length; i++) {
        if ((i + 1) % 4 != 0) {
          if (cardnoArr.length > i) {
            cardnoformat += cardnoArr[i]
          }
        } else {
          if (cardnoArr.length > i) {
            cardnoformat += cardnoArr[i] + ' '
          }
        }
      }
      return cardnoformat
    },

    //获取微信客服图片
    getWeChartQRCodes: function(index) {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Code: 'HL_WeChart_QRCode',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetIconList', postData, {
        successCallback: function(res) {
          var code = parseInt(index)
          if (res.d.length > 0 && res.d.length > code) {
            var imgurl = common.formatImgUrl(res.d[code].Icon, 300, 300, 1, 100, '_raw')
            var hlUserInfo = self.data.memberInfo
            console.log(hlUserInfo)
            hlUserInfo.WeChartImg = imgurl
            self.setData({
              memberInfo: hlUserInfo,
            })
          }
        },
      })
    },
    //获取恒隆配置
    getMallExtentionConfig: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'HLMemberWelfare',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          var ConfigValue = res.d.ConfigValue
          if (ConfigValue != null) {
            var typeList = JSON.parse(ConfigValue)
            self.getArticleList(typeList)
          }
        },
        errorCallback: function(err) {},
      })
    },
    //获取恒隆会员权益配置
    getMallPrivilegeUrl: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'HL_PrivilegeUrl',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          var ConfigValue = res.d.ConfigValue
          if (ConfigValue != null) {
            var typeList = JSON.parse(ConfigValue)
            self.setData({
              ['userInfo.PrivilegeUrl']: typeList.XCXUrl,
            })
          }
        },
        errorCallback: function(err) {},
      })
    },

    getArticleList: function(index) {
      var self = this
      var pid = index[0]
      var scid = index[1]

      var postData = {
        MallID: getApp().globalData.mallId,
        CID: pid,
        SCID: scid,
        PS: 3,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/content/Article/GetList', postData, {
        successCallback: function(res) {
          var count = res.d.l.length
          if (count > 0) {
            var iconList = []
            for (var item in res.d.l) {
              var icon = res.d.l[item]
              var img = icon.ps
              if (common.isNullOrEmpty(img)) {
                img = icon.p
              }
              var iconImageUrl = common.formatImgUrl(img, 80, 80, 1, 100, '_raw')
              var iconTitle = icon.t
              var iconUrl = icon.olu
              var iconModel = {
                imgUrl: iconImageUrl,
                title: iconTitle,
                url: iconUrl,
              }
              iconList.push(iconModel)
            }
            self.setData({
              ArticleList: iconList,
            })
          }
        },
      })
    },
    getFocusPhotos: function(focusCode) {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Code: focusCode,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/YDYun/GetFocusPhotos', postData, {
        successCallback: function(res) {
          if (res.d.length > 0) {
            var focusList = []
            for (var item in res.d) {
              var focus = res.d[item]
              var focusImageUrl = common.formatImgUrl(focus.Photo, 375 * 2, 180 * 2, 1, 100, '_raw')
              var focusUrl = focus.Url
              var focusModel = {
                imgUrl: focusImageUrl,
                url: focusUrl,
              }
              focusList.push(focusModel)
            }
            self.setData({
              FocusPhotos: focusList,
            })
          }
        },
      })
    },
    changeCodeStatus() {
      console.log(this.data.userInfo.codeHide)
      this.setData({
        ['userInfo.codeHide']: !this.data.userInfo.codeHide,
      })
    },
    //展示微信客服
    showWXImage: function() {
      console.log('img')
      console.log(this.data.memberInfo.showWxImg)
      this.setData({
        ['memberInfo.showWxImg']: !this.data.memberInfo.showWxImg,
      })
    },
    //打电话
    callPhone: function(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.tel,
      })
    },
    // 去登陆
    gotoLogin: function() {
      let url = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center'
      common.goAuthPage(url)
    },

    gotoUserInfo: function() {
      let isLogin = this.data.isLogin
      let userinfoUrl = this.data.urlJson.userinfoUrl
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },

    //关闭二维码，条形码
    codeClose: function() {
      let codeJson = this.data.codeJson
      codeJson.codeHide = true
      this.setData({
        codeJson: codeJson,
      })
    },

    //用户和会员卡信息
    getUserAndMallCard: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
        successCallback: function(res) {
          if (res.d !== null) {
            var nick = res.d.NickName
            if (common.isNullOrEmpty(nick)) {
              nick = ''
            }
            let userInfo = res.d
            let hluser = { ...self.data.userInfo, ...res.d }
            hluser.NickName = nick
            if (!common.isNullOrEmpty(res.d.Avatar)) {
              hluser.UserPhoto = common.formatImgUrl(res.d.Avatar, 130, 130, 1, 100, '_raw')
            } else {
              hluser.UserPhoto = getApp().globalData.defaultImgUrl
            }
            if (!common.isNullOrEmpty(hluser.QrCode)) {
              var qrCodeUrl = self.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + userInfo.QrCode + '&w=440&h=440'
              var barCodeUrl = self.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + userInfo.BarCode + '&w=710&h=140'
            }
            hluser.qrCodeUrl = qrCodeUrl
            hluser.barCodeUrl = barCodeUrl
            hluser.codeHide = false
            console.log(hluser)
            self.setData({
              userInfo: hluser,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //开卡
    createMallcard: function() {
      var self = this
      var mobile = common.getCookie(siteCommon.Cookie_Mobile)
      var wxOpenID = common.getCookie(siteCommon.Cookie_WxOpenIDName) || ''
      var postData = {
        MallID: getApp().globalData.mallId,
        CheckMemberKey: mobile,
        OpenID: wxOpenID,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/HLCreateMallcard', postData, {
        successCallback: function(res) {
          // parent.location.reload();
        },
        errorCallback: function(res) {
          // if (res.m == 320) { parent.gotoPage($login_url); return false; }
          // if (res.m == 307) {
          //     parent.location.reload();
          // }
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      let self = this
      let isLogin = common.isLogin()

      var pUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Privilege'
      if (getApp().globalData.mallId == 10209 || getApp().globalData.mallId == 10208) {
        pUrl = 'https://mp.weixin.qq.com/s/b5HdLiJW97zCPVa1hfNZng'
      } else if (getApp().globalData.mallId == 10210 || getApp().globalData.mallId == 10211) {
        pUrl = 'https://mp.weixin.qq.com/s/61rv-R53yGm8UDjl6Et7Sg'
      } else if (getApp().globalData.mallId == 10243 || getApp().globalData.mallId == 10202) {
        pUrl = 'https://mp.weixin.qq.com/s/387j-2BXnmjKe1SEzlR3rA'
      } else if (getApp().globalData.mallId == 10132 || getApp().globalData.mallId == 10131) {
        pUrl = 'https://mp.weixin.qq.com/s/a45541cDgngw2iuMBorj4A'
      } else if (getApp().globalData.mallId == 11053 || getApp().globalData.mallId == 11092) {
        pUrl = 'https://mp.weixin.qq.com/s/s6EbE_RuilmhnRHNWCFJRg'
        pUrl = 'https://mp.weixin.qq.com/s/JpFWdX3VVCIiR3wsUL6Fdw'
      } else if (getApp().globalData.mallId == 10207 || getApp().globalData.mallId == 10206) {
        pUrl = 'https://mp.weixin.qq.com/s/fQ09YFTlI2fsa8O-amHZyw'
      } else if (getApp().globalData.mallId == 10086 || getApp().globalData.mallId == 10087) {
        pUrl = 'https://mp.weixin.qq.com/s/G3Jb_j783-_7w87APMWRPw'
      } else if (getApp().globalData.mallId == 10204 || getApp().globalData.mallId == 10205) {
        pUrl = 'https://mp.weixin.qq.com/s/jWJNBInmzxibLwufM9QeUQ'
      } else if (getApp().globalData.mallId == 10127 || getApp().globalData.mallId == 10126) {
        // pUrl='https://mp.weixin.qq.com/s/jWJNBInmzxibLwufM9QeUQ'
      }

      self.setData({
        isLogin: isLogin,
        ['userInfo.PrivilegeUrl']: pUrl,
      })

      self.initUrl()
      self.getMallPrivilegeUrl()
      self.getHLCenterMenuList()
      if (isLogin) {
        self.getMemberProfile()
        self.getMallExtentionConfig()
        self.getUserAndMallCard()
      } else {
        self.gotoLogin()
      }
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (this.data.isFirstIn) {
        return
      }
      let isLogin = common.isLogin()
      self.setData({
        isLogin: isLogin,
      })
      if (isLogin) {
        this.getMemberProfile()
        this.getMallExtentionConfig()
        this.getUserAndMallCard()
      } else {
        self.gotoLogin()
      }
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      console.log('onHide')
    },
    refreshCardNoteType: function() {
      let self = this
      let ref = this.data.refreshCardNoteType
      if (ref) {
        this.setData({
          refreshCardNoteType: false,
        })
        this.getMemberProfile()
        if (self.data.memberInfo.SyncState == 0) {
          self.createMallcard()
        }
      } else {
        wx.showModal({
          content: '请稍后再试',
        })
      }
      setTimeout(function() {
        self.setData({
          refreshCardNoteType: true,
        })
      }, 10000)
    },
    openCard: function() {
      let app = getApp()
      common.goRoutePage(
        app.globalData.domain + 'a/user/' + app.globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(app.globalData.homePageUrl),
        'reLaunch',
      )
    },
    //刷新会员卡
    refresh: function() {
      var intervalStarted = this.data.intervalStarted
      if (intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      // this.getUserAndMallCard()
      this.getMemberProfile()

      var time = 30
      var self = this
      var setTimeInterval = setInterval(function() {
        self.setData({
          countdown: time + 's',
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

    //跳转链接
    initUrl: function() {
      var redirect = this.domain + 'a/user/' + getApp().globalData.mallId + '/center'
      var obcUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
      var openCardUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/register?redirectUrl=' + encodeURIComponent(redirect) //注册即开卡
      var ccUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/changecard?_type=changecard&redirectUrl=' + encodeURIComponent(redirect)
      var loginUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(redirect)
      var pointListUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
      var userRightUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Privilege'
      var checkInUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Checkin/Detail'
      var raidersUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Right/Raiders'
      var notOpenCheckTipUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Checkin/NotOpenCheckTip'
      let favourlistUrl = this.domain + 'a/home/' + getApp().globalData.mallId + '/Shop/FavouriteList' //跳转链接
      let noticelistUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Notice/List' //跳转链接
      let userinfoUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/Info' //跳转链接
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
      }
      this.setData({
        urlJson: urlJson,
      })
    },

    //刷新会员卡信息
    refreshMember: function() {
      let self = this
      let ref = this.data.ref
      if (ref) {
        this.setData({
          ref: false,
        })
        // this.getUserAndMallCard()
        this.getMemberProfile()
      } else {
        wx.showModal({
          content: '请稍后再试',
        })
      }
      setTimeout(function() {
        self.setData({
          ref: true,
        })
      }, 10000)
    },
    //获取恒隆个人中心菜单列表配置
    getHLCenterMenuList: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'HL_Center_MenuList',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          var ConfigValue = res.d.ConfigValue
          if (ConfigValue != null) {
            var menuList = JSON.parse(ConfigValue)
            self.setData({
              MenuInfo: menuList,
            })
          }
        },
        errorCallback: function(err) {},
      })
    },
    goBackHome: function() {
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
  }),
)
