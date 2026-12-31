// views/user/center/center.js
import getDataByTemplate from "../../../extra/extraUtils/getDataByTemplate2"
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const centerUtil = require('/centerPageData.js')
const {moduleName} = require('../../../extra/const')
const templateMaping = [
  {
    key: 101,
    value: 'userInfo',
    convert: function (res) {
      //console.log('222222'+JSON.stringify(res));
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
      //设置和会员卡图标处理
      res.CardIcon = res.CardIcon && 'https://i1.mallcoo.cn/' + res.CardIcon.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      res.SetUpIcon = res.SetUpIcon && 'https://i1.mallcoo.cn/' + res.SetUpIcon.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
      console.log(res)
      //判断是否有积分这个选项
      res.refreshStatus = false
      res.ButtonList.map(item => {
        if (item.ButtonType == 4 && item.Display) {
          res.refreshStatus = true
        }
      })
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
      ; (function () {
        if (res.UserInfoStyle == 5) {
          if (res._UserInfoBgPhotoUrl) {
            res.unbg5 = 'background-image:url(' + res._UserInfoBgPhotoUrl + ')'
          } else if (res.BgColor) {
            res.unbg5 = 'background-color:' + res.BgColor
          } else {
            res.unbg5 = ''
          }
          //处理付费会员信息
          if (res.IsSeniorMember) {
            if (res.SeniorMember.BgPhoto) {
              res.SeniorMember.bgStyle = 'background-image:url(' + common.formatImgUrl(res.SeniorMember.BgPhoto) + ')'
            } else if (res.SeniorMember.BgColor) {
              res.SeniorMember.bgStyle = 'background-color:' + res.SeniorMember.BgColor
            }
            //处理图片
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
                  item2.Value = item2.Value.replace(/px/g, '') * 2 + 'rpx'
                }
              })
              item.SubAttributes.map(item2 => {
                if (item2.Name == 'font-size') {
                  item2.Value = item2.Value.replace(/px/g, '') * 2 + 'rpx'
                }
              })
            })
            //读取图片的尺寸
            function getSize(str) {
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
            //组装属性
            function getAttr(arr) {
              var obj = ''
              arr.map(res => {
                obj += res.Name + ':' + res.Value + ';'
              })
              return obj
            }
            //处理文字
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
    convert: function (data) {
      data.Content = `<div style="margin-top:${data.MarginTop}px;padding-left:${data.MarginLeft}px;padding-right:${data.MarginRight}px; background-color:${data.BgColor
        } !important;">${common.formatRichText(data.Content)}</div>`
      return data
    },
  },
  {
    key: 'BFC-小程序-个人中心头部定制',
    value: 'centerTop',
    convert: function (data) {
      data.jifen = getApp().globalData.jifen
      return data
    },
  },
  {
    key: 'BFC-小程序-个人中心付费会员',
    value: 'centerPayvip',
    convert: function (data) {
      data.buttonTextEnum = {
        1: '立即解锁',
        2: '权益详情',
        3: '立即激活',
        4: '立即查看',
      }
      return data
    },
  },
  {
    key: 'BFC-小程序-个人中心-复星员工福利入口',
    value: 'fuxing',
    convert: function (data) {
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
      scrollHeight: getApp().globalData.windowHeight,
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
      cardNo: '',
      isOpenCheckIn: false,
      setTimeInterval: '',
      //currentBrightness: 0, //当前屏幕亮度,
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      condition: null, //升级规则
      iscanvas: false, //显示canvas
      isload: true, //loading
      iscat: false, //显示联系弹框
      IsCallPhone: false,
      UserCardLevel: 0, //卡等级
      IsBlackCardTag: false, //是否有黑卡标签
      isPetTag: false,
      saveContition: {},
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 503,
          template: null,
        },
      ],
      ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
          url: `${domain}a/user/${mallId}/Notice/List`,
      }
    }()),
    },
    canvasT(e) {
      let that = this
      let dataset = e.currentTarget.dataset
      let imgUrl = dataset.url
      //判断用户是否授权"保存到相册"
      wx.getSetting({
        success(res) {
          //没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail() {
                //用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success() {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success() {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            //用户已授权，保存到相册
            that.saveFile(imgUrl)
          }
        },
      })
      //that.saveFile()
    },

    //保存文件
    saveFile(src) {
      let that = this
      wx.getImageInfo({
        src: src,
        fail(err) {
          console.log(err)
        },
        success(res) {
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
                wx.openSetting({
                  success(settingdata) {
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
            complete(res) {
              console.log(res)
            },
          })
        },
      })
    },

    //获取未读消息数、关注品牌数、签到次数
    getNoticeFavoriteAndCheckinCount: function () {
      let self = this
      common.invokeAPI(
        self.domain + 'api/user/user/GetNoticeFavoriteAndCheckinCount',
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
            //self.showError(res);
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        },
      )
    },

    //新人礼包
    getUserGiftPackage: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        GiftPackageType: 1,
      }
      common.invokeAPI(self.domain + 'api/user/user/GetUserGiftPackage', postData, {
        successCallback: function (res) {
          if (res.d != null) {
            let giftList = res.d
            for (var item in giftList) {
              if (!giftList[item].IsGet) {
                let url =
                  self.domain +
                  'a/hui/' +
                  getApp().globalData.mallId +
                  '/promotion/detail?id=' +
                  giftList[item].GiftPackageRefID +
                  '&giftPackageID=' +
                  giftList[item].GiftPackageID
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
              //console.log(JSON.stringify(self.data.pageJson))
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

    //完善个人资料 礼包
    getUserGiftPackageForMemerInfo: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        GiftPackageType: 2,
      }
      common.invokeAPI(self.domain + 'api/user/user/GetUserGiftPackage', postData, {
        successCallback: function (res) {
          if (res.d != null) {
            let giftMemerberList = res.d
            for (var item in giftMemerberList) {
              if (!giftMemerberList[item].IsGet) {
                let url =
                  self.domain +
                  'a/hui/' +
                  getApp().globalData.mallId +
                  '/promotion/detail?id=' +
                  giftMemerberList[item].GiftPackageRefID +
                  '&giftPackageID=' +
                  giftMemerberList[item].GiftPackageID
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
              //console.log(JSON.stringify(self.data.pageJson))
            }
          }
        },
        errorCallback: function (res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //关闭礼包
    giftDel: function () {
      this.setData({
        giftHide: true,
      })
    },

    //关闭完善个人资料礼包
    giftMemerberDel: function () {
      this.setData({
        giftMemerberHide: true,
      })
    },

    //我的券包，展示可用券数
    getMyCouponCount: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      common.invokeAPI(self.domain + 'api/user/Coupon/GetMyCouponCount', postData, {
        successCallback: function (res) {
          let couponCount = res.d
          if (couponCount != null && couponCount > 0) {
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && (pageJson[item].PageAsse == 2 || pageJson[item].Name == 'BFC-小程序-个人中心头部定制')) {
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
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //付费会员
    getMemberPlus: function (index) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'a/vip/API/MemberPlus/Get', postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let currentDate = common.dateFormat(new Date(), 'yyyy-MM-dd')
            let icon = data.Icon
            let isHaveIcon = true
            let url = data.DescUrl
            let rightUrl = self.domain + 'a/vip/' + getApp().globalData.mallId
            let rightConfirmUrl = self.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm'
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
                        //付费会员首页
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
                        //付费会员首页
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
                            //付费会员首页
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
                            //付费会员首页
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

    //展示二维码、条形码
    getMallCard: function () {
      //debugger
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      this.setData({
        iscanvas: true,
      })
      // wx.setScreenBrightness({
      //   value: 1,
      // })
      common.invokeAPI(self.domain + 'api/user/MallCard/Get', postData, {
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
              barCodeUrl = self.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + barCode + '&w=710&h=140'
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = self.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + qrCode + '&w=440&h=440'
            }
            let codeJson = self.data.codeJson
            codeJson.barCodeUrl = barCodeUrl
            codeJson.qrCodeUrl = qrCodeUrl
            codeJson.codeHide = false

            self.setData({
              codeJson: codeJson,
            })
          }
        },
        errorCallback: function (res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    gotoLogin: function () {
      let url = this.pageUrl
      console.log(url)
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

    //关闭二维码，条形码
    codeClose: function () {
      let codeJson = this.data.codeJson
      //let currentBrightness = this.data.currentBrightness;
      //console.log("currentBrightness = " + currentBrightness)
      //wx.setScreenBrightness({
      // value: currentBrightness
      //})
      codeJson.codeHide = true
      this.setData({
        codeJson: codeJson,
        iscanvas: false,
      })
    },

    showError: function (res) {
      wx.showModal({
        content: res.e,
        showCancel: false,
      })
    },
    //用户和会员卡信息
    getUserAndMallCard: function (isRefresh) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/user/user/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let info = res.d
            //2019-10-25新增样式5积分转换
            info.Bonus2 = (function () {
              if (info.Bonus > 9999) {
                return info.Bonus > 1000000 ? '100w+' : parseInt((info.Bonus / 10000) * 10) / 10 + 'w'
              } else if (info.Bonus < 9999) {
                return parseInt(info.Bonus)
              }
              return info.Bonus
            })()
            info.TotalConsume2 = (function () {
              if (info.TotalConsume > 9999) {
                return info.TotalConsume > 1000000 ? '100w+' : parseInt((info.TotalConsume / 10000) * 10) / 10 + 'w'
              } else if (info.TotalConsume < 9999) {
                return parseInt(info.TotalConsume)
              }
              return info.TotalConsume
            })()
            let sex = ''
            if (info.Gender == 1) {
              sex = '男士'
            } else if (info.Gender == 2) {
              sex = '女士'
            }
            let userinfoUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/Info' //跳转链接
            let noticelistUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/Notice/List' //跳转链接
            let favourlistUrl = self.domain + 'a/home/' + getApp().globalData.mallId + '/Shop/FavouriteList?' //跳转链接
            let syncErrCode = info.SyncErrCode
            let isNotFillFieldForReCreateMallCard = info.IsNotFillFieldForReCreateMallCard
            let avatar = self.data.userAvatarUrl ? self.data.userAvatarUrl : info.Avatar
            info.Sex = sex
            if (!common.isNullOrEmpty(avatar) && self.data.isLogin) {
              info.Avatar = 'background-image:url(' + common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')
                ; +')'
              info.AvatarUrl = common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')
              info.mAvatar = info.Avatar
            } else {
              info.Avatar = 'background-image:url(' + getApp().globalData.defaultImgUrl + ')'
              info.AvatarUrl = getApp().globalData.defaultImgUrl
              info.mAvatar = info.Avatar
            }
            info.NickName = self.data.userNickName ? self.data.userNickName : info.NickName
            info.BFCMobile = self.formatMobile(info.Mobile)
            info.userinfoUrl = userinfoUrl
            info.noticelistUrl = noticelistUrl
            info.favourlistUrl = favourlistUrl
            self.setData({
              syncErrCode: syncErrCode,
              isNotFillFieldForReCreateMallCard: isNotFillFieldForReCreateMallCard,
            })
            if (info.SyncState == 2) {
              //会员卡图片
              let imgUserCard = info.CardPhoto
              if (!common.isNullOrEmpty(imgUserCard)) {
                imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw')
              } else {
                imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 710, 420, 0, 100, '_raw')
              }
              info.CardPhoto = imgUserCard
              //会员卡号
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
                    cardnoformat += cardnoArr[i] + ' '
                  }
                }
              }
              info.CardNo = cardnoformat
              let codeJson = self.data.codeJson
              codeJson.cardNo = cardnoformat
              codeJson.cardTitle = info.CardTitle
              var redirect = self.domain + 'a/user/' + getApp().globalData.mallId + '/center'
              self.setData({
                codeJson: codeJson,
                cardNo: cardNo,
                'urlJson.ccUrl':
                  self.domain +
                  'a/user/' +
                  getApp().globalData.mallId +
                  '/changecard?_type=changecard&cardNo=' +
                  cardNo +
                  '&redirectUrl=' +
                  encodeURIComponent(redirect),
              })
            }
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (
                  pageJson[item] &&
                  (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102 || pageJson[item].Name == 'BFC-小程序-个人中心头部定制')
                ) {
                  if (pageJson[item].PageAsse == 101 || pageJson[item].Name == 'BFC-小程序-个人中心头部定制') {
                    let userInfoStyle = pageJson[item].UserInfoStyle
                    if (userInfoStyle == 2 && !common.isNullOrEmpty(avatar) && self.data.isLogin) {
                      info.Avatar = 'background-image:url(' + common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')
                        ; +')'
                      info.AvatarUrl = common.formatImgUrl(avatar, 164, 164, 1, 100, '_raw')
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
                    // info.CardLevel = pageJson[item].UserInfo.CardLevel;
                    // info.TelNum = pageJson[item].UserInfo.TelNum;
                    // self.getMallCardUpCondition()//刷新增加刷新升级进度 2020。6。28
                  }
                  pageJson[item].UserInfo = info
                    //黑卡时
                    // if (info.CardLevel==4){
                    //   self.GetUserTagByUserID()
                    // }
                    //2019年10月25新增样式5背景
                    ; (function () {
                      if (pageJson[item].UserInfoStyle == 5) {
                        if (pageJson[item].HasCardBg && pageJson[item].UserInfo.CardPhoto) {
                          //使用卡片的背景
                          pageJson[item].bg5 = 'background-image:url(' + pageJson[item].UserInfo.CardPhoto + ')'
                        } else if (pageJson[item]._UserInfoBgPhotoUrl) {
                          pageJson[item].bg5 = 'background-image:url(' + pageJson[item]._UserInfoBgPhotoUrl + ')'
                        } else if (pageJson[item].BgColor) {
                          pageJson[item].bg5 = 'background-color:' + pageJson[item].BgColor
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
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //BFC 定制接口
    getUserAndMallCardLevel: function (isRefresh) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/custom/common/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let info = res.d
            self.setData({
              UserCardLevel: info.CardLevel,
            })
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].Name == 'BFC-小程序-个人中心头部定制') {
                  if (isRefresh && pageJson[item].UserInfo) {
                    self.getMallCardUpCondition() //刷新增加刷新升级进度 2020。6。28
                  }
                  //黑卡时
                  if (info.CardLevel == pageJson[item].ComponentsCardConfig.BlackCardLevel) {
                    self.GetUserTagByUserID()
                  }
                }
              }
            }
          }
        },
        errorCallback: function (res) { },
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
      common.invokeAPI(getApp().globalData.domain + 'api/custom/BFC/GetUserTagByUserID', postData, {
        successCallback(res) {
          let pageJson = self.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].Name == 'BFC-小程序-个人中心头部定制') {
                if (!common.isNullOrEmpty(res.d.TagTitle)) {
                  var icon = common.formatImgUrl(res.d.Photo, 480, 654)
                  // pageJson[item].UserInfo.cardTitle = res.d.TagTitle
                  var Tag = {
                    tagTitle: res.d.TagTitle,
                  }
                  if (!common.isNullOrEmpty(res.d.Icon)) {
                    Tag.tagIcon = common.formatImgUrl(res.d.Icon, 60, 60)
                  }
                  Tag.tagTelNum = res.d.TelNum
                  Tag.tagTelPhoto = icon
                  pageJson[item].Tag = Tag
                }
              }
            }
            self.setData({
              IsBlackCardTag: true,
              pageJson: pageJson,
            })
          }
        },
        errorCallback(err) {
          self.setData({
            IsBlackCardTag: true,
          })
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      //this.getUserPageJson();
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
    //获取未读消息数
    getMessageCount() {
      common.invokeAPI(getApp().globalData.domain + 'api/msg2/notifyMessage/getUnReadMessageCount', { MallID: getApp().globalData.mallId }, {
        successCallback: ({ m, d }) => {
          if (m === 1) {
            this.setData({
              count: d.count,
            })
          }
        },
      })
    },
    //获取 消息按钮信息
    async getPageTemplate() {
      const res = await getDataByTemplate(moduleName, 'module1', ['Icon'])
      if (res.list.length > 0) {
        res.list.forEach(i => {
          i.Icon = i.Icon ? common.formatImgUrl(i.Icon) : ''
        })
      }
      this.setData({
        messageIconInfo: res,
        buoy: { Photo: res.list[0].Icon, Url: this.data.url },
      })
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
      this.getMessageCount()
      this.getPageTemplate()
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
            } else if (data[item].Name == 'BFC-小程序-个人中心头部定制') {
              this.getMyCouponCount()
              this.getBFCComponentsCardConfig()
              this.getDegradeData()
              // 是否存在宠物标签判断-定制接口
              this.getIsPetTag()
            } else if (data[item].Name == 'BFC-小程序-个人中心付费会员') {
              this.getMemberPlusCustom()
            }
          }
        }
      }
    },
    closecallback() {
      this.setData({
        isAddminiShow: false,
      })
    },
    addMini: function () {
      //小程序收藏指引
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
          console.log('timeDiff = ' + timeDiff)
          //未收藏小程序7天提醒一次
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

    //刷新会员卡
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

    //重新绑卡
    reOpenCard: function () {
      let syncErrCode = this.data.syncErrCode
      let isNotFillFieldForReCreateMallCard = this.data.isNotFillFieldForReCreateMallCard
      if (syncErrCode == 7) {
        //开卡超时
      } else {
        if (isNotFillFieldForReCreateMallCard) {
          //如果是绑卡，则 直接重置开卡任务，无需进开卡字段页面
        } else {
          let reOpenCardUrl = this.domain + 'a/user/' + getApp().globalData.mallId + '/reopencard?redirectUrl=' + encodeURIComponent(redirect)
          common.goRoutePage(reOpenCardUrl)
        }
      }
    },

    //重新开卡
    reCreateMallcard: function () {
      var postData = {
        MallId: getApp().globalData.mallId,
        GiftPackageType: 1,
      }
      common.invokeAPI(this.domain + 'api/user/MallCard/ReCreateMallcard', postData, {
        successCallback: function (res) {
          console.log(res)
        },
        errorCallback: function (res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    //跳转链接
    initUrl: function () {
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
      let blackRightsUrl = this.domain + 'a/custom/' + getApp().globalData.mallId + '/BFC/equilty' //跳转链接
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
        blackRightsUrl: blackRightsUrl,
      }
      this.setData({
        urlJson: urlJson,
      })
    },

    //签到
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
        //if (isOpenCheckIn) {
        wx.showModal({
          content: '未开通会员卡，是否去开通？',
          success: function (res) {
            if (res.confirm) {
              //这里是点击了确定以后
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

    //积分查询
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
              //这里是点击了确定以后
              common.goRoutePage(self.data.urlJson.obcUrl)
            } else {
            }
          },
        })
      }
    },

    //刷新会员卡信息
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
        common.invokeAPI(this.domain + 'api/user/user/GetMallCard', postData, {
          successCallback: function (res) {
            let title = res.d.CardTitle
            let bonus = res.d.Bonus
            let CardLevel = res.d.CardLevel
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (
                  pageJson[item] &&
                  (pageJson[item].PageAsse == 101 || pageJson[item].PageAsse == 102 || pageJson[item].Name == 'BFC-小程序-个人中心头部定制')
                ) {
                  pageJson[item].UserInfo.Bonus = bonus
                  pageJson[item].UserInfo.CardTitle = title
                  pageJson[item].UserInfo.CardLevel = CardLevel
                }
              }
              self.setData({
                pageJson: pageJson,
              })
            }
            self.getUserAndMallCard(true)
            self.getUserAndMallCardLevel(true)
          },
          errorCallback: function (res) {
            console.log('errorCallback = ' + JSON.stringify(res))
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

    //获取全局页面数据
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
          //console.log(JSON.stringify(globalSetting))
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
                } else if (data[item].Name == 'BFC-小程序-个人中心头部定制') {
                  self.getMyCouponCount()
                  self.getBFCComponentsCardConfig()
                  self.getDegradeData()
                  // 是否存在宠物标签判断-定制接口
                  self.getIsPetTag()
                } else if (data[item].Name == 'BFC-小程序-个人中心付费会员') {
                  self.getMemberPlusCustom()
                }
              }
            }
          }
        },
        function () { },
      )
    },

    //如果有浮动广告且广告在底部，设置页面距离底部高度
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

      common.invokeAPI(
        self.domain + 'api/custom/BFC/GetMallCardUpCondition',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            self.setData({
              isload: false,
            })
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
              self.drowCricle()
            }
          },
        },
      )
    },
    //循环循环绘制圆
    drowCricle: function () {
      var _this = this
      //循环绘制圆
      console.log('GradeConditionList', this.data.condition.GradeConditionList)
      this.data.condition.GradeConditionList.forEach((ele, index) => {
        var id = 'canvasArc' + index
        // var end = -(ele.number / ele.endNum) * 2 * Math.PI
        // 绘制的圆弧度数
        var degrees = ele.ProgressRate
        var end = -((2 * Math.PI) / 360) * degrees
        setTimeout(function () {
          _this.drawProgressbg(id, end)
        }, 100)
      })
    },

    drawProgressbg: function (id, end) {
      console.log('id', id)
      // 页面渲染完成
      var cxt_arc = wx.createCanvasContext(id) //创建并返回绘图上下文context对象。
      var w, h
      wx.createSelectorQuery()
        .select('.cir')
        .boundingClientRect(function (rect) {
          w = rect.width / 2
          h = rect.height / 2

          //背景圆弧
          cxt_arc.setLineWidth(6)
          cxt_arc.setStrokeStyle('#EFEBE8')
          cxt_arc.setLineCap('round')
          cxt_arc.beginPath() //开始一个新的路径
          // 参数分别：圆心的x坐标；圆心的y坐标；圆半径；起始弧度，单位弧度（在6点钟方向）；终止弧度；弧度的方向是否是逆时针
          cxt_arc.arc(w, h, w - 6, 0, 2 * Math.PI, true) //设置一个原点(w,h)，半径为100的圆的路径到当前路径
          cxt_arc.stroke() //对当前路径进行描边

          //进度圆弧 0和 180度特殊处理
          if (end != '0') {
            var grd = cxt_arc.createLinearGradient(w, 2 * h, w * Math.cos(end) + w, w * Math.sin(end) + w)
            if (end == -Math.PI) {
              grd = cxt_arc.createLinearGradient(w, 2 * h, w, 0)
            }

            grd.addColorStop(0, '#CCA773')
            grd.addColorStop(1, '#CCA773')

            cxt_arc.setLineWidth(6)
            cxt_arc.setStrokeStyle(grd)
            cxt_arc.setLineCap('round')
            cxt_arc.beginPath() //开始一个新的路径
            cxt_arc.arc(w, h, w - 6, (Math.PI * 1) / 2, end + (Math.PI * 1) / 2, true)
            cxt_arc.stroke() //对当前路径进行描边
          }

          cxt_arc.draw()
        })
        .exec()
    },

    //打开联系弹框
    contactus() {
      this.setData({
        iscat: true,
      })
    },
    //关闭联系弹框
    closec() {
      this.setData({
        iscat: false,
      })
    },
    //打电话
    freeTell: function (e) {
      var self = this
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.tel,
        complete: function () {
          self.setData({
            IsCallPhone: true,
          })
        },
      })
    },
    /**
     * 藏电话号码中间四位
     */
    formatMobile: function (mobile) {
      if (common.isNullOrEmpty(mobile)) {
        return mobile
      } else {
        let reg = /(\d{3})\d{4}(\d{4})/
        return mobile.replace(reg, '$1****$2')
      }
    },

    gotoMyCoupon: function () {
      let isLogin = this.data.isLogin
      let myCouponUrl = getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId //跳转链接
      if (isLogin) {
        common.goRoutePage(myCouponUrl)
      } else {
        common.goAuthPage(myCouponUrl)
      }
    },

    //跳转付费会员页面
    goPayvip() {
      const url = `${getApp().globalData.domain}a/vip/${getApp().globalData.mallId}`
      common.goRoutePage(url)
    },

    //自定义组件 BFC-小程序-个人中心付费会员 获取数据
    getMemberPlusCustom() {
      const postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(this.domain + 'a/vip/API/MemberPlus/Get', postData, {
        successCallback: res => {
          const data = res.d
          if (data !== null && this.data.pageJson !== null) {
            this.data.pageJson.forEach(item => {
              if (item && item.Name === 'BFC-小程序-个人中心付费会员') {
                item.MemberPlusInfo = data
              }
            })
          }
        },

        errorCallback: err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      })
    },
    //自定义组件 BFC-小程序-个人中心页面头部定制组件 获取宠物标签数据
    getIsPetTag() {
      const self = this
      const postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(this.domain + 'api/customv2/BFC/IsPetTag', postData, {
        successCallback: res => {
          self.setData({
            isPetTag: res.d ? true : false,
          })
        },

        errorCallback: err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      })
    },
    //获取降级数据

    getDegradeData: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/QueryMcMemberDemotionCondition', postData, {
        successCallback: function (res) {
          let result = res.d
          console.log('黑卡保级', res)
          if (res.d != null) {
            const MallCardPreDeDetailList = result.MallCardPreDeDetailList
            const max = Math.max.apply(
              Math,
              MallCardPreDeDetailList.map(function (o) {
                return o.ConditionValue
              }),
            )
            const index = MallCardPreDeDetailList.findIndex(ele => ele.ConditionValue == max)
            const TitleBefore = res.d.TitleBefore
            const TitleAfter = res.d.TitleAfter

            const ConditionValue = MallCardPreDeDetailList[index].ConditionValue //条件金额
            let expireTime = common.dateFormat(res.d.EndTime, 'yyyy/M/d') //有效期
            const MallCardConditionValue = res.d.MallCardConditionValue //消费金额
            if (MallCardConditionValue >= ConditionValue) {
              var newExpireTime = res.d.EndTime
              if (!(newExpireTime instanceof Date)) {
                newExpireTime = newExpireTime.replace(/-/g, '/').replace('T', ' ');
                newExpireTime = new Date(newExpireTime);
              }
              newExpireTime.setFullYear(newExpireTime.getFullYear() + 1);
              newExpireTime = common.dateFormat(newExpireTime, 'yyyy/M/d') //有效期
              expireTime = newExpireTime
            }
            const saveContition = {
              TitleBefore,
              TitleAfter,
              ConditionValue,
              MallCardConditionValue,
              expireTime,
            }
            self.setData({
              saveContition,
            })
          }
        },
        errorCallback: function (res) { },
      })
    },
    getBFCComponentsCardConfig: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'BFC_Components_CardConfig',
      }
      common.invokeAPI(_this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function (res) {
          var configValueStr = res.d.ConfigValue
          var configValueObj = JSON.parse(configValueStr)
          let pageJson = _this.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].Name == 'BFC-小程序-个人中心头部定制') {
                pageJson[item].ComponentsCardConfig = configValueObj
              }
            }
            _this.setData({
              pageJson: pageJson,
            })
          }
          _this.getUserAndMallCardLevel()
          _this.getMallCardUpCondition()
        },
        errorCallback: function (res) {
          console.log('获取配置失败', res)
          let pageJson = _this.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item] && pageJson[item].Name == 'BFC-小程序-个人中心头部定制') {
                pageJson[item].ComponentsCardConfig = { HighestCardLevel: 3, BlackCardLevel: 4 }
              }
            }
            _this.setData({
              pageJson: pageJson,
            })
          }
          _this.getUserAndMallCardLevel()
          _this.getMallCardUpCondition()
        },
      })
    },
  }),
)
