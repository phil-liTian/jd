// views/user/right/privilege/index.js
const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    privilegeData: {
      LevelList: [],
      MemberPrivilegeList: [],
      raidersUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`,
      isShowTip: false,
      MemberPrivilegeStyle: {},
      cusStyle: {},
      IsAutoUpgrade: false,
      aboutUrl: '',
      charterUrl: '',
    },

    userData: {},
    isOcard: true,

    processData: {
      propercent: 0,
      upcondition: '',
    },

    // 升级条件数据（再消费）
    upgradeInfo: {
      needValue: 0,
      nextCardName: '',
      hasCondition: false,
    },

    curLevel: -1,
    currentswiper: 0,
    subscribeMessageConfig: [
      {
        msgkey: 204,
        template: null,
      },
    ],
  },

  onLoad (options) {
    if (options && options.level) {
      this.targetLevel = Number(options.level)
    }
    this.getUserAndMallCard()
    this.getMemberRaidersCard()
    this.getMemberGradeSetting()
  },

  // 获取升降级规则
  getMemberGradeSetting () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMemberGradeSetting`, postData, {
      successCallback: (res) => {
        if (res.d != null) {
          let result = res.d
          let rurl = ''
          let privilegeData = this.data.privilegeData
          if (result.StrategyType == 1) {
            rurl = privilegeData.raidersUrl
          } else if (result.StrategyType == 2) {
            rurl = result.StrategyURL
          } else {
            rurl = ''
          }
          privilegeData.rurl = rurl
          this.setData({
            privilegeData,
          })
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

  // 获取会员头像信息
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

  // 获取会员升级条件（再消费数据）- 参考 userCenterMemberInfo 组件
  getMallCardUpCondition () {
    let self = this
    common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMallCardUpConditionV2`, {
      MallId: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (res.d) {
          const { GradeConditionList, NextMemberCardName } = res.d
          // 查找年度消费条件
          const item = GradeConditionList && GradeConditionList.find(
            n => n.ConditionTitle === '自升级之日起一年内消费'
          )
          if (item) {
            let needValue = parseFloat(
              (item.ConditionNumberValue - item.CurrentValue).toFixed(2)
            )
            if (needValue < 0) needValue = 0
            const process = item.ConditionNumberValue
              ? (item.CurrentValue / item.ConditionNumberValue) * 100
              : 0

            self.setData({
              upgradeInfo: {
                needValue: needValue,
                nextCardName: NextMemberCardName || '',
                hasCondition: true,
              },
              'processData.propercent': Math.min(process, 100),
            })
          } else {
            // 没有年度消费条件时，尝试获取保级条件
            self.getNewMallCardPreDeCondition()
          }
        }
      },
    })
  },

  // 获取保级条件
  getNewMallCardPreDeCondition () {
    let self = this
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/Shared/GetNewMallCardPreDeCondition`, {
      MallId: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (res.d && res.d.data) {
          const { MallCardPreDeDetailList, MallCardConditionValue, TitleBefore } = res.d.data
          const item = MallCardPreDeDetailList && MallCardPreDeDetailList[MallCardPreDeDetailList.length - 1]
          if (item) {
            let needValue = parseFloat(
              (item.ConditionValue - MallCardConditionValue).toFixed(2)
            )
            if (needValue < 0) needValue = 0
            const process = item.ConditionValue
              ? (MallCardConditionValue / item.ConditionValue) * 100
              : 0

            self.setData({
              upgradeInfo: {
                needValue: needValue,
                nextCardName: TitleBefore || '',
                hasCondition: true,
                isKeepLevel: true,
              },
              'processData.propercent': Math.min(process, 100),
            })
          }
        }
      },
    })
  },

  // 获取会员等级
  getMemberRaidersCard () {
    let self = this
    common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2`, { MallID: getApp().globalData.mallId }, {
      successCallback: (res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          let result = res.d.data
          let LevelList = result.MemberCardConfigs?.filter(n => n.CardLevel !== 1) || []
          let privilegeData = self.data.privilegeData
          let processData = self.data.processData
          let userData = self.data.userData

          if (result.MemberCardConfigId != null) {
            // 已开卡
            let curLevel = -1
            let currentswiper = -1
            if (self.targetLevel != null) {
              console.log('%c ===>', 'font-size:20px;color:#5c5c;', self.targetLevel)
              curLevel = LevelList.findIndex(item => item.CardLevel === self.targetLevel - 1)
             
              // 优先按 options.level 匹配 CardLevel
              currentswiper = LevelList.findIndex(item => item.CardLevel === self.targetLevel)  
              currentswiper = currentswiper === -1 ? LevelList.length - 1 : currentswiper
           
            }else {
              curLevel = LevelList.findIndex(item => item.ID === result.MemberCardConfigId) 
              currentswiper = Math.max(curLevel, 0)
            }

            userData.curCardName = result.MemberCardName
            userData.nextCardName = result.NextMemberCardName
            userData.swiperCardName = result.MemberCardName
            userData.MemberCardConfigId = result.MemberCardConfigId

            // 处理会员卡图片
            LevelList.map((item) => {
              item.Photo = common.formatImgUrl(item.Photo, 545, 330, 1, 100, '_raw')
            })
           

            userData.curCardPhoto = LevelList[currentswiper].Photo

            privilegeData.swiperLevelList = LevelList
            privilegeData.LevelList = LevelList

            // 初始化定位到当前卡级
            self.setData({
              privilegeData,
              curLevel,
              currentswiper,
              processData,
            })

            userData.worddif = '专属'
     
            const  MemberCardConfig = LevelList?.find(n => n.CardLevel === self.targetLevel) || LevelList[LevelList.length - 1]

            self.getUserPrivilege(MemberCardConfig.ID)
            // 获取升级条件（再消费数据）
            self.getMallCardUpCondition()
          } else {
            // 未开卡
            let str = {
              CardLevel: 0,
              ID: null,
              Photo: 'https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png',
              Title: '非会员',
              EnTitle: '',
            }
            LevelList.unshift(str)
            self.setData({
              isOcard: false,
            })
            userData.curCardName = '非会员'
            userData.swiperCardName = '非'
            userData.worddif = '基础'
            userData.curCardPhoto = 'https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png'

            LevelList.map((item) => {
              item.Photo = common.formatImgUrl(item.Photo, 545, 330, 1, 100, '_raw')
            })

            privilegeData.swiperLevelList = LevelList
            self.getUserPrivilege(0)
          }

          privilegeData.IsAutoUpgrade = result.IsAutoUpgrade

          // 处理配置风格样式
          let rStyle = result.MemberPrivilegeStyle
          if (rStyle) {
            rStyle.BgImageUrl = rStyle.BgImageUrl ? common.formatImgUrl(rStyle.BgImageUrl, 750, 406, 1, 100, '_raw') : null
            if (rStyle.BgImageUrl == null) {
              privilegeData.cusStyle = `background-color:${rStyle.BgColor};background-image:none`
            } else {
              privilegeData.cusStyle = `background-color:${rStyle.BgColor};background-image:url(${rStyle.BgImageUrl})`
            }
          }
          privilegeData.MemberPrivilegeStyle = rStyle

          privilegeData.LevelList = LevelList
          self.setData({
            processData,
            userData,
            privilegeData,
          })
        }
      },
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

            userData.isShowTit = !self.data.isOcard && privilegeData.MemberPrivilegeList == null ? false : true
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
    if (this.data.curLevel >= this.data.currentswiper) {
      let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
      common.goRoutePage(prividetailUrl)
    }
  },

  // swiper左右切换会员卡级
  swiperChange (e) {
    let self = this
    let curidx = e.detail.current
    let isOcard = self.data.isOcard
    let userData = self.data.userData
    let swiperLevelList = self.data.privilegeData.swiperLevelList

    let MemberCardConfigID = swiperLevelList[curidx].ID ? swiperLevelList[curidx].ID : 0
    userData.swiperCardName = (!isOcard && curidx == 0) ? '非' : swiperLevelList[curidx].Title
    userData.worddif = (!isOcard && curidx == 0) ? '基础' : '专属'
    self.setData({
      currentswiper: curidx,
      userData,
    })
    self.getUserPrivilege(MemberCardConfigID)
  },

  // 跳转开卡页
  gotoObc () {
    var local = `${this.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    var url = `${this.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(local)}`
    common.goRoutePage(url)
  },

  // 格式化金额显示
  formatMoney (value) {
    if (!value && value !== 0) return '0'
    return Number(value).toLocaleString()
  },

  onShow () {},
  onReady: function () {},
  onHide: function () {},
  onUnload: function () {},
  onPullDownRefresh: function () {},
  onReachBottom: function () {},
  onShareAppMessage: function () {},
})
)