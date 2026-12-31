// views/user/right/raiders/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ruleList: [], // 升降级规则
      // 升级条件
      condition: {},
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
              self.getGradeChangeRuleList()
              self.getMallCardUpCondition()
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
      var num = ((2 * Math.PI) / 100) * c - 0.5 * Math.PI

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
          success: res => {
            const cnum = idx % 6
            const cpage = pageidx
            that.setData({
              [`condition.LayerConditionList[${cpage}][${cnum}].canvasUrl`]: res.tempFilePath,
            })
            // console.log('---------------tempFilePath', res.tempFilePath)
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
      wx.createSelectorQuery()
        .select(`#${id}`)
        .boundingClientRect(rect => {
          // 监听canvas的宽高
          var w = parseInt(rect.width / 2) // 获取canvas宽的的一半
          var h = parseInt(rect.height / 2) // 获取canvas高的一半，
          that.run(id, percent, w, h, gradient1, gradient2, i, pageidx)
        })
        .exec()
    },
    // 升降级规则
    getGradeChangeRuleList () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/xtd/GetCardRuleConfig`, params, {
        successCallback: res => {
          let ruleList = res.d
          // console.log('升降级规则', ruleList)
          for (const item of ruleList) {
            if (item.UpgradeRules) {
              item.UpgradeRules = item.UpgradeRules.split('\n')
            }
            if (item.DegradationRules) {
              item.DegradationRules = item.DegradationRules.split('\n')
            }
            item.CardPhoto = common.formatImgUrl(item.CardPhoto, 710, 420, 1, 100, '_raw')
          }

          this.setData({
            ruleList,
          })
        },
      })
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
      laynum = LayerConditionList[currentIndex].length >= 6 ? 5 : LayerConditionList[currentIndex].length - 1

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
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv2/YiDiGang/GetUpgradeCondition`, postData, {
        successCallback: res => {
          if (res.d) {
            let condition = res.d
            let currentIndex = self.data.currentIndex
            let GradeConditionList = condition.gradeRuleConditionDTOs?.sort((a, b) => a.monitorPeriod - b.monitorPeriod)?.map(n => ({
              ...n,
              needConsumeAmount: parseFloat((n.needConsumeAmount /100).toFixed(2)),
              consumeAmount: parseFloat((n.consumeAmount /100).toFixed(2)),
            }))
            let laynum = GradeConditionList.length - 1
            // 默认优先展示升级数
            if (GradeConditionList && GradeConditionList.length > 0) {
              // 升级规则中的或关系
              if (GradeConditionList && GradeConditionList.length > 0) {
                self.docondition(GradeConditionList)
                condition.ConditionList = GradeConditionList
              }
              // 绘制圆环
              if (GradeConditionList && GradeConditionList.length > 0) {
                self.drawcircle(GradeConditionList, currentIndex)
                condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
              }
            }
      
            self.setData({
              condition,
              laynum,
            })
          }
          // console.log('res', res)
        },
      })
    },
    // 处理升降级数据
    docondition (data) {
      data.forEach((item, i) => {
        // 总消费
        item.totalAmount = item.needConsumeAmount + item.consumeAmount

        // 截取数字部分
        // item.number = item.consumeAmount - item.needConsumeAmount 

        // 单位
        item.unit = '元'

        // 进度条
        item.ProgressRate = (item.consumeAmount / item.totalAmount) * 100

        // 标题
        item.ConditionTitle = item.monitorPeriod === 1 ? '今日消费' : '自升级之日起一年内消费'

        // 进度太小了画不出来
        // let l = (item.ProgressRate / 360) * 100
        // item.ProgressRate = 2 > l && l != 0 ? 1.5 : l
      })
    },
    // 初始化圆环进度条
    drawcircle (data, pageidx) {
      data.forEach((item, i) => {
        // eslint-disable-next-line default-case
        switch (i) {
        case 0:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#E9DBBE', '#E9DBBE', i, pageidx)
          }, 300)
          break
        case 1:
          setTimeout(() => {
            this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRate, 300, '#E2B698', '#E2B698', i, pageidx)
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
    // 升降级规则
  })
)
