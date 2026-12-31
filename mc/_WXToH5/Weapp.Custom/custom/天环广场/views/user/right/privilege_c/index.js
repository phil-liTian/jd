// views/user/right/privilege/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    privilegeData: {
      //会员等级列表
      LevelList: [],
      //权益列表
      MemberPrivilegeList: [],
      //升级攻略地址
      raidersUrl: getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/Right/Raiders",
      //是否显示升级条件
      isShowTip: false,
      //展示风格
      MemberPrivilegeStyle: {},
      //风格1权益列表内容高度
      pinnerClass: '',
      //自定义展示风格数据
      cusStyle: {},
      //升降级开关
      IsAutoUpgrade: false,
    },

    //用户信息
    userData: {},
    //是否开卡状态
    isOcard: true,
    //是否显示开卡提示语
    isShowOtip: false,

    processData: {
      //升级到下一级进度
      propercent: 0,
      //升级到下一级条件
      upcondition: '',
      //进度条宽度
      progressWh: '',
      //当前进度
      cpercent: 0,
      //向左滚动距离
      scrollLeft: 0,
    },

    //当前会员等级
    curLevel: 0,
    //当前点击等级索引
    currenttab: '',
    //当前swiper等级索引
    currentswiper: '',
    //可滑动swiper的当前等级索引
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
  onLoad() {
    this.getUserAndMallCard();
    this._getCardUpCondition()
    this.getMemberRaidersCard();
  },

  //获取会员的头像信息
  getUserAndMallCard: function () {
    if (!common.isLogin()) {
      return
    }
    let self = this
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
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
            userData
          })
        }
      }
    })
  },
  _addYear (t) {
    const date = new Date(t)
    const year = date.getFullYear() + 1
    const month = date.getMonth() + 1
    const day = date.getDate()-1
    return year + '年' + month + '月' + day +'日'
  },
 async  _getCardUpCondition () {
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    var params = {
      MallId: getApp().globalData.mallId,
    }
    const res = await common.invokeAPI(`${this.domain}api/custom/common/GetUserAndMallCard`, params)
    let RegisterTime = common.dateFormat(res.d.RegisterTime, 'yyyy/M/d')
    console.log('RegisterTime',RegisterTime)
    // 加上一年
    this._addYear(RegisterTime)
    const regiTime = this._addYear(RegisterTime)
    console.log('regiTime',regiTime)

    common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMallCardUpCondition`,postData,{
      successCallback:res => {
        let condition = res.d;
        console.log('IsCardAutoUpgrade',condition.IsCardAutoUpgrade)
        let GradeConditionList = condition.GradeConditionList
        let GradingGradeConditionList = condition.GradingGradeConditionList
         //默认优先展示升级数
         if (GradeConditionList && GradeConditionList.length > 0) {
          for (const item of GradeConditionList) {
            item.ConditionTitle = item.ConditionTitle.replace(/消费/g,'')
          }
          this.docondition(GradeConditionList);
          condition.ConditionList = GradeConditionList
        }  

          //降级规则
          if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
            this.docondition(GradingGradeConditionList);
            condition.GradingGradeConditionList = GradingGradeConditionList
          }
          //卡等级变更时间
          if (!common.isNullOrEmpty(condition)) {
            if (condition.GradeChangeTime) {
              const GradeChangeTime = this._addYear(condition.GradeChangeTime.replace(/-/g,'/'))
              condition.GradeChangeTime = GradeChangeTime;
            } else {
              condition.GradeChangeTime  = regiTime
            }
          }
          this.setData({
            condition
          })
          console.log('Condition',this.data.condition)
      }
    })
  },
  docondition(data) {
    data.forEach((item, i) => {
      //截取数字部分
      let m = item.ConditionValue.replace(/[^0-9]/ig, "")
      item.number = m

      let a = item.ConditionValue.indexOf(m)
      let b = m.length

      //截取单位
      let start = a + b
      let u = item.ConditionValue.substring(start)
      item.unit = u

      //进度太小了画不出来
      let l = (item.ProgressRate / 360) * 100
      item.ProgressRate = (2 > l && l != 0) ? 1.5 : l
    })
  },
  //获取会员等级
  async getMemberRaidersCard() {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      templateName: '天环广场个人中心会员卡',
    }
    const res = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData)
    const module = res.d.data.filter(ele => ele.moduleId === 'module1');
    const elementList = module[0].elementList

    common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle', { MallID: getApp().globalData.mallId }, {
      successCallback: (res) => {
        if (res.m == 1 && res.d.bizCode == 1) {
          let result = res.d.data
          let LevelList = result.MemberCardConfigs;
          let privilegeData = self.data.privilegeData
          let processData = self.data.processData
          let userData = self.data.userData
          for (const item of LevelList) {
            for (const ele of elementList) {
              if (item.CardLevel == ele.property.module1ele1.value) {
                 item.Photo = ele.property.module1ele2.value
              }
            }
          }
          if (result.MemberCardConfigId != null) {
            //该用户已开卡

            //当前会员等级
            let curLevel = LevelList.findIndex(item => {
              return item.ID === result.MemberCardConfigId
            })

            //当前等级&下一个会员等级
            userData.curCardName = result.MemberCardName
            userData.nextCardName = result.NextMemberCardName
            userData.swiperCardName = result.MemberCardName
            userData.MemberCardConfigId = result.MemberCardConfigId

            //当前卡等级进度
            let cpercent = (curLevel / (LevelList.length - 1)) * 100

            //升级到下一个等级条件
            if (result.GradeConditionList && result.GradeConditionList.length > 0) {
              let narr = result.GradeConditionList.map(item => {
                return (item.ConditionTitle + item.ConditionValue)
              })
              console.log('narr',narr)
              processData.upcondition = narr

              //风格2进度条进度，取多个升级条件中数值最大的
              let rarr = result.GradeConditionList.map(item => {
                return item.ProgressRate
              })
              let maxcondition = Math.max(...rarr)
              processData.propercent = (maxcondition / 360) * 100

            }

            //进度条长度
            let Levelwh = (LevelList.length - 1) * 250 - 10

            //定位到当前等级所需滑动距离
            const vt = wx.getSystemInfoSync().windowWidth / 375
            let scrollLeft = 125 * (curLevel - 1) * vt

            //处理会员卡图片
            LevelList.map((item) => {
              item.Photo = common.formatImgUrl(item.Photo, 360, 523, 1, 100, '_raw')
            })

            //当前等级会员卡
            userData.curCardPhoto = LevelList[curLevel].Photo

            //获取风格2中swiper的可滑动数据和不可滑动数据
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
            self.getUserPrivilege(result.MemberCardConfigId);
          } else {
            //该用户未开卡
            let curLevelSwiper = self.data.curLevelSwiper
            let str = {
              CardLevel: 0,
              ID: null,
              Photo: "https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png",
              Title: "非会员"
            }
            LevelList.unshift(str)
            self.setData({
              isOcard: false
            })
            userData.curCardName = "非会员"
            userData.swiperCardName = "非"
            userData.worddif = '基础'
            userData.curCardPhoto = 'https://i1.mallcoo.cn/sp_mall/7427e507-66d0-4c13-88a5-81b71c609677.png'

            //进度条长度
            processData.progressWh = (LevelList.length - 1) * 250

            //风格2可滑动部分数据
            privilegeData.disabledLevelList = str
            privilegeData.swiperLevelList = LevelList.slice(curLevelSwiper, LevelList.length)

            //非会员等级获取权益列表参数传0
            self.getUserPrivilege(0);
          }

          //风格1下会员权益列表显示高度
          privilegeData.pinnerClass = self.data.isOcard ? 'pinnerHgt1' : 'pinnerHgt2'

          //处理会员卡图片
          LevelList.map((item) => {
            item.Photo = common.formatImgUrl(item.Photo, 437, 265, 1, 100, '_raw')
          })

          //升降级开关
          privilegeData.IsAutoUpgrade = result.IsAutoUpgrade

          //处理配置风格样式 背景||背景色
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
    })
  },

  //获取会员权益列表
  getUserPrivilege(MemberCardConfigID) {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      MemberCardConfigID: MemberCardConfigID,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getAvailablePrivileges', postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          let privilegeData = self.data.privilegeData
          let userData = self.data.userData
          //已开卡才有权益数据
          if (res.d.bizCode == 1) {
            let result = res.d.data;
            if (result.length > 0) {
              result.map(item => {
                item.IconUrl = item.IconUrl ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                item.MemberId = MemberCardConfigID
              })
              privilegeData.MemberPrivilegeList = result
            } else {
              privilegeData.MemberPrivilegeList = null
            }

            //非会员等级且没有权益时不显示
            userData.isShowTit = !self.data.isOcard && privilegeData.MemberPrivilegeList == null ? false : true
          }
          self.setData({
            privilegeData,
            userData
          })
        }
      }
    })
  },

  //跳转权益详情
  goPriviDetail(e) {
    let id = e.currentTarget.dataset.index
    let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
    let privilegeData = this.data.privilegeData

    const Style = privilegeData.MemberPrivilegeStyle
    let a = (Style == null || (Style != null && Style.StyleType == 1)) && this.data.currenttab <= this.data.curLevel
    let b = (Style !== null && Style.StyleType == 2) && this.data.currentswiper <= this.data.curLevelSwiper
    //如果是未达到的会员等级 权益置灰 无法跳转
    if (a || b) {
      let prividetailUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${MemberCardConfigID}`
      common.goRoutePage(prividetailUrl);
    }
  },

  //风格1进度条切换等级
  checklevel(e) {
    let curidx = e.currentTarget.dataset.index
    let curLevel = this.data.curLevel
    let privilegeData = this.data.privilegeData
    let MemberCardConfigID = privilegeData.LevelList[curidx].ID ? privilegeData.LevelList[curidx].ID : 0
    let processData = this.data.processData
    let isShowOtip = this.data.isShowOtip
    //如果点击等级小于当前等级 则不能点击
    if (curidx < curLevel) return false

    //如果点击等级大于会员当前等级则显示升级文案
    privilegeData.isShowTip = (curidx == curLevel + 1) && this.data.isOcard ? true : false

    //进度条滑动距离
    const vt = wx.getSystemInfoSync().windowWidth / 375
    processData.scrollLeft = 125 * (curidx - 1) * vt

    //显示是否开卡提示语
    isShowOtip = privilegeData.LevelList[curLevel].ID == null && curidx > curLevel ? true : false

    this.setData({
      privilegeData,
      processData,
      isShowOtip,
      currenttab: curidx
    })

    //当前点击等级对应的权益列表
    this.getUserPrivilege(MemberCardConfigID);
  },

  //风格2切换会员卡
  swiperChange(e) {
    let self = this;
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
    //获取对应权益列表
    self.getUserPrivilege(MemberCardConfigID);
  },

  //跳转开卡页
  gotoObc() {
    var local = this.domain + "a/user/" + getApp().globalData.mallId + "/Right/Privilege"
    var url = this.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(local);
    common.goRoutePage(url);
  },

  onShow() {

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

  }
})
)