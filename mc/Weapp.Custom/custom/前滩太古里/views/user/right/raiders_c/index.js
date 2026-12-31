// views/user/right/raiders/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
import {getNewMallCardPreDeCondition,getMemberRaidersCard,getMallCardInfo} from '../../../../extra/apis/user/index'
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
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function () {
    this.setData({
      curtab: this.options.type === 'degrade' ? 1: 0,
    })
    this.getUserAndMallCard()
    getNewMallCardPreDeCondition().then(res => {
      if(res.d.bizCode === 1 && res.d?.data?.EndTime) {
        this.setData({
          validityDate : common.dateFormat(res.d?.data?.EndTime, 'yyyy.MM.dd'),
        })
      }else {
        getMallCardInfo().then(res => {
          if(res.d.CardLevel === 1) {
            return
          }
          const CreateTime = res.d.CreateTime
          const date = new Date(CreateTime.replace(/-/g, '/'))
          date.setDate(date.getDate()-1)
          date.setMonth(date.getMonth() + 12)
          this.setData({
            validityDate : common.dateFormat(date, 'yyyy.MM.dd'),
          })
        })
      }
    })

  },
  getMemberRaidersCard () {
    getMemberRaidersCard().then(res => {
      if (res.d) {
        let raidersCard = res.d
        raidersCard.MemberCardConfigList = raidersCard.MemberCardConfigList?.filter(n => n.Title !== '挚优卡')
        const memberCardConfigList = raidersCard.MemberCardConfigList
        const menberCardConfigID = raidersCard.MenberCardConfigID
        const currentItem = memberCardConfigList.find(n => menberCardConfigID === n.ID)

        raidersCard.cardItemWidth = 230
        const cardwidth = memberCardConfigList.length >= 4 ? memberCardConfigList.length - 1 : 2
        if (cardwidth === 2) {
          raidersCard.cardItemWidth = 343
        } else if (cardwidth === 1) {
          raidersCard.cardItemWidth = 686
        }
        raidersCard.currentLevel = currentItem?.CardLevel - 1
        raidersCard.cardwidth = cardwidth

        // 若currentLevel大于2 当前等级居中显示
        let left = 0
        if (raidersCard.currentLevel >= 2) {
          left = (raidersCard.currentLevel - 1.5) * raidersCard.cardItemWidth
        }
        this.setData({
          raidersCard: raidersCard,
          scrollleft: left,
        })
      }
    })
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
            self.getMemberRaidersCard()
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
    id = `${id}_${this.data.curtab}`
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

  // 切换tab
  changetab (e) {
    let curidx = e.currentTarget.dataset.index
    let condition = this.data.condition
    let currentIndex = this.data.currentIndex
    let laynum = this.data.laynum
    let assortArr = []
    let sortedArr = []
    let exceList  = []


    // 保级tab时获取降级规则
    if (curidx == 0) {
      if (!common.isNullOrEmpty(condition.GradeConditionList) && common.isNullOrEmpty(condition.GradeConditionListAnd)) {
        // 只有或关系
        condition.ConditionList = condition.GradeConditionList
        condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
        laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        if(!this.data.drawed) {
          exceList = condition.GradeConditionList
          this.data.drawed = true
        }
      } else if (common.isNullOrEmpty(condition.GradeConditionList) && !common.isNullOrEmpty(condition.GradeConditionListAnd)) {
        // 只有且关系
        condition.GradeConditionListAnd.forEach((item) => {
          assortArr.push(...item)
        })
        condition.ConditionList = []
        condition.LayerConditionList = this.grouparr(assortArr, 6)
        laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
        if(!this.data.drawedA) {
          exceList = assortArr
          this.data.drawedA = true
        }
      } else if (!common.isNullOrEmpty(condition.GradeConditionList) && !common.isNullOrEmpty(condition.GradeConditionListAnd)) {
        condition.GradeConditionListAnd.forEach((item) => {
          assortArr.push(...item)
        })
        sortedArr.push(...condition.GradeConditionList, ...assortArr)
        condition.ConditionList = condition.GradeConditionList
        condition.LayerConditionList = this.grouparr(sortedArr, 6)
        laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
        if(!this.data.drawedS) {
          exceList = sortedArr
          this.data.drawedS = true
        }
      }
    } else {
      if (condition.GradingGradeConditionList && condition.GradingGradeConditionList.length > 0) {
        condition.ConditionList = condition.GradingGradeConditionList
        laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        if(!this.data.drawedDegrade) {
          this.drawcircle(condition.ConditionList, currentIndex)
          this.data.drawedDegrade = true
        }
        condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
        currentIndex = 0
      } else {
        condition.ConditionList = []
        condition.LayerConditionList = []
      }
    }

    this.setData({
      curtab: curidx,
      condition,
      currentIndex,
      laynum,
    }, () => {
      if(exceList.length) {
        this.drawcircle(exceList, currentIndex)
      }
    })
  },

  // 升降级规则
  getGradeChangeRuleList () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetGradeChangeRuleListV2`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        let ruleList = res.d || {}
        let relegation = self.data.relegation
        ruleList.MCGradeChangeRuleList = ruleList.MCGradeChangeRuleList || []
        ruleList.MCGradeChangeRuleList = ruleList.MCGradeChangeRuleList.filter(n => n.MemberCardName !== '愉越卡')
        ruleList.MCGradeChangeRuleList.map((item = {}) => {
          item.MemberCardPhoto = common.formatImgUrl(item.MemberCardPhoto, 710, 420, 1, 100, '_raw')
          item.DownGradeList = item?.DownGradeList?.map(n => n.replace(new RegExp(`^${item?.MemberCardName || ''}`), '')) || []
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

  // 滚图
  swiperChange: function (e) {
    let currentIndex = e.detail.current
    let condition = this.data.condition
    let LayerConditionList = condition.LayerConditionList
    let laynum = this.data.laynum
    let isfirst = this.data.isfirst

    // 避免重复绘制canvas
    if (isfirst) {
      this.drawcircle(LayerConditionList[currentIndex], currentIndex)
      isfirst = false
    }

    // 升级条件个数来显示最内层圆环
    laynum = LayerConditionList[currentIndex].length >= 6 ? 5 : (LayerConditionList[currentIndex].length - 1)

    this.setData({
      currentIndex,
      condition,
      laynum,
      isfirst,
    })
  },

  // 升级到下一个等级条件
  getMallCardUpCondition () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpCondition`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        let condition = res.d
        let GradeConditionList = condition.GradeConditionList
        let GradeConditionListAnd = condition.GradeConditionListAnd
        let GradingGradeConditionList = condition.GradingGradeConditionList
        let curtab = self.data.curtab
        let currentIndex = self.data.currentIndex
        let laynum = self.data.laynum
        let assortArr = []
        let sortedArr = []
        self.docondition(GradeConditionList)
        self.docondition(GradingGradeConditionList)
        GradeConditionListAnd.map((citem) => {
          self.docondition(citem)
        })
        // 默认优先展示升级数
        // 绘制圆环
        if(self.options.type === 'degrade') {
          self.drawcircle(GradingGradeConditionList, currentIndex)
          self.data.drawedDegrade = true
          condition.ConditionList = GradingGradeConditionList
          condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
          curtab = 1
        } else if (GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) {
          // 升级规则中的或关系
          if (GradeConditionList && GradeConditionList.length > 0) {
            condition.ConditionList = GradeConditionList
          }

          // 升级规则中的且关系（数据是双层数组嵌套）
          if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
            condition.ConditionListAnd = GradeConditionListAnd
            GradeConditionListAnd.forEach((item) => {
              assortArr.push(...item)
            })
          }
          if (GradeConditionList && GradeConditionList.length > 0 && common.isNullOrEmpty(GradeConditionListAnd)) {
            self.drawcircle(GradeConditionList, currentIndex)
            self.data.drawed = true
            condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
          } else if (GradeConditionListAnd && GradeConditionListAnd.length > 0 && common.isNullOrEmpty(GradeConditionList)) {
            self.drawcircle(assortArr, currentIndex)
            self.data.drawedA = true
            condition.LayerConditionList = self.grouparr(assortArr, 6)
          } else if (GradeConditionList && GradeConditionList.length > 0 && GradeConditionListAnd && GradeConditionListAnd.length > 0) {
            // 展示圆环的数据是或关系和且关系的组合
            sortedArr.push(...condition.ConditionList, ...assortArr)
            condition.LayerConditionList = self.grouparr(sortedArr, 6)
            self.data.drawedS = true
            self.drawcircle(sortedArr, currentIndex)
          }
        } else {
          // 如果只有降级规则时
          if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
            self.drawcircle(GradingGradeConditionList, currentIndex)
            self.data.drawedDegrade = true
            condition.ConditionList = GradingGradeConditionList
            condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
            curtab = 1
          }
        }


        // 升级条件数据或降级条件数据有一个有数据 不显示tab；只有都有数据时才显示tab
        let isshowtab = self.data.isshowtab
        if ((GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) && (GradingGradeConditionList && GradingGradeConditionList.length > 0)) {
          isshowtab = true
        } else {
          isshowtab = false
        }

        // 卡等级变更时间
        if (!common.isNullOrEmpty(condition)) {
          if (condition.GradeChangeTime) {
            condition.GradeChangeTime = common.dateFormat(condition.GradeChangeTime, 'yyyy年MM月dd日')
          }
        }

        // 升级条件个数来显示最内层圆环
        if (condition.ConditionList && common.isNullOrEmpty(condition.ConditionListAnd)) {
          laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        } else if (condition.ConditionListAnd && common.isNullOrEmpty(condition.ConditionList)) {
          laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
        } else if (condition.ConditionList && condition.ConditionListAnd) {
          laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
        }
        self.setData({
          condition,
          isshowtab,
          curtab,
          laynum,
        })
      },
    })
  },

  // 处理升降级数据
  docondition (data) {
    data?.forEach((item, i) => {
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
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#A2927A', '#A2927A', i, pageidx)
        }, 300)
        break
      case 1:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#B7AB99', '#B7AB99', i, pageidx)
        }, 600)
        break
      case 2:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#DBD5CD', '#DBD5CD', i, pageidx)
        }, 900)
        break
      case 3:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#A2927A', '#A2927A', i, pageidx)
        }, 1200)
        break
      case 4:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#B7AB99', '#B7AB99', i, pageidx)
        }, 1500)
        break
      case 5:
        setTimeout(() => {
          this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#DBD5CD', '#DBD5CD', i, pageidx)
        }, 1800)
        break
      }
    })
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
