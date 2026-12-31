// views/user/right/privilege/index.js
const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')
const {GetGradeConditionV2} = require('../../../center_c/apis')
const {thousandSeparator, getRect} = require('../../../../../extra/extraUtils/extraUtils')
Page(master.build(
  {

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
        // 升降级开关
        IsAutoUpgrade: false,
      },

      // 用户信息
      userData: {},
      // 是否开卡状态
      isOcard: true,
      // 是否显示开卡提示语
      isShowOtip: false,

      // 当前会员等级
      curLevel: 0,
      // 当前swiper等级索引
      currentSwiper: '',
      // 可滑动swiper的当前等级索引
      curLevelSwiper: 0,
      subscribeMessageConfig: [
        {
          msgkey: 204,
          template: null,
        },
      ],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      this.getUserAndMallCard()
      this.getMemberRaidersCard()
    },
    getGradeCondition () {
      const {curLevel, currentSwiper} = this.data
      if(curLevel !== currentSwiper) {
        return
      }
      GetGradeConditionV2().then(res => {
        if (!res?.d?.data) {
          return
        }
        const {GradeDownRule, GradeUpRule, GradeExpireTime} = res.d.data
        const [ruleInfo, ruleInfo2] = GradeUpRule?.[0]?.GradeConditions || []
        const [gradeDownInfo, gradeDownInfo2] = GradeDownRule?.[0]?.GradeConditions || []
        this.setGrade(ruleInfo, gradeDownInfo, 1)
        this.setGrade(ruleInfo2, gradeDownInfo2, 2)
        this.data.GradeDownRule = GradeDownRule
        this.data.GradeUpRule = GradeUpRule
        this.setSwiperData()
        this.setData({
          nextRule: GradeUpRule,
          cardValidate: GradeExpireTime ? common.dateFormat(GradeExpireTime || '', 'yyyy-MM-dd') : '',
        })
      })
    },
    setSwiperData () {
      const {GradeDownRule, GradeUpRule, privilegeData: {LevelList}} = this.data
      LevelList.forEach(n => {
        const item = GradeUpRule.find(m => m.PositionCardId === n.ID)
        const itemDown = GradeDownRule.find(m => m.PositionCardId === n.ID)
        n.GradeConditions = item?.GradeConditions?.map(n => ({
          ...n,
          needValue: n.ConditionValue - n.CurrentValue,
        }))
        n.GradeDownConditions = itemDown?.GradeConditions?.map(n => ({
          ...n,
          needValue: n.ConditionValue - n.CurrentValue,
        }))
      })
      this.setData({
        hasData: true,
        ['privilegeData.LevelList']: LevelList,
      })
      
    },
    setGrade (ruleInfo = {}, gradeDownInfo = {}, type) {
      const {CurrentValue: currentValueUp, ConditionValue: conditionValueUp} = ruleInfo
      const {CurrentValue, ConditionValue} = gradeDownInfo
      this.setData({
        [`process${type === 2 ? '2' : ''}`]: +(currentValueUp / conditionValueUp * 100).toFixed(2),
        [`nextValue${type === 2 ? '2' : ''}`]: thousandSeparator(parseInt(conditionValueUp - currentValueUp)),
        [[`noGradeDownValue${type === 2 ? '2' : ''}`]]: thousandSeparator(parseInt(ConditionValue - CurrentValue || 0)),
      }, () => {
        this.setBubblePosition(type)
      })
    },
    setBubblePosition (type) {
      const parentClass = `.bubble-container${type === 2 ? 2 : 1}`
      Promise.all([getRect(this, `${parentClass} .bubble-tips`), getRect(this, '.process-bar'), getRect(this, `.process-inner${type === 2 ? 2 : 1}`), getRect(this, '.next-card-name1')]).then(res => {
        const [bubbleRes, barRes, innerRes,leftRes] = res
        const {width: bubbleWidth} = bubbleRes
        const {right: right} = barRes
        const {width: innerWidth} = innerRes
        const {width: leftWidth} = leftRes
        this.setData({
          [`bubbleLeft${type === 1 ? '' : '2'}`]: Math.min(Math.max(0, innerWidth - bubbleWidth / 2), right - bubbleWidth + 20),
          [`bubblePointLeft${type === 1 ? '' : '2'}`]: Math.max(leftWidth, leftWidth + innerWidth - 3),
        })
      })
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
            userData.nickName = result.NickName
            userData.cardTitle = result.CardTitle
            self.setData({
              userData,
            })
          }
        },
      })
    },

    // 获取会员等级
    getMemberRaidersCard () {
      let self = this
      common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle`, {MallID: getApp().globalData.mallId}, {
        successCallback: (res) => {
          if (res.m === 1 && res.d.bizCode === 1) {
            let result = res.d.data
            let LevelList = result.MemberCardConfigs
            let privilegeData = self.data.privilegeData

            let userData = self.data.userData

            if (result.MemberCardConfigId) {
              // 当前会员等级
              let curLevel = LevelList.findIndex(item => {
                return item.ID === result.MemberCardConfigId
              })

              // 当前等级&下一个会员等级
              userData.curCardName = result.MemberCardName
              userData.nextCardName = result.NextMemberCardName
              userData.swiperCardName = result.MemberCardName
              userData.MemberCardConfigId = result.MemberCardConfigId

              // 处理会员卡图片
              LevelList.map((item) => {
                item.Photo = common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
              })


              privilegeData.swiperLevelList = LevelList.slice(curLevel, LevelList.length)
              privilegeData.LevelList = LevelList

              self.setData({
                privilegeData,
                curLevel,
                curLevelSwiper: curLevel,
                currentSwiper: curLevel,
              }, () => {
                this.getGradeCondition()
              })
              self.getUserPrivilege(result.MemberCardConfigId)
            }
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

              // 非会员等级且没有权益时不显示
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

      let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
      common.goRoutePage(prividetailUrl)
    },

    // 风格2切换会员卡
    swiperChange (e) {
      let self = this
      let curidx = e.detail.current
      let userData = self.data.userData
      let swiperLevelList = self.data.privilegeData.LevelList

      let MemberCardConfigID = swiperLevelList[curidx].ID ? swiperLevelList[curidx].ID : 0
      self.setData({
        currentSwiper: curidx,
        userData,
        currentItem: swiperLevelList[curidx],
      })
      // 获取对应权益列表
      self.getUserPrivilege(MemberCardConfigID)
    },

    // 跳转开卡页
    gotoObc () {
      var local = `${this.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
      var url = `${this.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(local)}`
      common.goRoutePage(url)
    },
  })
)
