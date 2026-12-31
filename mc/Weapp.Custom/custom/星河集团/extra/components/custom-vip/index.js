import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'
const api = require('../../../utils/config/api.js')

Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    jifen: getApp().globalData.jifen,
    userInfo: {
      NickName: '',
      CardTitle: '',
      Avatar: '',
      Bonus: '-',
      CouponCount: '-',
      PreAmount: '-',
      DotAmount: '',
      UnReadCount: 0,
    },
    cardImgUrl: '',
    pointUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`, // 积分列表
    couponUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`, // 券列表
    msgUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List`, // 消息列表
    userInfoUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`, // 用户信息
    openCardUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`, // 储值卡首页
    mybagUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`, // 我的卡包页
    vipCardUrl: '', // 会员等级权益
    isLogin: false,
    hasAmount: false,
    cardLevelConfig: {},
  },
  ready () {
    if (common.isLogin()) {
      this.setData({
        isLogin: true,
      })
      this.getmalllist()
      this.getUserAndMallCard()
      this.getMyCouponCount()
      this.getMyCard()
      this.getCardLevel()
      this.getUnreadMsg()
    } else {
      this.setData({
        isLogin: false,
        'userInfo.Avatar': common.getAvatar('', 136, 136),
      })
    }
    this.setData({
      vipCardUrl: this.getVipUrl(),
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getVipUrl () {
      if (getApp().globalData.mallId == 12717) {
        return `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=25015`
      }
      return `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    },
    gotoLogin () {
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      common.goAuthPage(currentPage.pageUrl)
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
    getUserAndMallCard () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,
        {
          MallId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              this.setData({
                'userInfo.Bonus': res.d.Bonus || 0,
                'userInfo.NickName': res.d.NickName,
                'userInfo.CardTitle': res.d.CardTitle,
                'userInfo.Avatar': common.getAvatar(res.d.Avatar || '', 136, 136),
                'userInfo.CardNo': res.d.CardNo,
              })
            }
          },
          errorCallback: () => { },
          tokenInvalid: () => { },
        }
      )
    },
    getMyCouponCount () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`,
        {
          MallId: getApp().globalData.mallId,
          SearchType: 1,
        },
        {
          successCallback: res => {
            if (res.m === 1) {
              this.setData({
                'userInfo.CouponCount': res.d || 0,
              })
            }
          },
          errorCallback: () => { },
          tokenInvalid: () => { },
        }
      )
    },
    getMyCard () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHe/GetMyCard`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res.d?.bizCode === 1 && res.d?.data) {
              const totalAmount = res.d.data.totalAmount || 0

              let preAmount = 0
              let dotAmount = ''
              if (totalAmount.indexOf('.') !== -1) {
                const d = totalAmount.split('.')
                preAmount = d[0]
                dotAmount = d[1]
              }

              this.setData({
                'userInfo.PreAmount': preAmount,
                'userInfo.DotAmount': dotAmount,
                hasAmount: true,
              })
            } else {
              this.setData({
                'userInfo.PreAmount': 0,
                'userInfo.DotAmount': '',
                hasAmount: false,
              })
            }
          },
          errorCallback: () => {
            this.setData({
              'userInfo.PreAmount': 0,
              'userInfo.DotAmount': '',
              hasAmount: false,
            })
          },
          tokenInvalid: () => { },
        }
      )
    },
    getCardLevel () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/user/GetMallCard`,
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res?.d) {
              const { CardLevel, CardCode } = res.d
              this.data.cardLevelConfig = {
                CardLevel,
                CardCode,
              }
              this.getCardList()
            }
          },
        }
      )
    },
    getCardList () {
      common.invokeAPI(
        `${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`,
        {
          MallID: 12657, // 写死日照，避免集团商场重复配置
          ConfigKey: 'XingHe_UserCenter_CardBackground',
        },
        {
          successCallback: res => {
            let cardImgUrl = ''
            if (res.m === 1 && res.d?.ConfigValue) {
              try {
                const configArr = JSON.parse(res.d.ConfigValue)
                if (configArr.length) {
                  const { CardCode, CardLevel } = this.data.cardLevelConfig
                  if (CardCode) {
                    cardImgUrl = configArr.find(item => item.code === CardCode)?.imgUrl
                  }
                  if (!cardImgUrl && CardLevel) {
                    cardImgUrl = configArr.find(item => item.level === CardLevel)?.imgUrl
                  }
                }
              } catch (e) { }
            }
            if (cardImgUrl) {
              this.setData({
                cardImgUrl,
              })
            } else {
              this.setData({
                cardImgUrl: '',
              })
            }
          },
          errorCallback: () => {
            this.setData({
              cardImgUrl: '',
            })
          },
        }
      )
    },
    getUnreadMsg () {
      common.invokeAPI(
        `${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`,
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res?.d) {
              this.setData({
                'userInfo.UnReadCount': res.d.count || 0,
              })
            } else {
              this.setData({
                'userInfo.UnReadCount': 0,
              })
            }
          },
          errorCallback: () => {
            this.setData({
              'userInfo.UnReadCount': 0,
            })
          },
        }
      )
    },
    //获取配置的mallid列表
    getmalllist(){
      let postData = {
        MallID: '12657',
        ConfigKey: "XingHe_DeliveryCard_ShowMallIDList",
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: res => {
          if (res?.d) {
            this.setData({
              malllist:res.d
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
    gotobag () {
      //只有这些mallid商场有储值卡
      // let mallid = ['12661','12712','12706','12707','12709','12708','12711','12717','12666','12659']
      let malllist = this.data.malllist.ConfigValue.split(',')
      let mid = getApp().globalData.mallId.toString()
      if(malllist.includes(mid)){
        common.goRoutePage(this.data.openCardUrl)
      }
    },
    //关闭打开二维码弹窗
    showCodeStatus(e) {
      //获取
      this.getMallCard(e);
    },

    //展示二维码、条形码
    getMallCard(e) {
      let type = e.currentTarget.dataset.type; //0: membercenter 1:usercard、userinfo

      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/MallCard/Get', postData, {
        successCallback: (res)=> {
          let data = res.d;
          if (data != null) {
            let userInfo = this.data.userInfo;
            let barCode = encodeURIComponent(data.BarCode);
            let qrCode = encodeURIComponent(data.QrCode);
            let vCode = data.VerificationCode;
            let refreshTime = data.RefreshTime;
            let barCodeUrl = data.BarCode;
            let qrCodeUrl = data.QrCode;
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateBarCode?code=" + barCode + "&w=710&h=140";
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440";
            }


            let RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime;
            let VerificationCode = data.VerificationCode;
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            userInfo.RefreshTime = RefreshTime;
            userInfo.VerificationCode = VerificationCode;
            console.log('---------userInfo',userInfo)
            this.setData({
              userInfo,
              showcodepop:true,
            })

            if (data.RefreshTime > 0) {
              clearInterval(this.data.setListInterval);
              var setListInterval = setInterval(()=> {
                this.getMallCardNew(e);
              }, data.RefreshTime * 1000);
              this.setData({
                setListInterval,
              });
            }
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },

    hidecodepop(){
      this.setData({
        showcodepop:false
      })
      clearInterval(this.data.setListInterval);
    },

    getMallCardNew: function (e) {
      let userInfo = this.data.userInfo;
      userInfo.qrCodeShowLoading = true;
      this.setData({
        userInfo,
      })

      setTimeout(() => {
        let userInfo = this.data.userInfo;
        userInfo.qrCodeShowLoading = false;
        this.setData({
          userInfo,
        })
      }, 500);
      this.getMallCard(e)
    },
  },
})
