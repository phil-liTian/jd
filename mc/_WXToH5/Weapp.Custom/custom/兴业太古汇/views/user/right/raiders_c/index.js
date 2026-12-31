const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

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
            let memberCardConfigList // 过滤后的卡级列表
            let currentCardConfig // 当前卡等级信息
            raidersCard.MemberCardConfigList.map(card => {
              if (card.ID === raidersCard.MenberCardConfigID) {
                currentCardConfig = card
              }
            })
            // !currentCardConfig 当前卡等级不在集合里剔除千寻尊享
            if (!currentCardConfig || currentCardConfig.Title !== '千寻尊享') {
              memberCardConfigList = raidersCard.MemberCardConfigList.filter(card => {
                return !currentCardConfig ? card.Title !== '千寻尊享' : card.Title !== '千寻尊享' && card.CardLevel >= currentCardConfig.CardLevel
              })
            } else {
              // 当前千寻尊享显示两个
              memberCardConfigList = raidersCard.MemberCardConfigList.filter(card => {
                return card.Title === '千寻尊享' || card.Title === '千寻'
              })
            }
            raidersCard.MemberCardConfigList = memberCardConfigList
            // 当前卡等级所在index
            let currentIndex = 0
            for (var i in memberCardConfigList) {
              if (raidersCard.menberCardConfigID == memberCardConfigList[i].ID) {
                currentIndex = i
              }
            }
            let cardItemWidth = 230
            let cardwidth = memberCardConfigList.length >= 4 ? memberCardConfigList.length - 1 : 2
            // 等级列表只有一个时，结尾添加默认值
            if (memberCardConfigList.length == 1) {
              memberCardConfigList.push({
                CardLevel: '',
                ID: '',
                Title: '',
              })
            }
            if (cardwidth == 2) {
              cardItemWidth = 343
            } else if (cardwidth == 1) {
              cardItemWidth = 686
            }
            raidersCard.cardItemWidth = cardItemWidth
            raidersCard.currentIndex = currentIndex
            raidersCard.cardwidth = cardwidth

            // 若currentIndex大于2 当前等级居中显示
            let left = 0
            if (raidersCard.currentIndex >= 2) {
              left = (raidersCard.currentIndex - 1.5) * cardItemWidth
            }
            self.setData({
              raidersCard: raidersCard,
              scrollleft: left,
            })
          },
        },
      )
    },
    /**
     * @description 获取升级规则列表
     */
    getGetUpgrade: function() {
      let self = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/customv2/TaikooHui/GetUpgrade',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            // 默认显示未激活审计规则
            let ruleList = res.d.filter(d => {
              return d.gradeNameOrigin === '未激活'
            })
            let cardRules = {}
            ruleList.forEach(rule => {
              let upRuleStr = ''
              switch (rule.periodUnit) {
                case 'DAY':
                  upRuleStr = rule.monitorPeriod == 1 ? '当日消费满' : rule.monitorPeriod + '日累计消费满'
                  break
                case 'MONTH':
                  upRuleStr = `${rule.monitorPeriod}个月累计消费满`
                  break
                case 'YEAR':
                  upRuleStr = `${rule.monitorPeriod}年累计消费满`
                  break
              }
              if (rule.dependField === 'TRADE_AMOUNT') {
                upRuleStr += common.numSeparateFormat(rule.value)
              } else {
                upRuleStr += rule.value
              }
              // 构造单位
              switch (rule.dependField) {
                case 'TRADE_AMOUNT':
                  upRuleStr += '元'
                  break
                case 'TRADE_TIMES':
                  upRuleStr += '次'
                  break
                case 'TRADE_POINTS':
                  upRuleStr += '积分'
                  break
              }
              rule.upRuleStr = upRuleStr
              // 构造循环数据格式
              if (!cardRules[rule.gradeNameTarget]) {
                cardRules[rule.gradeNameTarget] = []
              }
              cardRules[rule.gradeNameTarget].push(rule)
            })
            let arr = []
            Object.keys(cardRules).forEach(key => {
              let obj = {
                MemberCardName: key,
                rules: cardRules[key],
              }
              arr.push(obj)
            })
            // 赋值升级规则
            self.setData({
              ruleList: arr,
            })
            self.setCardImg()
          },
        },
      )
    },
    /**
     * 升至下一级
     */
    getMallCardUpCondition: function() {
      let self = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/customv2/TaikooHui/GetUpgradeCondition',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            let condition = res.d
            if (condition.gradeRuleConditionDTOs && condition.gradeRuleConditionDTOs.length > 0) {
              condition.gradeRuleConditionDTOs.forEach(rule => {
                // 底部升级文案
                switch (rule.periodUnit) {
                  case 'DAY':
                    rule.upStr = rule.monitorPeriod == 1 ? '当日消费' : rule.monitorPeriod + '日累计消费'
                    break
                  case 'MONTH':
                    rule.upStr = `${rule.monitorPeriod}个月累计消费`
                    break
                  case 'YEAR':
                    rule.upStr = `${rule.monitorPeriod}年累计消费`
                    break
                }
                // 圈内展示文案
                switch (rule.dependField) {
                  case 'TRADE_AMOUNT':
                    // eslint-disable-next-line no-case-declarations
                    const sum = parseFloat(rule.consumeAmount) + parseFloat(rule.needConsumeAmount)
                    rule.degrees = (parseFloat(rule.consumeAmount) / sum) * 360
                    rule.upNeedStr = rule.needConsumeAmount ? `还需${common.numSeparateFormat(parseFloat(rule.needConsumeAmount) / 100)}元` : ''
                    break
                  case 'TRADE_TIMES':
                    // eslint-disable-next-line no-case-declarations
                    const sumTime = parseFloat(rule.consumeTime) + parseFloat(rule.needConsumeTime)
                    rule.degrees = (parseFloat(rule.consumeTime) / sumTime) * 360
                    rule.upNeedStr = rule.needConsumeTime ? `还需${rule.needConsumeTime}次` : ''
                    break
                  case 'TRADE_POINTS':
                    // eslint-disable-next-line no-case-declarations
                    const sumPoints = parseFloat(rule.consumePoint) + parseFloat(rule.needConsumePoint)
                    rule.degrees = (parseFloat(rule.consumePoint) / sumPoints) * 360
                    rule.upNeedStr = rule.needConsumePoint ? `还需${rule.needConsumePoint}积分` : ''
                    break
                }
              })
              self.setData({
                condition: condition,
              })
              self.drowCricle()
              return
            }
            self.setData({
              condition: condition,
            })
          },
        },
      )
    },
    /**
     * @description 异步赋值卡级图片
     */
    setCardImg() {
      const self = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/common/GetMemberCardConfig',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            if (res.d) {
              res.d.forEach(card => {
                self.data.ruleList.forEach(rule => {
                  if (rule.MemberCardName.indexOf(card.Title) != -1) {
                    rule.MemberCardPhoto = common.formatImgUrl(card.Photo, 710, 420, 1, 100, '_raw')
                  }
                })
              })
              self.setData({
                ruleList: self.data.ruleList,
              })
            }
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getUserAndMallCard()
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
              self.getMemberRaidersCard()
              self.getGetUpgrade()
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
      this.data.condition.gradeRuleConditionDTOs.forEach((ele, index) => {
        var id = 'canvasArc' + index
        // var end = -(ele.number / ele.endNum) * 2 * Math.PI
        // 绘制的圆弧度数
        console.log('degrees:->>>>>>', ele.degrees)
        var end = -((2 * Math.PI) / 360) * ele.degrees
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
          cxt_arc.setStrokeStyle('#F4F4F4')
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

            grd.addColorStop(0, '#C49C54')
            grd.addColorStop(1, '#C49C54')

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
