// views/user/right/privilege/index.js
const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')
import { getUserAndMallCard, getMallExtentionConfig} from '../../../../../extra/apis/common'
import { getMemberCardConfig } from '../../../../../extra/apis/memberight/index'


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    privilegeData: {
      // 会员等级列表
      LevelList: [],
      // 权益列表
      MemberPrivilegeList: [],
      // 升级攻略地址
      raidersUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`,
      // 是否显示升级条件
      isShowTip: false,
      // 展示风格
      MemberPrivilegeStyle: {},
      // 风格1权益列表内容高度
      pinnerClass: '',
      // 自定义展示风格数据
      cusStyle: {},
      // 升降级开关
      IsAutoUpgrade: false,
    },

    // 用户信息
    userData: {},
    // 当前点击等级索引
    currenttab: '',
    membershipCharterUrl: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad () {
    this.getUserAndMallCard()
    this.getMemberCardConfig()
    this.getMallExtentionConfig()
  },

  async getMallExtentionConfig () {
    const data = {
      ConfigKey: 'YBWY_Membership_Charter',
    }
    const res = await getMallExtentionConfig(data)
    if (res?.d?.ConfigValue) {
      const membershipCharterUrl = res.d.ConfigValue || ''
      this.setData({
        membershipCharterUrl,
      })
    }
  },

  // 获取会员的头像信息
  getUserAndMallCard: function () {
    if (!common.isLogin()) {
      return
    }
    let self = this
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d) {
          let result = res.d
          let userData = self.data.userData
          if (common.isNullOrEmpty(result.Avatar)) {
            userData.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else if (result.Avatar.indexOf('http') < 0) {
            userData.Avatar = getApp().globalData.domain_dynamicImagePath + result.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/').replace(/mc/g, 'mc/')
          } else {
            userData.Avatar = result.Avatar
          }
          self.setData({
            userData,
          })
        }
      },
    })
  },

  async getMemberCardConfig () {
    const res = await getMemberCardConfig()
    let cardList = res?.d || []

    // 处理会员卡图片
    cardList.map((item) => {
      item.Photo = common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
    })

    cardList = cardList.filter(card => {
      return card.CardLevel !== 6 && card.CardLevel !== 7
    })
    
    const us = await getUserAndMallCard()
    let currentCard = {}
    if(us?.d) {
      cardList.map(g => {
        console.log(g, us)
        if(g.Title === us?.d?.CardTitle) {
          currentCard = g
        }
      })
    }

    let currenttab = cardList.findIndex(item => {
      return item.ID === currentCard.ID
    })
    currenttab = currenttab === -1 ? 0 : currenttab
    
    this.getUserPrivilege(cardList[currenttab].ID)

    this.setData({
      'privilegeData.LevelList': cardList,
      userData: currentCard,
      currenttab,
    })
  },

  // 获取会员权益列表
  getUserPrivilege (MemberCardConfigID) {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      MemberCardConfigID: MemberCardConfigID,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getAvailablePrivileges`, postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          let privilegeData = self.data.privilegeData
          let userData = self.data.userData
          // 已开卡才有权益数据
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (result.length > 0) {
              result.map(item => {
                item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                item.MemberId = MemberCardConfigID
              })
              privilegeData.MemberPrivilegeList = result
            } else {
              privilegeData.MemberPrivilegeList = null
            }
          }
          self.setData({
            privilegeData,
            userData,
          })
        }
      },
    })
  },

  // 跳转权益详情
  goPriviDetail (e) {
    let id = e.currentTarget.dataset.index
    let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
    let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
    common.goRoutePage(prividetailUrl)
  },

  // swiper自定义组件滑动切换
  swiperVipChange (e) {
    let curidx = e.detail
    let privilegeData = this.data.privilegeData
    let MemberCardConfigID = privilegeData.LevelList[curidx].ID ? privilegeData.LevelList[curidx].ID : 0
   
    this.setData({
      privilegeData,
      currenttab: curidx,
    })

    // 当前点击等级对应的权益列表
    this.getUserPrivilege(MemberCardConfigID)
  },

  onShow () {
    this.setData({
      upUrl: `${this.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`,
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  },
})
)
