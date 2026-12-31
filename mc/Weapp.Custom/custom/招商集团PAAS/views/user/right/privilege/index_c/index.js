import getDataByTemplate from '../../../../../extra/extraUtils/getDataByTemplate2'
const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')
const api = require('../../../../../utils/config/api.js')
const { getCustomConfig } = require('../../../../../extra/apis/common')
const apiHomeDomain = `${getApp().globalData.domain}api/home/`

const cardMap = {
  '优享卡':{
    tagBgColor:'#9AA4DB',
    Photo:'https://i1.mallcoo.cn/sp_mall/8bc1z7bd-dac9-4a91-abfe-a577ce81f181.jpg',
    color:'#421f66',
    progressColor:'#95A4D0',
    enName:'PRIORITY CARD',
    descText:'恭喜成为花海·优享会员',
    nodeIcon:'https://i1.mallcoo.cn/sp_mall/88cc7ab3-7612-476c-9085-e0ef2db6f942.png',
    bgGradient:['#6d43c2 0%', '#AD98D9 40%', '#E9DBFF 50%', '#D8D8D8 100%'],
    titcolor:'#C1A9F2',
    nodeColors:{ line:'#AD98D9', dotBig:'#A88FD9', dotSmall:'#997DD1' },
  },
  '白银卡':{
    tagBgColor:'#9DBAE0',
    Photo:'https://i1.mallcoo.cn/sp_mall/87c2z96c-dca9-4f6c-949e-f933d1236f1d.jpg',
    color:'#374e66',
    progressColor:'#C0CCDC',
    enName:'SILVER CARD',
    descText:'荟豆成长值需达到3000',
    nodeIcon:'https://i1.mallcoo.cn/sp_mall/8ac57054-049b-4c56-ba34-d1a3297e3929.png',
    bgGradient:['#6178c4 0%', '#9BA9DA 40%', '#C8CEE6 50%', '#EBECF0 100%'],
    titcolor:'#BFCEFF',
    nodeColors:{ line:'#97A7D9', dotBig:'#8FA0D9', dotSmall:'#7D91D1' },
  },
  '黄金卡':{
    tagBgColor:'#C69C6D',
    Photo:'https://i1.mallcoo.cn/sp_mall/88c6zd89-b2a5-48e1-a87e-9bdf1cf3294c.jpg',
    color:'#B3862D',
    progressColor:'#C7B18A',
    enName:'GOLD CARD',
    descText:'荟豆成长值需达到10000',
    nodeIcon:'https://i1.mallcoo.cn/sp_mall/8ece7495-7970-422f-8053-224ab88bff01.png',
    bgGradient:['#C0995F 0%', '#D4B585 40%', '#E3D3C2 50%', '#F0EEEB 100%'],
    titcolor:'#F9D895',
    nodeColors:{ line:'#D9BA98', dotBig:'#D9B68F', dotSmall:'#D1AA7D' },
  },
  '白金卡':{
    tagBgColor:'#F2B3A2',
    Photo:'https://i1.mallcoo.cn/sp_mall/80cezcc2-33da-4931-8022-a9764501df69.jpg',
    color:'rgba(166, 112, 91, 1)',
    progressColor:'#D9A998',
    enName:'PLATINUM CARD',
    descText:'荟豆成长值需达到30000',
    maxCardText:'恭喜成为花海·白金会员',
    nodeIcon:'https://i1.mallcoo.cn/sp_mall/82c67ac0-39db-4be8-9573-9afcb4193199.png',
    bgGradient:['#e0a28b 0%', '#E2C2B5 40%', '#EBDBD4 50%', '#F0ECEB 100%'],
    titcolor:'#F2BCA9',
    nodeColors:{ line:'#F2D0C2', dotBig:'#E6B4A1', dotSmall:'#F2CABB' },
  },

}

