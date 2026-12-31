const app = getApp()
const common = require('../../utils/common.js')

Component({
  properties: {
    data: {
      type: Object,
      value: {},
      observer: function(val) {
        // console.log(val)
        this.setData({
          style: val.ChoiseStyle,
          InterestsImg: common.formatImgUrl(val.InterestsImg, 130, 48, 1, 100, '_raw'),
          BtnFontColor: val.BtnFontColor,
          FontColor: val.FontColor,
          TitleColor: val.TitleColor,
          PriceColor: val.PriceColor,
          MemberFontColor: val.MemberFontColor,
          BtnBgColor: val.BtnBgColor,
          cardBg: val.ChoiseStyle === 1 ? common.formatImgUrl('sp_mall/7b/78/m1/f5-8e1b-4f37-ae4b-7d193869f131.png', 710, 420, 1, 80, '_row') : common.formatImgUrl('sp_mall/71/77/ma/e8-3d90-40f5-9a8c-ed8c26336707.png', 710, 420, 1, 80, '_row')
        })
        this.triggerEvent('setTitleColor', val.TitleColorStyle)
      }
    }
  },
  data: {
    style: 1,
    MemberPlusStatus: '',
    avatarIcon: common.formatImgUrl('sp_mall/795fm6c5-2e33-45a8-877a-dc1b17ac7cbc.png', 36, 36, 1, 100, '_raw'),
    InterestsImg: '',
    BtnFontColor: '',
    FontColor: '',
    TitleColor: '',
    PriceColor: '',
    MemberFontColor: '',
    BtnBgColor: '',
    NickName: '',
    Avatar: 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
    CardLevelShortList: [],
    joinMemberurl: '',
    redeemCode: '',
    CardLevelName: '',
    ExpiryTime: '',
    EnableTime: '',
    EstSavedMoney: '',
    privilegeurl: '',
    TotalCost: 0,
    Icon: '',
    CardLevelPhoto: '',
    cardBg: '',
    r_icon: common.formatImgUrl('sp_mall/75/7d/tb/b3-3ee4-4a89-a3fe-b3fac19a3b8f.png', 12, 15, 1, 100, '_raw'),
    IncomeVisible: true,
    hideComponent: false,
    CanBuy: true,
  },
  methods: {
    getInfo() {
      const _this = this
      common.invokeAPI(app.globalData.domain+'a/vip/api/MemberPlus/Get', {MallID: app.globalData.mallId}, {
        successCallback: (res) => {
          if(res.m === 1) {
            const {NickName, Avatar, MemberPlusStatus,CardLevelShortList,CardLevelName,ExpiryTime,EstSavedMoney,TotalCost,Icon,CardLevelPhoto,CardLevelID,EnableTime,IncomeVisible,CanBuy} = res.d
            _this.setData({
              NickName,
              Avatar: Avatar ? common.formatImgUrl(Avatar, 40, 40, 1, 80) : 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
              MemberPlusStatus,
              CardLevelShortList: CardLevelShortList && CardLevelShortList.length ? CardLevelShortList.map(m => {
                if (m.Photo) {
                  m.photo = common.formatImgUrl(m.Photo, 710, 420, 1, 80, '_row')
                } else {
                  m.photo = _this.data.cardBg
                }
                return m
              }) : [],
              CardLevelName,
              ExpiryTime,
              EstSavedMoney,
              TotalCost,
              Icon: Icon ? common.formatImgUrl(Icon, 28, 28, 1, 80, '_row') : '',
              CardLevelPhoto: CardLevelPhoto ? common.formatImgUrl(CardLevelPhoto, 710, 420, 1, 80, '_row') : _this.data.cardBg,
              EnableTime,
              IncomeVisible,
              hideComponent: false,
              CanBuy,
            })
            if (CardLevelID) {
              _this.setData({
                joinMemberurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm?paymemberID=' + CardLevelID
              })
              _this.triggerEvent('swiperChange', {CardLevelID, CardLevelName})
            } else if (CardLevelShortList && CardLevelShortList.length) {
              _this.setData({
                joinMemberurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm?paymemberID=' + CardLevelShortList[0].ID
              })
              _this.triggerEvent('swiperChange', {CardLevelID: CardLevelShortList[0].ID, CardLevelName: CardLevelShortList[0].CardLevelName})
            }else if(MemberPlusStatus === 1 && (!CardLevelShortList || !CardLevelShortList.length)) {
              _this.setData({ hideComponent: true })
              _this.triggerEvent('swiperChange', {hideComponent: true})
            }
          }
        }
      })
    },
    gotoPage(e) {
      if (!this.data.CanBuy) {
        wx.showToast({
          title: '当前有退款正在处理，无法切换卡级',
          icon: 'none'
        })
        return
      }
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    changeHandle(e) {
      this.setData({
        joinMemberurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm?paymemberID=' + e.detail.currentItemId
      })
      const item = this.data.CardLevelShortList.find(i => i.ID == e.detail.currentItemId)
      this.triggerEvent('swiperChange', {CardLevelID: e.detail.currentItemId, CardLevelName: item.CardLevelName})
    }
  },
  lifetimes: {
    ready() {
      this.getInfo()
      this.setData({
        joinMemberurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/order/confirm',
        redeemCode: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/RedeemCode',
        privilegeurl: app.globalData.domain + 'a/vip/' + getApp().globalData.mallId + '/Privilege/RecordList'
      })
    }
  }
})