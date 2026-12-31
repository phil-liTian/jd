// views/user/right/privilege/index.js
const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')
const api = require('../../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      privilegeData: {
        // 会员等级列表
        LevelList: [],
        // 权益列表
        MemberPrivilegeList: [],
        // 渲染的权益列表
        RenderMemberPrivilegeList: [],
        // 权益列表当前轮博
        MemberPrivilegeCurr: 0,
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
      // 是否开卡状态
      isOcard: true,
      // 是否显示开卡提示语
      isShowOtip: false,

      processData: {
        // 升级到下一级进度
        propercent: 0,
        // 升级到下一级条件
        upcondition: '',
        // 进度条宽度
        progressWh: '',
        // 当前进度
        cpercent: 0,
        // 向左滚动距离
        scrollLeft: 0,
      },

      // 当前会员等级
      curLevel: 0,
      // 当前点击等级索引
      currenttab: '',
      // 当前swiper等级索引
      currentswiper: '',
      // 可滑动swiper的当前等级索引
      curLevelSwiper: 0,
      subscribeMessageConfig: [
        {
          msgkey: 204,
          template: null,
        },
      ],
      // 当前会员卡有效期
      cardEndTime: '',

      // 优惠列表地址
      promotionUrl: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2&cateID=-1&subCateID=-1`,
      // 优惠列表数据
      promotionData: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      this.getUserAndMallCard()
      this.getMemberRaidersCard()
      this.getCurrentPromotionData()
      this.getDemotionRuleList()
    },

    /**
     * formatResultData
     */
    formatResultData: function (result) {
      result.forEach(function (item) {
        item.hrefUrl = `${`${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}`}/promotion/detail?id=${item.PromotionID}`

        // 图片大小
        item.imgUrl = common.formatImgUrl(item.Img, 176, 176, 1, 80)

        // 活动时间
        item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
      })

      return result
    },

    /**
     * 获取满足当用用户会员等级条件的正常活动优惠数据
     */
    getCurrentPromotionData: function () {
      var that = this
      const globalData = getApp().globalData
      const conf = { develop: '-t', pre: '-p', production: '' }
      let env = ''
      if (globalData.domain.includes('m.mallcoo.cn')) {
        env = 'production'
      } else if (globalData.domain.includes('m-t')) {
        env = 'develop'
      } else if (globalData.domain.includes('-p')) {
        env = 'pre'
      }
      var postData = {
        MallId: getApp().globalData.mallId,
        pageSize: 6,
      }
      common.invokeAPI(`https://huiapi${conf[env]}.mallcoo.cn/Customized/GetXHPromotionList?_type=3`, postData, {
        successCallback: function (res) {
          if (res.d != null && res.d.length != 0) {
            var result = res.d // 数据
            const promotionData = that.formatResultData(result)
            that.setData({
              promotionData,
            })
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    // 获取当前会员卡有效期
    getDemotionRuleList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/QueryMemberDemotionConditionAsync`, postData, {
        successCallback: function (res) {
          let result = res.d
          if (res.d != null) {
            self.setData({
              cardEndTime: common.dateFormat(result.EndTime, 'yyyy.M.d'),
            })
          }
        },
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
              userData.Avatar =
                getApp().globalData.domain_dynamicImagePath +
                result.Avatar.replace(/\//g, '')
                  .replace(/sp_mall/g, 'sp_mall/')
                  .replace(/mc/g, 'mc/')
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

    // 获取会员等级
    getMemberRaidersCard () {
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res.m == 1 && res.d.bizCode == 1) {
              let result = res.d.data
              let LevelList = result.MemberCardConfigs
              let privilegeData = self.data.privilegeData
              let processData = self.data.processData
              let userData = self.data.userData

              if (result.MemberCardConfigId != null) {
                // 该用户已开卡

                // 当前会员等级
                let curLevel = LevelList.findIndex(item => {
                  return item.ID === result.MemberCardConfigId
                })

                // 当前等级&下一个会员等级
                userData.curCardName = result.MemberCardName
                userData.nextCardName = result.NextMemberCardName
                userData.swiperCardName = result.MemberCardName
                userData.MemberCardConfigId = result.MemberCardConfigId

                // 当前卡等级进度
                let cpercent = (curLevel / (LevelList.length - 1)) * 100

                // 升级到下一个等级条件
                if (result.GradeConditionList && result.GradeConditionList.length > 0) {
                  let narr = result.GradeConditionList.map(item => {
                    return item.ConditionTitle + item.ConditionValue
                  })

                  // GradeConditionType 1：或 2：且
                  if (result.GradeConditionType == 2) {
                    // 且关系：风格2进度条进度，分成n个100%的进度（各部分按照百分比显示）
                    const ncondition = []
                    result.GradeConditionList.map(item => {
                      ncondition.push((item.ProgressRate / 360) * 100)
                    })
                    processData.ncondition = ncondition
                    let sum = 0
                    processData.ncondition.forEach(item => {
                      sum = sum + item
                    })
                    processData.propercent = (sum / 300) * 100
                    processData.upcondition = narr.join(' 且 ')
                    processData.procondition = narr.join(' 且 ')
                  } else {
                    // 或关系：风格2进度条进度，取多个升级条件中数值最大的,条件也对应进度最大的那个值
                    let rarr = result.GradeConditionList.map(item => {
                      return item.ProgressRate
                    })
                    let maxcondition = Math.max(...rarr)
                    let proIndex = result.GradeConditionList.findIndex(item => {
                      return item.ProgressRate == maxcondition
                    })
                    processData.propercent = (maxcondition / 360) * 100
                    processData.upcondition = narr.join(' 或 ')
                    processData.procondition = narr[proIndex]
                  }
                }

                // 进度条长度
                let Levelwh = (LevelList.length - 1) * 250 - 10

                // 定位到当前等级所需滑动距离
                const vt = wx.getSystemInfoSync().windowWidth / 375
                let scrollLeft = 125 * (curLevel - 1) * vt

                // 处理会员卡图片
                LevelList.map(item => {
                  item.Photo = common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
                })

                // 当前等级会员卡
                userData.curCardPhoto = LevelList[curLevel].Photo

                // 获取风格2中swiper的可滑动数据和不可滑动数据
                let arr = LevelList.slice(0, curLevel)
                privilegeData.disabledLevelList = arr[arr.length - 1]
                privilegeData.swiperLevelList = LevelList.slice(curLevel, LevelList.length)

                privilegeData.LevelList = LevelList
                processData.scrollLeft = scrollLeft
                processData.cpercent = cpercent
                processData.progressWh = Levelwh

                self.setData({
                  privilegeData,
                  curLevel,
                  currenttab: curLevel,
                  currentswiper: 0,
                  processData,
                })
                userData.worddif = '专属'
                self.getUserPrivilege(result.MemberCardConfigId)
              } else {
                // 该用户未开卡
                let curLevelSwiper = self.data.curLevelSwiper
                let str = {
                  CardLevel: 0,
                  ID: null,
                  Photo: 'https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png',
                  Title: '非会员',
                }
                LevelList.unshift(str)
                self.setData({
                  isOcard: false,
                })
                userData.curCardName = '非会员'
                userData.swiperCardName = '非'
                userData.worddif = '基础'
                userData.curCardPhoto = 'https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png'

                // 进度条长度
                processData.progressWh = (LevelList.length - 1) * 250

                // 风格2可滑动部分数据
                privilegeData.disabledLevelList = str
                privilegeData.swiperLevelList = LevelList.slice(curLevelSwiper, LevelList.length)

                // 非会员等级获取权益列表参数传0
                self.getUserPrivilege(0)
              }

              // 风格1下会员权益列表显示高度
              privilegeData.pinnerClass = self.data.isOcard ? 'pinnerHgt1' : 'pinnerHgt2'

              // 处理会员卡图片
              LevelList.map(item => {
                item.Photo = common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
              })

              // 升降级开关
              privilegeData.IsAutoUpgrade = result.IsAutoUpgrade

              // 处理配置风格样式 背景||背景色
              let rStyle = result.MemberPrivilegeStyle
              if (rStyle) {
                if (rStyle.StyleType == 1) {
                  rStyle.BgImageUrl = rStyle.BgImageUrl ? common.formatImgUrl(rStyle.BgImageUrl, 750, 658, 1, 100, '_raw') : null
                } else {
                  rStyle.BgImageUrl = rStyle.BgImageUrl ? common.formatImgUrl(rStyle.BgImageUrl, 750, 406, 1, 100, '_raw') : null
                }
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
        }
      )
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
                  item.IconUrl = item.IconUrl
                    ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw')
                    : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                  item.MemberId = MemberCardConfigID
                })
                // result = MemberCardConfigID !== 573 ? result
                //   .concat(result)
                //   .concat(result) : result
                privilegeData.MemberPrivilegeList = result
                // 渲染的权益列表
                privilegeData.RenderMemberPrivilegeList = self.chunkArray(result, 8)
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

    chunkArray (array, chunkSize) {
      return array.reduce((acc, value, index) => {
        if (index % chunkSize === 0) {
          acc.push([])
        }
        acc[acc.length - 1].push(value)
        return acc
      }, [])
    },

    // 跳转权益详情
    goPriviDetail (e) {
      let id = e.currentTarget.dataset.index
      let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
      let privilegeData = this.data.privilegeData

      const Style = privilegeData.MemberPrivilegeStyle
      let a = (Style == null || (Style != null && Style.StyleType == 1)) && this.data.currenttab <= this.data.curLevel
      let b = Style !== null && Style.StyleType == 2 && this.data.currentswiper <= this.data.curLevelSwiper
      // 如果是未达到的会员等级 权益置灰 无法跳转
      if (a || b) {
        let prividetailUrl = `${getApp().globalData.domain}a/user/${
          getApp().globalData.mallId
        }/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
        common.goRoutePage(prividetailUrl)
      }
    },

    // 风格1进度条切换等级
    checklevel (e) {
      let curidx = e.currentTarget.dataset.index
      let curLevel = this.data.curLevel
      let privilegeData = this.data.privilegeData
      let MemberCardConfigID = privilegeData.LevelList[curidx].ID ? privilegeData.LevelList[curidx].ID : 0
      let processData = this.data.processData
      let isShowOtip = this.data.isShowOtip
      // 如果点击等级小于当前等级 则不能点击
      if (curidx < curLevel) return false

      // 如果点击等级大于会员当前等级则显示升级文案
      privilegeData.isShowTip = curidx == curLevel + 1 && this.data.isOcard ? true : false

      // 进度条滑动距离
      const vt = wx.getSystemInfoSync().windowWidth / 375
      processData.scrollLeft = 125 * (curidx - 1) * vt

      // 显示是否开卡提示语
      isShowOtip = privilegeData.LevelList[curLevel].ID == null && curidx > curLevel ? true : false

      this.setData({
        privilegeData,
        processData,
        isShowOtip,
        currenttab: curidx,
      })

      // 当前点击等级对应的权益列表
      this.getUserPrivilege(MemberCardConfigID)
    },

    // 风格2切换会员卡
    swiperChange (e) {
      let self = this
      let curidx = e.detail.current
      let isOcard = self.data.isOcard
      let userData = self.data.userData
      let swiperLevelList = self.data.privilegeData.swiperLevelList

      let MemberCardConfigID = swiperLevelList[curidx].ID ? swiperLevelList[curidx].ID : 0
      userData.swiperCardName = !isOcard && curidx == 0 ? '非' : swiperLevelList[curidx].Title
      userData.worddif = !isOcard && curidx == 0 ? '基础' : '专属'
      self.setData({
        currentswiper: curidx,
        userData,
        MemberPrivilegeCurr: 0,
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

    onShow () {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
  })
)