Page(
  master.build({
    data: {
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      //用户信息
      userData: {
        curCardName: '',
        curCardPhoto: '',
        cardBg: '',
        nextCardName: '',
      },
      //卡级列表（升序：低→高）与选中状态
      cardList: [],
      maxCardLevel: 0,
      minCardLevel: 0,
      userCardIndex: 0,        //用户当前卡在 cardList 中的下标
      selectedIndex: 0,        //swiper 选中下标
      selectedCardName: '',    //选中卡名
      selectedNextCardName: '',//选中卡的下一级卡名
      progressPercent: 0,      //进度条填充百分比
      isLocked: false,         //选中卡是否高于用户当前卡（权益置灰）
      isMaxCard: false,        //用户当前卡是否为最高卡（最高卡不展示升级进度条）
      privilegeMap: {},        //卡ID -> 权益列表缓存
      isPageReady: false,      //页面核心数据是否就绪（cardList + 升降级规则拿到后才渲染页面）
      selectedBgGradient: ['#FFFFFF', '#FFFFFF'], //选中卡对应的页面背景渐变
      selectedNodeColors: { line: '#e5e5e5', dotBig: '#d8d8d8', dotSmall: '#d8d8d8' }, //选中卡对应的节点/线颜色
      processData: {
        //升级到下一级进度
        propercent: 0,
        //升级到下一级条件
        upcondition: '',
        price: '',
        endStr: '元升级 >',
      },
      //保级展示数据
      maintainData: {
        isGraded: false,
        //是否存在保级条件（最低卡无保级要求时为 false，不展示保级文案）
        hasGradingCondition: false,
        currentValue: '0',
        needValue: 0,
      },
      //升级展示数据（再消费X元 = 门槛 - 当前消费）
      upgradeCondData: {
        todayValue: '',
        yearValue: '',
        progress: 0,           //升级进度百分比（0-100，取本财年/今日条件的 ProgressRate）
        needGrowth: '',        //还需多少荟豆成长值可升级（优先本财年，其次今日）
      },
      privilegeData: {
        //展示权益列表
        privilegeList: [],
        //升级攻略地址
        raidersUrl: '',
      },
    },
    // setActiveCard (e) {
    //   const index = parseInt(e.currentTarget.dataset.index)
    //   this.setData({
    //     activeCard: index,
    //   })
    // },
    onShow () {
    },
    async onLoad () {
      this.getMemberGradeSetting()
      await this.getMemberRaidersCard()
      await this.getCards()
      //拿到 cardList 后并行拉取每张卡的权益，缓存到 privilegeMap
      this.fetchAllPrivileges()
      this.getGradeChangeRuleList()
      this.getCurrentMall()
      //升级条件（卡面进度条 + "还需X荟豆成长值可升级"依赖此接口）
      await this.getMallCardUpCondition()
      //核心数据（卡级列表 + 升降级规则 + 升级条件）就绪后才渲染页面
      //旧版 iOS swiper 在初始 current 指向高位（>0）时存在 transform 计算时序缺陷，
      //会导致中间卡级图片不渲染。规避：先以 index 0 挂载 swiper 完成首帧布局，
      //待首帧绘制完成（setData 回调 + nextTick + 缓冲）再切到用户当前卡；
      //此期间屏蔽 onSwiperChange 的中间态联动。
      //iOS 16.2 上原固定 50ms 不足以让 swiper 完成首帧 transform 计算，
      //改用 nextTick 确保 0 已绘制，再延一拍切 target，给布局留足时间。
      const targetIndex = this.data.userCardIndex || 0
      this._booting = targetIndex > 0
      this.setData({ isPageReady: true, selectedIndex: 0 }, () => {
        if (targetIndex > 0) {
          wx.nextTick(() => {
            setTimeout(() => {
              this.setData({ selectedIndex: targetIndex }, () => {
                this._booting = false
              })
            }, 200)
          })
        } else {
          this._booting = false
        }
      })
    },
    //并行拉取所有卡级的权益，缓存到 privilegeMap；完成后初始化选中卡权益
    fetchAllPrivileges () {
      const cardList = this.data.cardList
      if (!cardList.length) return
      cardList.forEach((card) => {
        this.getUserPrivilege(card.ID).then((list) => {
          const privilegeMap = this.data.privilegeMap
          privilegeMap[card.ID] = list || []
          this.setData({ privilegeMap })
          //首次拿到用户当前卡权益时初始化展示
          if (card.ID === cardList[this.data.userCardIndex].ID) {
            this.applyPrivilege(this.data.selectedIndex)
          }
        })
      })
    },
    //swiper 切换：本地联动进度条、卡级说明、专属权益、页面背景、节点配色
    onSwiperChange (e) {
      const idx = e.detail.current
      //开机吸附期间（0→targetIndex）的中间态不参与联动，避免背景/权益闪烁
      if (this._booting && idx !== this.data.userCardIndex) return
      const card = this.data.cardList[idx]
      this.setData({
        selectedIndex: idx,
        progressPercent: this.calcProgressPercent(idx),
        selectedBgGradient: (card && card.bgGradient) || ['#FFFFFF', '#FFFFFF'],
        selectedNodeColors: (card && card.nodeColors) || { line: '#e5e5e5', dotBig: '#d8d8d8', dotSmall: '#d8d8d8' },
      })
      this.computeRules(idx)
      this.applyPrivilege(idx)
    },
    calcProgressPercent (idx) {
      const len = this.data.cardList.length
      return len > 1 ? (idx / (len - 1)) * 100 : 100
    },
    //把缓存中选中卡的权益应用到展示列表
    applyPrivilege (idx) {
      const cardList = this.data.cardList
      const card = cardList[idx]
      if (!card) return
      const curLevel = this.data.curLevel
      const isLocked = !!curLevel && card.CardLevel > curLevel.CardLevel
      const privilegeMap = this.data.privilegeMap
      const privilegeData = this.data.privilegeData
      privilegeData.privilegeList = privilegeMap[card.ID] || []
      this.setData({
        privilegeData,
        isLocked,
      })
    },
    async getCards (){
      const {m,d} = await common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMemberRaidersCard`, { MallID: getApp().globalData.mallId })
      if(m == 1){
        //升序：低→高，进度条从左到右递进
        const cardList = d.MemberCardConfigList.map(i=>({...i,...cardMap[i.Title]})).sort((a,b)=>a.CardLevel - b.CardLevel)
        const minCardLevel = cardList[0].CardLevel  //最小卡级
        const maxCardLevel = cardList[cardList.length - 1].CardLevel //最大卡级
        //用户当前卡下标
        const userCardConfigId = this.data.userData.memberCardConfigId
        let userCardIndex = cardList.findIndex(i => i.ID === userCardConfigId)
        if (userCardIndex < 0) userCardIndex = 0
        const userCard = cardList[userCardIndex]
        this.setData({
          cardList,
          maxCardLevel,
          minCardLevel,
          userCardIndex,
          selectedIndex: userCardIndex,
          progressPercent: this.calcProgressPercent(userCardIndex),
          selectedBgGradient: (userCard && userCard.bgGradient) || ['#FFFFFF', '#FFFFFF'],
          selectedNodeColors: (userCard && userCard.nodeColors) || { line: '#e5e5e5', dotBig: '#d8d8d8', dotSmall: '#d8d8d8' },
        })
      }
    },
    //升降级规则
    getGradeChangeRuleList () {
      let self = this
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetGradeChangeRuleListV2`, { MallID: getApp().globalData.mallId }, {
        successCallback: function (res) {
          let ruleList = res.d
          const cardRules = ruleList.MCGradeChangeRuleList.map((item) => {
            item.MemberCardPhoto = common.formatImgUrl(item.MemberCardPhoto, 710, 420, 1, 100, '_raw')
            if (!common.isNullOrEmpty(item.UpgradeListAnd)) {
              if (item.UpgradeListAnd.length == 1) {
                item.rules = item.UpgradeListOr && item.UpgradeListOr.length > 0 ? [`或者完成以下所有条件可升级：${item.UpgradeListAnd[0]}`] : [`完成以下所有条件可升级：${item.UpgradeListAnd[0]}`]
              } else {
                let newarr = []
                for (let i = 1; i < item.UpgradeListAnd.length; i++) {
                  newarr.push(`或者完成以下所有条件可升级：${item.UpgradeListAnd[i]}`)
                }
                item.rules = item.UpgradeListOr && item.UpgradeListOr.length > 0 ? [`或者完成以下所有条件可升级：${item.UpgradeListAnd[0]}`, ...newarr] : [`完成以下所有条件可升级：${item.UpgradeListAnd[0]}`, ...newarr]
              }
            }
            return item
          })
          //缓存全量规则，按卡名索引，供 computeRules 使用
          self.cardRules = cardRules
          self.computeRules(self.data.selectedIndex)
        },
      }
      )
    },
    //根据 swiper 选中下标计算卡级说明（升降级规则）
    computeRules (selIdx) {
      const cardList = this.data.cardList
      if (!cardList.length || !this.cardRules) return
      const selectedCard = cardList[selIdx]
      const nextCard = cardList[selIdx + 1]
      const selectedName = selectedCard ? selectedCard.Title : ''
      const nextName = nextCard ? nextCard.Title : ''
      const findRule = (name) => this.cardRules.filter(item => item.MemberCardName == name)[0]
      const nextRules = nextCard ? findRule(nextName) : null   //升级规则取下一卡
      const oldRules = findRule(selectedName)                   //降级规则取当前选中卡
      const currentRules = {}
      //非最高卡：展示升级规则
      if (nextCard) {
        currentRules.UpgradeListOrStr = nextRules?.UpgradeListOr && nextRules.UpgradeListOr.length > 0 ? nextRules.UpgradeListOr.join(' ') : ''
      }
      //非最低卡：展示降级规则
      if (selIdx > 0) {
        currentRules.DownGradeList = oldRules?.DownGradeList || []
        currentRules.DownGradeListStr = currentRules.DownGradeList.join('。')
      }
      this.setData({
        currentRules,
        selectedCardName: selectedName,
        selectedNextCardName: nextName,
      })
    },
    async getCurrentMall () {
      // const mallInfoList = getApp().globalData.mallInfoList
      // let mallName = ''
      // const { mallId } = getApp().globalData
      // for (let i = 0; i < mallInfoList.length; i++) {
      //   const item = mallInfoList[i]
      //   for (let j = 0; j < item.Mall.length; j++) {
      //     const child = item.Mall[j]
      //     if (child.MallId == mallId) {
      //       mallName = child.MallName
      //       break
      //     }
      //   }
      // }
      // this.setData({
      //   mallName,
      // })
      const {m,d} = await common.invokeAPI(`${apiHomeDomain}/Mall/Get`,{ID: getApp().globalData.mallId})
      if(m === 1){
        this.setData({
          mallName:d.Name,
        })
      }
    },
    //获取升降级规则
    getMemberGradeSetting () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMemberGradeSetting`, postData, {
        successCallback: (res) => {
          if (res.d != null) {
            let result = res.d
            let privilegeData = this.data.privilegeData
            switch (result.StrategyType) {
            case 0:
              privilegeData.raidersUrl = ''
              break
            case 1:
              privilegeData.raidersUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
              break
            case 2:
              privilegeData.raidersUrl = result.StrategyURL
              break
            }
            this.setData({
              privilegeData,
            })
          }
        },
        errorCallback: function (res) {
          // that.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //获取会员等级
    async getMemberRaidersCard () {
      let self = this
      const res = await common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2`, { MallID: getApp().globalData.mallId })
      if (res.m == 1 && res.d.bizCode == 1) {
        let result = res.d.data
        let LevelList = result.MemberCardConfigs
        let userData = self.data.userData
        let curLevel
        let maxLevel

        if (result.MemberCardConfigId != null) {
          //该用户已开卡

          //当前会员等级
          curLevel = LevelList.find(item => {
            return item.ID === result.MemberCardConfigId
          })
          let cardLevels = LevelList.map(item => {
            return item.CardLevel
          })
          let maxCardLevel = Math.max(...cardLevels)

          maxLevel = LevelList.find(item => {
            return item.CardLevel == maxCardLevel
          })
          //当前等级&下一个会员等级
          userData.curCardName = result.MemberCardName
          userData.nextCardName = result.NextMemberCardName ? result.NextMemberCardName : ''
          userData.curCardPhoto = common.formatImgUrl(curLevel.Photo, 630, 370, 1, 100, '_raw')
          userData.memberCardConfigId = result.MemberCardConfigId
          if (userData.curCardName.includes('优享')) {
            userData.cardBg = 'https://i1-bms.cmsk1979.com/sp_mall/7eqal576-289e-446f-8460-5a1810e63f53.png'
          }
          if (userData.curCardName.includes('白银')) {
            userData.cardBg = 'https://i1-bms.cmsk1979.com/sp_mall/7fq4lf81-506b-4679-a6f2-da906e2146dd.png'
          }
          if (userData.curCardName.includes('黄金')) {
            userData.cardBg = 'https://i1-bms.cmsk1979.com/sp_mall/73q8lb75-7a2e-4bfe-94e0-efc19587f850.png'
          }
          if (userData.curCardName.includes('白金')) {
            userData.cardBg = 'https://i1-bms.cmsk1979.com/sp_mall/78qflc0a-a666-46a3-82aa-0835854150d2.png'
          }


          //升级到下一个等级条件：在 getMallCardUpCondition 中统一取值（GradeConditionList.ConditionNumberValue）
          self.getMallCardUpCondition()

        } else {
          //该用户未开卡
          userData.curCardPhoto = 'https://i1-bms.cmsk1979.com/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677_630x370_1_0_100.png'
          userData.curCardName = null
        }
        self.setData({
          userData,
          curLevel,
          //未开卡时给一个最低卡级兜底，避免 wxml 中 curLevel.CardLevel 取值报错
          maxCardLevel: curLevel ? Math.max(...LevelList.map(i => i.CardLevel)) : 0,
          //用户当前卡是否为最高卡（最高卡无下一级，不展示卡面升级进度条）
          isMaxCard: curLevel ? curLevel.CardLevel >= Math.max(...LevelList.map(i => i.CardLevel)) : false,
        }, () => {
          // this.getMemberCustomData()
        })

        //权益列表改为在 fetchAllPrivileges 中按卡级统一拉取并缓存
      }
    },
    getMallCardUpCondition () {
      let self = this
      return new Promise((resolve) => {
        const handleRes = (res) => {
          const result = res.d
          const isGraded = result.IsGraded
          //是否最高卡：与进度条数据同源判定，有下一级卡名即非最高卡（避免与 getMemberRaidersCard 跨接口不一致）
          const isMaxCard = !result.NextMemberCardName
          //保级条件（最低卡级无保级要求时为空数组）
          const gradingList = result.GradingGradeConditionList || []
          const hasGradingCondition = gradingList.length > 0
          //取进度最低（最不满足）的条件作为展示
          const condItem = hasGradingCondition
            ? gradingList.reduce((min, cur) => (cur.ProgressRate || 0) < (min.ProgressRate || 0) ? cur : min, gradingList[0])
            : {}
          //needValue 为保级还差金额 = 门槛 - 当前消费，封顶 0
          let needValue = parseFloat(self.preciseSub(condItem.ConditionNumberValue || 0, condItem.CurrentValue || 0))
          if (needValue < 0) needValue = 0
          //升级条件：今日消费 / 本财年消费（"再消费X元" = 门槛 ConditionNumberValue - 当前消费 CurrentValue，封顶 0）
          const gradeList = result.GradeConditionList || []
          const todayCond = gradeList.find(i => i.ConditionTitle.includes('今日') || i.ConditionTitle.includes('当天') || i.ConditionTitle.includes('当日'))
          const yearCond = gradeList.find(i => i.ConditionTitle.includes('财年') || i.ConditionTitle.includes('年度'))
          const todayValue = todayCond ? self.clampNeed(todayCond) : ''
          const yearValue = yearCond ? self.clampNeed(yearCond) : ''
          //卡面进度条：优先本财年条件，其次今日；ProgressRate 接口本身就是 0-100 的百分比，直接用并封顶 100
          const upCond = yearCond || todayCond || null
          let progress = 0
          if (upCond && upCond.ProgressRate) {
            progress = Math.min(Math.round(upCond.ProgressRate), 100)
          }
          //还需多少荟豆成长值可升级 = 门槛 - 当前值，封顶 0；优先本财年，其次今日
          const needGrowth = upCond ? self.clampNeed(upCond) : ''
          self.setData({
            isMaxCard,
            maintainData: {
              isGraded,
              hasGradingCondition,
              currentValue: condItem.CurrentValue || '0',
              needValue,
            },
            upgradeCondData: {
              todayValue,
              yearValue,
              progress,
              needGrowth,
            },
          }, resolve)
        }
        common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpConditionZsskCustomization`, { MallID: getApp().globalData.mallId }, {
          successCallback: handleRes,
          errorCallback: function () {
            resolve()
          },
        })
      })
    },

    preciseSub (num1, num2) {
      var r1, r2, m, n
      try { r1 = num1.toString().split('.')[1].length } catch (e) { r1 = 0 }
      try { r2 = num2.toString().split('.')[1].length } catch (e) { r2 = 0 }
      m = Math.pow(10, Math.max(r1, r2))
      n = (r1 >= r2) ? r1 : r2
      return ((num1 * m - num2 * m) / m).toFixed(n)
    },
    //升级"再消费X元" = 门槛 ConditionNumberValue - 当前消费 CurrentValue，封顶 0
    clampNeed (condItem) {
      let need = parseFloat(this.preciseSub(condItem.ConditionNumberValue || 0, condItem.CurrentValue || 0))
      if (need < 0) need = 0
      return need
    },
    //获取某卡级权益列表（返回 Promise）
    getUserPrivilege (MemberCardConfigID) {
      let postData = {
        MallID: getApp().globalData.mallId,
        MemberCardConfigID: MemberCardConfigID,
      }
      return new Promise((resolve) => {
        common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getAvailablePrivileges`, postData, {
          successCallback: function (res) {
            if (res.m == 1 && res.d.bizCode == 1) {
              let result = res.d.data
              if (result && result.length > 0) {
                result.map(item => {
                  item.MemberId = MemberCardConfigID
                  item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 150, 150, 1, 100, '_raw') : 'https://i1-bms.cmsk1979.com/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                })
                resolve(result)
              } else {
                resolve([])
              }
            } else {
              resolve([])
            }
          },
          errorCallback: function () {
            resolve([])
          },
        })
      })
    },
    //跳转权益详情（选中卡高于用户当前卡时禁止跳转）
    goPriviDetail (e) {
      let id = e.currentTarget.dataset.id
      let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
      let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
      common.goRoutePage(prividetailUrl)

    },
  })
)
