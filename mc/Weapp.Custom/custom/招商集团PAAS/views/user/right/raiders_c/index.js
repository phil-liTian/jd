// views/user/right/raiders/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    //切换tab
    curtab: 0,
    tabs: ['升级', '保级'],
    relegation: {
      //当前卡等级
      CardTitle: '',
      //升降级规则
      ruleList: [],
    },
    //升级条件
    condition: {},
    //是否显示tab
    isshowtab: false,
    //swiper
    currentIndex: 0,
    //升级条件个数
    laynum: null,
    //是否第一次绘制
    isfirst: true,
    //是否展示升级圆环和规则
    isshowcondition:true,
    //用户保级显示的等级名称
    highestGradeDisplayName: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getUserAndMallCard()
  },

  //判断用户是否开卡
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

    //会员圆环进度条
    ctx2.setLineWidth(8.1)
    ctx2.setStrokeStyle(gradient)
    ctx2.setLineCap('round')
    ctx2.beginPath()
    ctx2.arc(w, h, w - 4, -0.5 * Math.PI, num)
    ctx2.stroke()

    //将canvas转为img
    ctx2.draw(false, () => {
      wx.canvasToTempFilePath({
        canvasId: id,
        success: (res) => {
          const cnum = idx % 6
          const cpage = pageidx
          that.setData({
            [`condition.LayerConditionList[${cpage}][${cnum}].canvasUrl`]: res.tempFilePath,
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
    wx.createSelectorQuery().select(`#${id}`).boundingClientRect((rect) => { //监听canvas的宽高
      var w = parseInt(rect.width / 2) //获取canvas宽的的一半
      var h = parseInt(rect.height / 2) //获取canvas高的一半，
      that.run(id, percent, w, h, gradient1, gradient2, i, pageidx)
    }).exec()
  },

  //切换tab
  changetab (e) {
    let curidx = e.currentTarget.dataset.index
    let condition = this.data.condition
    let currentIndex = this.data.currentIndex
    let laynum = this.data.laynum
    let assortArr = []
    let sortedArr = []
    wx.showLoading({
      title: '加载中...',
      mask: true,
    })

    //保级tab时获取降级规则
    if (curidx == 0) {
      condition.ConditionListAnd = condition.ConditionListAndcopy
      if (!common.isNullOrEmpty(condition.GradeConditionList) && common.isNullOrEmpty(condition.GradeConditionListAnd)) {
        //只有或关系
        condition.ConditionList = condition.GradeConditionList
        condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
        laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
      } else if (common.isNullOrEmpty(condition.GradeConditionList) && !common.isNullOrEmpty(condition.GradeConditionListAnd)) {
        //只有且关系
        condition.GradeConditionListAnd.map((citem) => {
          this.docondition(citem)
        })

        condition.GradeConditionListAnd.forEach((item) => {
          assortArr.push(...item)
        })
        condition.ConditionList = []
        condition.LayerConditionList = this.grouparr(assortArr, 6)
        laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
      } else if (!common.isNullOrEmpty(condition.GradeConditionList) && !common.isNullOrEmpty(condition.GradeConditionListAnd)) {
        //或关系&且关系
        condition.GradeConditionListAnd.map((citem) => {
          this.docondition(citem)
        })

        condition.GradeConditionListAnd.forEach((item) => {
          assortArr.push(...item)
        })
        sortedArr.push(...condition.GradeConditionList, ...assortArr)
        condition.ConditionList = condition.GradeConditionList
        condition.LayerConditionList = this.grouparr(sortedArr, 6)
        laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
      }
      this.setData({
        isgrade:false,
      })
    } else {
      //如果是保级，或关系要处理为'且'，且关系要处理为'或'
      if (condition.GradingGradeConditionList && condition.GradingGradeConditionList.length > 0) {
        //保级的或关系要处理为且关系
        condition.ConditionList = condition.GradingGradeConditionList
        laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        this.docondition(condition.ConditionList)
        condition.LayerConditionList = []
        this.drawcircle(condition.ConditionList, 0)
        condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
        currentIndex = 0
        this.setData({
          isgrade:true,
        })
        condition.ConditionListAnd = []
      }else if (condition.GradingGradeConditionListAnd && condition.GradingGradeConditionListAnd.length > 0) {
        //保级的且关系要处理为或关系
        condition.ConditionList = condition.GradingGradeConditionListAnd
        laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        this.docondition(condition.ConditionList)
        condition.LayerConditionList = []
        this.drawcircle(condition.ConditionList, 0)
        condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
        condition.ConditionListAnd = []
        this.setData({
          isgrade:false,
        })
      } else {
        condition.ConditionList = []
        condition.ConditionListAnd = []
        condition.LayerConditionList = []
        this.setData({
          isgrade:false,
        })
      }
      
      // 在保级tab中应用calculateHighestGradeDisplay规则
      this.calculateHighestGradeDisplay(condition)
    }

    this.setData({
      curtab: curidx,
      condition,
      currentIndex,
      laynum,
    })
    wx.hideLoading()
  },

  //升降级规则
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

  //数组分组适配滚屏数据/6个一组
  grouparr (data, num) {
    let result = []
    for (let i = 0; i < data.length; i += num) {
      result.push(data.slice(i, i + num))
    }
    return result
  },

  //滚图
  swiperChange: function (e) {
    let currentIndex = e.detail.current
    let condition = this.data.condition
    let LayerConditionList = condition.LayerConditionList
    let laynum = this.data.laynum
    let isfirst = this.data.isfirst

    //避免重复绘制canvas
    if (isfirst) {
      this.drawcircle(LayerConditionList[currentIndex], currentIndex)
      isfirst = false
    }

    //升级条件个数来显示最内层圆环
    laynum = LayerConditionList[currentIndex].length >= 6 ? 5 : (LayerConditionList[currentIndex].length - 1)

    this.setData({
      currentIndex,
      condition,
      laynum,
      isfirst,
    })
  },

  //升级到下一个等级条件
  getMallCardUpCondition () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpConditionZsskCustomization`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        let condition = res.d
        let LayerConditionList = [] 
        let GradeConditionList = condition.GradeConditionList
        let GradeConditionListAnd = condition.GradeConditionListAnd
        let GradingGradeConditionList = condition.GradingGradeConditionList
        let GradingGradeConditionListAnd = condition.GradingGradeConditionListAnd
        let isshowcondition = self.data.isshowcondition
        let curtab = self.data.curtab
        let currentIndex = self.data.currentIndex
        let laynum = self.data.laynum
        let assortArr = []
        let sortedArr = []
        
        // 判断用户是否为最高等级并计算新变量A
        self.calculateHighestGradeDisplay(condition)
        //默认优先展示升级数
        if (GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) {
          self.setData({
            isgrade: false,
          })
          //升级规则中的或关系
          if (GradeConditionList && GradeConditionList.length > 0) {
            self.docondition(GradeConditionList)
            condition.ConditionList = GradeConditionList
          }

          //升级规则中的且关系（数据是双层数组嵌套）
          if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
            condition.ConditionListAnd = GradeConditionListAnd
            condition.ConditionListAndcopy = GradeConditionListAnd
            GradeConditionListAnd.map((citem) => {
              self.docondition(citem)
            })

            GradeConditionListAnd.forEach((item) => {
              assortArr.push(...item)
            })
          }

          //绘制圆环
          if (GradeConditionList && GradeConditionList.length > 0 && common.isNullOrEmpty(GradeConditionListAnd)) {
            self.drawcircle(GradeConditionList, currentIndex)
            condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
          } else if (GradeConditionListAnd && GradeConditionListAnd.length > 0 && common.isNullOrEmpty(GradeConditionList)) {
            self.drawcircle(assortArr, currentIndex)
            condition.LayerConditionList = self.grouparr(assortArr, 6)
          } else if (GradeConditionList && GradeConditionList.length > 0 && GradeConditionListAnd && GradeConditionListAnd.length > 0) {
            //展示圆环的数据是或关系和且关系的组合
            sortedArr.push(...condition.ConditionList, ...assortArr)
            condition.LayerConditionList = self.grouparr(sortedArr, 6)
            self.drawcircle(sortedArr, currentIndex)
          }
        } else {
          //如果只有降级规则时,降级开关关闭则即使有降级数据都不展示
          if (GradingGradeConditionList && GradingGradeConditionList.length > 0 || GradingGradeConditionListAnd && GradingGradeConditionListAnd.length > 0) {
            //保级规则中的且关系要处理成或关系
            if (GradingGradeConditionListAnd && GradingGradeConditionListAnd.length > 0) {
              self.docondition(GradingGradeConditionListAnd)
              condition.ConditionList = GradingGradeConditionListAnd
              self.drawcircle(GradingGradeConditionListAnd, currentIndex)
              condition.LayerConditionList = self.grouparr(GradingGradeConditionListAnd, 6)
              self.setData({
                isgrade:false,
              })
            }

            //保级规则中的或关系要处理成且关系
            if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
              condition.ConditionList = GradingGradeConditionList
              self.docondition(condition.ConditionList)
              self.drawcircle(condition.ConditionList, 0)
              condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
              self.setData({
                isgrade:true,
              })
            }
           
            curtab = 1
            isshowcondition = condition.IsCardAutoDegrade
            
            // 在保级处理逻辑中应用calculateHighestGradeDisplay规则
            self.calculateHighestGradeDisplay(condition)
          }
        }

        //升级条件数据或降级条件数据有一个有数据 不显示tab；只有都有数据时才显示tab
        let isshowtab = self.data.isshowtab
        if ((GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) && (GradingGradeConditionList && GradingGradeConditionList.length > 0 || GradingGradeConditionListAnd && GradingGradeConditionListAnd.length > 0)) {
          isshowtab = true
        } else {
          isshowtab = false
        }

        //卡等级变更时间
        if (!common.isNullOrEmpty(condition)) {
          if (condition.GradeChangeTime) {
            condition.GradeChangeTime = common.dateFormat(condition.GradeChangeTime, 'yyyy年MM月dd日')
          }
        }

        //升级条件个数来显示最内层圆环
        if (condition.ConditionList && common.isNullOrEmpty(condition.ConditionListAnd)) {
          laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        } else if (condition.ConditionListAnd && common.isNullOrEmpty(condition.ConditionList)) {
          laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
        } else if (condition.ConditionList && condition.ConditionListAnd) {
          laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
        }
        self.setData({
          isshowcondition,
          condition,
          isshowtab,
          curtab,
          laynum,
        })
      },
    })
  },

  //处理升降级数据
  docondition (data) {
    data.forEach((item, i) => {
      //截取数字部分
      let m = item.ConditionValue.match(/\d+(.\d+)?/g)
      item.number = m[0]

      let a = item.ConditionValue.indexOf(m[0])
      let b = m[0].length

      //截取单位
      let start = a + b
      let u = item.ConditionValue.substring(start)
      item.unit = u

      //进度太小了画不出来
      let l = (item.ProgressRate / 360) * 100
      item.ProgressRatenew = (2 > l && l != 0) ? 1.5 : l
    })
  },

  //初始化圆环进度条
  drawcircle (data, pageidx) {
    data.forEach((item, i) => {
      switch (i) {
      case 0:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f6a424', '#fd7c29', i, pageidx)
        }, 300)
        break
      case 1:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f6b446', '#fc8a4b', i, pageidx)
        }, 600)
        break
      case 2:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f8c471', '#fda575', i, pageidx)
        }, 900)
        break
      case 3:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#fad69c', '#fdc69f', i, pageidx)
        }, 1200)
        break
      case 4:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#fbe0b3', '#fed1b4', i, pageidx)
        }, 1500)
        break
      case 5:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f9ebd1', '#fde0ce', i, pageidx)
        }, 1800)
        break
      }
    })
  },

  //计算所有等级用户的保级显示逻辑
  calculateHighestGradeDisplay (condition) {
    let self = this
    let relegation = self.data.relegation
    let highestGradeDisplayName = relegation.CardTitle

    // 针对所有等级实行保级显示规则计算
    if (!condition.IsGraded && relegation.ruleList && relegation.ruleList.MCGradeChangeRuleList) {
      // 找到当前等级对应的降级规则
      let currentGradeRule = relegation.ruleList.MCGradeChangeRuleList.find(rule =>
        rule.MemberCardName === relegation.CardTitle
      )
      
      if (currentGradeRule && currentGradeRule.DownGradeList && currentGradeRule.DownGradeList.length > 0 &&
          condition.GradingGradeConditionList && condition.GradingGradeConditionList.length > 0) {
        
        /**
         * 针对所有等级用户的保级显示逻辑
         * 当用户IsGraded为false时，需要特殊处理显示的等级名称
         *
         * 业务逻辑：
         * 1. 从GradingGradeConditionList中获取保级条件（如"本财年消费满3000"）
         * 2. 从当前等级的DownGradeList中提取各个消费门槛和对应的降级目标
         * 3. 根据保级条件的金额，推算出用户能保持的等级
         *
         * 示例：
         * - 保级条件：本财年消费满3000
         * - 降级规则：不满3000元降级为优享卡，不满10000元降级为白银卡
         * - 推算结果：满足3000元可以保持白银卡等级
         */
        if (condition.GradingGradeConditionList.length > 0) {
          // 取第一个保级条件进行处理
          let gradingCondition = condition.GradingGradeConditionList[0]
          let matchPattern = `${gradingCondition.ConditionTitle}满${gradingCondition.ConditionNumberValue}`
          
          // 从保级条件中提取消费金额（如从"本财年消费满3000"中提取3000）
          let amountMatch = matchPattern.match(/满(\d+)/)
          
          if (amountMatch) {
            let targetAmount = parseInt(amountMatch[1]) // 目标消费金额
            
            if (currentGradeRule && currentGradeRule.DownGradeList) {
              /**
               * 从降级规则中提取消费门槛数据
               * 例如："白金卡本财年，累计消费不满3000元，降级为优享卡"
               * 提取为：{ amount: 3000, targetGrade: "优享卡" }
               */
              let thresholds = currentGradeRule.DownGradeList
                .map(rule => {
                  let match = rule.match(/不满(\d+)元，降级为(.+?)$/)
                  return match ? { amount: parseInt(match[1]), targetGrade: match[2].trim() } : null
                })
                .filter(Boolean) // 过滤掉null值
                .sort((a, b) => a.amount - b.amount) // 按金额从小到大排序
              
              console.log('thresholds:', thresholds)
              /**
               * 根据目标金额推算对应等级
               * 逻辑：满足某个消费门槛，就能保持比对应降级目标更高一级的等级
               * 例如：满足3000元，不会降级为优享卡，说明可以保持白银卡
               */
              let matchIndex = thresholds.findIndex(t => t.amount === targetAmount)
              if (matchIndex !== -1) {
                // 如果不是最高门槛，取下一个门槛对应的降级目标作为保持等级
                // 如果是最高门槛，则可以保持当前等级
                highestGradeDisplayName = matchIndex + 1 < thresholds.length
                  ? thresholds[matchIndex + 1].targetGrade
                  : currentGradeRule.MemberCardName
              }
            }
          }
        }
      }
    }

    self.setData({
      highestGradeDisplayName: highestGradeDisplayName,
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