const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const { getMallExtentionConfig, getArticleContent } = require('../../../../extra/apis/common')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      articleContent: '',
      windowHeight: getApp().globalData.windowHeight,
      raidersCard: {},
      condition: {},
      ruleList: {},
      scrollleft: 0,
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    },

    getMemberRaidersCard: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'User/GetMemberRaidersCard',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            let raidersCard = res.d
            let memberCardConfigList = raidersCard.MemberCardConfigList
            let menberCardConfigID = raidersCard.MenberCardConfigID
            let currentLevel = 0
            for (var i in memberCardConfigList) {
              if (menberCardConfigID == memberCardConfigList[i].ID) {
                currentLevel = memberCardConfigList[i].CardLevel
              }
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
        },
      )
    },

    getGradeChangeRuleList: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'User/GetGradeChangeRuleListV2',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            let ruleList = res.d
            for (var i in ruleList.MCGradeChangeRuleList) {
              ruleList.MCGradeChangeRuleList[i].MemberCardPhoto = common.formatImgUrl(
                ruleList.MCGradeChangeRuleList[i].MemberCardPhoto,
                710,
                420,
                1,
                100,
                '_raw',
              )
            }
            self.setData({
              ruleList: ruleList,
            })
          },
        },
      )
    },

    getMallCardUpCondition: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'User/GetMallCardUpCondition',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            let condition = res.d
            self.setData({
              condition: condition,
            })
            if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
              self.drowCricle()
            }
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.getUserAndMallCard()
      this.getRules()
    },
    getRules() {
      getMallExtentionConfig({
        ConfigKey: 'NxyxcUpRaidersArticleConfig',
      }).then(res => {
        if (res.d) {
          this.getArticle(res.d.ConfigValue)
        }
      })
    },
    getArticle(id) {
      getArticleContent({
        id,
        ir: 1,
        ispreview: null,
      }).then(res => {
        if (res.d) {
          this.setData({
            articleContent: res.d.c,
          })
        }
      })
    },
    getUserAndMallCard: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallCard', postData, {
        successCallback: function(res) {
          if (res.d !== null) {
            let info = res.d
            if (info.SyncState != 2) {
              var redirect = self.pageUrl
              var obcUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
              common.goRoutePage(obcUrl, 'redirectTo')
            } else {
              self.getGradeChangeRuleList()
              self.getMemberRaidersCard()
              self.getMallCardUpCondition()
            }
          }
        },
        errorCallback: function(res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //循环循环绘制圆
    drowCricle: function() {
      //循环绘制圆
      this.data.condition.GradeConditionList.forEach((ele, index) => {
        var id = 'canvasArc' + index
        // var end = -(ele.number / ele.endNum) * 2 * Math.PI
        // 绘制的圆弧度数
        var degrees = ele.ProgressRate
        console.log('degrees:->>>>>>', degrees)
        var end = -((2 * Math.PI) / 360) * degrees
        this.drawProgressbg(id, end)
      })
    },

    drawProgressbg: function(id, end) {
      // 页面渲染完成
      var cxt_arc = wx.createCanvasContext(id) //创建并返回绘图上下文context对象。
      var w, h
      wx.createSelectorQuery()
        .select('.cir')
        .boundingClientRect(function(rect) {
          w = rect.width / 2
          h = rect.height / 2

          //背景圆弧
          cxt_arc.setLineWidth(8)
          cxt_arc.setStrokeStyle('#EFEBE8')
          cxt_arc.setLineCap('round')
          cxt_arc.beginPath() //开始一个新的路径
          // 参数分别：圆心的x坐标；圆心的y坐标；圆半径；起始弧度，单位弧度（在6点钟方向）；终止弧度；弧度的方向是否是逆时针
          cxt_arc.arc(w, h, w - 8, 0, 2 * Math.PI, true) //设置一个原点(w,h)，半径为100的圆的路径到当前路径
          cxt_arc.stroke() //对当前路径进行描边

          //进度圆弧 0和 180度特殊处理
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
            cxt_arc.beginPath() //开始一个新的路径
            cxt_arc.arc(w, h, w - 8, (Math.PI * 1) / 2, end + (Math.PI * 1) / 2, true)
            cxt_arc.stroke() //对当前路径进行描边
          }

          cxt_arc.draw()
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
