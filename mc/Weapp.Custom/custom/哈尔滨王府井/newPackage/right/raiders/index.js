// views/user/right/raiders/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // 切换tab
    curtab: 0,
    tabs: ['升级', '保级'],
    relegation: {
      // 当前卡等级
      CardTitle: '',
      // 升降级规则
      ruleList: [],
    },
    // 升级条件
    condition: {},
    // 是否显示tab
    isshowtab: false,
    // swiper
    currentIndex: 0,
    // 升级条件个数
    laynum: null,
    // 是否第一次绘制
    isfirst: true,
    showpage:false,
    toNextLevelNeedDayConsumeAmount:0,  // 当日消费还差
    toNextlevelGrowth:0,   // 年度成长值还差
    growthResult:{},  
    saveLevelGrowth:0,  // 年度成长值保级还差
    MCGradeChangeRuleList:[{
      MemberCardName:'VIP银卡',
      MemberCardPhoto:'https://i1.mallcoo.cn/sp_mall/70a9x23e-52ae-4d3e-91b0-2d8315c78a09_710x420_1_0_100.jpg',
      UpgradeListOr:['当日消费满5000成长值或本财年累计成长值满10000'],
      DownGradeList:['VIP银卡本财年累计成长值不满8000，降级为VIP卡'],
    },{
      MemberCardName:'VIP金卡',
      MemberCardPhoto:'https://i1.mallcoo.cn/sp_mall/74a0x9d5-d00b-47af-8cbb-67003704d29e_710x420_1_0_100.jpg',
      UpgradeListOr:['当日消费满10000成长值或本财年累计成长值满30000'],
      DownGradeList:['VIP金卡本财年累计成长值不满20000，降级为VIP银卡'],
    },{
      MemberCardName:'VIP白金卡',
      MemberCardPhoto:'https://i1.mallcoo.cn/sp_mall/79a3x418-aed4-42bb-be6b-3d313829aa93_710x420_1_0_100.jpg',
      UpgradeListOr:['当日消费满30000成长值或本财年累计成长值满80000'],
      DownGradeList:['VIP白金卡本财年累计成长值不满50000，降级为 VIP金卡'],
    },{
      MemberCardName:'VIP钻石卡',
      MemberCardPhoto:'https://i1.mallcoo.cn/sp_mall/70abx0bb-235b-4829-ac4e-f3ec4a6c39cf_710x420_1_0_100.jpg',
      UpgradeListOr:['本财年累计成长值满300000'],
      DownGradeList:['VIP钻石卡本财年累计成长值不满200000，降级为 VIP白金卡'],
    }],
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    this.getUserAndMallCard()
  },

  // 判断用户是否开卡
  getUserAndMallCard () {
    let self = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d !== null) {
          let info = res.d
          if (info.SyncState != 2) {
            var redirect = self.pageUrl
            var obcUrl = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
            common.goRoutePage(obcUrl, 'redirectTo')
          } else {
            let relegation = self.data.relegation
            relegation.CardTitle = res.d.CardTitle
            self.getGradeChangeRuleList()
            self.getMallCardUpCondition()

            self.setData({
              relegation,
            })
          }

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

  // 绘制圆形进度条方法
  run (id, c, w, h, gradient1, gradient2, idx, pageidx) {
    let that = this
    var num = (2 * Math.PI / 100 * c) - 0.5 * Math.PI

    // 设置渐变
    let ctx2 = that.data.ctx2
    var gradient = ctx2.createLinearGradient(200, 100, 100, 200)
    gradient.addColorStop('0', gradient1)
    gradient.addColorStop('1', gradient2)

    // 会员圆环进度条
    ctx2.setLineWidth(8.1)
    ctx2.setStrokeStyle(gradient)
    ctx2.setLineCap('round')
    ctx2.beginPath()
    ctx2.arc(w, h, w - 4, -0.5 * Math.PI, num)
    ctx2.stroke()

    // 将canvas转为img
    ctx2.draw(false, () => {
      wx.canvasToTempFilePath({
        canvasId: id,
        success: (res) => {
          const cnum = idx % 6
          const cpage = pageidx
          that.setData({
            [`condition.LayerConditionList[${cpage}][${cnum}].canvasUrl`]: res.tempFilePath,
            showPage:true,
          })
          console.log('---------------tempFilePath', res.tempFilePath)

        },
      })
    })
  },

  /**
   * id----------------canvas画板id
   * time--------------画图动画执行的时间  
   */
  draw (id, percent, animTime, gradient1, gradient2, i, pageidx) {
    var that = this
    const ctx2 = wx.createCanvasContext(id, that)
    if (percent == 0) return
    that.setData({
      ctx2,
    })
    var time = animTime / percent
    wx.createSelectorQuery().select(`#${id}`).boundingClientRect((rect) => { // 监听canvas的宽高
      var w = parseInt(rect.width / 2) // 获取canvas宽的的一半
      var h = parseInt(rect.height / 2) // 获取canvas高的一半，
      that.run(id, percent, w, h, gradient1, gradient2, i, pageidx)
    }).exec()
  },



  // 升降级规则
  getGradeChangeRuleList () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetGradeChangeRuleListV2`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        let ruleList = res.d
        let relegation = self.data.relegation
        ruleList.MCGradeChangeRuleList.map((item) => {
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
        })
        relegation.ruleList = ruleList
        setTimeout(() => {
          self.setData({
            relegation,
          })
        }, 1000)
      },
    }
    )
  },

  // 数组分组适配滚屏数据/6个一组
  grouparr (data, num) {
    let result = []
    for (let i = 0; i < data.length; i += num) {
      result.push(data.slice(i, i + num))
    }
    return result
  },



  // 升级到下一个等级条件
  async getMallCardUpCondition () {
    let self = this
    const params = {
      MallID: getApp().globalData.mallId,
    }
    const growthData = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/HEBWFJ/getupgrade`,params)
    console.log('growthData',growthData)
    const growthResult = growthData.d.data
    const memberInfo = growthResult.memberInfo
    // 当日消费还差 升级
    const toNextLevelNeedDayConsumeAmount = growthResult.toNextLevelNeedDayConsumeAmount

    // 本年度成长值还差 升级

    const toNextlevelGrowth = parseInt(growthResult.nextLevelNeedsGrowth - growthResult.yearGrowth)

    // 本年度成长值还差 保级

    const saveLevelGrowth = parseInt(growthResult.remainCurrentLevelNeedGrowth - growthResult.yearGrowth)
    this.setData({
      toNextLevelNeedDayConsumeAmount,
      toNextlevelGrowth,
      growthResult,
      saveLevelGrowth,
    })
    const conds = []
     // 今日消费进度
     const todayPro = {
      ConditionNumberValue: growthResult.toNextLevelNeedDayConsumeAmount + growthResult.todayConsumeAmount,
      ConditionTitle: '当日消费的升级进度',
      ConditionValue:`还需${growthResult.toNextLevelNeedDayConsumeAmount}成长值`,
      CurrentValue: growthResult.todayConsumeAmount,
      ProgressRate: growthResult.todayConsumeAmount / (growthResult.toNextLevelNeedDayConsumeAmount + growthResult.todayConsumeAmount) * 360,
    }

    // 年度成长值进度
    const yearPro = {
      ConditionNumberValue:growthResult.nextLevelNeedsGrowth,
      ConditionTitle:'本年度成长值的升级进度',
      ConditionValue:`还需${growthResult.nextLevelNeedsGrowth - growthResult.yearGrowth}成长值`,
      CurrentValue:growthResult.yearGrowth,
      ProgressRate:growthResult.yearGrowth / growthResult.nextLevelNeedsGrowth * 360,
    }
   

    // 年度成长值保级进度
    const yearSavePro = {
      ConditionNumberValue:growthResult.remainCurrentLevelNeedGrowth,
      ConditionTitle:'本年度成长值的保级进度',
      ConditionValue:`还需${growthResult.remainCurrentLevelNeedGrowth - growthResult.yearGrowth}成长值`,
      CurrentValue:growthResult.yearGrowth,
      ProgressRate:growthResult.yearGrowth / growthResult.remainCurrentLevelNeedGrowth * 360,
    }
     // 今日消费升级进度
     if (growthResult.toNextLevelNeedDayConsumeAmount) {
      conds.push(todayPro)
 
     }
    // 年度成长值升级进度
    if (growthResult.nextLevelNeedsGrowth) {
      conds.push(yearPro)
    }
   
    // 最低等级没有保级数据
    if (memberInfo.level != 1) {
      conds.push(yearSavePro)
    }
    self.docondition(conds)
    console.log('conds',conds)
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpCondition`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        let condition = res.d
        let LayerConditionList = []
        let curtab = self.data.curtab
        let currentIndex = self.data.currentIndex
        let laynum = self.data.laynum
        
         condition.ConditionList = conds
        console.log(' condition.ConditionList ', condition.ConditionList )

        //  绘制圆环
         self.drawcircle(conds, currentIndex)
         condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
          // 升级规则中的或关系
          // if (GradeConditionList && GradeConditionList.length > 0) {
          //   self.docondition(GradeConditionList);
          //   condition.ConditionList = GradeConditionList
          // }

          // 绘制圆环
          // if (GradeConditionList && GradeConditionList.length > 0 ) {
          //   self.drawcircle(GradeConditionList, currentIndex);
          //   condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
          //   console.log('condition.LayerConditionList',condition.LayerConditionList)
          // } 

        // 升级条件个数来显示最内层圆环
        if (condition.ConditionList) {
          laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        } 
        self.setData({
          condition,
          curtab,
          laynum,
        })
      },
    })
  },

  // 处理升降级数据
  docondition (data) {
    data.forEach((item, i) => {
      // 截取数字部分
      let m = item.ConditionValue.match(/\d+(.\d+)?/g)
      item.number = m[0]

      let a = item.ConditionValue.indexOf(m[0])
      let b = m[0].length

      // 截取单位
      let start = a + b
      let u = item.ConditionValue.substring(start)
      item.unit = u

      // 进度太小了画不出来
      let l = (item.ProgressRate / 360) * 100
      item.ProgressRate = (2 > l && l != 0) ? 1.5 : l
    })
  },

  // 初始化圆环进度条
  drawcircle (data, pageidx) {
    data.forEach((item, i) => {
      switch (i) {
        case 0:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#f6a424', '#fd7c29', i, pageidx)
          }, 300)
          break
        case 1:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#f6b446', '#fc8a4b', i, pageidx)
          }, 600)
          break
        case 2:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#f8c471', '#fda575', i, pageidx)
          }, 900)
          break
        case 3:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#fad69c', '#fdc69f', i, pageidx)
          }, 1200)
          break
        case 4:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#fbe0b3', '#fed1b4', i, pageidx)
          }, 1500)
          break
        case 5:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#f9ebd1', '#fde0ce', i, pageidx)
          }, 1800)
          break
      }
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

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
}))
