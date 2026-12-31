const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
import {getNewMallCardPreDeCondition} from '../../../../extra/apis/right'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      raidersCard: {},
      condition: {},
      ruleList: {},
      scrollleft: 0,
      saveConditionValue: 0,
      CurrentConditionValue: 0,
      persent: 0,
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      currentLevel: 1,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getUserAndMallCard()
      this.getNewMallCardPreDeCondition()
    },
    getNewMallCardPreDeCondition () {
      getNewMallCardPreDeCondition().then(res => {
        if(res.d.bizCode === 1){
          const {StartTime,EndTime} = res.d.data
          if(StartTime && EndTime) {
            this.setData({
              StartTime:  common.dateFormat(StartTime, 'yyyy年M月d日'),
              EndTime: common.dateFormat(EndTime, 'yyyy年M月d日'),
            })
          }
        }
      })
    },
    getMemberRaidersCard: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}User/GetMemberRaidersCard`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let raidersCard = res.d
            let memberCardConfigList = raidersCard.MemberCardConfigList
            let menberCardConfigID = raidersCard.MenberCardConfigID
            let currentLevel = 0
            for (var i in memberCardConfigList) {
              if (menberCardConfigID == memberCardConfigList[i].ID) {
                // currentLevel = memberCardConfigList[i].CardLevel
                currentLevel = +i + 1
              }
            }
            console.log('currentLevel', currentLevel)
            self.setData({
              currentLevel,
            })
            if (currentLevel == 1) {
              self.getMallCardUpCondition2(menberCardConfigID)
            } else {
              self.getDemotionRuleList()
            }
            let cardItemWidth = 230
            let cardwidth = memberCardConfigList.length >= 4 ? memberCardConfigList.length - 1 : 2
            if (cardwidth == 2) {
              cardItemWidth = 343
            } else if (cardwidth == 1) {
              cardItemWidth = 686
            }
            raidersCard.cardItemWidth = cardItemWidth
            raidersCard.currentLevel = currentLevel - 1
            raidersCard.cardwidth = cardwidth

            // 若currentLevel大于2 当前等级居中显示
            let left = 0
            if (raidersCard.currentLevel >= 2) {
              left = (raidersCard.currentLevel - 1.5) * cardItemWidth
            }
            self.setData({
              raidersCard: raidersCard,
              scrollleft: left,
            })
          },
        }
      )
    },

    getGradeChangeRuleList: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}User/GetGradeChangeRuleListV2`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let ruleList = res.d

            for (var i in ruleList.MCGradeChangeRuleList) {
              ruleList.MCGradeChangeRuleList[i].MemberCardPhoto = common.formatImgUrl(
                ruleList.MCGradeChangeRuleList[i].MemberCardPhoto,
                710,
                420,
                1,
                100,
                '_raw'
              )
            }
            self.setData({
              ruleList: ruleList,
            })
          },
        }
      )
    },
    getMallCardUpCondition2 () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMallCardUpCondition`, data, {
        successCallback: res => {
          if (res.d) {
            let cardUpCondition = res.d
            const CurrentConditionValue = cardUpCondition.CurrentConditionValue
            this.setData({
              CurrentConditionValue,
              persent: 100,
            })
          }
        },
        errorCallback: res => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    getMallCardUpCondition: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}User/GetMallCardUpCondition`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let condition = res.d
            self.setData({
              condition: condition,
            })
            // if (!res.d.NextMemberCardName) {
            //   //最高等级
            //   self.getDemotionRuleList()
            // } else {
            // }
            if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
              self.drowCricle()
            }
          },
        }
      )
    },

    // 最高等级  保级
    getDemotionRuleList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/QueryMcMemberDemotionCondition`, postData, {
        successCallback: function (res) {
          let result = res.d
          let raidersdata = self.data.raidersdata
          if (res.d != null) {
            const MallCardPreDeDetailList = result.MallCardPreDeDetailList
            const max = Math.max.apply(
              Math,
              MallCardPreDeDetailList.map(function (o) {
                return o.ConditionValue
              })
            )
            console.log('max', max)
            const index = MallCardPreDeDetailList.findIndex(ele => ele.ConditionValue == max)
            console.log('index', index)

            const ConditionValue = MallCardPreDeDetailList[index].ConditionValue // 条件金额
            const MallCardConditionValue = MallCardPreDeDetailList[index].MallCardConditionValue // 消费金额
            // const ConditionValue = res.d.ConditionValue
            // const MallCardConditionValue = res.d.MallCardConditionValue
            let persent = (MallCardConditionValue / ConditionValue) * 100
            self.setData({
              CurrentConditionValue: MallCardConditionValue,
              persent,
              saveConditionValue: ConditionValue,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },

    thousandSeparator (num) {
      return (
        num &&
        (num.toString().indexOf('.') != -1
          ? num.toString().replace(/(\d)(?=(\d{3})+\.)/g, function ($1, $2) {
              return `${$2},`
            })
          : num.toString().replace(/(\d)(?=(\d{3})+\b)/g, function ($1, $2) {
              return `${$2},`
            }))
      )
    },
    // 保级接口
    _getSaveCOndition (CurrentMemberCardID) {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetGradeChangeRuleList`, params, {
        successCallback: res => {
          const filterArr = res.d.filter(ele => ele.CurrentMemberCardConfigID == CurrentMemberCardID).filter(item => item.GradeType == 1)
          console.log('filterArr', filterArr)
          if (filterArr.length > 0) {
            const conditionValue = filterArr[0].GradeConditionList[0].ConditionValue
            const currentValue = Number(this.data.CurrentConditionValue)
            console.log('currentValue---', currentValue)
            console.log('999', conditionValue)

            let persent = (currentValue / conditionValue) * 100
            console.log('persent', persent)
            this.setData({
              persent,
              saveConditionValue: filterArr[0].GradeConditionList[0].ConditionValue, // 保级条件
            })
          } else {
            this.setData({
              persent: 100,
            })
          }
        },
      })
    },

    getUserAndMallCard: function () {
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
              self.getGradeChangeRuleList()
              self.getMemberRaidersCard()
              self.getMallCardUpCondition()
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

    // 循环循环绘制圆
    drowCricle: function () {
      // 循环绘制圆
      this.data.condition.GradeConditionList.forEach((ele, index) => {
        var id = `canvasArc${index}`
        // var end = -(ele.number / ele.endNum) * 2 * Math.PI
        // 绘制的圆弧度数
        var degrees = ele.ProgressRate
        console.log('degrees:->>>>>>', degrees)
        var end = -((2 * Math.PI) / 360) * degrees
        this.drawProgressbg(id, end)
      })
    },

    drawProgressbg: function (id, end) {
      // 页面渲染完成
      var cxt_arc = wx.createCanvasContext(id) // 创建并返回绘图上下文context对象。
      var w, h
      wx.createSelectorQuery()
        .select('.cir')
        .boundingClientRect(function (rect) {
          w = rect.width / 2
          h = rect.height / 2

          // 背景圆弧
          cxt_arc.setLineWidth(8)
          cxt_arc.setStrokeStyle('#EFEBE8')
          cxt_arc.setLineCap('round')
          cxt_arc.beginPath() // 开始一个新的路径
          // 参数分别：圆心的x坐标；圆心的y坐标；圆半径；起始弧度，单位弧度（在6点钟方向）；终止弧度；弧度的方向是否是逆时针
          cxt_arc.arc(w, h, w - 8, 0, 2 * Math.PI, true) // 设置一个原点(w,h)，半径为100的圆的路径到当前路径
          cxt_arc.stroke() // 对当前路径进行描边

          // 进度圆弧 0和 180度特殊处理
          if (end != '0') {
            var grd = cxt_arc.createLinearGradient(w, 2 * h, w * Math.cos(end) + w, w * Math.sin(end) + w)
            if (end == -Math.PI) {
              grd = cxt_arc.createLinearGradient(w, 2 * h, w, 0)
            }

            grd.addColorStop(0, '#fd9e60')
            grd.addColorStop(1, '#fecc56')

            cxt_arc.setLineWidth(8)
            cxt_arc.setStrokeStyle(grd)
            cxt_arc.setLineCap('round')
            cxt_arc.beginPath() // 开始一个新的路径
            cxt_arc.arc(w, h, w - 8, (Math.PI * 1) / 2, end + (Math.PI * 1) / 2, true)
            cxt_arc.stroke() // 对当前路径进行描边
          }

          cxt_arc.draw()
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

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
  })
)
